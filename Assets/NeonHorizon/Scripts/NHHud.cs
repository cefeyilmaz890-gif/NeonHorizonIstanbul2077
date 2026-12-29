using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Oyun içi HUD, yükleme ekranı ve ortak arayüz parçaları.</summary>
    public class NHHud : MonoBehaviour
    {
        public NHPlayer player; public NHAtmosphere atmo; public NHMap map; public Camera cam; public float loading; public string loadingText = ""; public bool done, hidden; public bool MapOpen { get; private set; } public System.Action<Vector3> onTravel; public bool help = true;
        private Texture2D art, kapak; private string ipucu = ""; public GUIStyle Title, Big, Mid, Small, Center; private string zone = "", street = ""; private float stT; private float zoneT, helpT = 12f; private static string toast = ""; private static float toastT;
        public static readonly Color Cy = new Color(.1f, .9f, 1f), Mg = new Color(1f, .1f, .6f), Bg = new Color(.02f, .015f, .05f, .74f);
        public static bool Bos => toastT <= 0;
        public static void Toast(string s) { toast = s; toastT = 3.5f; }
        private void Awake() { art = Resources.Load<Texture2D>("NeonHorizon/NH_Map"); kapak = Resources.Load<Texture2D>("NeonHorizon/NH_Kapak"); ipucu = NHMetin.Sec("ipucu") ?? ""; toastT = 0; }

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHHud");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (NHInput.Down(NHKey.M)) { if (MapOpen) CloseMap(); else OpenMap(); } else if (MapOpen && NHInput.Down(NHKey.Esc)) CloseMap(); if (NHInput.Down(NHKey.H)) { help = !help; helpT = 1e9f; } if (help && helpT < 1e8f && (helpT -= dt) < 0) help = false; toastT -= dt; if ((stT -= dt) < 0) { stT = .4f; street = NHVenues.StreetAt(player.WorldPos); } zoneT -= dt; string z = NHWorld.DistrictName(player.WorldPos); if (z != zone) { zone = z; zoneT = 4.5f; }
        }
        public void OpenMap() { MapOpen = true; player.Frozen = true; Time.timeScale = 0; NHInput.Lock(false); map.Open(); NHAudio.Play(NHAudio.Sfx.Click); }
        public void CloseMap() { MapOpen = false; player.Frozen = false; Time.timeScale = 1; NHInput.Lock(true); }

        // ------------------------------------------------------------ SİNEMATİK YAZI (sohbet, tuş ipuçları)
        public const float MapAlpha = .5f; public static readonly Color Ye = new Color(1f, .86f, .25f); public GUIStyle Sub, Pick, Cap; private Texture2D fadeX, fadeY;
        private static Texture2D Fade(bool x) { const int n = 64; Texture2D t = new Texture2D(x ? n : 1, x ? 1 : n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; for (int i = 0; i < n; i++) { float a = 1f - i / (n - 1f); t.SetPixel(x ? i : 0, x ? 0 : i, new Color(1, 1, 1, a * a * (3 - 2 * a))); } t.Apply(); return t; }
        private void OnDestroy() { if (fadeX != null) Destroy(fadeX); if (fadeY != null) Destroy(fadeY); }
        /// <summary>Sağa doğru eriyen ışık şeridi.</summary>
        public void GlowRow(Rect r, Color c) { Color k = GUI.color; GUI.color = c; GUI.DrawTexture(r, fadeX); GUI.color = k; }
        /// <summary>Ekranın altından yukarı eriyen gölge; kutu olmadan yazıyı okutur.</summary>
        public void Shade(Rect r, float a) { Color k = GUI.color; GUI.color = new Color(.01f, .005f, .03f, a); GUI.DrawTexture(r, fadeY); GUI.color = k; }
        /// <summary>Yumuşak gölgeli, kutusuz yazı.</summary>
        public void Glyph(Rect r, string s, GUIStyle g, Color c) { Color k = GUI.color; GUI.color = new Color(0, 0, 0, c.a * .45f); for (int i = 0; i < 4; i++) GUI.Label(new Rect(r.x + (i < 2 ? -1.5f : 1.5f), r.y + (i % 2 == 0 ? -1f : 2.5f), r.width, r.height), s, g); GUI.color = c; GUI.Label(r, s, g); GUI.color = k; }
        public void KeyCap(Rect r, string s, Color c) { Box(r, new Color(.02f, .015f, .05f, .55f * c.a)); Box(new Rect(r.x, r.y, r.width, 2), c); Box(new Rect(r.x, r.yMax - 2, r.width, 2), c); Box(new Rect(r.x, r.y + 2, 2, r.height - 4), c); Box(new Rect(r.xMax - 2, r.y + 2, 2, r.height - 4), c); Glyph(r, s, Cap, c); }
        /// <summary>"[E] Otur" gibi ipuçlarını tuş simgesi + yazı olarak ortalar.</summary>
        public void Hint(float cx, float y, string s, Color c)
        {
            int e = s.Length > 2 && s[0] == '[' ? s.IndexOf(']') : -1; string key = e > 1 ? s.Substring(1, e - 1) : "", t = e > 1 ? s.Substring(e + 1).Trim() : s; float kw = key.Length == 0 ? 0 : Mathf.Max(32, Cap.CalcSize(new GUIContent(key)).x + 18), w = Pick.CalcSize(new GUIContent(t)).x + 4, x = cx - (kw + (kw > 0 ? 12 : 0) + w) * .5f;
            if (kw > 0) { KeyCap(new Rect(x, y, kw, 32), key, c); x += kw + 12; } Glyph(new Rect(x, y - 2, w + 20, 36), t, Pick, Color.white);
        }
        public void Cool(float dt) => toastT -= dt;

        public void Styles()
        {
            if (Big != null) { int sb = Mathf.RoundToInt(27 * NHSettings.Yazi); if (Sub.fontSize != sb) { Sub.fontSize = sb; Pick.fontSize = Mathf.RoundToInt(24 * NHSettings.Yazi); } return; } GUIStyle S(int s, TextAnchor a) { GUIStyle g = new GUIStyle(GUI.skin.label) { fontSize = s, alignment = a, fontStyle = FontStyle.Bold, wordWrap = false, richText = true }; g.normal.textColor = Color.white; g.hover.textColor = Color.white; return g; } Title = S(58, TextAnchor.MiddleLeft); Big = S(38, TextAnchor.MiddleLeft); Mid = S(20, TextAnchor.MiddleLeft); Small = S(15, TextAnchor.MiddleLeft); Center = S(20, TextAnchor.MiddleCenter);
            Font f = Font.CreateDynamicFontFromOSFont(new[] { "Bahnschrift", "Segoe UI Semibold", "Segoe UI", "Arial" }, 26); GUIStyle C(int s, TextAnchor a, bool wrap) { GUIStyle g = S(s, a); g.font = f; g.fontStyle = FontStyle.Normal; g.wordWrap = wrap; return g; } Sub = C(27, TextAnchor.UpperCenter, true); Pick = C(24, TextAnchor.MiddleLeft, false); Cap = C(20, TextAnchor.MiddleCenter, false); fadeX = Fade(true); fadeY = Fade(false);
        }
        public void Box(Rect r, Color c) { Color k = GUI.color; GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = k; }
        public void Text(Rect r, string s, GUIStyle g, Color c) { Color k = GUI.color; if (s.IndexOf('<') < 0) { GUI.color = new Color(0, 0, 0, c.a * .8f); GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), s, g); } GUI.color = c; GUI.Label(r, s, g); GUI.color = k; }
        public bool Button(Rect r, string s) { bool o = r.Contains(Event.current.mousePosition); Box(r, o ? new Color(1f, .1f, .6f, .55f) : new Color(1, 1, 1, .1f)); Text(r, s, Center, Color.white); if (!GUI.Button(r, "", GUIStyle.none)) return false; NHAudio.Play(NHAudio.Sfx.Click); return true; }
        public bool MenuButton(Rect r, string s) { bool o = r.Contains(Event.current.mousePosition); if (o) { Box(r, new Color(1f, .1f, .6f, .28f)); Box(new Rect(r.x, r.y, 5, r.height), Cy); } Text(new Rect(r.x + (o ? 26 : 14), r.y, r.width, r.height), s, Big, o ? Color.white : new Color(.82f, .85f, .95f)); if (!GUI.Button(r, "", GUIStyle.none)) return false; NHAudio.Play(NHAudio.Sfx.Click); return true; }

        private void OnGUI() { Styles(); float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k, H = 1080f; if (!done) Loading(W, H); else if (!hidden) { if (MapOpen) map.Draw(W, H, this); else if (!NHSiberSistem.Acik && !NHLootSystem.Open && !NHTelefon.Acik) Game(W, H, k); } GUI.matrix = m0; }

        private void Loading(float W, float H)
        {
            if (kapak != null) { GUI.DrawTexture(new Rect(0, 0, W, H), kapak, ScaleMode.ScaleAndCrop); for (int i = 0; i < 24; i++) Box(new Rect(0, H - 260 + i * 11, W, 11), new Color(.01f, .008f, .02f, i / 24f * .92f)); Rect c = new Rect(W * .5f - 520, H - 96, 1040, 8); Box(c, new Color(1, 1, 1, .16f)); Box(new Rect(c.x, c.y, c.width * Mathf.Clamp01(loading), 8), Ye); Text(new Rect(c.x, c.y + 16, 700, 30), loadingText, Small, Cy); Text(new Rect(c.x, c.y - 52, c.width, 40), ipucu, Mid, Color.white); return; }
            Box(new Rect(0, 0, W, H), new Color(.012f, .008f, .03f, 1)); if (art != null) { Color c = GUI.color; GUI.color = new Color(1, 1, 1, .2f); GUI.DrawTexture(new Rect(0, 0, W, H), art, ScaleMode.ScaleAndCrop); GUI.color = c; } float w = 620, x = (W - w) * .5f; Text(new Rect(x, H * .38f, w, 76), "<color=#ff1a99>NEON</color> <color=#1ae6ff>HORIZON</color>", Title, Color.white); Text(new Rect(x + 3, H * .45f, w, 36), "İSTANBUL 2077", Mid, Color.white); Rect r = new Rect(x, H * .55f, w, 8); Box(r, new Color(1, 1, 1, .12f)); Box(new Rect(r.x, r.y, w * Mathf.Clamp01(loading), 8), Mg); Text(new Rect(r.x, r.y + 14, w, 30), loadingText, Small, Cy);
        }

        // Her karede yeniden yazı kurmamak için son değerler
        private long paraS = long.MinValue; private string paraY = ""; private int hizS = -1, yolS = int.MinValue; private string hizY = "", yolY = "", yolK = ""; private GUIStyle buyukSag;
        private static readonly string[] Yardim = { "WASD  yürü / sür     Shift  koş / turbo", "E  bin - in, araba al     V  kamera", "M  harita ve yol tarifi     X  eğil / kay", "C  sohbet et     P  telefon", "Q  şarkı     G  korna     F  far", "1-9  silah    Sol tık ateş    Sağ tık nişan", "R  şarjör (silahsızken yağmur)", "I  çanta     K  gelişim     O  fotoğraf", "J  iş al     Esc  menü     H  bu kutu" };
        private void Game(float W, float H, float k)
        {
            bool talk = player.social != null && player.social.Open; Rect r = new Rect(26, 24, 220, 220); if (map.Mini != null) GUI.DrawTexture(r, map.Mini); float yaw = NHSettings.RotateMap ? (player.Vehicle != null ? player.Vehicle.transform.eulerAngles.y : player.Yaw) : 0, a = -yaw * Mathf.Deg2Rad; Vector2 d = new Vector2(Mathf.Sin(a), -Mathf.Cos(a)); const float s = 107; Text(new Rect(r.center.x + d.x * s - 20, r.center.y + d.y * s - 12, 40, 24), "K", Center, Mg);
            if (map.HasTarget)
            {
                float l = map.RouteLength > 0 ? map.RouteLength : Vector2.Distance(map.Target, new Vector2(player.WorldPos.x, player.WorldPos.z)); int y10 = l > 950 ? 100000 + Mathf.RoundToInt(l / 100f) : Mathf.RoundToInt(l / 10f) * 10; if (y10 != yolS) { yolS = y10; yolY = "Hedef  " + (l > 950 ? (l / 1000f).ToString("0.0") + " km" : y10 + " m"); yolK = yolY.Substring(7); } string t = yolK; Glyph(new Rect(r.x, r.yMax + 4, r.width, 28), yolY, Cap, Mg); Vector3 w = NHWorld.Ground(map.Target.x, map.Target.y, 4f); w.y = Mathf.Max(w.y, 4f); Vector3 sp = cam.WorldToScreenPoint(w); if (sp.z > 5f) { Vector2 q = new Vector2(sp.x / k, H - sp.y / k); if (q.x > 40 && q.x < W - 40 && q.y > 40 && q.y < H - 40) { Box(new Rect(q.x - 1.5f, q.y - 46, 3, 40), Mg); Box(new Rect(q.x - 6, q.y - 58, 12, 12), Mg); Text(new Rect(q.x - 60, q.y - 88, 120, 26), t, Center, Color.white); } }
            }
            if (paraS != NHSave.Money) { paraS = NHSave.Money; paraY = NHSave.TL(paraS); } Rect p = new Rect(W - 330, 26, 302, 158); Box(p, Bg); Box(new Rect(p.x, p.y, 4, p.height), Cy); Text(new Rect(p.x + 18, p.y + 6, 270, 34), atmo.Clock + (atmo.Fast ? "  »» HIZLI" : ""), Mid, Color.white); Text(new Rect(p.x + 18, p.y + 38, 270, 26), zone, Small, Cy); Text(new Rect(p.x + 18, p.y + 62, 270, 26), street, Small, new Color(.85f, .9f, 1f)); Text(new Rect(p.x + 18, p.y + 86, 270, 26), atmo.Weather, Small, Mg); Text(new Rect(p.x + 18, p.y + 116, 270, 32), paraY, Mid, new Color(.5f, 1f, .6f));
            if (player.Vehicle != null) { int hz = Mathf.RoundToInt(player.SpeedKmh); if (hz != hizS) { hizS = hz; hizY = hz.ToString(); } Rect v = new Rect(W - 260, H - 118, 232, 90); Box(v, Bg); Box(new Rect(v.x, v.yMax - 4, v.width * Mathf.Clamp01(player.SpeedKmh / 220f), 4), Mg); Text(new Rect(v.x + 24, v.y + 10, 130, 60), hizY, Title, Color.white); Text(new Rect(v.x + 160, v.y + 24, 70, 40), "km/s", Small, Cy); }
            if (player.Prompt.Length > 0 && !talk) Hint(W * .5f, H * .72f, player.Prompt, Cy);
            if (zoneT > 0) { if (buyukSag == null || buyukSag.fontSize != Big.fontSize || buyukSag.font != Big.font) buyukSag = new GUIStyle(Big) { alignment = TextAnchor.MiddleRight }; float f = Mathf.Clamp01(zoneT) * Mathf.Clamp01((4.5f - zoneT) * 2f); Text(new Rect(W - 640, H - 200, 612, 60), zone, buyukSag, new Color(1, 1, 1, f)); Box(new Rect(W - 28 - 260 * f, H - 142, 260 * f, 3), new Color(Mg.r, Mg.g, Mg.b, f)); } if (toastT > 0) Text(new Rect(0, H * (talk ? .14f : .64f), W, 40), toast, Center, new Color(1, .8f, .3f, Mathf.Clamp01(toastT)));
            if (help && !talk) { string[] L = Yardim; Rect b = new Rect(28, 292, 370, L.Length * 26 + 18); Box(b, Bg); Box(new Rect(b.x, b.y, 4, b.height), Mg); for (int i = 0; i < L.Length; i++) Text(new Rect(b.x + 18, b.y + 9 + i * 26, 350, 25), L[i], Small, Color.white); }
        }
    }
}
