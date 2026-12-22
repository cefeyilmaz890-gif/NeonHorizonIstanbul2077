using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Ana menü, duraklatma, ayarlar ve kontroller ekranı.</summary>
    public class NHMenu : MonoBehaviour
    {
        public enum Page { None, Main, Pause, Settings, Controls } public Page page = Page.None; public NHHud hud; public NeonHorizonGame game; private Page back = Page.Main; private int tab; private float t;
        public void Show(Page p) { page = p; t = 0; }
        private void Update() { t += Time.unscaledDeltaTime; if (page != Page.Settings && page != Page.Controls || !NHInput.Down(NHKey.Esc)) return; Close(); }
        public bool ClosedThisFrame { get; private set; } private void LateUpdate() => ClosedThisFrame = false;
        private void Close() { if (page == Page.Settings) { NHSettings.Save(); game.ApplySettings(); } ClosedThisFrame = true; Show(back); }

        private void OnGUI()
        {
            if (page == Page.None || !hud.done) return; hud.Styles(); GUI.depth = -10; float k = Screen.height / 1080f; Matrix4x4 m = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k, H = 1080, a = Mathf.Clamp01(t * 4f);
            hud.Box(new Rect(0, 0, W, H), new Color(.01f, .006f, .03f, (page == Page.Main ? .18f : .55f) * a)); hud.Box(new Rect(0, 0, 640, H), new Color(.015f, .01f, .04f, .82f * a)); hud.Box(new Rect(640, 0, 3, H), NHHud.Mg); hud.Text(new Rect(80, 120, 560, 70), "<color=#ff1a99>NEON</color> <color=#1ae6ff>HORIZON</color>", hud.Title, Color.white); hud.Text(new Rect(84, 188, 500, 36), "İSTANBUL 2077", hud.Mid, new Color(.8f, .85f, 1f));
            switch (page) { case Page.Main: Main(H); break; case Page.Pause: Pause(H); break; case Page.Settings: Settings(); break; case Page.Controls: Controls(); break; } GUI.matrix = m;
        }
        private bool Item(ref float y, string s) { Rect r = new Rect(80, y, 420, 54); y += 66; return hud.MenuButton(r, s); }
        private void Main(float H)
        {
            float y = 330; if (Item(ref y, "OYNA")) game.Resume(); if (Item(ref y, "AYARLAR")) { back = Page.Main; Show(Page.Settings); } if (Item(ref y, "KONTROLLER")) { back = Page.Main; Show(Page.Controls); } if (Item(ref y, "ÇIKIŞ")) game.Quit(); hud.Text(new Rect(80, H - 70, 540, 30), "Müzik ve sesler bu bilgisayarda kodla üretilir", hud.Small, new Color(.6f, .6f, .75f));
        }
        private void Pause(float H)
        {
            hud.Text(new Rect(80, 262, 400, 40), "DURAKLATILDI", hud.Mid, NHHud.Cy); float y = 330; if (Item(ref y, "DEVAM ET")) game.Resume(); if (Item(ref y, "HARİTA")) { game.Resume(); hud.OpenMap(); } if (Item(ref y, "AYARLAR")) { back = Page.Pause; Show(Page.Settings); } if (Item(ref y, "KONTROLLER")) { back = Page.Pause; Show(Page.Controls); } if (Item(ref y, "ANA MENÜ")) Show(Page.Main); if (Item(ref y, "OYUNDAN ÇIK")) game.Quit();
        }

        private void Row(ref float y, string n, string v) { hud.Text(new Rect(80, y, 320, 28), n, hud.Small, Color.white); hud.Text(new Rect(440, y, 130, 28), v, hud.Small, NHHud.Cy); }
        private float Slide(ref float y, string n, float v, float a, float b, string f, float mul = 1)
        {
            Row(ref y, n, (v * mul).ToString(f)); Rect r = new Rect(80, y + 32, 490, 14); hud.Box(new Rect(r.x, r.y + 4, r.width, 6), new Color(1, 1, 1, .14f)); float q = Mathf.InverseLerp(a, b, v); hud.Box(new Rect(r.x, r.y + 4, r.width * q, 6), NHHud.Mg); hud.Box(new Rect(r.x + r.width * q - 5, r.y - 3, 10, 20), Color.white); v = GUI.HorizontalSlider(new Rect(r.x, r.y - 6, r.width, 26), v, a, b, GUIStyle.none, GUIStyle.none); y += 62; return v;
        }
        private bool Toggle(ref float y, string n, bool v) { Rect r = new Rect(80, y, 490, 34); bool o = r.Contains(Event.current.mousePosition); if (o) hud.Box(r, new Color(1, 1, 1, .06f)); hud.Text(new Rect(80, y + 3, 320, 28), n, hud.Small, Color.white); hud.Box(new Rect(440, y + 7, 46, 20), v ? NHHud.Mg : new Color(1, 1, 1, .15f)); hud.Box(new Rect(v ? 466 : 440, y + 7, 20, 20), Color.white); hud.Text(new Rect(500, y + 3, 80, 28), v ? "Açık" : "Kapalı", hud.Small, NHHud.Cy); y += 44; if (GUI.Button(r, "", GUIStyle.none)) { NHAudio.Play(NHAudio.Sfx.Click); return !v; } return v; }

        private void Settings()
        {
            string[] tabs = { "SES", "GRAFİK", "OYUN" }; for (int i = 0; i < 3; i++) { Rect r = new Rect(80 + i * 166, 254, 156, 40); if (tab == i) hud.Box(new Rect(r.x, r.yMax - 3, r.width, 3), NHHud.Cy); if (hud.Button(r, tabs[i])) tab = i; } float y = 330;
            if (tab == 0) { NHSettings.Master = Slide(ref y, "Ana ses", NHSettings.Master, 0, 1, "0", 100); NHSettings.Music = Slide(ref y, "Müzik", NHSettings.Music, 0, 1, "0", 100); NHSettings.Sfx = Slide(ref y, "Efektler", NHSettings.Sfx, 0, 1, "0", 100); }
            else if (tab == 1)
            {
                NHSettings.Near = Mathf.RoundToInt(Slide(ref y, "Detaylı şehir yarıçapı", NHSettings.Near, 1, 4, "0")); NHSettings.Prop = Mathf.RoundToInt(Slide(ref y, "Küçük obje mesafesi (m)", NHSettings.Prop, 100, 900, "0") / 10f) * 10; NHSettings.Lights = Mathf.RoundToInt(Slide(ref y, "Neon ışık sayısı", NHSettings.Lights, 0, 120, "0")); NHSettings.Cars = Mathf.RoundToInt(Slide(ref y, "Trafik", NHSettings.Cars, 0, 120, "0")); NHSettings.Peds = Mathf.RoundToInt(Slide(ref y, "Yayalar", NHSettings.Peds, 0, 120, "0")); NHSettings.Reflections = Toggle(ref y, "Gerçek zamanlı yansıma", NHSettings.Reflections); NHSettings.VSync = Toggle(ref y, "V-Sync", NHSettings.VSync);
            }
            else { NHSettings.Sens = Slide(ref y, "Fare hassasiyeti", NHSettings.Sens, .2f, 3f, "0.00"); NHSettings.Fov = Slide(ref y, "Görüş açısı", NHSettings.Fov, 50, 90, "0"); NHSettings.Day = Mathf.RoundToInt(Slide(ref y, "Bir gün kaç dakika sürsün", NHSettings.Day, 2, 120, "0")); NHSettings.InvertY = Toggle(ref y, "Dikey bakışı ters çevir", NHSettings.InvertY); NHSettings.RotateMap = Toggle(ref y, "Mini harita dönsün", NHSettings.RotateMap); }
            if (hud.Button(new Rect(80, 900, 236, 46), "KAYDET VE DÖN")) Close(); if (page == Page.Settings && hud.Button(new Rect(334, 900, 236, 46), "VARSAYILAN")) { NHSettings.Reset(); game.LoadSettings(); }
        }
        private void Controls()
        {
            string[] L = { "WASD", "Yürü / sür", "Fare", "Etrafa bak", "Shift", "Koş / turbo", "Space", "Zıpla / el freni", "X", "Eğil (koşarken: kay)", "E", "Araca bin - in, araba al", "M", "Harita", "V", "1. / 3. şahıs", "F", "Fener / far", "G", "Korna", "Q", "Sonraki şarkı", "1 - 9", "Silah (sol tık ateş, sağ tık nişan, R şarjör)", "N", "Sonraki saat dilimi", "T", "Zamanı hızlandır", "R", "Yağmur aç / kapat", "H", "Yardım kutusu", "Esc", "Duraklat" }; float y = 250; for (int i = 0; i < L.Length; i += 2) { hud.Box(new Rect(80, y + 2, 92, 30), new Color(1, 1, 1, .08f)); hud.Text(new Rect(92, y, 90, 34), L[i], hud.Small, NHHud.Cy); hud.Text(new Rect(196, y, 380, 34), L[i + 1], hud.Small, Color.white); y += 36; } if (hud.Button(new Rect(80, 900, 236, 46), "GERİ")) Close();
        }
    }
}
