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
        private class Near { public GameObject go, main, props; public NHPaket pProps, pCol; public Mesh colMesh; public Task pisir; public bool hasCol; public List<NHChunkData.L> lights; public List<Vector3> kiosks; public List<NHPark> parks; }
        private readonly Dictionary<int, Near> near = new Dictionary<int, Near>();
        private readonly HashSet<int> pending = new HashSet<int>();
        private readonly ConcurrentQueue<NHChunkData> done = new ConcurrentQueue<NHChunkData>();
        public readonly GameObject[] far = new GameObject[NHWorld.Chunks * NHWorld.Chunks];
        private readonly List<int> tmp = new List<int>();
        public int Loaded => near.Count;
        public int Version { get; private set; }

        public void AddFar(NHChunkData d)
        {
            if (d.far.Empty) return; GameObject g = d.far.ToObject("Far_" + d.cx + "_" + d.cz, transform, false); g.isStatic = false; far[d.cz * NHWorld.Chunks + d.cx] = g; uzakAg[d.cz * NHWorld.Chunks + d.cx] = d.far;
        }
        // ------------------------------------------------------------ UZAK BLOKLAR
        // 1600 uzak kare tek tek çizilince yalnız onlar 10 bin çizim ediyordu. 1 km'lik bloklar tek ağ olur; içinde yakın kare olan blok yeniden karelerine ayrılır.
        private const int BlokEn = 4, BlokSayi = NHWorld.Chunks / BlokEn; public const int Blok = BlokSayi * BlokSayi; private readonly GameObject[] blok = new GameObject[Blok]; private readonly int[] blokYakin = new int[Blok];
        private static int BlokNo(int id) => id / NHWorld.Chunks / BlokEn * BlokSayi + id % NHWorld.Chunks / BlokEn;
        private readonly NHMeshBuilder[] uzakAg = new NHMeshBuilder[NHWorld.Chunks * NHWorld.Chunks];
        public void BlokKur(int b)
        {
            NHMeshBuilder m = new NHMeshBuilder(); for (int id = 0; id < uzakAg.Length; id++)
            {
                NHMeshBuilder q = uzakAg[id]; if (q == null || BlokNo(id) != b) continue; uzakAg[id] = null;
                for (int k = 0; k < q.subs.Length; k++) { NHMeshBuilder.Sub s = q.subs[k]; if (s == null || s.i.Count == 0) continue; NHMeshBuilder.Sub h = m.subs[k] ??= new NHMeshBuilder.Sub(); int v0 = h.v.Count; h.v.AddRange(s.v); h.n.AddRange(s.n); h.t.AddRange(s.t); h.uv.AddRange(s.uv); h.c.AddRange(s.c); for (int i = 0; i < s.i.Count; i++) h.i.Add(s.i[i] + v0); }
            }
            if (m.Empty) return; blok[b] = m.ToObject("Uzak_" + b, transform, false); blok[b].GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true); BlokGoster(b);
        }
        private void BlokGoster(int b)
        {
            if (blok[b] == null) return; bool tek = blokYakin[b] > 0; blok[b].SetActive(!tek);
            int bx = b % BlokSayi * BlokEn, bz = b / BlokSayi * BlokEn; for (int z = bz; z < bz + BlokEn; z++) for (int x = bx; x < bx + BlokEn; x++) { int id = z * NHWorld.Chunks + x; if (far[id] != null) far[id].SetActive(tek && !(near.TryGetValue(id, out Near n) && n.main != null)); }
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

        private NHPark.Kutular kutu; private IEnumerable<List<NHPark>> Parklar() { foreach (Near n in near.Values) if (n.props != null && n.parks != null) yield return n.parks; foreach (List<NHPark> l in NHPark.Disari()) yield return l; }
        /// <summary>Yanına gelinen park hâlindeki araba.</summary>
        public NHPark YakinPark(Vector3 p, float r)
        {
            NHPark en = null; float b = r; foreach (List<NHPark> l0 in Parklar()) { foreach (NHPark a in l0) { if (a.gitti || Mathf.Abs(a.p.x - p.x) > 6 || Mathf.Abs(a.p.z - p.z) > 6) continue; Vector3 l = Quaternion.Inverse(a.q) * (p - a.p); if (Mathf.Abs(l.y) > 2.2f) continue; float d = new Vector2(Mathf.Max(0, Mathf.Abs(l.x) - .9f), Mathf.Max(0, Mathf.Abs(l.z) - 2.1f)).magnitude; if (d < b) { b = d; en = a; } } } return en;
        }
        /// <summary>Arabayı mahalle ağından söker ve sürülebilir hâlini yerine koyar.</summary>
        public NHVehicle ParkAl(NHPark a, Transform ust)
        {
            if (!NHPark.Sok(a)) foreach (Near n in near.Values) { if (n.parks == null || !n.parks.Contains(a)) continue; Mesh m = n.props.GetComponent<MeshFilter>().sharedMesh; foreach (Vector3Int q in a.parca) NHPaket.Sil(m, q.y, q.z); break; }
            a.gitti = true; NHPark.Isaretle(a.key); kutu?.Tick(a.p, Parklar(), true); return NHVehicle.Create(NHVehicle.Kind.Car, a.type, a.paint, a.p + Vector3.up * .1f, a.q.eulerAngles.y, ust);
        }

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Near");
        public void Tick(Vector3 p, int uploads)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (kutu == null) kutu = new NHPark.Kutular(transform); kutu.Tick(p, Parklar());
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
                    try { UnityEngine.Profiling.Profiler.BeginThreadProfiling("NH", "Uretim"); NHChunkData q = NHChunkData.BuildNear(cx, cz); using (NHChunkData.Olc(6)) q.Paketle(); UnityEngine.Profiling.Profiler.EndThreadProfiling(); if (bitti) q.Bosalt(); else done.Enqueue(q); }
                    catch (System.Exception e) { Debug.LogException(e); done.Enqueue(new NHChunkData { cx = cx, cz = cz }); }
                });
            }
            // Kare başına tek ağır iş: önce ana ağ, sonraki karede küçük objeler. Açılışta (uploads > 1) ikisi birden.
            bool acilis = uploads > 1; while (uploads-- > 0) { Near bekle = null; foreach (Near n in near.Values) if (n.pProps != null) { bekle = n; break; } if (bekle != null) { if (!bekle.pProps.Hazirla(acilis ? int.MaxValue : 90000)) break; bekle.props = bekle.pProps.Nesne("Props", bekle.go.transform); bekle.pProps = null; } else if (done.TryDequeue(out NHChunkData c)) Upload(c); else break; }

            tmp.Clear();
            foreach (KeyValuePair<int, Near> kv in near)
            {
                float d = Dist(kv.Key, p); if (d > (nearRadius + .6f) * NHWorld.ChunkSize) { tmp.Add(kv.Key); continue; }
                bool pr = d < propDistance; if (kv.Value.props != null && kv.Value.props.activeSelf != pr) kv.Value.props.SetActive(pr);
            }
            if (tmp.Count > 0) Unload(tmp[0]);   // boşaltma da kareye bir tane
            // Çarpışma mesh'i pahalı: kare başına yalnızca en yakın 1 chunk
            Near bn = null; bd = 260f; foreach (KeyValuePair<int, Near> kv in near) if (!kv.Value.hasCol) { float d = Dist(kv.Key, p); if (d < bd) { bd = d; bn = kv.Value; } }
            if (bn == null) return; if (bn.pCol == null && bn.colMesh == null) { bn.hasCol = true; return; }
            // Çarpışma ağı arka planda pişer; hazır olunca takılması bedavaya yakındır.
            if (bn.pisir == null) { bn.colMesh = bn.pCol.Ag(bn.go.name + "_col"); bn.pCol = null; EntityId id = bn.colMesh.GetEntityId(); bn.pisir = Task.Run(() => Physics.BakeMesh(id, false)); }
            else if (bn.pisir.IsCompleted) { if (bn.pisir.IsFaulted) Debug.LogException(bn.pisir.Exception); bn.go.AddComponent<MeshCollider>().sharedMesh = bn.colMesh; bn.hasCol = true; bn.pisir = null; }
        }

        private void Upload(NHChunkData c)
        {
            int id = c.cz * NHWorld.Chunks + c.cx; pending.Remove(id); if (near.ContainsKey(id)) { c.Bosalt(); return; }
            Near n = new Near { go = new GameObject("Chunk_" + c.cx + "_" + c.cz), pCol = c.pCol, pProps = c.pProps, lights = c.lights, kiosks = c.kiosks, parks = c.parks }; n.go.transform.SetParent(transform, false);
            bool dolu = c.pMain != null; if (dolu) n.main = c.pMain.Nesne("Main", n.go.transform); near[id] = n; if (far[id] != null && dolu) far[id].SetActive(false); int b = BlokNo(id); if (blokYakin[b]++ == 0) BlokGoster(b); Version++;
        }
        private void Unload(int id)
        {
            Near n = near[id]; if (n.pisir != null && !n.pisir.IsCompleted) return; near.Remove(id); n.pProps?.Bosalt(); n.pCol?.Bosalt(); Version++; if (far[id] != null) far[id].SetActive(true); int b = BlokNo(id); if (--blokYakin[b] == 0) BlokGoster(b);
            foreach (MeshFilter f in n.go.GetComponentsInChildren<MeshFilter>(true)) if (f.sharedMesh != null) Destroy(f.sharedMesh); if (n.colMesh != null) Destroy(n.colMesh); Destroy(n.go);
        }
        private volatile bool bitti;
        private void OnDestroy()
        {
            bitti = true; while (done.TryDequeue(out NHChunkData c)) c.Bosalt();
            foreach (Near n in near.Values) { try { n.pisir?.Wait(); } catch (System.AggregateException e) { Debug.LogException(e); } n.pProps?.Bosalt(); n.pCol?.Bosalt(); }
        }
    }
}
