using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Mahalle pazarı: trafiğe kapatılmış ara sokaklar. Yolun iki yanında karşılıklı tezgâhlar, üstte brandalar, satıcılar, müşteriler ve pazarlık.
    /// Sokaklar haritadan bir kez seçilir; trafik, yol tarifi ve sokak eşyası bu listeye bakar. Tezgâhlar yaklaşınca kurulur.
    /// </summary>
    public class NHPazar : MonoBehaviour
    {
        private struct Mal { public string kim, ad, birim, soz; public long tl; public int can; }
        private struct Tezgah { public Vector3 p; public float yaw; public int tur, no; public Vector3 on; }
        private class Acik { public int e; public GameObject g; public readonly List<(Vector3 p, GameObject mal)> mal = new List<(Vector3, GameObject)>(); public int sira; }
        private class Hesap { public long fiyat, dip; public int tur, gun = -1; public bool kus; }

        private const float Adim = 2.9f, Gor = 135, MalGor = 52; private const int EnCok = 14; public const int TurSay = 10;
        private static HashSet<int> sokak; private static readonly object kilit = new object(); private static NHPazar me; private static readonly Dictionary<int, List<Tezgah>> yerler = new Dictionary<int, List<Tezgah>>();
        private readonly List<Acik> acik = new List<Acik>(); private readonly Dictionary<int, GameObject> kalip = new Dictionary<int, GameObject>(); private readonly Dictionary<int, Hesap> hesap = new Dictionary<int, Hesap>(); private readonly List<Material> yaziMat = new List<Material>(); private Transform depo; private NHPlayer pl; private Font yazi; private float tara, bagir; private Tezgah yakin; private bool var_;

        private static readonly Mal[][] Mallar = {
            new[] { M("Pazarcı", "Domates", "kilosu", 45, 8, "Salkımından kopardı, kokusu poşetten taşıyor."), M("Pazarcı", "Salatalık", "kilosu", 35, 7, "Çıtır çıtır, tuzunu da ver."), M("Pazarcı", "Patlıcan", "kilosu", 40, 6, "Karnıyarık olmaya hazır.") },
            new[] { M("Meyveci", "Portakal", "kilosu", 38, 10, "Birini soydu, dilimini uzattı: Tat bak."), M("Meyveci", "Elma", "kilosu", 35, 9, "Üstüne silip ısırdın."), M("Meyveci", "Şeftali", "kilosu", 65, 11, "Suyu koluna aktı.") },
            new[] { M("Peynirci", "Ezine peyniri", "kalıbı", 190, 14, "Bir dilim kesti: Önce tat, sonra al."), M("Peynirci", "Yeşil zeytin", "kilosu", 120, 9, "Limonlu, kekikli.") },
            new[] { M("Baharatçı", "Pul biber", "paketi", 60, 2, "Hapşırdın. Taze demek."), M("Baharatçı", "Karışık kuruyemiş", "paketi", 150, 12, "Avucuna bir tutam fıstık da koydu.") },
            new[] { M("Tezgâhtar", "Tişört", "tanesi", 120, 0, "Üç alana bir bedava değil ama helal olsun."), M("Tezgâhtar", "Kazak", "tanesi", 260, 0, "Yıkayınca çekmez, dedi. Göreceğiz.") },
            new[] { M("Balıkçı", "Hamsi", "kilosu", 90, 12, "Ayıklayıp verdi, elleri buz."), M("Balıkçı", "İstavrit", "kilosu", 80, 11, "Sabah tutulmuş, gözleri parlıyor.") },
            new[] { M("Züccaciyeci", "Çay bardağı takımı", "altılısı", 140, 0, "Gazeteye sarıp verdi."), M("Züccaciyeci", "Peluş ayı", "tanesi", 160, 0, "Göbeğine basınca türkü söylüyor.") },
            new[] { M("Hurdacı Tekno", "İkinci el sensör", "tanesi", 480, 0, "Çalışıyor, dedi. Neyi çalıştırdığını söylemedi."), M("Hurdacı Tekno", "Yedek batarya", "tanesi", 350, 0, "Dolu geldi, hâlâ ılık.") },
            new[] { M("Çiçekçi", "Papatya demeti", "demeti", 70, 0, "Sokağın kokusu değişti."), M("Çiçekçi", "Saksı fesleğen", "saksısı", 55, 0, "Elini sürdün, kokusu kaldı.") },
            new[] { M("Gözlemeci", "Peynirli gözleme", "porsiyonu", 110, 22, "Sacdan yeni indi, parmağın yandı."), M("Gözlemeci", "Köy ekmeği", "tanesi", 60, 14, "Kabuğunu yolda bitirdin.") } };
        private static Mal M(string kim, string ad, string birim, long tl, int can, string soz) => new Mal { kim = kim, ad = ad, birim = birim, tl = tl, can = can, soz = soz };
        private static readonly string[] Bagir = { "Gel gel gel, bahçeden geldi bunlar!", "Kesmece, seçmece, beğenmece!", "Akşam pazarı başladı, fiyatlar düştü!", "Bakmak bedava, almak da neredeyse!", "Robot seçmedi bunu, ben seçtim!", "Domatese gel, bilgisayar görmemiş domatese!", "Son kasalar, son kasalar!", "Abla poşet benden, muhabbet benden!" };

        // ------------------------------------------------------------ SOKAK SEÇİMİ
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { lock (kilit) { sokak = null; yerler.Clear(); } me = null; }
        /// <summary>Bu yol parçası pazar sokağı mı? (Arka plan iş parçacıklarından da çağrılır.)</summary>
        public static bool Var(NHWorld.Edge e) { if (e == null || e.cls != 4) return false; HashSet<int> s = sokak; if (s == null) lock (kilit) s = sokak ??= Sec(); return s.Contains(e.id); }
        public static List<NHWorld.Edge> Sokaklar() { Var(NHWorld.Edges.Length > 0 ? new NHWorld.Edge { cls = 4, id = -1 } : null); List<NHWorld.Edge> l = new List<NHWorld.Edge>(); foreach (int i in sokak) l.Add(NHWorld.Edges[i]); return l; }
        private static Vector3 Yan(NHWorld.Edge e, float t, float off, out Vector3 d) { Vector3 p = e.At(Mathf.Clamp(t, 0, e.len), out d); d.y = 0; d.Normalize(); p += new Vector3(d.z, 0, -d.x) * off; p.y = NHWorld.HeightAt(p.x, p.z); return p; }
        private static bool Uygun(NHWorld.Edge e)
        {
            if (e.cls != 4 || e.bridge || e.round || e.link || e.len < 78 || e.len > 210 || e.w < 5.2f || e.w > 9 || NHWorld.NodeEdges[e.a].Length < 3 || NHWorld.NodeEdges[e.b].Length < 3) return false;
            Vector3 a = Yan(e, 8, 0, out Vector3 da), b = Yan(e, e.len - 8, 0, out Vector3 db); if (Vector3.Dot(da, db) < .82f || Mathf.Abs(a.y - b.y) > e.len * .07f) return false; Vector3 m = e.Mid;
            foreach (NHWorld.Reserve r in NHWorld.Reserves) { Vector2 l = r.Local(m.x, m.z); if (Mathf.Abs(l.x) < r.h.x + 45 && Mathf.Abs(l.y) < r.h.y + 45) return false; }
            int bina = 0, n = 0; for (float t = 12; t < e.len - 10; t += 9) foreach (int s in new[] { -1, 1 }) { n++; Vector3 q = Yan(e, t, s * (e.w * .5f + 5.5f), out _); if (NHChunkData.InBld(q.x, q.z, 1.5f)) bina++; q = Yan(e, t, s * (e.w * .5f + .4f), out _); if (NHChunkData.InBld(q.x, q.z, .1f)) return false; }
            return bina >= n * .6f;
        }
        private static HashSet<int> Sec()
        {
            HashSet<int> o = new HashSet<int>(); List<Vector3> yer = new List<Vector3>(); Vector2 s = NHWorld.ToWorld(NHMapData.LM_SPAWN); List<(float u, NHWorld.Edge e)> l = new List<(float, NHWorld.Edge)>();
            foreach (NHWorld.Edge e in NHWorld.Edges) if (e.cls == 4 && e.len >= 78 && e.len <= 210) { Vector3 m = e.Mid; float u = new Vector2(m.x - s.x, m.z - s.y).magnitude; if (u > 160) l.Add((u, e)); }
            l.Sort((x, y) => x.u != y.u ? x.u.CompareTo(y.u) : x.e.id.CompareTo(y.e.id));
            foreach ((float u, NHWorld.Edge e) in l) { if (o.Count >= EnCok) break; Vector3 m = e.Mid; float ara = u < 1500 ? 520 : 900; if (yer.Exists(q => (q - m).sqrMagnitude < ara * ara) || !Uygun(e)) continue; o.Add(e.id); yer.Add(m); }
            return o;
        }
        private static List<Tezgah> Yerler(NHWorld.Edge e)
        {
            if (yerler.TryGetValue(e.id, out List<Tezgah> l)) return l; l = new List<Tezgah>(); NHRng r = new NHRng(e.id * 37 + 11); int k = 0; int[] pay = { 0, 0, 0, 1, 1, 1, 2, 3, 4, 4, 5, 6, 7, 7, 8, 9 };
            for (float t = e.ta + 7; t < e.len - e.tb - 7; t += Adim, k++) for (int s = -1; s <= 1; s += 2)
            {
                if (r.Chance(.07f)) continue; Vector3 p = Yan(e, t, s * (e.w * .5f + .35f), out Vector3 d), q = Yan(e, t, s * (e.w * .5f + 1.35f), out _); if (NHChunkData.InBld(q.x, q.z, .1f)) continue; Vector3 yol = new Vector3(d.z, 0, -d.x) * -s;
                l.Add(new Tezgah { p = p, yaw = Mathf.Atan2(-yol.x, -yol.z) * Mathf.Rad2Deg, tur = pay[r.Int(0, pay.Length)], no = e.id * 200 + k * 2 + (s > 0 ? 1 : 0), on = p + yol * 1.25f });
            }
            return yerler[e.id] = l;
        }

        // ------------------------------------------------------------ KURULUŞ
        public static NHPazar Kur(Transform k, NHPlayer p)
        {
            me = new GameObject("Pazarlar").AddComponent<NHPazar>(); me.transform.SetParent(k, false); me.pl = p; me.depo = new GameObject("Kaliplar").transform; me.depo.SetParent(me.transform, false); me.depo.gameObject.SetActive(false);
            foreach (NHWorld.Edge e in Sokaklar()) foreach (Tezgah t in Yerler(e))
            {
                NHRng r = new NHRng(t.no); Vector3 ileri = (t.on - t.p).normalized, yan = new Vector3(ileri.z, 0, -ileri.x); void Kisi(Vector3 q, float yaw, int poz, int v) { q.y = NHWorld.HeightAt(q.x, q.z) + .12f; NHLandmarks.Extra.Add(new NHLandmarks.Kid { a = new NHVenueBuild.Actor { p = q, yaw = yaw, pose = poz, variant = v, scale = 1 } }); }
                Kisi(t.p - ileri * 1.05f + yan * r.Range(-.4f, .4f), t.yaw + 180, 4, r.Int(1, 17)); if (r.Chance(.42f)) Kisi(t.p + ileri * r.Range(1.15f, 1.4f) + yan * r.Range(-.7f, .7f), t.yaw + r.Range(-14f, 14f), r.Chance(.5f) ? 4 : 0, r.Int(1, 17));
            }
            return me;
        }
        private void OnDestroy() { foreach (Material m in yaziMat) if (m != null) Destroy(m); if (me == this) me = null; }

        private void Update()
        {
            float dt = Time.deltaTime; if (dt <= 0 || pl == null) return; Vector3 c = pl.WorldPos;
            foreach (Acik a in acik) { List<Tezgah> l = Yerler(NHWorld.Edges[a.e]); for (int n = 0; n < 2 && a.sira < l.Count; n++) Diz(a, l[a.sira++]); }   // karede iki tezgâh: takılma olmaz
            if ((bagir -= dt) < 0) { bagir = Random.Range(11f, 22f); if (var_ && !pl.Frozen) NHHud.Toast(Mallar[yakin.tur][0].kim + ": " + Bagir[Random.Range(0, Bagir.Length)]); }
            if ((tara -= dt) > 0) return; tara = .35f;
            for (int i = acik.Count - 1; i >= 0; i--) if (Uzak(NHWorld.Edges[acik[i].e], c) > Gor + 25) { Destroy(acik[i].g); acik.RemoveAt(i); }
            foreach (int i in sokak) if (!acik.Exists(a => a.e == i) && Uzak(NHWorld.Edges[i], c) < Gor) { Acik a = new Acik { e = i, g = new GameObject("Pazar_" + i) }; a.g.transform.SetParent(transform, false); acik.Add(a); Giris(a); }
            foreach (Acik a in acik) foreach ((Vector3 p, GameObject mal) m in a.mal) { bool y = (m.p - c).sqrMagnitude < MalGor * MalGor; if (m.mal.activeSelf != y) m.mal.SetActive(y); }
        }
        private static float Uzak(NHWorld.Edge e, Vector3 c) { float b = 1e9f; for (int k = 0; k < 5; k++) { Vector3 q = e.At(e.len * k / 4f, out _); float dx = q.x - c.x, dz = q.z - c.z; b = Mathf.Min(b, dx * dx + dz * dz); } return Mathf.Sqrt(b); }

        private void Diz(Acik a, Tezgah t)
        {
            int cesit = (t.no / 2) % 3; if (!kalip.TryGetValue(t.tur * 3 + cesit, out GameObject k)) kalip[t.tur * 3 + cesit] = k = Kalip(t.tur, cesit); GameObject g = Instantiate(k, t.p, Quaternion.Euler(0, t.yaw, 0), a.g.transform); g.SetActive(true); a.mal.Add((t.p, g.transform.GetChild(0).gameObject));
        }

        /// <summary>Sokağın iki ucu: neon taklı giriş, "araç giremez" levhası ve mantarlar.</summary>
        private void Giris(Acik a)
        {
            NHWorld.Edge e = NHWorld.Edges[a.e]; foreach (bool bas in new[] { true, false })
            {
                Vector3 p = Yan(e, bas ? e.ta + 3 : e.len - e.tb - 3, 0, out Vector3 d); if (!bas) d = -d; GameObject g = new GameObject("Tak"); g.transform.SetParent(a.g.transform, false); g.transform.SetPositionAndRotation(p, Quaternion.LookRotation(d)); float h = e.w * .5f + .5f; NHMeshBuilder m = new NHMeshBuilder(); Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
                foreach (int s in new[] { -1, 1 }) { m.Box(NHMat.Concrete, V(s * h, .22f, 0), V(.62f, .44f, .62f), NHCol.Concrete, true); m.Box(NHMat.Paint, V(s * h, 2.3f, 0), V(.2f, 4.2f, .2f), NHCol.DarkGrey, true); m.Box(NHMat.Neon, V(s * (h - .11f), 2.3f, -.05f), V(.025f, 3.7f, .05f), NHCol.Magenta, true); BoxCollider c = g.AddComponent<BoxCollider>(); c.center = V(s * h, 1.5f, 0); c.size = V(.6f, 3, .6f); }
                m.Box(NHMat.Paint, V(0, 4.55f, 0), V(h * 2 + .5f, .95f, .22f), NHCol.Black, true); foreach (float y in new[] { 4.1f, 5 }) m.Box(NHMat.Neon, V(0, y, -.125f), V(h * 2 + .4f, .035f, .03f), y > 4.5f ? NHCol.Cyan : NHCol.Magenta, true);
                int n = Mathf.Max(3, Mathf.RoundToInt(e.w / 1.45f)); for (int i = 0; i < n; i++) { float x = (i - (n - 1) * .5f) * e.w / n; m.Lathe(NHMat.Paint, V(x, 0, .1f), new[] { new Vector2(.12f, 0), new Vector2(.1f, .06f), new Vector2(.09f, .72f), new Vector2(.11f, .75f), new Vector2(.1f, .84f), new Vector2(.001f, .87f) }, 14, NHCol.DarkGrey); m.Cylinder(NHMat.Neon, V(x, .6f, .1f), .094f, .094f, .05f, 14, NHCol.Amber); CapsuleCollider c = g.AddComponent<CapsuleCollider>(); c.center = V(x, .45f, .1f); c.radius = .12f; c.height = .95f; }
                m.Cylinder(NHMat.Paint, V(h + .02f, 2.55f, -.14f), .001f, .001f, .01f, 4, NHCol.Red); GameObject o = m.ToObject("Govde", g.transform); o.transform.localPosition = Vector3.zero; o.transform.localRotation = Quaternion.identity;
                Yaz("SEMT PAZARI", g.transform, V(0, 4.68f, -.13f), .5f, 0, new Color(1, .8f, .35f)); Yaz("ARAÇ GİREMEZ - YAYA YOLU", g.transform, V(0, 4.28f, -.13f), .19f, 0, new Color(.55f, 1, 1));
            }
        }

        private void Yaz(string t, Transform k, Vector3 p, float boy, float yaw, Color renk)
        {
            if (yazi == null) yazi = Font.CreateDynamicFontFromOSFont(new[] { "Bahnschrift", "Segoe UI Semibold", "Arial" }, 48); yazi.RequestCharactersInTexture(t, 48, FontStyle.Bold); TextMesh m = new GameObject("Yazi").AddComponent<TextMesh>(); m.transform.SetParent(k, false); m.transform.localPosition = p; m.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            m.font = yazi; m.fontSize = 48; m.fontStyle = FontStyle.Bold; m.anchor = TextAnchor.MiddleCenter; m.alignment = TextAlignment.Center; m.color = renk; m.characterSize = boy * 10 / 48; m.text = t; MeshRenderer r = m.GetComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (yaziMat.Count == 0) { Shader s = Resources.Load<Shader>("NeonHorizon/Shaders/NHYazi"); yaziMat.Add(s != null ? new Material(s) { mainTexture = yazi.material.mainTexture } : new Material(yazi.material)); } r.sharedMaterial = yaziMat[0];
        }

        // ------------------------------------------------------------ TEZGÂH KALIBI (30 çeşit, sokaklarda paylaşılır)
        /// <summary>Müşteri -z yönünde. Çocuk 0 yalnız yakında görünen mallar; gövde ayrı.</summary>
        private GameObject Kalip(int tur, int cesit)
        {
            GameObject g = new GameObject("Tezgah_" + tur + "_" + cesit); g.transform.SetParent(depo, false); NHRng r = new NHRng(tur * 91 + cesit * 17 + 3); NHMeshBuilder m = new NHMeshBuilder(), f = new NHMeshBuilder(); Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            void B(NHMat t, float x, float y, float z, float w, float h, float d, NHCol c) => m.Box(t, V(x, y, z), V(w, h, d), c, true); void F(NHMat t, float x, float y, float z, float w, float h, float d, NHCol c) => f.Box(t, V(x, y, z), V(w, h, d), c, true);
            GameObject mal = new GameObject("Mal"); mal.transform.SetParent(g.transform, false);
            // Gövde: sehpa, örtü, direkler, branda
            NHCol[] or = { NHCol.Leaf2, NHCol.Navy, NHCol.Brick }, br = { NHCol.Blue, NHCol.Cream, NHCol.Red, NHCol.Teal, NHCol.Orange }; NHCol bz = br[(tur + cesit * 2) % 5], bz2 = (tur + cesit) % 2 == 0 ? NHCol.White : bz; const float W = 2.7f;
            m.TexBox(NHMat.IcMese, V(0, .8f, 0), V(W, .05f, 1.35f), 1, true); m.Box(NHMat.PaintMatte, V(0, .46f, -.66f), V(W, .66f, .02f), or[cesit]); foreach (int s in new[] { -1, 1 }) { B(NHMat.PaintMatte, s * W * .5f, .46f, 0, .02f, .66f, 1.32f, or[cesit]); B(NHMat.PaintChrome, s * (W * .5f + .04f), 1.25f, -.72f, .04f, 2.5f, .04f, NHCol.Chrome); B(NHMat.PaintChrome, s * (W * .5f + .04f), 1.4f, .75f, .04f, 2.8f, .04f, NHCol.Chrome); B(NHMat.PaintChrome, s * (W * .5f + .04f), 2.62f, 0, .03f, .03f, 1.6f, NHCol.Chrome); }
            const int NX = 8, NZ = 4; Vector3 T(int i, int j) { float u = i / (float)NX, v = j / (float)NZ; return V((u - .5f) * (W + .2f), 2.78f - v * .42f - Mathf.Sin(u * Mathf.PI) * .13f * Mathf.Sin(v * Mathf.PI * .9f + .2f), .85f - v * 2.65f); }   // sarkan branda
            for (int i = 0; i < NX; i++) for (int j = 0; j < NZ; j++) { Vector3 a = T(i, j), b = T(i, j + 1), c = T(i + 1, j + 1), d = T(i + 1, j); NHCol k = i % 2 == 0 ? bz : bz2; m.Quad(NHMat.PaintMatte, b, a, d, c, k); m.Quad(NHMat.PaintMatte, a, b, c, d, k); }
            for (int i = 0; i < NX; i++) { Vector3 a = T(i, NZ), b = T(i + 1, NZ), y = V(0, -.17f, 0); NHCol k = i % 2 == 0 ? bz : bz2; Vector3 uc = (a + b) * .5f + y * 1.35f; m.Quad(NHMat.PaintMatte, a + y, a, b, b + y, k); m.Quad(NHMat.PaintMatte, b + y, b, a, a + y, k); m.Quad(NHMat.PaintMatte, a + y, b + y, uc, uc, k); }
            B(NHMat.Neon, 0, 2.3f, -.72f, W - .3f, .02f, .02f, new[] { NHCol.Cyan, NHCol.Magenta, NHCol.Amber }[cesit]); m.Beam(NHMat.PaintMatte, V(-.55f, 2.6f, 0), V(-.55f, 2.12f, 0), .012f, NHCol.Black); m.Ellipsoid(NHMat.Lamp, V(-.55f, 2.07f, 0), V(.05f, .065f, .05f), 10, 7, NHCol.WarmWhite);
            for (int i = 0; i < 3; i++) { float x = -.9f + i * .85f + r.Range(-.1f, .1f); if (r.Chance(.7f)) { B(NHMat.PaintMatte, x, .15f, .25f, .5f, .28f, .36f, i % 2 == 0 ? NHCol.Sand : NHCol.Green); } }   // tezgâh altı kasalar
            // Mallar
            Matrix4x4 Kasa(float x, float w, float z, float d, float yuk) { Matrix4x4 k = Matrix4x4.TRS(V(x, yuk, z), Quaternion.Euler(-15, 0, 0), Vector3.one); f.Set(k); f.TexBox(NHMat.IcMese, V(0, 0, 0), V(w, .02f, d), 1, true); foreach (int s in new[] { -1, 1 }) { f.TexBox(NHMat.IcMese, V(s * w * .5f, .06f, 0), V(.02f, .13f, d), 1, true); f.TexBox(NHMat.IcMese, V(0, .06f, s * d * .5f), V(w, .13f, .02f), 1, true); } return k; }
            void Yigin(float w, float d, float ry, float rr, NHCol c, NHCol sap) { int nx = Mathf.Max(2, Mathf.FloorToInt((w - .03f) / (rr * 2))), nz = Mathf.Max(2, Mathf.FloorToInt((d - .03f) / (rr * 2))); for (int kat = 0; kat < 3; kat++) for (int i = 0; i < nx - kat; i++) for (int j = 0; j < nz - kat; j++) { Vector3 q = V((i - (nx - 1 - kat) * .5f) * rr * 2 + r.Range(-.008f, .008f), .015f + ry + kat * ry * 1.45f, (j - (nz - 1 - kat) * .5f) * rr * 2 + r.Range(-.008f, .008f)); if (kat == 0 && i > 0 && j > 0 && i < nx - 1 && j < nz - 1) continue; f.Ellipsoid(NHMat.Paint, q, V(rr, ry, rr) * r.Range(.9f, 1.06f), 9, 6, c); if (sap != NHCol.Count && kat == 2) f.Cylinder(NHMat.PaintMatte, q + V(0, ry * .9f, 0), .012f, .004f, .018f, 5, sap); } }
            void Fiyat(string t, float x, float z, float y) { F(NHMat.PaintMatte, x, y, z, .3f, .17f, .008f, NHCol.Yellow); F(NHMat.PaintChrome, x, y - .14f, z + .01f, .008f, .14f, .008f, NHCol.Chrome); Yaz(t, mal.transform, V(x, y, z - .008f), .062f, 0, new Color(.08f, .05f, .05f)); }
            if (tur < 2)
            {
                (string n, long p, NHCol c, float ry, float rr, NHCol s)[] u = tur == 0 ? new[] { ("Domates", 45L, NHCol.Red, .036f, .042f, NHCol.Leaf1), ("Patlıcan", 40L, NHCol.Purple, .036f, .05f, NHCol.Leaf2), ("Salatalık", 35L, NHCol.Green, .024f, .042f, NHCol.Count), ("Patates", 20L, NHCol.Sand, .034f, .044f, NHCol.Count), ("Soğan", 18L, NHCol.Rust, .038f, .042f, NHCol.Trunk), ("Biber", 50L, NHCol.Leaf1, .026f, .04f, NHCol.Leaf2) } : new[] { ("Portakal", 38L, NHCol.Orange, .043f, .044f, NHCol.Leaf2), ("Elma", 35L, NHCol.Brick, .041f, .043f, NHCol.Trunk), ("Şeftali", 65L, NHCol.Pink, .038f, .041f, NHCol.Trunk), ("Limon", 42L, NHCol.Yellow, .033f, .037f, NHCol.Count), ("Erik", 60L, NHCol.Lime, .024f, .026f, NHCol.Count), ("Mandalina", 40L, NHCol.Amber, .034f, .04f, NHCol.Leaf2) };
                for (int i = 0; i < 6; i++) { var q = u[(i + cesit * 2) % 6]; float x = (i % 3 - 1) * .88f, z = i < 3 ? -.36f : .3f, y = i < 3 ? .93f : 1.06f; Kasa(x, .82f, z, .58f, y); Yigin(.82f, .58f, q.ry, q.rr, q.c, q.s); f.Reset(); Fiyat(q.n + "\n" + q.p + " TL", x + .2f, z - .3f, y + .16f); }
                if (tur == 1) for (int i = 0; i < 3; i++) { Vector3 q = V(-1.05f + i * .34f, .16f, -.95f); f.Ellipsoid(NHMat.Paint, q, V(.16f, .15f, .19f), 16, 10, NHCol.Leaf2); }
            }
            else if (tur == 2)
            {
                for (int i = 0; i < 5; i++) { float x = -1.05f + i * .42f; F(NHMat.Paint, x, .9f, -.38f, .36f, .14f, .4f, NHCol.White); for (int k = 0; k < 4; k++) F(NHMat.PaintMatte, x + (k % 2 - .5f) * .16f, .99f + r.Range(0, .02f), -.38f + (k / 2 - .5f) * .18f, .145f, .09f, .16f, i % 2 == 0 ? NHCol.White : NHCol.Cream); }
                for (int i = 0; i < 4; i++) { float x = -.98f + i * .63f; f.Lathe(NHMat.Paint, V(x, .83f, .28f), new[] { new Vector2(.2f, 0), new Vector2(.25f, .18f), new Vector2(.26f, .19f), new Vector2(.235f, .17f) }, 20, NHCol.LightGrey); for (int k = 0; k < 90; k++) { float a = k * 2.4f, q = .022f * Mathf.Sqrt(k + .5f); f.Ellipsoid(NHMat.Paint, V(x + Mathf.Cos(a) * q, .985f + (.22f - q) * .18f, .28f + Mathf.Sin(a) * q), V(.017f, .015f, .022f), 6, 4, i % 2 == 0 ? NHCol.Leaf2 : NHCol.Black); } }
                Fiyat("Ezine\n190 TL", -.8f, -.62f, 1.1f); Fiyat("Zeytin\n120 TL", .6f, 0, 1.2f);
            }
            else if (tur == 3)
            {
                NHCol[] c = { NHCol.Red, NHCol.Amber, NHCol.Rust, NHCol.Leaf2, NHCol.Sand, NHCol.Brick, NHCol.Wood, NHCol.Yellow, NHCol.Trunk, NHCol.Cream }; for (int i = 0; i < 10; i++) { float x = -1.06f + i % 5 * .53f, z = i < 5 ? -.36f : .25f, y = i < 5 ? .83f : .93f; f.Lathe(NHMat.PaintMatte, V(x, y, z), new[] { new Vector2(.19f, 0), new Vector2(.225f, .16f), new Vector2(.24f, .2f), new Vector2(.21f, .19f), new Vector2(.12f, .29f), new Vector2(.03f, .345f), new Vector2(.001f, .35f) }, 20, NHCol.Sand); f.Lathe(NHMat.PaintMatte, V(x, y + .17f, z), new[] { new Vector2(.212f, 0), new Vector2(.13f, .115f), new Vector2(.04f, .182f), new Vector2(.001f, .19f) }, 20, c[(i + cesit * 3) % 10]); }
                Fiyat("Pul biber\n60 TL", -.8f, -.62f, 1.22f); Fiyat("Kuruyemiş\n150 TL", .75f, -.62f, 1.22f);
            }
            else if (tur == 4)
            {
                NHCol[] c = { NHCol.Navy, NHCol.Magenta, NHCol.Teal, NHCol.White, NHCol.Brick, NHCol.Black, NHCol.Amber, NHCol.Denim }; for (int i = 0; i < 6; i++) for (int k = 0; k < 7; k++) F(NHMat.PaintMatte, -1.1f + i * .44f + r.Range(-.012f, .012f), .84f + k * .032f, -.32f + r.Range(-.012f, .012f), .36f, .028f, .46f, c[(i * 3 + k / 2 + cesit) % 8]);
                f.Beam(NHMat.PaintChrome, V(-1.3f, 2.18f, .35f), V(1.3f, 2.18f, .35f), .025f, NHCol.Chrome); for (int i = 0; i < 11; i++) { float x = -1.15f + i * .23f; NHCol q = c[(i + cesit) % 8]; f.Set(Matrix4x4.TRS(V(x, 1.78f, .35f), Quaternion.Euler(0, 62 + r.Range(-9f, 9f), 0), Vector3.one)); F(NHMat.PaintMatte, 0, 0, 0, .42f, .6f, .035f, q); foreach (int s in new[] { -1, 1 }) { f.Beam(NHMat.PaintMatte, V(s * .2f, .27f, 0), V(s * .34f, .02f, 0), .1f, q); } f.Beam(NHMat.PaintChrome, V(0, .3f, 0), V(0, .4f, 0), .01f, NHCol.Chrome); f.Reset(); }
                Fiyat("Tişört\n120 TL", -.5f, -.62f, 1.2f); Fiyat("Kazak\n260 TL", .7f, -.62f, 1.2f);
            }
            else if (tur == 5)
            {
                F(NHMat.Paint, 0, .9f, -.05f, 2.55f, .1f, 1.1f, NHCol.Blue); for (int i = 0; i < 130; i++) F(NHMat.Paint, r.Range(-1.22f, 1.22f), .965f, r.Range(-.54f, .44f), r.Range(.03f, .07f), .035f, r.Range(.03f, .07f), NHCol.ColdWhite); for (int i = 0; i < 46; i++) { float x = -1.12f + i % 23 * .1f, z = i < 23 ? -.36f : .14f, u = cesit == 1 ? .13f : .16f; f.Set(Matrix4x4.TRS(V(x, 1.005f, z), Quaternion.Euler(-6, r.Range(-9f, 9f), 0), Vector3.one)); f.Ellipsoid(NHMat.PaintChrome, V(0, 0, 0), V(.034f, .026f, u), 9, 8, i < 23 ? NHCol.LightGrey : NHCol.Lead); f.Quad(NHMat.Paint, V(0, 0, u * .85f), V(-.05f, .004f, u * 1.3f), V(.05f, .004f, u * 1.3f), V(0, 0, u * .85f), NHCol.Lead); f.Ellipsoid(NHMat.Paint, V(.018f, .016f, -u * .72f), V(.007f, .007f, .007f), 6, 4, NHCol.Black); f.Reset(); }
                Fiyat("Hamsi\n90 TL", -.6f, -.62f, 1.14f); Fiyat("İstavrit\n80 TL", .6f, -.1f, 1.2f);
            }
            else if (tur == 6)
            {
                NHCol[] c = { NHCol.Red, NHCol.Cyan, NHCol.Yellow, NHCol.Pink, NHCol.Lime, NHCol.White }; for (int i = 0; i < 12; i++) f.Lathe(NHMat.Paint, V(-1.15f + i % 6 * .2f, .83f, -.5f + i / 6 * .2f), new[] { new Vector2(.03f, 0), new Vector2(.026f, .04f), new Vector2(.036f, .095f), new Vector2(.032f, .095f) }, 14, NHCol.ColdWhite); for (int i = 0; i < 4; i++) { float x = .28f + i * .28f; NHCol q = c[(i + cesit) % 6]; for (int k = 0; k < 4; k++) f.Lathe(NHMat.Paint, V(x, .83f + k * .035f, -.42f), new[] { new Vector2(.06f, 0), new Vector2(.12f, .03f), new Vector2(.125f, .035f), new Vector2(.06f, .012f) }, 18, k % 2 == 0 ? q : NHCol.White); }
                for (int i = 0; i < 6; i++) { float x = -1.05f + i * .42f, y = .83f, z = .22f; NHCol q = i % 2 == 0 ? NHCol.Wood : c[(i + cesit) % 6]; f.Ellipsoid(NHMat.PaintMatte, V(x, y + .13f, z), V(.11f, .13f, .1f), 14, 9, q); f.Ellipsoid(NHMat.PaintMatte, V(x, y + .31f, z - .01f), V(.085f, .08f, .08f), 14, 9, q); foreach (int s in new[] { -1, 1 }) { f.Ellipsoid(NHMat.PaintMatte, V(x + s * .065f, y + .38f, z), V(.03f, .03f, .018f), 8, 6, q); f.Ellipsoid(NHMat.PaintMatte, V(x + s * .11f, y + .17f, z - .05f), V(.035f, .07f, .035f), 8, 6, q); f.Ellipsoid(NHMat.PaintMatte, V(x + s * .06f, y + .04f, z - .11f), V(.04f, .04f, .07f), 8, 6, q); f.Ellipsoid(NHMat.Paint, V(x + s * .03f, y + .33f, z - .083f), V(.01f, .012f, .008f), 6, 4, NHCol.Black); } f.Ellipsoid(NHMat.PaintMatte, V(x, y + .29f, z - .085f), V(.03f, .022f, .02f), 8, 6, NHCol.Cream); }
                Fiyat("6 bardak\n140 TL", -.7f, -.63f, 1.05f); Fiyat("Peluş\n160 TL", .5f, 0, 1.0f);
            }
            else if (tur == 7)
            {
                NHCol[] c = { NHCol.Cyan, NHCol.Magenta, NHCol.Lime, NHCol.Amber }; F(NHMat.PaintMatte, 0, .835f, 0, 2.6f, .02f, 1.25f, NHCol.Black); for (int i = 0; i < 18; i++) { float x = -1.15f + i % 6 * .46f + r.Range(-.03f, .03f), z = -.42f + i / 6 * .4f; NHCol q = c[r.Int(0, 4)]; f.Set(Matrix4x4.TRS(V(x, .85f, z), Quaternion.Euler(0, r.Range(-25f, 25f), 0), Vector3.one)); switch ((i + cesit) % 5) { case 0: F(NHMat.Paint, 0, .012f, 0, .22f, .016f, .16f, NHCol.Leaf2); for (int k = 0; k < 7; k++) F(NHMat.Paint, r.Range(-.09f, .09f), .028f, r.Range(-.06f, .06f), .03f, .02f, .024f, k % 3 == 0 ? NHCol.Chrome : NHCol.Black); F(NHMat.Neon, .08f, .026f, -.06f, .02f, .012f, .02f, q); break; case 1: f.Cylinder(NHMat.PaintChrome, V(0, 0, 0), .055f, .055f, .17f, 16, NHCol.Chrome); f.Cylinder(NHMat.Neon, V(0, .06f, 0), .057f, .057f, .04f, 16, q); f.Cylinder(NHMat.Paint, V(0, .17f, 0), .02f, .02f, .02f, 10, NHCol.Amber); break; case 2: f.Ellipsoid(NHMat.PaintChrome, V(0, .07f, 0), V(.07f, .07f, .07f), 16, 10, NHCol.White); f.Ellipsoid(NHMat.Neon, V(0, .08f, -.05f), V(.033f, .033f, .026f), 12, 8, q); break; case 3: f.Beam(NHMat.PaintChrome, V(-.16f, .05f, 0), V(.04f, .05f, 0), .07f, NHCol.DarkGrey); f.Ellipsoid(NHMat.PaintChrome, V(.06f, .05f, 0), V(.055f, .04f, .05f), 12, 8, NHCol.Chrome); for (int k = 0; k < 4; k++) { f.Beam(NHMat.PaintChrome, V(.09f, .05f, -.036f + k * .024f), V(.17f, .06f, -.045f + k * .03f), .017f, NHCol.Chrome); f.Beam(NHMat.PaintChrome, V(.17f, .06f, -.045f + k * .03f), V(.21f, .03f, -.05f + k * .033f), .014f, NHCol.Chrome); } F(NHMat.Neon, -.06f, .088f, 0, .14f, .008f, .012f, q); break; default: F(NHMat.Paint, 0, .08f, 0, .2f, .15f, .02f, NHCol.Black); F(NHMat.Neon, 0, .085f, -.012f, .17f, .11f, .004f, q); break; } f.Reset(); }
                for (int i = 0; i < 7; i++) { Vector3 a = V(-1.2f + i * .4f, 2.25f, .5f); f.Beam(NHMat.PaintMatte, a, a + V(.05f, -.45f - i % 3 * .12f, 0), .016f, c[i % 4]); } Fiyat("Sensör\n480 TL", -.7f, -.64f, 1.08f); Fiyat("Batarya\n350 TL", .7f, -.64f, 1.08f);
            }
            else if (tur == 8)
            {
                NHCol[] c = { NHCol.White, NHCol.Red, NHCol.Yellow, NHCol.Pink, NHCol.Violet, NHCol.Orange }; for (int i = 0; i < 10; i++) { float x = -1.08f + i % 5 * .54f, z = i < 5 ? -.35f : .28f, y = .83f + (i < 5 ? 0 : .08f); NHCol q = c[(i + cesit) % 6]; f.Lathe(NHMat.Paint, V(x, y, z), new[] { new Vector2(.09f, 0), new Vector2(.13f, .22f), new Vector2(.14f, .23f), new Vector2(.12f, .21f) }, 16, i % 2 == 0 ? NHCol.Lead : NHCol.Rust); for (int k = 0; k < 17; k++) { float a = k * 2.4f, u = .034f * Mathf.Sqrt(k + .5f); Vector3 t = V(x + Mathf.Cos(a) * u * 1.25f, y + .52f - u * .7f + r.Range(-.03f, .03f), z + Mathf.Sin(a) * u * 1.25f); f.Beam(NHMat.PaintMatte, V(x + Mathf.Cos(a) * u * .5f, y + .2f, z + Mathf.Sin(a) * u * .5f), t, .009f, NHCol.Leaf2); for (int h = 0; h < 5; h++) { float b = h * 1.257f + a; f.Ellipsoid(NHMat.PaintMatte, t + V(Mathf.Cos(b) * .023f, 0, Mathf.Sin(b) * .023f), V(.018f, .009f, .018f), 6, 4, q); } f.Ellipsoid(NHMat.PaintMatte, t + V(0, .008f, 0), V(.012f, .01f, .012f), 6, 4, q == NHCol.Yellow ? NHCol.Trunk : NHCol.Yellow); if (k % 3 == 0) f.Ellipsoid(NHMat.PaintMatte, Vector3.Lerp(V(x, y + .2f, z), t, .6f), V(.035f, .012f, .05f), 7, 4, NHCol.Leaf1); } }
                Fiyat("Papatya\n70 TL", -.5f, -.62f, 1.0f); Fiyat("Fesleğen\n55 TL", .75f, -.62f, 1.0f);
            }
            else
            {
                f.Cylinder(NHMat.Paint, V(-.6f, .84f, -.05f), .43f, .43f, .06f, 28, NHCol.Black); f.Cylinder(NHMat.PaintMatte, V(-.6f, .9f, -.05f), .34f, .34f, .012f, 26, NHCol.Cream); for (int i = 0; i < 16; i++) { float a = i * 2.4f, u = .078f * Mathf.Sqrt(i); f.Ellipsoid(NHMat.PaintMatte, V(-.6f + Mathf.Cos(a) * u, .912f, -.05f + Mathf.Sin(a) * u), V(.03f, .004f, .024f), 7, 4, NHCol.Wood); }
                for (int i = 0; i < 6; i++) for (int k = 0; k < 2; k++) f.Ellipsoid(NHMat.PaintMatte, V(.12f + i % 3 * .42f, .9f + k * .11f, -.35f + i / 3 * .5f), V(.17f, .075f, .13f), 16, 9, k == 0 ? NHCol.Wood : NHCol.Rust); for (int i = 0; i < 5; i++) f.Cylinder(NHMat.PaintMatte, V(.95f, .84f + i * .016f, .35f), .19f, .19f, .012f, 20, i % 2 == 0 ? NHCol.Cream : NHCol.Sand);
                Fiyat("Gözleme\n110 TL", -.6f, -.62f, 1.05f); Fiyat("Ekmek\n60 TL", .6f, -.62f, 1.12f);
            }
            if (tur != 7 && tur != 4) { F(NHMat.Paint, 1.12f, 1.42f, .55f, .26f, .1f, .24f, NHCol.LightGrey); F(NHMat.PaintChrome, 1.12f, 1.49f, .55f, .3f, .015f, .28f, NHCol.Chrome); F(NHMat.Neon, 1.12f, 1.42f, .425f, .16f, .05f, .004f, NHCol.Lime); F(NHMat.PaintMatte, 1.12f, 1.1f, .55f, .34f, .54f, .3f, NHCol.DarkGrey); }   // terazi
            GameObject o = f.ToObject("Mallar", mal.transform, false); o.transform.localPosition = Vector3.zero; o = m.ToObject("Govde", g.transform); o.transform.localPosition = Vector3.zero; BoxCollider bc = g.AddComponent<BoxCollider>(); bc.center = V(0, .55f, 0); bc.size = V(W, 1.1f, 1.35f); return g;
        }

        // ------------------------------------------------------------ ALIŞVERİŞ VE PAZARLIK
        public static int AcikSay { get { int n = 0; if (me != null) foreach (Acik a in me.acik) n += a.mal.Count; return n; } }
        public static bool Yakin(Vector3 p, out string s)
        {
            s = null; if (me == null) return false; me.var_ = false; float b = 1.35f * 1.35f; foreach (Acik a in me.acik) foreach (Tezgah t in Yerler(NHWorld.Edges[a.e])) { float dx = t.on.x - p.x, dz = t.on.z - p.z, u = dx * dx + dz * dz; if (u < b && Mathf.Abs(p.y - t.p.y) < 2) { b = u; me.yakin = t; me.var_ = true; } }
            if (!me.var_) return false; Mal[] m = Mallar[me.yakin.tur]; s = "[E] " + m[0].kim + ": " + m[0].ad + " ve başka şeyler"; return true;
        }
        public static void Kullan() { if (me != null && me.var_) me.Tezgahta(me.yakin); }
        private void Tezgahta(Tezgah t)
        {
            Mal[] m = Mallar[t.tur]; List<(string, System.Action)> o = new List<(string, System.Action)>(); foreach (Mal x in m) { Mal y = x; o.Add((y.ad + ", " + y.birim + " " + HesapAl(t, y).fiyat + " TL", () => Konus(t, y, null))); } o.Add(("Sadece bakıyorum", () => NHHud.Toast(m[0].kim + ": Bak tabii, bakana para yok.")));
            NHSocial.Sor(m[0].kim, Bagir[t.no % Bagir.Length], o.ToArray());
        }
        private Hesap HesapAl(Tezgah t, Mal m)
        {
            int k = t.no * 4 + System.Array.IndexOf(Mallar[t.tur], m), gun = Mathf.FloorToInt(Time.time / 900); if (!hesap.TryGetValue(k, out Hesap h)) hesap[k] = h = new Hesap(); if (h.gun != gun) { NHRng r = new NHRng(k * 7 + gun * 977); h.gun = gun; h.tur = 0; h.kus = false; h.fiyat = Yuvarla(m.tl * r.Range(1f, 1.45f)); h.dip = Yuvarla(m.tl * r.Range(.62f, .9f)); } return h;
        }
        private static long Yuvarla(float f) => System.Math.Max(5, (long)Mathf.Round(f / 5) * 5);
        private void Konus(Tezgah t, Mal m, string soz)
        {
            Hesap h = HesapAl(t, m); string f = h.fiyat + " TL"; if (h.kus) { NHSocial.Sor(m.kim, soz ?? "Sana son fiyatı söyledim: " + f + ". Alacaksan al.", ("Al (" + f + ")", () => Al(t, m)), ("Kalsın", null)); return; }
            long yari = Yuvarla(h.fiyat * .5f), az = Yuvarla(h.fiyat * .8f); NHSocial.Sor(m.kim, soz ?? m.ad + ", " + m.birim + " " + f + ". Malı görüyorsun, konuşturma beni.", ("Tamam, al (" + f + ")", () => Al(t, m)), (yari + " TL olur mu?", () => Teklif(t, m, yari)), (az + " TL yapalım, hayrını gör", () => Teklif(t, m, az)), ("Kalsın", null));
        }
        /// <summary>Satıcının görünmeyen bir dip fiyatı var. Üstündeki teklif geçer; altındaki teklifte ortada buluşur, üçüncüde küser.</summary>
        private void Teklif(Tezgah t, Mal m, long v)
        {
            Hesap h = HesapAl(t, m); h.tur++; if (v >= h.dip) { h.fiyat = v; Konus2(t, m, "Siftah senden olsun. " + v + " TL, kimseye söyleme."); return; }
            if (h.tur >= 3) { h.kus = true; Konus(t, m, "Yahu ben bunu o fiyata almıyorum! Son sözüm " + h.fiyat + " TL."); return; }
            h.fiyat = System.Math.Max(h.dip, Yuvarla(Mathf.Lerp(h.fiyat, h.dip, .45f))); Konus(t, m, h.tur == 1 ? v + " mi? Güldürme beni, çoluk çocuk var. " + h.fiyat + " TL vereyim sana." : "Bak müşteri kaçmasın diye diyorum: " + h.fiyat + " TL. Daha inmem.");
        }
        private void Konus2(Tezgah t, Mal m, string soz) { long f = HesapAl(t, m).fiyat; NHSocial.Sor(m.kim, soz, ("Anlaştık (" + f + " TL)", () => Al(t, m)), ("Vazgeçtim", () => NHHud.Toast(m.kim + ": Madem almayacaktın, niye pazarlık ettin?"))); }
        private void Al(Tezgah t, Mal m) { long f = HesapAl(t, m).fiyat; if (!NHSave.Pay(f)) return; if (m.can > 0) NHLootFight.Heal(m.can, 0, true); if (f < m.tl) NHSave.Rep(NHWorld.DistrictAt(t.p.x, t.p.z), 1); NHHud.Toast(m.ad + ": " + m.soz); }
        /// <summary>Test için: ilk tezgâhta üç teklif verir, fiyatların gidişini döndürür.</summary>
        public static string Dene() { if (me == null || !me.var_) return "tezgâh yok"; Tezgah t = me.yakin; Mal m = Mallar[t.tur][0]; Hesap h = me.HesapAl(t, m); string s = m.ad + " " + h.fiyat + " (dip " + h.dip + ")"; for (int i = 0; i < 3 && !h.kus; i++) { me.Teklif(t, m, 5); s += " > " + h.fiyat; } long p = NHSave.Money; me.Al(t, m); return s + " küs " + h.kus + " ödenen " + (p - NHSave.Money); }
    }
}
