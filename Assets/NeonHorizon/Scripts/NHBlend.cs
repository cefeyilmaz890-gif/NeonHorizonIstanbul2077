using System;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Blender'da işlenmiş modeller (yuvarlatılmış kenar, yumuşak yüzey, köşe gölgesi) kodla üretilenin yerine geçer.
    /// Dosya yoksa ya da kaynak model sonradan değiştiyse kod modeli kullanılır. Yalnız paletli malzemeler değişir; neon, tabela, cephe ve ışıklar koddan gelir.
    /// </summary>
    public static class NHBlend
    {
        public static readonly NHMat[] Mats = { NHMat.Solid, NHMat.Paint, NHMat.PaintMatte, NHMat.PaintChrome };
        public const NHCol Marker = NHCol.P0; public const int Seed = 2077; public static bool Off; public static int Used, Missed;
        public static int Count(NHMeshBuilder b) { int n = 0; foreach (NHMat m in Mats) if (b.subs[(int)m] != null) n += b.subs[(int)m].v.Count; return n; }

        // ---- Damga: sık tekrar eden modeller (araba, ağaç) bellekte tutulur, arka plan iş parçacığından herhangi bir yere basılabilir.
        private class Part { public Vector2[] u; public Vector4[] t; public NHMat m; public Vector3[] v, n; public byte[] c, a, l; public int[] i; }
        private static readonly System.Collections.Generic.Dictionary<string, Part[]> stamps = new System.Collections.Generic.Dictionary<string, Part[]>();
        /// <summary>Ana iş parçacığında, dünya kurulmadan önce çağrılır.</summary>
        public static void Preload()
        {
            NHAgac.Kur(Resources.Load<Shader>("NeonHorizon/Shaders/NHYaprak") != null && Resources.Load<Texture2D>("NeonHorizon/Tex/NH_Yaprak") != null); stamps.Clear(); for (int t = 0; t < NHModels.CarTypes; t++) for (int k = 0; k < 3; k++) Load("Araba_" + t + "_" + k); for (int t = NHModels.Hiper; t < NHModels.CarTypes; t++) Load("Teker_A" + t); for (int k = 0; k < 8; k++) Load("Agac_" + k);
            void Load(string key) { NHMeshBuilder b = new NHMeshBuilder(); Read(b, key, Marker, false); System.Collections.Generic.List<Part> o = new System.Collections.Generic.List<Part>(); foreach (NHMat m in new[] { NHMat.Solid, NHMat.Paint, NHMat.PaintMatte, NHMat.PaintChrome, NHMat.Neon, NHMat.Lamp, NHMat.ArabaDoku }) { NHMeshBuilder.Sub s = b.subs[(int)m]; if (s == null) continue; if (m == NHMat.ArabaDoku) { o.Add(new Part { m = m, v = s.v.ToArray(), n = s.n.ToArray(), i = s.i.ToArray(), u = s.uv.ToArray(), t = Teget(s) }); continue; } Part p = new Part { m = m, v = s.v.ToArray(), n = s.n.ToArray(), i = s.i.ToArray(), c = new byte[s.v.Count], a = new byte[s.v.Count], l = new byte[s.v.Count] }; for (int i = 0; i < p.c.Length; i++) { p.c[i] = (byte)(Mathf.FloorToInt(s.uv[i].x * 16) + Mathf.FloorToInt(s.uv[i].y * 16) * 16); p.a[i] = s.c[i].r; p.l[i] = s.c[i].g; } o.Add(p); } if (o.Count > 0) stamps[key] = o.ToArray(); }
        }
        public static bool Has(string key) => !Off && stamps.ContainsKey(key);
        /// <summary>Paletli parçaların şu anki uzunluğu; Cut buraya geri sarar.</summary>
        public static int[] Mark(NHMeshBuilder b) { int[] k = new int[Mats.Length * 2]; for (int i = 0; i < Mats.Length; i++) { NHMeshBuilder.Sub s = b.subs[(int)Mats[i]]; if (s != null) { k[i * 2] = s.v.Count; k[i * 2 + 1] = s.i.Count; } } return k; }
        public static void Cut(NHMeshBuilder b, int[] k) { for (int i = 0; i < Mats.Length; i++) { NHMeshBuilder.Sub s = b.subs[(int)Mats[i]]; if (s == null) continue; int v = k[i * 2], n = s.v.Count - v; s.v.RemoveRange(v, n); s.n.RemoveRange(v, n); s.t.RemoveRange(v, n); s.uv.RemoveRange(v, n); s.c.RemoveRange(v, n); s.i.RemoveRange(k[i * 2 + 1], s.i.Count - k[i * 2 + 1]); } }
        private static Vector4[] Teget(NHMeshBuilder.Sub s)
        {
            int n = s.v.Count; Vector3[] a = new Vector3[n], b = new Vector3[n]; Vector4[] o = new Vector4[n];
            for (int k = 0; k < s.i.Count; k += 3) { int i = s.i[k], j = s.i[k + 1], q = s.i[k + 2]; Vector3 e = s.v[j] - s.v[i], f = s.v[q] - s.v[i]; Vector2 u = s.uv[j] - s.uv[i], w = s.uv[q] - s.uv[i]; float d = u.x * w.y - w.x * u.y; if (Mathf.Abs(d) < 1e-12f) continue; float g = Mathf.Sign(d); Vector3 t = (e * w.y - f * u.y) * g, r = (f * u.x - e * w.x) * g; a[i] += t; a[j] += t; a[q] += t; b[i] += r; b[j] += r; b[q] += r; }
            for (int i = 0; i < n; i++) { Vector3 m = s.n[i], t = a[i] - m * Vector3.Dot(m, a[i]); t = t.sqrMagnitude < 1e-14f ? Vector3.Cross(m, Mathf.Abs(m.y) < .9f ? Vector3.up : Vector3.right).normalized : t.normalized; o[i] = new Vector4(t.x, t.y, t.z, Vector3.Dot(Vector3.Cross(m, t), b[i]) < 0 ? -1 : 1); }
            return o;
        }
        [ThreadStatic] private static int[] yerler;   // her damgada yeni dizi ayırmak sürüşte kare başına 140 KB çöp yapıyordu
        /// <summary>Modeli b.M dönüşümüyle ekler. body: boyalı parçanın malzemesi, glass: cam rengi.</summary>
        public static void Stamp(NHMeshBuilder b, string key, NHCol paint, NHMat body = NHMat.Paint, NHCol glass = NHCol.Glass)
        {
            foreach (Part p in stamps[key])
            {
                if (p.u != null)
                {
                    NHMeshBuilder.Sub ds = b.Get(p.m); Color32 k = NHMaterials.Pal[(int)paint]; k.a = body == NHMat.PaintMatte ? (byte)128 : body == NHMat.PaintChrome ? (byte)0 : (byte)255; int ilk = ds.v.Count;
                    for (int i = 0; i < p.v.Length; i++) { b.Vert(ds, p.v[i], p.n[i], p.u[i], p.t[i], k); Vector4 q = ds.t[ds.t.Count - 1]; q.w = p.t[i].w; ds.t[ds.t.Count - 1] = q; }
                    for (int i = 0; i < p.i.Length; i++) ds.i.Add(ilk + p.i[i]); continue;
                }
                bool split = p.m == NHMat.Paint && body != NHMat.Paint; NHMeshBuilder.Sub s = b.Get(p.m), t = split ? b.Get(body) : s; int[] at = yerler; if (at == null || at.Length < p.v.Length) yerler = at = new int[Mathf.NextPowerOfTwo(p.v.Length)];
                for (int i = 0; i < p.v.Length; i++) { NHCol c = (NHCol)p.c[i]; bool mk = c == Marker; at[i] = b.Vert(mk ? t : s, p.v[i], p.n[i], NHMeshBuilder.Pal(mk ? paint : c == NHCol.Glass ? glass : c), Vector3.right, new Color32(p.a[i], split && mk ? (byte)255 : p.l[i], 255, 255)); }
                for (int i = 0; i < p.i.Length; i += 3) { NHMeshBuilder.Sub q = p.c[p.i[i]] == (byte)Marker ? t : s; q.i.Add(at[p.i[i]]); q.i.Add(at[p.i[i + 1]]); q.i.Add(at[p.i[i + 2]]); }
            }
        }

        /// <summary>Dosya: kaynak köşe sayısı, parça sayısı; her parça: malzeme, köşe, indeks, konum (float3), normal+gölge (sbyte3, byte), renk (byte), doku katmanı (byte), indeksler (int).</summary>
        public static NHMeshBuilder Apply(NHMeshBuilder b, string key, NHCol paint = Marker) => Read(b, key, paint, true);
        private static NHMeshBuilder Read(NHMeshBuilder b, string key, NHCol paint, bool check)
        {
            if (Off || key == null) return b; TextAsset t = Resources.Load<TextAsset>("NeonHorizon/Mdl/" + key); if (t == null) return b; byte[] d = t.bytes; Resources.UnloadAsset(t);
            int o = 0; int I() { int v = BitConverter.ToInt32(d, o); o += 4; return v; } if (I() != Count(b) && check) { Missed++; return b; }
            if (check) Used++; int n = I(); foreach (NHMat m in Mats) b.subs[(int)m] = null;
            for (int k = 0; k < n; k++)
            {
                NHMat mt = (NHMat)I(); NHMeshBuilder.Sub s = b.Get(mt); int nv = I(), ni = I(); float[] p = new float[nv * 3]; Buffer.BlockCopy(d, o, p, 0, nv * 12); o += nv * 12; int nr = o, co = o + nv * 4, la = co + nv; o = la + nv; int[] ix = new int[ni]; Buffer.BlockCopy(d, o, ix, 0, ni * 4); o += ni * 4; float[] du = null; if (mt == NHMat.ArabaDoku) { du = new float[nv * 2]; Buffer.BlockCopy(d, o, du, 0, nv * 8); o += nv * 8; }
                int ilk = s.v.Count; s.v.Capacity = s.n.Capacity = s.t.Capacity = s.uv.Capacity = s.c.Capacity = ilk + nv; Vector4 tan = new Vector4(1, 0, 0, -1);
                for (int i = 0; i < nv; i++)
                {
                    int q = nr + i * 4; byte a = d[q + 3]; s.v.Add(new Vector3(p[i * 3], p[i * 3 + 1], p[i * 3 + 2])); s.n.Add(new Vector3((sbyte)d[q] / 127f, (sbyte)d[q + 1] / 127f, (sbyte)d[q + 2] / 127f).normalized); s.t.Add(tan);
                    NHCol c = (NHCol)d[co + i]; s.uv.Add(du != null ? new Vector2(du[i * 2], du[i * 2 + 1]) : NHMeshBuilder.Pal(c == Marker ? paint : c)); s.c.Add(new Color32(a, d[la + i], 255, 255));
                }
                if (ilk > 0) for (int i = 0; i < ni; i++) ix[i] += ilk; s.i.AddRange(ix);
            }
            return b;
        }
    }
}
