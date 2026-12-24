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
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => alinan.Clear();

        private const int Cok = 96; private const float Menzil = 60;
        public class Kutular
        {
            private readonly List<BoxCollider> k = new List<BoxCollider>(); private float t; private readonly Transform kok;
            public Kutular(Transform ust) { kok = new GameObject("Park_Carpisma").transform; kok.SetParent(ust, false); }
            public void Tick(Vector3 p, IEnumerable<List<NHPark>> hepsi, bool simdi = false)
            {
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
