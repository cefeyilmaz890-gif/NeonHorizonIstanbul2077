using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Bölgesel yükleme + LOD.
    /// Uzak: bütün şehrin sade silüeti (hep açık). Yakın: tam detay + çarpışma; arka planda üretilir, kare başına 1 chunk sahneye alınır.
    /// Küçük objeler (balkon, ağaç, lamba, tabela) ayrı katmandır ve daha erken kapanır.
    /// </summary>
    public class NHStreamer : MonoBehaviour
    {
        public int nearRadius = 2; public float propDistance = 420f;
        private class Near { public GameObject go, main, props; public NHCollision col; public bool hasCol; public List<NHChunkData.L> lights; public List<Vector3> kiosks; }
        private readonly Dictionary<int, Near> near = new Dictionary<int, Near>();
        private readonly HashSet<int> pending = new HashSet<int>();
        private readonly ConcurrentQueue<NHChunkData> done = new ConcurrentQueue<NHChunkData>();
        public readonly GameObject[] far = new GameObject[NHWorld.Chunks * NHWorld.Chunks];
        private readonly List<int> tmp = new List<int>();
        public int Loaded => near.Count;
        public int Version { get; private set; }

        public void AddFar(NHChunkData d)
        {
            if (d.far.Empty) return; GameObject g = d.far.ToObject("Far_" + d.cx + "_" + d.cz, transform, false); g.isStatic = false; far[d.cz * NHWorld.Chunks + d.cx] = g;
        }
        public IEnumerable<Vector3> Kiosks() { foreach (Near n in near.Values) if (n.kiosks != null) foreach (Vector3 k in n.kiosks) yield return k; }
        public IEnumerable<List<NHChunkData.L>> ActiveLights() { foreach (Near n in near.Values) yield return n.lights; }
        public bool ReadyAt(Vector3 p) { int id = Id(p); return id < 0 || near.TryGetValue(id, out Near n) && n.hasCol; }
        private static int Id(Vector3 p) { int x = NHWorld.ChunkOf(p.x), z = NHWorld.ChunkOf(p.z); return x < 0 || z < 0 || x >= NHWorld.Chunks || z >= NHWorld.Chunks ? -1 : z * NHWorld.Chunks + x; }
        private static float Dist(int id, Vector3 p)
        {
            float x = (id % NHWorld.Chunks + .5f) * NHWorld.ChunkSize - NHWorld.Half - p.x, z = (id / NHWorld.Chunks + .5f) * NHWorld.ChunkSize - NHWorld.Half - p.z;
            return Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) - NHWorld.ChunkSize * .5f;
        }

        public void Tick(Vector3 p, int uploads)
        {
            int px = NHWorld.ChunkOf(p.x), pz = NHWorld.ChunkOf(p.z), best = -1; float bd = 1e9f;
            for (int k = 0; k < 2; k++)
            {
                best = -1; bd = 1e9f; if (pending.Count >= 3) break;
                for (int z = pz - nearRadius; z <= pz + nearRadius; z++) for (int x = px - nearRadius; x <= px + nearRadius; x++)
                {
                    if (x < 0 || z < 0 || x >= NHWorld.Chunks || z >= NHWorld.Chunks) continue; int id = z * NHWorld.Chunks + x; if (near.ContainsKey(id) || pending.Contains(id)) continue; float d = Dist(id, p); if (d < bd) { bd = d; best = id; }
                }
                if (best < 0) break; pending.Add(best); int cx = best % NHWorld.Chunks, cz = best / NHWorld.Chunks;
                Task.Run(() =>
                {
                    try { done.Enqueue(NHChunkData.BuildNear(cx, cz)); }
                    catch (System.Exception e) { Debug.LogException(e); done.Enqueue(new NHChunkData { cx = cx, cz = cz }); }
                });
            }
            while (uploads-- > 0 && done.TryDequeue(out NHChunkData c)) Upload(c);

            tmp.Clear();
            foreach (KeyValuePair<int, Near> kv in near)
            {
                float d = Dist(kv.Key, p); if (d > (nearRadius + .6f) * NHWorld.ChunkSize) { tmp.Add(kv.Key); continue; }
                bool pr = d < propDistance; if (kv.Value.props != null && kv.Value.props.activeSelf != pr) kv.Value.props.SetActive(pr);
            }
            foreach (int id in tmp) Unload(id);
            // Çarpışma mesh'i pahalı: kare başına yalnızca en yakın 1 chunk
            Near bn = null; bd = 260f; foreach (KeyValuePair<int, Near> kv in near) if (!kv.Value.hasCol) { float d = Dist(kv.Key, p); if (d < bd) { bd = d; bn = kv.Value; } }
            if (bn != null) { bn.col.AddTo(bn.go); bn.hasCol = true; bn.col = null; }
        }

        private void Upload(NHChunkData c)
        {
            int id = c.cz * NHWorld.Chunks + c.cx; pending.Remove(id); if (near.ContainsKey(id)) return;
            Near n = new Near { go = new GameObject("Chunk_" + c.cx + "_" + c.cz), col = c.col, lights = c.lights, kiosks = c.kiosks }; n.go.transform.SetParent(transform, false);
            n.main = c.main.ToObject("Main", n.go.transform); n.props = c.props.ToObject("Props", n.go.transform); near[id] = n; if (far[id] != null && !c.main.Empty) far[id].SetActive(false); Version++;
        }
        private void Unload(int id)
        {
            Near n = near[id]; near.Remove(id); Version++; if (far[id] != null) far[id].SetActive(true);
            foreach (MeshFilter f in n.go.GetComponentsInChildren<MeshFilter>(true)) if (f.sharedMesh != null) Destroy(f.sharedMesh); MeshCollider mc = n.go.GetComponent<MeshCollider>(); if (mc != null) Destroy(mc.sharedMesh); Destroy(n.go);
        }
    }
}
