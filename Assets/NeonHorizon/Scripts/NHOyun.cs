using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Ejutsu'daki oyunların ekranı: yarış koltuğu, 5v5 maç, gece dalgaları. Kurallar NHOyunMantik'te.</summary>
    public class NHOyun : MonoBehaviour
    {
        private static NHOyun me; public static bool Acik => me != null; private NHHud hud; private int tur; private NHArena a; private NHPist y; private long odul; private bool son, yeniRekor; private float bas = 3, parla, isabet; private Vector2 fare = new Vector2(20, 10); private bool ates;
        private static readonly string[] Ad = { "BOĞAZ GECE YARIŞI", "NEON KAPI 5v5", "GECE VARDİYASI" }, Tus = { "W gaz, S fren, A ve D direksiyon. Süre bitmeden finişe var.", "WASD yürü, fareyle nişan al, sol tıkla ateş et. 40 vuruşa ilk ulaşan kazanır.", "WASD yürü, fareyle nişan al, sol tıkla ateş et. Dalgalara dayanabildiğin kadar dayan." }; private static readonly long[] Bedel = { 80, 100, 60 };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;
        public static string Yazi(int t) => t == 0 ? "[E] Yarış oyna (80 TL)" : t == 1 ? "[E] 5v5 maça gir (100 TL)" : "[E] Bilgisayara otur (60 TL)";
        public static void Ac(NHHud h, int t) { if (me != null || !NHSave.Pay(Bedel[t])) return; me = new GameObject("Oyun").AddComponent<NHOyun>(); me.hud = h; me.tur = t; me.Yeni(); }
        public static void Kapat() { if (me == null) return; Destroy(me.gameObject); me = null; } private void OnDestroy() { if (me == this) me = null; }
        private void Yeni() { int s = Random.Range(1, 1 << 30); a = tur == 0 ? null : new NHArena(tur == 2, s); y = tur == 0 ? new NHPist(s) : null; son = yeniRekor = false; bas = 3; odul = 0; ates = false; parla = isabet = 0; }
        private int Rekor { get => PlayerPrefs.GetInt("NH_oyun_" + tur, 0); set => PlayerPrefs.SetInt("NH_oyun_" + tur, value); }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f); parla = Mathf.Max(0, parla - dt * 3); isabet = Mathf.Max(0, isabet - dt * 4); if (son) return; if (bas > 0) { int o = Mathf.CeilToInt(bas); bas -= dt; if (Mathf.CeilToInt(bas) != o) NHAudio.Play(NHAudio.Sfx.Click, .6f, bas <= 0 ? 1.6f : 1); return; }
            Vector2 m = NHInput.Move;
            if (tur == 0) { y.Adim(m.x, m.y, dt); if (y.carpti) { parla = 1; NHAudio.Play(NHAudio.Sfx.Crash, .35f, 1.2f); } if (y.bitti) Bitti(y.Kazandi, (int)y.yol, y.Kazandi ? 220 : 0); return; }
            int once = a.mermi.Count; a.Adim(new Vector2(m.x, -m.y), fare, ates, dt); if (ates && a.mermi.Count > once) NHAudio.Play(NHAudio.Sfx.Shot, .1f, 1.7f); if (a.vuruldu) parla = 1; if (a.vurdu) { isabet = 1; NHAudio.Play(NHAudio.Sfx.Click, .7f, 1.5f); }
            if (a.bitti) { if (tur == 1) Bitti(a.skor[0] > a.skor[1], a.Ben.vur, a.skor[0] > a.skor[1] ? 250 : 0); else Bitti(a.dalga >= 5, a.skor[0], Mathf.Min(400, a.skor[0] * 4)); }
        }
        private bool kazandi; private int puan;
        private void Bitti(bool k, int p, long o) { son = true; kazandi = k; puan = p; odul = o; if (o > 0) NHSave.Earn(o); if (p > Rekor) { Rekor = p; yeniRekor = true; } NHAudio.Play(NHAudio.Sfx.Arrive, .7f, k ? 1.2f : .7f); }

        private void OnGUI()
        {
            if (hud == null || !hud.done) return; hud.Styles(); GUI.depth = -5; float k = Screen.height / 1080f; Matrix4x4 m = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k; Rect e = new Rect(W * .5f - 800, 130, 1600, 800); Event ev = Event.current;
            fare = (ev.mousePosition - e.position) / 40f; if (ev.type == EventType.MouseDown && ev.button == 0) ates = true; else if (ev.rawType == EventType.MouseUp && ev.button == 0) ates = false;
            hud.Box(new Rect(e.x - 24, 40, e.width + 48, 1000), new Color(.01f, .008f, .025f, .97f)); hud.Box(new Rect(e.x - 24, 40, e.width + 48, 4), NHHud.Mg); hud.Text(new Rect(e.x, 56, 700, 50), Ad[tur], hud.Big, Color.white); GUI.BeginGroup(e); if (ev.type == EventType.Repaint) { if (tur == 0) Pist(); else Arena(); if (parla > 0) hud.Box(new Rect(0, 0, 1600, 800), new Color(1, .1f, .2f, parla * .22f)); } GUI.EndGroup();
            hud.Text(new Rect(e.x + 720, 62, 880, 40), tur == 0 ? "Süre " + y.sure.ToString("0") + "    Hız " + (y.hiz * 3.6f).ToString("0") + " km/s    Finişe " + Mathf.Max(0, NHPist.Hedef - y.yol).ToString("0") + " m" : tur == 1 ? "Siz " + a.skor[0] + " - " + a.skor[1] + " Rakip    Süre " + a.sure.ToString("0") + "    Can " + a.Ben.can.ToString("0") : "Dalga " + a.dalga + "    Vuruş " + a.skor[0] + "    Can " + a.Ben.can.ToString("0"), hud.Mid, NHHud.Cy);
            hud.Text(new Rect(e.x, 950, 1100, 36), Tus[tur] + "    Rekor: " + Rekor + (tur == 0 ? " m" : " vuruş"), hud.Small, new Color(.7f, .75f, .9f)); if (hud.Button(new Rect(e.xMax - 220, 945, 220, 44), "KALK (Esc)")) { GUI.matrix = m; NHPlayerKapat(); return; }
            if (!son && bas > 0) hud.Text(new Rect(e.x, e.y + 330, e.width, 90), Mathf.CeilToInt(bas).ToString(), hud.Title, NHHud.Ye);
            if (son)
            {
                Rect c = new Rect(W * .5f - 330, 370, 660, 290); hud.Box(c, new Color(.02f, .015f, .05f, .96f)); hud.Box(new Rect(c.x, c.y, c.width, 4), kazandi ? NHHud.Cy : NHHud.Mg); hud.Text(new Rect(c.x + 34, c.y + 24, 600, 54), kazandi ? "KAZANDIN" : tur == 2 ? "VARDİYA BİTTİ" : "KAYBETTİN", hud.Big, Color.white);
                hud.Text(new Rect(c.x + 34, c.y + 88, 600, 36), (tur == 0 ? puan + " m yol, " + y.kaza + " kaza" : tur == 1 ? "Skor " + a.skor[0] + " - " + a.skor[1] + ", senin vuruşun " + puan : a.dalga + ". dalga, " + puan + " vuruş") + (yeniRekor ? ".  Yeni rekor!" : ""), hud.Mid, NHHud.Cy); hud.Text(new Rect(c.x + 34, c.y + 130, 600, 36), odul > 0 ? "Ödül: " + NHSave.TL(odul) : "Bu sefer ödül yok", hud.Mid, NHHud.Ye);
                if (hud.Button(new Rect(c.x + 34, c.y + 206, 280, 50), "TEKRAR  (" + NHSave.TL(Bedel[tur]) + ")") && NHSave.Pay(Bedel[tur])) Yeni(); if (hud.Button(new Rect(c.x + 346, c.y + 206, 280, 50), "KALK")) { GUI.matrix = m; NHPlayerKapat(); return; }
            }
            GUI.matrix = m;
        }
        /// <summary>Kapanış dükkân menüsünün üstünden geçer; fare ve hareket kilidi orada açılır.</summary>
        private void NHPlayerKapat() { NHShop s = FindAnyObjectByType<NHShop>(); if (s != null) s.Close(); else Kapat(); }

        private void B(float x, float y_, float w, float h, Color c) => hud.Box(new Rect(x, y_, w, h), c);
        private void Arena()
        {
            B(0, 0, 1600, 800, new Color(.025f, .03f, .06f)); for (int i = 1; i < 20; i++) B(i * 80, 0, 1, 800, new Color(.1f, .3f, .45f, .22f)); for (int i = 1; i < 10; i++) B(0, i * 80, 1600, 1, new Color(.1f, .3f, .45f, .22f)); if (tur == 1) { B(0, 0, 130, 800, new Color(.1f, .8f, 1, .06f)); B(1470, 0, 130, 800, new Color(1, .2f, .3f, .06f)); }
            foreach (Rect d in NHArena.Duvar) { Color c = tur == 2 ? new Color(.65f, .3f, 1) : d.center.x < 19 ? NHHud.Cy : d.center.x > 21 ? new Color(1, .25f, .3f) : NHHud.Ye; B(d.x * 40, d.y * 40, d.width * 40, d.height * 40, c); B(d.x * 40 + 3, d.y * 40 + 3, d.width * 40 - 6, d.height * 40 - 6, new Color(.07f, .075f, .12f)); B(d.x * 40 + 3, d.y * 40 + 3, d.width * 40 - 6, 8, new Color(.16f, .17f, .26f)); }
            foreach (NHArena.Mermi q in a.mermi) { Color c = q.takim == 0 ? NHHud.Cy : new Color(1, .35f, .3f); for (int i = 0; i < 4; i++) { Vector2 p = (q.p - q.v * (i * .006f)) * 40; float s = 7 - i * 1.4f; c.a = 1 - i * .22f; B(p.x - s / 2, p.y - s / 2, s, s, c); } }
            foreach (NHArena.Er e in a.er)
            {
                if (!e.Sag) continue; bool ben = e == a.Ben; Vector2 p = e.p * 40; Color c = ben ? NHHud.Ye : e.takim == 0 ? NHHud.Cy : e.dron ? new Color(1, .2f, .75f) : new Color(1, .25f, .3f); float r = e.dron ? 11 : 15;
                for (int i = 1; i <= 5; i++) { Vector2 g = p + e.bak * (r + i * 4 - 4); if (!e.dron) B(g.x - 3, g.y - 3, 6, 6, new Color(.75f, .78f, .85f)); } B(p.x - r, p.y - r + 4, r * 2, r * 2 - 8, c); B(p.x - r + 4, p.y - r, r * 2 - 8, r * 2, c); B(p.x - r * .5f, p.y - r * .5f, r, r, new Color(.04f, .04f, .08f)); if (e.dron) B(p.x - 3, p.y - 3, 6, 6, Color.white);
                B(p.x - 18, p.y - r - 12, 36, 4, new Color(0, 0, 0, .7f)); B(p.x - 18, p.y - r - 12, 36 * e.can / (e.dron ? 45 : tur == 2 && !ben ? 70 : 100), 4, c);
            }
            Vector2 f = fare * 40; Color n = isabet > 0 ? Color.white : NHHud.Ye; B(f.x - 14, f.y - 1, 9, 2, n); B(f.x + 5, f.y - 1, 9, 2, n); B(f.x - 1, f.y - 14, 2, 9, n); B(f.x - 1, f.y + 5, 2, 9, n); if (!a.Ben.Sag && tur == 1) hud.Text(new Rect(0, 350, 1600, 60), "Vuruldun. " + Mathf.Max(0, a.Ben.dogus).ToString("0.0") + " sn sonra dönüyorsun", hud.Center, Color.white);
        }
        private static readonly Color[] Boya = { new Color(.9f, .15f, .2f), new Color(.95f, .75f, .1f), new Color(.2f, .5f, .95f), new Color(.85f, .87f, .9f), new Color(.45f, .2f, .75f) };
        private void Pist()
        {
            const float U = 330;   // ufuk çizgisi
            float sal = y.sars > 0 ? Mathf.Sin(y.sars * 70) * 9 : 0; for (int i = 0; i < 11; i++) B(0, i * 30, 1600, 30, Color.Lerp(new Color(.02f, .015f, .09f), new Color(.4f, .08f, .32f), i / 10f)); float kay = -NHPist.Viraj(y.yol) * 90;
            for (int i = -1; i < 30; i++) { float h = 40 + Mathf.Abs(Mathf.Sin(i * 12.9898f) * 43758.5f % 1) * 130, x = i * 60 + kay; B(x, U - h, 52, h, new Color(.03f, .025f, .08f)); for (int j = 0; j < 5; j++) if ((i * 7 + j * 3) % 4 != 0) B(x + 8 + (j % 2) * 20, U - h + 12 + j * 22, 8, 6, (i + j) % 3 == 0 ? new Color(.1f, .8f, .9f, .7f) : new Color(1, .75f, .35f, .7f)); }
            // Yol: yakından ufka yatay şeritler; viraj, uzaklığın karesiyle kayar.
            float vir = NHPist.Viraj(y.yol + 60); float Mer(float d) => 800 + sal - y.x * .95f * 5580 / (d + 7.66f) + vir * d * d * .0045f * Mathf.Min(1, 160 / (d + 40)); float En(float d) => 5580 / (d + 7.66f); float Yer(float d) => U + 3600 / (d + 7.66f);
            const int N = 84; for (int i = N - 1; i >= 0; i--)
            {
                float d0 = Der(i / (float)N), d1 = Der((i + 1) / (float)N), y0 = Yer(d1), y1 = Yer(d0), d = (d0 + d1) * .5f, c = Mer(d), w = En(d), h = Mathf.Max(1, y1 - y0 + 1); bool cift = Mathf.FloorToInt((y.yol + d) / 12) % 2 == 0;
                B(0, y0, 1600, h, cift ? new Color(.03f, .05f, .08f) : new Color(.02f, .035f, .06f)); B(c - w, y0, w * 2, h, cift ? new Color(.12f, .12f, .16f) : new Color(.1f, .1f, .14f)); float k = Mathf.Max(1.5f, w * .03f); B(c - w, y0, k, h, NHHud.Mg); B(c + w - k, y0, k, h, NHHud.Cy); if (cift) foreach (float s in new[] { -.33f, .33f }) B(c + w * s - k * .25f, y0, k * .5f, h, new Color(.9f, .9f, .85f, .8f)); float fin = NHPist.Hedef - y.yol; if (fin > d0 && fin <= d1 + 3) B(c - w, y0, w * 2, h + 2, Color.white);
            }
            for (int i = y.araba.Count - 1; i >= 0; i--) { NHPist.Araba q = y.araba[i]; float d = q.z - y.yol; if (d < 1 || d > 400) continue; float w = En(d) * .2f; Araba(Mer(d) + q.x * En(d) * .95f, Yer(d), w * 2, Boya[q.renk], false); }
            Araba(800 + sal, 775, 300, NHHud.Mg, NHInput.Move.y < 0);
        }
        private static float Der(float t) => 3600 / Mathf.Lerp(470, 9, t) - 7.66f;
        /// <summary>Arkadan görünen araba; x orta, y tekerin yere değdiği çizgi.</summary>
        private void Araba(float x, float yer, float w, Color c, bool fren)
        {
            float h = w * .5f; Color k = c * .55f; k.a = 1; B(x - w * .5f, yer - h * .08f, w, h * .1f, new Color(0, 0, 0, .55f)); B(x - w * .46f, yer - h * .24f, w * .16f, h * .24f, Color.black); B(x + w * .3f, yer - h * .24f, w * .16f, h * .24f, Color.black); B(x - w * .5f, yer - h * .62f, w, h * .46f, c); B(x - w * .5f, yer - h * .28f, w, h * .12f, k); B(x - w * .38f, yer - h, w * .76f, h * .4f, k); B(x - w * .33f, yer - h * .94f, w * .66f, h * .3f, new Color(.06f, .1f, .16f));
            Color s = fren ? new Color(1, .3f, .25f) : new Color(.75f, .05f, .08f); B(x - w * .47f, yer - h * .54f, w * .2f, h * .1f, s); B(x + w * .27f, yer - h * .54f, w * .2f, h * .1f, s); B(x - w * .12f, yer - h * .42f, w * .24f, h * .11f, new Color(.9f, .9f, .92f));
        }
    }
}
