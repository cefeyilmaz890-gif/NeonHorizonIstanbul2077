using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>City's İstanbul: düz, dar ve uzun, cam beşik çatılı alışveriş sokağı; önünde meydan. (Optimum geniş, burası ince uzun.)</summary>
    public partial class NHVenueBuild
    {
        // Doku/City.png (4096x2048) içindeki resimler: x, y, en, boy (üstten). Çizen: BLENDER_ASSETS/betik/city_doku.py
        private static readonly RectInt[] CityRes = {
            new RectInt(0, 0, 1024, 448), new RectInt(1024, 0, 1024, 768), new RectInt(2048, 0, 640, 896), new RectInt(2688, 0, 320, 1024), new RectInt(3008, 0, 320, 1024), new RectInt(3328, 0, 512, 1024), new RectInt(3328, 1024, 512, 640), new RectInt(0, 1024, 2048, 256),
            new RectInt(0, 1280, 1024, 192), new RectInt(1024, 1280, 1024, 192), new RectInt(0, 1472, 1024, 192), new RectInt(1024, 1472, 1024, 128),
            new RectInt(0, 1664, 512, 128), new RectInt(512, 1664, 512, 128), new RectInt(1024, 1664, 512, 128), new RectInt(1536, 1664, 512, 128), new RectInt(2048, 1664, 512, 128), new RectInt(2560, 1664, 512, 128), new RectInt(3072, 1664, 512, 128), new RectInt(3584, 1664, 512, 128),
            new RectInt(2048, 1024, 640, 640), new RectInt(2688, 1024, 640, 640) };
        private const int CLogo = 0, CHero = 1, CRehber = 2, CBayrak = 3, CPortre = 5, CPortre2 = 6, CYon = 7, CCey = 8, CAse = 9, CStar = 10, CSerit = 11, CYemek = 12, CSinema = 13, CSpor = 14, CEspor = 15, CTekno = 16, CKafe = 17, CModa = 18, COtopark = 19, CDna = 20, CDron = 21;
        private void Cty(NHMeshBuilder b, int i, Vector3 c, float w, float yaw = 0) => Resim(b, NHMat.IcCity, CityRes[i], 4096, 2048, c, w, yaw);
        /// <summary>Siyah kasalı, iki yüzü de resimli ışıklı pano.</summary>
        private void Pano(NHMeshBuilder b, int i, Vector3 c, float w, float yaw, bool cift)
        {
            float h = w * CityRes[i].height / CityRes[i].width; Matrix4x4 e = b.M; b.Set(e * Matrix4x4.TRS(c, Quaternion.Euler(0, yaw, 0), Vector3.one)); b.Box(NHMat.Paint, Vector3.zero, V(w + .16f, h + .16f, .14f), NHCol.Black, true); Cty(b, i, V(0, 0, -.08f), w); if (cift) Cty(b, i, V(0, 0, .08f), w, 180); b.Set(e);
        }
        private void Pembe(NHMeshBuilder b, float x, float y, float z, float boy, int tur, NHCol c)
        {
            if (NHAgac.Hazir) { NHAgac.Bas(b == inn ? Yesil(b) : b, V(x, y - .05f, z), boy, tur == 2 ? 2 : 1, true); return; } string ad = "Agac_" + tur; if (!NHBlend.Has(ad)) return; Matrix4x4 e = b.M; b.Set(e * Matrix4x4.TRS(V(x, y, z), Quaternion.Euler(0, x * 37, 0), Vector3.one * boy)); NHBlend.Stamp(b, ad, c); b.Set(e);
        }
        private NHMeshBuilder yesil;
        /// <summary>Bitkilerin gölge düşürmeyen ortak parçası.</summary>
        private NHMeshBuilder Yesil(NHMeshBuilder b) { if (yesil == null) parca.Add(yesil = new NHMeshBuilder()); yesil.Set(b.M); return yesil; }
        /// <summary>Kenardan sarkan sarmaşık: üstte küçük çalı, aşağı doğru incelen yaprak demetleri.</summary>
        private void Sarkan(NHMeshBuilder b, Vector3 p, int yon, float boy)
        {
            if (!NHAgac.Hazir) { b.Ellipsoid(NHMat.Solid, p, V(.4f, .2f, .2f), 7, 4, NHCol.Leaf2); return; } b = Yesil(b); NHAgac.Cali(b, p + V(0, -.12f, 0), .4f, .4f, 7); int n = Mathf.Max(2, Mathf.RoundToInt(boy / .24f)); for (int k = 0; k < n; k++) { float t = (k + 1f) / n; NHAgac.Cali(b, p + V(Mathf.Sin(k * 2.3f + p.x * 5) * .13f, -.2f - t * boy, yon * .07f), Mathf.Lerp(.24f, .11f, t), .36f, 4); }
        }
        /// <summary>Altı ışıklı çiçeklik; ortasında ağaç olabilir.</summary>
        private void Ciceklik(NHMeshBuilder b, float x, float z, float w, float d, float h, NHCol isik, float agac = 0, int tur = 1)
        {
            Tex(b, NHMat.IcMermerSiyah, V(x, h * .5f + .04f, z), V(w, h, d), 1.6f); b.Box(NHMat.Neon, V(x, .09f, z), V(w + .04f, .05f, d + .04f), isik, true); int n = Mathf.Max(2, Mathf.RoundToInt(w * d * 1.4f)); for (int i = 0; i < n; i++) { float a = i * 2.4f, q = Mathf.Sqrt((i + .5f) / n) * .42f; if (i % 5 != 0 && NHAgac.Hazir) NHAgac.Cali(Yesil(b), V(x + Mathf.Cos(a) * q * w, h - .02f, z + Mathf.Sin(a) * q * d), .36f, .5f, 9); else b.Ellipsoid(NHMat.Solid, V(x + Mathf.Cos(a) * q * w, h + .12f, z + Mathf.Sin(a) * q * d), V(.34f, .3f, .34f), 8, 5, i % 5 == 0 ? NHCol.Magenta : i % 2 == 0 ? NHCol.Leaf1 : NHCol.Leaf2); }
            if (agac > 0) Pembe(b, x, h, z, agac, tur, NHCol.Pink);
        }
        private void Semsiye(NHMeshBuilder b, float x, float y, float z, NHCol c)
        {
            b.Cylinder(NHMat.PaintChrome, V(x, y, z), .035f, .035f, 2.5f, 8, NHCol.Chrome); b.Cylinder(NHMat.PaintMatte, V(x, y + 2.15f, z), 1.5f, .06f, .42f, 8, c); b.Lathe(NHMat.Neon, V(x, y + 2.13f, z), new[] { new Vector2(1.48f, 0), new Vector2(1.52f, .02f), new Vector2(1.48f, .04f) }, 8, NHCol.Green);
        }

        private void CitysIc()
        {
            const float H = OptH, ZF = -20, ZR = -4, gf = -16.4f, gr = -7.6f, cz = -12, X = 75, ust = 10.2f, mah = 15.2f; const NHCol n = NHCol.Green;
            avm = true; avmOrta = W(V(0, 0, cz)); avmYaw = YawW(0); avmBoy = V(X - .4f, 14, 26);

            // ---------------- KABUK
            // Zemin: koyu parlak taş, boydan boya iki ışık hattı
            Tex(inn, NHMat.IcMermerGri, V(0, .035f, cz), V(X * 2 - .4f, .03f, ZR - ZF), 3.2f); Tex(inn, NHMat.IcMermerGri, V(0, .035f, -29), V(16, .03f, 18), 3.2f); foreach (float z in new[] { gf, gr }) { Kap(NHMat.IcMermerSiyah, 0, .055f, z, X * 2 - .6f, .02f, .5f, 2); I(NHMat.Neon, V(0, .068f, z), V(X * 2 - 1, .012f, .06f), n); } foreach (int s in new[] { -1, 1 }) I(NHMat.Neon, V(s * 5, .06f, -29), V(.06f, .012f, 17.6f), n);
            // Yan duvarlar, arka blok, düz çatılar
            foreach (int s in new[] { -1, 1 }) { Tex(ext, NHMat.IcSiva, V(s * (X - .15f), 5.2f, -26.5f), V(.3f, 10.4f, 13), 4); Tex(ext, NHMat.IcSiva, V(s * (X - .15f), 5.2f, 2), V(.3f, 10.4f, 12), 4); }
            Facade(NHMat.FacadeOffice, X * 2, 32, 0, 10.7f, 0, 24); col.Box(ext.M, V(0, 5.3f, 24.2f), V(X * 2, 10.6f, 31.6f)); Tex(ext, NHMat.Concrete, V(0, 10.45f, 18), V(X * 2, .5f, 44), 6); Tex(ext, NHMat.Concrete, V(0, 10.45f, -26.5f), V(X * 2, .5f, 13), 6);
            // Cam beşik çatı: siyah ızgara, mahya boyunca yeşil neon
            foreach (int s in new[] { -1, 1 })
            {
                float ze = s < 0 ? ZF : ZR; Vector3 P(float x, float t) => V(x, Mathf.Lerp(ust + .5f, mah, t), Mathf.Lerp(ze, cz, t)); Color32 cam = new Color32(9, 16, 18, 255); for (int k = 0; k < 10; k++) { float a = -X + k * 15, b = a + 15; ext.GlowQuad(P(a, 0), P(a, 1), P(b, 1), P(b, 0), 3, cam); ext.GlowQuad(P(b, 0), P(b, 1), P(a, 1), P(a, 0), 3, cam); }
                for (int k = 0; k <= 50; k++) { float x = -X + k * 3; bool ana = k % 5 == 0; ext.Beam(NHMat.Paint, P(x, 0), P(x, 1), ana ? .24f : .08f, NHCol.Black); if (ana && k > 0 && k < 50) ext.Beam(NHMat.Neon, P(x, 0) + V(0, -.16f, 0), P(x, 1) + V(0, -.16f, 0), .05f, k % 2 == 0 ? n : NHCol.Magenta); } for (int k = 1; k < 4; k++) ext.Beam(NHMat.Paint, P(-X, k * .25f), P(X, k * .25f), .08f, NHCol.Black);
                ext.Box(NHMat.Paint, V(0, ust + .3f, ze), V(X * 2, .7f, .3f), NHCol.Black, true); inn.Box(NHMat.Neon, V(0, ust, ze - s * .18f), V(X * 2 - 1, .06f, .04f), n, true);
                // Sokağın iki ucu: boydan cam
                float u = s * X; ext.GlowQuad(V(u, 0, ZF), V(u, ust, ZF), V(u, ust, ZR), V(u, 0, ZR), 3, cam); ext.GlowQuad(V(u, 0, ZR), V(u, ust, ZR), V(u, ust, ZF), V(u, 0, ZF), 3, cam); col.Box(ext.M, V(u, 5, cz), V(.3f, 10, 16)); for (int k = 0; k <= 6; k++) { float z = Mathf.Lerp(ZF, ZR, k / 6f), y = Mathf.Lerp(ust + .5f, mah, 1 - Mathf.Abs(k - 3) / 3f); ext.Beam(NHMat.Paint, V(u, 0, z), V(u, y, z), .14f, NHCol.Black); } foreach (float y in new[] { .1f, 3.4f, 6.8f, ust }) ext.Beam(NHMat.Paint, V(u, y, ZF), V(u, y, ZR), .14f, NHCol.Black);
                Yol(ext, NHMat.Neon, new[] { V(u + s * .12f, ust + .5f, ZF), V(u + s * .12f, mah, cz), V(u + s * .12f, ust + .5f, ZR) }, .12f, n); Cty(ext, CLogo, V(u + s * .2f, 8.4f, cz), 7, s < 0 ? 90 : 270);
            }
            ext.Beam(NHMat.Paint, V(-X, mah, cz), V(X, mah, cz), .34f, NHCol.Black); ext.Beam(NHMat.Neon, V(-X + .5f, mah - .22f, cz), V(X - .5f, mah - .22f, cz), .07f, n);

            // Üst kat döşemeleri: iki yanda ince galeri, dükkân odaları, iki köprü
            void Dos(float x0, float x1, float z0, float z1) { float x = (x0 + x1) * .5f, z = (z0 + z1) * .5f, a = x1 - x0, b = z1 - z0; Tex(inn, NHMat.Concrete, V(x, H - .17f, z), V(a, .3f, b), 4); Kap(NHMat.IcMermerGri, x, H, z, a, .04f, b, 3.2f); I(NHMat.PaintMatte, V(x, H - .34f, z), V(a, .05f, b), NHCol.DarkGrey); }
            Dos(-62, 62, ZF, gf); Dos(-62, 62, gr, ZR); Dos(-52, 52, ZR, 8); foreach (int s in new[] { -1, 1 }) { Dos(s < 0 ? -52 : 10, s < 0 ? -10 : 52, -32.7f, ZF); Dos(s * 22 - 1.6f, s * 22 + 1.6f, gf, gr); }
            // Cam korkuluk, tepesinde yeşil çizgi; istenirse kenarından bitki sarkar
            void Kork(float x0, float z0, float x1, float z1, int bitki)
            {
                Vector3 a = V(x0, H - .2f, z0), b = V(x1, H - .2f, z1), y0 = V(0, .24f, 0), y1 = V(0, 1.24f, 0); float l = (b - a).magnitude; if (l < .1f) return; Cam(a + y0, a + y1, b + y1, b + y0); inn.Beam(NHMat.Paint, a + y1, b + y1, .08f, NHCol.Black); inn.Beam(NHMat.Neon, a + V(0, -.02f, 0), b + V(0, -.02f, 0), .06f, n); inn.Beam(NHMat.Paint, a, b, .4f, NHCol.Black); int dk = Mathf.Max(1, Mathf.RoundToInt(l / 2.6f)); for (int k = 0; k <= dk; k++) { Vector3 q = Vector3.Lerp(a, b, k / (float)dk); inn.Beam(NHMat.Paint, q + y0, q + y1, .05f, NHCol.Black); }
                col.Box(inn.M, (a + b) * .5f + V(0, 1, 0), V(Mathf.Abs(x1 - x0) + .16f, 1.7f, Mathf.Abs(z1 - z0) + .16f)); if (bitki == 0) return; int m = Mathf.RoundToInt(l / .8f); for (int k = 0; k < m; k++) { if (k % 9 > 5) continue; float t = (k + .5f) / m, sar = .3f + (k * 7 % 5) * .13f; Vector3 q = Vector3.Lerp(a, b, t) + V(0, .1f, bitki * .22f); Sarkan(inn, q, bitki, sar); }
            }
            foreach (int f in new[] { -1, 1 }) { float z = f < 0 ? gf : gr; Kork(-62, z, -23.6f, z, -f); Kork(-20.4f, z, 20.4f, z, -f); Kork(23.6f, z, 62, z, -f); foreach (int s in new[] { -1, 1 }) Kork(s * 62, f < 0 ? ZF : gr, s * 62, f < 0 ? gf : ZR, 0); }
            Kork(-10, ZF, 10, ZF, -1);
            // Köprüler ve sokak boyunca çıkan yürüyen merdivenler
            foreach (int s in new[] { -1, 1 })
            {
                float ic = s * 20.4f, dis = s * 23.6f; Kork(ic, gf, ic, gr, 0); Kork(dis, gf, dis, cz - 1.25f, 0); Kork(dis, cz + 1.25f, dis, gr, 0); Matrix4x4 e = inn.M; inn.Set(e * Matrix4x4.TRS(V(s * 34, 0, cz), Quaternion.Euler(0, -s * 90, 0), Vector3.one)); Merdiven(0, 0, 10.4f); inn.Set(e);
                Pano(inn, CLogo, V(ic - s * .1f, H - .75f, cz), 3.6f, s < 0 ? 270 : 90, false); I(NHMat.Paint, V(s * 22, H + 4.4f, cz), V(.5f, .5f, 8.8f), NHCol.Black); Pano(inn, CSerit, V(s * 22, H + 3.7f, cz), 7.4f, 90, true);
            }
            // Dükkân sıralarının üstündeki siyah bantlar (tavan boşluğu görünmesin)
            foreach (float z in new[] { ZF - .15f, ZR + .15f }) foreach (int s in new[] { -1, 1 }) { float a = z < cz ? 10 : 0; I(NHMat.Paint, V(s * (a + 52) * .5f, H - .45f, z), V(52 - a, .5f, .3f), NHCol.Black); I(NHMat.Paint, V(s * (a + X) * .5f, 9.65f, z), V(X - a, 1.4f, .3f), NHCol.Black); }
            // Uçtaki dükkânsız duvarlar: taş kaplama, LED afiş, saksı, bank
            foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 })
            {
                float z = f < 0 ? ZF - .15f : ZR + .15f; Tex(inn, NHMat.IcMermerSiyah, V(s * 63.5f, 4.5f, z), V(23, 9, .3f), 3); Pano(inn, CBayrak + (s > 0 ? 1 : 0), V(s * 71, 5.2f, z - f * .24f), 2.2f, f < 0 ? 180 : 0, false); for (int k = 0; k < 3; k++) I(NHMat.Neon, V(s * (67 + k * .5f), 4.6f, z - f * .17f), V(.05f, 8.4f, .03f), k == 1 ? NHCol.Magenta : n);
                Ciceklik(inn, s * 71, f < 0 ? -18.6f : -5.4f, 5, 1.1f, .6f, n); if (f < 0) { Pano(inn, s < 0 ? CPortre2 : CPortre, V(s * 58, s < 0 ? 2.2f : 2.5f, z + .24f), 2.2f, 180, false); Mob(s < 0 ? "otomat_k" : "otomat_m", s * 54, .06f, -19.3f, 0, 1); }
            }
            Pano(inn, COtopark, V(60, 3.4f, -4.25f), 4, 0, false); I(NHMat.PaintMatte, V(60, 1.4f, -4.2f), V(2.4f, 2.8f, .2f), NHCol.Lead); I(NHMat.Neon, V(60, 2.85f, -4.32f), V(2.5f, .05f, .04f), NHCol.Cyan);

            // ---------------- GİRİŞ
            foreach (int s in new[] { -1, 1 }) { Tex(inn, NHMat.IcMermerSiyah, V(s * 9, 5.1f, -29), V(2, 10.2f, 18), 3); for (int k = 0; k < 5; k++) Yol(inn, NHMat.Neon, new[] { V(s * 7.96f, .2f, -36 + k * 3.4f), V(s * 7.96f, 6 + k * .7f, -36 + k * 3.4f), V(s * 7.96f, 6.8f + k * .7f, -35 + k * 3.4f) }, .05f, n); Pano(inn, s < 0 ? CRehber : CPortre, V(s * 7.86f, 2.3f, -24.5f), s < 0 ? 2.3f : 1.9f, s < 0 ? 270 : 90, false); }
            I(NHMat.Paint, V(0, 10.1f, -29), V(16, .2f, 18), NHCol.Black); for (int k = 0; k < 7; k++) I(NHMat.Neon, V(-6 + k * 2, 9.97f, -29), V(.09f, .04f, 17), n);
            Glass(-8, 8, 0, 7.6f, -38, NHCol.Black, -4.5f, 0, 4.5f); Danisma(0, -25.5f);

            // ---------------- DÜKKÂNLAR (yaw 0: kuzey sırası, 180: meydan sırası)
            void D(float x, bool on, int kat, string ad, string menu, string tur, int resim = -1) { float z = on ? ZF - 6 : ZR + 6, o = on ? 1 : -1, y = kat * H; Dukkan(x, y, z, on ? 180 : 0, 13.8f, 12, ad, menu, tur, n); if (resim >= 0) Pano(inn, resim, V(x, y + 3.66f, (on ? ZF : ZR) + o * .16f), resim < CYemek ? 5.6f : 3.6f, on ? 180 : 0, false); foreach (int s in new[] { -1, 1 }) { float u = x + s * 6.86f; I(NHMat.IcMermerSiyah, V(u, y + 2.1f, (on ? ZF : ZR) + o * .12f), V(.34f, 4.2f, .5f), NHCol.White); I(NHMat.Neon, V(u, y + 2.1f, (on ? ZF : ZR) + o * .39f), V(.05f, 4, .03f), n); } }
            D(-45, false, 0, "", "giyim", "giyim", CModa); D(-31, false, 0, "KİTAP & PLAK", "tekno", "kitap"); D(-17, false, 0, "", "tekno", "tekno", CStar); D(31, false, 0, "AYAKKABI SARAYI", "giyim", "ayakkabi"); D(45, false, 0, "MARKET", "market", "market");
            D(-45, true, 0, "KUAFÖR", "", "kuafor"); D(-31, true, 0, "", "kahve", "kafe", CKafe); D(-17, true, 0, "MODA BUTİK", "giyim", "giyim"); D(17, true, 0, "TATLICI", "tatli", "kafe"); D(31, true, 0, "ECZANE", "market", "eczane"); D(45, true, 0, "OYUNCAKÇI", "tekno", "oyuncak");
            D(-31, true, 1, "", "giyim", "giyim", CModa); D(-17, true, 1, "TEKNO MARKET", "tekno", "tekno"); D(17, true, 1, "KİTAP & PLAK", "tekno", "kitap"); D(31, true, 1, "AYAKKABI SARAYI", "giyim", "ayakkabi"); D(17, false, 1, "", "tekno", "oyun", CEspor); D(31, false, 1, "", "", "spor", CSpor);
            Ceybiotech(); Asedefense(); CitysUst();

            // ---------------- ORTA SOKAK: pembe ağaçlar, şemsiyeli masalar, ışıklı banklar
            foreach (int s in new[] { -1, 1 })
            {
                foreach (float x in new[] { 40.5f, 53, 66 }) { Ciceklik(inn, s * x, cz, 2.6f, 2.6f, .55f, NHCol.Magenta, 4.4f, x > 50 ? 1 : 2); foreach (int q in new[] { -1, 1 }) { Kap(NHMat.IcMese, s * x, .47f, cz + q * 1.75f, 2.8f, .08f, .5f, 1.2f, true); I(NHMat.Neon, V(s * x, .38f, cz + q * 1.75f), V(2.6f, .05f, .3f), n); I(NHMat.Paint, V(s * x, .2f, cz + q * 1.75f), V(2.2f, .34f, .3f), NHCol.Black); } }
                foreach (float x in new[] { 46.8f, 59.5f }) { Semsiye(inn, s * x, .05f, cz, NHCol.Cream); Mob("round_wooden_table_02", s * x, .06f, cz, 0, 1); for (int k = 0; k < 3; k++) { float a = k * 2.094f + .5f; Mob("dining_chair_02", s * x + Mathf.Sin(a) * 1.05f, .06f, cz + Mathf.Cos(a) * 1.05f, k * 120 + 208, 1, false); if (k != (s > 0 ? 1 : 2)) Who(V(s * x + Mathf.Sin(a) * .98f, .07f, cz + Mathf.Cos(a) * .98f), k * 120 + 208, 1); } }
                Who(V(s * 40, .06f, cz - 1.75f), 180, 1); Who(V(s * 53.6f, .06f, cz + 1.75f), 0, 1); Ciceklik(inn, s * 14.5f, cz, 3.4f, 1.6f, .55f, n, 3.6f, 2); Mob("holo_pano", s * 9.5f, .06f, cz, s * 90, .85f); Mob("geri_donusum", s * 37.2f, .06f, -17.6f, 180, .85f);
            }
            for (int k = 0; k < 12; k++) Who(V(-58 + k * 10.6f, .06f, k % 2 == 0 ? -18 : -6), k % 2 == 0 ? 90 : 270, k % 3 == 1 ? 0 : 3); for (int k = 0; k < 7; k++) Who(V(-48 + k * 16, H + .04f, k % 2 == 0 ? -17.2f : -6.6f), k % 2 == 0 ? 0 : 180, 0);
            // Asılı ışıklı kuşlar ve fenerler
            for (int k = 0; k < 14; k++)
            {
                float x = -58 + k * 8.9f, y = 9.4f + (k * 5 % 4) * .8f, z = cz + Mathf.Sin(k * 1.9f) * 2.6f, yon = k * 47 * Mathf.Deg2Rad, kan = 1.05f + k % 3 * .2f; Vector3 c = V(x, y, z), on = V(Mathf.Sin(yon), 0, Mathf.Cos(yon)), yan = V(on.z, 0, -on.x); NHCol kc = k % 3 == 0 ? NHCol.Cyan : k % 3 == 1 ? n : NHCol.WarmWhite; Yol(inn, NHMat.Neon, new[] { c - on * .65f + V(0, .08f, 0), c, c + on * .4f + V(0, .1f, 0), c + on * .62f + V(0, .04f, 0) }, .06f, kc);
                foreach (int s in new[] { -1, 1 }) { Vector3 uc = c + yan * (s * kan) + V(0, .55f, 0) - on * .3f, orta = c + yan * (s * kan * .5f) + V(0, .5f, 0) + on * .15f; Yol(inn, NHMat.Neon, new[] { c + on * .2f, orta, uc, c + yan * (s * kan * .4f) - on * .28f + V(0, .1f, 0), c - on * .3f }, .035f, kc); Yol(inn, NHMat.Neon, new[] { orta, c + yan * (s * kan * .4f) - on * .28f + V(0, .1f, 0) }, .02f, kc); } inn.Beam(NHMat.Paint, c, V(x, mah - Mathf.Abs(z - cz) * .56f, z), .012f, NHCol.Black);
            }
            for (int k = 0; k < 10; k++) { float x = -54 + k * 12, z = cz + (k % 2 == 0 ? -3 : 3); inn.Lathe(NHMat.Lamp, V(x, 7.6f, z), new[] { new Vector2(.12f, 0), new Vector2(.32f, .18f), new Vector2(.32f, .5f), new Vector2(.12f, .68f) }, 10, NHCol.WarmWhite); inn.Beam(NHMat.Paint, V(x, 8.2f, z), V(x, 13.2f, z), .015f, NHCol.Black); }
            Color yes = new Color(.55f, 1f, .75f), sic = new Color(1f, .86f, .68f); foreach (float x in new[] { -64, -46, -28, -10, 10, 28, 46, 64 }) Light(V(x, 7.4f, cz), Mathf.Abs(x) > 40 ? yes : sic, 24, 7); Light(V(0, 6, -29), yes, 17, 12);
            CitysMeydan();
        }

        /// <summary>CEYBIOTECH: biyoteknoloji ve implant mağazası; ortada cam tüpte dönen DNA.</summary>
        private void Ceybiotech()
        {
            const float z = 2, a = 10, b = 6; const NHCol n = NHCol.Green; Kap(NHMat.IcMermerBeyaz, 0, .07f, z, 19.7f, .03f, 12, 2.6f); foreach (int s in new[] { -1, 1 }) I(NHMat.PaintMatte, V(s * (a - .1f), 2.1f, z), V(.2f, 4.2f, 12), NHCol.White, true); I(NHMat.Paint, V(0, 2.1f, z + b - .12f), V(19.6f, 4.2f, .1f), NHCol.Black, true); I(NHMat.PaintMatte, V(0, 4.17f, z), V(19.6f, .08f, 12), NHCol.White);
            foreach (int s in new[] { -1, 1 }) { float c = s * 6; Cam(V(c - 3.9f, .24f, -4), V(c - 3.9f, 3.2f, -4), V(c + 3.9f, 3.2f, -4), V(c + 3.9f, .24f, -4)); col.Box(inn.M, V(c, 1.6f, -4), V(7.8f, 3.2f, .15f)); I(NHMat.Neon, V(s * 2.05f, 1.6f, -4.1f), V(.06f, 3.2f, .06f), n); I(NHMat.Paint, V(c, .14f, -4), V(7.8f, .2f, .2f), NHCol.Black); } I(NHMat.Paint, V(0, 3.75f, -4), V(20, 1.1f, .34f), NHCol.Black); Cty(inn, CCey, V(0, 3.76f, -4.2f), 6);
            // DNA tüpü
            inn.Cylinder(NHMat.Paint, V(0, .05f, z), 1.2f, 1.1f, .4f, 32, NHCol.Black); inn.Lathe(NHMat.Neon, V(0, .4f, z), new[] { new Vector2(1.1f, 0), new Vector2(1.14f, .03f), new Vector2(1.1f, .06f) }, 32, n); inn.Cylinder(NHMat.Paint, V(0, 3.8f, z), 1.1f, 1.2f, .34f, 32, NHCol.Black); col.Box(inn.M, V(0, 2, z), V(2, 4, 2)); List<Vector3> h1 = new List<Vector3>(), h2 = new List<Vector3>(); for (int k = 0; k <= 34; k++) { float t = k * .33f; Vector3 o = V(Mathf.Cos(t) * .62f, 0, Mathf.Sin(t) * .62f), c = V(0, .6f + k * .092f, z); h1.Add(c + o); h2.Add(c - o); if (k % 2 == 0) { inn.Beam(NHMat.Neon, c - o, c + o, .022f, k % 4 == 0 ? NHCol.Cyan : NHCol.WarmWhite); foreach (int s in new[] { -1, 1 }) inn.Ellipsoid(NHMat.Neon, c + o * s, V(.07f, .07f, .07f), 7, 5, n); } } Yol(inn, NHMat.Neon, h1, .05f, n); Yol(inn, NHMat.Neon, h2, .05f, n); for (int k = 0; k < 8; k++) { float t = k * Mathf.PI / 4, u = t + Mathf.PI / 4; Cam(V(Mathf.Cos(t), .45f, z + Mathf.Sin(t)), V(Mathf.Cos(t), 3.8f, z + Mathf.Sin(t)), V(Mathf.Cos(u), 3.8f, z + Mathf.Sin(u)), V(Mathf.Cos(u), .45f, z + Mathf.Sin(u))); }
            // Tezgâh, muayene koltukları, implant vitrinleri
            Kap(NHMat.IcMermerSiyah, 0, .57f, z + 3.7f, 5, 1, .8f, 1.6f, true); I(NHMat.PaintMatte, V(0, 1.1f, z + 3.7f), V(5.2f, .06f, .95f), NHCol.White); I(NHMat.Neon, V(0, .12f, z + 3.28f), V(5, .05f, .03f), n); Who(V(0, .08f, z + 4.7f), 180, 4); Do(V(0, 0, z + 2.6f), "[E] Ürünlere bak", "menu", "tekno", 2.4f); Pano(inn, CDna, V(-6, 2.2f, z + b - .26f), 3, 0, false); Pano(inn, CDna, V(6, 2.2f, z + b - .26f), 3, 0, false); Cty(inn, CCey, V(0, 2.9f, z + b - .2f), 5);
            foreach (int s in new[] { -1, 1 }) { Mob("vitrin_boy", s * 9.2f, .08f, z - 3, -s * 90, 1); Mob("vitrin_boy", s * 9.2f, .08f, z - 1, -s * 90, 1); Mob("barbershopchair_01", s * 6.4f, .08f, z + 1.6f, s * 150, 1); Mob("medical_box", s * 1.8f, 1.13f, z + 3.7f, 20, 1, false); Mob("potted_plant_04", s * 9, .08f, z + 4.6f, 0, 1); Who(V(s * 3.4f, .08f, z - 2.6f), s * -40, 0); foreach (float x in new[] { 3, 7 }) I(NHMat.Lamp, V(s * x, 4.1f, z), V(.16f, .04f, 9), NHCol.White); } Light(V(-5, 3, z), new Color(.8f, 1f, .92f), 14, 6); Light(V(5, 3, z), new Color(.8f, 1f, .92f), 14, 6);
        }
        /// <summary>ASEDEFENSE: turuncu-siyah savunma ve dron mağazası; dronlar tavandan asılı.</summary>
        private void Asedefense()
        {
            const float x0 = 17, z = 2; const NHCol n = NHCol.Orange; Kap(NHMat.IcLinolyum, x0, .07f, z, 13.7f, .03f, 12, 2); foreach (int s in new[] { -1, 1 }) { I(NHMat.PaintMatte, V(x0 + s * 6.9f, 2.1f, z), V(.2f, 4.2f, 12), NHCol.DarkGrey, true); float c = x0 + s * 4.3f; Cam(V(c - 2.5f, .24f, -4), V(c - 2.5f, 3.2f, -4), V(c + 2.5f, 3.2f, -4), V(c + 2.5f, .24f, -4)); col.Box(inn.M, V(c, 1.6f, -4), V(5, 3.2f, .15f)); Yol(inn, NHMat.Neon, new[] { V(x0 + s * 1.75f, .1f, -4.12f), V(x0 + s * 1.75f, 2.9f, -4.12f), V(x0 + s * 1.3f, 3.2f, -4.12f) }, .06f, n); I(NHMat.Paint, V(c, .14f, -4), V(5, .2f, .2f), NHCol.Black); for (int k = 0; k < 3; k++) I(NHMat.Neon, V(x0 + s * 6.78f, .9f + k * 1.1f, z), V(.03f, .05f, 11), n); }
            I(NHMat.Paint, V(x0, 2.1f, z + 5.88f), V(13.6f, 4.2f, .1f), NHCol.Black, true); I(NHMat.PaintMatte, V(x0, 4.17f, z), V(13.6f, .08f, 12), NHCol.Black); I(NHMat.Paint, V(x0, 3.75f, -4), V(14, 1.1f, .34f), NHCol.Black); Cty(inn, CAse, V(x0, 3.76f, -4.2f), 6); Pano(inn, CDron, V(x0 - 3.6f, 2.2f, z + 5.74f), 3, 0, false); Pano(inn, CDron, V(x0 + 3.6f, 2.2f, z + 5.74f), 3, 0, false);
            void Dron(Vector3 c, float s, float yaw) { Matrix4x4 e = inn.M; inn.Set(e * Matrix4x4.TRS(c, Quaternion.Euler(0, yaw, 0), Vector3.one * s)); inn.Ellipsoid(NHMat.Paint, Vector3.zero, V(.3f, .13f, .42f), 14, 8, NHCol.Black); inn.Ellipsoid(NHMat.Neon, V(0, -.02f, .36f), V(.07f, .06f, .07f), 8, 6, n); I(NHMat.Paint, V(0, -.16f, 0), V(.22f, .12f, .4f), NHCol.Orange); foreach (int p in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) { Vector3 u = V(p * .62f, .08f, q * .6f); inn.Beam(NHMat.Paint, V(p * .15f, .02f, q * .2f), u, .06f, NHCol.DarkGrey); inn.Cylinder(NHMat.Paint, u - V(0, .05f, 0), .06f, .05f, .12f, 10, NHCol.Black); inn.Lathe(NHMat.Paint, u, new[] { new Vector2(.34f, -.03f), new Vector2(.37f, 0), new Vector2(.34f, .03f) }, 18, NHCol.Orange); inn.Beam(NHMat.PaintMatte, u + V(-.32f, .07f, .05f), u + V(.32f, .07f, -.05f), .035f, NHCol.LightGrey); } inn.Set(e); }
            Dron(V(x0 - 3.4f, 2.9f, z - 2), 1.2f, 160); Dron(V(x0 + 3.2f, 3.1f, z - .6f), 1.1f, 205); Dron(V(x0, 2.8f, z + 1.2f), 1.5f, 180); foreach (int s in new[] { -1, 1 }) { Kap(NHMat.IcMermerSiyah, x0 + s * 3.4f, .5f, z - 1.6f, 1.8f, .86f, 1.8f, 1.4f, true); I(NHMat.Neon, V(x0 + s * 3.4f, .12f, z - 1.6f), V(1.84f, .05f, 1.84f), n); Dron(V(x0 + s * 3.4f, 1.24f, z - 1.6f), .9f, 180 + s * 30); Mob("vitrin_masa", x0 + s * 5.7f, .08f, z + 2.4f, -s * 90, 1); I(NHMat.Lamp, V(x0 + s * 3.4f, 4.1f, z), V(.12f, .04f, 10), NHCol.WarmWhite); }
            Kap(NHMat.IcMermerSiyah, x0, .57f, z + 3.9f, 4, 1, .8f, 1.6f, true); I(NHMat.Neon, V(x0, .12f, z + 3.48f), V(4, .05f, .03f), n); Who(V(x0, .08f, z + 4.8f), 180, 4); Who(V(x0 - 1.4f, .08f, z - 1), 100, 0); Do(V(x0, 0, z + 2.8f), "[E] Savunma ürünlerine bak", "menu", "tekno", 2.4f); Light(V(x0, 2.9f, z), new Color(1f, .62f, .32f), 14, 8);
        }
        /// <summary>Üst kat: yemek katı (batı), sinema (orta), meydana bakan iki oturma terası.</summary>
        private void CitysUst()
        {
            const float H = OptH; float y = H + .02f; const NHCol n = NHCol.Green;
            // Yemek katı: x -52..-10
            Kap(NHMat.IcTerrazzo, -31, y + .01f, 2, 41.8f, .02f, 11.8f, 2.4f); I(NHMat.Paint, V(-31, H + 4.25f, 2), V(42, .1f, 12), NHCol.Black); I(NHMat.Paint, V(-31, H + 2.1f, 7.9f), V(42, 4.3f, .2f), NHCol.Black, true); I(NHMat.PaintMatte, V(-51.9f, H + 2.1f, 2), V(.2f, 4.2f, 12), NHCol.DarkGrey, true); I(NHMat.Paint, V(-31, H + 3.8f, -4), V(42, .9f, .3f), NHCol.Black); Cty(inn, CYemek, V(-31, H + 3.8f, -4.17f), 3.4f); for (int k = 0; k < 7; k++) I(NHMat.Neon, V(-49 + k * 6, H + 4.17f, 2), V(.07f, .04f, 10), k % 2 == 0 ? n : NHCol.Amber);
            string[,] yer = { { "SUSHI 2077", "sushi" }, { "KEBAP KÖŞESİ", "doner" }, { "PİZZA 2077", "burger" }, { "BUCKSTAR COFFEE", "buck" } }; for (int k = 0; k < 4; k++) { float x = -46.5f + k * 10.4f; Kap(NHMat.IcFayans, x, H + 1.6f, 7.74f, 9.4f, 3, .08f, 1.4f); Kap(NHMat.IcMese, x, H + .55f, 5.2f, 8.6f, 1.04f, .7f, 1.4f, true); Kap(NHMat.IcMermerSiyah, x, H + 1.1f, 5.2f, 8.8f, .06f, .86f, 1.6f); I(NHMat.Neon, V(x, H + .12f, 4.83f), V(8.6f, .05f, .03f), k % 2 == 0 ? NHCol.Magenta : n); Sign(inn, yer[k, 0], V(x, H + 3.2f, 5), 5.4f); Mob("kasa_tezgah", x - 2.6f, H + 1.14f, 5.2f, 180, 1, false); Mob(k == 2 ? "pizza_firin" : k == 3 ? "espresso" : "electric_stove", x + 2.4f, k == 3 ? H + 1.14f : H + .04f, k == 3 ? 5.2f : 7.1f, 180, 1, false); Who(V(x - 1, H + .04f, 6.4f), 180, 4); Who(V(x - 2.4f, H + .04f, 3.9f), 0, 0); Do(V(x - .6f, H, 4), "[E] Sipariş ver", "menu", yer[k, 1], 2.2f); I(NHMat.PaintMatte, V(x + 5.2f, H + 1.6f, 6.4f), V(.2f, 3.2f, 3), NHCol.DarkGrey, true); }
            for (int k = 0; k < 8; k++) { float x = -48.5f + k * 5, z = k % 2 == 0 ? -.6f : 1.6f; Mob("round_wooden_table_01", x, y, z, 0, 1); foreach (int s in new[] { -1, 1 }) { Mob("dining_chair_02", x + s * 1.05f, y, z, s * 90, 1, false); if ((k + s) % 3 != 0) Who(V(x + s * .98f, y, z), -s * 90, 1); } } Light(V(-42, H + 3, 1), new Color(1f, .82f, .6f), 17, 9); Light(V(-20, H + 3, 1), new Color(1f, .82f, .6f), 17, 9);
            // Sinema: x -10..10
            Kap(NHMat.IcHaliLacivert, 0, y + .01f, 2, 19.8f, .03f, 11.8f, 2); I(NHMat.Paint, V(0, H + 4.25f, 2), V(20, .1f, 12), NHCol.Black); I(NHMat.PaintMatte, V(0, H + 2.1f, 7.9f), V(20, 4.3f, .2f), NHCol.Purple, true); I(NHMat.PaintMatte, V(9.9f, H + 2.1f, 2), V(.2f, 4.2f, 12), NHCol.Black, true); I(NHMat.PaintMatte, V(-9.9f, H + 2.1f, 2), V(.2f, 4.2f, 12), NHCol.Black, true); I(NHMat.Paint, V(0, H + 3.75f, -4), V(20, 1, .3f), NHCol.Black); Cty(inn, CSinema, V(0, H + 3.76f, -4.17f), 3.6f); for (int k = 0; k < 18; k++) inn.Ellipsoid(NHMat.Lamp, V(-9.2f + k * 1.08f, H + 3.2f, -4.1f), V(.07f, .07f, .07f), 7, 5, NHCol.Amber);
            foreach (int s in new[] { -1, 1 }) { Pano(inn, s < 0 ? CPortre : CPortre2, V(s * 9.7f, H + 2, 1), 1.7f, s < 0 ? 270 : 90, false); I(NHMat.IcKadife, V(s * 6, H + 1.4f, 7.74f), V(2.4f, 2.8f, .12f), NHCol.White); foreach (int q in new[] { -1, 1 }) I(NHMat.Neon, V(s * 6 + q * 1.3f, H + 1.4f, 7.7f), V(.06f, 2.9f, .06f), NHCol.Magenta); I(NHMat.Neon, V(s * 6, H + 2.88f, 7.7f), V(2.66f, .06f, .06f), NHCol.Magenta); Mob("sofa_03", s * 7, y, -1.6f, s * 90, 1); }
            Kap(NHMat.IcMermerSiyah, 0, H + .55f, 5, 5.4f, 1.04f, .8f, 1.6f, true); I(NHMat.Neon, V(0, H + .12f, 4.58f), V(5.4f, .05f, .03f), NHCol.Magenta); Mob("kasa_tezgah", -1.6f, H + 1.09f, 5, 180, 1, false); Who(V(0, y, 6.1f), 180, 4); Who(V(1.6f, y, 3.6f), 0, 0); Do(V(0, H, 3.7f), "[E] Patlamış mısır al", "menu", "tatli", 2.2f); Light(V(0, H + 3, 1), new Color(1f, .5f, .8f), 15, 9);
            // Spor salonunun doğusu: duvar; meydana bakan teraslar (x ±38..52)
            Tex(inn, NHMat.IcMermerSiyah, V(45, H + 2.1f, -3.85f), V(14, 4.4f, .3f), 3); Pano(inn, CSerit, V(45, H + 2.4f, -4.1f), 9, 0, false); Tex(inn, NHMat.IcMermerSiyah, V(24.2f, H + 2.1f, -3.85f), V(.4f, 4.4f, .3f), 3);
            foreach (int s in new[] { -1, 1 }) { float x = s * 45; Kap(NHMat.IcMese, x, y + .01f, -26.3f, 13.8f, .02f, 12.6f, 2); I(NHMat.Paint, V(x, H + 4.25f, -26.4f), V(14, .1f, 12.8f), NHCol.Black); I(NHMat.PaintMatte, V(s * 51.9f, H + 2.1f, -26.4f), V(.2f, 4.2f, 12.8f), NHCol.DarkGrey, true); for (int k = 0; k < 2; k++) { float u = x - 3.2f + k * 6.4f; Mob("sofa_02", u, y, -29.6f, 0, 1.05f); Mob("modern_coffee_table_01", u, y, -27.8f, 0, 1); Mob("mid_century_lounge_chair", u, y, -26, 180, 1); if (k == 0) Who(V(u, y, -29.5f), 0, 1); } Mob("potted_plant_04", x + 5.8f, y, -31.4f, 0, 1.2f); Mob("potted_plant_04", x - 5.8f, y, -31.4f, 60, 1.2f); Ciceklik2(x, H, -21.2f); Light(V(x, H + 3, -27), new Color(1f, .84f, .64f), 14, 7); }
        }
        private void Ciceklik2(float x, float y, float z) { foreach (int s in new[] { -1, 1 }) { Kap(NHMat.IcMermerSiyah, x + s * 4.6f, y + .3f, z, 4, .56f, .7f, 1.6f, true); I(NHMat.Neon, V(x + s * 4.6f, y + .08f, z), V(4.04f, .04f, .74f), NHCol.Green); for (int k = 0; k < 7; k++) inn.Ellipsoid(NHMat.Solid, V(x + s * 4.6f - 1.7f + k * .56f, y + .68f, z), V(.34f, .3f, .32f), 8, 5, k % 3 == 0 ? NHCol.Magenta : NHCol.Leaf1); } }

        /// <summary>Dış cephe ve meydan: koyu kaplama, dev saçak, tabelalar, totem, geçit, pembe ağaçlar.</summary>
        private void CitysMeydan()
        {
            const float H = OptH, zc = -33; const NHCol n = NHCol.Green;
            // Kanatlar: altta ışıklı vitrin, üstte cam bant, teraslarda gerçek pencere
            void Duvar(float x0, float x1, float y0, float y1) => Tex(ext, NHMat.IcMermerSiyah, V((x0 + x1) * .5f, (y0 + y1) * .5f, zc), V(x1 - x0, y1 - y0, .4f), 3.4f);
            void Yuz(float x0, float x1, float y0, float y1) { float u = (x1 - x0) / 24f, w = (y1 - y0) / 25.6f, z = zc - .24f; ext.Quad(NHMat.FacadeGlass, V(x0, y0, z), V(x0, y1, z), V(x1, y1, z), V(x1, y0, z), new Vector2(0, 0), new Vector2(u, w)); }
            foreach (int s in new[] { -1, 1 })
            {
                float A(float a, float b) => Mathf.Min(s * a, s * b); float B(float a, float b) => Mathf.Max(s * a, s * b); Duvar(A(10, 75), B(10, 75), 0, 5.3f); Duvar(A(10, 38), B(10, 38), 5.3f, 10.4f); Duvar(A(52, 75), B(52, 75), 5.3f, 10.4f); Duvar(A(38, 52), B(38, 52), 8.8f, 10.4f); float p0 = A(38, 52), p1 = p0 + 14; Color32 cam = new Color32(12, 18, 20, 255); ext.GlowQuad(V(p0, 5.3f, zc), V(p0, 8.8f, zc), V(p1, 8.8f, zc), V(p1, 5.3f, zc), 3, cam); ext.GlowQuad(V(p1, 5.3f, zc), V(p1, 8.8f, zc), V(p0, 8.8f, zc), V(p0, 5.3f, zc), 3, cam); col.Box(ext.M, V(s * 45, 7, zc), V(14, 3.6f, .2f)); for (int k = 0; k <= 5; k++) E(NHMat.Paint, V(p0 + k * 2.8f, 7.05f, zc), V(.1f, 3.5f, .2f), NHCol.Black);
                Yuz(A(16, 36), B(16, 36), 5.7f, 8.5f); Yuz(A(54, 73), B(54, 73), 5.7f, 8.5f); for (int k = 0; k < 8; k++) { float x = s * (18.5f + k * 7.2f); if (k % 3 == 2) Pano(ext, k == 2 ? CPortre : CPortre2, V(x, 2.6f, zc - .32f), k == 2 ? 2.2f : 2.8f, 0, false); else { Yuz(x - 3, x + 3, .5f, 3.9f); foreach (int q in new[] { -1, 1 }) E(NHMat.Paint, V(x + q * 3.05f, 2.2f, zc - .3f), V(.14f, 3.5f, .2f), NHCol.Black); E(NHMat.Neon, V(x, 4, zc - .32f), V(6.2f, .06f, .06f), k % 2 == 0 ? NHCol.Amber : NHCol.Magenta); } }
                for (int k = 0; k < 14; k++) E(NHMat.Paint, V(s * (15 + k * 4.5f), 9.6f, zc - .4f), V(.16f, 1.8f, .5f), NHCol.Lead); E(NHMat.Paint, V(s * 42.5f, 4.75f, zc - .8f), V(65, .24f, 1.5f), NHCol.Black, true); E(NHMat.Neon, V(s * 42.5f, 4.66f, zc - 1.56f), V(65, .07f, .05f), n); E(NHMat.Neon, V(s * 42.5f, 10.75f, zc - .3f), V(65, .12f, .1f), n); E(NHMat.Paint, V(s * 42.5f, 11.1f, zc), V(65, .8f, .4f), NHCol.Black);
                for (int k = 0; k < 40; k++) { if (k % 8 > 5) continue; float x = s * (13 + k * 1.55f), q = .35f + (k * 7 % 5) * .16f; Sarkan(ext, V(x, 11.4f, zc - .3f), -1, q * 1.5f); Sarkan(ext, V(x + .7f, 11.4f, zc - .3f), -1, q); }
                int[] tab = s < 0 ? new[] { CYemek, CKafe, CModa } : new[] { CSinema, CEspor, CTekno }; for (int k = 0; k < 3; k++) Pano(ext, tab[k], V(s * (26 + k * 19), 9.6f, zc - .75f), k == 1 ? 5 : 6.4f, 0, false);
                // Giriş kulesi ayakları
                Tex(ext, NHMat.IcMermerSiyah, V(s * 11.5f, 11, -36), V(7, 22, 6), 3.4f); for (int k = 0; k < 4; k++) E(NHMat.Neon, V(s * (8.9f + k * 1.7f), 11, -39.06f), V(.09f, 21.6f, .06f), k == 3 ? NHCol.Magenta : n); E(NHMat.Neon, V(s * 15.06f, 11, -38.9f), V(.1f, 21.8f, .1f), n);
            }
            Tex(ext, NHMat.IcMermerSiyah, V(0, 14.9f, -36), V(16, 14.2f, 6), 3.4f); E(NHMat.Neon, V(0, 22.1f, -39), V(30.2f, .14f, .14f), n); Cty(ext, CHero, V(0, 16.2f, -39.12f), 14.6f);
            // Saçak: altında yedi yeşil çizgi, dört eğik ayak
            E(NHMat.Paint, V(0, 8.1f, -45.5f), V(34, .5f, 14), NHCol.Black); E(NHMat.Neon, V(0, 8.1f, -52.54f), V(34, .16f, .06f), n); foreach (int s in new[] { -1, 1 }) { E(NHMat.Neon, V(s * 17.04f, 8.1f, -45.5f), V(.06f, .16f, 14), n); foreach (float z in new[] { -51.4f, -43 }) { ext.Beam(NHMat.Paint, V(s * 13.6f, 0, z), V(s * 15.6f, 7.9f, z), .5f, NHCol.Black); ext.Beam(NHMat.Neon, V(s * 13.3f, .1f, z), V(s * 15.3f, 7.8f, z), .06f, n); col.Box(ext.M, V(s * 13.9f, 1.4f, z), V(.8f, 2.8f, .6f)); } } for (int k = 0; k < 7; k++) E(NHMat.Neon, V(-12 + k * 4, 7.82f, -45.5f), V(.16f, .05f, 13), n);
            Light(V(0, 6.5f, -47), new Color(.35f, 1f, .6f), 24, 12); Light(V(-34, 6, -40), new Color(1f, .75f, .45f), 25, 8); Light(V(34, 6, -40), new Color(1f, .5f, .85f), 25, 8);

            // ---- Meydan: koyu taş, ışık çizgileri
            Tex(ext, NHMat.IcMermerSiyah, V(0, .012f, -55), V(150, .03f, 43), 4.2f, false); foreach (int s in new[] { -1, 1 }) { E(NHMat.Neon, V(s * 6.5f, .032f, -58.5f), V(.12f, .014f, 38), n); Yol(ext, NHMat.Neon, new[] { V(s * 6.5f, .03f, -60), V(s * 14, .03f, -56), V(s * 72, .03f, -56) }, .05f, n); Yol(ext, NHMat.Neon, new[] { V(s * 17, .03f, -41), V(s * 72, .03f, -41) }, .05f, NHCol.Magenta); }
            foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 5; k++) Ciceklik(ext, s * (22 + k * 11.5f), -52, 4.2f, 2, .6f, k % 2 == 0 ? n : NHCol.Magenta, 6.2f, 1 + k % 2);
                for (int k = 0; k < 3; k++) { float x = s * (11 + k * 16), z = -66; ext.Cylinder(NHMat.Paint, V(x, 0, z), .1f, .07f, 5.4f, 10, NHCol.Black); ext.Lathe(NHMat.Neon, V(x, 5.1f, z), new[] { new Vector2(.85f, 0), new Vector2(.93f, .07f), new Vector2(.85f, .14f) }, 28, NHCol.WarmWhite); ext.Beam(NHMat.Paint, V(x - .85f, 5.16f, z), V(x + .85f, 5.16f, z), .05f, NHCol.Black); col.Box(ext.M, V(x, 1.5f, z), V(.3f, 3, .3f)); Pano(ext, CBayrak + k % 2, V(x + s * .75f, 3.2f, z), .95f, 0, true); }
                for (int k = 0; k < 9; k++) { float x = s * (9 + k * 3); ext.Cylinder(NHMat.Paint, V(x, 0, -76), .11f, .1f, .9f, 12, NHCol.Black); ext.Cylinder(NHMat.Neon, V(x, .78f, -76), .115f, .115f, .05f, 12, n); col.Box(ext.M, V(x, .45f, -76), V(.24f, .9f, .24f)); }
                for (int k = 0; k < 4; k++) { float x = s * (24 + k * 5.4f), z = k % 2 == 0 ? -37.6f : -39.4f; Semsiye(inn, x, .03f, z, k % 2 == 0 ? NHCol.Cream : NHCol.DarkGrey); Mob("round_wooden_table_02", x, .03f, z, 0, 1); foreach (int q in new[] { -1, 1 }) { Mob("dining_chair_02", x + q * 1.05f, .03f, z, q * 90, 1, false); if ((k + q) % 3 != 0) Who(V(x + q * .98f, .04f, z), -q * 90, 1); } }
                Bufe(s * 40, -60, s < 0 ? "BUCKSTAR COFFEE" : "DONDURMA", s < 0 ? "buck" : "tatli", s < 0); Mob("modular_street_seating", s * 30, .03f, -62, 0, 1);
            }
            // Totem, alçak logo taşı, yönlendirme panosu, yolun üstündeki geçit
            Tex(ext, NHMat.IcMermerSiyah, V(22, 7, -71), V(4.2f, 14, 1), 3); Cty(ext, CLogo, V(22, 12.4f, -71.52f), 3.7f); Cty(ext, CLogo, V(22, 12.4f, -70.48f), 3.7f, 180); Cty(ext, CRehber, V(22, 7.9f, -71.52f), 3.4f); Cty(ext, CRehber, V(22, 7.9f, -70.48f), 3.4f, 180); Cty(ext, CPortre2, V(22, 3.2f, -71.52f), 3); foreach (int s in new[] { -1, 1 }) E(NHMat.Neon, V(22 + s * 2.12f, 7, -71.5f), V(.08f, 14, .08f), n);
            Tex(ext, NHMat.IcMermerSiyah, V(-22, 1.5f, -71), V(6.6f, 3, 1), 3); Cty(ext, CLogo, V(-22, 1.6f, -71.52f), 5.8f); E(NHMat.Neon, V(-22, .1f, -71), V(6.7f, .08f, 1.1f), n); Pano(ext, CRehber, V(10.5f, 1.75f, -54), 2.2f, 0, true);
            foreach (int s in new[] { -1, 1 }) { Tex(ext, NHMat.IcMermerSiyah, V(s * 15.6f, 4, -78), V(1.2f, 8, 1.2f), 3); E(NHMat.Neon, V(s * 14.96f, 4, -78), V(.06f, 7.6f, .1f), s < 0 ? NHCol.Magenta : n); } E(NHMat.Paint, V(0, 7.3f, -78), V(32.4f, 2.6f, .9f), NHCol.Black); Cty(ext, CYon, V(0, 7.3f, -78.48f), 19); Cty(ext, CLogo, V(0, 7.3f, -77.52f), 5.4f, 180); E(NHMat.Neon, V(0, 5.96f, -78), V(31, .07f, .5f), n);
            for (int k = 0; k < 12; k++) Who(V(-44 + k * 8, .05f, k % 3 == 0 ? -47 : k % 3 == 1 ? -58 : -69), k * 73, k % 2 == 0 ? 3 : 0);
        }
    }
}
