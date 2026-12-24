using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Akaryakıt istasyonları: gerçek benzinliklerin yakınındaki boş yol kenarlarına kurulur. Sundurma, dört pompa adası, market (içine girilir), fiyat direği, yıkama tüneli, hava-su.</summary>
    public static class NHPetrol
    {
        public class Yer { public Vector2 c; public float yaw, y, on; public string ad; public bool mekan; }   // ön yüz yerel -z, on: yol kenarına uzaklık
        public static readonly List<Yer> Yerler = new List<Yer>(); private const float HX = 17, HZ = 14;
        private static readonly string[] Ad = { "Rota Akaryakıt", "Martı Petrol", "Volta İstasyon", "Yakamoz Petrol", "Kıvılcım Akaryakıt", "Poyraz Petrol", "Anadolu Yakası Akaryakıt", "Son Damla Petrol" };
        private static readonly NHCol[] Renk = { NHCol.Cyan, NHCol.Magenta, NHCol.Amber, NHCol.Teal, NHCol.Orange, NHCol.Blue, NHCol.Lime, NHCol.Violet };

        /// <summary>Yükleme sırasında, arsalar düzlenince çağrılır: yer seçer, zemini düzler, arsayı ayırır.</summary>
        public static void Bul()
        {
            Yerler.Clear(); int mk = 0; foreach (NHVenues.Venue v in NHVenues.All) if (v.type == NHVenueType.Petrol) { Yerler.Add(new Yer { c = v.c, yaw = v.yaw, ad = v.name, mekan = true }); mk++; } List<Vector2> ist = new List<Vector2>(); foreach (NHWorld.Poi p in NHWorld.Pois) if (p.type == 9) ist.Add(p.p); ist.Sort((a, b) => (a - new Vector2(-2300, -600)).sqrMagnitude.CompareTo((b - new Vector2(-2300, -600)).sqrMagnitude));
            foreach (Vector2 h in ist)
            {
                if (Yerler.Count - mk >= Ad.Length) break; if (Yerler.Exists(q => (q.c - h).sqrMagnitude < 900 * 900)) continue; float en = 340; Yer s = null;
                for (int i = 0; i < NHWorld.Edges.Length; i++)
                {
                    NHWorld.Edge e = NHWorld.Edges[i]; if (e.cls < 1 || e.cls > 4 || e.bridge || e.len < 40) continue; Vector3 o = e.At(e.len * .5f, out _); if (new Vector2(o.x - h.x, o.z - h.y).magnitude > 340 + e.len * .5f) continue;
                    for (float t = 22; t < e.len - 22; t += 11)
                    {
                        Vector3 w = e.At(t, out Vector3 d); float uz = new Vector2(w.x - h.x, w.z - h.y).magnitude; if (uz >= en) continue; d.y = 0; d.Normalize(); Vector3 n = new Vector3(d.z, 0, -d.x);
                        for (int k = -1; k <= 1; k += 2) { float git = e.w * .5f + 21; Vector3 c = w + n * (k * git); float yaw = Mathf.Atan2(n.x * k, n.z * k) * Mathf.Rad2Deg; if (Mathf.Abs(NHWorld.HeightAt(c.x, c.z) - w.y) > 1 || !Uygun(c, yaw)) continue; en = uz; s = new Yer { c = new Vector2(c.x, c.z), yaw = yaw, on = git - e.w * .5f, y = Mathf.Max(NHWorld.HeightAt(c.x, c.z), w.y - .1f) + .1f }; break; }
                    }
                }
                if (s == null) continue; s.ad = Ad[Yerler.Count - mk]; Yerler.Add(s); NHWorld.Reserves.Add(new NHWorld.Reserve { name = "PETROL_" + (Yerler.Count - 1), c = s.c, h = new Vector2(HX, HZ), height = 6, yaw = s.yaw, y = s.y }); Duzle(s);
            }
            Debug.Log("NEON HORIZON: akaryakıt istasyonu " + Yerler.Count);
        }
        private static bool Uygun(Vector3 c, float yaw)
        {
            if (!NHBosluk.Bos(c.x, c.z, 14, yaw, 2.2f, out _)) return false; Vector3 r = Quaternion.Euler(0, yaw, 0) * new Vector3(1, 0, 0); foreach (int s in new[] { -1, 1 }) { Vector3 q = c + r * (s * HX); if (NHChunkData.InBld(q.x, q.z, 3)) return false; NHWorld.Edge e = NHWorld.Nearest(q.x, q.z, 30, 0x7F, out float u, out _); if (e != null && u < e.w * .5f + 2.5f) return false; }
            int n = 0; foreach (Vector2 t in NHWorld.Trees) if ((t - new Vector2(c.x, c.z)).sqrMagnitude < 17 * 17 && ++n > 0) return false; foreach (NHWorld.Dec d in NHWorld.Decors) if ((d.c - new Vector2(c.x, c.z)).magnitude < 14 + Mathf.Max(d.h.x, d.h.y)) return false; return true;
        }
        public static bool Icinde(Vector2 p, float yari) { foreach (Yer y in Yerler) if (!y.mekan && (y.c - p).magnitude < 20 + yari) return true; return false; }
        /// <summary>Haritada hazır arsası olan mekân (Petrol Ofisi) aynı yapıyı kendi arsasında kurar.</summary>
        public static void MekanKur(NHMeshBuilder e, NHCollision k, Matrix4x4 K, string tabela) { m = e; c = k; Matrix4x4 o = e.M; e.Set(K); Bina(new Yer { mekan = true, ad = tabela }, NHCol.Red, K, null, tabela); e.Set(o); }
        private static void Duzle(Yer s) => NHWorld.Duzle(s.c, new Vector2(HX, HZ), s.yaw, s.y - .22f);
        public static IEnumerable<NHOda.Kapi> Kapilar() { for (int i = 0; i < Yerler.Count; i++) { Yer s = Yerler[i]; Vector3 k = Quaternion.Euler(0, s.yaw, 0) * new Vector3(-4, 0, 5.1f); yield return new NHOda.Kapi { tur = NHOda.Tur.Dukkan, esya = 'B', no = 9000 + i, ad = s.ad, p = s.c + new Vector2(k.x, k.z), yaw = s.yaw + 180 }; } }

        // ------------------------------------------------------------ YAPI
        private static NHMeshBuilder m; private static NHCollision c; private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static void T(NHMat a, float x, float y, float z, float w, float h, float d, float t, bool carp = false) { m.TexBox(a, V(x, y, z), V(w, h, d), t, true); if (carp) c.Box(m.M, V(x, y, z), V(w, h, d)); }
        private static void B(NHMat a, float x, float y, float z, float w, float h, float d, NHCol k, bool carp = false) { m.Box(a, V(x, y, z), V(w, h, d), k, true); if (carp) c.Box(m.M, V(x, y, z), V(w, h, d)); }
        public static void Kur(System.Func<string, NHLandmarks.Part> P) { for (int i = 0; i < Yerler.Count; i++) { Yer s = Yerler[i]; if (s.mekan) continue; NHLandmarks.Part p = P("Petrol_" + i); m = p.m; c = p.c; Matrix4x4 K = Matrix4x4.TRS(new Vector3(s.c.x, s.y, s.c.y), Quaternion.Euler(0, s.yaw, 0), Vector3.one); m.Set(K); Bina(s, Renk[i % Renk.Length], K, p, "AKARYAKIT"); m.Reset(); } }
        /// <summary>Pompalar: yerel x, z. Araba her iki yanına yanaşır.</summary>
        private static readonly Vector2[] Ada = { new Vector2(-7.5f, -4.4f), new Vector2(-7.5f, .2f), new Vector2(3.5f, -4.4f), new Vector2(3.5f, .2f) };
        private static void Bina(Yer s, NHCol r, Matrix4x4 K, NHLandmarks.Part p, string tb)
        {
            // Zemin, giriş-çıkış rampaları, yer çizgileri
            T(NHMat.Concrete, 0, -.75f, 0, HX * 2, 1.5f, HZ * 2, 5, true); float L = s.on - HZ + .8f; if (!s.mekan) foreach (int q in new[] { -1, 1 }) { Vector3 yol = K.MultiplyPoint3x4(V(q * 10.5f, 0, -HZ - L)); float dy = NHWorld.HeightAt(yol.x, yol.z) + .05f - s.y; float eg = Mathf.Atan2(-dy, L) * Mathf.Rad2Deg; Matrix4x4 k = m.M; m.Set(K * Matrix4x4.TRS(V(q * 10.5f, dy * .5f, -HZ - L * .5f), Quaternion.Euler(-eg, 0, 0), Vector3.one)); m.TexBox(NHMat.Concrete, V(0, -.15f, 0), V(9, .3f, Mathf.Sqrt(L * L + dy * dy) + .3f), 5, true); c.Box(m.M, V(0, -.15f, 0), V(9, .3f, Mathf.Sqrt(L * L + dy * dy) + .3f)); m.Set(k); }
            for (int i = 0; i < 12; i++) B(NHMat.PaintMatte, -HX + .4f, .012f, -HZ + 1.4f + i * 2.3f, .12f, .01f, 1.3f, NHCol.Cream); foreach (int q in new[] { -1, 1 }) { B(NHMat.PaintMatte, q * 10.5f, .012f, -11.6f, .16f, .01f, 2.4f, NHCol.Yellow); for (int i = 0; i < 2; i++) { m.Beam(NHMat.PaintMatte, V(q * 10.5f, .014f, -11.6f - q * 1.3f), V(q * 10.5f + (i * 2 - 1) * .55f, .014f, -11.6f - q * .6f), .1f, NHCol.Yellow); } }
            // Sundurma: ince uçlu tabla, ışıklı kenar, alttan aydınlatma
            const float H = 5.4f; T(NHMat.IcMermerBeyaz, -2, H + .35f, -2.1f, 21, .1f, 11.4f, 4); B(NHMat.Paint, -2, H + .02f, -2.1f, 20.8f, .56f, 11.2f, NHCol.White, true); B(NHMat.Paint, -2, H + .02f, -2.1f, 21.1f, .22f, 11.5f, NHCol.DarkGrey); foreach (float q in new[] { H + .17f, H - .13f }) B(NHMat.Neon, -2, q, -2.1f, 21.16f, .05f, 11.56f, r);
            for (int i = 0; i < 6; i++) for (int k = 0; k < 3; k++) { B(NHMat.PaintChrome, -10.4f + i * 3.36f, H - .27f, -5.6f + k * 3.5f, 1.3f, .04f, .7f, NHCol.Chrome); B(NHMat.Lamp, -10.4f + i * 3.36f, H - .295f, -5.6f + k * 3.5f, 1.15f, .02f, .55f, NHCol.ColdWhite); }
            // Pompa adaları
            for (int i = 0; i < Ada.Length; i++) { Vector2 a = Ada[i]; m.Set(K * Matrix4x4.TRS(V(a.x, 0, a.y), Quaternion.identity, Vector3.one)); T(NHMat.IcMermerGri, 0, .09f, 0, 4.4f, .18f, 1.3f, 2, true); B(NHMat.PaintMatte, 0, .185f, 0, 4.42f, .02f, 1.32f, NHCol.Yellow); foreach (int q in new[] { -1, 1 }) { m.Lathe(NHMat.PaintChrome, V(q * 2.45f, 0, 0), new[] { new Vector2(.09f, 0), new Vector2(.09f, .85f), new Vector2(.05f, .92f), new Vector2(0, .93f) }, 12, NHCol.Chrome); B(NHMat.PaintMatte, q * 2.45f, .62f, 0, .19f, .1f, .19f, NHCol.Red); }
                m.Cylinder(NHMat.PaintMatte, V(-1.4f, .18f, 0), .17f, .17f, H - .4f, 18, NHCol.White); c.Box(m.M, V(-1.4f, 2.5f, 0), V(.34f, 5, .34f)); B(NHMat.Neon, -1.4f, 3.1f, 0, .37f, .5f, .06f, r); Pompa(.35f, r); B(NHMat.Paint, 1.55f, .62f, 0, .5f, .88f, .42f, NHCol.DarkGrey); B(NHMat.PaintMatte, 1.55f, 1.08f, 0, .3f, .05f, .24f, NHCol.Black); for (int q = 0; q < 3; q++) B(NHMat.PaintMatte, 1.42f + q * .12f, .7f, -.23f, .08f, .3f, .03f, q == 0 ? NHCol.Blue : q == 1 ? NHCol.Cream : NHCol.Green); }
            m.Set(K);
            // Market binası
            const float bx = -4, bz = 10, bw = 19, bd = 7, bh = 4.2f; T(NHMat.IcSiva, bx, bh * .5f, bz + .1f, bw, bh, bd - .2f, 3, true); T(NHMat.IcMermerSiyah, bx, bh - .35f, bz - bd * .5f - .15f, bw + .5f, 1.1f, .5f, 3); foreach (float q in new[] { bh + .22f, bh - .93f }) B(NHMat.Neon, bx, q, bz - bd * .5f - .42f, bw + .5f, .045f, .04f, r); T(NHMat.Concrete, bx, bh + .3f, bz + .1f, bw + .3f, .25f, bd, 4);
            float vz = bz - bd * .5f; for (int i = 0; i < 6; i++) { float x = bx - bw * .5f + 1.75f + i * 3.1f; if (i == 3) continue; B(NHMat.PaintMatte, x, 1.75f, vz + .02f, 2.86f, 2.9f, .06f, NHCol.Black); Vitrin(x, vz, i, r); foreach (int q in new[] { -1, 1 }) B(NHMat.PaintChrome, x + q * 1.45f, 1.75f, vz - .06f, .07f, 2.95f, .12f, NHCol.Chrome); B(NHMat.PaintChrome, x, .27f, vz - .06f, 2.95f, .08f, .12f, NHCol.Chrome); B(NHMat.PaintChrome, x, 3.2f, vz - .06f, 2.95f, .08f, .12f, NHCol.Chrome); }
            { float x = -4; B(NHMat.Lamp, x + .2f, 1.5f, vz + .02f, 2.5f, 2.7f, .05f, NHCol.WarmWhite); foreach (int q in new[] { -1, 1 }) { B(NHMat.PaintChrome, x + .2f + q * .62f, 1.4f, vz - .05f, 1.18f, 2.6f, .05f, NHCol.Glass); B(NHMat.PaintChrome, x + .2f + q * .1f, 1.2f, vz - .1f, .04f, .7f, .05f, NHCol.Chrome); } B(NHMat.Neon, x + .2f, 2.86f, vz - .1f, 2.6f, .06f, .05f, NHCol.Lime); T(NHMat.IcKadife, x + .2f, .015f, vz - .9f, 2, .02f, 1.2f, 1); }
            Tabela("MARKET 7-24", bx, bh - .72f, vz - .43f, 6.4f, .78f); foreach (int q in new[] { -1, 1 }) Tabela(tb, -2 + q * 5.4f, H - .22f, -7.93f, 4, .48f);
            for (int i = 0; i < 4; i++) { float x = bx + bw * .5f - 2.6f + i * .62f; B(NHMat.Paint, x, .55f, vz - .5f, .5f, 1.1f, .45f, i % 2 == 0 ? NHCol.Blue : NHCol.Teal, i == 0); B(NHMat.PaintMatte, x, 1.12f, vz - .5f, .52f, .04f, .47f, NHCol.DarkGrey); }   // su ve buz dolapları
            // Yıkama tüneli
            const float yx = 12.2f; foreach (int q in new[] { -1, 1 }) { T(NHMat.IcFayans, yx + q * 2.25f, 1.9f, 6, .22f, 3.8f, 11, 2, true); B(NHMat.Neon, yx + q * 2.1f, 3.3f, 6, .03f, .06f, 10.8f, NHCol.Cyan); for (int i = 0; i < 4; i++) m.Lathe(NHMat.PaintMatte, V(yx + q * 1.75f, .2f, 2.4f + i * 2.4f), new[] { new Vector2(.08f, 0), new Vector2(.36f, .05f), new Vector2(.4f, 1.1f), new Vector2(.36f, 2.2f), new Vector2(.08f, 2.25f) }, 14, i % 2 == 0 ? NHCol.Blue : NHCol.Cyan); } T(NHMat.Concrete, yx, 3.95f, 6, 5, .3f, 11.4f, 4, true); B(NHMat.Paint, yx, 3.55f, .4f, 5, .7f, .2f, NHCol.DarkGrey); Tabela("OTO YIKAMA", yx, 3.28f, .28f, 4, .54f); for (int i = 0; i < 3; i++) { m.Beam(NHMat.PaintChrome, V(yx - 2, 3.5f, 1.6f + i * 3.6f), V(yx + 2, 3.5f, 1.6f + i * 3.6f), .09f, NHCol.Chrome); B(NHMat.Lamp, yx, 3.76f, 3 + i * 3.2f, 2.6f, .04f, .2f, NHCol.ColdWhite); } B(NHMat.PaintMatte, yx, .012f, 6, 3.6f, .015f, 10.8f, NHCol.DarkGrey);
            // Fiyat direği
            { const float tx = 15.4f, tz = -12.3f; B(NHMat.Paint, tx, 3.6f, tz, 2, 7.2f, .42f, NHCol.DarkGrey, true); B(NHMat.Neon, tx, 7.24f, tz, 2.04f, .06f, .46f, r); foreach (int q in new[] { -1, 1 }) B(NHMat.Neon, tx + q * 1.02f, 3.6f, tz, .04f, 7.2f, .46f, r); for (int f = 0; f < 2; f++) { m.Set(K * Matrix4x4.TRS(V(tx, 0, tz), Quaternion.Euler(0, f * 180, 0), Vector3.one)); Tabela(tb, 0, 6.2f, -.23f, 1.85f, .5f); for (int i = 0; i < 4; i++) { float y = 5.2f - i * .85f; B(NHMat.PaintMatte, 0, y, -.22f, 1.75f, .7f, .02f, NHCol.Black); B(NHMat.PaintMatte, -.62f, y, -.235f, .36f, .5f, .01f, i == 0 ? NHCol.Green : i == 1 ? NHCol.Blue : i == 2 ? NHCol.Cream : NHCol.Lime); Rakam(new[] { "6420", "6385", "3140", "0890" }[i], .2f, y, -.24f, i == 3 ? NHCol.Lime : NHCol.Amber); } } m.Set(K); }
            // Hava-su, çöp, saksılar
            B(NHMat.Paint, 15.6f, .75f, -3.4f, .55f, 1.5f, .45f, NHCol.Blue, true); B(NHMat.Neon, 15.6f, 1.25f, -3.64f, .4f, .22f, .02f, NHCol.Cyan); for (int i = 0; i < 9; i++) { float a = i * .7f, e = (i + 1) * .7f; m.Beam(NHMat.PaintMatte, V(15.6f + Mathf.Cos(a) * .22f, .8f + Mathf.Sin(a) * .22f, -3.66f), V(15.6f + Mathf.Cos(e) * .22f, .8f + Mathf.Sin(e) * .22f, -3.66f), .035f, NHCol.Black); } foreach (float q in new[] { -13.4f, 5.9f }) { T(NHMat.IcKaraAhsap, q, .3f, vz - .55f, 1.3f, .6f, .5f, 1, true); for (int i = 0; i < 26; i++) { float a = i * 2.4f; m.Ellipsoid(NHMat.PaintMatte, V(q + Mathf.Cos(a) * .5f * (i % 5) / 5, .68f + i % 3 * .12f, vz - .55f + Mathf.Sin(a) * .18f), V(.13f, .1f, .12f), 6, 4, (NHCol)((int)NHCol.Leaf1 + i % 3)); } }
            if (p != null) p.cars.Add(new NHLandmarks.Parked { at = K * Matrix4x4.TRS(V(-14.6f, .02f, 1.5f), Quaternion.Euler(0, 180, 0), Vector3.one), type = 1, paint = NHCol.White });
            void Isik(float x, float y, float z, Color q, float me, float i) => NHLandmarks.Lights.Add(new NHChunkData.L { p = K.MultiplyPoint3x4(V(x, y, z)), c = q, r = me, i = i }); Isik(-7, 4.6f, -2, new Color(.9f, .95f, 1), 15, 5); Isik(3.5f, 4.6f, -2, new Color(.9f, .95f, 1), 15, 5); Isik(-4, 2.6f, 5, new Color(1, .86f, .62f), 9, 2.5f); Isik(yx, 3, 4, new Color(.4f, .85f, 1), 8, 3);
        }
        private static void Pompa(float x, NHCol r)
        {
            B(NHMat.Paint, x, 1.03f, 0, .92f, 1.7f, .52f, NHCol.White, true); B(NHMat.Paint, x, 2.02f, 0, 1.02f, .3f, .6f, NHCol.DarkGrey); B(NHMat.Neon, x, 1.86f, 0, 1.04f, .035f, .62f, r); B(NHMat.PaintMatte, x, .27f, 0, .96f, .18f, .56f, NHCol.DarkGrey);
            foreach (int s in new[] { -1, 1 }) { float z = s * .27f; B(NHMat.PaintMatte, x, 1.52f, z, .66f, .42f, .02f, NHCol.Black); B(NHMat.Neon, x, 1.6f, z + s * .012f, .52f, .1f, .005f, NHCol.Cyan); B(NHMat.Neon, x - .08f, 1.45f, z + s * .012f, .36f, .06f, .005f, NHCol.Amber); for (int i = 0; i < 6; i++) B(NHMat.PaintMatte, x + .2f + i % 2 * .06f, 1.47f - i / 2 * .05f, z + s * .012f, .045f, .035f, .01f, NHCol.LightGrey);
                for (int i = 0; i < 3; i++) { float q = x - .28f + i * .28f; NHCol k = i == 0 ? NHCol.Green : i == 1 ? NHCol.Blue : NHCol.Black; B(NHMat.PaintMatte, q, .98f, z, .2f, .44f, .03f, NHCol.DarkGrey); B(NHMat.Paint, q, 1.02f, z + s * .06f, .06f, .2f, .09f, k); m.Beam(NHMat.PaintChrome, V(q, .95f, z + s * .08f), V(q, .8f, z + s * .03f), .03f, NHCol.Chrome); Vector3 a = V(q, 1.1f, z + s * .1f); for (int n = 1; n <= 8; n++) { float t = n / 8f; Vector3 e = V(Mathf.Lerp(q, x + (i - 1) * .4f, t), 1.1f - Mathf.Sin(t * Mathf.PI) * .72f + t * .75f, z + s * (.1f + Mathf.Sin(t * Mathf.PI) * .13f)); m.Beam(NHMat.PaintMatte, a, e, .032f, NHCol.Black); a = e; } } }
        }
        /// <summary>Vitrin içi: derinliği olan ışıklı raf, şişeler, kutular.</summary>
        private static void Vitrin(float x, float z, int no, NHCol r)
        {
            B(NHMat.Lamp, x, 3.05f, z - .02f, 2.7f, .1f, .05f, NHCol.WarmWhite); NHRng q = new NHRng(no * 31 + 7); NHCol[] c = { NHCol.Red, NHCol.Amber, NHCol.Green, NHCol.Blue, NHCol.Cream, NHCol.Orange, NHCol.Teal, NHCol.White }; for (int k = 0; k < 4; k++) { float y = .5f + k * .62f; B(NHMat.PaintMatte, x, y, z - .02f, 2.7f, .04f, .06f, NHCol.LightGrey); for (float u = -1.25f; u < 1.25f; u += q.Range(.13f, .22f)) { float h = q.Range(.2f, .42f); NHCol t = c[q.Int(0, 8)]; if (q.Chance(.4f)) m.Cylinder(NHMat.Paint, V(x + u, y + .02f, z - .03f), .05f, .045f, h, 9, t); else B(NHMat.PaintMatte, x + u, y + .02f + h * .5f, z - .03f, .12f, h, .06f, t); } } B(NHMat.IcCam, x, 1.75f, z - .1f, 2.8f, 2.86f, .015f, NHCol.White);
        }
        private static void Tabela(string t, float x, float y, float z, float w, float h) { NHMat k = NHVenueBuild.TabelaUV(t, out Vector2 a, out Vector2 e); m.Quad(k, V(x - w * .5f, y, z), V(x - w * .5f, y + h, z), V(x + w * .5f, y + h, z), V(x + w * .5f, y, z), a, e); }
        /// <summary>Yedi parçalı ışıklı rakamlar; ikinci basamaktan sonra nokta.</summary>
        private static void Rakam(string s, float x, float y, float z, NHCol k)
        {
            int[] M = { 0x77, 0x24, 0x5D, 0x6D, 0x2E, 0x6B, 0x7B, 0x25, 0x7F, 0x6F }; const float w = .16f, h = .2f, g = .03f; for (int i = 0; i < s.Length; i++) { float cx = x - .36f + i * .27f + (i > 1 ? .06f : 0); int b = M[s[i] - '0']; void P(int n, float ox, float oy, bool yatay) { if ((b >> n & 1) != 0) B(NHMat.Neon, cx + ox, y + oy, z, yatay ? w : g, yatay ? g : h - .02f, .01f, k); } P(0, 0, h, true); P(1, -w * .5f - .01f, h * .5f, false); P(2, w * .5f + .01f, h * .5f, false); P(3, 0, 0, true); P(4, -w * .5f - .01f, -h * .5f, false); P(5, w * .5f + .01f, -h * .5f, false); P(6, 0, -h, true); if (i == 1) B(NHMat.Neon, cx + .165f, y - h, z, g, g, .01f, k); }
        }

        // ------------------------------------------------------------ KULLANIM
        private static int yakin = -1; private static bool yika; private static NHPlayer pl; private static float dolumT = -9;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { Yerler.Clear(); yakin = -1; pl = null; dolumT = -9; }
        /// <summary>Arabadayken pompaya ya da yıkamaya yanaşınca ipucu.</summary>
        public static bool Yakin(NHPlayer p, out string s)
        {
            s = ""; yakin = -1; pl = p; if (p.Vehicle == null || Mathf.Abs(p.SpeedKmh) > 12) return false; Vector3 w = p.Vehicle.transform.position; for (int i = 0; i < Yerler.Count; i++)
            {
                Yer y = Yerler[i]; Vector2 d = new Vector2(w.x, w.z) - y.c; if (d.sqrMagnitude > 400) continue; Vector3 l = Quaternion.Euler(0, -y.yaw, 0) * new Vector3(d.x, 0, d.y); yika = Mathf.Abs(l.x - 12.2f) < 1.9f && l.z > .5f && l.z < 11; if (yika) { yakin = i; s = Time.time - dolumT < 2 ? "" : "[E] Arabayı yıkat (250 TL)"; return true; }
                foreach (Vector2 a in Ada) if (Mathf.Abs(l.x - a.x) < 3.4f && Mathf.Abs(l.z - a.y) < 3.2f) { yakin = i; s = Time.time - dolumT < 2 ? "" : "[E] Depoyu doldur (1.200 TL)"; return true; }
            }
            return false;
        }
        public static void Kullan()
        {
            if (yakin < 0 || Time.time - dolumT < 2 || !NHSave.Pay(yika ? 250 : 1200)) return; dolumT = Time.time; NHSes.Cal(yika ? "range_hood" : "relay_click", .6f); if (!yika) NHSes.Cal("banknote_counter", .4f);
            NHHud.Toast(yika ? new[] { "Fırçalar döndü, köpük aktı. Araba gülümsüyor.", "Pırıl pırıl. Yağmur yarım saate başlar, alışkın ol." }[Random.Range(0, 2)] : new[] { "Pompacı: Doldurdum abi, cam da sildim.", "Pompacı: Fiyat dün gece değişti, bana bakma.", "Pompacı: Depo tamam. Yolun açık olsun." }[Random.Range(0, 3)]);
        }
    }
}
