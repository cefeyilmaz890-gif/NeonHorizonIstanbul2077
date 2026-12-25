using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Unity'siz oyunda ölçüm: "-nholcum klasör" ile açılırsa kendi başlar, FPS ölçer, görüntü alır ve kapanır. Kayda dokunmaz. Normal açılışta hiçbir şey yapmaz.</summary>
    public class NHSurum : MonoBehaviour
    {
        public static bool Acik { get; private set; }
        private static string yer; private readonly StringBuilder rapor = new StringBuilder(); private int hata; private readonly HashSet<string> gorulen = new HashSet<string>(); private readonly List<float> kare = new List<float>(); private bool say;
#if !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] private static void Bak()
        {
            string[] a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-nholcum"); if (i < 0 || i + 1 >= a.Length) return; yer = a[i + 1]; Acik = true; Application.runInBackground = true; NeonHorizonGame.HemenBasla();
            GameObject g = new GameObject("NHSurum"); DontDestroyOnLoad(g); g.AddComponent<NHSurum>();
        }
#else
        /// <summary>Aynı ölçüm Unity içinde: menüden başlar, Unity arkadayken de sürer, sonuç Console'a "NHOLCUM" ile yazılır, bitince oyun durur.</summary>
        [UnityEditor.MenuItem("Neon Horizon/Hız ölçümü (Unity içinde)")] private static void MenudenAc() { if (UnityEditor.EditorApplication.isPlaying) return; UnityEditor.SessionState.SetBool("NH_Olcum", true); UnityEditor.EditorApplication.isPlaying = true; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] private static void BakEditor()
        {
            Acik = false; if (!UnityEditor.SessionState.GetBool("NH_Olcum", false)) return; UnityEditor.SessionState.SetBool("NH_Olcum", false); yer = Path.Combine(Application.temporaryCachePath, "nholcum"); Directory.CreateDirectory(yer); Acik = true; Application.runInBackground = true; NeonHorizonGame.HemenBasla();
            GameObject g = new GameObject("NHSurum"); DontDestroyOnLoad(g); g.AddComponent<NHSurum>();
        }
#endif
        private static void Bitti()
        {
#if UNITY_EDITOR
            Acik = false; UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        /// <summary>Unity bu dört tabela malzemesinin parlamasını derlerken kapatıyor; açılışta geri açılır.</summary>
        public static readonly string[] Parlak = { "IcCity", "IcEjutsu", "IcKizil", "IcRevzen", "IcTabela" };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] private static void Parlat() { foreach (string ad in Parlak) { Material m = Resources.Load<Material>("NeonHorizon/Ic/Mat/" + ad); if (m != null) { m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; } } }
        private void Awake() => Application.logMessageReceived += Kayit;
        private void OnDestroy() => Application.logMessageReceived -= Kayit;
        private void Kayit(string m, string iz, LogType t) { if (t == LogType.Log || t == LogType.Warning) return; hata++; if (gorulen.Count < 12 && gorulen.Add(m)) Yaz("HATA " + m + " | " + (iz.Length > 260 ? iz.Substring(0, 260) : iz).Replace('\n', ' ')); }
        private void Yaz(string s) { rapor.Append(Time.realtimeSinceStartup.ToString("0.0", CultureInfo.InvariantCulture)).Append(" sn  ").Append(s).Append('\n'); File.WriteAllText(Path.Combine(yer, "surum_rapor.txt"), rapor.ToString()); if (Application.isEditor) Debug.Log("NHOLCUM " + s); }
        private void Update() { if (say) kare.Add(Time.unscaledDeltaTime * 1000); }
        private IEnumerator Olc(string ad, float sn)
        {
            kare.Clear(); say = true; yield return new WaitForSecondsRealtime(sn); say = false; List<float> k = new List<float>(kare); k.Sort(); if (k.Count < 5) { Yaz(ad + ": kare yok"); yield break; } float t = 0; int f33 = 0; foreach (float x in k) { t += x; if (x > 33.4f) f33++; }
            Yaz(ad + ": FPS ort " + (k.Count * 1000f / t).ToString("0") + ", ms orta " + k[k.Count / 2].ToString("0.0") + ", %99 " + k[(int)(k.Count * .99f)].ToString("0.0") + ", en kötü " + k[k.Count - 1].ToString("0.0") + ", 33 ms üstü " + f33 + "/" + k.Count); ScreenCapture.CaptureScreenshot(Path.Combine(yer, "surum_" + ad + ".png")); yield return new WaitForSecondsRealtime(.5f);
        }
        private IEnumerator Start()
        {
            Yaz("açıldı " + SystemInfo.graphicsDeviceName + ", " + Screen.width + "x" + Screen.height); NHPlayer pl = null; NHAtmosphere at = null; float son = Time.realtimeSinceStartup + 150;
            while (!NeonHorizonGame.Basladi) { if (Time.realtimeSinceStartup > son) { Yaz("AÇILMADI"); Bitti(); yield break; } yield return null; }
            Yaz("oyun başladı"); pl = FindAnyObjectByType<NHPlayer>(); at = FindAnyObjectByType<NHAtmosphere>(); at.autoWeather = false; at.raining = false; at.hour = 12; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; yield return new WaitForSecondsRealtime(6);
            yield return Olc("gunduz", 6); at.hour = 22; yield return new WaitForSecondsRealtime(2); yield return Olc("gece", 6); at.hour = 12; { // Çamlıca'nın en geniş yolu, dört yön; sonra tepeden bütün şehir
                NHWorld.Edge cy = null; CultureInfo trk = new CultureInfo("tr-TR"); foreach (NHWorld.Edge q in NHWorld.Edges) if (!q.bridge && !NHYol.Otoban(q) && q.lanes >= 2 && q.len > 90 && (cy == null || q.w > cy.w) && NHWorld.DistrictName(q.Mid).ToUpper(trk).Contains("ÇAMLICA")) cy = q;
                if (cy != null) { Vector3 bas = pl.transform.position, c = cy.At(cy.len * .5f, out Vector3 yd); c += new Vector3(yd.z, 0, -yd.x).normalized * (cy.w * .5f + 1.2f); c.y = NHWorld.SurfaceY(c.x, c.z) + .2f; float yy = Mathf.Atan2(yd.x, yd.z) * Mathf.Rad2Deg; pl.Warp(c, yy); yield return new WaitForSecondsRealtime(9); for (int i = 0; i < 4; i++) { pl.Warp(c, yy + i * 90); yield return new WaitForSecondsRealtime(.7f); yield return Olc("camlica_" + i * 90, 2); }
                    Camera tk = new GameObject("tepe").AddComponent<Camera>(); tk.CopyFrom(Camera.main); tk.depth = 60; NHTekKamera.Devral(Camera.main, tk); tk.transform.position = c + Vector3.up * 260; tk.transform.rotation = Quaternion.Euler(16, 200, 0); yield return new WaitForSecondsRealtime(1); yield return Olc("tepeden", 2); Destroy(tk.gameObject); pl.Warp(bas, 0); yield return new WaitForSecondsRealtime(6); } }
            NHTraffic tr = FindAnyObjectByType<NHTraffic>(); Vector3 p = pl.WorldPos; NHWorld.Edge e = NHWorld.Nearest(p.x + 160, p.z + 120, 300, 0x3F, out _, out float s0), h = NHWorld.Nearest(p.x + 900, p.z + 600, 400, 0x3F, out _, out float s1);
            if (e != null && h != null)
            {
                Vector3 a = e.At(s0, out Vector3 y), b = h.At(s1, out _); NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, 0, NHCol.Teal, NHWorld.Ground(a.x + y.z * e.w * .22f, a.z - y.x * e.w * .22f, .3f), Mathf.Atan2(y.x, y.z) * Mathf.Rad2Deg, pl.transform.parent); v.Driven = true; NHSurucu su = new NHSurucu { v = v, hiz = 20, usul = true }; su.Rota(new Vector2(b.x, b.z)); pl.Yolcu(v.transform); bool git = true; IEnumerator Sur() { while (git) { su.Tick(Mathf.Min(Time.deltaTime, .05f), tr); yield return null; } }
                StartCoroutine(Sur()); yield return Olc("surus", 20); Yaz("uzaklaşılan " + (v.transform.position - a).magnitude.ToString("0") + " m, takılma " + su.Takilma); git = false;
            }
            foreach (string ad in Parlak) { Material m = Resources.Load<Material>("NeonHorizon/Ic/Mat/" + ad); if (m == null || !m.IsKeywordEnabled("_EMISSION")) Yaz("parlamıyor: " + ad); } Yaz("hata sayısı " + hata); Yaz("BITTI"); Bitti();
        }
    }
}
