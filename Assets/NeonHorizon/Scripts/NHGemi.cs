using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Boğaz ve Marmara'da gemi trafiği: konteyner gemisi, tanker, şilep, yolcu gemisi, arabalı vapur, tur gemisi. Rota haritadaki derin sudan bulunur; gemiler sağdan gider, dalgada hafif sallanır, düdük çalar.</summary>
    public class NHGemi : MonoBehaviour
    {
        private class Gemi { public Transform t; public string ad; public float boy, hiz, yol, yan, faz, duduk; public int yon; public Renderer[] r; }
        private static readonly (string ad, float boy, float hiz, int yon, float bas)[] Filo = { ("cargo-container-ship", 190, 5.2f, 1, .12f), ("oil-tanker-ship", 175, 4.6f, -1, .30f), ("cargo-freighter-ship", 125, 5f, 1, .55f), ("vintage-ocean-liner", 185, 5.6f, -1, .72f), ("river-cruise-ship", 68, 6.4f, 1, .84f), ("passenger-car-ferry", 78, 6.8f, -1, .06f) };
        private const int N = 125; private const float H = 80, Yari = 5000;   // 80 m'lik rota ızgarası
        private readonly List<Gemi> gemiler = new List<Gemi>(); private readonly List<Vector2> rota = new List<Vector2>(); private float[] mesafe; private float uzun; private Transform oyuncu; private AudioSource ses; private AudioClip dudukSesi; private static NHGemi me;
        public static int Say => me == null ? 0 : me.gemiler.Count; public static float RotaBoyu => me == null ? 0 : me.uzun;
        public static Vector3 Yer(int i) => me.gemiler[i].t.position; public static string Ad(int i) => me.gemiler[i].ad; public static Vector3 Ileri(int i) => me.gemiler[i].t.forward;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;
        public static NHGemi Kur(Transform k, Transform o)
        {
            NHVapur.Kur(k, o); me = new GameObject("Gemiler").AddComponent<NHGemi>(); me.transform.SetParent(k, false); me.oyuncu = o; if (!me.RotaBul()) { Debug.LogWarning("NEON HORIZON: gemi rotası bulunamadı"); return me; }
            foreach (var f in Filo) { GameObject p = Resources.Load<GameObject>("NeonHorizon/Gemi/Pre/" + f.ad); if (p == null) { Debug.LogWarning("NEON HORIZON: gemi yok " + f.ad); continue; } GameObject g = Instantiate(p, me.transform); g.name = f.ad; Donat(g, f.boy); me.gemiler.Add(new Gemi { t = g.transform, ad = f.ad, boy = f.boy, hiz = f.hiz, yon = f.yon, yol = f.bas * me.uzun, yan = Mathf.Lerp(34, 60, (f.boy - 60) / 170), faz = f.bas * 40, duduk = 30 + f.bas * 90, r = g.GetComponentsInChildren<Renderer>() }); }
            float[] d = NHSynth.Vapur(); me.dudukSesi = AudioClip.Create("GemiDuduk", d.Length, 1, NHSynth.SR, false); me.dudukSesi.SetData(d, 0); me.ses = new GameObject("GemiDuduk").AddComponent<AudioSource>(); me.ses.transform.SetParent(me.transform, false); me.ses.spatialBlend = 1; me.ses.minDistance = 90; me.ses.maxDistance = 1500; me.ses.rolloffMode = AudioRolloffMode.Linear; me.ses.playOnAwake = false; return me;
        }

        /// <summary>Köpük izi ve seyir fenerleri (iskele kırmızı, sancak yeşil).</summary>
        private static void Donat(GameObject g, float boy)
        {
            BoxCollider k = g.GetComponent<BoxCollider>(); Vector3 c = k.center, s = k.size * .5f; g.transform.GetChild(0).localPosition += Vector3.down * boy * .013f;
            GameObject o = new GameObject("Kopuk"); o.transform.SetParent(g.transform, false); float w = s.x * 3.4f, u = boy * 1.5f, z = s.z * .55f; Mesh m = new Mesh { name = "Kopuk", vertices = new[] { new Vector3(-w, .35f, z), new Vector3(w, .35f, z), new Vector3(w, .35f, z - u), new Vector3(-w, .35f, z - u) }, uv = new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; m.RecalculateBounds(); o.AddComponent<MeshFilter>().sharedMesh = m; MeshRenderer r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = Resources.Load<Material>("NeonHorizon/Ic/Mat/G_Kopuk"); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            NHMeshBuilder b = new NHMeshBuilder(); float e = Mathf.Clamp(boy * .006f, .4f, 1.1f), y = c.y + s.y * .5f; b.Box(NHMat.Neon, new Vector3(-s.x, y, c.z), Vector3.one * e, NHCol.SignalRed, true); b.Box(NHMat.Neon, new Vector3(s.x, y, c.z), Vector3.one * e, NHCol.SignalGreen, true); b.ToObject("Fener", g.transform, false).transform.localPosition = Vector3.zero;
        }

        /// <summary>Haritanın kuzey ve güney kenarı arasında su yolu (Dijkstra; kıyıya çok yakın ve çok uzak hücre pahalıdır: gemiler sahilden seyredilsin).</summary>
        private bool RotaBul()
        {
            int T = N * N; float[] kiyi = new float[T], m = new float[T]; int[] on = new int[T]; Queue<int> q = new Queue<int>(); Vector2 P(int i) => new Vector2(-Yari + (i % N + .5f) * H, -Yari + (i / N + .5f) * H);
            for (int i = 0; i < T; i++) { Vector2 p = P(i); kiyi[i] = NHWorld.HeightAt(p.x, p.y) < -2f ? 99 : 0; if (kiyi[i] == 0) q.Enqueue(i); m[i] = float.MaxValue; on[i] = -1; }
            while (q.Count > 0) { int i = q.Dequeue(); int x = i % N, z = i / N; for (int k = 0; k < 4; k++) { int a = x + (k == 0 ? 1 : k == 1 ? -1 : 0), c = z + (k == 2 ? 1 : k == 3 ? -1 : 0); if (a < 0 || c < 0 || a >= N || c >= N) continue; int j = c * N + a; if (kiyi[j] > kiyi[i] + 1) { kiyi[j] = kiyi[i] + 1; q.Enqueue(j); } } }
            // En geniş su: başlangıç güney kenarı, bitiş kuzey kenarı; kenarlarda kıyının 500-600 m açığı
            int En(int z) { int e = -1; for (int x = 0; x < N; x++) { int j = z * N + x; if (kiyi[j] >= 2 && (e < 0 || Mathf.Abs(kiyi[j] - 7) < Mathf.Abs(kiyi[e] - 7))) e = j; } return e; } int bas = En(0), son = En(N - 1); if (bas < 0 || son < 0) return false;
            SortedSet<(float, int)> s = new SortedSet<(float, int)>(); m[bas] = 0; s.Add((0, bas)); while (s.Count > 0) { (float, int) u = s.Min; s.Remove(u); int i = u.Item2; if (i == son) break; int x = i % N, z = i / N; for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++) { if (dx == 0 && dz == 0) continue; int a = x + dx, c = z + dz; if (a < 0 || c < 0 || a >= N || c >= N) continue; int j = c * N + a; if (kiyi[j] < 2) continue; float w = m[i] + (dx != 0 && dz != 0 ? 1.414f : 1) * (1 + 14f / (kiyi[j] * kiyi[j]) + .6f * Mathf.Max(0, kiyi[j] - 7)); if (w < m[j]) { if (m[j] < float.MaxValue) s.Remove((m[j], j)); m[j] = w; on[j] = i; s.Add((w, j)); } } }
            if (on[son] < 0) return false; List<Vector2> h = new List<Vector2>(); for (int i = son; i >= 0; i = on[i]) h.Add(P(i)); h.Reverse(); for (int k = 0; k < 14; k++) for (int i = 1; i < h.Count - 1; i++) h[i] = (h[i - 1] + h[i] * 2 + h[i + 1]) * .25f;
            Vector2 a0 = (h[0] - h[3]).normalized, a1 = (h[h.Count - 1] - h[h.Count - 4]).normalized; h.Insert(0, h[0] + a0 * 700); h.Add(h[h.Count - 1] + a1 * 700);   // haritanın dışında dönerler
            rota.AddRange(h); mesafe = new float[h.Count]; for (int i = 1; i < h.Count; i++) mesafe[i] = mesafe[i - 1] + (h[i] - h[i - 1]).magnitude; uzun = mesafe[h.Count - 1]; return true;
        }
        private Vector2 Nokta(float d, out Vector2 yon) { d = Mathf.Clamp(d, 0, uzun - .1f); int a = 0, b = rota.Count - 1; while (b - a > 1) { int o = (a + b) / 2; if (mesafe[o] <= d) a = o; else b = o; } yon = (rota[b] - rota[a]).normalized; return Vector2.Lerp(rota[a], rota[b], (d - mesafe[a]) / Mathf.Max(.01f, mesafe[b] - mesafe[a])); }

        private void Update()
        {
            float dt = Time.deltaTime, t = Time.time; Vector3 o = oyuncu == null ? Vector3.zero : oyuncu.position;
            foreach (Gemi g in gemiler)
            {
                g.yol += g.hiz * g.yon * dt; if (g.yol > uzun || g.yol < 0) { g.yon = -g.yon; g.yol = Mathf.Clamp(g.yol, 0, uzun); }
                // Baş ve kıç ayrı ayrı rotada: gemi dönüşte doğal kavis çizer
                Vector2 bas = Nokta(g.yol + g.yon * g.boy * .4f, out Vector2 y1), kic = Nokta(g.yol - g.yon * g.boy * .4f, out _), y = (bas - kic).normalized; if (y.sqrMagnitude < .5f) y = y1 * g.yon; Vector2 p = (bas + kic) * .5f + new Vector2(y.y, -y.x) * g.yan; float k = 60 / g.boy;
                g.t.SetPositionAndRotation(new Vector3(p.x, Mathf.Sin(t * .5f + g.faz) * .22f * k, p.y), Quaternion.Euler(Mathf.Sin(t * .43f + g.faz) * .7f * k, Mathf.Atan2(y.x, y.y) * Mathf.Rad2Deg, Mathf.Sin(t * .61f + g.faz) * 1.1f * k));
                if ((g.duduk -= dt) <= 0) { g.duduk = Random.Range(120f, 260f); if (!ses.isPlaying && (g.t.position - o).sqrMagnitude < 1400 * 1400) { ses.transform.position = g.t.position; ses.pitch = Mathf.Lerp(1.05f, .72f, g.boy / 230); ses.PlayOneShot(NHSes.Al("ship_horn") ?? dudukSesi, .55f); } }
            }
        }
    }
}
