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
        private static readonly ConcurrentBag<NHMeshBuilder.Sub>[] havuz = System.Array.ConvertAll(new int[(int)NHMat.Count * 2], _ => new ConcurrentBag<NHMeshBuilder.Sub>()); private static readonly ConcurrentBag<NHCollision> carpHavuz = new ConcurrentBag<NHCollision>();
        public static NHMeshBuilder.Sub SubAl(int k) => havuz[k].TryTake(out NHMeshBuilder.Sub s) ? s : new NHMeshBuilder.Sub();
        public static NHCollision CarpAl() => carpHavuz.TryTake(out NHCollision c) ? c : new NHCollision();
        private static void Birak(NHMeshBuilder.Sub s, int k) { s.v.Clear(); s.n.Clear(); s.t.Clear(); s.uv.Clear(); s.c.Clear(); s.i.Clear(); if (havuz[k].Count < 5) havuz[k].Add(s); }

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
            c.v.Clear(); c.i.Clear(); if (carpHavuz.Count < 12) carpHavuz.Add(c); return q;
        }

        /// <summary>Ana döngüde: hazır diziyi ağa kopyalar ve paketi bırakır.</summary>
        public Mesh Ag(string ad)
        {
            Mesh m = new Mesh { name = ad }; bool gor = v.IsCreated; int n = gor ? v.Length : pv.Length; m.SetVertexBufferParams(n, gor ? Duzen : Yer); if (gor) m.SetVertexBufferData(v, 0, 0, n, 0, Hizli); else m.SetVertexBufferData(pv, 0, 0, n, 0, Hizli);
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
        public void Bosalt() { if (v.IsCreated) v.Dispose(); if (pv.IsCreated) pv.Dispose(); if (ix.IsCreated) ix.Dispose(); }
    }
}
