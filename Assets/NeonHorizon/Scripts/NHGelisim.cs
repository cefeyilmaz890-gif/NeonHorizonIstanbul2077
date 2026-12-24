using UnityEngine;

namespace NeonHorizon
{
    public enum NHDal { Kavga, Surus, Teknik, Muhabbet }
    /// <summary>Ceyhun yaptıkça gelişir: dövüşen dövüşte, süren direksiyonda ustalaşır. Her dal 0-10; etkileri anında işler. K tuşu paneli açar.</summary>
    public class NHGelisim : MonoBehaviour
    {
        public const int EnCok = 10; private static NHGelisim me; private NHPlayer pl; private NHHud hud; private bool acik; private float yaz, drift, eskiGrip = -1; private NHVehicle eskiArac; private static bool kirli;
        private static readonly string[] Ad = { "KAVGA", "SÜRÜŞ", "TEKNİK", "MUHABBET" }, Alt = { "Çatışmada düşman indirdikçe", "Hızlı sürdükçe, drift attıkça", "Hackledikçe, ganimet açtıkça", "Konuştukça, mahalleye karıştıkça" }; private static readonly Color[] Renk = { new Color(1f, .3f, .35f), new Color(1f, .7f, .2f), new Color(.2f, .9f, 1f), new Color(.6f, 1f, .5f) };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { me = null; kirli = false; }
        public static NHGelisim Kur(Transform kok, NHPlayer p, NHHud h) { NHGelisim g = new GameObject("Gelisim").AddComponent<NHGelisim>(); g.transform.SetParent(kok, false); me = g; g.pl = p; g.hud = h; return g; }
        private void OnDestroy() { if (kirli) { kirli = false; NHSave.Write(); } if (me == this) me = null; }

        /// <summary>n. seviyeye ulaşmak için gereken toplam puan.</summary>
        public static float Gerek(int n) => 40f * n * (n + 1) * .5f;
        public static int Seviye(NHDal d) { float x = NHSave.Xp[(int)d]; int n = 0; while (n < EnCok && x >= Gerek(n + 1)) n++; return n; }
        public static void Kazan(NHDal d, float x)
        {
            if (me == null || x <= 0) return; int n = Seviye(d); if (n >= EnCok) return; NHSave.Xp[(int)d] += x; kirli = true; int y = Seviye(d); if (y > n) { NHHud.Toast(Ad[(int)d] + " " + y + ". seviye: " + Etki(d, y)); NHAudio.Play(NHAudio.Sfx.Arrive, .8f, 1.2f); NHSave.Write(); kirli = false; }
        }
        public static float Hasar => 1 + .04f * Seviye(NHDal.Kavga); public static float Koruma => 1 - .025f * Seviye(NHDal.Kavga); public static float Tutus => 1 + .012f * Seviye(NHDal.Surus); public static float Kaporta => 1 - .045f * Seviye(NHDal.Surus); public static float Hack => 1 - .045f * Seviye(NHDal.Teknik); public static float Itibar => 1 + .1f * Seviye(NHDal.Muhabbet);
        private static string Etki(NHDal d, int n) => d == NHDal.Kavga ? "silah hasarı +%" + n * 4 + ", alınan hasar -%" + (n * 2.5f).ToString("0.#") : d == NHDal.Surus ? "yol tutuş +%" + (n * 1.2f).ToString("0.#") + ", kaporta hasarı -%" + (n * 4.5f).ToString("0.#") : d == NHDal.Teknik ? "hack yükleme ve bekleme -%" + (n * 4.5f).ToString("0.#") : "itibar ve dostluk kazancı +%" + n * 10;

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHGelisim");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (NHInput.Down(NHKey.K)) acik = !acik; if (dt <= 0) return; NHVehicle v = pl.Vehicle; if (v != eskiArac) { if (eskiArac != null) eskiArac.Grip = eskiGrip; eskiArac = v; if (v != null) eskiGrip = v.Grip; } if (v != null) { v.Grip = eskiGrip * Tutus; if (v.kind != NHVehicle.Kind.Boat) { if (v.Speed > 15) drift += dt * .22f; if (v.Speed > 9 && v.Slip > 4.5f) drift += dt * .9f; if (drift > 1) { Kazan(NHDal.Surus, drift); drift = 0; } } }
            if (kirli && (yaz += dt) > 20) { yaz = 0; kirli = false; NHSave.Write(); }
        }
        private void OnGUI()
        {
            if (!acik || hud == null || !hud.done || hud.hidden || Time.timeScale == 0 || Event.current.type != EventType.Repaint) return; hud.Styles(); float k = Screen.height / 1080f, W = Screen.width / k; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); Rect r = new Rect(W * .5f - 330, 180, 660, 500); hud.Box(r, new Color(.02f, .015f, .05f, .92f)); hud.Box(new Rect(r.x, r.y, r.width, 3), NHHud.Mg); hud.Text(new Rect(r.x + 28, r.y + 16, 400, 34), "GELİŞİM", hud.Mid, NHHud.Cy); hud.Text(new Rect(r.xMax - 128, r.y + 20, 110, 28), "K  kapat", hud.Small, new Color(.6f, .65f, .8f));
            for (int i = 0; i < 4; i++) { NHDal d = (NHDal)i; int n = Seviye(d); float y = r.y + 72 + i * 104, a = Gerek(n), b = Gerek(n + 1), o = n >= EnCok ? 1 : (NHSave.Xp[i] - a) / (b - a); hud.Text(new Rect(r.x + 28, y, 300, 28), Ad[i], hud.Mid, Renk[i]); hud.Text(new Rect(r.xMax - 128, y, 110, 28), n + " / " + EnCok, hud.Mid, Color.white); for (int q = 0; q < EnCok; q++) { Rect c = new Rect(r.x + 28 + q * 60.8f, y + 36, 56, 9); hud.Box(c, new Color(1, 1, 1, .12f)); float f = q < n ? 1 : q == n ? o : 0; if (f > 0) hud.Box(new Rect(c.x, c.y, c.width * f, c.height), Renk[i]); } hud.Text(new Rect(r.x + 28, y + 52, 610, 26), n == 0 ? Alt[i] + " gelişir" : Etki(d, n), hud.Small, new Color(.82f, .85f, .95f)); }
            GUI.matrix = m0;
        }
    }
}
