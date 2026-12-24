using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Thread-safe rastgele sayı (UnityEngine.Random arka planda kullanılamaz).</summary>
    public struct NHRng
    {
        private uint s;
        public NHRng(int seed) { s = (uint)seed * 2654435761u + 0x9E3779B9u; if (s == 0) s = 1; Next(); Next(); }
        public static NHRng At(int x, int y, int salt) => new NHRng(x * 73856093 ^ y * 19349663 ^ salt * 83492791);
        private uint Next() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        public float Value => (Next() & 0xFFFFFF) / 16777216f;
        public float Range(float a, float b) => a + (b - a) * Value;
        public int Int(int a, int bExclusive) => a + (int)(Value * (bExclusive - a));
        public bool Chance(float p) => Value < p;
    }

    /// <summary>Her platformda aynı sonucu veren, thread-safe Perlin gürültüsü (0..1).</summary>
    public static class NHNoise
    {
        private static readonly int[] P = Make();
        private static int[] Make() { int[] a = new int[512]; for (int i = 0; i < 256; i++) a[i] = i; uint s = 20770u; for (int i = 255; i > 0; i--) { s = s * 1664525u + 1013904223u; int j = (int)((s >> 8) % (uint)(i + 1)); int t = a[i]; a[i] = a[j]; a[j] = t; } for (int i = 0; i < 256; i++) a[i + 256] = a[i]; return a; }
        private static float G(int h, float x, float y) { switch (h & 7) { case 0: return x + y; case 1: return x - y; case 2: return -x + y; case 3: return -x - y; case 4: return 1.41f * x; case 5: return -1.41f * x; case 6: return 1.41f * y; default: return -1.41f * y; } }
        public static float Perlin(float x, float y)
        {
            int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y); float fx = x - ix, fy = y - iy; ix &= 255; iy &= 255; float u = fx * fx * fx * (fx * (fx * 6f - 15f) + 10f), v = fy * fy * fy * (fy * (fy * 6f - 15f) + 10f);
            int a = P[ix] + iy, b = P[ix + 1] + iy; float n0 = G(P[a], fx, fy), n1 = G(P[b], fx - 1, fy), n2 = G(P[a + 1], fx, fy - 1), n3 = G(P[b + 1], fx - 1, fy - 1);
            n0 += (n1 - n0) * u; n2 += (n3 - n2) * u; return Mathf.Clamp01((n0 + (n2 - n0) * v) * .62f + .5f);
        }
    }

    /// <summary>
    /// Dünyanın tek doğruluk kaynağı: kıyı mesafesi, yükseklik, şehir yoğunluğu, ana yollar ve sokak ağı.
    /// Init() bir kez (arka planda) çalışır; sonrasında her şey salt okunurdur ve thread-safe'tir.
    /// Dünya koordinatı: metre, merkez (0,0), +Z kuzey, su seviyesi y = 0.
    /// </summary>
    /// <summary>Gerçek harita: harita.bytes (BLENDER_ASSETS/harita/7_yaz.py) okunur; arazi, yol ağı, zemin katmanları, binalar. © OpenStreetMap katkıcıları (ODbL).</summary>
    public static class NHWorld
    {
        public const float Size = 10000f, Half = 5000f, Step = 10f, ChunkSize = 250f;
        public const int N = 1001, Chunks = 40;
        public const float StreetY = 0.07f, PadY = 0.17f, MajorY = 0.07f;
        public static int Seed = 2077; public static volatile float Progress; public static bool Ready;
        /// <summary>harita.bytes içeriği; Init arka planda çalıştığı için ana iş parçacığında doldurulur.</summary>
        public static byte[] Raw;

        /// <summary>MajorDist: en yakın yol kenarına uzaklık (yolun içi eksi).</summary>
        public static float[] H, Coast, Density, MajorDist;
        /// <summary>Arazi örtüsü, 5 m kare, 2000x2000.</summary>
        public static byte[] Cover; private static byte[] distr;

        // ------------------------------------------------------------------ YOL AĞI
        /// <summary>İki kavşak arası yol. cls: 0 otoyol 1 ana cadde 2 cadde 3 ara cadde 4 sokak 5 servis 6 yaya.</summary>
        public class Edge
        {
            public int id, a, b, cls, lanes; public string name; public bool one, bridge, link, round; public float w, ta, tb, len; public Vector3[] p; public float[] s;
            public float Walk => link && cls < 2 ? 0 : cls == 1 ? 2.8f : cls == 2 ? 2.6f : cls == 3 ? 2.4f : cls == 4 ? 1.9f : 0;
            public Vector3 At(float t, out Vector3 d)
            {
                int lo = 0, hi = p.Length - 2; while (lo < hi) { int m = (lo + hi + 1) >> 1; if (s[m] <= t) lo = m; else hi = m - 1; }
                float l = Mathf.Max(1e-4f, s[lo + 1] - s[lo]); d = (p[lo + 1] - p[lo]) / l; return Vector3.Lerp(p[lo], p[lo + 1], (t - s[lo]) / l);
            }
            public Vector3 Mid => At(len * .5f, out _);
            public int Other(int n) => n == a ? b : a;
        }
        public static Edge[] Edges; public static Vector3[] Nodes; public static int[][] NodeEdges; public static byte[] Signal; public static List<int>[] ChunkEdges;

        // ------------------------------------------------------------------ ZEMİN KATMANLARI, BİNALAR, NOKTALAR
        /// <summary>0 asfalt, 1 kaldırım, 2 park, 3 havuz; chunk köşesine göre santimetre.</summary>
        public class Layer { public int[] v0, i0; public ushort[] v, i; }
        public static readonly Layer[] Layers = new Layer[4]; public static int[] Curb0; public static ushort[] Curbs;
        public struct Bld { public Vector3 p; public float lo, h; public byte type, district; public int rings, r0, v0, f0, i0, ni, u0, nu; }
        /// <summary>Bina türleri: 0 apartman 1 ofis 2 kule 3 sanayi 4 cami 5 müstakil 6 kamu 7 baraka.</summary>
        public static Bld[] Blds; public static int[] Bld0; public static ushort[] BRing, BIdx; public static short[] BV, BUV; public static byte[] BWall;
        public struct Mosque { public Vector2 c; public float r; public bool minaret; }
        public static readonly Dictionary<int, Mosque> Mosques = new Dictionary<int, Mosque>();
        public struct Poi { public string name; public int type; public Vector2 p, s; public float yaw, w; }
        public static Poi[] Pois; public static List<int>[] ChunkPois;
        /// <summary>Defne'nin dükkânı: Moda'da seçilen noktaya en yakın sıradan dükkân onun adını alır.</summary>
        private static void Cizirti()
        {
            Vector2 h = ToWorld(new Vector2(2.55f, 2.95f)); int k = -1; float en = 500 * 500; for (int i = 0; i < Pois.Length; i++) { Poi o = Pois[i]; if (o.w < 4 || string.IsNullOrEmpty(o.name)) continue; string s = o.name.ToLowerInvariant(); if (s.Contains("kemal usta") || s.Contains("cafer") || s.Contains("kıraat") || s.Contains("berber") || s.Contains("kuaf")) continue; float d = (o.s - h).sqrMagnitude; if (d < en) { en = d; k = i; } }
            if (k >= 0) Pois[k].name = NHDefne.Dukkan;
        }
        public struct Dec { public int kind; public Vector2 c, h; public float yaw, arka; }
        public static Dec[] Decors; public static Vector2[] Trees; public static List<int>[] ChunkTrees;

        public struct Reserve { public string name; public Vector2 c, h; public float height, yaw, y; public Vector2 Local(float x, float z) { float a = yaw * Mathf.Deg2Rad, s = Mathf.Sin(a), k = Mathf.Cos(a); x -= c.x; z -= c.y; return new Vector2(x * k - z * s, x * s + z * k); } public Matrix4x4 M => Matrix4x4.TRS(new Vector3(c.x, y, c.y), Quaternion.Euler(0, yaw, 0), Vector3.one); }
        public static readonly List<Reserve> Reserves = new List<Reserve>();

        public static Vector2 ToWorld(Vector2 km) => new Vector2((km.x - 5f) * 1000f, (km.y - 5f) * 1000f);
        public static Vector2 ToKm(Vector3 w) => new Vector2(w.x / 1000f + 5f, w.z / 1000f + 5f);

        // ------------------------------------------------------------------ OKUMA
        private static byte[] buf; private static int at;
        private static T[] R<T>(int size) { int n = BitConverter.ToInt32(buf, at); at += 4; T[] a = new T[n / size]; Buffer.BlockCopy(buf, at, a, 0, n); at += n; return a; }
        private static string[] S() { int n = BitConverter.ToInt32(buf, at); at += 4; string t = System.Text.Encoding.UTF8.GetString(buf, at, n); at += n; return t.Length == 0 ? new string[0] : t.Split('\n'); }
        private static int[] Off(int[] n) { int[] o = new int[n.Length + 1]; for (int i = 0; i < n.Length; i++) o[i + 1] = o[i] + n[i]; return o; }

        public static void Init(int seed)
        {
            Ready = false; Seed = seed; Progress = 0f;
            using (System.IO.MemoryStream ms = new System.IO.MemoryStream(Raw)) using (System.IO.Compression.GZipStream gz = new System.IO.Compression.GZipStream(ms, System.IO.Compression.CompressionMode.Decompress)) using (System.IO.MemoryStream o = new System.IO.MemoryStream(34000000)) { gz.CopyTo(o, 1 << 18); buf = o.ToArray(); }
            Raw = null; at = 0; if (R<int>(4)[0] != 20770) throw new Exception("harita.bytes tanınmadı"); Progress = .3f;
            H = Scale(R<short>(2), .01f); Coast = Scale(R<short>(2), .1f); byte[] d8 = R<byte>(1), md = R<byte>(1); Density = new float[N * N]; MajorDist = new float[N * N]; for (int k = 0; k < N * N; k++) { Density[k] = d8[k] / 255f; MajorDist[k] = md[k] - 20f; }
            distr = R<byte>(1); Cover = R<byte>(1); ReadRoads(); Progress = .45f;
            string[] an = S(); float[] af = R<float>(4); Reserves.Clear(); for (int i = 0; i < an.Length; i++) Reserves.Add(new Reserve { name = an[i], c = new Vector2(af[i * 6], af[i * 6 + 1]), h = new Vector2(af[i * 6 + 2], af[i * 6 + 3]), yaw = af[i * 6 + 4], y = af[i * 6 + 5], height = af[i * 6 + 5] });
            float[] df = R<float>(4); Decors = new Dec[df.Length / 6]; for (int i = 0; i < Decors.Length; i++) Decors[i] = new Dec { kind = (int)df[i * 6], c = new Vector2(df[i * 6 + 1], df[i * 6 + 2]), h = new Vector2(df[i * 6 + 3], df[i * 6 + 4]), yaw = df[i * 6 + 5] };
            float[] tf = R<float>(4); Trees = new Vector2[tf.Length / 2]; ChunkTrees = new List<int>[Chunks * Chunks]; for (int i = 0; i < Trees.Length; i++) { Trees[i] = new Vector2(tf[i * 2], tf[i * 2 + 1]); Bin(ChunkTrees, Trees[i].x, Trees[i].y, i); }
            for (int l = 0; l < 4; l++) Layers[l] = new Layer { v0 = Off(R<int>(4)), i0 = Off(R<int>(4)), v = R<ushort>(2), i = R<ushort>(2) };
            Curb0 = Off(R<int>(4)); Curbs = R<ushort>(2); Progress = .6f; ReadBuildings();
            string[] pn = S(); NHMarka.Hepsi(pn); byte[] pt = R<byte>(1); float[] pf = R<float>(4); Pois = new Poi[pn.Length]; ChunkPois = new List<int>[Chunks * Chunks];
            for (int i = 0; i < pn.Length; i++) { int k = i * 6; Pois[i] = new Poi { name = pn[i], type = pt[i], p = new Vector2(pf[k], pf[k + 1]), s = new Vector2(pf[k + 2], pf[k + 3]), yaw = pf[k + 4], w = pf[k + 5] }; if (pf[k + 5] > 0) Bin(ChunkPois, pf[k + 2], pf[k + 3], i); }
            buf = null; NHVenues.Resolve(Reserves); Cizirti(); ArsaDuzle(); NHPetrol.Bul(); NHMetro.Bul(); YoldakiEsya(); NHYol.Kur(); NHPeyzaj.Kur(); Progress = .7f; Ready = true;
        }
        private static float[] Scale(short[] a, float k) { float[] o = new float[a.Length]; for (int i = 0; i < o.Length; i++) o[i] = a[i] * k; return o; }
        private static void Bin(List<int>[] g, float x, float z, int id) { int cx = ChunkOf(x), cz = ChunkOf(z); if (cx < 0 || cz < 0 || cx >= Chunks || cz >= Chunks) return; int c = cz * Chunks + cx; (g[c] ??= new List<int>()).Add(id); }

        private static void ReadRoads()
        {
            float[] nf = R<float>(4); Nodes = new Vector3[nf.Length / 3]; for (int i = 0; i < Nodes.Length; i++) Nodes[i] = new Vector3(nf[i * 3], nf[i * 3 + 1], nf[i * 3 + 2]);
            Signal = R<byte>(1); int[] ab = R<int>(4); byte[] fl = R<byte>(1); float[] w = R<float>(4); int[] np = R<int>(4); float[] pf = R<float>(4); string[] names = S();
            int n = np.Length; Edges = new Edge[n]; List<int>[] ne = new List<int>[Nodes.Length]; ChunkEdges = new List<int>[Chunks * Chunks];
            for (int i = 0, q = 0; i < n; i++)
            {
                int f = fl[i * 4 + 2]; Edge e = new Edge { id = i, a = ab[i * 3], b = ab[i * 3 + 1], name = names[ab[i * 3 + 2]], cls = fl[i * 4], lanes = Mathf.Max(1, fl[i * 4 + 1]), one = (f & 1) != 0, bridge = (f & 2) != 0, link = (f & 4) != 0, round = (f & 8) != 0, w = w[i * 3], ta = w[i * 3 + 1], tb = w[i * 3 + 2], p = new Vector3[np[i]], s = new float[np[i]] };
                float x0 = 1e9f, x1 = -1e9f, z0 = 1e9f, z1 = -1e9f;
                for (int k = 0; k < np[i]; k++, q += 3) { Vector3 v = new Vector3(pf[q], pf[q + 1], pf[q + 2]); e.p[k] = v; if (k > 0) e.s[k] = e.s[k - 1] + Mathf.Max(1e-4f, Vector3.Distance(e.p[k - 1], v)); x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); z0 = Mathf.Min(z0, v.z); z1 = Mathf.Max(z1, v.z); }
                e.len = e.s[np[i] - 1]; Edges[i] = e; (ne[e.a] ??= new List<int>()).Add(i); if (e.b != e.a) (ne[e.b] ??= new List<int>()).Add(i);
                for (int cz = Mathf.Clamp(ChunkOf(z0), 0, 39); cz <= Mathf.Clamp(ChunkOf(z1), 0, 39); cz++) for (int cx = Mathf.Clamp(ChunkOf(x0), 0, 39); cx <= Mathf.Clamp(ChunkOf(x1), 0, 39); cx++) (ChunkEdges[cz * Chunks + cx] ??= new List<int>()).Add(i);
            }
            NodeEdges = new int[Nodes.Length][]; for (int i = 0; i < Nodes.Length; i++) NodeEdges[i] = ne[i] == null ? new int[0] : ne[i].ToArray();
        }

        private static void ReadBuildings()
        {
            Bld0 = Off(R<int>(4)); float[] f = R<float>(4); byte[] t = R<byte>(1); BRing = R<ushort>(2); BV = R<short>(2); BWall = R<byte>(1); ushort[] ni = R<ushort>(2); BIdx = R<ushort>(2); ushort[] nu = R<ushort>(2); BUV = R<short>(2);
            int n = ni.Length; Blds = new Bld[n]; int r = 0, v = 0, i0 = 0, u = 0;
            for (int i = 0; i < n; i++) { Blds[i] = new Bld { p = new Vector3(f[i * 5], f[i * 5 + 1], f[i * 5 + 2]), lo = f[i * 5 + 3], h = f[i * 5 + 4], type = t[i * 3], district = t[i * 3 + 1], rings = t[i * 3 + 2], r0 = r, v0 = v, f0 = v, i0 = i0, ni = ni[i], u0 = u, nu = nu[i] }; for (int k = 0; k < t[i * 3 + 2]; k++) v += BRing[r + k]; r += t[i * 3 + 2]; i0 += ni[i]; u += nu[i]; }
            int[] mi = R<int>(4); float[] mf = R<float>(4); Mosques.Clear(); for (int i = 0; i < mi.Length; i++) Mosques[mi[i]] = new Mosque { c = new Vector2(mf[i * 4], mf[i * 4 + 1]), r = mf[i * 4 + 2], minaret = mf[i * 4 + 3] > .5f };
        }

        // ------------------------------------------------------------------ SORGULAR
        /// <summary>Mekân zemininin üstüne çıkan yamacı indirir; dükkânın içine toprak girmez. Yollara dokunmaz.</summary>
        /// <summary>Dönük dikdörtgen içindeki arazi noktalarını verilen yüksekliğe getirir; yol altına dokunmaz.</summary>
        public static void Duzle(Vector2 c, Vector2 half, float yaw, float taban)
        {
            Quaternion q = Quaternion.Euler(0, -yaw, 0); float R = half.magnitude + Step; int x0 = Mathf.Max(0, (int)((c.x - R + Half) / Step)), x1 = Mathf.Min(N - 1, (int)((c.x + R + Half) / Step) + 1), z0 = Mathf.Max(0, (int)((c.y - R + Half) / Step)), z1 = Mathf.Min(N - 1, (int)((c.y + R + Half) / Step) + 1);
            for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) { int k = z * N + x; if (MajorDist[k] < 1) continue; Vector3 l = q * new Vector3(x * Step - Half - c.x, 0, z * Step - Half - c.y); if (Mathf.Abs(l.x) <= half.x + 3 && Mathf.Abs(l.z) <= half.y + 3) H[k] = taban; }
        }
        private static void ArsaDuzle()
        {
            foreach (NHVenues.Venue v in NHVenues.All)
            {
                if (v.free) continue; float taban = HeightAt(v.c.x, v.c.y) - .12f; Quaternion q = Quaternion.Euler(0, -v.yaw, 0); float R = v.half.magnitude + Step; int x0 = Mathf.Max(0, (int)((v.c.x - R + Half) / Step)), x1 = Mathf.Min(N - 1, (int)((v.c.x + R + Half) / Step) + 1), z0 = Mathf.Max(0, (int)((v.c.y - R + Half) / Step)), z1 = Mathf.Min(N - 1, (int)((v.c.y + R + Half) / Step) + 1);
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) { int k = z * N + x; if (H[k] <= taban || MajorDist[k] < 1) continue; Vector3 l = q * new Vector3(x * Step - Half - v.c.x, 0, z * Step - Half - v.c.y); if (Mathf.Abs(l.x) <= v.half.x && Mathf.Abs(l.z) <= v.half.y) H[k] = taban; }
            }
        }
        /// <summary>Otobanın gidiş ve gelişi arasında (ya da bağlantı yollarının ortasında) mı? Karşılıklı iki yönde de otoban varsa evet.</summary>
        private static bool Arada(Dec d)
        {
            int bit = 0; for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4, dx = Mathf.Cos(a), dz = Mathf.Sin(a); for (float t = 0; t < 84; t += 7) { Edge e = Nearest(d.c.x + dx * t, d.c.y + dz * t, 26, 1, out float u, out _); if (e != null && u < e.w * .5f + 3) { if (t < 8) return true; bit |= 1 << k; break; } } }
            return (bit & bit >> 4 & 15) != 0;
        }
        public static int YoldanKalkan { get; private set; }
        /// <summary>Ana yolun ya da otobanın üstüne düşen çocuk parkı, pazar ve benzeri blokları kaldırır.</summary>
        private static void YoldakiEsya()
        {
            List<Dec> l = new List<Dec>(Decors.Length); YoldanKalkan = 0; foreach (Dec d in Decors) { bool yol = false; Quaternion q = Quaternion.Euler(0, d.yaw, 0); for (float z = -1; z <= 1.01f && !yol; z += .25f) for (float x = -1; x <= 1.01f; x += .25f) { Vector3 w = q * new Vector3(x * d.h.x * .9f, 0, z * d.h.y * .9f); if (Sample(MajorDist, d.c.x + w.x, d.c.y + w.z) < .5f) { yol = true; break; } } if ((yol || Arada(d)) && d.kind != 5) YoldanKalkan++; else l.Add(d); } Decors = l.ToArray();
        }
        public static Reserve GetReserve(string n) { foreach (Reserve r in Reserves) if (r.name == n) return r; return default; }
        public static bool InReserve(float x, float z, float margin) { foreach (Reserve r in Reserves) { if (Mathf.Abs(x - r.c.x) + Mathf.Abs(z - r.c.y) > (r.h.x + r.h.y + margin) * 1.5f + 5) continue; Vector2 l = r.Local(x, z); if (Mathf.Abs(l.x) < r.h.x + margin && Mathf.Abs(l.y) < r.h.y + margin) return true; } return false; }
        public static int DistrictAt(float x, float z) => distr[Mathf.Clamp((int)((z + Half) / 20f), 0, 499) * 500 + Mathf.Clamp((int)((x + Half) / 20f), 0, 499)];
        public static int CoverAt(float x, float z) => Cover[Mathf.Clamp((int)((z + Half) / 5f), 0, 1999) * 2000 + Mathf.Clamp((int)((x + Half) / 5f), 0, 1999)];
        public static int ChunkOf(float w) => Mathf.FloorToInt((w + Half) / ChunkSize);
        /// <summary>En yakın yol. mask: izin verilen sınıflar (bit). d: orta çizgiye uzaklık, s: yol üstündeki yer.</summary>
        public static Edge Nearest(float x, float z, float max, int mask, out float d, out float s)
        {
            Edge best = null; float b = max * max; s = 0; int c0 = ChunkOf(x - max), c1 = ChunkOf(x + max), r0 = ChunkOf(z - max), r1 = ChunkOf(z + max);
            for (int cz = Mathf.Max(0, r0); cz <= Mathf.Min(39, r1); cz++) for (int cx = Mathf.Max(0, c0); cx <= Mathf.Min(39, c1); cx++)
            {
                List<int> l = ChunkEdges[cz * Chunks + cx]; if (l == null) continue;
                foreach (int id in l) { Edge e = Edges[id]; if ((mask >> e.cls & 1) == 0) continue; for (int k = 0; k < e.p.Length - 1; k++) { Vector3 p = e.p[k], q = e.p[k + 1]; float dx = q.x - p.x, dz = q.z - p.z, t = Mathf.Clamp01(((x - p.x) * dx + (z - p.z) * dz) / Mathf.Max(1e-4f, dx * dx + dz * dz)), ex = p.x + dx * t - x, ez = p.z + dz * t - z, v = ex * ex + ez * ez; if (v < b) { b = v; best = e; s = Mathf.Lerp(e.s[k], e.s[k + 1], t); } } }
            }
            d = Mathf.Sqrt(b); return best;
        }

        /// <summary>Kavşakta bu yol ana eksende mi (ışık A) yoksa çapraz mı (ışık B)?</summary>
        public static bool SignalAxis(Edge e, int node)
        {
            Edge m = null; foreach (int i in NodeEdges[node]) if (m == null || Edges[i].cls < m.cls || Edges[i].cls == m.cls && Edges[i].w > m.w + .1f) m = Edges[i];
            Vector3 D(Edge q) { float t = Mathf.Min(8f, q.len * .5f); Vector3 v = (q.a == node ? q.At(t, out _) : q.At(q.len - t, out _)) - Nodes[node]; v.y = 0; return v.normalized; } return e == m || Mathf.Abs(Vector3.Dot(D(e), D(m))) > .7f;
        }

        /// <summary>Arazi üçgenleriyle birebir aynı enterpolasyon.</summary>
        public static float HeightAt(float x, float z) => Sample(H, x, z);
        public static float Sample(float[] g, float x, float z)
        {
            float fx = Mathf.Clamp((x + Half) / Step, 0, N - 1.001f), fz = Mathf.Clamp((z + Half) / Step, 0, N - 1.001f);
            int ix = (int)fx, iz = (int)fz; fx -= ix; fz -= iz; int k = iz * N + ix;
            float a = g[k], b = g[k + 1], c = g[k + N], d = g[k + N + 1];
            return fx + fz < 1f ? a + (b - a) * fx + (c - a) * fz : d + (c - d) * (1f - fx) + (b - d) * (1f - fz);
        }
        public static Vector3 Ground(float x, float z, float up = 0f) => new Vector3(x, HeightAt(x, z) + up, z);
        /// <summary>Kaplamalar dahil yürünebilir yüzey (araçlar ve NPC'ler için).</summary>
        public static float SurfaceY(float x, float z) { float md = Sample(MajorDist, x, z); return HeightAt(x, z) + (md < 0 ? StreetY : md < 3 || Sample(Density, x, z) > 0.2f ? PadY : 0f); }
        public static bool IsWater(float x, float z) => HeightAt(x, z) < -0.6f;
        /// <summary>Semtin gelir düzeyi: 0 emekçi, 1 orta, 2 varlıklı. Sokaktaki insanların giyimini belirler.</summary>
        public static int Wealth(float x, float z) => NHMapData.Wealth(DistrictAt(x, z)) + 1;
        public static string DistrictName(Vector3 p)
        {
            if (Sample(Coast, p.x, p.z) < 0) return p.x < -2600f && p.z > 700f ? "İSTANBUL BOĞAZI" : "MARMARA DENİZİ";
            foreach (NHVenues.Venue v in NHVenues.All) if ((new Vector2(p.x, p.z) - v.c).sqrMagnitude < (v.half.magnitude + 4) * (v.half.magnitude + 4)) return v.name.ToUpper();
            foreach (Reserve r in Reserves) { if (r.name.StartsWith("VENUE_") || r.name.StartsWith("PAZAR") || r.name.StartsWith("SANAYI") || r.name.StartsWith("METRO")) continue; Vector2 l = r.Local(p.x, p.z); if (Mathf.Abs(l.x) < r.h.x && Mathf.Abs(l.y) < r.h.y) return NHNames.Pretty(r.name); }
            return NHMapData.Districts[DistrictAt(p.x, p.z)].title;
        }
    }


    public static class NHNames
    {
        private static readonly Dictionary<string, string> map = new Dictionary<string, string>
        {
            {"KADIKOY_MERKEZ","KADIKÖY MERKEZ"},{"CAMI_KADIKOY","KADIKÖY CAMİİ"},{"CAMI_USKUDAR","ÜSKÜDAR CAMİİ"},{"CAMI_UMRANIYE","ÜMRANİYE CAMİİ"},{"CAMLICA_CAMII","ÇAMLICA CAMİİ"},{"HAYDARPASA","HAYDARPAŞA"},{"KALAMIS","KALAMIŞ MARİNA"},{"MODA_BURNU","MODA"},{"KALAMIS_DOGU","KALAMIŞ"},{"DRAGOS_SAHIL","DRAGOS"},{"BAGDAT_CADDESI","BAĞDAT CADDESİ"},
            {"GOZTEPE","GÖZTEPE"},{"ERENKOY","ERENKÖY"},{"FENERBAHCE","FENERBAHÇE"},{"SUADIYE","SUADİYE"},{"BOSTANCI_KUZEY","BOSTANCI"},
            {"KUCUKYALI","KÜÇÜKYALI"},{"BAYRAMOGLU","BAYRAMOĞLU"},{"FIKIRTEPE","FİKİRTEPE"},{"USKUDAR","ÜSKÜDAR"},{"CAMLICA","ÇAMLICA"},
            {"ATASEHIR","ATAŞEHİR"},{"UMRANIYE","ÜMRANİYE"},{"KOZYATAGI","KOZYATAĞI"},{"TEKNO_SANAYI","TEKNOLOJİ & SANAYİ BÖLGESİ"},
            {"GUNEY_DOLGU","GÖZTEPE"},{"ORTA_DOLGU","KOZYATAĞI"},{"BEYKOZ_KOY","BEYKOZ"},{"POLONEZ","POLONEZ ARAŞTIRMA TESİSİ"},{"POLONEZ_LAB","POLONEZ ARAŞTIRMA TESİSİ"},
            {"ISL_KINALIADA","KINALIADA"},{"ISL_BURGAZADA","BURGAZADA"},{"ISL_HEYBELIADA","HEYBELİADA"},{"ISL_BUYUKADA","BÜYÜKADA"},
            {"ISL_SEDEF","SEDEF ADASI"},{"ISTLOGISTICS","KADIRGA"},{"CEYBIOTECH","ABIHAYAT"},{"ASEDEFENSE","YATAĞAN"},{"STARTECH","ULUĞBEY"}
        };
        public static string Pretty(string k) { if (k.StartsWith("PETROL_") && int.TryParse(k.Substring(7), out int pn) && pn < NHPetrol.Yerler.Count) return NHPetrol.Yerler[pn].ad.ToUpper(new System.Globalization.CultureInfo("tr-TR")); foreach (NHMapData.District d in NHMapData.Districts) if (d.name == k) return d.title; return map.TryGetValue(k, out string v) ? v : k; }
    }
}
