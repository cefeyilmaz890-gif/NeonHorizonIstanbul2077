using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Para kazandıran işler (J). Yayayken kurye: paketi al, süresinde götür. Arabadayken sokak yarışı: kapılardan geç, süreye göre ödül.</summary>
    public class NHIs : MonoBehaviour
    {
        public enum Tur { Yok, Hazir, Al, Gotur, Yaris } private const float Varis = 20, Kapi = 13; public const long Giris = 500;
        public Tur Durum { get; private set; } public Vector2 Hedef { get; private set; } public int KapiNo { get; private set; } public int KapiSay => kapi.Count; public float Kalan { get; private set; } public int Seri { get; private set; }
        private NHPlayer pl; private NHHud hud; private NHMap map; private bool yaris; private Task<List<Vector2>> yol; private bool seyrek; public NHGorev gorev { get; private set; } public int SonSira { get; private set; } private float boy, gecen, geri; private string kimden = "", kime = ""; private Vector2 son; private NHVehicle arac; private readonly List<Vector2> kapi = new List<Vector2>(); private Transform isaret, gecit; private readonly List<Material> kopya = new List<Material>(); private NHMap.Poi varis; public readonly NHRakip rakip = new NHRakip(); private NHTraffic trafik;
        private static readonly string[] Paket = { "Sıcak lahmacun", "Yedek nöral kablo", "Unutulmuş anahtar", "Bir tepsi baklava", "Kedi ilacı", "Plak, çizdirme", "Ekşi mayalı ekmek", "Mühürlü zarf, sorma" }; private string paket = "";
        public static NHIs Kur(Transform kok, NHPlayer p, NHHud h, NHMap m, NHTraffic t)
        {
            NHIs o = new GameObject("Isler").AddComponent<NHIs>(); o.transform.SetParent(kok, false); o.pl = p; o.hud = h; o.map = m; o.trafik = t; NHMeshBuilder b = new NHMeshBuilder(); b.Cylinder(NHMat.Neon, Vector3.zero, .5f, .12f, 26, 10, NHCol.Yellow); b.Cylinder(NHMat.Neon, new Vector3(0, .12f, 0), 2.4f, 2.4f, .08f, 28, NHCol.Yellow); o.isaret = o.Yap(b, "Is_Isareti");
            b = new NHMeshBuilder(); foreach (int s in new[] { -1, 1 }) b.Box(NHMat.Neon, new Vector3(s * 6.5f, 3, 0), new Vector3(.3f, 6, .3f), NHCol.Magenta); b.Box(NHMat.Neon, new Vector3(0, 6, 0), new Vector3(13.3f, .3f, .3f), NHCol.Cyan); o.gecit = o.Yap(b, "Yaris_Kapisi"); o.gorev = NHGorev.Kur(p, m, o.transform, o.isaret); NHKiraat.Kur(o.transform, p, h); NHSanayi.Kur(o.transform, p); NHPazar.Kur(o.transform, p); NHSinir.Kur(o.transform, p); NHGemi.Kur(o.transform, p.transform); NHOda.Kur(o.transform, p); if (NHSave.Sac > 0) NHBerber.Uygula(p); return o;
        }
        private static string[] paketler; /// <summary>Koddaki paketler + Metin/paket.txt</summary>
        private static string PaketSec() { if (paketler == null) { List<string> l = new List<string>(Paket); TextAsset f = Resources.Load<TextAsset>("NeonHorizon/Metin/paket"); if (f != null) foreach (string s in f.text.Split('\n')) if (s.Trim().Length > 0) l.Add("\"" + s.Trim() + "\""); paketler = l.ToArray(); } return paketler[Random.Range(0, paketler.Length)]; }
        public static int PaketSay { get { PaketSec(); return paketler.Length; } }
        private Transform Yap(NHMeshBuilder b, string n) { GameObject g = b.ToObject(n, transform); foreach (MeshRenderer q in g.GetComponentsInChildren<MeshRenderer>()) { q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; Material[] l = q.sharedMaterials; for (int i = 0; i < l.Length; i++) { l[i] = new Material(l[i]); kopya.Add(l[i]); if (l[i].HasProperty("_EmissionColor")) l[i].SetColor("_EmissionColor", Color.white * 1.4f); } q.sharedMaterials = l; } g.SetActive(false); return g.transform; }
        private void OnDestroy() { foreach (Material m in kopya) Destroy(m); }
        private static Vector2 Duz(Vector3 v) => new Vector2(v.x, v.z);

        /// <summary>Uzaklığı az-cok arasında rastgele bir yer: önce haritadaki gerçek dükkânlar (tabelası olanlar), yarışta büyük mekânlar.</summary>
        private bool YerBul(Vector2 ben, float az, float cok, bool dukkan)
        {
            if (dukkan) { int n = NHWorld.Pois.Length, i0 = Random.Range(0, Mathf.Max(1, n)), en = -1, sayi = 0; for (int k = 0; k < n; k++) { NHWorld.Poi q = NHWorld.Pois[(i0 + k) % n]; if (string.IsNullOrEmpty(q.name) || q.name.Length > 26) continue; float u = (q.p - ben).magnitude; if (u < az || u > cok) continue; if (Random.Range(0, ++sayi) == 0) en = (i0 + k) % n; } if (en >= 0) { varis = new NHMap.Poi { name = NHWorld.Pois[en].name, p = NHWorld.Pois[en].p }; return true; } }
            List<NHMap.Poi> l = map.pois.FindAll(p => p.cat != 2 && p.cat != 9 && p.icon != 31 && (p.p - ben).magnitude > az && (p.p - ben).magnitude < cok && !NHWorld.IsWater(p.p.x, p.p.y)); if (l.Count == 0) return false; varis = l[Random.Range(0, l.Count)]; return true;
        }
        /// <summary>Yeni iş kurar. Yol arka planda hesaplanır, hazır olunca başlar.</summary>
        public void Basla()
        {
            if (Durum != Tur.Yok) return; Vector2 ben = son = Duz(pl.WorldPos); yaris = pl.Vehicle != null && pl.Vehicle.kind != NHVehicle.Kind.Boat; if (pl.Vehicle != null && !yaris) { NHHud.Toast("Denizde iş yok, karaya çık"); return; } if (yaris && NHSave.Money < Giris) { NHHud.Toast("Yarışa giriş " + NHSave.TL(Giris)); return; }
            if (!YerBul(ben, yaris ? 1100 : 50, yaris ? 2400 : 500, !yaris)) { NHHud.Toast("Buralarda iş yok, merkeze yaklaş"); return; }
            Durum = Tur.Hazir; Vector2 h = varis.p; yol = Task.Run(() => NHNav.Route(ben, h)); NHHud.Toast(yaris ? "Yarış kuruluyor..." : "İş aranıyor...");
        }
        public void Birak(string ne) { if (seyrek) { seyrek = false; trafik.SetCounts(NHSettings.Cars, NHSettings.Peds); } rakip.Bosalt(false); Durum = Tur.Yok; yol = null; Seri = 0; isaret.gameObject.SetActive(false); gecit.gameObject.SetActive(false); map.ClearTarget(); NHHud.Toast(ne); }
        private void Goster(Vector2 p) { Hedef = p; isaret.gameObject.SetActive(true); isaret.position = new Vector3(p.x, NHWorld.SurfaceY(p.x, p.y), p.y); map.SetTarget(p); }
        private void YolGeldi(List<Vector2> r)
        {
            if (r.Count < 3) { Durum = Tur.Yok; NHHud.Toast("Yol bulunamadı, tekrar dene"); return; } boy = NHNav.Length(r); Vector2 uc = r[r.Count - 2];
            if (yaris) { if (pl.Vehicle == null) { Birak("Yarış iptal"); return; } kapi.Clear(); float b = 0, s = 220; for (int i = 1; i < r.Count - 1; i++) { float d = Vector2.Distance(r[i - 1], r[i]); while (b + d >= s) { kapi.Add(Vector2.Lerp(r[i - 1], r[i], (s - b) / Mathf.Max(.01f, d))); s += 220; } b += d; } if (kapi.Count == 0 || (kapi[kapi.Count - 1] - uc).sqrMagnitude > 60 * 60) kapi.Add(uc); if (!NHSave.Pay(Giris)) { Durum = Tur.Yok; return; } arac = pl.Vehicle; KapiNo = 0; gecen = 0; geri = 3; Durum = Tur.Yaris; KapiKoy(); map.SetTarget(uc); seyrek = true; trafik.SetCounts(NHSettings.Cars / 4, NHSettings.Peds); rakip.Kur(r.GetRange(0, r.Count - 1), transform); return; }
            if (Durum == Tur.Hazir && kimden == "") { kimden = varis.name; paket = PaketSec(); Durum = Tur.Al; Goster(uc); return; }
            kime = varis.name; Kalan = 45 + boy / 6.5f; Durum = Tur.Gotur; Goster(uc);
        }
        private void KapiKoy() { Vector2 p = kapi[KapiNo], o = KapiNo > 0 ? kapi[KapiNo - 1] : son, d = (p - o).normalized; Hedef = p; gecit.gameObject.SetActive(true); gecit.SetPositionAndRotation(new Vector3(p.x, NHWorld.SurfaceY(p.x, p.y), p.y), Quaternion.Euler(0, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 0)); }
        public static float Sure(float boy, int m) => boy / (m == 0 ? 23f : m == 1 ? 18f : 14f) + 6;

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHIs");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (Time.timeScale == 0) return; if (gorev.Durum != NHGorev.Asama.Yok) { gorev.Tick(dt); return; } rakip.Tick(dt, gecen, geri <= 0, pl, trafik); Vector2 p = Duz(pl.WorldPos); if (Durum != Tur.Yok && (p - son).sqrMagnitude > 80 * 80) { Birak("Işınlandın, iş iptal"); son = p; kimden = ""; return; } if (Durum != Tur.Yaris || geri <= 0) son = p;
            if (!NHHikaye.Var && NHInput.Down(NHKey.J)) { if (Durum == Tur.Yok) { kimden = ""; if (pl.Vehicle == null) gorev.Ilan(Basla); else Basla(); } else { Birak("İş bırakıldı"); kimden = ""; } return; }
            if (yol != null) { if (!yol.IsCompleted) return; List<Vector2> r = yol.IsFaulted ? new List<Vector2>() : yol.Result; yol = null; YolGeldi(r); return; }
            switch (Durum)
            {
                case Tur.Al: if ((p - Hedef).sqrMagnitude < Varis * Varis) { if (!YerBul(p, 400, 1500, true)) { Birak("Alıcı vazgeçti"); return; } NHAudio.Play(NHAudio.Sfx.Click); Vector2 h = varis.p; yol = Task.Run(() => NHNav.Route(p, h)); } break;
                case Tur.Gotur:
                    Kalan -= dt; if (Kalan <= 0) { Birak("Geç kaldın, sipariş iptal"); kimden = ""; return; }
                    if ((p - Hedef).sqrMagnitude < Varis * Varis) { long u = Ucret(boy, Kalan, Seri); int s = Seri + 1; NHSave.Earn(u); Birak("Teslim edildi: " + NHSave.TL(u) + (s > 1 ? ", seri x" + s : "")); Seri = s; kimden = ""; NHGelisim.Kazan(NHDal.Muhabbet, 4); }
                    break;
                case Tur.Yaris:
                    if (pl.Vehicle == null || pl.Vehicle != arac) { Birak("Araçtan indin, yarış bitti"); return; } if (geri > 0) { int a = Mathf.CeilToInt(geri); geri -= dt; if (Mathf.CeilToInt(geri) != a) NHAudio.Play(NHAudio.Sfx.Click, 1, geri <= 0 ? 1.6f : 1); return; } gecen += dt; if (gecen > Sure(boy, 2) * 1.5f) { Birak("Herkes çoktan bitirdi"); return; }
                    if ((p - Hedef).sqrMagnitude < Kapi * Kapi) { NHAudio.Play(NHAudio.Sfx.Click, 1, 1.3f); if (++KapiNo < kapi.Count) KapiKoy(); else { SonSira = 1; foreach (NHRakip.Surucu x in rakip.hepsi) if (x.bitis >= 0) SonSira++; int m = SonSira - 1; string ks = rakip.KaybedenSoz(SonSira); long o = m == 0 ? 45000 : m == 1 ? 20000 : m == 2 ? 8000 : 0; if (o > 0) NHSave.Earn(o); NHGelisim.Kazan(NHDal.Surus, 20 - m * 5); NHHaber.Olay(m == 0 ? "yarış" : "yarış kaybı", pl.WorldPos, SonSira + "."); Birak(SonSira + ". oldun. " + gecen.ToString("0.0") + " sn" + (o > 0 ? ", ödül " + NHSave.TL(o) : "") + (ks != "" ? "   " + ks : "")); } }
                    break;
            }
        }
        public static long Ucret(float boy, float kalan, int seri) => (long)((1500 + boy * 4 + Mathf.Max(0, kalan) * 35) * (1 + .15f * Mathf.Min(seri, 6)) / 10) * 10;
        private void OnGUI()
        {
            bool gv = gorev != null && gorev.Durum != NHGorev.Asama.Yok; if (Durum == Tur.Yok && !gv || hud == null || !hud.done || hud.hidden || hud.MapOpen || NHTelefon.Acik || NHLootSystem.Open || NHSiberSistem.Acik || Event.current.type != EventType.Repaint) return; hud.Styles(); float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k; float m = (Hedef - Duz(pl.WorldPos)).magnitude; string a, b; Color c = NHHud.Ye;
            if (gv) { gorev.Yazi(out a, out b); if (gorev.Kalan > 0 && gorev.Kalan < 20) c = new Color(1, .3f, .3f); } else if (Durum == Tur.Hazir || yol != null) { a = "Bekle"; b = "Yol hesaplanıyor"; } else if (Durum == Tur.Al) { a = "Paketi al: " + kimden; b = paket + "    " + m.ToString("0") + " m"; } else if (Durum == Tur.Gotur) { a = "Götür: " + kime; b = "Kalan " + Kalan.ToString("0") + " sn    " + m.ToString("0") + " m"; if (Kalan < 20) c = new Color(1, .3f, .3f); }
            else { int d = rakip.Sira - 1; a = "Kapı " + (KapiNo + 1) + " / " + kapi.Count + "    " + gecen.ToString("0.0") + " sn"; b = rakip.Sira + ". sıradasın    " + m.ToString("0") + " m"; c = d == 0 ? new Color(1, .82f, .25f) : d == 1 ? new Color(.8f, .85f, .95f) : new Color(.85f, .55f, .3f); if (geri > 0) hud.Text(new Rect(0, 380, W, 80), Mathf.CeilToInt(geri).ToString(), new GUIStyle(hud.Big) { alignment = TextAnchor.MiddleCenter, fontSize = 90 }, NHHud.Ye); }
            Rect q = new Rect(28, 690, 520, 84); hud.Box(q, new Color(.02f, .015f, .05f, .82f)); hud.Box(new Rect(q.x, q.y, 4, q.height), c); hud.Text(new Rect(q.x + 20, q.y + 8, 490, 34), a, hud.Mid, Color.white); hud.Text(new Rect(q.x + 20, q.y + 44, 380, 28), b, hud.Small, c); hud.Text(new Rect(q.xMax - 90, q.y + 44, 80, 28), "J bırak", hud.Small, new Color(.6f, .65f, .8f)); GUI.matrix = m0;
        }
    }
}
