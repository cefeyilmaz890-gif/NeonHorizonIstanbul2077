using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Adı konmuş yapılar: Haldun Taner Sahnesi (1927 hal binası), Kadıköy Şehremaneti (TESAK, 1914), Kuleli Askerî Lisesi ve Tombili heykeli.
    /// Taban ölçüleri OpenStreetMap'ten; cepheler Birinci Ulusal Mimarlık üslubunda elle kurulur. Yerel -Z ön cephedir.
    /// </summary>
    public static class NHYapi
    {
        public class Kapi { public bool tiyatro; public string ad; public Vector2 p; public float yaw; }
        private class Yer { public string ad; public Vector2 c; public float en, derin, yaw; public bool hazir; }   // yaw: arka yön (ön = yaw + 180)
        private static readonly Yer haldun = new Yer { ad = "haldun", c = new Vector2(-2903.4f, -1066.1f), en = 36.9f, derin = 63.3f, yaw = 64 }, tesak = new Yer { ad = "tesak", c = new Vector2(-3005.1f, -1202.5f), en = 23.1f, derin = 25.5f, yaw = 65 };
        /// <summary>Gerçek Kuleli haritanın 1,3 km kuzeyinde kalıyor; Beylerbeyi kıyısında en uygun düz sahile konur.</summary>
        private static readonly Yer kuleli = new Yer { ad = "kuleli", en = 104, derin = 20 };
        private static readonly Vector2 tombiliYer = new Vector2(-1359, -1390); public static Vector3 TombiliP; private static float tombiliYaw;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { foreach (Yer y in new[] { haldun, tesak, kuleli }) y.hazir = false; haldun.en = 36.9f; haldun.derin = 63.3f; haldun.yaw = 64; tesak.en = 23.1f; tesak.derin = 25.5f; tesak.yaw = 65; }

        private static Vector2 F(float yaw) { float a = yaw * Mathf.Deg2Rad; return new Vector2(Mathf.Sin(a), Mathf.Cos(a)); }
        /// <summary>Ön cepheyi denize en yakın yana çevirir.</summary>
        private static void Cevir(Yer y)
        {
            if (y.hazir) return; float en = 1e9f; int k = 0; for (int i = 0; i < 4; i++) { Vector2 f = F(y.yaw + i * 90 + 180); float d = 10; while (d < 500 && !NHWorld.IsWater(y.c.x + f.x * d, y.c.y + f.y * d)) d += 5; if (d < en) { en = d; k = i; } }
            if (k % 2 == 1) { float t = y.en; y.en = y.derin; y.derin = t; } y.yaw += k * 90; y.hazir = true;
        }
        private static void KuleliBul()
        {
            if (kuleli.hazir) return; float en = 1e9f; for (float x = -2400; x < -600; x += 25) for (float z = 3900; z < 4930; z += 25)
            {
                float h = NHWorld.HeightAt(x, z); if (h < .8f || h > 14) continue; for (int a = 0; a < 360; a += 15)
                {
                    Vector2 f = F(a + 180), r = new Vector2(-f.y, f.x); if (!NHWorld.IsWater(x + f.x * 75, z + f.y * 75) || NHWorld.IsWater(x + f.x * 18, z + f.y * 18)) continue; float lo = 99, hi = -99, ceza = 0; bool ol = true;
                    for (int i = -4; i <= 4 && ol; i++) for (int j = -1; j <= 1 && ol; j++) { float px = x + r.x * i * 13 + f.x * j * 11, pz = z + r.y * i * 13 + f.y * j * 11, q = NHWorld.HeightAt(px, pz); lo = Mathf.Min(lo, q); hi = Mathf.Max(hi, q); if (q < .6f || hi - lo > 9 || Mathf.Abs(pz) > 4960) ol = false; NHWorld.Edge e = ol ? NHWorld.Nearest(px, pz, 14, 0x7F, out float d, out _) : null; if (ol && e != null) { NHWorld.Nearest(px, pz, 14, 0x7F, out d, out _); if (d < e.w * .5f + 1) ol = false; } }
                    if (!ol) continue; for (int i = -4; i <= 4; i++) if (!NHWorld.IsWater(x + r.x * i * 12 + f.x * 85, z + r.y * i * 12 + f.y * 85)) ceza += 25; float s = (new Vector2(x, z) - new Vector2(-1310, 4639)).magnitude * .12f + (hi - lo) * 9 + ceza; if (s < en) { en = s; kuleli.c = new Vector2(x, z); kuleli.yaw = a; }
                }
            }
            kuleli.hazir = true; if (en > 1e8f) { kuleli.en = 0; Debug.LogWarning("NEON HORIZON: Kuleli için sahil bulunamadı"); }
        }
        private static void Hazirla() { Cevir(haldun); Cevir(tesak); KuleliBul(); }
        /// <summary>Bu noktadaki sıradan bina çizilmez; yerinde elle kurulan yapı var.</summary>
        public static bool Gizli(float x, float z) => (new Vector2(x, z) - KizYer).sqrMagnitude < 48 * 48 || ElleYapi(x, z) || NHKilise.Gizli(x, z);
        private static readonly Vector2 KizYer = NHWorld.ToWorld(NHMapData.LM_KIZ_KULESI);
        public static bool ElleYapi(float x, float z)
        {
            foreach (Yer y in new[] { haldun, tesak, kuleli }) { if (!y.hazir || y.en <= 0) continue; Vector2 d = new Vector2(x, z) - y.c; if (d.sqrMagnitude > 8000) continue; Vector2 f = F(y.yaw); float pay = y == kuleli ? 9 : 0; if (Mathf.Abs(d.x * f.y - d.y * f.x) < y.en * .5f + pay && Mathf.Abs(d.x * f.x + d.y * f.y) < y.derin * .5f + pay) return true; } return false;
        }
        public static List<Kapi> Kapilar()
        {
            Hazirla(); Kapi K(Yer y, string ad, bool t) => new Kapi { tiyatro = t, ad = ad, p = y.c - F(y.yaw) * (y.derin * .5f + 1.3f), yaw = y.yaw + 180 }; return new List<Kapi> { K(haldun, "Haldun Taner Sahnesi", true), K(tesak, "Tarih Edebiyat Sanat Kütüphanesi", false) };
        }
        public static string Rapor() { Hazirla(); string s = ""; foreach (Yer y in new[] { haldun, tesak, kuleli }) s += y.ad + " " + y.c.ToString("0") + " en " + y.en + " derin " + y.derin + " ön " + (y.yaw + 180) % 360 + " | "; return s + "tombili " + TombiliP.ToString("0"); }
        public static Vector3 On(string ad, float ileri, float yan, float yuk) { Yer y = ad == "haldun" ? haldun : ad == "tesak" ? tesak : kuleli; Vector2 f = F(y.yaw + 180), p = y.c + f * (y.derin * .5f + ileri) + new Vector2(-f.y, f.x) * yan; return new Vector3(p.x, Taban(y) + yuk, p.y); }

        // ------------------------------------------------------------ YAPI TAŞLARI
        private static NHMeshBuilder m; private static NHCollision c; private static Matrix4x4 kok;
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static void T(NHMat a, float x, float y, float z, float w, float h, float d, float t, bool carp = false) { m.TexBox(a, V(x, y, z), V(w, h, d), t, true); if (carp) c.Box(m.M, V(x, y, z), V(w, h, d)); }
        private static void B(NHMat a, float x, float y, float z, float w, float h, float d, NHCol k, bool carp = false) { m.Box(a, V(x, y, z), V(w, h, d), k, true); if (carp) c.Box(m.M, V(x, y, z), V(w, h, d)); }
        private static float Taban(Yer y) { float h = -99; Vector2 f = F(y.yaw), r = new Vector2(f.y, -f.x); for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) { Vector2 p = y.c + r * (i * y.en * .25f) + f * (j * y.derin * .25f); h = Mathf.Max(h, NHWorld.HeightAt(p.x, p.y)); } return h + .25f; }
        /// <summary>Sivri kemerli pencere ya da kapı: söve, cam, kayıt, alınlıkta çini.</summary>
        private static void Pencere(float x, float y, float w, float h, float z, bool cini, bool kapi, bool isik)
        {
            const int N = 6; float g = w * .5f, s = w * .13f + .06f, ay = h - w * .62f; Vector2 P(float u, float o) { float a = Mathf.Abs(u), yy = ay + (w * .62f + o) * Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(a, 1.75f)), .62f); return new Vector2(u * (g + o), yy); }
            for (int i = 0; i < N * 2; i++)
            {
                float u0 = -1 + i / (float)N, u1 = -1 + (i + 1) / (float)N; Vector2 a = P(u0, 0), b = P(u1, 0), a2 = P(u0, s), b2 = P(u1, s); Vector3 L(Vector2 q, float o) => V(x + q.x, y + q.y, z - o); NHMat cm = cini ? NHMat.IcCini : NHMat.Paint;
                if (cini) m.Quad(cm, L(new Vector2(a.x, ay), .05f), L(a, .05f), L(b, .05f), L(new Vector2(b.x, ay), .05f), new Vector2(a.x / 1.2f, 0), new Vector2(b.x / 1.2f, .5f)); else m.Quad(isik ? NHMat.Lamp : NHMat.Paint, L(new Vector2(a.x, ay), .05f), L(a, .05f), L(b, .05f), L(new Vector2(b.x, ay), .05f), isik ? NHCol.Amber : NHCol.Navy);
                m.Quad(NHMat.IcMermerKrem, L(a, .2f), L(a2, .2f), L(b2, .2f), L(b, .2f), Vector2.zero, new Vector2(.3f, .3f)); m.Quad(NHMat.IcMermerKrem, L(a2, .2f), L(a2, 0), L(b2, 0), L(b2, .2f), Vector2.zero, new Vector2(.3f, .1f)); m.Quad(NHMat.IcMermerKrem, L(a, .03f), L(a, .2f), L(b, .2f), L(b, .03f), Vector2.zero, new Vector2(.3f, .1f));
            }
            foreach (int k in new[] { -1, 1 }) T(NHMat.IcMermerKrem, x + k * (g + s * .5f), y + ay * .5f, z - .1f, s, ay, .2f, 2); if (kapi) { foreach (int k in new[] { -1, 1 }) { T(NHMat.IcGul, x + k * g * .5f, y + ay * .5f, z - .08f, g - .04f, ay, .1f, 1.4f); B(NHMat.PaintChrome, x + k * .1f, y + 1.15f, z - .16f, .05f, .4f, .05f, NHCol.Yellow); } }
            else { B(isik ? NHMat.Lamp : NHMat.Paint, x, y + ay * .5f, z - .02f, w, ay, .06f, isik ? NHCol.Amber : NHCol.Navy); B(NHMat.Solid, x, y + ay * .5f, z - .07f, .07f, ay, .05f, NHCol.WoodDark); for (float q = .9f; q < ay; q += 1) B(NHMat.Solid, x, y + q, z - .07f, w, .06f, .05f, NHCol.WoodDark); T(NHMat.IcMermerKrem, x, y - .08f, z - .16f, w + s * 2.6f, .16f, .34f, 2); }
        }
        /// <summary>Geniş ahşap saçak ve eli böğründeler; dört yan.</summary>
        private static void Sacak(float w, float d, float y, float cik)
        {
            B(NHMat.Solid, 0, y + .1f, 0, w + cik * 2, .2f, d + cik * 2, NHCol.WoodDark); T(NHMat.IcMermerKrem, 0, y - .3f, 0, w + .5f, .45f, d + .5f, 2); T(NHMat.IcCini, 0, y - .95f, 0, w + .12f, .8f, d + .12f, 1.1f);
            for (int k = 0; k < 4; k++) { bool u = k % 2 == 0; float L = u ? w : d, z = (u ? d : w) * .5f; Matrix4x4 e = m.M; m.Set(kok * Matrix4x4.Rotate(Quaternion.Euler(0, k * 90, 0))); int n = Mathf.RoundToInt(L / 1.6f); for (int i = 0; i <= n; i++) { float x = -L * .5f + L * i / n; m.Beam(NHMat.Solid, V(x, y - 1.1f, -z), V(x, y, -z - cik + .15f), .14f, NHCol.WoodDark); } m.Set(e); }
        }
        /// <summary>Kırma kiremit çatı.</summary>
        private static void Cati(float w, float d, float y, float h, NHCol k)
        {
            float x = w * .5f, z = d * .5f, s = Mathf.Min(x, z); Vector3 a = V(-x, y, -z), b = V(x, y, -z), e = V(x, y, z), g = V(-x, y, z), p = w > d ? V(-(x - s), y + h, 0) : V(0, y + h, -(z - s)), q = w > d ? V(x - s, y + h, 0) : V(0, y + h, z - s);
            if (w > d) { m.Quad(NHMat.Solid, a, p, q, b, k); m.Quad(NHMat.Solid, e, q, p, g, k); m.Quad(NHMat.Solid, b, q, q, e, k); m.Quad(NHMat.Solid, g, p, p, a, k); } else { m.Quad(NHMat.Solid, a, p, p, b, k); m.Quad(NHMat.Solid, e, q, q, g, k); m.Quad(NHMat.Solid, b, p, q, e, k); m.Quad(NHMat.Solid, g, q, p, a, k); }
        }
        private static void Kubbe(float x, float y, float z, float r, float h, NHCol k, int seg = 18) { Vector2[] p = new Vector2[9]; for (int i = 0; i < 9; i++) { float a = i / 8f * Mathf.PI * .5f; p[i] = new Vector2(Mathf.Max(.02f, Mathf.Cos(a) * r), Mathf.Sin(a) * h); } m.Lathe(NHMat.Solid, V(x, y, z), p, seg, k); m.Beam(NHMat.PaintChrome, V(x, y + h - .1f, z), V(x, y + h + r * .7f, z), .12f, NHCol.Yellow); m.Ellipsoid(NHMat.PaintChrome, V(x, y + h + r * .35f, z), Vector3.one * r * .1f, 8, 6, NHCol.Yellow); }
        private static void Tabela(string t, float x, float y, float z, float w) { NHMat s = NHVenueBuild.TabelaUV(t, out Vector2 a, out Vector2 e); float g = w * .5f, h = w / 16; T(NHMat.IcMermerSiyah, x, y, z, w + .3f, h * 2 + .25f, .14f, 2); m.Quad(s, V(x - g, y - h, z - .09f), V(x - g, y + h, z - .09f), V(x + g, y + h, z - .09f), V(x + g, y - h, z - .09f), a, e); }
        private static void Bas(NHLandmarks.Part p, Yer y) { m = p.m; c = p.c; kok = Matrix4x4.TRS(new Vector3(y.c.x, Taban(y), y.c.y), Quaternion.Euler(0, y.yaw, 0), Vector3.one); m.Set(kok); }
        private static void Isik(Vector3 p, Color r, float menzil, float g) => NHLandmarks.Lights.Add(new NHChunkData.L { p = kok.MultiplyPoint3x4(p), c = r, r = menzil, i = g });
        /// <summary>Bir cephedeki kat sıraları: adım aralıklı pencereler; ortadaki dar şerit boş bırakılabilir.</summary>
        private static void Cepheler(float w, float d, System.Action<int, float, float> ciz) { for (int k = 0; k < 4; k++) { bool u = k % 2 == 0; m.Set(kok * Matrix4x4.Rotate(Quaternion.Euler(0, k * 90, 0))); ciz(k, u ? w : d, -(u ? d : w) * .5f); } m.Set(kok); }

        public static void Kur(System.Func<string, NHLandmarks.Part> P)
        {
            Hazirla(); Haldun(P("Haldun_Taner_Sahnesi")); Tesak(P("Kadikoy_Sehremaneti")); if (kuleli.en > 0) Kuleli(P("Kuleli_Askeri_Lisesi")); NHKilise.Kur(P); NHPetrol.Kur(P); TombiliKur(P("Tombili"));
        }

        // ------------------------------------------------------------ HALDUN TANER SAHNESİ
        private static void Haldun(NHLandmarks.Part p)
        {
            Yer y = haldun; Bas(p, y); float w = y.en - 2, d = y.derin - 2; const float H = 11.5f;
            T(NHMat.IcTraverten, 0, H * .5f, 0, w, H, d, 3.2f, true); T(NHMat.IcMermerGri, 0, -2.2f, 0, w + .7f, 6, d + .7f, 3, true); T(NHMat.IcMermerKrem, 0, 6.15f, 0, w + .45f, .35f, d + .45f, 2); Sacak(w, d, H, 1.5f); Cati(w + 3, d + 3, H + .2f, 3.6f, NHCol.Brick);
            Cepheler(w, d, (k, L, z) =>
            {
                int n = Mathf.Max(3, Mathf.FloorToInt((L - 9) / 4.3f)); float a = (L - 9) / n; for (int i = 0; i < n; i++) { float x = -(L - 9) * .5f + a * (i + .5f); if (k == 0 && Mathf.Abs(x) < 5.4f) continue; Pencere(x, 1.2f, 2.7f, 4.4f, z, false, false, i % 3 != 1); foreach (float o in new[] { -.75f, .75f }) Pencere(x + o, 7, 1.15f, 2.9f, z, false, false, (i + k) % 3 == 0); T(NHMat.IcMermerKrem, x + a * .5f, 5.3f, z - .1f, .55f, 10.6f, .24f, 2); }
                foreach (int s in new[] { -1, 1 }) { T(NHMat.IcMermerKrem, s * (L * .5f - .4f), H * .5f, z - .06f, .9f, H, .2f, 2); T(NHMat.IcCini, s * (L * .5f - 2.4f), 8.4f, z - .05f, 1.7f, 2.6f, .12f, 1.1f); T(NHMat.IcCini, s * (L * .5f - 2.4f), 3.2f, z - .05f, 1.7f, 2.6f, .12f, 1.1f); }
            });
            // Giriş kütlesi: üç kemer, basamak, alınlık, iki kubbeli kule
            float f = -d * .5f; T(NHMat.IcTraverten, 0, 6.8f, f - .5f, 12.4f, 13.6f, 1.1f, 3.2f); for (int i = -1; i <= 1; i++) { Pencere(i * 3.7f, 0, 2.6f, 4.9f, f - 1.06f, true, true, false); Pencere(i * 3.7f, 7.2f, 2.3f, 3.6f, f - 1.06f, false, false, true); T(NHMat.IcCini, i * 3.7f, 5.85f, f - 1.08f, 2.5f, .7f, .1f, .9f); }
            T(NHMat.IcMermerKrem, 0, 13.7f, f - .5f, 13.2f, .4f, 1.7f, 2); T(NHMat.IcTraverten, 0, 14.5f, f - .4f, 8, 1.4f, .7f, 3.2f); T(NHMat.IcMermerKrem, 0, 15.3f, f - .4f, 8.6f, .25f, 1.1f, 2); Tabela("HALDUN TANER SAHNESİ", 0, 12.35f, f - 1.14f, 10); Tabela("BU AKŞAM: SON VAPUR", -9.6f, 2.6f, f - .16f, 3.2f);
            foreach (int s in new[] { -1, 1 }) { T(NHMat.IcTraverten, s * 7.6f, 7.6f, f - .2f, 3, 15.2f, 3, 3.2f, true); T(NHMat.IcMermerKrem, s * 7.6f, 15.35f, f - .2f, 3.6f, .35f, 3.6f, 2); T(NHMat.IcCini, s * 7.6f, 13.9f, f - .2f, 3.08f, 1.5f, 3.08f, 1.1f); m.Cylinder(NHMat.Solid, V(s * 7.6f, 15.5f, f - .2f), 1.5f, 1.45f, 1, 16, NHCol.Cream); Kubbe(s * 7.6f, 16.5f, f - .2f, 1.7f, 2.1f, NHCol.Teal); Pencere(s * 7.6f, 7.6f, 1.2f, 3.6f, f - 1.72f, false, false, true); Pencere(s * 7.6f, 2, 1.2f, 3.2f, f - 1.72f, false, false, true); }
            for (int i = 0; i < 4; i++) T(NHMat.IcMermerGri, 0, -.1f - i * .16f, f - 1.3f - i * .4f, 12.6f + i * .5f, .16f, 1.6f, 2, true); T(NHMat.IcMermerGri, 0, -2.6f, f - 2.4f, 13.5f, 4, 2.4f, 3, true);
            Isik(V(0, 5, f - 6), new Color(1, .75f, .45f), 24, 9); Isik(V(0, 12, f - 5), new Color(1, .8f, .55f), 18, 6); m.Reset();
        }

        // ------------------------------------------------------------ KADIKÖY ŞEHREMANETİ (TESAK)
        private static void Tesak(NHLandmarks.Part p)
        {
            Yer y = tesak; Bas(p, y); float w = y.en - 1.5f, d = y.derin - 1.5f; const float H = 14.6f;
            T(NHMat.IcSiva, 0, H * .5f, 0, w, H, d, 3, true); T(NHMat.IcMermerGri, 0, -2.3f, 0, w + .7f, 6.4f, d + .7f, 3, true); foreach (float q in new[] { 5.3f, 9.9f }) T(NHMat.IcMermerKrem, 0, q, 0, w + .4f, .3f, d + .4f, 2); Sacak(w, d, H, 1.7f); Cati(w + 3.4f, d + 3.4f, H + .2f, 3.4f, NHCol.Brick);
            Cepheler(w, d, (k, L, z) =>
            {
                for (int i = -3; i <= 3; i++) { float x = i * (L - 4) / 6.4f; if (k == 0 && Mathf.Abs(i) < 2) continue; Pencere(x, 1.5f, 1.6f, 3.3f, z, false, false, (i + k) % 2 == 0); Pencere(x, 6.1f, 1.6f, 3.4f, z, true, false, (i + k) % 3 == 0); Pencere(x, 10.5f, 1.3f, 2.5f, z, false, false, (i * 2 + k) % 3 == 0); }
                foreach (int s in new[] { -1, 1 }) for (int q = 0; q < 14; q++) T(NHMat.IcMermerKrem, s * (L * .5f - (q % 2 == 0 ? .55f : .4f)), .55f + q, z - .05f, q % 2 == 0 ? 1.1f : .8f, .9f, .16f, 2);
            });
            // Öne çıkan orta bölüm, balkon, kemerli kapı
            float f = -d * .5f; T(NHMat.IcSiva, 0, 7.7f, f - .55f, 8.4f, 15.4f, 1.2f, 3); Pencere(0, 0, 2.6f, 4.6f, f - 1.16f, true, true, false); foreach (int s in new[] { -1, 1 }) { Pencere(s * 2.9f, 1.5f, 1.2f, 2.9f, f - 1.16f, false, false, true); Pencere(s * 2.7f, 6.1f, 1.5f, 3.5f, f - 1.16f, true, false, true); T(NHMat.IcMermerKrem, s * 4.1f, 7.7f, f - .6f, .5f, 15.4f, 1.4f, 2); } Pencere(0, 6.1f, 2, 3.8f, f - 1.16f, true, false, true); for (int i = -1; i <= 1; i++) Pencere(i * 2.5f, 10.7f, 1.4f, 2.7f, f - 1.16f, false, false, i == 0);
            T(NHMat.IcMermerBeyaz, 0, 5.5f, f - 2, 7.4f, .28f, 1.9f, 2, true); for (int i = 0; i < 5; i++) m.Beam(NHMat.Solid, V(-3 + i * 1.5f, 4.5f, f - 1.15f), V(-3 + i * 1.5f, 5.35f, f - 2.7f), .26f, NHCol.Cream); for (int i = 0; i <= 18; i++) m.Lathe(NHMat.Solid, V(-3.55f + i * .394f, 5.64f, f - 2.82f), new[] { new Vector2(.07f, 0), new Vector2(.1f, .25f), new Vector2(.05f, .5f), new Vector2(.08f, .78f) }, 8, NHCol.Cream); T(NHMat.IcMermerBeyaz, 0, 6.48f, f - 2.82f, 7.5f, .14f, .3f, 2); foreach (int s in new[] { -1, 1 }) T(NHMat.IcMermerBeyaz, s * 3.65f, 6.05f, f - 2, .14f, .9f, 1.8f, 2);
            T(NHMat.IcMermerKrem, 0, 15.5f, f - .55f, 9.2f, .35f, 1.9f, 2); T(NHMat.IcCini, 0, 14.4f, f - 1.18f, 7.4f, .9f, .1f, 1); T(NHMat.IcSiva, 0, 16.3f, f - .4f, 5, 1.4f, .8f, 3); T(NHMat.IcMermerKrem, 0, 17.1f, f - .4f, 5.6f, .22f, 1.2f, 2); Tabela("KADIKÖY ŞEHREMANETİ", 0, 16.3f, f - .84f, 4.4f); Tabela("TARİH EDEBİYAT SANAT KÜTÜPHANESİ", 0, 4.95f, f - 1.24f, 5);
            foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) { float x = s * (w * .5f - 1.4f), z = q * (d * .5f - 1.4f); T(NHMat.IcSiva, x, H + 1.4f, z, 2.6f, 2.8f, 2.6f, 3); T(NHMat.IcMermerKrem, x, H + 2.9f, z, 3, .3f, 3, 2); Kubbe(x, H + 3, z, 1.35f, 1.7f, NHCol.Lead); }
            for (int i = 0; i < 6; i++) T(NHMat.IcMermerBeyaz, 0, -.1f - i * .16f, f - 1.7f - i * .36f, 4.6f + i * .7f, .16f, 1.9f, 2, true); T(NHMat.IcMermerGri, 0, -3, f - 2.8f, 7, 4, 3, 3, true); m.Beam(NHMat.PaintChrome, V(0, 17.2f, f - .4f), V(0, 23, f - .4f), .1f, NHCol.Chrome); B(NHMat.Solid, .95f, 22.2f, f - .4f, 1.8f, 1.2f, .03f, NHCol.Red);
            Isik(V(0, 4, f - 6), new Color(1, .75f, .45f), 20, 8); Isik(V(0, 11, f - 6), new Color(1, .8f, .55f), 18, 6); m.Reset();
        }

        // ------------------------------------------------------------ KULELİ
        private static void Kuleli(NHLandmarks.Part p)
        {
            Yer y = kuleli; Bas(p, y); float w = y.en, d = y.derin; const float H = 15.5f; NHMat du = NHMat.IcSiva;
            T(du, 0, H * .5f, 0, w, H, d, 3.4f, true); T(NHMat.IcMermerGri, 0, -4.6f, 0, w + .6f, 11, d + .6f, 3, true); foreach (float q in new[] { 5.2f, 10.3f }) T(NHMat.IcMermerKrem, 0, q, 0, w + .35f, .28f, d + .35f, 2); T(NHMat.IcMermerKrem, 0, H, 0, w + 1.1f, .5f, d + 1.1f, 2); Cati(w + .8f, d + .8f, H + .25f, 4.2f, NHCol.Brick);
            Cepheler(w, d, (k, L, z) => { int n = Mathf.FloorToInt((L - 3) / 3.3f); float a = (L - 3) / n; for (int i = 0; i < n; i++) { float x = -(L - 3) * .5f + a * (i + .5f); if (k == 0 && Mathf.Abs(x) < 7.4f) continue; for (int r = 0; r < 3; r++) { float yy = .9f + r * 5.1f; bool l = (i * 7 + r * 3 + k) % 4 == 0; B(l ? NHMat.Lamp : NHMat.Paint, x, yy + 1.6f, z - .03f, 1.35f, 2.9f, .08f, l ? NHCol.Amber : NHCol.Navy); T(NHMat.IcMermerKrem, x, yy + 3.25f, z - .1f, 1.95f, .3f, .28f, 2); T(NHMat.IcMermerKrem, x, yy + .02f, z - .1f, 1.8f, .2f, .28f, 2); B(NHMat.Solid, x, yy + 1.6f, z - .09f, .08f, 2.9f, .05f, NHCol.White); B(NHMat.Solid, x, yy + 2, z - .09f, 1.35f, .08f, .05f, NHCol.White); } } });
            // Orta giriş: sütunlu, alınlıklı
            float f = -d * .5f; T(du, 0, 8.8f, f - .8f, 14.4f, 17.6f, 1.8f, 3.4f); for (int i = 0; i < 6; i++) { float x = -6 + i * 2.4f; m.Cylinder(NHMat.Solid, V(x, .3f, f - 2.4f), .45f, .38f, 9.6f, 16, NHCol.White); T(NHMat.IcMermerBeyaz, x, .15f, f - 2.4f, 1.15f, .4f, 1.15f, 2); T(NHMat.IcMermerBeyaz, x, 10, f - 2.4f, 1.05f, .35f, 1.05f, 2); } T(NHMat.IcMermerBeyaz, 0, 10.5f, f - 2, 14, .7f, 2.2f, 2); Pencere(0, .2f, 2.8f, 5, f - 1.72f, false, true, false); foreach (int s in new[] { -1, 1 }) { Pencere(s * 4.2f, 1, 1.7f, 3.8f, f - 1.72f, false, false, true); Pencere(s * 4.2f, 11.6f, 1.7f, 3.4f, f - 1.72f, false, false, true); } Pencere(0, 11.6f, 2, 3.8f, f - 1.72f, false, false, true); Tabela("KULELİ ASKERİ LİSESİ", 0, 10.5f, f - 3.2f, 11);
            m.Quad(NHMat.Solid, V(-7.8f, 17.6f, f - 1.9f), V(0, 21, f - 1.9f), V(0, 21, f - 1.9f), V(7.8f, 17.6f, f - 1.9f), NHCol.Cream); m.Quad(NHMat.Solid, V(-7.8f, 17.6f, 0), V(0, 21, 0), V(0, 21, f - 1.9f), V(-7.8f, 17.6f, f - 1.9f), NHCol.Brick); m.Quad(NHMat.Solid, V(7.8f, 17.6f, f - 1.9f), V(0, 21, f - 1.9f), V(0, 21, 0), V(7.8f, 17.6f, 0), NHCol.Brick); T(NHMat.IcMermerKrem, 0, 17.6f, f - .9f, 15.6f, .35f, 2.4f, 2);
            for (int i = 0; i < 5; i++) T(NHMat.IcMermerGri, 0, -.1f - i * .17f, f - 2.9f - i * .4f, 14.6f + i, .17f, 2, 2, true);
            // İki sivri külahlı kule
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * (w * .5f - 1), z = f + 1; m.Cylinder(NHMat.Solid, V(x, -8, z), 4.6f, 4.3f, 30.5f, 8, NHCol.Cream); c.Box(m.M, V(x, 8, z), V(8, 32, 8)); foreach (float q in new[] { 5.2f, 10.3f, 15.7f, 22.3f }) m.Cylinder(NHMat.Solid, V(x, q, z), 4.75f, 4.75f, .35f, 8, NHCol.White); m.Cylinder(NHMat.Solid, V(x, 22.6f, z), 5.1f, .1f, 13.5f, 8, NHCol.Lead); m.Beam(NHMat.PaintChrome, V(x, 35.6f, z), V(x, 39, z), .16f, NHCol.Yellow); m.Ellipsoid(NHMat.PaintChrome, V(x, 37, z), Vector3.one * .35f, 8, 6, NHCol.Yellow);
                for (int k = 0; k < 8; k++) { m.Set(kok * Matrix4x4.TRS(V(x, 0, z), Quaternion.Euler(0, 22.5f + k * 45, 0), Vector3.one)); foreach (float q in new[] { 1.2f, 6.4f, 11.6f, 17.2f }) { bool l = (k + (int)q) % 3 == 0; B(l ? NHMat.Lamp : NHMat.Paint, 0, q + 1.5f, -4.17f, 1, 2.8f, .1f, l ? NHCol.Amber : NHCol.Navy); T(NHMat.IcMermerKrem, 0, q + 3.1f, -4.2f, 1.5f, .25f, .3f, 2); } } m.Set(kok); Isik(V(x, 12, z - 9), new Color(1, .78f, .5f), 30, 8);
            }
            // Rıhtım, çim ve bayrak
            T(NHMat.IcMermerGri, 0, -.75f, f - 9, w + 6, .5f, 13, 3, true); T(NHMat.IcMermerGri, 0, -6, f - 9, w + 5.6f, 10, 12.6f, 4, true); for (int i = 0; i < 12; i++) { float x = -49 + i * 8.9f; if (Mathf.Abs(x) < 9) continue; B(NHMat.Solid, x, -.4f, f - 6.4f, 6.4f, .25f, 3.4f, NHCol.Leaf1); m.Cylinder(NHMat.PaintChrome, V(x, -.5f, f - 14.6f), .09f, .06f, 4.4f, 8, NHCol.Black); m.Ellipsoid(NHMat.Lamp, V(x, 4.1f, f - 14.6f), Vector3.one * .26f, 10, 8, NHCol.WarmWhite); }
            m.Beam(NHMat.PaintChrome, V(0, 21, f + 1), V(0, 31, f + 1), .16f, NHCol.Chrome); B(NHMat.Solid, 1.7f, 29.6f, f + 1, 3.3f, 2.2f, .04f, NHCol.Red); Isik(V(0, 6, f - 9), new Color(1, .8f, .55f), 26, 9); m.Reset();
        }

        // ------------------------------------------------------------ TOMBİLİ
        private static void TombiliKur(NHLandmarks.Part p)
        {
            NHWorld.Edge e = NHWorld.Nearest(tombiliYer.x, tombiliYer.y, 60, 0x7E, out _, out float s); Vector2 q = tombiliYer; float yaw = 0; if (e != null) { Vector3 a = e.At(s, out Vector3 d); Vector3 r = new Vector3(d.z, 0, -d.x).normalized; float yan = Vector3.Dot(new Vector3(q.x, 0, q.y) - a, r) >= 0 ? 1 : -1; Vector3 k = a + r * yan * (e.w * .5f + Mathf.Max(1.8f, e.Walk - .4f)); q = new Vector2(k.x, k.z); yaw = Mathf.Atan2(r.x * yan, r.z * yan) * Mathf.Rad2Deg; }
            float y = Mathf.Max(NHWorld.HeightAt(q.x, q.y), NHWorld.SurfaceY(q.x, q.y)); TombiliP = new Vector3(q.x, y, q.y); tombiliYaw = yaw; m = p.m; c = p.c; kok = Matrix4x4.TRS(TombiliP, Quaternion.Euler(0, yaw, 0), Vector3.one * 1.15f); m.Set(kok);
            T(NHMat.IcMermerGri, 0, .06f, .1f, 1.7f, .16f, 1.1f, 1.4f, true); T(NHMat.IcMermerGri, .47f, .22f, .15f, .55f, .3f, .8f, 1.4f, true);
            Tabela("TOMBİLİ", .47f, .2f, -.29f, .5f); Isik(V(0, 2.4f, -1.2f), new Color(1, .8f, .55f), 6, 2); m.Reset();
        }
        public static float TombiliYaw => tombiliYaw;
        /// <summary>Bronz heykel hazır modeldir (betik/tombili.py); açılışta yerine konur.</summary>
        public static void Heykel(Transform k) { NHMob.Koy(new NHMob { ad = "tombili", p = TombiliP + Quaternion.Euler(0, tombiliYaw, 0) * new Vector3(-.12f, .16f, .05f), yaw = tombiliYaw + 180, s = 1.1f, carp = true }, k); }
    }
}
