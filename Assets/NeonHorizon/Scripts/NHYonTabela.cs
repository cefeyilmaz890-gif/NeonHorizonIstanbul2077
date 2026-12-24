using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kavşak öncesi yön tabelaları: her kolun gerçek sokak adı ve vardığı semt, dönüş yönünde ok. Otoyol yeşil, ana yol mavi. Ayrıca dükkân tabelalarının üst üste binmesini önler.</summary>
    public partial class NHTabela
    {
        private struct Kol { public string ad; public float aci; }
        private class Yon { public Vector3 p; public float yaw; public bool oto; public Kol[] kol; }
        private readonly List<Yon> yonler = new List<Yon>(); private Dictionary<int, List<Yon>> yonIzgara; private float[] poiEn, poiY; public int YonSay => yonler.Count; public int YonCizilen { get; private set; } public int GizliTabela { get; private set; } public int DaralanTabela { get; private set; }
        public IEnumerable<(Vector3 p, float yaw, string yazi)> YonListe() { foreach (Yon y in yonler) yield return (y.p, y.yaw, string.Join(" / ", System.Array.ConvertAll(y.kol, k => (k.aci < -35 ? "sol " : k.aci > 35 ? "sağ " : "düz ") + k.ad))); }

        /// <summary>Aynı duvardaki iki tabela sığmıyorsa ikisini de daraltır; yer hiç yoksa sonrakini çizmez.</summary>
        private void PoiAyir()
        {
            NHWorld.Poi[] P = NHWorld.Pois; poiEn = new float[P.Length]; poiY = new float[P.Length]; for (int i = 0; i < P.Length; i++) { poiEn[i] = P[i].w; if (P[i].w > 0) poiY[i] = Taban(P[i].s); } Dictionary<int, List<int>> iz = new Dictionary<int, List<int>>(); int Hc(float x, float z) => Mathf.FloorToInt(x / 10) * 73856 + Mathf.FloorToInt(z / 10);
            for (int i = 0; i < P.Length; i++)
            {
                if (poiEn[i] <= 0 || string.IsNullOrEmpty(P[i].name)) continue; float a = P[i].yaw * Mathf.Deg2Rad; Vector2 r = new Vector2(Mathf.Cos(a), -Mathf.Sin(a)), s = P[i].s;
                for (int dz = -1; dz <= 1 && poiEn[i] > 0; dz++) for (int dx = -1; dx <= 1 && poiEn[i] > 0; dx++) if (iz.TryGetValue(Hc(s.x + dx * 10, s.y + dz * 10), out List<int> l)) foreach (int j in l)
                {
                    if (poiEn[j] <= 0 || Mathf.Abs(Mathf.DeltaAngle(P[i].yaw, P[j].yaw)) > 25) continue; Vector2 e = P[j].s - s; float yan = Mathf.Abs(Vector2.Dot(e, r)); if (Mathf.Abs(e.x * r.y - e.y * r.x) > 1.6f || yan >= (Gen(i) + Gen(j)) * .5f + .1f) continue;
                    if (yan < 2.3f) { poiEn[i] = 0; GizliTabela++; break; } poiEn[i] = Mathf.Min(poiEn[i], yan - .1f + .2f); poiEn[j] = Mathf.Min(poiEn[j], yan - .1f + .2f); DaralanTabela++;
                }
                if (poiEn[i] <= 0) continue; int h = Hc(s.x, s.y); if (!iz.TryGetValue(h, out List<int> q)) iz[h] = q = new List<int>(); q.Add(i);
            }
        }
        /// <summary>Tabela duvarın dibine göre asılır: eğimli sokakta arazi ile binanın tabanı aynı değildir.</summary>
        private static float Taban(Vector2 s)
        {
            float en = 1.5f * 1.5f, y = NHWorld.HeightAt(s.x, s.y); int cx = NHWorld.ChunkOf(s.x), cz = NHWorld.ChunkOf(s.y); for (int j = Mathf.Max(0, cz - 1); j <= Mathf.Min(39, cz + 1); j++) for (int i = Mathf.Max(0, cx - 1); i <= Mathf.Min(39, cx + 1); i++) for (int b = NHWorld.Bld0[j * 40 + i]; b < NHWorld.Bld0[j * 40 + i + 1]; b++)
            {
                NHWorld.Bld B = NHWorld.Blds[b]; Vector2 q = s - new Vector2(B.p.x, B.p.z); if (q.sqrMagnitude > 90 * 90) continue; int n = NHWorld.BRing[B.r0]; for (int k = 0; k < n; k++) { Vector2 u = NHCity.P(B.v0 + k), w = NHCity.P(B.v0 + (k + 1) % n) - u; float t = Mathf.Clamp01(Vector2.Dot(q - u, w) / Mathf.Max(1e-4f, w.sqrMagnitude)), d = (u + w * t - q).sqrMagnitude; if (d < en) { en = d; y = B.p.y; } }
            }
            return y;
        }
        private float Gen(int i) => Mathf.Clamp(poiEn[i] - .2f, 1.6f, 7.5f);

        private static bool Cikar(NHWorld.Edge e, int n) => !e.one || e.a == n;
        private static bool Girer(NHWorld.Edge e, int n) => !e.one || e.b == n;
        /// <summary>Kavşaktan uzağa giden yön.</summary>
        private static Vector2 Uz(NHWorld.Edge e, int n) { float t = Mathf.Min(14, e.len * .6f); Vector3 v = (e.a == n ? e.At(t, out _) : e.At(e.len - t, out _)) - NHWorld.Nodes[n]; return new Vector2(v.x, v.z).normalized; }
        /// <summary>Kolu en düz devamından izleyip vardığı semti bulur.</summary>
        private static string Varis(NHWorld.Edge e, int n)
        {
            float yol = 0; for (int k = 0; k < 40; k++)
            {
                yol += e.len; int m = e.a == n ? e.b : e.a; if (yol > 1100) { n = m; break; } Vector2 g = -Uz(e, m); NHWorld.Edge en = null; float eb = .3f; foreach (int i in NHWorld.NodeEdges[m]) { NHWorld.Edge q = NHWorld.Edges[i]; if (q == e || !Cikar(q, m) || q.a == q.b) continue; float s = Vector2.Dot(g, Uz(q, m)) - .25f * Mathf.Max(0, q.cls - e.cls); if (s > eb) { eb = s; en = q; } }
                n = m; if (en == null) break; e = en;
            }
            Vector3 p = NHWorld.Nodes[n]; return NHWorld.Sample(NHWorld.Coast, p.x, p.z) < 0 ? "" : NHMapData.Districts[NHWorld.DistrictAt(p.x, p.z)].title;
        }
        private static string Kisa(string s) { s = s.Replace("Caddesi", "Cd.").Replace("Bulvarı", "Blv.").Replace("Sokağı", "Sk.").Replace("Sokak", "Sk.").Replace("Bağlantı Yolu", "").Trim(); if (s.Length > 24) { int k = s.LastIndexOf(' ', 23); s = s.Substring(0, k > 8 ? k : 24); } return s; }

        private void YonKur()
        {
            yonIzgara = new Dictionary<int, List<Yon>>(); Dictionary<int, List<Yon>> yakin = new Dictionary<int, List<Yon>>(); int Hc(Vector3 p, int dx, int dz) => (Mathf.FloorToInt(p.x / 45) + dx) * 73856 + Mathf.FloorToInt(p.z / 45) + dz;
            // Önce büyük yollar: aynı köşeye iki tabela düşerse büyük yolunki kalır.
            for (int sinif = 0; sinif <= 3; sinif++) for (int n = 0; n < NHWorld.Nodes.Length; n++)
            {
                int[] ne = NHWorld.NodeEdges[n]; if (ne.Length < 3) continue; bool buyuk = false; foreach (int i in ne) if (NHWorld.Edges[i].cls <= 2) buyuk = true; if (!buyuk) continue;
                foreach (int i in ne)
                {
                    NHWorld.Edge e = NHWorld.Edges[i]; if (e.cls != sinif || e.round || e.a == e.b || e.len < 38 || !Girer(e, n)) continue; Vector2 g = -Uz(e, n); List<Kol> kol = new List<Kol>();
                    foreach (int j in ne)
                    {
                        NHWorld.Edge q = NHWorld.Edges[j]; if (q == e || q.a == q.b || q.cls > 4 || !Cikar(q, n)) continue; Vector2 u = Uz(q, n); float aci = -Vector2.SignedAngle(g, u); if (Mathf.Abs(aci) > 150) continue; string sm = Varis(q, n), ad = q.round ? "" : Kisa(q.name); if (q.cls == 0 || ad == "") ad = ad == "" ? sm : sm == "" ? ad : sm + " · " + ad; else if (sm != "" && q.cls <= 3) ad += " · " + sm; if (ad != "") kol.Add(new Kol { ad = ad, aci = aci });
                    }
                    if (kol.Count < 2) continue; kol.Sort((x, y) => x.aci.CompareTo(y.aci)); for (int a = kol.Count - 1; a > 0; a--) if (kol[a].ad == kol[a - 1].ad) kol.RemoveAt(a); if (kol.Count < 2) continue; if (kol.Count > 4) kol.RemoveRange(4, kol.Count - 4);
                    float t = Mathf.Min(sinif == 0 ? 60 : 24, e.len * .55f); bool ileri = e.b == n; Vector3 p = e.At(ileri ? e.len - t : t, out Vector3 d); if (!ileri) d = -d; d.y = 0; d.Normalize(); p += new Vector3(d.z, 0, -d.x) * (e.w * .5f + 1.1f); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                    // Yan yola ya da bina duvarına denk gelirse direği dikme.
                    NHWorld.Nearest(p.x, p.z, 12, 0x7F, out float ud, out _); NHWorld.Edge yk = NHWorld.Nearest(p.x, p.z, 12, 0x7F, out ud, out _); if (yk != null && yk != e && ud < yk.w * .5f + .4f) continue;
                    bool var = false; for (int dz = -1; dz <= 1 && !var; dz++) for (int dx = -1; dx <= 1 && !var; dx++) if (yakin.TryGetValue(Hc(p, dx, dz), out List<Yon> l)) foreach (Yon o in l) if ((o.p - p).sqrMagnitude < 40 * 40 && Mathf.Abs(Mathf.DeltaAngle(o.yaw, yaw)) < 45) { var = true; break; } if (var) continue;
                    Yon y = new Yon { p = p, yaw = yaw, oto = e.cls == 0, kol = kol.ToArray() }; yonler.Add(y); int h = Hc(p, 0, 0); if (!yakin.TryGetValue(h, out List<Yon> m)) yakin[h] = m = new List<Yon>(); m.Add(y); int c = NHWorld.ChunkOf(p.z) * 40 + NHWorld.ChunkOf(p.x); if (!yonIzgara.TryGetValue(c, out m)) yonIzgara[c] = m = new List<Yon>(); m.Add(y);
                }
            }
        }

        private float Boyu(string s) { float en = 0; foreach (char ch in s) if (font.GetCharacterInfo(ch, out CharacterInfo q, Boy, FontStyle.Bold)) en += q.advance; return en; }
        private void YonCiz(Yon y)
        {
            float k = y.oto ? 1.6f : 1f, s = .0062f * k, sat = .52f * k, en = 0; foreach (Kol q in y.kol) en = Mathf.Max(en, Boyu(q.ad) * s); float W = en + .95f * k, H = sat * y.kol.Length + .22f * k, alt = y.oto ? 5.6f : 4.7f, sol = -W * .5f; Quaternion don = Quaternion.Euler(0, y.yaw, 0); Vector3 O = y.p + don * new Vector3(-W * .5f + .1f, 0, 0);
            Vector3 P(float x, float yy, float z) => O + don * new Vector3(x, yy, -z); Color32 z0 = y.oto ? new Color32(8, 92, 58, 255) : new Color32(16, 62, 140, 255), ak = new Color32(240, 244, 246, 255), gri = new Color32(120, 126, 132, 255), koyu = new Color32(78, 82, 88, 255); float h = W * .5f, b = .05f * k, U = alt + H;
            { float r = .09f * k, dx = h - .1f + r; Dort(P(dx - r, 0, r), P(dx - r, U, r), P(dx + r, U, r), P(dx + r, 0, r), gri); Dort(P(dx + r, 0, -r), P(dx + r, U, -r), P(dx - r, U, -r), P(dx - r, 0, -r), koyu); Dort(P(dx - r, 0, -r), P(dx - r, U, -r), P(dx - r, U, r), P(dx - r, 0, r), koyu); Dort(P(dx + r, 0, r), P(dx + r, U, r), P(dx + r, U, -r), P(dx + r, 0, -r), koyu); }
            Dort(P(-h, alt, .12f), P(-h, U, .12f), P(h, U, .12f), P(h, alt, .12f), ak); Dort(P(-h + b, alt + b, .13f), P(-h + b, U - b, .13f), P(h - b, U - b, .13f), P(h - b, alt + b, .13f), z0); Dort(P(h, alt, .08f), P(h, U, .08f), P(-h, U, .08f), P(-h, alt, .08f), gri);
            for (int i = 0; i < y.kol.Length; i++)
            {
                float yy = U - .11f * k - sat * (i + .5f), a = Mathf.Clamp(Mathf.Round(y.kol[i].aci / 45) * 45, -90, 90) * Mathf.Deg2Rad, ox = sol + .42f * k; Vector3 A(float x, float v2) => P(ox + (x * Mathf.Cos(a) + v2 * Mathf.Sin(a)) * k, yy + (v2 * Mathf.Cos(a) - x * Mathf.Sin(a)) * k, .145f);
                Dort(A(-.035f, -.17f), A(-.035f, .05f), A(.035f, .05f), A(.035f, -.17f), ak); Dort(A(-.12f, .03f), A(0, .18f), A(.12f, .03f), A(0, .03f), ak);
                float x0 = sol + .74f * k, yb = yy - Boy * .36f * s; foreach (char ch in y.kol[i].ad) { if (!font.GetCharacterInfo(ch, out CharacterInfo q, Boy, FontStyle.Bold)) continue; if (q.glyphWidth > 0) { int n = v.Count; v.Add(P(x0 + q.minX * s, yb + q.minY * s, .145f)); v.Add(P(x0 + q.minX * s, yb + q.maxY * s, .145f)); v.Add(P(x0 + q.maxX * s, yb + q.maxY * s, .145f)); v.Add(P(x0 + q.maxX * s, yb + q.minY * s, .145f)); u.Add(q.uvBottomLeft); u.Add(q.uvTopLeft); u.Add(q.uvTopRight); u.Add(q.uvBottomRight); for (int w = 0; w < 4; w++) c.Add(ak); Yuz(n); } x0 += q.advance * s; }
            }
            YonCizilen++;
        }
    }
}
