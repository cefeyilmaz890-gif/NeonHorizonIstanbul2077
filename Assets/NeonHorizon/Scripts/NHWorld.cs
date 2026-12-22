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
    public static class NHWorld
    {
        public const float Size = 10000f, Half = 5000f;
        public const float Step = 10f;
        public const int N = 1001;
        public const float ChunkSize = 250f;
        public const int Chunks = 40;
        public const int Cells = 80;             // sokak ızgarası (125 m)
        public const float CellSize = 125f;
        public const float StreetHalf = 5.5f;
        public const float StreetY = 0.07f, PadY = 0.17f, MajorY = 0.24f;

        public static int Seed = 2077;
        public static volatile float Progress;
        public static bool Ready;

        public static float[] H, Coast, Density, MajorDist;
        public static byte[] MajorCls;           // 0 yok, 1 otoyol, 2 cadde/sahil

        public class Road
        {
            public string name; public char cls; public float width; public bool bridge;
            public Vector3[] p; public Vector3[] dir; public float length; public float step;
            public Vector3 Right(int i) => new Vector3(dir[i].z, 0, -dir[i].x).normalized;
            public Vector3 At(float s, out Vector3 d)
            {
                float f = Mathf.Clamp(s / step, 0, p.Length - 1.001f); int i = (int)f; f -= i;
                d = Vector3.Slerp(dir[i], dir[i + 1], f);
                return Vector3.Lerp(p[i], p[i + 1], f);
            }
        }
        public static Road[] Roads;
        public static List<int>[] ChunkRoadSegs; // chunk -> (yol << 16 | parça)

        public struct Reserve { public string name; public Vector2 c, h; public float height; }
        public static readonly List<Reserve> Reserves = new List<Reserve>();

        public static Vector2[,] Nodes;
        public static bool[,] EdgeX, EdgeZ;      // (i,j)->(i+1,j)   /   (i,j)->(i,j+1)
        public static byte[,] Block;             // 0 boş, 1 şehir, 2 park, 3 meydan, 4 mekan, 5 oto sanayi
        public static int[,] BlockDistrict;
        public static float[,] NodeStyle;

        public static Vector2 ToWorld(Vector2 km) => new Vector2((km.x - 5f) * 1000f, (km.y - 5f) * 1000f);
        public static Vector2 ToKm(Vector3 w) => new Vector2(w.x / 1000f + 5f, w.z / 1000f + 5f);

        // ------------------------------------------------------------------ INIT
        public static void Init(int seed)
        {
            Ready = false; Seed = seed; Progress = 0f;
            H = new float[N * N]; Coast = new float[N * N]; Density = new float[N * N];
            MajorDist = new float[N * N]; MajorCls = new byte[N * N];

            Vector2[] sea = new Vector2[NHMapData.Sea.Length];
            for (int i = 0; i < sea.Length; i++)
            {
                sea[i] = ToWorld(NHMapData.Sea[i]);
                // Harita kenarındaki köşeleri dışarı it: kenar boyunca sahte kıyı oluşmasın.
                if (sea[i].x < -Half + 15) sea[i].x -= 900; if (sea[i].x > Half - 15) sea[i].x += 900;
                if (sea[i].y < -Half + 15) sea[i].y -= 900; if (sea[i].y > Half - 15) sea[i].y += 900;
            }

            Parallel.For(0, N, z =>
            {
                for (int x = 0; x < N; x++)
                {
                    int k = z * N + x; float wx = x * Step - Half, wz = z * Step - Half;
                    MajorDist[k] = 999f;
                    float sd = CoastDistance(wx, wz, sea);
                    Coast[k] = sd;
                    Density[k] = sd > 0 ? RawDensity(wx, wz) : 0f;
                    H[k] = BaseHeight(wx, wz, sd, Density[k]);
                }
            });
            Progress = 0.35f;

            BuildReserves();
            foreach (Reserve r in Reserves) Flatten(r);
            Smooth(5);
            BuildRoads();
            Progress = 0.6f;
            foreach (Reserve r in Reserves) Level(r);
            Smooth(2); foreach (Reserve r in Reserves) Level(r);
            BuildStreets();
            Progress = 0.7f;
            Ready = true;
        }

        private static float Fbm(float x, float z, float f) =>
            NHNoise.Perlin(x * f + 531.7f, z * f + 217.3f) - 0.5f;

        private static float SegDist(float px, float pz, Vector2 a, Vector2 b)
        {
            float dx = b.x - a.x, dz = b.y - a.y;
            float t = ((px - a.x) * dx + (pz - a.y) * dz) / Mathf.Max(1e-4f, dx * dx + dz * dz);
            t = t < 0 ? 0 : t > 1 ? 1 : t;
            float ex = a.x + dx * t - px, ez = a.y + dz * t - pz;
            return Mathf.Sqrt(ex * ex + ez * ez);
        }

        /// <summary>Kıyıya işaretli mesafe: kara +, deniz -.</summary>
        private static float CoastDistance(float x, float z, Vector2[] sea)
        {
            float best = 1e9f; bool inside = false;
            for (int i = 0, j = sea.Length - 1; i < sea.Length; j = i++)
            {
                best = Mathf.Min(best, SegDist(x, z, sea[j], sea[i]));
                if (sea[i].y > z != sea[j].y > z &&
                    x < (sea[j].x - sea[i].x) * (z - sea[i].y) / (sea[j].y - sea[i].y) + sea[i].x) inside = !inside;
            }
            float sd = inside ? -best : best;
            sd += Fbm(x, z, 0.0065f) * 34f + Fbm(x, z, 0.021f) * 12f;

            foreach (NHMapData.Island isl in NHMapData.Islands)
            {
                Vector2 c = ToWorld(isl.c); float rx = isl.r.x * 1000f, rz = isl.r.y * 1000f;
                float dx = x - c.x, dz = z - c.y, a = isl.rot * Mathf.Deg2Rad;
                if (dx * dx + dz * dz > rx * rx * 6f + 90000f) continue;
                float ux = dx * Mathf.Cos(a) - dz * Mathf.Sin(a), uz = dx * Mathf.Sin(a) + dz * Mathf.Cos(a);
                float ang = Mathf.Atan2(uz / rz, ux / rx);
                float wob = rx < 100 ? 1f : 1f + 0.07f * Mathf.Sin(ang * 5f + c.x) + 0.05f * Mathf.Sin(ang * 9f + c.y) + Fbm(x, z, 0.008f) * 0.16f;
                float q = Mathf.Sqrt(ux * ux / (rx * rx) + uz * uz / (rz * rz));
                float isd = (wob - q) * Mathf.Min(rx, rz);
                if (isd > sd) sd = isd;
            }
            return sd;
        }

        private static float RectFall(float x, float z, Vector2 cKm, Vector2 hKm, float soft)
        {
            Vector2 c = ToWorld(cKm);
            float dx = Mathf.Abs(x - c.x) - hKm.x * 1000f, dz = Mathf.Abs(z - c.y) - hKm.y * 1000f;
            float d = Mathf.Max(dx, dz);
            return Mathf.Clamp01(-d / soft + 0.5f);
        }

        private static float RawDensity(float x, float z)
        {
            float d = 0f; float wx = x + Fbm(x, z, 0.004f) * 160f, wz = z + Fbm(z, x, 0.004f) * 160f;
            foreach (NHMapData.District t in NHMapData.Districts)
                d = Mathf.Max(d, RectFall(wx, wz, t.c, t.h, 120f) * t.density);
            foreach (NHMapData.Park p in NHMapData.Parks) d *= 1f - Mathf.Clamp01(RectFall(wx, wz, p.c, p.h, 60f) * 1.1f);
            return d;
        }

        private static float Gauss(float x, float z, float kx, float kz, float rx, float rz)
        {
            Vector2 c = ToWorld(new Vector2(kx, kz));
            float dx = (x - c.x) / rx, dz = (z - c.y) / rz; return Mathf.Exp(-(dx * dx + dz * dz));
        }

        private static float BaseHeight(float x, float z, float sd, float dens)
        {
            if (sd < 8f)
            {
                if (sd > -12f) return Mathf.Lerp(-4f, 2.3f, (sd + 12f) / 20f);
                return -4f - 14f * (1f - Mathf.Exp((sd + 12f) / 220f));
            }
            foreach (NHMapData.Island isl in NHMapData.Islands)
            {
                Vector2 c = ToWorld(isl.c); float rx = isl.r.x * 1000f, rz = isl.r.y * 1000f;
                float dx = (x - c.x) / rx, dz = (z - c.y) / rz; float q = dx * dx + dz * dz;
                if (q > 1.7f) continue;
                float rise = Mathf.SmoothStep(0, 1, Mathf.Clamp01((sd - 40f) / Mathf.Max(60f, rz * 0.8f)));
                return 2.3f + rise * isl.hill * (0.85f + 0.6f * Fbm(x, z, 0.006f));
            }
            float inland = Mathf.SmoothStep(0, 1, Mathf.Clamp01((sd - 30f) / 1300f));
            float north = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(700f, 5000f, z));
            float h = 12f + north * 58f + Fbm(x, z, 0.00055f) * 42f + Fbm(x, z, 0.0014f) * 20f;
            h += Gauss(x, z, 6.4f, 9.15f, 620f, 520f) * 150f;     // Çamlıca
            h += Gauss(x, z, 8.7f, 9.6f, 1500f, 700f) * 85f;      // Beykoz
            h += Gauss(x, z, 3.4f, 9.1f, 700f, 600f) * 45f;       // Üsküdar sırtları
            h += Gauss(x, z, 9.6f, 5.2f, 700f, 700f) * 60f;       // doğu tepeleri
            h += Gauss(x, z, 9.7f, 2.9f, 520f, 700f) * 70f;       // Dragos
            float wild = 1f - Mathf.Clamp01(dens * 1.6f);
            h += wild * (Mathf.Abs(Fbm(x, z, 0.0032f)) * 46f + Fbm(x, z, 0.011f) * 9f);
            return 2.3f + Mathf.Max(0f, h) * inland;
        }

        private static void Smooth(int passes)
        {
            float[] t = new float[N * N];
            for (int p = 0; p < passes; p++)
            {
                Parallel.For(0, N, z =>
                {
                    for (int x = 0; x < N; x++)
                    {
                        int k = z * N + x; t[k] = H[k];
                        if (x == 0 || z == 0 || x == N - 1 || z == N - 1 || Coast[k] < 26f) continue;
                        float w = Mathf.Clamp01(Mathf.Max(Density[k] * 2.2f, 1.4f - MajorDist[k] / 60f));
                        if (w <= 0.01f) continue;
                        float a = (H[k - 1] + H[k + 1] + H[k - N] + H[k + N]) * 0.17f +
                                  (H[k - N - 1] + H[k - N + 1] + H[k + N - 1] + H[k + N + 1]) * 0.08f;
                        t[k] = Mathf.Lerp(H[k], a, w);
                    }
                });
                float[] s = H; H = t; t = s;
            }
        }

        // ------------------------------------------------------------------ REZERVE ALANLAR (özel yapılar)
        public static Vector2 NodeAt(int i, int j)
        {
            float x = i * CellSize - Half, z = j * CellSize - Half; return new Vector2(x + Fbm(x, z, 0.0011f) * 130f + Fbm(x, z, 0.004f) * 34f, z + Fbm(z + 900f, x, 0.0011f) * 130f + Fbm(z, x + 700f, 0.004f) * 34f);
        }
        private static void BuildReserves()
        {
            Reserves.Clear();
            foreach (NHMapData.Campus c in NHMapData.Campuses)
                Reserves.Add(new Reserve { name = c.name, c = ToWorld(c.c), h = c.h * 1000f - new Vector2(25, 25) });
            void Add(string n, Vector2 km, float hx, float hz) => Reserves.Add(new Reserve { name = n, c = ToWorld(km), h = new Vector2(hx, hz) });
            Add("CAMLICA_KULESI", NHMapData.LM_CAMLICA_KULESI, 75, 75);
            Add("STADYUM", NHMapData.LM_STADYUM, 125, 105);
            Add("HAYDARPASA_GAR", new Vector2(1.95f, 5.78f), 85, 45);
            Add("POLONEZ_LAB", new Vector2(9.55f, 8.95f), 110, 90);
            Add("CAMI_USKUDAR", new Vector2(2.95f, 8.12f), 55, 55);
            Add("CAMI_KADIKOY", new Vector2(3.28f, 5.42f), 50, 50);
            Add("CAMI_UMRANIYE", new Vector2(9.0f, 8.15f), 55, 55);
            Add("MEYDAN_KADIKOY", new Vector2(3.68f, 5.62f), 85, 70);
            NHVenues.Resolve(Reserves);
        }

        public static Reserve GetReserve(string n) { foreach (Reserve r in Reserves) if (r.name == n) return r; return default; }

        private static void Flatten(Reserve r)
        {
            float sum = 0; int cnt = 0;
            ForRect(r.c, r.h, (k, x, z) => { sum += H[k]; cnt++; });
            float h = Mathf.Max(3f, sum / Mathf.Max(1, cnt));
            ForRect(r.c, r.h + new Vector2(70, 70), (k, x, z) =>
            {
                float d = Mathf.Max(Mathf.Abs(x - r.c.x) - r.h.x, Mathf.Abs(z - r.c.y) - r.h.y);
                H[k] = Mathf.Lerp(h, H[k], Mathf.SmoothStep(0, 1, Mathf.Clamp01((d - 12f) / 55f)));
            });
        }

        /// <summary>Yollar açıldıktan sonra mekan zeminini yol kotuna oturtur.</summary>
        private static void Level(Reserve r)
        {
            float sum = 0; int n = 0; ForRect(r.c, r.h, (k, x, z) => { if (MajorDist[k] > 1f) { sum += H[k]; n++; } }); if (n == 0) return; float h = Mathf.Max(2.6f, sum / n);
            ForRect(r.c, r.h + new Vector2(45, 45), (k, x, z) => { float d = Mathf.Max(Mathf.Abs(x - r.c.x) - r.h.x, Mathf.Abs(z - r.c.y) - r.h.y), w = 1f - Mathf.SmoothStep(0, 1, Mathf.Clamp01((d - 11f) / 32f)); w *= Mathf.Clamp01((MajorDist[k] - 11f) / 16f); if (Coast[k] > 14f) H[k] = Mathf.Lerp(H[k], h, w); });
        }
        private static void ForRect(Vector2 c, Vector2 h, Action<int, float, float> f)
        {
            int x0 = Mathf.Max(0, Idx(c.x - h.x)), x1 = Mathf.Min(N - 1, Idx(c.x + h.x) + 1);
            int z0 = Mathf.Max(0, Idx(c.y - h.y)), z1 = Mathf.Min(N - 1, Idx(c.y + h.y) + 1);
            for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) f(z * N + x, x * Step - Half, z * Step - Half);
        }
        private static int Idx(float w) => Mathf.FloorToInt((w + Half) / Step);

        public static bool InReserve(float x, float z, float margin)
        {
            foreach (Reserve r in Reserves)
                if (Mathf.Abs(x - r.c.x) < r.h.x + margin && Mathf.Abs(z - r.c.y) < r.h.y + margin) return true;
            return false;
        }

        // ------------------------------------------------------------------ ANA YOLLAR
        private static void BuildRoads()
        {
            Roads = new Road[NHMapData.Roads.Length];
            ChunkRoadSegs = new List<int>[Chunks * Chunks];
            float[] wSum = new float[N * N], hSum = new float[N * N], wMax = new float[N * N];

            for (int r = 0; r < Roads.Length; r++)
            {
                NHMapData.RoadDef def = NHMapData.Roads[r];
                List<Vector2> pts = Resample(def.pts, 10f);
                Road road = new Road { name = def.name, cls = def.cls, width = def.width, bridge = def.bridge, step = 10f };
                int n = pts.Count; road.p = new Vector3[n]; road.dir = new Vector3[n];
                float[] y = new float[n];
                for (int i = 0; i < n; i++) y[i] = Mathf.Max(2.6f, HeightAt(pts[i].x, pts[i].y));
                for (int pass = 0, np = def.cls == 'H' ? 420 : def.cls == 'A' ? 110 : 40; pass < np; pass++)
                {
                    float[] yy = (float[])y.Clone();
                    for (int i = 1; i < n - 1; i++) yy[i] = (y[i - 1] + y[i] * 2f + y[i + 1]) * 0.25f;
                    y = yy;
                }
                if (def.bridge)   // Asma köprü: karadan 34 m tabliye yüksekliğine çıkar.
                    for (int i = 0; i < n; i++) y[i] = Mathf.Lerp(2.6f, 34f, Mathf.SmoothStep(0, 1, Mathf.Clamp01((n - 1 - i) / 48f)));
                for (int i = 0; i < n; i++) road.p[i] = new Vector3(pts[i].x, y[i], pts[i].y);
                for (int i = 0; i < n; i++) road.dir[i] = (road.p[Mathf.Min(n - 1, i + 1)] - road.p[Mathf.Max(0, i - 1)]).normalized;
                road.length = (n - 1) * 10f; Roads[r] = road;
                if (def.bridge) continue;

                float hw = def.width * 0.5f;
                for (int i = 0; i < n - 1; i++)
                {
                    Vector3 m = (road.p[i] + road.p[i + 1]) * 0.5f;
                    int cx = ChunkOf(m.x), cz = ChunkOf(m.z);
                    if (cx >= 0 && cz >= 0 && cx < Chunks && cz < Chunks)
                    {
                        int ci = cz * Chunks + cx;
                        if (ChunkRoadSegs[ci] == null) ChunkRoadSegs[ci] = new List<int>();
                        ChunkRoadSegs[ci].Add(r << 16 | i);
                    }
                }
                // Koridor: her ızgara noktasının bu yola en yakın mesafesi + profil yüksekliği
                Dictionary<int, Vector2> near = new Dictionary<int, Vector2>();
                for (int i = 0; i < n; i++)
                {
                    Vector3 q = road.p[i];
                    ForRect(new Vector2(q.x, q.z), Vector2.one * (hw + 70f), (k, x, z) =>
                    {
                        float d = (x - q.x) * (x - q.x) + (z - q.z) * (z - q.z);
                        if (!near.TryGetValue(k, out Vector2 o) || d < o.x) near[k] = new Vector2(d, q.y);
                    });
                }
                foreach (KeyValuePair<int, Vector2> kv in near)
                {
                    float d = Mathf.Sqrt(kv.Value.x) - hw;
                    if (d < MajorDist[kv.Key]) { MajorDist[kv.Key] = d; MajorCls[kv.Key] = (byte)(def.cls == 'H' ? 1 : 2); }
                    float w = 1f - Mathf.SmoothStep(0, 1, Mathf.Clamp01((d - 14f) / 50f));
                    if (w <= 0) continue;
                    float ww = w * w * w; wSum[kv.Key] += ww; hSum[kv.Key] += ww * kv.Value.y; wMax[kv.Key] = Mathf.Max(wMax[kv.Key], w);
                }
            }
            for (int k = 0; k < N * N; k++)
                if (wSum[k] > 1e-5f) H[k] = Mathf.Lerp(H[k], hSum[k] / wSum[k], wMax[k]);
        }

        private static List<Vector2> Resample(Vector2[] km, float step)
        {
            List<Vector2> dense = new List<Vector2>();
            int n = km.Length;
            for (int i = 0; i < n - 1; i++)
            {
                Vector2 a = ToWorld(km[Mathf.Max(0, i - 1)]), b = ToWorld(km[i]), c = ToWorld(km[i + 1]), d = ToWorld(km[Mathf.Min(n - 1, i + 2)]);
                for (int s = 0; s < 40; s++)
                {
                    float t = s / 40f, t2 = t * t, t3 = t2 * t;
                    dense.Add(0.5f * ((2f * b) + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t2 + (3f * b - a - 3f * c + d) * t3));
                }
            }
            dense.Add(ToWorld(km[n - 1]));
            List<Vector2> o = new List<Vector2> { dense[0] };
            float acc = 0;
            for (int i = 1; i < dense.Count; i++)
            {
                Vector2 a = dense[i - 1], b = dense[i]; float l = Vector2.Distance(a, b);
                while (acc + l >= step)
                {
                    float t = (step - acc) / l; a = Vector2.Lerp(a, b, t); o.Add(a); l = Vector2.Distance(a, b); acc = 0;
                }
                acc += l;
            }
            return o;
        }

        // ------------------------------------------------------------------ SOKAKLAR
        private static void BuildStreets()
        {
            int M = Cells + 1;
            Nodes = new Vector2[M, M]; EdgeX = new bool[M, M]; EdgeZ = new bool[M, M];
            Block = new byte[Cells, Cells]; BlockDistrict = new int[Cells, Cells];
            for (int j = 0; j < M; j++) for (int i = 0; i < M; i++)
            {
                Nodes[i, j] = NodeAt(i, j);
            }
            for (int j = 0; j < M; j++) for (int i = 0; i < M; i++)
            {
                if (i < Cells) EdgeX[i, j] = EdgeOk(Nodes[i, j], Nodes[i + 1, j]);
                if (j < Cells) EdgeZ[i, j] = EdgeOk(Nodes[i, j], Nodes[i, j + 1]);
            }
            for (int j = 0; j < Cells; j++) for (int i = 0; i < Cells; i++)
            {
                Vector2 c = (Nodes[i, j] + Nodes[i + 1, j] + Nodes[i, j + 1] + Nodes[i + 1, j + 1]) * 0.25f;
                BlockDistrict[i, j] = DistrictAt(c.x, c.y);
                float dens = Sample(Density, c.x, c.y);
                int edges = (EdgeX[i, j] ? 1 : 0) + (EdgeX[i, j + 1] ? 1 : 0) + (EdgeZ[i, j] ? 1 : 0) + (EdgeZ[i + 1, j] ? 1 : 0);
                if (NHVenues.IsBlock(i, j)) { Block[i, j] = 4; continue; }
                if (Sample(Coast, c.x, c.y) < 45f || dens < .18f) continue;
                if (edges < 2) { if (!InReserve(c.x, c.y, -20f)) Block[i, j] = (byte)(InReserve(c.x, c.y, 80f) ? 3 : 2); continue; }
                NHRng r = NHRng.At(i, j, 11);
                Block[i, j] = (byte)(NHVenues.Industrial(c) && Sample(Density, c.x, c.y) > .25f && Sample(MajorDist, c.x, c.y) > 40f ? 5 : r.Chance(0.11f) ? 2 : 1);
            }
        }

        private static bool EdgeOk(Vector2 a, Vector2 b)
        {
            float dens = 0; int nearMajor = 0; Vector2 d = (b - a).normalized;
            for (int s = 0; s <= 10; s++)
            {
                Vector2 p = Vector2.Lerp(a, b, s / 10f);
                if (Mathf.Abs(p.x) > Half - 40 || Mathf.Abs(p.y) > Half - 40) return false;
                if (Sample(Coast, p.x, p.y) < 24f) return false;
                if (InReserve(p.x, p.y, 8f)) return false;
                float md = Sample(MajorDist, p.x, p.y);
                if (md < 6f) { if (ClsAt(p.x, p.y) == 1) return false; }
                if (md < 9f) nearMajor++;
                dens += Sample(Density, p.x, p.y);
                Vector2 q = p + d * 10f;
                if (Mathf.Abs(HeightAt(q.x, q.y) - HeightAt(p.x, p.y)) > 2.2f) return false;
            }
            return dens / 11f > 0.2f && nearMajor < 6;
        }

        public static int DistrictAt(float x, float z)
        {
            int best = -1; float score = 0f;
            for (int i = 0; i < NHMapData.Districts.Length; i++)
            {
                NHMapData.District t = NHMapData.Districts[i];
                float f = RectFall(x, z, t.c, t.h, 90f); if (f <= 0) continue;
                float s = f / (0.25f + t.h.x * t.h.y); if (s > score) { score = s; best = i; }
            }
            return best;
        }

        // ------------------------------------------------------------------ SORGULAR
        public static int ChunkOf(float w) => Mathf.FloorToInt((w + Half) / ChunkSize);
        private static byte ClsAt(float x, float z) =>
            MajorCls[Mathf.Clamp(Mathf.RoundToInt((z + Half) / Step), 0, N - 1) * N + Mathf.Clamp(Mathf.RoundToInt((x + Half) / Step), 0, N - 1)];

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
        public static float SurfaceY(float x, float z)
        {
            float md = Sample(MajorDist, x, z);
            return HeightAt(x, z) + (md < 0 ? MajorY : Sample(Density, x, z) > 0.2f ? 0.12f : 0f);
        }
        public static bool IsWater(float x, float z) => HeightAt(x, z) < -0.6f;

        /// <summary>Semtin gelir düzeyi: 0 emekçi, 1 orta, 2 varlıklı. Sokaktaki insanların giyimini belirler.</summary>
        public static int Wealth(float x, float z)
        {
            int d = DistrictAt(x, z); if (d < 0) return 1; string n = NHMapData.Districts[d].name;
            if (n == "UMRANIYE" || n == "FIKIRTEPE" || n == "TEKNO_SANAYI" || n == "KUCUKYALI" || n == "BEYKOZ_KOY") return 0; return n.StartsWith("KALAMIS") || n == "CADDEBOSTAN" || n == "FENERBAHCE" || n == "SUADIYE" || n == "BAGDAT_CADDESI" || n == "ERENKOY" || n.StartsWith("MODA") || n == "KOZYATAGI" ? 2 : 1;
        }
        public static string DistrictName(Vector3 p)
        {
            if (Sample(Coast, p.x, p.z) < 0) return p.x < -2600f && p.z > 700f ? "İSTANBUL BOĞAZI" : "MARMARA DENİZİ";
            foreach (NHVenues.Venue v in NHVenues.All) if (Mathf.Abs(p.x - v.c.x) < v.half.x + 4 && Mathf.Abs(p.z - v.c.y) < v.half.y + 4) return v.name.ToUpper();
            foreach (NHMapData.Campus c in NHMapData.Campuses)
            {
                Vector2 w = ToWorld(c.c);
                if (Mathf.Abs(p.x - w.x) < c.h.x * 1000f && Mathf.Abs(p.z - w.y) < c.h.y * 1000f) return NHNames.Pretty(c.name);
            }
            if (NHVenues.Industrial(new Vector2(p.x, p.z))) return "BOSTANCI OTO SANAYİ";
            int d = DistrictAt(p.x, p.z);
            return d < 0 ? (p.x < -4500f && p.z > 700f ? "AVRUPA YAKASI" : p.z > 2500f ? "BEYKOZ ORMANLARI" : "YEŞİL KUŞAK") : NHNames.Pretty(NHMapData.Districts[d].name);
        }
    }

    public static class NHNames
    {
        private static readonly Dictionary<string, string> map = new Dictionary<string, string>
        {
            {"KADIKOY_MERKEZ","KADIKÖY MERKEZ"},{"HAYDARPASA","HAYDARPAŞA"},{"KALAMIS","KALAMIŞ MARİNA"},{"MODA_BURNU","MODA"},{"KALAMIS_DOGU","KALAMIŞ"},{"DRAGOS_SAHIL","DRAGOS"},{"BAGDAT_CADDESI","BAĞDAT CADDESİ"},
            {"GOZTEPE","GÖZTEPE"},{"ERENKOY","ERENKÖY"},{"FENERBAHCE","FENERBAHÇE"},{"SUADIYE","SUADİYE"},{"BOSTANCI_KUZEY","BOSTANCI"},
            {"KUCUKYALI","KÜÇÜKYALI"},{"BAYRAMOGLU","BAYRAMOĞLU"},{"FIKIRTEPE","FİKİRTEPE"},{"USKUDAR","ÜSKÜDAR"},{"CAMLICA","ÇAMLICA"},
            {"ATASEHIR","ATAŞEHİR"},{"UMRANIYE","ÜMRANİYE"},{"KOZYATAGI","KOZYATAĞI"},{"TEKNO_SANAYI","TEKNOLOJİ & SANAYİ BÖLGESİ"},
            {"GUNEY_DOLGU","GÖZTEPE"},{"ORTA_DOLGU","KOZYATAĞI"},{"BEYKOZ_KOY","BEYKOZ"},{"POLONEZ","POLONEZ ARAŞTIRMA TESİSİ"},
            {"ISL_KINALIADA","KINALIADA"},{"ISL_BURGAZADA","BURGAZADA"},{"ISL_HEYBELIADA","HEYBELİADA"},{"ISL_BUYUKADA","BÜYÜKADA"},
            {"ISL_SEDEF","SEDEF ADASI"},{"ISTLOGISTICS","KADIRGA"},{"CEYBIOTECH","ABIHAYAT"},{"ASEDEFENSE","YATAĞAN"},{"STARTECH","ULUĞBEY"}
        };
        public static string Pretty(string k) => map.TryGetValue(k, out string v) ? v : k;
    }
}
