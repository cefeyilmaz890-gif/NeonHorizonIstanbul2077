using System.Collections;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Arabaya binme ve araba çalma: kapıya yürü, kapıyı aç, varsa sürücüyü tutup dışarı at, otur, kapıyı kapat.</summary>
    public class NHCalma : MonoBehaviour
    {
        private static NHCalma me; private NHPlayer pl; private NHVehicle arac; private NHHumanoid surucu; private Transform kapi; private Camera cam; private Vector3 kamP; private bool kamVar;
        // Yetişkin sürücü modelleri
        private static readonly int[] Kisiler = { 3, 5, 7, 8, 22, 25, 27, 33 };
        private static readonly string[] Laf = { "Arabam! Daha taksiti bitmedi!", "İn dedin indim, bari telefonumu ver!", "Kasko yapmıştım, hayırlı olsun!", "Bagajda annemin börekleri var, onları geri getir!", "Plakanı aldım! Yani benim plakam o!", "Yavaş kullan bari, balatalar yeni!" };
        public static bool Suruyor => me != null && me.arac != null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;

        /// <summary>varyant: sürücü modeli; -1 boş araba.</summary>
        public static void Bin(NHPlayer p, NHVehicle v, bool dolu, Camera c)
        {
            if (Suruyor) return; if (me == null) me = new GameObject("ArabaCalma").AddComponent<NHCalma>(); me.pl = p; me.arac = v; me.cam = c; me.StartCoroutine(me.Akis(dolu));
        }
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
        private void KapiKur(float hw, float h, float ust0)
        {
            NHMeshBuilder b = new NHMeshBuilder(); NHCol r = arac.basePaint; const float en = 1.02f; float bel = h * .58f, alt = h * .2f;
            b.Box(NHMat.Paint, new Vector3(0, (alt + bel) * .5f, -en * .5f), new Vector3(.07f, bel - alt, en), r, true); b.Box(NHMat.Solid, new Vector3(.045f, (alt + bel) * .5f, -en * .5f), new Vector3(.03f, bel - alt - .06f, en - .06f), NHCol.Black, true); b.Box(NHMat.Neon, new Vector3(.064f, bel - .1f, -en * .5f), new Vector3(.01f, .02f, en - .2f), NHCol.Cyan, true); b.Box(NHMat.PaintChrome, new Vector3(-.045f, bel - .1f, -en + .16f), new Vector3(.025f, .03f, .16f), NHCol.Chrome, true);
            float ust = h * .88f, eg = Mathf.Max(.02f, hw - ust0); b.Beam(NHMat.Solid, new Vector3(0, bel, -.04f), new Vector3(eg, ust, -.34f), .04f, NHCol.Black); b.Beam(NHMat.Solid, new Vector3(eg, ust, -.34f), new Vector3(eg, ust, -en + .03f), .04f, NHCol.Black); b.Beam(NHMat.Solid, new Vector3(0, bel, -en + .03f), new Vector3(eg, ust, -en + .03f), .04f, NHCol.Black); Vector3 a = new Vector3(0, bel, -.05f), c = new Vector3(eg, ust, -.34f), d = new Vector3(eg, ust, -en + .03f), e = new Vector3(0, bel, -en + .03f); b.Quad(NHMat.IcCam, a, c, d, e, NHCol.White); b.Quad(NHMat.IcCam, e, d, c, a, NHCol.White);
            GameObject g = b.ToObject("Kapi", arac.transform, true); kapi = g.transform; kapi.localPosition = new Vector3(-hw - .02f, 0, .72f); kapi.localRotation = Quaternion.identity; b = new NHMeshBuilder(); float xa = -hw - .006f, xb = -ust0 - .006f, z0 = .68f, z1 = .72f - en + .04f, yu = h * .86f; b.Quad(NHMat.Solid, new Vector3(xa, alt + .03f, z0), new Vector3(xa, bel, z0), new Vector3(xa, bel, z1), new Vector3(xa, alt + .03f, z1), NHCol.Black); b.Quad(NHMat.Solid, new Vector3(xa, bel, z0), new Vector3(xb, yu, z0 - .3f), new Vector3(xb, yu, z1), new Vector3(xa, bel, z1), NHCol.Black); b.Box(NHMat.Neon, new Vector3(xa, alt + .05f, .72f - en * .5f), new Vector3(.012f, .02f, en - .16f), NHCol.Cyan, true); b.ToObject("KapiBosluk", kapi, false).transform.SetParent(arac.transform, false);
        }
        private static void Klip(NHHumanoid h, string ad, float sn, float bas = 0) { if (h is NHRig r) r.Oyna(ad, sn, .1f, bas); }
        private IEnumerator Yer(Transform t, Vector3 a, Vector3 b, float sn, NHHumanoid yuruyen = null) { for (float s = 0; s < sn;) { float dt = Time.deltaTime; s += dt; if (t == null || arac == null) yield break; float k = Mathf.Clamp01(s / sn); t.position = Vector3.Lerp(a, b, k * k * (3 - 2 * k)); if (yuruyen != null) yuruyen.Animate((b - a).magnitude / sn, true, dt); yield return null; } }
        private IEnumerator Kanat(float a, float b, float sn) { for (float s = 0; s < sn; s += Time.deltaTime) { if (kapi == null) yield break; kapi.localRotation = Quaternion.Euler(0, Mathf.Lerp(a, b, s / sn), 0); yield return null; } if (kapi != null) kapi.localRotation = Quaternion.Euler(0, b, 0); }

        private IEnumerator Akis(bool dolu)
        {
            Transform v = arac.transform, o = pl.transform; NHHumanoid h = pl.Beden; Bounds kt = Kutu(arac); float boy = Mathf.Clamp(kt.max.y, 1.05f, 1.9f), hw = Mathf.Clamp(SolYuz(arac, boy * .25f, boy * .55f, Mathf.Min(-kt.min.x, 1)), .7f, 1.2f); Vector3 Y(float x, float y, float z) => v.TransformPoint(new Vector3(x, y, z)); float zem = o.position.y - v.position.y; zem = Mathf.Clamp(zem, -.4f, .4f);
            pl.CalmaBasla(); kamVar = false; KamSec(); Vector3 dur = Y(-hw - .62f, zem, -.12f); Vector3 q = v.InverseTransformPoint(o.position);
            // Arabanın öbür tarafındaysa arkadan ya da önden dolan
            if (q.x > -hw) { float ark = q.z > 0 ? Mathf.Min(kt.max.z, 3) + .5f : Mathf.Max(kt.min.z, -3) - .5f; foreach (Vector3 ara in new[] { new Vector3(Mathf.Max(q.x, hw + .4f), zem, ark), new Vector3(-hw - .6f, zem, ark) }) { Vector3 e = Y(ara.x, ara.y, ara.z); Don(o, e - o.position); yield return Yer(o, o.position, e, Mathf.Max(.12f, (e - o.position).magnitude / 6.5f), h); if (arac == null) { Bitir(false); yield break; } } }
            Don(o, dur - o.position); yield return Yer(o, o.position, dur, Mathf.Clamp((dur - o.position).magnitude / 4.5f, .1f, 1.2f), h); if (arac == null) { Bitir(false); yield break; }
            o.rotation = Quaternion.LookRotation(v.right); h.Animate(0, true, .02f); KapiKur(hw, boy, Mathf.Min(hw, SolYuz(arac, boy * .8f, boy * .9f, hw - .16f))); Klip(h, "Dugme", .7f, .5f); yield return new WaitForSeconds(.28f); NHSes.Cal("door_open", .5f); yield return Kanat(0, 68, .28f);
            if (dolu)
            {
                int no = Kisiler[Random.Range(0, Kisiler.Length)]; surucu = NHModels.MakeHuman(no, transform); Transform s = surucu.transform; surucu.gameObject.SetActive(true); s.rotation = v.rotation; Vector3 koltuk = Y(-hw * .45f, zem - .28f, .02f); s.position = koltuk; surucu.Pose(1, 0);
                Klip(h, "Boks", .75f, .2f); yield return new WaitForSeconds(.14f); Quaternion r0 = s.rotation, r1 = Quaternion.LookRotation(-v.right); Vector3 disi = Y(-hw - .75f, zem, -.75f); Klip(surucu, "Darbe", 1.2f); Vector3 oy = o.position, og = Y(-hw - .8f, zem, .42f);
                for (float t = 0; t < .42f; t += Time.deltaTime) { if (arac == null || s == null) break; float k = t / .42f; s.position = Vector3.Lerp(koltuk, disi, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * .12f; s.rotation = Quaternion.Slerp(r0, r1, k); o.position = Vector3.Lerp(oy, og, k); yield return null; }
                StartCoroutine(Savrul(surucu, disi, Y(-hw - 2.7f, zem, -1.3f), -v.right)); surucu = null; yield return new WaitForSeconds(.3f);
            }
            if (arac == null) { Bitir(false); yield break; }
            // Koltuğa geçiş
            o.rotation = Quaternion.LookRotation(v.forward); if (h is NHRig hr) hr.Birak(); Vector3 b0 = o.position, b1 = Y(-hw * .45f, zem - .3f, .02f); for (float t = 0; t < .42f; t += Time.deltaTime) { if (arac == null) { Bitir(false); yield break; } float k = t / .42f; o.position = Vector3.Lerp(b0, b1, k * k * (3 - 2 * k)); h.Pose(1, t); yield return null; }
            yield return Kanat(68, 0, .2f); NHSes.Cal("car_door_slam", .6f); yield return new WaitForSeconds(.08f); Bitir(true);
        }
        private static void Don(Transform t, Vector3 d) { d.y = 0; if (d.sqrMagnitude > .01f) t.rotation = Quaternion.LookRotation(d); }
        private void Bitir(bool bin) { Goster(); if (kapi != null) Destroy(kapi.gameObject); if (arac != null) { Transform q = arac.transform.Find("KapiBosluk"); if (q != null) Destroy(q.gameObject); } if (surucu != null) Destroy(surucu.gameObject); surucu = null; kapi = null; NHVehicle v = arac; arac = null; pl.CalmaBitti(bin ? v : null); }
        /// <summary>Dışarı atılan sürücü yere kapaklanır, söylenir, kalkıp kaçar.</summary>
        private IEnumerator Savrul(NHHumanoid h, Vector3 a, Vector3 b, Vector3 yon)
        {
            Transform t = h.transform; float Zem(Vector3 p) => NHWorld.SurfaceY(p.x, p.z); float fark = a.y - Zem(a); Klip(h, "Dusme", 2.6f, .25f); for (float s = 0; s < .5f; s += Time.deltaTime) { if (t == null) yield break; float k = s / .5f; Vector3 p = Vector3.Lerp(a, b, 1 - (1 - k) * (1 - k)); p.y = Zem(p) + Mathf.Lerp(fark, 0, k); t.position = p; yield return null; }
            NHHud.Toast("Sürücü: " + Laf[Random.Range(0, Laf.Length)]); yield return new WaitForSeconds(2.2f); if (t == null) yield break; if (h is NHRig r) r.Birak(); yield return new WaitForSeconds(.35f);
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
