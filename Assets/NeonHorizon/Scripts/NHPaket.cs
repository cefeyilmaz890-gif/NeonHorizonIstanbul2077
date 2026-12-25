using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace NeonHorizon
{
    /// <summary>
    /// Arka planda hazırlanan ağ: köşeler ekran kartının beklediği düzende tek diziye dizilir, ana döngüye yalnızca tek kopyalama kalır.
    /// Paketlenen listeler havuza döner; böylece sürüşte her mahalle için yeniden bellek ayrılmaz.
    /// </summary>
    public class NHPaket
    {
        [StructLayout(LayoutKind.Sequential)] private struct Kose { public Vector3 p, n; public Vector4 t; public Color32 c; public Vector2 uv; }
        private static readonly VertexAttributeDescriptor[] Duzen = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2) };
        private static readonly VertexAttributeDescriptor[] Yer = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3) };
        private const MeshUpdateFlags Hizli = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers;
        private NativeArray<Kose> v; private NativeArray<Vector3> pv; private NativeArray<int> ix; private SubMeshDescriptor[] sm; private NHMat[] mat; private Bounds sinir;

        // ------------------------------------------------------------ HAVUZ
        /// <summary>Her malzemenin havuzu ayrı: büyük liste yine büyük işe gider, yeniden büyütülmez.</summary>
        private static readonly List<NHMeshBuilder.Sub>[] havuz = System.Array.ConvertAll(new int[(int)NHMat.Count * 2], _ => new List<NHMeshBuilder.Sub>()); private static readonly List<NHCollision> carpHavuz = new List<NHCollision>();
        private const int Es = 3;   // aynı anda en çok 3 mahalle üretilir
        private static readonly int[] enV = new int[(int)NHMat.Count * 2], enI = new int[(int)NHMat.Count * 2]; private static long buyume;
        /// <summary>Ölçüm: listelerin oyun boyunca yeniden ayırdığı bellek (MB).</summary>
        public static double BuyumeMB => System.Threading.Interlocked.Read(ref buyume) / 1048576.0;
        // En büyük liste önce verilir ve görülen en büyük boya bir kerede açılır: ikiye katlanarak büyüme sürüşte saniyede 17 MB çöp yapıyordu.
        public static NHMeshBuilder.Sub SubAl(int k)
        {
            NHMeshBuilder.Sub s = null; int v, i; lock (havuz) { List<NHMeshBuilder.Sub> l = havuz[k]; int en = -1; for (int q = 0; q < l.Count; q++) if (en < 0 || l[q].v.Capacity > l[en].v.Capacity) en = q; if (en >= 0) { s = l[en]; l.RemoveAt(en); } v = enV[k]; i = enI[k]; }
            s ??= new NHMeshBuilder.Sub(); if (s.v.Capacity < v) { s.v.Capacity = v; s.n.Capacity = v; s.t.Capacity = v; s.uv.Capacity = v; s.c.Capacity = v; } if (s.i.Capacity < i) s.i.Capacity = i; return s;
        }
        /// <summary>Payla ikinin kuvvetine yuvarlar: biraz daha kalabalık mahalle listeyi yeniden taşırmaz.</summary>
        private static int Pay(int n) => n < 64 ? 64 : Mathf.NextPowerOfTwo(n + n / 3);
        /// <summary>Ölçüm: havuzda bekleyen listelerin belleği (MB).</summary>
        public static double HavuzMB { get { long b = 0; lock (havuz) { foreach (List<NHMeshBuilder.Sub> l in havuz) foreach (NHMeshBuilder.Sub s in l) b += s.v.Capacity * 52L + s.i.Capacity * 4L; foreach (NHCollision c in carpHavuz) b += c.v.Capacity * 12L + c.i.Capacity * 4L; } return b / 1048576.0; } }
        private static int carpV, carpI;
        public static NHCollision CarpAl()
        {
            int v, i; NHCollision c = null; lock (havuz) { int en = -1; for (int q = 0; q < carpHavuz.Count; q++) if (en < 0 || carpHavuz[q].v.Capacity > carpHavuz[en].v.Capacity) en = q; if (en >= 0) { c = carpHavuz[en]; carpHavuz.RemoveAt(en); } v = carpV; i = carpI; } c ??= new NHCollision(); if (c.v.Capacity < v) c.v.Capacity = v; if (c.i.Capacity < i) c.i.Capacity = i; return c;
        }
        private static void Birak(NHMeshBuilder.Sub s, int k) { int nv = s.v.Count, ni = s.i.Count; long boy = s.v.Capacity * 52L + s.i.Capacity * 4L; if (boy > s.boy) { System.Threading.Interlocked.Add(ref buyume, boy - s.boy); s.boy = boy; } s.v.Clear(); s.n.Clear(); s.t.Clear(); s.uv.Clear(); s.c.Clear(); s.i.Clear(); lock (havuz) { enV[k] = Mathf.Max(enV[k], Pay(nv)); enI[k] = Mathf.Max(enI[k], Pay(ni)); if (havuz[k].Count < Es) havuz[k].Add(s); } }

        /// <summary>Arka planda çağrılır. Üreticinin listelerini boşaltıp havuza verir; boşsa null döner.</summary>
        public static NHPaket Yap(NHMeshBuilder b)
        {
            int nv = 0, ni = 0, k = 0; foreach (NHMeshBuilder.Sub s in b.subs) if (s != null && s.i.Count > 0) { nv += s.v.Count; ni += s.i.Count; k++; }
            NHPaket q = null;
            if (k > 0)
            {
                q = new NHPaket { v = new NativeArray<Kose>(nv, Allocator.Persistent, NativeArrayOptions.UninitializedMemory), ix = new NativeArray<int>(ni, Allocator.Persistent, NativeArrayOptions.UninitializedMemory), sm = new SubMeshDescriptor[k], mat = new NHMat[k] };
                int v0 = 0, i0 = 0, j = 0; Vector3 A = Vector3.one * 1e9f, Z = -A;
                for (int m = 0; m < b.subs.Length; m++)
                {
                    NHMeshBuilder.Sub s = b.subs[m]; if (s == null || s.i.Count == 0) continue; int n = s.v.Count, c = s.i.Count; Vector3 a = Vector3.one * 1e9f, z = -a;
                    for (int i = 0; i < n; i++) { Vector3 p = s.v[i]; a = Vector3.Min(a, p); z = Vector3.Max(z, p); q.v[v0 + i] = new Kose { p = p, n = s.n[i], t = s.t[i], c = s.c[i], uv = s.uv[i] }; }
                    for (int i = 0; i < c; i++) q.ix[i0 + i] = s.i[i] + v0;
                    q.sm[j] = new SubMeshDescriptor(i0, c) { firstVertex = v0, vertexCount = n, bounds = new Bounds((a + z) * .5f, z - a) }; q.mat[j++] = (NHMat)m; v0 += n; i0 += c; A = Vector3.Min(A, a); Z = Vector3.Max(Z, z);
                }
                q.sinir = new Bounds((A + Z) * .5f, Z - A);
            }
            for (int m = 0; m < b.subs.Length; m++) if (b.subs[m] != null) { if (b.havuz >= 0) Birak(b.subs[m], b.havuz + m); b.subs[m] = null; }
            return q;
        }
        public static NHPaket Yap(NHCollision c)
        {
            NHPaket q = null; int n = c.v.Count, k = c.i.Count;
            if (k > 0)
            {
                q = new NHPaket { pv = new NativeArray<Vector3>(n, Allocator.Persistent, NativeArrayOptions.UninitializedMemory), ix = new NativeArray<int>(k, Allocator.Persistent, NativeArrayOptions.UninitializedMemory) }; Vector3 a = Vector3.one * 1e9f, z = -a;
                for (int i = 0; i < n; i++) { Vector3 p = c.v[i]; q.pv[i] = p; a = Vector3.Min(a, p); z = Vector3.Max(z, p); } for (int i = 0; i < k; i++) q.ix[i] = c.i[i];
                q.sinir = new Bounds((a + z) * .5f, z - a); q.sm = new[] { new SubMeshDescriptor(0, k) { firstVertex = 0, vertexCount = n, bounds = q.sinir } };
            }
            c.v.Clear(); c.i.Clear(); lock (havuz) { carpV = Mathf.Max(carpV, Pay(n)); carpI = Mathf.Max(carpI, Pay(k)); } lock (havuz) if (carpHavuz.Count < Es) carpHavuz.Add(c); return q;
        }

        private Mesh yarim; private int yaz;
        /// <summary>Köşeleri karelere bölerek kopyalar (adım başına en çok "adet" köşe); hepsi yazılınca true. Tek karede 20 MB kopyalamak 10 ms takılma yapıyordu.</summary>
        public bool Hazirla(int adet)
        {
            if (!v.IsCreated) return true; if (yarim == null) { yarim = new Mesh(); yarim.SetVertexBufferParams(v.Length, Duzen); yaz = 0; if (v.Length > adet) return false; }
            int n = Mathf.Min(adet, v.Length - yaz); if (n > 0) { yarim.SetVertexBufferData(v, yaz, yaz, n, 0, Hizli); yaz += n; } return yaz >= v.Length;
        }
        /// <summary>Ana döngüde: hazır diziyi ağa kopyalar ve paketi bırakır.</summary>
        public Mesh Ag(string ad)
        {
            bool gor = v.IsCreated; int n = gor ? v.Length : pv.Length; Mesh m = yarim != null ? yarim : new Mesh(); m.name = ad; if (yarim == null) { m.SetVertexBufferParams(n, gor ? Duzen : Yer); yaz = 0; } yarim = null; if (gor) { if (yaz < n) m.SetVertexBufferData(v, yaz, yaz, n - yaz, 0, Hizli); } else m.SetVertexBufferData(pv, 0, 0, n, 0, Hizli);
            m.SetIndexBufferParams(ix.Length, IndexFormat.UInt32); m.SetIndexBufferData(ix, 0, 0, ix.Length, Hizli); m.subMeshCount = sm.Length; for (int i = 0; i < sm.Length; i++) m.SetSubMesh(i, sm[i], Hizli); m.bounds = sinir; Bosalt(); return m;
        }
        public GameObject Nesne(string ad, Transform ust)
        {
            GameObject g = new GameObject(ad); g.transform.SetParent(ust, false); Material[] ms = new Material[mat.Length]; for (int i = 0; i < ms.Length; i++) ms[i] = NHMaterials.Get(mat[i]);
            g.AddComponent<MeshFilter>().sharedMesh = Ag(ad); g.AddComponent<MeshRenderer>().sharedMaterials = ms; return g;
        }
        /// <summary>Malzemenin ortak dizideki başlangıcı.</summary>
        public int Bas(NHMat m) { int i = System.Array.IndexOf(mat, m); return i < 0 ? 0 : sm[i].indexStart; }
        /// <summary>Ağdan bir aralığın üçgenlerini siler (hepsi aynı köşeye çöker).</summary>
        public static void Sil(Mesh m, int bas, int say) => m.SetIndexBufferData(new int[say], 0, bas, say, Hizli);
        public void Bosalt() { if (yarim != null) { Object.Destroy(yarim); yarim = null; } if (v.IsCreated) v.Dispose(); if (pv.IsCreated) pv.Dispose(); if (ix.IsCreated) ix.Dispose(); }
    }
}
