using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kurşun yiyen kişi hemen ölmez: sendeler, yere çöker, sürünür, kan kaybeder ve bir süre sonra ölür. Kafadan ya da ağır silahla vurulan anında düşer. Çocuklar buraya hiç gelmez.</summary>
    public class NHYara : MonoBehaviour
    {
        private enum Hal { Sendele, Cok, Surun, Dus, Olu }
        private static readonly List<NHYara> hepsi = new List<NHYara>(); private static readonly List<GameObject> lekeler = new List<GameObject>(); private static Material kan; private static Mesh[] sekil;
        private NHRig rig; private Hal hal; private float t, sure, damla, yaw, omur, hiz; private bool olduMu; private GameObject gol; private System.Action<Vector3> olunce;
        public static int Sayi => hepsi.Count;
        /// <param name="guc">Silahın itişi; 6 ve üstü (pompalı, ağır tabanca, keskin nişancı) çoğu zaman anında düşürür.</param>
        public static void Vur(int kisi, Vector3 p, float yaw, Vector3 it, Transform ust, bool kafa, float guc, System.Action<Vector3> olunce = null)
        {
            if (kafa || guc >= 6 && Random.value < .7f || hepsi.Count >= 8) { NHRagdoll.Spawn(kisi, p + Vector3.up * .04f, yaw, it, ust); Leke(p + new Vector3(it.x, 0, it.z).normalized * .5f, .75f, 6); olunce?.Invoke(p); return; }
            NHHumanoid h = NHModels.MakeHuman(kisi, ust); h.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); h.gameObject.SetActive(true); if (!(h is NHRig r)) { Destroy(h.gameObject); NHRagdoll.Spawn(kisi, p, yaw, it, ust); olunce?.Invoke(p); return; }
            NHYara y = h.gameObject.AddComponent<NHYara>(); y.rig = r; y.yaw = yaw; y.olunce = olunce; y.hiz = Random.Range(.24f, .36f); hepsi.Add(y); if (Random.value < .4f) y.Gec(Hal.Dus, 5); else y.Gec(Hal.Sendele, Random.Range(.35f, .8f)); Leke(p, .14f, .4f);
        }
        /// <summary>Yaralıya isabet: ayaktaysa gövde boyu, yerdeyse yere yakın bakılır; isabet öldürür.</summary>
        public static bool Isabet(Vector3 o, Vector3 d, float max, float guc, out Vector3 at)
        {
            at = o; NHYara b = null; float bt = max; foreach (NHYara y in hepsi)
            {
                if (y == null || y.olduMu) continue; float boy = y.Yerde ? .3f : .95f; Vector3 c = y.rig.Bas; c = Vector3.Lerp(y.transform.position, new Vector3(c.x, y.transform.position.y, c.z), .5f) + Vector3.up * boy - o; float k = Vector3.Dot(c, d); if (k < 0 || k > bt) continue; Vector3 e = c - d * k; float yan = y.Yerde ? .6f : .32f; if (e.x * e.x + e.z * e.z < yan * yan && Mathf.Abs(e.y) < (y.Yerde ? .4f : .9f)) { b = y; bt = k; }
            }
            if (b == null) return false; at = o + d * bt; b.Ol(new Vector3(d.x, .1f, d.z) * Mathf.Min(guc, 4) * .6f, true); return true;
        }
        public static void Patla(Vector3 p, float r) { for (int i = hepsi.Count - 1; i >= 0; i--) { NHYara y = hepsi[i]; if (y == null || y.olduMu) continue; Vector3 d = y.transform.position - p; if (d.sqrMagnitude < r * r) y.Ol(d.normalized * 5 + Vector3.up * 4, true); } }
        private bool Yerde => hal == Hal.Surun || hal == Hal.Cok && t > 1.6f || hal == Hal.Dus && t > 3.4f || hal == Hal.Olu;
        private void Gec(Hal h, float sn) { hal = h; t = 0; sure = sn; }
        private void Update()
        {
            float dt = Time.deltaTime; t += dt; omur += dt; if (olduMu) { if (omur > 45) Destroy(gameObject); return; }
            Vector3 f = Quaternion.Euler(0, yaw, 0) * Vector3.forward, p = transform.position; damla -= dt;
            switch (hal)
            {
                case Hal.Sendele: rig.Tut("Karin", .3f, .18f); p += f * dt * .22f * Mathf.Max(0, Mathf.Sin(t * 3)); if (damla <= 0) { damla = .7f; Leke(p, .09f, .2f); } if (t > sure) Gec(Hal.Cok, 2.9f); break;
                case Hal.Cok: rig.Tut("YereCok", .3f, .3f); if (t > sure) Gec(Hal.Surun, Random.Range(6f, 13f)); break;
                case Hal.Surun:
                    rig.Tut("Surun", .3f, .25f); float son = Mathf.Clamp01((sure - t) / 3f); Vector3 q = p + f * dt * hiz * son; if (!NHChunkData.InBld(q.x + f.x * .8f, q.z + f.z * .8f, .3f)) p = q; rig.Hiz(Mathf.Lerp(.35f, 1, son)); if (damla <= 0) { damla = .55f; Leke(p - f * .25f, Random.Range(.12f, .2f), .5f); } if (t > sure) { rig.Hiz(1); Ol(Vector3.zero, true); return; } break;
                case Hal.Dus: rig.Tut("CanCekis", .5f, .15f); if (t > 3.6f && gol == null) gol = Leke(rig.Bas + Vector3.down * .1f, .6f, 9); if (t > sure) { Ol(Vector3.zero, true); return; } break;
            }
            p.y = NHWorld.SurfaceY(p.x, p.z); if (Physics.Raycast(p + Vector3.up * 1.1f, Vector3.down, out RaycastHit h, 1.8f, ~(1 << 2), QueryTriggerInteraction.Ignore)) p.y = h.point.y; transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0));
        }
        private void Ol(Vector3 it, bool gevse)
        {
            olduMu = true; hal = Hal.Olu; omur = 0; hepsi.Remove(this); Vector3 p = rig.Bas; p.y = transform.position.y; if (gol == null) Leke(p, .7f, 10); if (gevse) rig.Limp(it); else rig.Tut("CanCekis", 60, .1f); olunce?.Invoke(transform.position); olunce = null;
        }
        private void OnDestroy() { hepsi.Remove(this); }
        /// <summary>Yerde büyüyen ıslak kan lekesi; en çok 70 tane durur, eskisi silinir.</summary>
        public static GameObject Leke(Vector3 p, float r, float buyu)
        {
            if (kan == null) { kan = new Material(NHMaterials.Get(NHMat.Solid)) { name = "NH_Kan" }; if (kan.HasProperty("_BaseColor")) kan.SetColor("_BaseColor", new Color(.2f, .006f, .008f)); if (kan.HasProperty("_BaseMap")) kan.SetTexture("_BaseMap", null); if (kan.HasProperty("_Smoothness")) kan.SetFloat("_Smoothness", .86f); sekil = new Mesh[5]; for (int i = 0; i < 5; i++) sekil[i] = Sekil(i); }
            Vector3 n = Vector3.up; if (Physics.Raycast(p + Vector3.up * .8f, Vector3.down, out RaycastHit h, 2.5f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { p = h.point; n = h.normal; } else p.y = NHWorld.SurfaceY(p.x, p.z);
            GameObject g = new GameObject("Kan"); g.transform.SetPositionAndRotation(p + n * .012f, Quaternion.FromToRotation(Vector3.up, n) * Quaternion.Euler(0, Random.Range(0, 360), 0)); g.AddComponent<MeshFilter>().sharedMesh = sekil[Random.Range(0, 5)]; MeshRenderer m = g.AddComponent<MeshRenderer>(); m.sharedMaterial = kan; m.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            NHKan k = g.AddComponent<NHKan>(); k.r = r; k.sure = buyu; lekeler.Add(g); if (lekeler.Count > 70) { if (lekeler[0] != null) Destroy(lekeler[0]); lekeler.RemoveAt(0); } return g;
        }
        private static Mesh Sekil(int s)
        {
            const int N = 40; Vector3[] v = new Vector3[N + 1]; Vector3[] nr = new Vector3[N + 1]; Color[] c = new Color[N + 1]; int[] u = new int[N * 3]; nr[0] = Vector3.up; c[0] = Color.white;
            for (int i = 0; i < N; i++) { float a = i * Mathf.PI * 2 / N, r = .82f + .16f * Mathf.Sin(a * 3 + s * 1.7f) + .1f * Mathf.Sin(a * 5 + s * 2.9f) + .07f * Mathf.Sin(a * 9 + s); v[i + 1] = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); nr[i + 1] = new Vector3(Mathf.Cos(a) * .5f, 1, Mathf.Sin(a) * .5f).normalized; c[i + 1] = Color.white; u[i * 3] = 0; u[i * 3 + 1] = (i + 1) % N + 1; u[i * 3 + 2] = i + 1; }
            Mesh m = new Mesh { name = "Kan_" + s, vertices = v, normals = nr, colors = c, uv = new Vector2[N + 1], triangles = u }; m.RecalculateBounds(); return m;
        }
    }
    public class NHKan : MonoBehaviour
    {
        public float r, sure; private float t;
        private void Update() { t += Time.deltaTime; if (t > 90) { Destroy(gameObject); return; } float k = Mathf.Clamp01(t / Mathf.Max(.05f, sure)); k = 1 - (1 - k) * (1 - k); float s = r * Mathf.Lerp(.25f, 1, k) * Mathf.Clamp01((90 - t) / 4); transform.localScale = new Vector3(s, 1, s); }
    }
}
