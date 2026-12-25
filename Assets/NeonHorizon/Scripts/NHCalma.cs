using System.Collections; using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Arabaya binme ve araba çalma: kapıya yürü, kapıyı aç, varsa sürücüyü tutup dışarı at, otur, kapıyı kapat.</summary>
    public class NHCalma : MonoBehaviour
    {
        private static NHCalma me; private NHPlayer pl; private NHVehicle arac; private NHHumanoid surucu; private Transform kapi; private Camera cam; private Vector3 kamP; private bool kamVar;
        // Yetişkin sürücü modelleri
        internal static readonly int[] Kisiler = { 3, 5, 7, 8, 22, 25, 27, 33 };
        private static readonly string[] Laf = { "Arabam! Daha taksiti bitmedi!", "İn dedin indim, bari telefonumu ver!", "Kasko yapmıştım, hayırlı olsun!", "Bagajda annemin börekleri var, onları geri getir!", "Plakanı aldım! Yani benim plakam o!", "Yavaş kullan bari, balatalar yeni!" };
        public static bool Suruyor => me != null && me.arac != null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;

        /// <summary>varyant: sürücü modeli; -1 boş araba.</summary>
        public static void Bin(NHPlayer p, NHVehicle v, bool dolu, Camera c)
        {
            if (Suruyor) return; if (me == null) me = new GameObject("ArabaCalma").AddComponent<NHCalma>(); me.pl = p; me.arac = v; me.cam = c; me.StartCoroutine(v.kind == NHVehicle.Kind.Bike ? me.AkisMotor(dolu) : me.Akis(dolu));
        }
        // Üçgen taraması pahalı: aynı tür ve kaporta için bir kez yapılır.
        private static readonly Dictionary<(int, int, int, int), float> yuzler = new Dictionary<(int, int, int, int), float>(); private static readonly Dictionary<(int, int), Bounds> kutular = new Dictionary<(int, int), Bounds>();
        private static int Kaporta(NHVehicle v) => v.Spec == null ? -1 : v.Spec.skirt * 1000 + v.Spec.front * 100 + v.Spec.rear * 10 + v.Spec.ride;
        private static float SolOlc(NHVehicle v, float y0, float y1, float yedek) { if (v.kind != NHVehicle.Kind.Car) return SolYuz(v, y0, y1, yedek); (int, int, int, int) k = (v.type, Kaporta(v), Mathf.RoundToInt(y0 * 50), Mathf.RoundToInt(y1 * 50)); if (!yuzler.TryGetValue(k, out float f)) yuzler[k] = f = SolYuz(v, y0, y1, yedek); return f; }
        private static Bounds KutuOlc(NHVehicle v) { if (v.kind != NHVehicle.Kind.Car) return Kutu(v); (int, int) k = (v.type, Kaporta(v)); if (!kutular.TryGetValue(k, out Bounds b)) kutular[k] = b = Kutu(v); return b; }
        private static Bounds Kutu(NHVehicle v)
        {
            Bounds b = new Bounds(Vector3.up * .8f, new Vector3(1.6f, 1.2f, 3)); Matrix4x4 t = v.transform.worldToLocalMatrix; foreach (MeshFilter f in v.GetComponentsInChildren<MeshFilter>()) { if (f.sharedMesh == null) continue; Bounds q = f.sharedMesh.bounds; Matrix4x4 m = t * f.transform.localToWorldMatrix; for (int i = 0; i < 8; i++) b.Encapsulate(m.MultiplyPoint3x4(q.center + Vector3.Scale(q.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)))); } return b;
        }
        /// <summary>Sol yüzün x'i: verilen yükseklik aralığında, kapı bölgesinde (aynalar sayılmaz).</summary>
        private static float SolYuz(NHVehicle v, float y0, float y1, float yedek)
        {
            float en = 0; Matrix4x4 t = v.transform.worldToLocalMatrix; foreach (MeshFilter f in v.GetComponentsInChildren<MeshFilter>())
            {
                Mesh q = f.sharedMesh; if (q == null || !q.isReadable) continue; Matrix4x4 m = t * f.transform.localToWorldMatrix; Vector3[] vs = q.vertices; int[] ix = q.triangles;
                for (int i = 0; i < ix.Length; i += 3) { Vector3 a = m.MultiplyPoint3x4(vs[ix[i]]), b = m.MultiplyPoint3x4(vs[ix[i + 1]]), c = m.MultiplyPoint3x4(vs[ix[i + 2]]); for (int k = 0; k < 7; k++) { Vector3 p = k == 0 ? a : k == 1 ? b : k == 2 ? c : k == 3 ? (a + b) * .5f : k == 4 ? (b + c) * .5f : k == 5 ? (a + c) * .5f : (a + b + c) / 3; if (p.z > -.35f && p.z < .5f && p.y > y0 && p.y < y1) en = Mathf.Max(en, -p.x); } }
            }
            return en > .4f ? en : yedek;
        }
        private void KapiKur(float hw, float h, float ust0) => kapi = KapiYap(arac.transform, arac.basePaint, hw, h, ust0);
        private static Transform KapiYap(Transform kok, NHCol r, float hw, float h, float ust0)
        {
            NHMeshBuilder b = new NHMeshBuilder(); const float en = 1.02f; float bel = h * .58f, alt = h * .2f;
            b.Box(NHMat.Paint, new Vector3(0, (alt + bel) * .5f, -en * .5f), new Vector3(.07f, bel - alt, en), r, true); b.Box(NHMat.Solid, new Vector3(.045f, (alt + bel) * .5f, -en * .5f), new Vector3(.03f, bel - alt - .06f, en - .06f), NHCol.Black, true); b.Box(NHMat.Neon, new Vector3(.064f, bel - .1f, -en * .5f), new Vector3(.01f, .02f, en - .2f), NHCol.Cyan, true); b.Box(NHMat.PaintChrome, new Vector3(-.045f, bel - .1f, -en + .16f), new Vector3(.025f, .03f, .16f), NHCol.Chrome, true);
            float ust = h * .88f, eg = Mathf.Max(.02f, hw - ust0); b.Beam(NHMat.Solid, new Vector3(0, bel, -.04f), new Vector3(eg, ust, -.34f), .04f, NHCol.Black); b.Beam(NHMat.Solid, new Vector3(eg, ust, -.34f), new Vector3(eg, ust, -en + .03f), .04f, NHCol.Black); b.Beam(NHMat.Solid, new Vector3(0, bel, -en + .03f), new Vector3(eg, ust, -en + .03f), .04f, NHCol.Black); Vector3 a = new Vector3(0, bel, -.05f), c = new Vector3(eg, ust, -.34f), d = new Vector3(eg, ust, -en + .03f), e = new Vector3(0, bel, -en + .03f); b.Quad(NHMat.IcCam, a, c, d, e, NHCol.White); b.Quad(NHMat.IcCam, e, d, c, a, NHCol.White);
            GameObject g = b.ToObject("Kapi", kok, true); Transform kapi = g.transform; kapi.localPosition = new Vector3(-hw - .02f, 0, .72f); kapi.localRotation = Quaternion.identity; b = new NHMeshBuilder(); float xa = -hw - .006f, xb = -ust0 - .006f, z0 = .68f, z1 = .72f - en + .04f, yu = h * .86f; b.Quad(NHMat.Solid, new Vector3(xa, alt + .03f, z0), new Vector3(xa, bel, z0), new Vector3(xa, bel, z1), new Vector3(xa, alt + .03f, z1), NHCol.Black); b.Quad(NHMat.Solid, new Vector3(xa, bel, z0), new Vector3(xb, yu, z0 - .3f), new Vector3(xb, yu, z1), new Vector3(xa, bel, z1), NHCol.Black); b.Box(NHMat.Neon, new Vector3(xa, alt + .05f, .72f - en * .5f), new Vector3(.012f, .02f, en - .16f), NHCol.Cyan, true); b.ToObject("KapiBosluk", kapi, false).transform.SetParent(kok, false); return kapi;
        }
        private static void Klip(NHHumanoid h, string ad, float sn, float bas = 0) { if (h is NHRig r) r.Oyna(ad, sn, .1f, bas); }
        private IEnumerator Yer(Transform t, Vector3 a, Vector3 b, float sn, NHHumanoid yuruyen = null, bool gec = false) { for (float s = 0; s < sn;) { float dt = Time.deltaTime; s += dt; if (t == null || arac == null) yield break; float k = Mathf.Clamp01(s / sn); t.position = Vector3.Lerp(a, b, gec ? k : yuruyen != null ? k + (k - k * k) * .35f : k * k * (3 - 2 * k)); if (yuruyen != null) yuruyen.Animate((b - a).magnitude / sn, true, dt); yield return null; } }
        private IEnumerator Kanat(float a, float b, float sn) { for (float s = 0; s < sn; s += Time.deltaTime) { if (kapi == null) yield break; kapi.localRotation = Quaternion.Euler(0, Mathf.Lerp(a, b, s / sn), 0); yield return null; } if (kapi != null) kapi.localRotation = Quaternion.Euler(0, b, 0); }

        private IEnumerator Akis(bool dolu)
        {
            Transform v = arac.transform, o = pl.transform; NHHumanoid h = pl.Beden; Bounds kt = KutuOlc(arac); float boy = Mathf.Clamp(kt.max.y, 1.05f, 1.9f), hw = arac.type >= NHModels.Minibus && arac.kind == NHVehicle.Kind.Car ? NHModels.Yari(arac.type).x : Mathf.Clamp(SolOlc(arac, boy * .25f, boy * .55f, Mathf.Min(-kt.min.x, 1)), .7f, 1.2f); Vector3 Y(float x, float y, float z) => v.TransformPoint(new Vector3(x, y, z + NHModels.Kapi(arac.type).x)); float zem = o.position.y - v.position.y; zem = Mathf.Clamp(zem, -.4f, .4f);
            pl.CalmaBasla(); kamVar = false; KamSec(); Vector3 dur = Y(-hw - .62f, zem, -.12f); Vector3 q = v.InverseTransformPoint(o.position);
            // Arabanın öbür tarafındaysa arkadan ya da önden dolan
            if (q.x > -hw) { float ark = q.z > 0 ? Mathf.Min(kt.max.z, 3) + .5f : Mathf.Max(kt.min.z, -3) - .5f; foreach (Vector3 ara in new[] { new Vector3(Mathf.Max(q.x, hw + .4f), zem, ark), new Vector3(-hw - .6f, zem, ark) }) { Vector3 e = Y(ara.x, ara.y, ara.z); Don(o, e - o.position); yield return Yer(o, o.position, e, Mathf.Max(.12f, (e - o.position).magnitude / 6.5f), h, true); if (arac == null) { Bitir(false); yield break; } } }
            Don(o, dur - o.position); yield return Yer(o, o.position, dur, Mathf.Clamp((dur - o.position).magnitude / 4.5f, .1f, 1.2f), h); if (arac == null) { Bitir(false); yield break; }
            Don(o, v.right); h.Animate(0, true, .02f); KapiKur(hw, boy, Mathf.Min(hw, SolOlc(arac, boy * .8f, boy * .9f, hw - .16f))); Klip(h, "Dugme", .7f, .5f); yield return new WaitForSeconds(.28f); NHSes.Cal("door_open", .5f); yield return Kanat(0, 68, .28f);
            if (dolu)
            {
                int no = Kisiler[Random.Range(0, Kisiler.Length)]; surucu = NHModels.MakeHuman(no, transform); Transform s = surucu.transform; surucu.gameObject.SetActive(true); s.rotation = v.rotation; Vector3 koltuk = Y(-hw * .45f, zem - .28f, .02f); s.position = koltuk - v.up; surucu.Pose(1, 0); if (surucu is NHRig sr) TavanVer(sr, arac, hw, zem); yield return null; if (arac == null || s == null) { Bitir(false); yield break; } s.position = koltuk;   // ilk karede poz henüz oturmamış oluyor: o kare aşağıda durur
               
                Klip(h, "Boks", .75f, .2f); yield return new WaitForSeconds(.14f); Vector3 oy = o.position, og = Y(-hw - .85f, zem, .5f); s.position = Y(-hw * .45f, zem, .02f); Klip(surucu, "Cekilme", 3.25f); for (float t = 0; t < .75f; t += Time.deltaTime) { if (arac == null || s == null) break; o.position = Vector3.Lerp(oy, og, t / .5f); if (t > .3f && h is NHRig hg && hg.Hareket == null) Klip(h, "Boks", .5f, .2f); yield return null; }
                StartCoroutine(Savrul(surucu, -v.right)); surucu = null; yield return new WaitForSeconds(.75f);
            }
            if (arac == null) { Bitir(false); yield break; }
            // Koltuğa geçiş
            Vector3 b0 = o.position, b1 = Y(-hw - .46f, zem, -.02f); Don(o, v.forward); yield return Yer(o, b0, b1, Mathf.Clamp((b1 - b0).magnitude / 3.2f, .1f, .35f), h); if (arac == null) { Bitir(false); yield break; }
            yield return Otur(h as NHRig, hw, zem, boy, true); if (arac == null) { Bitir(false); yield break; } NHSes.Cal("car_door_slam", .6f); yield return new WaitForSeconds(.08f); Bitir(true);
        }
        private static float S(float t, float a, float b) { t = Mathf.Clamp01((t - a) / (b - a)); return t * t * (3 - 2 * t); }
        /// <summary>Koltuğa oturma: sağ ayak içeri, kalça koltuğa, sol ayak içeri, kapı kapanır. gir = false: tersi (iniş).</summary>
        private IEnumerator Otur(NHRig r, float hw, float zem, float boy, bool gir)
        {
            if (r == null) yield break; Transform v = arac.transform, o = pl.transform; Vector3 Y(float x, float y, float z) => v.TransformPoint(new Vector3(x, y, z + NHModels.Kapi(arac.type).x)); r.Birak(); r.Animate(0, true, .02f); o.position = Y(-hw - .46f, zem, -.02f); o.rotation = Quaternion.LookRotation(v.forward); TavanVer(r, arac, hw, zem);
            float kx = -hw * .45f, ky = zem + Mathf.Clamp(Tavan(arac, boy) - .93f, .36f, .72f), sn = gir ? 1.15f : 1f, hs = .93f; bool kapan = false; for (float s = 0; s < sn; s += Time.deltaTime)
            {
                if (arac == null || r == null) { if (r != null) r.ikW = 0; yield break; } float t = s / sn; if (!gir) t = 1 - t; r.Animate(0, true, Time.deltaTime);
                float a = S(t, .02f, .4f), b = S(t, .2f, .66f), c = S(t, .58f, .94f); Vector3 u = v.up; r.ikW = gir ? S(t, 0, .1f) : 1;
                r.ikAyakR = Vector3.Lerp(Y(-hw - .34f, zem + .09f, .02f), Y(kx + .12f, zem + .3f, .56f), a) + u * (.26f * Mathf.Sin(a * Mathf.PI)); r.ikAyakL = Vector3.Lerp(Y(-hw - .6f, zem + .09f, -.06f), Y(kx - .13f, zem + .3f, .5f), c) + u * (.24f * Mathf.Sin(c * Mathf.PI));
                r.ikKalca = Vector3.Lerp(Y(-hw - .46f, zem + hs, -.02f), Y(kx, ky, -.02f), b) - u * (.1f * Mathf.Sin(b * Mathf.PI)); r.ikEgil = 36 * Mathf.Sin(b * Mathf.PI) - 8 * S(t, .8f, 1);
                r.ikR = Y(kx + .12f, ky + .4f, .42f); r.ikElR = S(t, .25f, .6f); r.ikL = Vector3.Lerp(Y(-hw - .02f, boy * .72f, .5f), Y(kx - .14f, ky + .4f, .42f), S(t, .7f, .95f)); r.ikElL = S(t, .05f, .3f);
                if (gir && !kapan && t > .84f) { kapan = true; StartCoroutine(Kanat(68, 0, .26f)); } yield return null;
            }
            if (gir) yield return new WaitForSeconds(.08f); r.ikW = 0; r.ikArac = null;
        }
        /// <summary>Motora binme: sağ bacak selenin üstünden atılır. gir = false: tersi.</summary>
        private IEnumerator Selele(NHRig r, float zem, bool gir)
        {
            if (r == null) yield break; Transform v = arac.transform, o = pl.transform; Vector3 Y(float x, float y, float z) => v.TransformPoint(new Vector3(x, y, z)); r.Birak(); r.Animate(0, true, .02f); o.position = Y(-.46f, zem, -.34f); o.rotation = Quaternion.LookRotation(v.forward); const float hs = .93f, sn = 1.05f;
            for (float s = 0; s < sn; s += Time.deltaTime)
            {
                if (arac == null || r == null) { if (r != null) r.ikW = 0; yield break; } float t = s / sn; if (!gir) t = 1 - t; r.Animate(0, true, Time.deltaTime); r.ikW = gir ? S(t, 0, .1f) : 1;
                float a = S(t, .08f, .72f), b = S(t, .2f, .78f), c = S(t, .78f, 1), g = 1 - a; r.ikAyakR = Y(-.34f, zem + .09f, -.42f) * (g * g * g) + Y(-.45f, 1.35f, -1.75f) * (3 * g * g * a) + Y(.85f, 1.3f, -1.35f) * (3 * g * a * a) + Y(.18f, .36f, -.13f) * (a * a * a);
                r.ikAyakL = Vector3.Lerp(Y(-.42f, zem + .09f, -.2f), Y(-.18f, .36f, -.13f), c); r.ikKalca = Vector3.Lerp(Y(-.46f, zem + hs, -.34f), Y(0, .89f, -.34f), b) + v.up * (.06f * Mathf.Sin(b * Mathf.PI)); r.ikEgil = 22 * S(t, .1f, .6f); r.ikL = Y(-.3f, 1.02f, .36f); r.ikR = Y(.3f, 1.02f, .36f); r.ikElL = S(t, 0, .2f); r.ikElR = S(t, .1f, .4f); yield return null;
            }
            r.ikW = 0;
        }
        private IEnumerator AkisMotor(bool dolu)
        {
            Transform v = arac.transform, o = pl.transform; NHHumanoid h = pl.Beden; Vector3 Y(float x, float y, float z) => v.TransformPoint(new Vector3(x, y, z)); float zem = Mathf.Clamp(o.position.y - v.position.y, -.3f, .3f); pl.CalmaBasla(); kamVar = false; KamSec(); Vector3 q = v.InverseTransformPoint(o.position);
            if (dolu) Surucu(Y(0, zem + .22f, -.34f));
            if (q.x > -.35f) foreach (Vector3 e in new[] { Y(Mathf.Max(q.x, .7f), zem, -1.7f), Y(-.7f, zem, -1.7f) }) { Don(o, e - o.position); yield return Yer(o, o.position, e, Mathf.Max(.12f, (e - o.position).magnitude / 5.5f), h, true); if (arac == null) { Bitir(false); yield break; } }
            if (dolu)
            {
                Vector3 d = Y(-.95f, zem, .35f); Don(o, d - o.position); yield return Yer(o, o.position, d, Mathf.Clamp((d - o.position).magnitude / 4.5f, .1f, 1), h); if (arac == null) { Bitir(false); yield break; } o.rotation = Quaternion.LookRotation(v.right - v.forward * .3f);
                Klip(h, "Boks", .75f, .2f); yield return new WaitForSeconds(.14f); if (surucu != null) { Klip(surucu, "Cekilme", 3.25f); StartCoroutine(Savrul(surucu, -v.right)); surucu = null; } yield return new WaitForSeconds(1.35f); if (arac == null) { Bitir(false); yield break; }
            }
            Vector3 y = Y(-.46f, zem, -.34f); Don(o, y - o.position); yield return Yer(o, o.position, y, Mathf.Clamp((y - o.position).magnitude / 3.5f, .1f, .9f), h); if (arac == null) { Bitir(false); yield break; } yield return Selele(h as NHRig, zem, true); Bitir(arac != null);
        }
        private void Surucu(Vector3 yer) { surucu = NHModels.MakeHuman(Kisiler[Random.Range(0, Kisiler.Length)], transform); surucu.gameObject.SetActive(true); surucu.transform.rotation = arac.transform.rotation; surucu.transform.position = yer; if (arac.kind == NHVehicle.Kind.Bike && surucu is NHRig r) r.Ride(); else surucu.Pose(1, 0); }
        /// <summary>İniş sahnesi oynatılabilir mi: durmuş araç, solu boş.</summary>
        public static bool Inebilir(NHVehicle v) { if (Suruyor || v.kind == NHVehicle.Kind.Boat || v.Speed > 1.6f) return false; Vector3 p = v.transform.TransformPoint(new Vector3(v.kind == NHVehicle.Kind.Bike ? -.5f : -1.45f, 0, -.02f)); float y = NHWorld.SurfaceY(p.x, p.z); return Mathf.Abs(y - v.transform.position.y) < .35f && !Physics.CheckCapsule(new Vector3(p.x, y + .55f, p.z), new Vector3(p.x, y + 1.5f, p.z), .24f, ~(1 << 2), QueryTriggerInteraction.Ignore); }
        public static void In(NHPlayer p, NHVehicle v, Camera c) { if (me == null) me = new GameObject("ArabaCalma").AddComponent<NHCalma>(); me.pl = p; me.arac = v; me.cam = c; v.vel = Vector3.zero; me.StartCoroutine(me.Inis()); }
        private IEnumerator Inis()
        {
            Transform v = arac.transform, o = pl.transform; NHRig r = pl.Beden as NHRig; pl.CalmaBasla(); kamVar = false; KamSec();
            if (arac.kind == NHVehicle.Kind.Bike) yield return Selele(r, Mathf.Clamp(Zem(v.TransformPoint(new Vector3(-.46f, 0, -.34f))) - v.position.y, -.35f, .35f), false);
            else
            {
                Bounds kt = KutuOlc(arac); float boy = Mathf.Clamp(kt.max.y, 1.05f, 1.9f), hw = arac.type >= NHModels.Minibus && arac.kind == NHVehicle.Kind.Car ? NHModels.Yari(arac.type).x : Mathf.Clamp(SolOlc(arac, boy * .25f, boy * .55f, Mathf.Min(-kt.min.x, 1)), .7f, 1.2f), zem = Mathf.Clamp(Zem(v.TransformPoint(new Vector3(-hw - .46f, 0, 0))) - v.position.y, -.35f, .35f);
                KapiKur(hw, boy, Mathf.Min(hw, SolOlc(arac, boy * .8f, boy * .9f, hw - .16f))); NHSes.Cal("door_open", .5f); StartCoroutine(Kanat(0, 68, .3f)); yield return Otur(r, hw, zem, boy, false); if (arac != null) { Vector3 a = o.position, b = v.TransformPoint(new Vector3(-hw - .75f, zem, -.5f)); Don(o, b - a); yield return Yer(o, a, b, .22f, r); yield return Kanat(68, 0, .22f); NHSes.Cal("car_door_slam", .5f); }
            }
            Bitir(false);
        }
        // ------------------------------------------------------------ EKİPLERİN İNİŞİ
        private static readonly System.Collections.Generic.Dictionary<int, Vector2> olcu = new System.Collections.Generic.Dictionary<int, Vector2>();
        /// <summary>Polis gibi NPC'lerin araçtan inişi. sira 0 sürücü (sol ön), 1 sağ ön, 2 sol arka, 3 sağ arka. devam false olursa (vuruldu) hareket kesilir.</summary>
        public static IEnumerator InisNpc(Transform o, NHRig r, NHVehicle arac, int sira, System.Func<bool> devam, System.Action bitti)
        {
            Transform v = arac.transform; Bounds kt = KutuOlc(arac); float boy = Mathf.Clamp(kt.max.y, 1.05f, 1.9f); if (!olcu.TryGetValue(arac.type, out Vector2 en)) { float w = Mathf.Clamp(SolOlc(arac, boy * .25f, boy * .55f, Mathf.Min(-kt.min.x, 1)), .7f, 1.2f); olcu[arac.type] = en = new Vector2(w, Mathf.Min(w, SolOlc(arac, boy * .8f, boy * .9f, w - .16f))); }
            float hw = en.x, x0 = sira % 2 == 0 ? 1 : -1, dz = sira > 1 ? -.98f : 0; if (sira > 1) { o.gameObject.SetActive(false); yield return new WaitForSeconds(.55f); } else yield return new WaitForSeconds(sira * .18f); if (arac == null || !devam()) { bitti(); yield break; }
            // Sağ taraf, sol tarafın aynası: kapı da kişi de aynı köke göre kurulur
            GameObject kok = new GameObject("InisKapi"); kok.transform.SetParent(v, false); kok.transform.localPosition = new Vector3(0, 0, dz); kok.transform.localScale = new Vector3(x0, 1, 1); Transform kapi = KapiYap(kok.transform, arac.basePaint, hw, boy, en.y);
            Vector3 Y(float x, float y, float z) => v.TransformPoint(new Vector3(x * x0, y, z + dz + NHModels.Kapi(arac.type).x + NHModels.Kapi(arac.type).x)); float zem = Mathf.Clamp(Zem(Y(-hw - .46f, 0, 0)) - v.position.y, -.35f, .35f), kx = -hw * .45f, ky = zem + Mathf.Clamp(Tavan(arac, boy) - .93f, .36f, .72f); const float hs = .93f, sn = .95f;
            NHSes.Cal("door_open", .4f); if (r != null) { r.Birak(); r.Animate(0, true, .02f); TavanVer(r, arac, hw, zem); } o.position = Y(-hw - .46f, zem, -.02f); o.rotation = Quaternion.LookRotation(v.forward);
            for (float s = 0; s < sn; s += Time.deltaTime)
            {
                if (arac == null || o == null || !devam()) break; if (!o.gameObject.activeSelf) o.gameObject.SetActive(true); kapi.localRotation = Quaternion.Euler(0, 68 * S(s, 0, .28f), 0); if (r != null)
                {
                    float t = 1 - s / sn, a = S(t, .02f, .4f), b = S(t, .2f, .66f), c = S(t, .58f, .94f); Vector3 u = v.up; r.Animate(0, true, Time.deltaTime); r.ikW = 1;
                    Vector3 ic = Vector3.Lerp(Y(-hw - .34f, zem + .09f, .02f), Y(kx + .12f, zem + .3f, .56f), a) + u * (.26f * Mathf.Sin(a * Mathf.PI)), dis = Vector3.Lerp(Y(-hw - .6f, zem + .09f, -.06f), Y(kx - .13f, zem + .3f, .5f), c) + u * (.24f * Mathf.Sin(c * Mathf.PI)), eIc = Y(kx + .12f, ky + .4f, .42f), eDis = Vector3.Lerp(Y(-hw - .02f, boy * .72f, .5f), Y(kx - .14f, ky + .4f, .42f), S(t, .7f, .95f)); float wIc = S(t, .25f, .6f), wDis = S(t, .05f, .3f);
                    if (x0 > 0) { r.ikAyakR = ic; r.ikAyakL = dis; r.ikR = eIc; r.ikL = eDis; r.ikElR = wIc; r.ikElL = wDis; } else { r.ikAyakL = ic; r.ikAyakR = dis; r.ikL = eIc; r.ikR = eDis; r.ikElL = wIc; r.ikElR = wDis; }
                    r.ikKalca = Vector3.Lerp(Y(-hw - .46f, zem + hs, -.02f), Y(kx, ky, -.02f), b) - u * (.1f * Mathf.Sin(b * Mathf.PI)); r.ikEgil = 36 * Mathf.Sin(b * Mathf.PI) - 8 * S(t, .8f, 1);
                }
                yield return null;
            }
            if (r != null) { r.ikW = 0; r.ikArac = null; } if (arac != null && o != null && devam()) { Vector3 a = o.position, b = Y(-hw - .8f, zem, -.62f); { Vector3 yn = b - a; yn.y = 0; if (yn.sqrMagnitude > .01f) o.rotation = Quaternion.LookRotation(yn); } for (float s = 0; s < .3f; s += Time.deltaTime) { if (o == null || !devam()) break; o.position = Vector3.Lerp(a, b, s / .3f); if (r != null) r.Animate((b - a).magnitude / .3f, true, Time.deltaTime); yield return null; } }
            bitti(); for (float s = 0; s < .24f && kapi != null; s += Time.deltaTime) { kapi.localRotation = Quaternion.Euler(0, 68 * (1 - s / .24f), 0); yield return null; } if (kok != null) Destroy(kok); NHSes.Cal("car_door_slam", .4f);
        }
        /// <summary>Ön koltuğun üstündeki iç tavan (araca göre y). Üstü açık ya da ölçülemeyen araçta 0.</summary>
        public static float IcTavan(NHVehicle a)
        {
            if (icTavan.TryGetValue(a.type, out float t)) return t; float hw = NHModels.Yari(a.type).x * .45f, zk = NHModels.Kapi(a.type).x; Vector2[] n = new Vector2[9]; float[] y = new float[9]; for (int i = 0; i < 9; i++) n[i] = new Vector2(-hw + (i % 3 - 1) * .12f, zk - .28f + i / 3 * .2f); Matrix4x4 ters = a.transform.worldToLocalMatrix;
            foreach (MeshFilter f in a.GetComponentsInChildren<MeshFilter>())
            {
                Mesh q = f.sharedMesh; if (q == null || !q.isReadable || f.name == "Kapi" || f.name == "KapiBosluk") continue; Matrix4x4 m = ters * f.transform.localToWorldMatrix; Vector3[] v = q.vertices; for (int i = 0; i < v.Length; i++) v[i] = m.MultiplyPoint3x4(v[i]); int[] ix = q.triangles;
                for (int i = 0; i < ix.Length; i += 3)
                {
                    Vector3 p0 = v[ix[i]], p1 = v[ix[i + 1]], p2 = v[ix[i + 2]]; float D = (p1.z - p2.z) * (p0.x - p2.x) + (p2.x - p1.x) * (p0.z - p2.z); if (Mathf.Abs(D) < 1e-7f) continue;
                    for (int k = 0; k < 9; k++) { float l0 = ((p1.z - p2.z) * (n[k].x - p2.x) + (p2.x - p1.x) * (n[k].y - p2.z)) / D, l1 = ((p2.z - p0.z) * (n[k].x - p2.x) + (p0.x - p2.x) * (n[k].y - p2.z)) / D, l2 = 1 - l0 - l1; if (l0 >= 0 && l1 >= 0 && l2 >= 0) y[k] = Mathf.Max(y[k], l0 * p0.y + l1 * p1.y + l2 * p2.y); }
                }
            }
            System.Array.Sort(y); t = y[2]; return icTavan[a.type] = t < .95f ? 0 : t - .045f;
        }
        private static readonly Dictionary<int, float> icTavan = new Dictionary<int, float>();
        public static bool TavanKapali;   // yalnız ölçüm: eski hâliyle karşılaştırmak için
        private static void TavanVer(NHRig r, NHVehicle a, float hw, float zem) { float t = TavanKapali || a.kind != NHVehicle.Kind.Car ? 0 : IcTavan(a); r.ikArac = t > 0 ? a.transform : null; r.ikTavan = t; r.ikKenar = hw - .1f; r.ikTaban = Mathf.Max(.24f, Mathf.Min(zem + .3f, t - .8f)); }
        /// <summary>Tepe lambası ve taksi tabelası tavan sayılmaz.</summary>
        private static float Tavan(NHVehicle a, float boy) => a.type == NHModels.Polis ? 1.29f : a.type == NHModels.Taxi ? Mathf.Min(boy, 1.4f) : a.polis ? Mathf.Min(boy, a.type == NHModels.Suv ? 1.62f : 1.4f) : boy;
        private static float Zem(Vector3 p) => NHWorld.SurfaceY(p.x, p.z);
        private int donNo;
        /// <summary>Yumuşak dönüş: saniyede 620 derece. Yeni dönüş eskisini bırakır.</summary>
        private void Don(Transform t, Vector3 d) { d.y = 0; if (d.sqrMagnitude > .01f) StartCoroutine(Cevir(t, Quaternion.LookRotation(d), ++donNo)); }
        private IEnumerator Cevir(Transform t, Quaternion q, int no) { while (t != null && no == donNo) { t.rotation = Quaternion.RotateTowards(t.rotation, q, 620 * Time.deltaTime); if (Quaternion.Angle(t.rotation, q) < .1f) yield break; yield return null; } }
        private void Bitir(bool bin) { Goster(); if (kapi != null) Destroy(kapi.gameObject); if (arac != null) { Transform q = arac.transform.Find("KapiBosluk"); if (q != null) Destroy(q.gameObject); } if (surucu != null) Destroy(surucu.gameObject); surucu = null; kapi = null; NHVehicle v = arac; arac = null; pl.CalmaBitti(bin ? v : null); }
        /// <summary>Dışarı atılan sürücü yere kapaklanır, söylenir, kalkıp kaçar.</summary>
        private IEnumerator Savrul(NHHumanoid h, Vector3 yon)
        {
            Transform t = h.transform; float y00 = t.position.y; for (float s = 0; s < 2.45f; s += Time.deltaTime) { if (t == null) yield break; if (h is NHRig g) { Vector3 q = t.position; q.y = Mathf.Lerp(y00, Zem(g.Kalca), s / 1.2f); t.position = q; } yield return null; }
            NHHud.Toast("Sürücü: " + Laf[Random.Range(0, Laf.Length)]); if (h is NHRig r) { Vector3 k = r.Kalca; k.y = Zem(k); t.position = k; r.Oyna("Kalk", 5.5f, .3f); yield return new WaitForSeconds(5f); if (t == null) yield break; r.Birak(); yield return new WaitForSeconds(.2f); }
            float yaw = Quaternion.LookRotation(yon).eulerAngles.y, y0 = yaw + Random.Range(-35, 35); for (float s = 0; s < 14 && t != null; s += Time.deltaTime) { Vector3 f = Quaternion.Euler(0, y0, 0) * Vector3.forward; if (Physics.Raycast(t.position + Vector3.up, f, 1.4f, ~(1 << 2), QueryTriggerInteraction.Ignore)) y0 += 70; float dt = Time.deltaTime; t.rotation = Quaternion.RotateTowards(t.rotation, Quaternion.Euler(0, y0, 0), 420 * dt); Vector3 p = t.position + t.forward * 4.6f * dt; p.y = Zem(p); t.position = p; h.Animate(4.6f, true, dt); if (s > 5 && (p - pl.WorldPos).sqrMagnitude > 45 * 45) break; yield return null; } if (t != null) Destroy(t.gameObject);
        }
        private Vector3 kamYer; private readonly System.Collections.Generic.List<NHHumanoid> yakin = new System.Collections.Generic.List<NHHumanoid>(); private readonly System.Collections.Generic.List<Renderer> gizli = new System.Collections.Generic.List<Renderer>();
        private void Goster() { foreach (Renderer q in gizli) if (q != null) q.forceRenderingOff = false; gizli.Clear(); yakin.Clear(); }
        /// <summary>Kamera ile kapının arasına giren yayayı sahne boyunca çizmez.</summary>
        private void Ara(Vector3 a, Vector3 b)
        {
            Vector3 d = b - a; float m = d.magnitude; d /= m; for (int i = yakin.Count - 1; i >= 0; i--) { NHHumanoid h = yakin[i]; if (h == null) { yakin.RemoveAt(i); continue; } Vector3 e = h.transform.position + Vector3.up; float s = Mathf.Clamp(Vector3.Dot(e - a, d), 0, m * .7f); if ((a + d * s - e).magnitude > .95f) continue; foreach (Renderer q in h.GetComponentsInChildren<Renderer>()) { q.forceRenderingOff = true; gizli.Add(q); } yakin.RemoveAt(i); }
        }
        /// <summary>Önü en açık kamera yerini seçer: insan ve araç kapatmasın.</summary>
        private void KamSec()
        {
            Transform v = arac.transform; Vector3 bak = v.TransformPoint(new Vector3(-1.1f, .95f, -.1f)); float iyi = 1e9f; Goster(); System.Collections.Generic.List<Vector3> eng = new System.Collections.Generic.List<Vector3>(); foreach (NHHumanoid h in FindObjectsByType<NHHumanoid>(FindObjectsSortMode.None)) if (h != pl.Beden && (h.transform.position - bak).sqrMagnitude < 81) { eng.Add(h.transform.position + Vector3.up); yakin.Add(h); }
            Vector3[] yer = { new Vector3(-4.3f, 1.75f, -3.1f), new Vector3(-4.3f, 1.75f, 3.1f), new Vector3(-5.2f, 2.1f, -.6f), new Vector3(-2.6f, 2.5f, -4.8f), new Vector3(-2.6f, 2.5f, 4.8f), new Vector3(-3.6f, 3.6f, -3.4f) };
            for (int i = 0; i < yer.Length; i++)
            {
                Vector3 k = v.TransformPoint(yer[i]), d = k - bak; float m = d.magnitude, puan = i * .4f + (yer[i].z > 1 ? 3 : 0); d /= m; if (Physics.SphereCast(bak, .2f, d, out RaycastHit h, m, ~(1 << 2), QueryTriggerInteraction.Ignore)) puan += (m - h.distance) * 3; foreach (RaycastHit q in Physics.SphereCastAll(bak, .25f, d, m, 1 << 2, QueryTriggerInteraction.Ignore)) if (!q.transform.IsChildOf(v) && !q.transform.IsChildOf(pl.transform)) puan += 4;
                foreach (Vector3 e in eng) { float s = Mathf.Clamp(Vector3.Dot(e - bak, d), 0, m + .8f); if (s > .8f && (bak + d * s - e).magnitude < .95f) puan += 4; } if (puan < iyi) { iyi = puan; kamYer = yer[i]; }
            }
        }
        private void LateUpdate()
        {
            if (arac == null || cam == null) return; Transform v = arac.transform; Vector3 bak = v.TransformPoint(new Vector3(-1.1f, .95f, -.1f)), ist = v.TransformPoint(kamYer), d = ist - bak; float m = d.magnitude; if (Physics.SphereCast(bak, .2f, d / m, out RaycastHit h, m, ~(1 << 2), QueryTriggerInteraction.Ignore)) ist = bak + d / m * Mathf.Max(1.2f, h.distance);
            if (!kamVar) { kamP = cam.transform.position; kamVar = true; } kamP = Vector3.Lerp(kamP, ist, 1 - Mathf.Exp(-6 * Time.deltaTime)); cam.transform.position = kamP; Ara(kamP, bak); cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, Quaternion.LookRotation(bak - kamP), 1 - Mathf.Exp(-9 * Time.deltaTime));
        }
    }
}
