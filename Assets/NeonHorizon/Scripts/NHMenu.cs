using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonHorizon
{
    /// <summary>
    /// Ana menü, duraklatma, ayarlar ve kontroller ekranı. Fikir: menü bir iskelenin vapur tarifesidir; her seçenek bir sefer,
    /// seçili satırın altı su, imleç de o satıra yanaşan vapurdur. Ayar sürgülerinin tutamağı da aynı vapurdur.
    /// Değişebilen static alan yoktur (domain reload kapalı olsa da sıfırlanacak bir şey kalmaz).
    /// </summary>
    public class NHMenu : MonoBehaviour
    {
        public enum Page { None, Main, Pause, Settings, Controls, NewGame, Saves, Credits }
        public Page page = Page.None; public NHHud hud; public NeonHorizonGame game;
        public bool ClosedThisFrame { get; private set; }

        private Page back = Page.Main; private int tab, backSel; private float t;
        // Seçim: girdiler Update'te toplanır, OnGUI'nin Repaint'inde uygulanır. Böylece onay tuşu aynı karede oyuncuyu zıplatmaz.
        private int sel, count, n, adj, lastSel = -1; private bool fire, goBack, pad, mouseMoved; private float dockT, repeat; private Vector2Int held; private Vector2 lastMouse;
        // Çizim
        private float k = 1, W, H, alpha; private bool paint; private int fontH; private Texture2D ferry, wave; private GUIStyle sTitle, sHello, sRow, sHead, sText, sSmall, sTextR, sHelloR, sKey;
        // Dakikada bir değişen yazılar
        private readonly string[] times = new string[8]; private int timeQ = -1, clockM = -1; private string clock = "", place = "", money = ""; private bool saved;

        private static readonly Color Cream = new Color(.97f, .94f, .86f), Dim = new Color(.66f, .73f, .84f), Night = new Color(.008f, .02f, .05f);
        private static readonly string[] Tabs = { "Ses", "Grafik", "Oyun" };
        /// <summary>Klavye, ne yaptığı, oyun kolu.</summary>
        private static readonly string[] Keys =
        {
            "WASD", "Yürü / sür", "Sol çubuk", "Fare", "Etrafa bak", "Sağ çubuk", "Shift", "Koş / turbo", "Sol çubuğa bas", "Space", "Zıpla / el freni (nişanda: takla)", "A", "X", "Eğil (koşarken: kay)", "B", "E", "Araca bin / in, araba al", "X",
            "V", "1. / 3. şahıs", "Sağ çubuğa bas", "M", "Harita", "Select", "Esc", "Duraklat", "Start", "1 - 9", "Silah seç", "", "Sol / sağ tık", "Ateş et / nişan al", "", "R", "Şarjör (silahsızken yağmur)", "",
            "C", "Sohbet et", "", "P", "Telefon", "", "F", "Fener / far", "", "G", "Korna", "", "Q", "Sonraki şarkı", "", "N", "Sonraki saat dilimi", "", "T", "Zamanı hızlandır", "", "H", "Yardım kutusu", "", "K", "Gelişim", "", "O", "Fotoğraf modu", "", "J", "İş al (yaya kurye, araçta yarış)", ""
        };

        public void Show(Page p)
        {
            page = p; t = 0; sel = 0; lastSel = -1; fire = goBack = false; adj = 0; if (p == Page.None) return;
            saved = NHSave.Var; money = NHSave.TL(NHSave.Money); place = hud != null && hud.player != null ? NHWorld.DistrictName(hud.player.WorldPos) : "İstanbul"; timeQ = clockM = -1;
        }
        private void Open(Page p) { int s = sel; back = page; Show(p); backSel = s; }
        private void Close() { if (page == Page.Settings) { NHSettings.Save(); game.ApplySettings(); } ClosedThisFrame = true; Show(back); sel = backSel; }

        private void Awake() { ferry = BakeFerry(); wave = BakeWave(); }
        private void OnDestroy() { if (ferry != null) Destroy(ferry); if (wave != null) Destroy(wave); }
        private void LateUpdate() => ClosedThisFrame = false;

        // ------------------------------------------------------------ GİRDİ
        private void Update()
        {
            float dt = Time.unscaledDeltaTime; t += dt; dockT += dt;
            if (page == Page.None) { if (PadStart && CanPause) game.SendMessage("ToMenu", Page.Pause); return; }
            if ((page == Page.Settings || page == Page.Controls || page == Page.NewGame || page == Page.Saves || page == Page.Credits) && NHInput.Down(NHKey.Esc)) { Close(); return; }
            Vector2 v = NHInput.Move + PadCross; Vector2Int d = Mathf.Abs(v.y) > .5f && Mathf.Abs(v.y) >= Mathf.Abs(v.x) ? new Vector2Int(0, v.y > 0 ? -1 : 1) : Mathf.Abs(v.x) > .5f ? new Vector2Int(v.x > 0 ? 1 : -1, 0) : Vector2Int.zero; bool step = false;
            if (d != held) { held = d; repeat = .38f; step = d != Vector2Int.zero; } else if (d != Vector2Int.zero && (repeat -= dt) <= 0) { repeat = d.x != 0 ? .05f : .13f; step = true; }
            if (t < .15f) return; if (PadUsed) pad = true; else if (KeyUsed) pad = false;
            if (step && d.y != 0 && count > 0) sel = (sel + d.y + count) % count; if (step && d.x != 0) adj = d.x;
            if (Submit) fire = true; if (PadBack && page != Page.Main) goBack = true;
            int s = page == Page.Settings ? PadShoulder : 0; if (s != 0) { tab = (tab + s + Tabs.Length) % Tabs.Length; sel = 0; }
        }
        private bool CanPause => hud != null && hud.done && !hud.hidden && !hud.MapOpen && hud.player != null && !hud.player.Frozen && (hud.player.shop == null || !hud.player.shop.Open) && (hud.player.social == null || !hud.player.social.Open);
#if ENABLE_INPUT_SYSTEM
        private static Vector2 PadCross => Gamepad.current != null ? Gamepad.current.dpad.ReadValue() : Vector2.zero;
        private static bool PadStart => Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
        private static bool PadBack => Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
        private static int PadShoulder { get { Gamepad g = Gamepad.current; return g == null ? 0 : g.rightShoulder.wasPressedThisFrame ? 1 : g.leftShoulder.wasPressedThisFrame ? -1 : 0; } }
        private static bool Submit { get { Keyboard b = Keyboard.current; Gamepad g = Gamepad.current; return b != null && (b.enterKey.wasPressedThisFrame || b.numpadEnterKey.wasPressedThisFrame || b.spaceKey.wasPressedThisFrame) || g != null && g.buttonSouth.wasPressedThisFrame; } }
        private static bool PadUsed { get { Gamepad g = Gamepad.current; return g != null && (g.buttonSouth.isPressed || g.buttonEast.isPressed || g.leftShoulder.isPressed || g.rightShoulder.isPressed || g.dpad.ReadValue().sqrMagnitude > .2f || g.leftStick.ReadValue().sqrMagnitude > .2f); } }
        private static bool KeyUsed => Keyboard.current != null && Keyboard.current.anyKey.isPressed;
#else
        private static Vector2 PadCross => Vector2.zero;
        private static bool PadStart => Input.GetKeyDown(KeyCode.JoystickButton7);
        private static bool PadBack => Input.GetKeyDown(KeyCode.JoystickButton1);
        private static int PadShoulder => Input.GetKeyDown(KeyCode.JoystickButton5) ? 1 : Input.GetKeyDown(KeyCode.JoystickButton4) ? -1 : 0;
        private static bool Submit => Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0);
        private static bool PadUsed => Input.GetKey(KeyCode.JoystickButton0) || Input.GetKey(KeyCode.JoystickButton1) || Input.GetKey(KeyCode.JoystickButton4) || Input.GetKey(KeyCode.JoystickButton5);
        private static bool KeyUsed => Input.anyKey;
#endif

        // ------------------------------------------------------------ ÇİZİM
        private void OnGUI()
        {
            if (page == Page.None || !hud.done) return; hud.Styles(); GUI.depth = -10;
            // GUI.matrix ile büyütmek 4K'da yazıyı bulanıklaştırır; onun yerine ölçüler ve punto çarpılır.
            k = Mathf.Min(Screen.height / 1080f, Screen.width / 1280f); W = Screen.width / k; H = Screen.height / k; Fonts(); alpha = Mathf.Clamp01(t * 4f); paint = Event.current.type == EventType.Repaint; n = 0;
            Matrix4x4 m = GUI.matrix; GUI.matrix = Matrix4x4.identity; if (paint) { Vector2 p = Event.current.mousePosition; mouseMoved = (p - lastMouse).sqrMagnitude > 1f; lastMouse = p; if (mouseMoved) pad = false; if (sel != lastSel) { if (lastSel >= 0) NHAudio.Play(NHAudio.Sfx.Click, .25f, 1.5f); lastSel = sel; dockT = 0; } }
            Page now = page; Backdrop();
            switch (page) { case Page.Main: Main(); break; case Page.Pause: Pause(); break; case Page.Settings: Settings(); break; case Page.Controls: Controls(); break; case Page.NewGame: NewGame(); break; case Page.Saves: Saves(); break; case Page.Credits: Credits(); break; }
            if (paint) { count = n; adj = 0; fire = false; if (goBack && page == now) { goBack = false; if (page == Page.Pause) game.Resume(); else if (page != Page.Main) Close(); } }
            GUI.matrix = m;
        }

        private void Fonts()
        {
            if (sTitle != null && fontH == Mathf.RoundToInt(k * 1080)) return; fontH = Mathf.RoundToInt(k * 1080);
            GUIStyle S(int size, TextAnchor a) => new GUIStyle(hud.Pick) { fontSize = Mathf.Max(9, Mathf.RoundToInt(size * k)), alignment = a, wordWrap = false, richText = true, clipping = TextClipping.Overflow, padding = new RectOffset(), margin = new RectOffset() };
            sTitle = S(82, TextAnchor.MiddleLeft); sHello = S(28, TextAnchor.MiddleLeft); sRow = S(35, TextAnchor.MiddleLeft); sHead = S(24, TextAnchor.MiddleLeft); sText = S(20, TextAnchor.MiddleLeft); sSmall = S(19, TextAnchor.MiddleLeft); sTextR = S(22, TextAnchor.MiddleRight); sHelloR = S(50, TextAnchor.MiddleRight); sKey = S(18, TextAnchor.MiddleCenter);
        }
        private Rect R(float x, float y, float w, float h) => new Rect(x * k, y * k, w * k, h * k);
        private Color A(Color c, float a = 1f) => new Color(c.r, c.g, c.b, c.a * a * alpha);
        private void Box(float x, float y, float w, float h, Color c, float a = 1f) { if (paint) hud.Box(R(x, y, w, h), A(c, a)); }
        private void Txt(float x, float y, float w, float h, string s, GUIStyle g, Color c, float a = 1f) { if (paint) hud.Text(R(x, y, w, h), s, g, A(c, a)); }
        private void Tex(Texture2D x, Rect r, Rect uv, Color c) { if (!paint) return; Color o = GUI.color; GUI.color = c; GUI.DrawTextureWithTexCoords(r, x, uv); GUI.color = o; }
        /// <summary>Kayan su çizgisi. Doku yatayda tekrar eder.</summary>
        private void Water(float x, float y, float w, float h, Color c, float a, float speed) => Tex(wave, R(x, y - h * .5f, w, h), new Rect((Time.unscaledTime * speed) % 1f, 0, w / (h * 8f), 1), A(c, a));
        /// <summary>Su çizgisine oturan vapur; x orta noktasıdır. right: burnu sağa bakar.</summary>
        private void Ferry(float x, float water, float w, bool right, float a) { float h = w * .48f, bob = Mathf.Sin(Time.unscaledTime * 1.9f) * w * .012f; Tex(ferry, R(x - w * .5f, water - h * .88f + bob, w, h), right ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1), A(Color.white, a)); }

        private void Backdrop()
        {
            if (!paint) return; bool main = page == Page.Main; if (!main) Box(0, 0, W, H, Night, .4f); Box(0, 0, 640, H, Night, .86f); hud.GlowRow(R(640, 0, 420, H), A(Night, .86f));
            Txt(78, 66, 760, 90, "<color=#ff1a99>NEON</color> <color=#1ae6ff>HORIZON</color>", sTitle, Color.white); Txt(82, 152, 500, 36, "İstanbul 2077", sHello, Cream);
            if (main) { hud.Shade(R(0, H - 330, W, 330), alpha * .72f); Greeting(); }
            Water(0, H - 34, W, 22, NHHud.Cy, .30f, .05f); Water(0, H - 21, W, 28, NHHud.Cy, .20f, -.035f); Water(0, H - 7, W, 34, NHHud.Mg, .22f, .025f);
            string f = pad ? main ? "Yön tuşları: seç      A: onayla" : page == Page.Settings ? "Yön tuşları: seç ve değiştir      LB / RB: sekme      B: kaydet ve dön" : "Yön tuşları: seç      A: onayla      B: geri" : main ? "Ok tuşları: seç      Enter: onayla" : page == Page.Settings ? "Ok tuşları: seç ve değiştir      Esc: kaydet ve dön" : page == Page.Pause ? "Ok tuşları: seç      Enter: onayla      Esc: devam et" : "Enter ya da Esc: geri"; Txt(82, H - 82, 700, 28, f, sSmall, Dim);
        }
        private void Greeting()
        {
            float h = hud.atmo != null ? hud.atmo.hour : 21.5f; string hi, line; if (h >= 5 && h < 11) { hi = "Günaydın İstanbul"; line = "İlk vapur kalktı, simitler hâlâ sıcak."; } else if (h >= 11 && h < 17) { hi = "İyi günler İstanbul"; line = "Martılar güverteyi çoktan parsellemiş."; } else if (h >= 17 && h < 22) { hi = "İyi akşamlar İstanbul"; line = "Karşıya geçenler cam kenarını kaptı."; } else { hi = "İyi geceler İstanbul"; line = "Şehir uyumaz, son vapur da seni bekler."; }
            if (hud.atmo != null) { int m = (int)(h * 60f); if (m != clockM) { clockM = m; clock = hud.atmo.Clock; } Txt(W - 760, H - 246, 700, 30, hud.atmo.Weather, sTextR, NHHud.Mg); Txt(W - 760, H - 278, 700, 30, clock, sTextR, NHHud.Cy); }
            Txt(W - 860, H - 212, 800, 64, hi, sHelloR, Cream); Txt(W - 860, H - 148, 800, 32, line, sTextR, Dim);
        }

        // ------------------------------------------------------------ ORTAK PARÇALAR
        /// <summary>Satırı kaydeder, fareyi izler. Seçiliyse true döner.</summary>
        private bool Pick(Rect r, out int id) { id = n++; if ((paint && mouseMoved || Event.current.type == EventType.MouseDown) && r.Contains(Event.current.mousePosition)) sel = id; return sel == id; }
        private bool Pressed(Rect r, bool on) { bool go = GUI.Button(r, "", GUIStyle.none); if (paint && fire && on) { fire = false; go = true; } if (go) NHAudio.Play(NHAudio.Sfx.Click); return go; }
        private int Adjust(bool on) { if (!paint || !on) return 0; int a = adj; adj = 0; return a; }

        private void Board(string title, string sub)
        {
            Txt(82, 222, 640, 36, title, sHead, NHHud.Cy); Txt(82, 254, 640, 28, sub, sSmall, Dim); Txt(82, 302, 90, 24, "Saat", sSmall, Dim); Txt(196, 302, 200, 24, "Sefer", sSmall, Dim); Txt(510, 302, 120, 24, "Durum", sSmall, Dim); Box(80, 330, 660, 2, Cream, .35f); if (hud.atmo == null) return;
            int q = Mathf.FloorToInt(hud.atmo.hour * 4f) + 1; if (q == timeQ) return; timeQ = q; for (int i = 0; i < times.Length; i++) { int c = (q + i) % 96; times[i] = (c / 4).ToString("00") + ":" + (c % 4 * 15).ToString("00"); }
        }
        /// <summary>Tarifedeki bir sefer: saat, ad, açıklama, durum; seçiliyse altı su olur ve vapur yanaşır.</summary>
        private bool Trip(ref float y, string s, string about, bool last = false)
        {
            Rect r = R(80, y, 660, 86); bool on = Pick(r, out int id); float e = 1f - Mathf.Pow(1f - Mathf.Clamp01(dockT / .55f), 3f), b = y + 82; y += 88;
            if (on) { if (paint) hud.GlowRow(r, A(NHHud.Cy, .13f)); Water(80, b, 660, 16, NHHud.Cy, .95f, .16f); Ferry(Mathf.Lerp(900, 678, e), b, 128, false, e); } else Box(80, b, 660, 1, Cream, .14f);
            Txt(82, b - 76, 100, 44, times[id] ?? "", sHead, on ? NHHud.Ye : Dim); Txt(196, b - 78, 320, 46, s, sRow, on ? Color.white : Cream, on ? 1f : .86f); Txt(197, b - 36, 400, 26, about, sSmall, Dim); Txt(510, b - 76, 120, 44, on ? e > .9f ? "Binişte" : "Yanaşıyor" : last ? "Son sefer" : "Bekliyor", sSmall, on ? NHHud.Ye : Dim);
            return Pressed(r, on);
        }

        private void Main()
        {
            Board(place + " vapur tarifesi", saved ? "Cüzdan: " + money : "İlk sefer. Bavulunu al, güverteye geç."); float y = 334;
            if (Trip(ref y, saved ? "Devam et" : "Oyuna başla", saved ? "Paran, araçların ve silahların duruyor" : "Şehre in, gerisini İstanbul anlatır")) { game.Resume(); return; }
            if (saved && Trip(ref y, "Yeni oyun", "Her şeye sıfırdan başla")) { Open(Page.NewGame); return; }
            if (Trip(ref y, "Kayıtlar", "Yuva " + (NHSave.Yuva + 1) + " açık, 3 ayrı hayat")) { Open(Page.Saves); return; }
            if (Trip(ref y, "Ayarlar", "Ses, grafik ve oyun")) { Open(Page.Settings); return; }
            if (Trip(ref y, "Kontroller", "Klavye, fare ve oyun kolu")) { Open(Page.Controls); return; }
            if (Trip(ref y, "Emeği geçenler", "Modeller, sesler, harita")) { Open(Page.Credits); return; }
            if (Trip(ref y, "Çıkış", "Masaüstüne dön", true)) game.Quit();
        }
        private void Saves()
        {
            Board("Kayıtlar", "Her yuva ayrı bir hayat. Açık olan: " + (NHSave.Yuva + 1) + ". yuva."); float y = 334; if (ozet == null) { ozet = new string[NHSave.YuvaSayisi]; for (int i = 0; i < ozet.Length; i++) ozet[i] = NHSave.Ozet(i); }
            for (int i = 0; i < ozet.Length; i++) if (Trip(ref y, (i + 1) + ". yuva" + (i == NHSave.Yuva ? " (açık)" : ""), ozet[i])) { ozet = null; if (i == NHSave.Yuva) Close(); else game.YuvaAc(i); return; }
            if (Trip(ref y, "Geri", "Hiçbir şey değişmez", true)) { ozet = null; Close(); }
        }
        private string[] ozet;
        private void NewGame()
        {
            Board("Yeni oyun", "Paran (" + money + "), araçların, silahların ve dostlukların sıfırlanır."); float y = 334;
            if (Trip(ref y, "Vazgeç", "Kaydın olduğu gibi kalır")) { Close(); return; }
            if (Trip(ref y, "Sıfırdan başla", "Şehir yeniden yüklenir", true)) game.YeniOyun();
        }
        private void Pause()
        {
            Board("Duraklatıldı", place + ". Vapur seni bekliyor."); float y = 334;
            if (Trip(ref y, "Devam et", "Kaldığın yerden")) { game.Resume(); return; }
            if (Trip(ref y, "Harita", "Mekânlar ve yol tarifi")) { game.Resume(); hud.OpenMap(); return; }
            if (Trip(ref y, "Ayarlar", "Ses, grafik ve oyun")) { Open(Page.Settings); return; }
            if (Trip(ref y, "Kontroller", "Klavye, fare ve oyun kolu")) { Open(Page.Controls); return; }
            if (Trip(ref y, "Ana menü", "İskeleye dön")) { Show(Page.Main); return; }
            if (Trip(ref y, "Oyundan çık", "Masaüstüne dön", true)) game.Quit();
        }

        private bool Line(ref float y, string name, string value, out Rect r) { r = R(80, y, 660, 56); bool on = Pick(r, out _); if (on && paint) hud.GlowRow(r, A(NHHud.Cy, .13f)); Txt(92, y, 290, 56, name, sText, on ? Color.white : Cream, on ? 1f : .86f); Txt(662, y, 90, 56, value, sText, on ? NHHud.Ye : Dim); y += 60; return on; }
        /// <summary>Sürgü: seçiliyken vapur suyun üstünde soldan sağa gider. step: yön tuşunun adımı.</summary>
        private float Slide(ref float y, string name, float v, float a, float b, string f, float step, float mul = 1)
        {
            float top = y; bool on = Line(ref y, name, paint ? (v * mul).ToString(f) : "", out _); const float x = 392, w = 240; float q = Mathf.InverseLerp(a, b, v), c = top + 38; int d = Adjust(on);
            Box(x, c - 1, w, 2, Cream, .28f); if (on) { Water(x, c, Mathf.Max(8, w * q), 12, NHHud.Cy, 1f, -.2f); Ferry(x + w * q, c, 70, true, 1f); } else { Box(x, c - 1, w * q, 2, NHHud.Cy, .8f); Box(x + w * q - 4, c - 6, 8, 12, Cream); }
            float m = GUI.HorizontalSlider(R(x, top + 6, w, 46), v, a, b, GUIStyle.none, GUIStyle.none); return d != 0 ? Mathf.Clamp(v + d * step, a, b) : m;
        }
        private bool Toggle(ref float y, string name, bool v)
        {
            float top = y; bool on = Line(ref y, name, v ? "Açık" : "Kapalı", out Rect r); int d = Adjust(on); Box(392, top + 17, 56, 22, v ? NHHud.Cy : Cream, v ? .75f : .18f); Box(v ? 428 : 394, top + 19, 18, 18, v ? Color.white : Dim);
            if (Pressed(r, on)) return !v; return d != 0 ? d > 0 : v;
        }
        /// <summary>side: yanındaki düğme sağdaysa 1, soldaysa -1, yoksa 0.</summary>
        private bool Btn(float x, float y, float w, string s, int side)
        {
            Rect r = R(x, y, w, 50); bool on = Pick(r, out int id); int d = Adjust(on); if (d != 0 && d == side) sel = id + d; Box(x, y, w, 50, on ? NHHud.Cy : Cream, on ? .26f : .09f); if (on) Water(x, y + 50, w, 12, NHHud.Cy, 1f, .16f); Txt(x, y, w, 50, s, sKey, on ? Color.white : Cream); return Pressed(r, on);
        }

        private void Settings()
        {
            Txt(82, 214, 500, 40, "Ayarlar", sHead, NHHud.Cy); bool on = Pick(R(80, 262, 660, 48), out _); int d = Adjust(on); if (paint && on && fire) { fire = false; d = 1; } if (d != 0) { tab = (tab + d + Tabs.Length) % Tabs.Length; NHAudio.Play(NHAudio.Sfx.Click); }
            for (int i = 0; i < Tabs.Length; i++) { float x = 80 + i * 170; if (GUI.Button(R(x, 262, 160, 48), "", GUIStyle.none)) { tab = i; NHAudio.Play(NHAudio.Sfx.Click); } Box(x, 262, 160, 48, tab == i && on ? NHHud.Cy : Cream, tab == i ? .2f : .06f); if (tab == i) Water(x, 310, 160, 12, NHHud.Cy, 1f, .16f); Txt(x, 262, 160, 48, Tabs[i], sKey, tab == i ? Color.white : Dim); }
            float y = 336;
            if (tab == 0) { NHSettings.Master = Slide(ref y, "Ana ses", NHSettings.Master, 0, 1, "0", .05f, 100); NHSettings.Music = Slide(ref y, "Müzik", NHSettings.Music, 0, 1, "0", .05f, 100); NHSettings.Sfx = Slide(ref y, "Efektler", NHSettings.Sfx, 0, 1, "0", .05f, 100); NHSettings.Sesli = Toggle(ref y, "Hikâye konuşmaları seslendirilsin", NHSettings.Sesli); }
            else if (tab == 1)
            {
                NHSettings.Near = Mathf.RoundToInt(Slide(ref y, "Detaylı şehir yarıçapı", NHSettings.Near, 1, 4, "0", 1)); NHSettings.Prop = Mathf.RoundToInt(Slide(ref y, "Küçük obje mesafesi (m)", NHSettings.Prop, 100, 900, "0", 20) / 10f) * 10; NHSettings.Lights = Mathf.RoundToInt(Slide(ref y, "Neon ışık sayısı", NHSettings.Lights, 0, 120, "0", 2)); NHSettings.Cars = Mathf.RoundToInt(Slide(ref y, "Trafik", NHSettings.Cars, 0, 120, "0", 2)); NHSettings.Peds = Mathf.RoundToInt(Slide(ref y, "Yayalar", NHSettings.Peds, 0, 120, "0", 2)); NHSettings.Reflections = Toggle(ref y, "Gerçek zamanlı yansıma", NHSettings.Reflections); NHSettings.VSync = Toggle(ref y, "Dikey eşitleme (V-Sync)", NHSettings.VSync);
            }
            else { NHSettings.Sens = Slide(ref y, "Bakış hassasiyeti", NHSettings.Sens, .2f, 3f, "0.00", .05f); NHSettings.Fov = Slide(ref y, "Görüş açısı", NHSettings.Fov, 50, 90, "0", 1); NHSettings.Yazi = Slide(ref y, "Konuşma yazısı boyutu", NHSettings.Yazi, 1f, 1.4f, "0.00", .1f); NHSettings.Day = Mathf.RoundToInt(Slide(ref y, "Bir gün kaç dakika sürsün", NHSettings.Day, 2, 120, "0", 1)); if (NHLootSystem.Ready) NHLootSystem.Zorluk = (NHZorluk)Mathf.RoundToInt(Slide(ref y, "Zorluk (0 kolay, 1 normal, 2 zor, 3 efsane)", (int)NHLootSystem.Zorluk, 0, 3, "0", 1)); NHSettings.RenkKor = Mathf.RoundToInt(Slide(ref y, "Renk körlüğü (0 kapalı, 1 kırmızı, 2 yeşil, 3 mavi)", NHSettings.RenkKor, 0, 3, "0", 1)); NHSettings.InvertY = Toggle(ref y, "Dikey bakışı ters çevir", NHSettings.InvertY); NHSettings.RotateMap = Toggle(ref y, "Mini harita dönsün", NHSettings.RotateMap); }
            Txt(82, 868, 660, 26, "Harita verisi © OpenStreetMap katkıcıları", sSmall, Dim); Txt(82, 894, 660, 26, "Müzik ve sesler bu bilgisayarda kodla üretilir", sSmall, Dim);
            if (Btn(80, 786, 250, "Kaydet ve dön", 1)) { Close(); return; } if (Btn(346, 786, 250, "Varsayılana dön", -1)) { NHSettings.Reset(); game.LoadSettings(); }
        }
        /// <summary>Emeği geçenler: adı anılmak zorunda olan CC-BY yapımcılar ve ücretsiz kaynaklar.</summary>
        private static readonly string[] Emek =
        {
            "Modeller (CC BY 4.0, oyuna uyarlandı)", "",
            "Silahlar ve mermi kutuları", "drollShark, White-Horse, Cpt_Panic, Hafeez Ahmed, HippoStance, Hitansh 3D, Pixel Life, hammer.gamedev",
            "Arabalar", "Cobalt Design (Gezgin), vinish.dev, Darmstadt Graphics Group / Eric Chadwick (Şimşek HX, Khronos CarConcept)",
            "Teknolojiler ve kamuya açık kaynaklar", "",
            "Sketchfab Standard", "ankitanimationstudio",
            "CC0 modeller", "tevy.dev, Quaternius, Poly Haven",
            "Yüz çeşitliliği", "Google GNM (Apache 2.0)",
            "CC0 tablolar", "Cleveland Museum of Art",
            "Hareketler", "Mixamo, Rokoko",
            "Harita verisi", "© OpenStreetMap katkıcıları (ODbL)",
            "Konuşma sesleri", "Chatterbox ile üretilmiş yapay sesler"
        };
        private void Credits()
        {
            Txt(82, 214, 500, 40, "Emeği geçenler", sHead, NHHud.Cy); Box(80, 262, 560, 2, Cream, .35f); float y = 274; for (int i = 0; i < Emek.Length; i += 2) { if (Emek[i + 1] == "") { y += 10; Txt(82, y, 560, 30, Emek[i], sText, NHHud.Ye); y += 36; continue; } Txt(82, y, 560, 26, Emek[i], sSmall, Dim); y += 24; string s = Emek[i + 1]; while (s.Length > 0) { int k = s.Length <= 58 ? s.Length : s.LastIndexOf(' ', 58); if (k <= 0) k = Mathf.Min(58, s.Length); Txt(82, y, 560, 28, s.Substring(0, k), sText, Cream); s = s.Substring(k).TrimStart(); y += 28; } y += 8; }
            if (Btn(80, 926, 250, "Geri", 0)) Close();
        }
        private void Controls()
        {
            Txt(82, 214, 500, 40, "Kontroller", sHead, NHHud.Cy); Txt(82, 258, 130, 26, "Klavye, fare", sSmall, Dim); Txt(230, 258, 200, 26, "Ne yapar", sSmall, Dim); Txt(570, 258, 180, 26, "Oyun kolu", sSmall, Dim); Box(80, 288, 660, 2, Cream, .35f); float y = 296;
            if (paint) for (int i = 0; i < Keys.Length; i += 3) { Box(80, y + 2, 132, 26, Cream, .1f); Txt(80, y, 132, 30, Keys[i], sKey, NHHud.Ye); Txt(230, y, 330, 30, Keys[i + 1], sText, Cream); if (Keys[i + 2].Length > 0) Txt(570, y, 180, 30, Keys[i + 2], sText, NHHud.Cy); y += 30; }
            if (Btn(80, 926, 250, "Geri", 0)) Close();
        }

        // ------------------------------------------------------------ DOKULAR (açılışta bir kez üretilir)
        private static Texture2D Bake(int w, int h, Color[] px, TextureWrapMode wrap) { Texture2D x = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = wrap, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.HideAndDontSave }; x.SetPixels(px); x.Apply(true, true); return x; }
        /// <summary>Neon çizgi: keskin gövde ve etrafında hafif ışıma.</summary>
        private static float Neon(float d, float half, float soft, float glow) => Mathf.Max(Mathf.Clamp01((half + soft - d) / soft), .42f * Mathf.Exp(-d / glow));
        private static Texture2D BakeWave()
        {
            const int w = 512, h = 64; Color[] p = new Color[w * h]; for (int x = 0; x < w; x++) { float a = x / (float)w * Mathf.PI * 4f, s = h * .5f + Mathf.Sin(a) * 9f, m = 9f * Mathf.PI * 4f / w * Mathf.Cos(a), q = 1f / Mathf.Sqrt(1f + m * m); for (int y = 0; y < h; y++) { float edge = Mathf.Clamp01(Mathf.Min(y, h - 1 - y) / 8f); p[y * w + x] = new Color(1, 1, 1, Neon(Mathf.Abs(y + .5f - s) * q, 2.4f, 2f, 6f) * edge); } }
            return Bake(w, h, p, TextureWrapMode.Repeat);
        }
        /// <summary>Şehir hatları vapuru, burnu solda. Birim: genişlik 100, yükseklik 48, su hattı alttan 5,8.</summary>
        private static Texture2D BakeFerry()
        {
            const int w = 384, h = 184; const float u = 100f / w; Color hull = new Color(.93f, .97f, 1f), lamp = new Color(1f, .82f, .3f), stack = new Color(1f, .15f, .55f); var a = new System.Collections.Generic.List<Vector4>(); var c = new System.Collections.Generic.List<Color>(); void L(float x0, float y0, float x1, float y1, Color q) { a.Add(new Vector4(x0, y0, x1, y1)); c.Add(q); }
            L(4, 16, 11, 5, hull); L(11, 5, 90, 5, hull); L(90, 5, 96, 16, hull); L(4, 16, 96, 16, hull); L(13, 16, 13, 24, hull); L(88, 16, 88, 24, hull); L(10, 24, 92, 24, hull); L(20, 24, 20, 31, hull); L(80, 24, 80, 31, hull); L(17, 31, 83, 31, hull); L(25, 31, 26, 37, hull); L(37, 31, 37, 37, hull); L(24, 37, 39, 37, hull); L(70, 31, 70, 41, hull);
            L(50, 31, 51, 42, stack); L(60, 31, 59, 42, stack); L(51, 42, 59, 42, stack); L(51, 38, 59, 38, stack); for (int i = 0; i < 12; i++) L(17.5f + i * 6, 20, 20 + i * 6, 20, lamp); for (int i = 0; i < 9; i++) L(24.5f + i * 6, 27.5f, 27 + i * 6, 27.5f, lamp); L(28.5f, 34, 34, 34, lamp);
            Color[] p = new Color[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                float px = (x + .5f) * u, py = (y + .5f) * u, best = 0, sum = 1e-5f; Color mix = hull * 1e-5f; for (int i = 0; i < a.Count; i++) { Vector4 s = a[i]; float dx = s.z - s.x, dy = s.w - s.y, q = Mathf.Clamp01(((px - s.x) * dx + (py - s.y) * dy) / (dx * dx + dy * dy)), ex = px - s.x - dx * q, ey = py - s.y - dy * q, d2 = ex * ex + ey * ey; if (d2 > 36f) continue; float n = Neon(Mathf.Sqrt(d2), .42f, .5f, 1.1f), g = n * n; best = Mathf.Max(best, n); sum += g; mix += c[i] * g; }
                float edge = Mathf.Clamp01(Mathf.Min(Mathf.Min(px, 100 - px), Mathf.Min(py, h * u - py)) / 2.5f); mix /= sum; mix.a = best * edge; p[y * w + x] = mix;
            }
            return Bake(w, h, p, TextureWrapMode.Clamp);
        }
    }
}
