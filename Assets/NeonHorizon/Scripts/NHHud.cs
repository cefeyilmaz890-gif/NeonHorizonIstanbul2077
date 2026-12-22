using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Oyun içi HUD, yükleme ekranı ve ortak arayüz parçaları.</summary>
    public class NHHud : MonoBehaviour
    {
        public NHPlayer player; public NHAtmosphere atmo; public NHMap map; public Camera cam; public float loading; public string loadingText = ""; public bool done, hidden; public bool MapOpen { get; private set; } public System.Action<Vector3> onTravel; public bool help = true;
        private Texture2D art; public GUIStyle Title, Big, Mid, Small, Center; private string zone = "", street = ""; private float stT; private float zoneT, helpT = 12f; private static string toast = ""; private static float toastT;
        public static readonly Color Cy = new Color(.1f, .9f, 1f), Mg = new Color(1f, .1f, .6f), Bg = new Color(.02f, .015f, .05f, .74f);
        public static void Toast(string s) { toast = s; toastT = 3.5f; }
        private void Awake() { art = Resources.Load<Texture2D>("NeonHorizon/NH_Map"); toastT = 0; }

        public void Tick(float dt)
        {
            if (NHInput.Down(NHKey.M)) { if (MapOpen) CloseMap(); else OpenMap(); } else if (MapOpen && NHInput.Down(NHKey.Esc)) CloseMap(); if (NHInput.Down(NHKey.H)) { help = !help; helpT = 1e9f; } if (help && helpT < 1e8f && (helpT -= dt) < 0) help = false; toastT -= dt; if ((stT -= dt) < 0) { stT = .4f; street = NHVenues.StreetAt(player.WorldPos); } zoneT -= dt; string z = NHWorld.DistrictName(player.WorldPos); if (z != zone) { zone = z; zoneT = 4.5f; }
        }
        public void OpenMap() { MapOpen = true; player.Frozen = true; Time.timeScale = 0; NHInput.Lock(false); map.Open(); NHAudio.Play(NHAudio.Sfx.Click); }
        public void CloseMap() { MapOpen = false; player.Frozen = false; Time.timeScale = 1; NHInput.Lock(true); }

        public void Styles()
        {
            if (Big != null) return; GUIStyle S(int s, TextAnchor a) { GUIStyle g = new GUIStyle(GUI.skin.label) { fontSize = s, alignment = a, fontStyle = FontStyle.Bold, wordWrap = false, richText = true }; g.normal.textColor = Color.white; g.hover.textColor = Color.white; return g; } Title = S(58, TextAnchor.MiddleLeft); Big = S(38, TextAnchor.MiddleLeft); Mid = S(20, TextAnchor.MiddleLeft); Small = S(15, TextAnchor.MiddleLeft); Center = S(20, TextAnchor.MiddleCenter);
        }
        public void Box(Rect r, Color c) { Color k = GUI.color; GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = k; }
        public void Text(Rect r, string s, GUIStyle g, Color c) { Color k = GUI.color; if (s.IndexOf('<') < 0) { GUI.color = new Color(0, 0, 0, c.a * .8f); GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), s, g); } GUI.color = c; GUI.Label(r, s, g); GUI.color = k; }
        public bool Button(Rect r, string s) { bool o = r.Contains(Event.current.mousePosition); Box(r, o ? new Color(1f, .1f, .6f, .55f) : new Color(1, 1, 1, .1f)); Text(r, s, Center, Color.white); if (!GUI.Button(r, "", GUIStyle.none)) return false; NHAudio.Play(NHAudio.Sfx.Click); return true; }
        public bool MenuButton(Rect r, string s) { bool o = r.Contains(Event.current.mousePosition); if (o) { Box(r, new Color(1f, .1f, .6f, .28f)); Box(new Rect(r.x, r.y, 5, r.height), Cy); } Text(new Rect(r.x + (o ? 26 : 14), r.y, r.width, r.height), s, Big, o ? Color.white : new Color(.82f, .85f, .95f)); if (!GUI.Button(r, "", GUIStyle.none)) return false; NHAudio.Play(NHAudio.Sfx.Click); return true; }

        private void OnGUI() { Styles(); float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k, H = 1080f; if (!done) Loading(W, H); else if (!hidden) { if (MapOpen) map.Draw(W, H, this); else Game(W, H, k); } GUI.matrix = m0; }

        private void Loading(float W, float H)
        {
            Box(new Rect(0, 0, W, H), new Color(.012f, .008f, .03f, 1)); if (art != null) { Color c = GUI.color; GUI.color = new Color(1, 1, 1, .2f); GUI.DrawTexture(new Rect(0, 0, W, H), art, ScaleMode.ScaleAndCrop); GUI.color = c; } float w = 620, x = (W - w) * .5f; Text(new Rect(x, H * .38f, w, 76), "<color=#ff1a99>NEON</color> <color=#1ae6ff>HORIZON</color>", Title, Color.white); Text(new Rect(x + 3, H * .45f, w, 36), "İSTANBUL 2077", Mid, Color.white); Rect r = new Rect(x, H * .55f, w, 8); Box(r, new Color(1, 1, 1, .12f)); Box(new Rect(r.x, r.y, w * Mathf.Clamp01(loading), 8), Mg); Text(new Rect(r.x, r.y + 14, w, 30), loadingText, Small, Cy);
        }

        private void Game(float W, float H, float k)
        {
            Rect r = new Rect(28, H - 238, 320, 210); Box(new Rect(r.x - 3, r.y - 3, r.width + 6, r.height + 6), new Color(.02f, .015f, .05f, .95f)); if (map.Mini != null) GUI.DrawTexture(r, map.Mini); Box(new Rect(r.x - 3, r.yMax, r.width + 6, 3), Mg); float yaw = NHSettings.RotateMap ? (player.Vehicle != null ? player.Vehicle.transform.eulerAngles.y : player.Yaw) : 0, a = -yaw * Mathf.Deg2Rad; Vector2 d = new Vector2(Mathf.Sin(a), -Mathf.Cos(a)); float s = Mathf.Min(148f / Mathf.Max(.01f, Mathf.Abs(d.x)), 93f / Mathf.Max(.01f, Mathf.Abs(d.y))); Text(new Rect(r.center.x + d.x * s - 20, r.center.y + d.y * s - 12, 40, 24), "K", Center, Mg);
            if (map.HasTarget)
            {
                float l = map.RouteLength > 0 ? map.RouteLength : Vector2.Distance(map.Target, new Vector2(player.WorldPos.x, player.WorldPos.z)); string t = l > 950 ? (l / 1000f).ToString("0.0") + " km" : Mathf.RoundToInt(l / 10f) * 10 + " m"; Rect b = new Rect(r.x, r.y - 42, 170, 34); Box(b, Bg); Box(new Rect(b.x, b.y, 4, b.height), Mg); Text(new Rect(b.x + 14, b.y, 150, 34), "Hedef  " + t, Small, Color.white); Vector3 w = NHWorld.Ground(map.Target.x, map.Target.y, 4f); w.y = Mathf.Max(w.y, 4f); Vector3 sp = cam.WorldToScreenPoint(w); if (sp.z > 5f) { Vector2 q = new Vector2(sp.x / k, H - sp.y / k); if (q.x > 40 && q.x < W - 40 && q.y > 40 && q.y < H - 40) { Box(new Rect(q.x - 1.5f, q.y - 46, 3, 40), Mg); Box(new Rect(q.x - 6, q.y - 58, 12, 12), Mg); Text(new Rect(q.x - 60, q.y - 88, 120, 26), t, Center, Color.white); } }
            }
            Rect p = new Rect(W - 330, 26, 302, 158); Box(p, Bg); Box(new Rect(p.x, p.y, 4, p.height), Cy); Text(new Rect(p.x + 18, p.y + 6, 270, 34), atmo.Clock + (atmo.Fast ? "  »» HIZLI" : ""), Mid, Color.white); Text(new Rect(p.x + 18, p.y + 38, 270, 26), zone, Small, Cy); Text(new Rect(p.x + 18, p.y + 62, 270, 26), street, Small, new Color(.85f, .9f, 1f)); Text(new Rect(p.x + 18, p.y + 86, 270, 26), atmo.Weather, Small, Mg); Text(new Rect(p.x + 18, p.y + 116, 270, 32), NHSave.TL(NHSave.Money), Mid, new Color(.5f, 1f, .6f));
            if (player.Vehicle != null) { Rect v = new Rect(W - 260, H - 118, 232, 90); Box(v, Bg); Box(new Rect(v.x, v.yMax - 4, v.width * Mathf.Clamp01(player.SpeedKmh / 220f), 4), Mg); Text(new Rect(v.x + 24, v.y + 10, 130, 60), Mathf.RoundToInt(player.SpeedKmh).ToString(), Title, Color.white); Text(new Rect(v.x + 160, v.y + 24, 70, 40), "km/s", Small, Cy); }
            if (player.Prompt.Length > 0) { Rect q = new Rect(W * .5f - 150, H * .72f, 300, 44); Box(q, Bg); Box(new Rect(q.x, q.yMax - 3, q.width, 3), Cy); Text(q, player.Prompt, Center, Color.white); }
            if (zoneT > 0) { float f = Mathf.Clamp01(zoneT) * Mathf.Clamp01((4.5f - zoneT) * 2f); Text(new Rect(W - 640, H - 200, 612, 60), zone, new GUIStyle(Big) { alignment = TextAnchor.MiddleRight }, new Color(1, 1, 1, f)); Box(new Rect(W - 28 - 260 * f, H - 142, 260 * f, 3), new Color(Mg.r, Mg.g, Mg.b, f)); } if (toastT > 0) Text(new Rect(0, H * .64f, W, 40), toast, Center, new Color(1, .8f, .3f, Mathf.Clamp01(toastT)));
            if (help) { string[] L = { "WASD  yürü / sür     Shift  koş / turbo", "E  bin - in, araba al     V  kamera", "M  harita ve yol tarifi", "C  sohbet et     P  telefon", "Q  şarkı     G  korna     F  far", "1-9  silah    Sol tık ateş    Sağ tık nişan", "R  şarjör (silahsızken yağmur)", "Esc  menü     H  bu kutuyu aç / kapat" }; Rect b = new Rect(28, 26, 370, L.Length * 26 + 18); Box(b, Bg); Box(new Rect(b.x, b.y, 4, b.height), Mg); for (int i = 0; i < L.Length; i++) Text(new Rect(b.x + 18, b.y + 9 + i * 26, 350, 25), L[i], Small, Color.white); }
        }
    }
}
