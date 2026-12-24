using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Dükkân arsalarını ve şehirdeki boş alanları yeşillendirir. Blok türleri: 8 mahalle parkı, 9 bostan, 10 açık otopark, 11 dükkân bahçesi.</summary>
    public static class NHPeyzaj
    {
        public static string Rapor = "";
        /// <summary>Dünya yüklenirken bir kez çalışır: dükkân arsasını düzler, dik kesilen yamacı yatırır, boş alanlara blok ekler.</summary>
        public static void Kur()
        {
            float[] H = NHWorld.H; int N = (int)Mathf.Round(Mathf.Sqrt(H.Length)); const float St = NHWorld.Step, Hf = NHWorld.Half; List<NHWorld.Dec> l = new List<NHWorld.Dec>(NHWorld.Decors); int bahce = 0;
            foreach (NHVenues.Venue v in NHVenues.All)
            {
                if (v.free) continue; float taban = NHWorld.HeightAt(v.c.x, v.c.y); Quaternion q = Quaternion.Euler(0, -v.yaw, 0); float R = v.half.magnitude + 46; int x0 = Mathf.Max(0, (int)((v.c.x - R + Hf) / St)), x1 = Mathf.Min(N - 1, (int)((v.c.x + R + Hf) / St) + 1), z0 = Mathf.Max(0, (int)((v.c.y - R + Hf) / St)), z1 = Mathf.Min(N - 1, (int)((v.c.y + R + Hf) / St) + 1);
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++)
                {
                    int k = z * N + x; float wx = x * St - Hf, wz = z * St - Hf; if (NHWorld.MajorDist[k] < 5 || NHWorld.Coast[k] < 6) continue; Vector3 p = q * new Vector3(wx - v.c.x, 0, wz - v.c.y); float d = new Vector2(Mathf.Max(0, Mathf.Abs(p.x) - v.half.x), Mathf.Max(0, Mathf.Abs(p.z) - v.half.y)).magnitude;
                    if (d <= .01f) { H[k] = taban; continue; } if (NHChunkData.InBld(wx, wz, 6)) continue; NHWorld.Edge e = NHWorld.Nearest(wx, wz, 16, 31, out float u, out _); if (e != null && u < e.w * .5f + 6) continue; float sinir = .3f + d * .34f; H[k] = Mathf.Clamp(H[k], taban - sinir, taban + sinir);
                }
                if (NHVenues.Kucuk(v.type)) { l.Add(new NHWorld.Dec { kind = 11, c = v.c, h = v.half, yaw = v.yaw, arka = NHVenues.ArkaZ(v) }); Ort(v.c, v.half.x, v.half.y, v.yaw, 2); bahce++; }
            }
            int[] say = new int[3]; foreach (NHBosluk.Alan a in NHBosluk.Oku())
            {
                if (NHPetrol.Icinde(a.c, a.yari)) continue;
                int t = (int)(Mathf.Abs(a.c.x * 3.7f + a.c.y * 9.1f)) % 10, kind = a.egim < 1.1f && t < 2 ? 10 : a.yari > 20 && t < 5 ? 9 : 8; say[kind - 8]++; l.Add(new NHWorld.Dec { kind = kind, c = a.c, h = new Vector2(a.yari, a.yari), yaw = a.yaw }); Ort(a.c, a.yari, a.yari, a.yaw, (byte)(kind == 10 ? 9 : 2));
            }
            NHWorld.Decors = l.ToArray(); Rapor = NHBosluk.Rapor + "; bahçe " + bahce + ", park " + say[0] + ", bostan " + say[1] + ", otopark " + say[2];
        }
        /// <summary>Küçük dükkânın arka bahçesi mi? Oraya kaldırım taşı serilmez.</summary>
        public static bool Bahcede(float x, float z)
        {
            foreach (NHVenues.Venue v in NHVenues.All) { float dx = x - v.c.x, dz = z - v.c.y; if (dx * dx + dz * dz > 2700 || v.free || !NHVenues.Kucuk(v.type)) continue; Vector3 l = Quaternion.Euler(0, -v.yaw, 0) * new Vector3(dx, 0, dz); if (Mathf.Abs(l.x) < v.half.x && l.z > -v.half.y + 2 && l.z < v.half.y) return true; } return false;
        }
        /// <summary>Alanın zemin örtüsünü çime çevirir; çim ve toprak dokusu buna göre çizilir.</summary>
        private static void Ort(Vector2 c, float hx, float hz, float yaw, byte tur)
        {
            Quaternion q = Quaternion.Euler(0, -yaw, 0); float R = Mathf.Sqrt(hx * hx + hz * hz) + 5; for (float z = -R; z <= R; z += 5) for (float x = -R; x <= R; x += 5) { Vector3 l = q * new Vector3(x, 0, z); if (Mathf.Abs(l.x) > hx + 2 || Mathf.Abs(l.z) > hz + 2) continue; int i = Mathf.Clamp((int)((c.y + z + 5000) / 5f), 0, 1999) * 2000 + Mathf.Clamp((int)((c.x + x + 5000) / 5f), 0, 1999); if (NHWorld.Cover[i] != 4) NHWorld.Cover[i] = tur; }
        }
        /// <summary>Bloktaki gerçek modeller (bank, masa, lamba). Yakındayken kurulur.</summary>
        public static void Esya(NHWorld.Dec d, int no, List<NHMob> l)
        {
            Matrix4x4 m = NHChunkData.DecorMatrix(d); NHRng r = NHRng.At(no, 3, 911); void M(string ad, float x, float z, float yaw, float s = 1, bool c = true) { Vector3 p = m.MultiplyPoint3x4(new Vector3(x, 0, z)); if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < 1) return; p.y = NHWorld.HeightAt(p.x, p.z) + .05f; l.Add(new NHMob { ad = ad, p = p, yaw = yaw + d.yaw, s = s, carp = c }); }
            float h = d.h.x; if (d.kind == 8)
            {
                float o = h > 20 ? 7.4f : 5.2f; for (int k = 0; k < 4; k++) { float a = (45 + k * 90) * Mathf.Deg2Rad; M("painted_wooden_bench", Mathf.Sin(a) * o, Mathf.Cos(a) * o, 225 + k * 90); } for (int k = 0; k < 4; k++) { float a = k * 90 * Mathf.Deg2Rad, t = h * .62f; M("painted_wooden_bench", Mathf.Sin(a) * t + Mathf.Cos(a) * 2.2f, Mathf.Cos(a) * t - Mathf.Sin(a) * 2.2f, k * 90 - 90); M("metal_trash_can", Mathf.Sin(a) * (t + 1.8f) + Mathf.Cos(a) * 2.2f, Mathf.Cos(a) * (t + 1.8f) - Mathf.Sin(a) * 2.2f, 0); }
                if (h > 20) { M("outdoor_table_chair_set_01", h * .5f, h * .5f, 20); M("outdoor_table_chair_set_01", h * .36f, h * .62f, 75); M("painted_wooden_bench", -h * .5f, h * .5f, 0); }
            }
            else if (d.kind == 9) { M("painted_wooden_bench", -h * .55f, h * .84f, 180); M("wooden_ladder_02", h * .62f, h * .5f, 30, 1, false); M("wicker_basket_02", h * .3f, -2, 40, 1, false); M("wicker_basket_02", -h * .2f, 3, 10, 1, false); M("tool_cart", h * .5f, h * .42f, 80); }
            else if (d.kind == 11) { M("outdoor_table_chair_set_01", -9, 9, 15); M("outdoor_table_chair_set_01", -13, 15, 70); M("painted_wooden_bench", 4, 21, 180); M("painted_wooden_bench", -4, 21, 180); M("painted_wooden_bench", 19, -20, 90); M("painted_wooden_bench", -19, -20, -90); M("metal_trash_can", 19, -23, 0); M("metal_trash_can", 7, 21, 0); M("tombili", -17, 18, 200, 1, false); }
        }
    }
    /// <summary>Peyzaj eşyalarını oyuncunun yakınında açar, uzaklaşınca kapatır.</summary>
    public class NHPeyzajEsya : MonoBehaviour
    {
        private class Blok { public GameObject g; public List<NHMob> l; public int n; } private readonly Dictionary<int, Blok> acik = new Dictionary<int, Blok>(); private float t; private readonly List<int> sil = new List<int>();
        public static void Kur(Transform ust) => new GameObject("Peyzaj").AddComponent<NHPeyzajEsya>().transform.SetParent(ust, false);
        private void Update()
        {
            Camera c = Camera.main; if (c == null || !NHWorld.Ready) return; Vector2 p = new Vector2(c.transform.position.x, c.transform.position.z); foreach (Blok b in acik.Values) if (b.n < b.l.Count) { NHMob.Koy(b.l[b.n++], b.g.transform); break; } if ((t -= Time.deltaTime) > 0) return; t = .5f;
            for (int i = 0; i < NHWorld.Decors.Length; i++) { NHWorld.Dec d = NHWorld.Decors[i]; if (d.kind < 8 || acik.ContainsKey(i)) continue; if ((d.c - p).sqrMagnitude > 105 * 105) continue; Blok b = new Blok { g = new GameObject("Blok_" + i), l = new List<NHMob>() }; b.g.transform.SetParent(transform, false); NHPeyzaj.Esya(d, i, b.l); acik[i] = b; }
            sil.Clear(); foreach (KeyValuePair<int, Blok> k in acik) if ((NHWorld.Decors[k.Key].c - p).sqrMagnitude > 135 * 135) sil.Add(k.Key); foreach (int i in sil) { Destroy(acik[i].g); acik.Remove(i); }
        }
    }
    public partial class NHChunkData
    {
        private void Peyzaj(NHWorld.Dec d, int no)
        {
            Matrix4x4 M = DecorMatrix(d); NHRng r = NHRng.At(no, 1, 733); float h = d.h.x; Vector3 G(float x, float z, float y = .07f) { Vector3 p = M.MultiplyPoint3x4(new Vector3(x, 0, z)); return NHWorld.Ground(p.x, p.z, y); }
            bool Uygun(float x, float z, float pay = 1.5f) { Vector3 p = G(x, z); return NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) > pay && !InBld(p.x, p.z, pay); }
            void Yol(float x0, float z0, float x1, float z1, float en, NHMat m = NHMat.Pave) { Vector2 a = new Vector2(x0, z0), b = new Vector2(x1, z1), y = (b - a).normalized, n = new Vector2(y.y, -y.x) * en * .5f; float L = (b - a).magnitude; int K = Mathf.Max(1, Mathf.CeilToInt(L / 2.5f)); for (int i = 0; i < K; i++) { Vector2 p = Vector2.Lerp(a, b, i / (float)K), q = Vector2.Lerp(a, b, (i + 1f) / K); if (!Uygun((p.x + q.x) * .5f, (p.y + q.y) * .5f, .4f)) continue; props.Quad(m, G(p.x - n.x, p.y - n.y), G(q.x - n.x, q.y - n.y), G(q.x + n.x, q.y + n.y), G(p.x + n.x, p.y + n.y), m == NHMat.Street ? new Vector2(.36f, .3f) : new Vector2(0, i * 2.5f / 4), m == NHMat.Street ? new Vector2(.36f, .3f) : new Vector2(en / 4, (i + 1) * 2.5f / 4)); } }
            void Daire(float cx, float cz, float R) { const int S = 28; for (int i = 0; i < S; i++) { float a = i * Mathf.PI * 2 / S, b = (i + 1) * Mathf.PI * 2 / S; for (int k = 0; k < 3; k++) { float r0 = R * k / 3, r1 = R * (k + 1) / 3; props.Quad(NHMat.Pave, G(cx + Mathf.Sin(a) * r0, cz + Mathf.Cos(a) * r0, .09f), G(cx + Mathf.Sin(a) * r1, cz + Mathf.Cos(a) * r1, .09f), G(cx + Mathf.Sin(b) * r1, cz + Mathf.Cos(b) * r1, .09f), G(cx + Mathf.Sin(b) * r0, cz + Mathf.Cos(b) * r0, .09f), new Vector2(a * R / 4, r0 / 4), new Vector2(b * R / 4, r1 / 4)); } } }
            void Agac(float x, float z, float boy) { if (Uygun(x, z, 2)) Tree(G(x, z, 0), boy, ref r); }
            void Cit(float x0, float z0, float x1, float z1) { float L = new Vector2(x1 - x0, z1 - z0).magnitude; int K = Mathf.CeilToInt(L / 1.1f); for (int i = 0; i <= K; i++) { float t = i / (float)K, x = Mathf.Lerp(x0, x1, t), z = Mathf.Lerp(z0, z1, t); if (Uygun(x, z, 1)) NHAgac.Cali(props, G(x, z, -.1f), .72f, r.Range(1f, 1.2f), 20); } }
            void Isik(float x, float z)
            {
                if (!Uygun(x, z)) return; Vector3 p = G(x, z, 0); props.Set(p, 0); props.Lathe(NHMat.PaintMatte, Vector3.zero, new[] { new Vector2(.17f, 0), new Vector2(.16f, .3f), new Vector2(.08f, .42f), new Vector2(.055f, 3.3f), new Vector2(.12f, 3.36f), new Vector2(.13f, 3.42f) }, 10, NHCol.Black); props.Lathe(NHMat.Lamp, new Vector3(0, 3.42f, 0), new[] { new Vector2(.12f, 0), new Vector2(.21f, .2f), new Vector2(.19f, .42f), new Vector2(.02f, .5f) }, 12, NHCol.WarmWhite); props.Lathe(NHMat.PaintMatte, new Vector3(0, 3.86f, 0), new[] { new Vector2(.25f, 0), new Vector2(.12f, .12f), new Vector2(.01f, .2f) }, 12, NHCol.Black);
                col.Box(props.M, new Vector3(0, 1.7f, 0), new Vector3(.22f, 3.4f, .22f)); props.Reset(); lights.Add(new L { p = p + Vector3.up * 3.4f, c = new Color(1f, .8f, .55f), r = 11, i = 3.2f });
            }
            void Tarh(float x, float z, float R)
            {
                if (!Uygun(x, z)) return; props.Set(G(x, z, 0), 0); props.Lathe(NHMat.Concrete, Vector3.zero, new[] { new Vector2(R, -.3f), new Vector2(R, .34f), new Vector2(R - .06f, .38f), new Vector2(R - .22f, .38f), new Vector2(R - .24f, .28f) }, 24, NHCol.LightGrey); props.Lathe(NHMat.Solid, new Vector3(0, .26f, 0), new[] { new Vector2(R - .2f, 0), new Vector2(R * .5f, .09f), new Vector2(.01f, .12f) }, 20, NHCol.Trunk); col.Box(props.M, new Vector3(0, .1f, 0), new Vector3(R * 1.6f, .6f, R * 1.6f)); props.Reset();
                int K = Mathf.RoundToInt(R * R * 5); for (int i = 0; i < K; i++) { float a = i * 2.39996f, q = Mathf.Sqrt((i + .5f) / K) * (R - .35f); Vector3 p = G(x + Mathf.Sin(a) * q, z + Mathf.Cos(a) * q, .26f); float b = r.Range(.32f, .55f); NHAgac.Cali(props, p, .27f, b, 7); NHCol ck = new[] { NHCol.Red, NHCol.Yellow, NHCol.White, NHCol.Magenta }[(no + i % 2) % 4]; for (int m = 0; m < 3; m++) props.Ellipsoid(NHMat.Solid, p + new Vector3(r.Range(-.18f, .18f), b + r.Range(-.08f, .06f), r.Range(-.18f, .18f)), new Vector3(.055f, .035f, .055f), 7, 4, ck); }
            }
            void Araba(float x, float z, float yaw)
            {
                if (!Uygun(x, z, 2.4f)) return; Vector3 p = G(x, z, .05f), f = Quaternion.Euler(0, d.yaw + yaw, 0) * Vector3.forward, e = NHWorld.Ground(p.x + f.x, p.z + f.z) - NHWorld.Ground(p.x - f.x, p.z - f.z); Matrix4x4 mt = Matrix4x4.TRS(p, Quaternion.LookRotation(e.normalized, Vector3.up), Vector3.one); int ct = NHModels.Tur(r.Int(0, 20)); NHCol cp = NHModels.RandomPaint(ref r); int key = C * 1000 + parkNo++; if (NHPark.Alindi(key)) return;
                int[] once = new int[props.subs.Length]; for (int m = 0; m < once.Length; m++) once[m] = props.subs[m] == null ? 0 : props.subs[m].i.Count; props.Set(mt); NHModels.Car(props, ct, cp, false, true); props.Reset(); NHPark a = new NHPark { p = mt.GetColumn(3), q = mt.rotation, type = ct, paint = cp, key = key }; for (int m = 0; m < once.Length; m++) if (props.subs[m] != null && props.subs[m].i.Count > once[m]) a.parca.Add(new Vector3Int(m, once[m], props.subs[m].i.Count - once[m])); parks.Add(a);
            }
            if (d.kind == 8)
            {
                float o = h > 20 ? 6.6f : 4.4f; Daire(0, 0, o); foreach (int s in new[] { -1, 1 }) { Yol(0, s * o * .97f, 0, s * h, 3); Yol(s * o * .97f, 0, s * h, 0, 3); foreach (int q in new[] { -1, 1 }) { Cit(s * 2.4f, q * (h - .8f), s * (h - .8f), q * (h - .8f)); Cit(q * (h - .8f), s * 2.4f, q * (h - .8f), s * (h - .8f)); Isik(s * 2.1f, q * h * .82f); Isik(s * (o + .6f) * .72f, q * (o + .6f) * .72f); Tarh(s * h * .34f, q * h * .34f, h > 20 ? 1.9f : 1.3f); int K = h > 20 ? 6 : 3; for (int k = 0; k < K; k++) Agac(s * r.Range(h * .24f, h * .86f), q * r.Range(h * .5f, h * .88f), r.Range(5.5f, 9.5f)); } }
                props.Set(G(0, 0, .06f), d.yaw); if (no % 3 == 0)
                {   // Süs havuzu
                    float R = o * .42f; props.Lathe(NHMat.Concrete, Vector3.zero, new[] { new Vector2(R, -.4f), new Vector2(R, .5f), new Vector2(R - .08f, .56f), new Vector2(R - .32f, .56f), new Vector2(R - .36f, .3f) }, 32, NHCol.LightGrey); props.Lathe(NHMat.Paint, new Vector3(0, .42f, 0), new[] { new Vector2(R - .34f, 0), new Vector2(.01f, .005f) }, 32, NHCol.Denim); props.Lathe(NHMat.Concrete, new Vector3(0, .3f, 0), new[] { new Vector2(.34f, 0), new Vector2(.2f, .3f), new Vector2(.16f, .8f), new Vector2(R * .42f, 1.05f), new Vector2(R * .44f, 1.12f), new Vector2(R * .4f, 1.12f), new Vector2(.12f, 1), new Vector2(.09f, 1.5f), new Vector2(.01f, 1.62f) }, 24, NHCol.LightGrey); col.Box(props.M, new Vector3(0, .3f, 0), new Vector3(R * 1.5f, 1, R * 1.5f)); col.Box(props.M * Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0)), new Vector3(0, .3f, 0), new Vector3(R * 1.5f, 1, R * 1.5f));
                }
                else
                {   // Kameriye
                    float R = o * .5f; for (int k = 0; k < 6; k++) { float a = k * Mathf.PI / 3; Vector3 t = new Vector3(Mathf.Sin(a) * R, 0, Mathf.Cos(a) * R), u = new Vector3(Mathf.Sin(a + Mathf.PI / 3) * R, 0, Mathf.Cos(a + Mathf.PI / 3) * R); props.Beam(NHMat.Solid, t - Vector3.up * .3f, t + Vector3.up * 2.6f, .16f, NHCol.WoodDark); props.Beam(NHMat.Solid, t + Vector3.up * 2.55f, u + Vector3.up * 2.55f, .16f, NHCol.WoodDark); col.Box(props.M, t + Vector3.up * 1.3f, new Vector3(.18f, 2.6f, .18f)); if (k != 0 && k != 3) { props.Beam(NHMat.Solid, t + Vector3.up * .9f, u + Vector3.up * .9f, .08f, NHCol.WoodDark); props.Beam(NHMat.Solid, t * .9f + Vector3.up * .45f, u * .9f + Vector3.up * .45f, .3f, NHCol.Wood); for (int b = 1; b < 6; b++) { Vector3 w = Vector3.Lerp(t, u, b / 6f); props.Beam(NHMat.Solid, w + Vector3.up * .1f, w + Vector3.up * .9f, .04f, NHCol.WoodDark); } } } props.Lathe(NHMat.Solid, new Vector3(0, 2.62f, 0), new[] { new Vector2(R * 1.02f, -.04f), new Vector2(R * 1.24f, -.06f), new Vector2(R * 1.24f, .02f), new Vector2(R * .7f, .62f), new Vector2(R * .28f, 1.02f), new Vector2(.05f, 1.3f), new Vector2(.01f, 1.6f) }, 6, NHCol.Rust);
                    props.Cylinder(NHMat.Lamp, new Vector3(0, 2.2f, 0), .1f, .1f, .16f, 10, NHCol.WarmWhite); lights.Add(new L { p = G(0, 0, 2.1f), c = new Color(1f, .78f, .5f), r = 8, i = 2.4f });
                }
                props.Reset();
            }
            else if (d.kind == 9)
            {
                Yol(0, -h, 0, h * .8f, 1.8f, NHMat.Concrete); Yol(-h * .85f, h * .62f, h * .85f, h * .62f, 1.8f, NHMat.Concrete); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 7; k++)
                {
                    float z = -h * .86f + k * h * .2f, uz = h * .74f; for (float x = 1.9f; x < 1.9f + uz; x += 2.4f) { if (!Uygun(s * x, z)) continue; Vector3 p = G(s * (x + 1.2f), z, .02f), q0 = G(s * x, z, .02f), q1 = G(s * (x + 2.4f), z, .02f); props.Set(Matrix4x4.TRS(p, Quaternion.LookRotation((q1 - q0).normalized, Vector3.up), Vector3.one)); props.Ellipsoid(NHMat.Solid, Vector3.zero, new Vector3(.6f, .22f, 2.1f), 10, 6, NHCol.Trunk); props.Reset(); } int c = (k + (s > 0 ? 3 : 0) + no) % 4; float ara = c == 0 ? .55f : c == 1 ? .8f : .65f; for (float x = 2.2f; x < 1.6f + uz; x += ara) if (Uygun(s * x, z)) { Vector3 p = G(s * x, z, .12f); if (c == 0) { props.Ellipsoid(NHMat.Solid, p + Vector3.up * .06f, new Vector3(.19f, .15f, .19f), 9, 6, NHCol.Leaf1); props.Ellipsoid(NHMat.Solid, p + Vector3.up * .1f, new Vector3(.12f, .13f, .12f), 8, 5, NHCol.Leaf3); } else NHAgac.Cali(props, p, c == 1 ? .3f : .26f, c == 1 ? r.Range(1f, 1.4f) : r.Range(.3f, .5f), c == 1 ? 16 : 8); if (c == 1) { props.Beam(NHMat.Solid, p, p + Vector3.up * 1.5f, .035f, NHCol.Wood); for (int m = 0; m < 3; m++) props.Ellipsoid(NHMat.Solid, p + new Vector3(r.Range(-.22f, .22f), r.Range(.4f, 1f), r.Range(-.22f, .22f)), Vector3.one * .05f, 7, 5, NHCol.Red); } }
                }
                for (int e = 0; e < 4; e++) { Quaternion y = Quaternion.Euler(0, e * 90, 0); for (float t = -h; t < h - .1f; t += 2.5f) { Vector3 a = y * new Vector3(t, 0, -h), b = y * new Vector3(t + 2.5f, 0, -h); if (e == 0 && Mathf.Abs(t + 1.25f) < 1.6f || !Uygun(a.x, a.z, 1) || !Uygun(b.x, b.z, 1)) continue; Vector3 p = G(a.x, a.z, 0), q = G(b.x, b.z, 0); props.Beam(NHMat.Solid, p - Vector3.up * .3f, p + Vector3.up * 1.15f, .1f, NHCol.WoodDark); foreach (float v in new[] { .45f, .95f }) props.Beam(NHMat.Solid, p + Vector3.up * v, q + Vector3.up * v, .07f, NHCol.Wood); } }
                if (Uygun(h * .55f, h * .82f, 4))
                {
                    props.Set(G(h * .55f, h * .82f, 0), d.yaw + 180); for (int k = 0; k < 14; k++) foreach (int s in new[] { -1, 1 }) props.Box(NHMat.Solid, new Vector3(-1.95f + k * .3f, 1.05f, s * 1.3f), new Vector3(.27f, 2.5f, .05f), k % 3 == 0 ? NHCol.WoodDark : NHCol.Wood); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 9; k++) props.Box(NHMat.Solid, new Vector3(s * 2.1f, 1.05f, -1.2f + k * .3f), new Vector3(.05f, 2.5f, .27f), k % 2 == 0 ? NHCol.WoodDark : NHCol.Wood); props.Box(NHMat.Solid, new Vector3(.6f, .95f, 1.34f), new Vector3(.95f, 1.95f, .06f), NHCol.Denim); props.Box(NHMat.PaintMatte, new Vector3(.24f, 1, 1.39f), new Vector3(.05f, .14f, .05f), NHCol.Grey); props.Box(NHMat.FacadeGlass, new Vector3(-1, 1.35f, 1.34f), new Vector3(.8f, .7f, .06f), NHCol.White);
                    Vector3 a = new Vector3(-2.4f, 2.2f, 1.75f), b = new Vector3(2.4f, 2.2f, 1.75f), c = new Vector3(2.4f, 3.05f, 0), e = new Vector3(-2.4f, 3.05f, 0); foreach (int s in new[] { -1, 1 }) { for (int k = 0; k < 7; k++) { float t = (k + .5f) / 7; props.Beam(NHMat.Solid, new Vector3(-2.4f, 2.2f + .85f * t, s * 1.75f * (1 - t)), new Vector3(2.4f, 2.2f + .85f * t, s * 1.75f * (1 - t)), .27f, k % 2 == 0 ? NHCol.Rust : NHCol.WoodDark); } } col.Box(props.M, new Vector3(0, 1.2f, 0), new Vector3(4.2f, 2.6f, 2.6f)); props.Cylinder(NHMat.Paint, new Vector3(2.8f, -.1f, .6f), .42f, .42f, 1.05f, 18, NHCol.Denim); props.Reset(); Isik(h * .3f, h * .72f);
                }
                Isik(-h * .5f, h * .7f); for (int k = 0; k < 5; k++) Agac(-h * .85f + k * h * .3f, h * .9f, r.Range(3.6f, 5.2f));
            }
            else if (d.kind == 10)
            {
                for (float z = -h; z < h; z += 5) Yol(-h, z + 2.5f, h, z + 2.5f, 5, NHMat.Street); int K = Mathf.FloorToInt(h * 2 / 2.8f) - 1; float x0 = -(K - 1) * 1.4f; foreach (int s in new[] { -1, 1 }) { for (int k = 0; k <= K; k++) { float x = x0 - 1.4f + k * 2.8f; if (Uygun(x, s * (h - 3))) props.Quad(NHMat.Solid, G(x - .06f, s * (h - 5.4f), .1f), G(x - .06f, s * (h - .4f), .1f), G(x + .06f, s * (h - .4f), .1f), G(x + .06f, s * (h - 5.4f), .1f), NHCol.White); } for (int k = 0; k < K; k++) if (r.Chance(.62f)) Araba(x0 + k * 2.8f, s * (h - 2.9f), s > 0 ? 0 : 180); Cit(-h, s * (h + .5f), h, s * (h + .5f)); Isik(s * h * .5f, h - .3f); Isik(s * h * .5f, -h + .3f); Agac(s * (h + 1), h + 1, 7); Agac(s * (h + 1), -h - 1, 6); }
            }
            else
            {   // Dükkân bahçesi: bina önde (z eksi), arkada yeşil alan, yanda araç yeri
                Yol(0, d.arka + .5f, 0, 24, 2.6f); Yol(-24, 12, 24, 12, 2.4f); Daire(0, 24, 5.5f); Yol(30, -36, 30, 20, 6, NHMat.Street); for (int k = 0; k < 7; k++) { float z = -18 + k * 2.9f; Yol(22, z, 27, z, 2.9f, NHMat.Street); if (r.Chance(.7f)) Araba(24.2f, z, 90); }
                foreach (int s in new[] { -1, 1 }) { Cit(s * 34.6f, -30, s * 34.6f, 34); Cit(s * 3, 34.6f, s * 34, 34.6f); if (d.arka < 1) Tarh(s * 6.5f, 7.5f, 1.8f); Tarh(s * 6.5f, 17, 1.8f); Isik(s * 2.2f, d.arka + 2); Isik(s * 2.2f, 15); Isik(s * 21, -33); for (int k = 0; k < 6; k++) Agac(s * r.Range(11, 31), r.Range(16, 32), r.Range(6, 10)); } for (int k = 0; k < 5; k++) Agac(-r.Range(23, 32), -28 + k * 8, r.Range(6, 9)); if (Uygun(0, 24)) Tree(G(0, 24, 0), 11, ref r);
            }
        }
    }
}
