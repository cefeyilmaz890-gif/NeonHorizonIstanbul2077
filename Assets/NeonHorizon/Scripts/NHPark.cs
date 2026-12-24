using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Yol kenarında duran arabalar. Görüntü mahalle ağının içindedir (bedava çizilir); binilince ağdaki üçgenleri silinir ve yerine gerçek araç gelir.
    /// Çarpışma kutuları yalnızca oyuncunun çevresindekiler için, havuzdan verilir.
    /// </summary>
    public class NHPark
    {
        public Vector3 p; public Quaternion q; public int type, key; public NHCol paint; public bool gitti; public readonly List<Vector3Int> parca = new List<Vector3Int>(8);   // malzeme, başlangıç, sayı
        private static readonly ConcurrentDictionary<int, byte> alinan = new ConcurrentDictionary<int, byte>();
        /// <summary>Oyuncunun aldığı araba, mahalle yeniden yüklenince geri gelmez.</summary>
        public static bool Alindi(int key) => alinan.ContainsKey(key);
        public static void Isaretle(int key) => alinan[key] = 1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { alinan.Clear(); gruplar.Clear(); }

        // ---- Mekân ve kampüs otoparkları: araba, yapının kendi ağına işlenir; ağ kurulunca buraya yazılır.
        public class Grup { public Mesh m; public int[] sira; public List<NHPark> l; }
        private static readonly List<Grup> gruplar = new List<Grup>();
        /// <summary>Arabayı yapının ağına ekler. Oyuncu daha önce aldıysa eklemez.</summary>
        public static void Dok(NHMeshBuilder b, Matrix4x4 at, int type, NHCol paint)
        {
            Vector3 p = at.GetColumn(3); int key = unchecked(Mathf.RoundToInt(p.x * 4) * 73856093 ^ Mathf.RoundToInt(p.z * 4) * 19349663 ^ Mathf.RoundToInt(p.y) * 83492791) | 1 << 30; if (Alindi(key)) return;
            int[] once = new int[b.subs.Length]; for (int m = 0; m < once.Length; m++) once[m] = b.subs[m] == null ? 0 : b.subs[m].i.Count; Matrix4x4 eski = b.M; b.Set(at); NHModels.Car(b, type, paint, false, true); b.Set(eski);
            NHPark a = new NHPark { p = p, q = at.rotation, type = type, paint = paint, key = key }; for (int m = 0; m < once.Length; m++) if (b.subs[m] != null && b.subs[m].i.Count > once[m]) a.parca.Add(new Vector3Int(m, once[m], b.subs[m].i.Count - once[m])); (b.park ??= new List<NHPark>()).Add(a);
        }
        /// <summary>Ağ kurulduktan sonra: malzeme sırasını ağdaki parça sırasına çevirir.</summary>
        public static void Yaz(NHMeshBuilder b, Mesh m)
        {
            int[] s = new int[b.subs.Length]; int k = 0; for (int i = 0; i < s.Length; i++) s[i] = b.subs[i] == null || b.subs[i].i.Count == 0 ? -1 : k++; gruplar.RemoveAll(g => g.m == null); foreach (NHPark a in b.park) a.gitti = false; gruplar.Add(new Grup { m = m, sira = s, l = b.park });
        }
        public static IEnumerable<List<NHPark>> Disari() { foreach (Grup g in gruplar) if (g.m != null) yield return g.l; }
        /// <summary>Araba bir yapının ağındaysa oradan siler.</summary>
        public static bool Sok(NHPark a)
        {
            foreach (Grup g in gruplar) { if (g.m == null || !g.l.Contains(a)) continue; foreach (Vector3Int q in a.parca) { int bas = g.m.GetSubMesh(g.sira[q.x]).indexStart + q.y; if (g.m.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16) g.m.SetIndexBufferData(new ushort[q.z], 0, bas, q.z); else g.m.SetIndexBufferData(new int[q.z], 0, bas, q.z); } return true; }
            return false;
        }

        private const int Cok = 96; private const float Menzil = 60;
        public class Kutular
        {
            private readonly List<BoxCollider> k = new List<BoxCollider>(); private float t; private readonly Transform kok;
            public Kutular(Transform ust) { kok = new GameObject("Park_Carpisma").transform; kok.SetParent(ust, false); }
            private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Kutular");
            public void Tick(Vector3 p, IEnumerable<List<NHPark>> hepsi, bool simdi = false)
            { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
                if (!simdi && (t -= Time.deltaTime) > 0) return; t = .25f; int n = 0;
                foreach (List<NHPark> l in hepsi) foreach (NHPark a in l)
                {
                    if (a.gitti || n >= Cok) continue; float dx = a.p.x - p.x, dz = a.p.z - p.z; if (dx * dx + dz * dz > Menzil * Menzil) continue;
                    if (n == k.Count) { BoxCollider b = new GameObject("Park").AddComponent<BoxCollider>(); b.transform.SetParent(kok, false); b.center = new Vector3(0, .7f, 0); b.size = new Vector3(1.8f, 1.4f, 4.2f); k.Add(b); }
                    Transform o = k[n].transform; if ((o.position - a.p).sqrMagnitude > 1e-4f) o.SetPositionAndRotation(a.p, a.q); if (!k[n].enabled) k[n].enabled = true; n++;
                }
                for (; n < k.Count && k[n].enabled; n++) k[n].enabled = false;
            }
        }
    }
}
