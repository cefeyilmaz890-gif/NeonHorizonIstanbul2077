using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Haritadaki boş, düz ve binasız alanları bulur; oralara yeni meydan, bostan, park ve benzeri bloklar konur.</summary>
    public static class NHBosluk
    {
        public struct Alan { public Vector2 c; public float yari, yaw, egim; public int ortu; }
        public static string Rapor = "";
        /// <summary>Kare alan boş mu: su, yol, bina, ayrılmış yer, mekân ve başka blok yok; zemin yeterince düz.</summary>
        public static bool Bos(float x, float z, float yari, float yaw, float egimMax, out float egim)
        {
            egim = 0; float R = yari * 1.42f; if (NHWorld.Sample(NHWorld.Coast, x, z) < R + 8 || NHWorld.Sample(NHWorld.MajorDist, x, z) < yari + 3 || NHWorld.InReserve(x, z, yari + 3)) return false;
            foreach (NHVenues.Venue v in NHVenues.All) { float d = v.half.magnitude + yari + 6; if ((v.c - new Vector2(x, z)).sqrMagnitude < d * d) return false; }
            Quaternion q = Quaternion.Euler(0, yaw, 0); float lo = 1e9f, hi = -1e9f; const int K = 5; for (int i = 0; i < K; i++) for (int j = 0; j < K; j++) { Vector3 w = q * new Vector3((i * 2f / (K - 1) - 1) * yari, 0, (j * 2f / (K - 1) - 1) * yari); float h = NHWorld.HeightAt(x + w.x, z + w.z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); if (hi - lo > egimMax) return false; if (NHChunkData.InBld(x + w.x, z + w.z, yari * .5f)) return false; }
            egim = hi - lo; NHWorld.Edge e = NHWorld.Nearest(x, z, yari + 30, 31, out float u, out _); return e == null || u > e.w * .5f + yari * 1.15f + 1.5f;
        }
        /// <summary>Taramanın dosyadaki sonucu (Resources/NeonHorizon/bosluk.bytes); ana iş parçacığında doldurulur. Harita değiştiyse damga tutmaz ve yeniden taranır.</summary>
        public static byte[] Ham; public static byte[] Yeni;
        private static int Damga() { int h = NHWorld.Blds.Length * 31 + NHWorld.Decors.Length; h = h * 31 + NHWorld.Edges.Length; foreach (NHVenues.Venue v in NHVenues.All) h = h * 31 + (int)(v.c.x * 3 + v.c.y * 7); return h; }
        public static List<Alan> Oku()
        {
            Yeni = null; int d = Damga(); if (Ham != null && Ham.Length > 8 && System.BitConverter.ToInt32(Ham, 0) == d) { int n = System.BitConverter.ToInt32(Ham, 4); List<Alan> l = new List<Alan>(n); for (int i = 0; i < n; i++) { float F(int k) => System.BitConverter.ToSingle(Ham, 8 + i * 20 + k * 4); l.Add(new Alan { c = new Vector2(F(0), F(1)), yari = F(2), yaw = F(3), egim = F(4) }); } Rapor = n + " boş alan (dosyadan)"; return l; }
            List<Alan> t = Tara(22, 25, 15, 3.2f); List<byte> b = new List<byte>(); b.AddRange(System.BitConverter.GetBytes(d)); b.AddRange(System.BitConverter.GetBytes(t.Count)); foreach (Alan a in t) foreach (float f in new[] { a.c.x, a.c.y, a.yari, a.yaw, a.egim }) b.AddRange(System.BitConverter.GetBytes(f)); Yeni = b.ToArray(); return t;
        }
        public static List<Alan> Tara(float adim, float buyuk, float kucuk, float egimMax)
        {
            System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew(); List<Alan> l = new List<Alan>(); Dictionary<long, List<Vector3>> izgara = new Dictionary<long, List<Vector3>>(); long Key(float x, float z) => (long)Mathf.FloorToInt(x / 100) * 100000 + Mathf.FloorToInt(z / 100);
            void Ekle(Vector2 c, float r) { long k = Key(c.x, c.y); if (!izgara.TryGetValue(k, out List<Vector3> g)) izgara[k] = g = new List<Vector3>(); g.Add(new Vector3(c.x, r, c.y)); }
            bool Yakin(float x, float z, float r) { for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) if (izgara.TryGetValue(Key(x + a * 100, z + b * 100), out List<Vector3> g)) foreach (Vector3 v in g) { float d = v.y + r, dx = v.x - x, dz = v.z - z; if (dx * dx + dz * dz < d * d) return true; } return false; }
            foreach (NHWorld.Dec d in NHWorld.Decors) Ekle(d.c, d.h.magnitude + 4); int[] ort = new int[8]; int aday = 0;
            foreach (float yari in new[] { buyuk, kucuk }) for (float z = -4900; z < 4900; z += adim) for (float x = -4900; x < 4900; x += adim)
            {
                int c = NHWorld.CoverAt(x, z); if (c == 3 || c == 4 || c == 6 || !NHChunkData.InBld(x, z, 75) || Yakin(x, z, yari * 1.42f)) continue; aday++; NHWorld.Edge e = NHWorld.Nearest(x, z, yari + 55, 31, out _, out float es); if (e == null) continue; e.At(es, out Vector3 y); float yaw = Mathf.Atan2(y.x, y.z) * Mathf.Rad2Deg; if (!Bos(x, z, yari, yaw, egimMax, out float eg)) continue;
                l.Add(new Alan { c = new Vector2(x, z), yari = yari, yaw = yaw, egim = eg, ortu = c }); ort[Mathf.Clamp(c, 0, 7)]++; Ekle(new Vector2(x, z), yari * 1.42f + 6);
            }
            Rapor = l.Count + " boş alan, " + aday + " aday, " + sw.ElapsedMilliseconds + " ms, örtü " + string.Join("/", ort); return l;
        }
    }
}
