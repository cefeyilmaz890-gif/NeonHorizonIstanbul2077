using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kahve zinciri, karakol, itfaiye, mobilyacı, oto galeri ve yeraltı garajının içi. Kabuk ve etkileşim noktaları NHVenueBuild'de, eşya ve kaplama burada.</summary>
    public partial class NHVenueBuild
    {
        private static readonly Color Beyaz = new Color(.93f, .96f, 1f);
        /// <summary>Zemin, tavan ve üç duvar kaplaması. X, Z: iç yarı ölçü.</summary>
        private void Ic(float X, float Z, float h, NHMat zemin, float tz, NHMat arka, NHMat yan, float td, NHMat tavan)
        {
            Kap(zemin, 0, .035f, 0, X * 2, .03f, Z * 2, tz); Kap(tavan, 0, h - .09f, 0, X * 2, .05f, Z * 2, 2.4f);
            Kap(arka, 0, h * .5f, Z - .03f, X * 2, h, .06f, td); foreach (int s in new[] { -1, 1 }) { Kap(yan, s * (X - .03f), h * .5f, 0, .06f, h, Z * 2, td); I(NHMat.PaintMatte, V(s * (X - .075f), .1f, 0), V(.03f, .14f, Z * 2), NHCol.Black); } I(NHMat.PaintMatte, V(0, .1f, Z - .075f), V(X * 2, .14f, .03f), NHCol.Black);
        }
        private void PanelLamba(float X, float Z, float h, float ax, float az) { for (float x = -X + ax * .6f; x < X - .5f; x += ax) for (float z = -Z + az * .6f; z < Z - .5f; z += az) { I(NHMat.PaintChrome, V(x, h - .12f, z), V(1.3f, .03f, .7f), NHCol.LightGrey); I(NHMat.Lamp, V(x, h - .14f, z), V(1.2f, .02f, .6f), NHCol.ColdWhite); } }
        /// <summary>Uzaktan yazı gibi okunan satırlı ışıklı ekran; yüzü -z.</summary>
        private void Ekran(float x, float y, float z, float yaw, float w, float h, NHCol n, int satir) => Yerlestir(x, y, z, yaw, () =>
        {
            I(NHMat.PaintMatte, V(0, 0, 0), V(w, h, .05f), NHCol.Black); I(NHMat.Neon, V(0, h * .5f - .03f, -.03f), V(w - .06f, .015f, .01f), n); I(NHMat.Neon, V(-w * .5f + .09f + w * .16f, h * .5f - .12f, -.03f), V(w * .32f, .05f, .01f), n);
            float a = (h - .28f) / satir; for (int k = 0; k < satir; k++) { float y0 = h * .5f - .24f - k * a, u = w * (.3f + .28f * Mathf.Abs(Mathf.Sin(k * 7.3f + x))); I(NHMat.Lamp, V(-w * .5f + .09f + u * .5f, y0, -.03f), V(u, Mathf.Min(.03f, a * .4f), .01f), NHCol.WarmWhite); I(NHMat.Neon, V(w * .5f - .17f, y0, -.03f), V(.16f, Mathf.Min(.03f, a * .4f), .01f), n); }
        });
        /// <summary>Duvara asılı gerçek tekerlek; yaw 0 iken yüzü -x.</summary>
        private void Jant(float x, float y, float z, float yaw, int k)
        {
            int t = new[] { 6, 7, 8 }[k % 3]; if (!NHBlend.Has("Teker_A" + t)) { NHModels.Wheel(inn, inn.M, V(x, y, z), .42f, .24f, NHCol.Chrome); return; }
            Yerlestir(x, y, z, yaw, () => { Matrix4x4 m0 = inn.M; inn.Set(m0 * Matrix4x4.Rotate(Quaternion.Euler(k * 23, 0, 0))); NHBlend.Stamp(inn, "Teker_A" + t, NHCol.Black); inn.Set(m0); });
        }
        /// <summary>Raf gözüne kapaklı saklama kutusu ya da teneke.</summary>
        private void RafKutu(float x, float y, float z, int n)
        {
            NHCol c = new[] { NHCol.Red, NHCol.DarkGrey, NHCol.Yellow, NHCol.Navy, NHCol.Teal }[n * 7 % 5]; if (n % 4 == 3) { for (int k = 0; k < 3; k++) { inn.Cylinder(NHMat.PaintMatte, V(x - .18f + k * .18f, y, z), .075f, .075f, .24f, 14, c); inn.Cylinder(NHMat.PaintChrome, V(x - .18f + k * .18f, y + .24f, z), .07f, .06f, .015f, 14, NHCol.Chrome); } return; }
            float h = .24f + n % 3 * .06f; I(NHMat.PaintMatte, V(x, y + h * .5f, z), V(.52f, h, .4f), c); I(NHMat.PaintMatte, V(x, y + h + .015f, z), V(.55f, .035f, .43f), NHCol.Black); I(NHMat.PaintMatte, V(x, y + h * .5f, z - .203f), V(.2f, .08f, .006f), NHCol.White);
        }
        private void Cerceve(NHCol c, float x, float y, float z, float w, float d, float g = .09f) { foreach (int s in new[] { -1, 1 }) { I(NHMat.Lamp, V(x, y, z + s * d * .5f), V(w + g, .04f, g), c); I(NHMat.Lamp, V(x + s * w * .5f, y, z), V(g, .04f, d + g), c); } }
        private void Ikaz(float x0, float x1, float z, float g = .16f) { int n = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / .4f)); float a = (x1 - x0) / n; for (int k = 0; k < n; k++) I(NHMat.Solid, V(x0 + (k + .5f) * a, .056f, z), V(a, .01f, g), k % 2 == 0 ? NHCol.Yellow : NHCol.Black); }

        // ------------------------------------------------------------ BUCKSTAR COFFEE
        private void BuckKat(int f, float y, float w, float d)
        {
            float X = w * .5f - .3f, Z = d * .5f - .3f, h = FH; const float mz = 6.2f; float my = (mz - Z) * .5f, md = mz + Z;   // merdiven şeridi arkada kalır
            Kap(f == 0 ? NHMat.IcParke : NHMat.IcMese, 0, y + .035f, my, X * 2, .03f, md, 1.7f); Kap(NHMat.Concrete, 0, y + h - .36f, my, X * 2, .04f, md, 1.8f);
            Kap(NHMat.IcKafeTas, 0, y + h * .5f - .15f, Z - .03f, X * 2, h - .3f, .06f, 2.2f); foreach (int s in new[] { -1, 1 }) { Kap(NHMat.IcSiva, s * (X - .03f), y + h * .5f - .15f, 0, .06f, h - .3f, Z * 2, 2.6f); Kap(NHMat.IcKaraAhsap, s * (X - .07f), y + .62f, my, .05f, 1.15f, md, 1.6f); I(NHMat.PaintMatte, V(s * (X - .08f), y + 1.22f, my), V(.08f, .05f, md), NHCol.WoodDark); }
            for (float x = -10.5f; x < 12; x += 3.5f) for (float z = -7.4f; z < 5; z += 4.1f) { I(NHMat.PaintMatte, V(x, y + h - .42f, z), V(.16f, .1f, .16f), NHCol.Black); I(NHMat.Lamp, V(x, y + h - .475f, z), V(.11f, .02f, .11f), NHCol.WarmWhite); }
            Light(V(-7, y + 3, -3.5f), Sicak, 13, 6); Light(V(0, y + 3, -4.5f), Sicak, 12, 5); Light(V(7, y + 3, -3), Sicak, 13, 6); CikisIsigi(11.6f, y + 3.1f, Z - .14f, 0); Kamera(X - .3f, y + 3.4f, -Z + .5f, 0);
            foreach (float q in new[] { -6.2f, -1.6f }) YaprakTablo(X - .12f, y + 2.25f, q, 90, 1.5f, 1.1f, q < -3); Hoparlor(-X + .25f, y + 3.2f, 2.2f, -90);
            if (f == 0)
            {   // Tezgâh
                for (int k = 0; k < 7; k++) Mob("kahve_tezgah", -11.1f + k * 1.2f, .05f, 4.2f, 180); const float ty = 1.01f; I(NHMat.Neon, V(-7.5f, .09f, 3.79f), V(8.3f, .03f, .02f), NHCol.Teal);
                Mob("pasta_dolap", -10.9f, ty, 4.15f, 180, 1.2f, false); Mob("pasta_dolap", -9.75f, ty, 4.15f, 180, 1.2f, false); for (int k = 0; k < 6; k++) Mob("croissant", -11.2f + k * .28f, ty + .2f, 4.1f, 20 + k * 31, 1, false); Mob("cashregister_01", -7.5f, ty, 4.3f, 0, .75f, false); Mob("espresso", -4.6f, ty, 4.3f, 0, 1, false);
                for (int k = 0; k < 7; k++) Mob("kahve_bardak", -6.5f + (k % 4) * .14f, ty, 4.05f + k / 4 * .15f, k * 40, 1, false); CicekliVazo(-8.55f, ty, 3.98f); Who(V(-9, 0, 5.4f), 180, 4); Who(V(-5.6f, 0, 5.4f), 180, 4);
                // Arka tezgâh, raflar ve menü ekranları
                Kap(NHMat.IcKaraAhsap, -7.5f, .5f, Z - .42f, 5, .9f, .65f, 1.6f, true); Kap(NHMat.IcMermerSiyah, -7.5f, .98f, Z - .42f, 5.1f, .05f, .7f, 2); Mob("espresso", -9, 1.01f, Z - .42f, 180, 1, false); Mob("vintage_electric_kettle", -6.2f, 1.01f, Z - .4f, 160, 1, false); for (int k = 0; k < 8; k++) Mob("kahve_bardak", -7.9f + (k % 4) * .15f, 1.01f, Z - .5f + k / 4 * .16f, k * 55, 1, false);
                Mob("kafe_raf_01", -11.4f, .05f, Z - .35f, 180); Mob("kafe_raf_01", -3.6f, .05f, Z - .35f, 180); for (int k = 0; k < 3; k++) Ekran(-9.2f + k * 1.7f, 2.25f, Z - .14f, 0, 1.55f, 1.05f, k == 1 ? NHCol.Amber : NHCol.Teal, 7); Sign(inn, "BUCKSTAR COFFEE", V(-7.5f, 3.3f, Z - .16f), 5);
                for (int k = 0; k < 5; k++) { Mob("lamba_kubbe", -11 + k * 1.75f, h - 1.31f, 4.1f, 0, 1, false); } Light(V(-9.5f, 2.6f, 4.6f), Sicak, 8, 5); Light(V(-5.5f, 2.6f, 4.6f), Sicak, 8, 5); ServisDolabi(-1.6f, .05f, 5.6f, 0); NHSes.Yer("coffee_maker", W(V(-4.6f, 1.2f, 4.3f)), .3f, 11); NHSes.Yer("fridge_hum", W(V(-10.3f, 1, 4.2f)), .1f, 7);
                // Salon köşesi
                Kap(NHMat.IcHaliBej, -10, .058f, -4.6f, 4.6f, .012f, 5.6f, 2); Mob("sofa_02", -12, .05f, -4.6f, 90, 1.15f); Mob("modern_coffee_table_02", -10.2f, .05f, -4.6f, 0, .8f); TabaKoltuk(-8.7f, .05f, -5.6f, -90, true); TabaKoltuk(-8.7f, .05f, -3.7f, -90); OturanEkle(-11.9f, .02f, -4.2f, 90); KartonBardak(-10.2f, .36f, -4.4f, 20); SogukBardak(-10, .36f, -4.9f); Mob("potted_plant_01", -12, .05f, -7.4f, 30); Mob("potted_plant_01", -12.1f, .05f, -1.8f, 110);
                // Kuyruk şeridi, ürün masaları
                Kap(NHMat.IcDama, -7.5f, .057f, 2.7f, 8.6f, .012f, 2, 1.2f); foreach (float q in new[] { -5.2f, -3.9f, -2.6f }) { inn.Cylinder(NHMat.PaintMatte, V(q, .05f, 1.4f), .16f, .15f, .03f, 20, NHCol.Black); inn.Cylinder(NHMat.PaintChrome, V(q, .05f, 1.4f), .025f, .025f, .95f, 12, NHCol.Chrome); if (q < -3) I(NHMat.PaintMatte, V(q + .65f, .93f, 1.4f), V(1.28f, .05f, .012f), NHCol.Teal); }
                Mob("round_wooden_table_01", -4.6f, .05f, -1.2f, 0, .95f); for (int k = 0; k < 10; k++) { float a = k * .63f; Mob("kahve_bardak", -4.6f + Mathf.Cos(a) * .42f, 1, -1.2f + Mathf.Sin(a) * .42f, k * 50, 1, false); } CicekliVazo(-4.6f, 1, -1.2f); Mob("shelf_01", -1.1f, .05f, Z - .3f, 180); for (int k = 0; k < 4; k++) Mob("kahve_bardak", -1.3f + k * .16f, .82f, Z - .3f, 0, 1.2f, false); MermerMasa(-3.4f, .05f, -5.2f, .75f, 2, NHCol.Black, true); Kap(NHMat.IcHaliLacivert, -3.4f, .058f, -5.2f, 3.4f, .012f, 3.4f, 2);
                // Cam önü barı
                Kap(NHMat.IcEskiMese, 5.3f, 1, -Z + .55f, 13.4f, .06f, .5f, 1.4f, true); for (int k = 0; k < 5; k++) I(NHMat.PaintMatte, V(-1 + k * 3.15f, .5f, -Z + .55f), V(.05f, .95f, .4f), NHCol.Black); for (int k = 0; k < 8; k++) { float q = -.6f + k * 1.65f; Mob("bar_chair_round_01", q, .05f, -Z + 1.3f, 0); if (k % 3 == 1) { OturanEkle(q, .32f, -Z + 1.3f, 180); Dizustu(q, 1.03f, -Z + .55f, 180, k == 4); } else if (k % 3 == 2) KartonBardak(q, 1.03f, -Z + .5f, 90); }
                for (int row = 0; row < 3; row++) for (int k = 0; k < 3; k++) MermerMasa(2.4f + k * 3.9f, .05f, -5.4f + row * 3.6f, .75f, r.Int(0, 3), NHCol.Black, (row + k) % 2 == 0); RaySpot(5.5f, h - .4f, -1.2f, 9, 6); Mob("potted_plant_02", 12, .05f, 4.8f, 0); YanginTupu(12.3f, .3f, 3.4f, 90);
            }
            else if (f == 1)
            {   // Çalışma katı
                for (int k = 0; k < 3; k++) { float x = -8.6f + k * 7.6f, z = -3.4f; Mob("dining_table", x, y + .05f, z, 90, 1.05f); Mob("lamba_kubbe", x, y + h - 1.31f, z - .7f, 0, 1, false); Mob("lamba_kubbe", x, y + h - 1.31f, z + .7f, 0, 1, false); foreach (int s in new[] { -1, 1 }) for (int q = -1; q < 2; q++) { float cz = z + q * .72f; Mob("dining_chair_02", x + s * 1.12f, y + .05f, cz, s * 90, 1); if (r.Chance(.55f)) { OturanEkle(x + s * 1.05f, y + .03f, cz, -s * 90); Dizustu(x + s * .42f, y + .975f, cz, s * 90 + 180, r.Chance(.5f)); } else KartonBardak(x + s * .4f, y + .975f, cz, 30); } }
                Mob("kafe_raf_01", -X + .4f, y + .05f, 2.5f, 90, .95f); Mob("shelf_01", -X + .35f, y + .05f, 4.4f, 90); Mob("shelf_01", -X + .35f, y + .05f, 5.4f, 90); for (int k = 0; k < 4; k++) Mob("book_encyclopedia_set_01", -X + .35f, y + .35f + k * .44f, 4.4f, 90, .9f, false); for (int k = 0; k < 3; k++) MermerMasa(-6 + k * 4, y + .05f, 3.6f, .7f, 1, NHCol.Black, k == 1);
            }
            else
            {   // Koltuklu katlar
                for (int k = 0; k < 4; k++) { float x = -9.6f + k * 6.2f, z = -5.2f; Kap(k % 2 == 0 ? NHMat.IcHaliBej : NHMat.IcHaliLacivert, x, y + .058f, z, 4, .012f, 4, 2); Mob(k % 2 == 0 ? "sofa_02" : "Sofa_01", x, y + .05f, z + 1.4f, 180, 1.1f); Mob("modern_coffee_table_02", x, y + .05f, z, 0, .75f); TabaKoltuk(x - .8f, y + .05f, z - 1.35f, 12, r.Chance(.5f)); TabaKoltuk(x + .8f, y + .05f, z - 1.35f, -12, r.Chance(.5f)); if (r.Chance(.6f)) OturanEkle(x - .35f, y + .02f, z + 1.3f, 180); SogukBardak(x + .15f, y + .34f, z + .1f); KartonBardak(x - .2f, y + .34f, z - .1f, 60); }
                for (int row = 0; row < 2; row++) for (int k = 0; k < 5; k++) MermerMasa(-10 + k * 4.8f, y + .05f, -.2f + row * 3.6f, .72f, r.Int(0, 3), NHCol.Black, (row + k) % 3 == 0); OvalKonsol(-X + .4f, y + .05f, 1.6f, -90); DalgaAyna(-X + .1f, y + 1.9f, 1.6f, -90);
            }
            Mob("potted_plant_01", X - .7f, y + .05f, -Z + 2.1f, 70 * f); if (f > 0) Mob("potted_plant_01", -X + .7f, y + .05f, -Z + .8f, 40 * f);
        }

        // ------------------------------------------------------------ POLİS KARAKOLU
        private void KarakolIc(float w, float d)
        {
            float X = w * .5f - .3f, Z = d * .5f - .3f, h = FH; Ic(X, Z, h, NHMat.IcTerrazzo, 2.2f, NHMat.IcSiva, NHMat.IcSiva, 3, NHMat.IcTavan); PanelLamba(X, Z, h, 4.6f, 4.4f); foreach (int s in new[] { -1, 1 }) { I(NHMat.PaintMatte, V(s * (X - .08f), 1.05f, 0), V(.03f, .22f, Z * 2), NHCol.Navy); Light(V(s * 9, 3.4f, -3), Beyaz, 15, 3.2f); Light(V(s * 9, 3.4f, 4.5f), Beyaz, 13, 2.6f); } Light(V(0, 3.4f, 1), Beyaz, 14, 2.8f);
            // Banko ve arkası
            Pano(NHMat.IcKaraAhsap, false, Z - .12f, -3.6f, 3.6f, .2f, 3.6f, 1.8f, 1.6f); Sign(inn, "POLİS", V(0, 2.95f, Z - .22f), 3.4f); foreach (int s in new[] { -1, 1 }) I(NHMat.Neon, V(s * 2.6f, 1.9f, Z - .2f), V(.05f, 2.6f, .03f), NHCol.Blue);
            Kap(NHMat.IcKaraAhsap, 0, .54f, 5, 7.6f, 1.04f, .7f, 1.8f, true); Kap(NHMat.IcMermerSiyah, 0, 1.085f, 5, 7.8f, .06f, .86f, 2.2f); I(NHMat.Neon, V(0, .16f, 4.63f), V(7.4f, .04f, .02f), NHCol.Blue); I(NHMat.Neon, V(0, .96f, 4.63f), V(7.4f, .02f, .02f), NHCol.Cyan); foreach (float x in new[] { -2.3f, 0, 2.3f }) { Mob("classic_laptop", x, 1.115f, 5.1f, 0, .8f, false); Who(V(x + .1f, 0, 6), 180, 4, 21); } Mob("office_notepads", 1.2f, 1.115f, 4.95f, 10, .4f, false); Mob("clipboard", -1.2f, 1.115f, 4.9f, 30, 1, false);
            // Nezarethane
            const float cz = 3; foreach (float x in new[] { -14.7f, -11.3f, -7.9f, -4.5f }) Kap(NHMat.Concrete, x, h * .5f, (cz + Z) * .5f, .16f, h, Z - cz, 2, true); for (int k = 0; k < 3; k++)
            {
                float x = -13 + k * 3.4f; Kap(NHMat.Concrete, x, h * .5f, Z - .08f, 3.3f, h, .06f, 2); Kap(NHMat.Concrete, x, .058f, (cz + Z) * .5f, 3.2f, .015f, Z - cz, 2); Kap(NHMat.Concrete, x, 3.4f, cz, 3.3f, 1.4f, .14f, 2, true);
                for (int q = 0; q < 22; q++) { if (q > 13 && q < 21) continue; inn.Cylinder(NHMat.PaintMatte, V(x - 1.58f + q * .15f, .05f, cz), .019f, .019f, 2.68f, 7, NHCol.Lead); } for (int q = 0; q < 6; q++) inn.Cylinder(NHMat.PaintMatte, V(x + .62f + q * .15f, .12f, cz - .05f), .019f, .019f, 2.5f, 7, NHCol.Lead); foreach (float y in new[] { .12f, 1.2f, 2.62f }) { I(NHMat.PaintMatte, V(x - .6f, y, cz), V(2, .07f, .06f), NHCol.Lead); I(NHMat.PaintMatte, V(x + 1, y, cz - .05f), V(1, .07f, .06f), NHCol.Lead); }
                I(NHMat.PaintMatte, V(x + .5f, 1.25f, cz - .1f), V(.13f, .24f, .07f), NHCol.DarkGrey); I(NHMat.Neon, V(x + .5f, 1.29f, cz - .14f), V(.07f, .07f, .01f), NHCol.Red); I(NHMat.Neon, V(x, 2.72f, cz - .08f), V(3.2f, .025f, .02f), NHCol.Cyan); col.Box(inn.M, V(x, 1.5f, cz), V(3.4f, 3, .14f));
                Kap(NHMat.Concrete, x - .95f, .27f, 6.9f, 1.1f, .44f, 2.4f, 1.4f, true); Yumusak(NHMat.PaintMatte, NHCol.Navy, V(x - .95f, .57f, 6.9f), V(.5f, .08f, 1.15f)); Yumusak(NHMat.PaintMatte, NHCol.LightGrey, V(x - .95f, .68f, 7.8f), V(.3f, .07f, .2f)); I(NHMat.Lamp, V(x, h - .16f, 6), V(.9f, .04f, .2f), NHCol.ColdWhite); if (k != 1) Who(k == 0 ? V(x - .5f, .1f, 6.4f) : V(x + .5f, 0, 5), k == 0 ? 90 : 180, k == 0 ? 1 : 0);
            }
            Light(V(-9.6f, 3, 6), Beyaz, 9, 4);
            // Açık büro
            for (int row = 0; row < 2; row++) for (int k = 0; k < 3; k++)
            {
                float x = 7 + k * 3.4f, z = .6f + row * 3.6f; Mob("metal_office_desk", x, .05f, z, 180, .95f); Mob("classic_laptop", x - .3f, .81f, z - .05f, 0, .85f, false); Mob("binder_notebook", x + .5f, .81f, z, 15 + k * 40, .8f, false); KartonBardak(x + .75f, .81f, z - .2f, 40); Mob("schoolchair_01", x, .05f, z + .95f, 0); if ((row + k) % 3 != 2) Who(V(x, .02f, z + .85f), 180, 1, 21);
                Ekran(x + .28f, 1.12f, z + .1f, 180, .7f, .44f, NHCol.Cyan, 5); I(NHMat.PaintMatte, V(x + .28f, .86f, z + .1f), V(.05f, .12f, .05f), NHCol.Black);
            }
            for (int k = 0; k < 4; k++) Mob("drawer_cabinet", 5.6f + k * 1.16f, .05f, Z - .32f, 180); Mob("shelf_01", 10.7f, .05f, Z - .25f, 180); for (int k = 0; k < 4; k++) Mob("book_encyclopedia_set_01", 10.7f, .35f + k * .44f, Z - .25f, 180, .9f, false);
            // Soruşturma panosu: fotoğraf kartları ve kırmızı ip
            Kap(NHMat.IcMese, 13.6f, 2, Z - .1f, 3.7f, 1.9f, .06f, 1.4f); Vector2 pr = Vector2.zero; for (int k = 0; k < 11; k++) { Vector2 q = new Vector2(12.1f + (k * .73f) % 3, 1.3f + (k * .47f) % 1.35f); I(NHMat.PaintMatte, V(q.x, q.y, Z - .145f), V(.24f, .3f, .01f), k % 3 == 0 ? NHCol.Cream : NHCol.White); I(NHMat.PaintMatte, V(q.x, q.y + .03f, Z - .152f), V(.18f, .18f, .006f), k % 4 == 0 ? NHCol.Navy : NHCol.DarkGrey); if (k > 0) { Vector2 o = (pr + q) * .5f, u = q - pr; Matrix4x4 m0 = inn.M; inn.Set(m0 * Matrix4x4.TRS(V(o.x, o.y + .12f, Z - .16f), Quaternion.Euler(0, 0, Mathf.Atan2(u.y, u.x) * Mathf.Rad2Deg), Vector3.one)); inn.Box(NHMat.PaintMatte, Vector3.zero, V(u.magnitude, .012f, .008f), NHCol.Red, true); inn.Set(m0); } pr = q; }
            // Sağ duvar: ilçe haritası ve duyurular
            I(NHMat.PaintMatte, V(X - .1f, 2.05f, 2.4f), V(.04f, 1.7f, 2.6f), NHCol.Navy); for (int k = 0; k < 7; k++) { I(NHMat.Neon, V(X - .13f, 1.35f + k * .23f, 2.4f), V(.01f, .012f, 2.4f), NHCol.Cyan); I(NHMat.Neon, V(X - .13f, 2.05f, 1.3f + k * .37f), V(.01f, 1.5f, .012f), NHCol.Cyan); } for (int k = 0; k < 6; k++) I(NHMat.Neon, V(X - .14f, 1.5f + (k * .53f) % 1.2f, 1.4f + (k * .87f) % 2), V(.012f, .07f, .07f), k % 2 == 0 ? NHCol.Red : NHCol.Amber); for (int k = 0; k < 5; k++) DuvarLevha(k % 2, -X + .12f, 1.8f, -6.6f + k * .75f, -90, .5f, .68f, NHCol.Black);
            // Giriş: güvenlik kapısı, bekleme, otomat
            foreach (int s in new[] { -1, 1 }) { I(NHMat.PaintMatte, V(s * .75f, 1.15f, -5.4f), V(.14f, 2.2f, .5f), NHCol.DarkGrey, true); I(NHMat.Neon, V(s * .67f, 1.15f, -5.4f), V(.015f, 2, .06f), NHCol.Cyan); } I(NHMat.PaintMatte, V(0, 2.3f, -5.4f), V(1.64f, .16f, .5f), NHCol.DarkGrey); I(NHMat.Neon, V(0, 2.3f, -5.66f), V(.5f, .06f, .01f), NHCol.Lime);
            for (int k = 0; k < 6; k++) { Bekleme(V(-13 + k * .72f, .05f, -7.4f), 0, NHCol.Navy); Bekleme(V(-13 + k * .72f, .05f, -3), 180, NHCol.Navy); if (k == 1 || k == 4) Who(V(-13 + k * .72f, .05f, -7.4f), 0, 1); if (k == 3) Who(V(-13 + k * .72f, .05f, -3), 180, 1); } Mob("otomat_b", -X + .55f, .05f, -.2f, 90); Mob("otomat_m", -X + .55f, .05f, 1.1f, 90); Mob("geri_donusum", -6.6f, .05f, 1.9f, 180, .8f); Mob("dolap_boy", X - .45f, .05f, -3, -90); Mob("dolap_boy", X - .45f, .05f, -4.25f, -90); Mob("dolap_boy", X - .45f, .05f, -5.5f, -90); Mob("soyunma_bank", X - 1.6f, .05f, -4.2f, 90);
            Mob("potted_plant_01", 3, .05f, -7.8f, 0); Mob("potted_plant_01", -3, .05f, -7.8f, 90); Mob("wall_clock", 4.2f, 2.9f, Z - .1f, 180, 1.4f, false); Mob("korean_fire_extinguisher_01", 4.4f, .05f, Z - .4f, 180, .9f, false); foreach (int s in new[] { -1, 1 }) Kamera(s * (X - .4f), 3.6f, -Z + .5f, s * 30); Ekran(8.6f, 2.75f, Z - .12f, 0, 2.6f, 1.1f, NHCol.Blue, 6); NHSes.Yer("fluorescent_buzz", W(V(0, 3, 0)), .06f, 14); NHSes.Yer("printer", W(V(9, 1, 6)), .14f, 9); Who(V(4.4f, 0, 0), 250, 0, 21);
        }

        // ------------------------------------------------------------ İTFAİYE
        private void ItfaiyeIc(float w, float d, float h)
        {
            float X = w * .5f - .4f, Z = d * .5f - .4f; Ic(X, Z, h, NHMat.Concrete, 4, NHMat.IcSiva, NHMat.IcSiva, 3, NHMat.IcTavan); Kap(NHMat.IcFayans, 0, 1.15f, Z - .08f, X * 2, 2.2f, .06f, 1.5f); foreach (int s in new[] { -1, 1 }) Kap(NHMat.IcFayans, s * (X - .08f), 1.15f, 0, .06f, 2.2f, Z * 2, 1.5f); I(NHMat.PaintMatte, V(0, 2.32f, Z - .1f), V(X * 2, .16f, .06f), NHCol.Red); foreach (int s in new[] { -1, 1 }) I(NHMat.PaintMatte, V(s * (X - .1f), 2.32f, 0), V(.06f, .16f, Z * 2), NHCol.Red);
            for (int k = 0; k < 3; k++)
            {
                float x = -15 + k * 10; Mob("itfaiye_arac", x, .05f, .2f, 180); foreach (int s in new[] { -1, 1 }) { I(NHMat.Solid, V(x + s * 2.3f, .056f, -.3f), V(.14f, .01f, 13), NHCol.Yellow); I(NHMat.Lamp, V(x + s * 2.6f, h - .2f, 0), V(.16f, .05f, 11), NHCol.ColdWhite); } Ikaz(x - 2.4f, x + 2.4f, -7.4f); Ikaz(x - 2.4f, x + 2.4f, 6.3f); Light(V(x, 5, -5.5f), Beyaz, 14, 4.5f); Light(V(x + 2.6f, 4.6f, 4.5f), Beyaz, 12, 3);
                // Hortum makaraları ve egzoz emiş kolu
                inn.Cylinder(NHMat.PaintMatte, V(x + 3.2f, h - 1.6f, 5.6f), .13f, .13f, 1.5f, 12, NHCol.Yellow); for (int q = 0; q < 3; q++) Yerlestir(x - 1.6f + q * 1.6f, 1.5f, Z - .28f, 0, () => { Matrix4x4 m0 = inn.M; inn.Set(m0 * Matrix4x4.Rotate(Quaternion.Euler(-90, 0, 0))); inn.Cylinder(NHMat.PaintMatte, V(0, -.13f, 0), .48f, .48f, .26f, 26, NHCol.Red); inn.Cylinder(NHMat.PaintMatte, V(0, -.16f, 0), .36f, .36f, .32f, 26, NHCol.Sand); inn.Cylinder(NHMat.PaintChrome, V(0, -.18f, 0), .1f, .1f, .36f, 16, NHCol.Chrome); inn.Set(m0); });
                foreach (int s in new[] { -1, 1 }) for (int q = 0; q < 2; q++) { float cx = x + s * 3.6f; if (s > 0 && k == 2) continue; Mob(q == 0 ? "tool_cart" : "steel_frame_shelves_03", cx, .05f, q == 0 ? 1.5f : Z - .45f, q == 0 ? s * 90 : 180, q == 0 ? 1 : .85f); if (q == 1) for (int t = 0; t < 9; t++) RafKutu(cx - .7f + t % 3 * .68f, .12f + t / 3 * .62f, Z - .45f, k * 9 + t); }
            }
            // Ekip köşesi
            for (int k = 0; k < 6; k++) Mob("dolap_boy", X - .45f, .05f, 8.2f - k * 1.22f, -90); Mob("soyunma_bank", X - 1.7f, .05f, 6.6f, 90, 1.1f); Mob("soyunma_bank", X - 1.7f, .05f, 4.2f, 90, 1.1f); for (int k = 0; k < 5; k++) { Yerlestir(13.2f + k * .85f, 0, Z - .3f, 0, () => { I(NHMat.PaintChrome, V(0, 2, .05f), V(.3f, .03f, .1f), NHCol.Chrome); Yumusak(NHMat.PaintMatte, NHCol.Sand, V(0, 1.45f, 0), V(.26f, .475f, .12f)); foreach (float y in new[] { 1.2f, 1.62f }) I(NHMat.Lamp, V(0, y, -.13f), V(.5f, .05f, .01f), NHCol.Lime); inn.Lathe(NHMat.Paint, V(0, 2.12f, 0), new[] { new Vector2(.2f, 0), new Vector2(.15f, .03f), new Vector2(.135f, .1f), new Vector2(.08f, .16f), new Vector2(.001f, .18f) }, 18, NHCol.Red); foreach (int s in new[] { -1, 1 }) I(NHMat.PaintMatte, V(s * .12f, .2f, 0), V(.13f, .3f, .3f), NHCol.Black); }); }
            Mob("dining_table", 13.4f, .05f, -3.6f, 0); foreach (int s in new[] { -1, 1 }) for (int q = -1; q < 2; q++) { Mob("dining_chair_02", 13.4f + q * .7f, .05f, -3.6f + s * 1.1f, s > 0 ? 0 : 180); if ((q + s) % 2 == 0) Who(V(13.4f + q * .7f, .03f, -3.6f + s * 1.02f), s > 0 ? 180 : 0, 1); } CamKupa(13, .93f, -3.7f, 30); CamKupa(13.7f, .93f, -3.4f, 80); SuSisesi(13.4f, .93f, -3.55f, 0);
            Mob("kum_torbasi", 17.4f, .05f, -7, 0); Mob("dambil_raf", X - .5f, .05f, -4.4f, -90, .9f); Mob("kosu_bandi", 15.4f, .05f, -7.2f, 0); Mob("television_02", 13.2f, .05f, .4f, 180, 1); Mob("langirt", 13.4f, .05f, 2, 0); Mob("otomat_k", 11.2f, .05f, Z - .5f, 180); Light(V(15.5f, 4.6f, -4), Sicak, 13, 4); Light(V(15.5f, 4.6f, 4), Beyaz, 13, 3.5f);
            inn.Cylinder(NHMat.PaintChrome, V(10.6f, 0, 3.4f), .05f, .05f, h, 16, NHCol.Yellow); col.Box(inn.M, V(10.6f, 1.5f, 3.4f), V(.1f, 3, .1f)); inn.Cylinder(NHMat.PaintMatte, V(10.6f, .05f, 3.4f), .75f, .75f, .07f, 26, NHCol.Red); I(NHMat.PaintMatte, V(10.6f, h - .13f, 3.4f), V(1.7f, .06f, 1.7f), NHCol.Black); Ekran(5, 3.6f, Z - .14f, 0, 3.4f, 1.6f, NHCol.Red, 6); Ekran(-5, 3.6f, Z - .14f, 0, 3.4f, 1.6f, NHCol.Cyan, 6); Sign(inn, "İTFAİYE", V(0, 4.9f, Z - .14f), 6); Who(V(-10, 0, -4.4f), 120, 0); Who(V(.2f, 0, 4.6f), 200, 4); Who(V(9.2f, 0, -5.4f), 250, 0);
        }

        // ------------------------------------------------------------ MOBİLYA SARAYI
        private void MobilyaIc(float w, float d)
        {
            float X = w * .5f - .3f, Z = d * .5f - .3f, h = FH; Ic(X, Z, h, NHMat.IcParke, 1.8f, NHMat.IcSiva, NHMat.IcSiva, 2.8f, NHMat.Concrete); for (int k = 0; k < 3; k++) { RaySpot(-10 + k * 10, h - .12f, -5.5f, 7, 5); RaySpot(-10 + k * 10, h - .12f, 4, 7, 5); Light(V(-10 + k * 10, 3.3f, -5), Sicak, 13, 3.4f); Light(V(-10 + k * 10, 3.3f, 5), Sicak, 13, 3.2f); }
            void Kart(float x, float z) { inn.Cylinder(NHMat.PaintMatte, V(x, .05f, z), .012f, .012f, .95f, 6, NHCol.Black); I(NHMat.PaintMatte, V(x, 1.05f, z), V(.24f, .17f, .02f), NHCol.White); I(NHMat.Neon, V(x, 1.06f, z - .012f), V(.17f, .035f, .005f), NHCol.Amber); }
            // Bölme duvarları
            Kap(NHMat.IcGul, -10.6f, 1.5f, .9f, 8, 3, .16f, 1.8f, true); Kap(NHMat.IcMermerGri, 10.6f, 1.5f, .9f, 8, 3, .16f, 2.4f, true); foreach (int s in new[] { -1, 1 }) I(NHMat.Neon, V(s * 6.58f, 1.5f, .9f), V(.03f, 3, .18f), s < 0 ? NHCol.Magenta : NHCol.Amber);
            // 1: deri oturma odası (sol ön)
            Kap(NHMat.IcHaliBej, -10.4f, .058f, -4.6f, 5.6f, .012f, 4.6f, 2); Mob("sofa_03", -10.4f, .05f, -.1f - .7f, 180); Mob("modern_coffee_table_02", -10.4f, .05f, -3.6f, 0); Mob("mid_century_lounge_chair", -7.8f, .05f, -4.2f, -70); Mob("modern_arm_chair_01", -13, .05f, -4.4f, 70); Mob("ottoman_01", -9.4f, .05f, -5.8f, 10); Mob("potted_plant_01", -13.9f, .05f, -.2f, 0); YaprakTablo(-10.4f, 2.1f, .78f, 0, 2.2f, 1.2f, true); CicekliVazo(-10.3f, .42f, -3.6f); Mob("side_table_01", -8.3f, .05f, -.6f, 180); Kart(-7.1f, -5.8f);
            // 2: yemek salonu (ortada, avize altında)
            Kap(NHMat.IcMermerSiyah, 0, .06f, -4.6f, 5.4f, .05f, 5, 2.4f); Mob("dining_table", 0, .085f, -4.6f, 0, 1.15f); foreach (int s in new[] { -1, 1 }) for (int q = -1; q < 2; q++) Mob("dining_chair_02", q * .78f, .085f, -4.6f + s * 1.15f, s > 0 ? 0 : 180); Mob("Chandelier_03", 0, h - .1f, -4.6f, 0, 1.2f, false); Mob("ceramic_vase_01", 0, 1.1f, -4.6f, 0, 1, false); Kart(2.9f, -6.9f);
            // 3: siberpunk salon (sağ ön)
            Kap(NHMat.IcHaliLacivert, 10.4f, .058f, -4.6f, 5.6f, .012f, 4.6f, 2); Mob("sofa_02", 13.3f, .05f, -4.4f, -90, 1.25f); Mob("coffee_table_round_01", 10.9f, .05f, -4.4f, 0); Mob("greenchair_01", 10.2f, .05f, -6.4f, 15); Mob("armchair_01", 8.4f, .05f, -4.4f, 90); Ekran(10.6f, 1.9f, .77f, 0, 3, 1.5f, NHCol.Magenta, 5); Mob("modern_wooden_cabinet", 10.6f, .05f, .5f, 180); Cerceve(NHCol.Magenta, 10.6f, h - .16f, -4.4f, 5, 4, .05f); Mob("potted_plant_02", 13.8f, .05f, -.1f, 0); Kart(7.2f, -6.6f);
            // 4: yatak odası (sol arka)
            Kap(NHMat.IcHaliBej, -10.6f, .058f, 6.6f, 5.4f, .012f, 4.4f, 2); Kap(NHMat.IcKadife, -10.6f, .85f, Z - .16f, 2.5f, 1.5f, .16f, 1.2f, true); Kap(NHMat.IcMese, -10.6f, .22f, 9.15f, 2.2f, .3f, 2.35f, 1.4f, true); Yumusak(NHMat.PaintMatte, NHCol.White, V(-10.6f, .5f, 9.15f), V(1.05f, .15f, 1.125f)); Yumusak(NHMat.PaintMatte, NHCol.Navy, V(-10.6f, .6f, 8.55f), V(1.1f, .1f, .65f)); foreach (int s in new[] { -1, 1 }) { Yumusak(NHMat.PaintMatte, NHCol.Cream, V(-10.6f + s * .52f, .75f, 9.95f), V(.425f, .11f, .25f)); Mob("side_table_01", -10.6f + s * 1.6f, .05f, Z - .4f, 180); Mob("lamba_kubbe", -10.6f + s * 1.6f, h - 1.8f, Z - .5f, 0, 1, false); } Mob("drawer_cabinet", -X + .35f, .05f, 6, 90); Mob("chinese_cabinet", -X + .35f, .05f, 3.6f, 90); DalgaAyna(-6.2f, 1.6f, Z - .1f, 0); Mob("ottoman_01", -10.6f, .05f, 7.3f, 0); Kart(-7.8f, 5.4f);
            // 5: çalışma ve kitaplık (orta arka)
            Kap(NHMat.IcHaliLacivert, 0, .058f, 7, 4.4f, .012f, 3.6f, 2); Mob("wooden_table_02", 0, .05f, 7, 180, 1.25f); Mob("greenchair_01", 0, .05f, 8.1f, 180); Mob("classic_laptop", 0, 1.05f, 7, 0, .8f, false); foreach (float x in new[] { -2.6f, -1.55f, 1.55f, 2.6f }) { Mob("shelf_01", x, .05f, Z - .25f, 180); for (int k = 0; k < 4; k++) if ((k + (int)(x * 3)) % 3 != 0) Mob("book_encyclopedia_set_01", x, .35f + k * .44f, Z - .25f, 180, .9f, false); } Mob("vintage_grandfather_clock_01", 0, .05f, Z - .35f, 180); Kart(2, 5.4f);
            // Kasa
            Kap(NHMat.IcMese, 10, .54f, 7, 5, 1.02f, .75f, 1.5f, true); Kap(NHMat.IcMermerBeyaz, 10, 1.08f, 7, 5.2f, .06f, .9f, 2.2f); I(NHMat.Neon, V(10, .12f, 6.6f), V(4.8f, .03f, .02f), NHCol.Amber); Mob("classic_laptop", 11, 1.11f, 7.1f, 0, .8f, false); Mob("cashregister_01", 9, 1.11f, 7.1f, 0, .75f, false); Who(V(10, 0, 7.9f), 180, 4); Pano(NHMat.IcKaraAhsap, false, Z - .12f, 6.6f, 13.8f, .2f, 3.5f, 1.8f, 1.6f); Sign(inn, "MOBİLYA SARAYI", V(10.2f, 2.8f, Z - .24f), 5.4f); Mob("potted_plant_01", 13.8f, .05f, 9.8f, 0); Mob("potted_plant_01", 6.7f, .05f, 9.8f, 60);
            Who(V(-4.2f, 0, -6.4f), 40, 0); Who(V(4.8f, 0, 3.2f), 200, 0); Who(V(-5.4f, 0, 5.2f), 280, 0); foreach (int s in new[] { -1, 1 }) Kamera(s * (X - .4f), 3.6f, -Z + .5f, s * 30); YanginTupu(6.4f, .3f, 1.1f, 0);
        }

        // ------------------------------------------------------------ OTO GALERİ
        private void GaleriIc(float w, float d)
        {
            float X = w * .5f - .3f, Z = d * .5f - .3f, h = FH; Ic(X, Z, h, NHMat.IcMermerSiyah, 3, NHMat.IcMermerGri, NHMat.IcSiva, 3, NHMat.Concrete); Yansi(0, 1.9f, 0, X * 2, h, Z * 2);
            for (int k = 0; k < 4; k++) { float x = -12 + k * 8; Cerceve(NHCol.ColdWhite, x, h - .3f, -2.5f, 5.4f, 3.2f, .16f); I(NHMat.Lamp, V(x, h - .3f, -2.5f), V(3.4f, .04f, .3f), NHCol.ColdWhite); Light(V(x, 3.4f, -2.5f), Beyaz, 9, 9); Yerlestir(x + 4, 0, -5.6f, 0, () => { I(NHMat.PaintMatte, V(0, .55f, 0), V(.07f, 1.1f, .07f), NHCol.Black, true); Ekran(0, 1.3f, 0, 0, .62f, .42f, NHCol.Cyan, 5); }); }
            Light(V(0, 3.3f, 6), Beyaz, 13, 7); foreach (int s in new[] { -1, 1 }) Light(V(s * 11.5f, 3.2f, 6), Sicak, 12, 7);
            // Duvarda ışık çizgileri, dev marka yazısı
            for (int k = 0; k < 9; k++) { float x = -15.2f + k * 3.8f; if (Mathf.Abs(x) < 5) continue; I(NHMat.Neon, V(x, h * .5f, Z - .08f), V(.04f, h - .3f, .02f), k % 2 == 0 ? NHCol.Cyan : NHCol.Magenta); } Pano(NHMat.IcKaraAhsap, false, Z - .12f, -4.8f, 4.8f, .2f, 3.8f, 2.4f, 1.6f); Sign(inn, v.sign, V(0, 2.9f, Z - .24f), 7.6f);
            // Banko
            Kap(NHMat.IcMermerBeyaz, 0, .54f, 6.5f, 7, 1.02f, .75f, 2.4f, true); Kap(NHMat.IcMermerSiyah, 0, 1.08f, 6.5f, 7.2f, .06f, .9f, 2.2f); I(NHMat.Neon, V(0, .12f, 6.1f), V(6.9f, .04f, .02f), NHCol.Cyan); foreach (int s in new[] { -1, 1 }) { Mob("classic_laptop", s * 2, 1.11f, 6.6f, 0, .8f, false); Who(V(s * 1.9f, 0, 7.4f), 180, 4); } CicekliVazo(0, 1.11f, 6.5f);
            // Bekleme salonu (sol arka)
            Kap(NHMat.IcHaliBej, -11.4f, .058f, 6, 5.6f, .012f, 5, 2); Mob("sofa_03", -11.4f, .05f, Z - .8f, 180); Mob("mid_century_lounge_chair", -14.2f, .05f, 6, 80); Mob("mid_century_lounge_chair", -8.7f, .05f, 6, -80); Mob("modern_coffee_table_02", -11.4f, .05f, 6.2f, 0); Mob("espresso", -15.7f, 1, 8.4f, 90, 1, false); Kap(NHMat.IcKaraAhsap, -15.9f, .5f, 8.3f, .8f, .92f, 2, 1.6f, true); KartonBardak(-11.2f, .42f, 6.1f, 0); Mob("potted_plant_01", -15.8f, .05f, 3.6f, 0); Who(V(-11.9f, .04f, Z - .9f), 180, 1);
            // Satış masaları ve jant, renk duvarı (sağ arka)
            foreach (float x in new[] { 8.4f, 13 }) { Kap(NHMat.IcMermerBeyaz, x, .77f, 6.6f, 1.9f, .05f, .95f, 2, true); foreach (int s in new[] { -1, 1 }) I(NHMat.PaintChrome, V(x + s * .8f, .4f, 6.6f), V(.05f, .7f, .8f), NHCol.Chrome); Mob("classic_laptop", x + .3f, .8f, 6.7f, 0, .8f, false); Mob("modern_arm_chair_01", x, .05f, 7.7f, 180, .9f); foreach (int s in new[] { -1, 1 }) Mob("dining_chair_02", x + s * .5f, .05f, 5.6f, 180); Who(V(x, .04f, 7.6f), 180, 1); } Who(V(8.9f, .03f, 5.65f), 0, 1);
            for (int k = 0; k < 6; k++) { float z = -7 + k * 1.5f; Yerlestir(X - .2f, 2.3f, z, 90, () => { I(NHMat.PaintMatte, V(0, 0, .05f), V(1.2f, 1.2f, .05f), NHCol.Black); I(NHMat.Neon, V(0, -.62f, 0), V(1.2f, .025f, .04f), NHCol.Cyan); }); Jant(X - .36f, 2.3f, z, 0, k); I(NHMat.Paint, V(-X + .1f, 2.3f, z), V(.06f, 1.7f, 1.2f), new[] { NHCol.Red, NHCol.Blue, NHCol.Purple, NHCol.Teal, NHCol.Orange, NHCol.White }[k]); I(NHMat.Neon, V(-X + .12f, 1.4f, z), V(.04f, .02f, 1.2f), NHCol.Magenta); }
            Mob("potted_plant_01", X - .6f, .05f, 3.4f, 0); Mob("potted_plant_01", X - .6f, .05f, Z - .7f, 60); YaprakTablo(X - .12f, 2.2f, 6.4f, 90, 2.4f, 1.4f, true); Mob("holo_pano", 5.4f, .05f, 3.6f, 180, .9f); Mob("holo_pano", -5.4f, .05f, 3.6f, 180, .9f); Who(V(-7.4f, 0, -5.8f), 30, 0); Who(V(3.8f, 0, -5.9f), 330, 0); Who(V(4.6f, 0, -5.4f), 250, 0); foreach (int s in new[] { -1, 1 }) Kamera(s * (X - .4f), 3.6f, -Z + .5f, s * 30);
        }

        // ------------------------------------------------------------ YERALTI GARAJI
        private void GarajIc(float w, float d, float h)
        {
            float X = w * .5f - .4f, Z = d * .5f - .4f; Ic(X, Z, h, NHMat.IcKafeTas, 2.4f, NHMat.Concrete, NHMat.Concrete, 2.6f, NHMat.Concrete); Yansi(0, 2.2f, 0, X * 2, h, Z * 2);
            for (int k = 0; k < 5; k++) { I(NHMat.PaintMatte, V(0, h - .28f, -8 + k * 4), V(X * 2, .3f, .16f), NHCol.DarkGrey); I(NHMat.PaintMatte, V(0, h - .12f, -8 + k * 4), V(X * 2, .04f, .34f), NHCol.DarkGrey); }
            // Orta istasyon: altıgen ışık ve ikaz çizgisi
            for (int k = 0; k < 6; k++) { float a = (k * 60 + 30) * Mathf.Deg2Rad; Yerlestir(Mathf.Cos(a) * 2.5f, h - .5f, Mathf.Sin(a) * 2.5f, -k * 60 - 30 + 90, () => I(NHMat.Lamp, V(0, 0, 0), V(2.88f, .06f, .1f), k % 2 == 0 ? NHCol.ColdWhite : NHCol.Cyan)); } Ikaz(-3.1f, 3.1f, -6.2f); Ikaz(-3.1f, 3.1f, 6.2f); Light(V(0, 4.1f, 0), Beyaz, 14, 5);
            // Sol: lift ve üstünde araba
            Mob("lift_iki", -8, .05f, 2.4f, 180); Car(-8, 1.55f, 2.4f, 180, NHModels.Lodos, NHCol.Purple); inn.Set(ext.M); Ikaz(-10.3f, -5.7f, 5.4f); Ikaz(-10.3f, -5.7f, -.6f); Light(V(-8, 4.2f, 2.4f), new Color(1f, .45f, .85f), 11, 7); Who(V(-7.2f, 0, 1.2f), 250, 4);
            // Sağ: robot kaynak hücresi
            Mob("robot_kol", 9, .05f, 6.4f, 180); Light(V(9, 4.2f, 6.4f), new Color(.4f, .85f, 1f), 11, 7); Who(V(5, 0, 6), 90, 4);
            // Tezgâh ve takım duvarı (sağ ön)
            Kap(NHMat.IcEskiMese, X - .55f, .93f, -3.5f, 1, .07f, 6.4f, 1.4f, true); for (int k = 0; k < 4; k++) I(NHMat.PaintMatte, V(X - .55f, .47f, -6.5f + k * 2), V(.85f, .88f, .08f), NHCol.DarkGrey, true); I(NHMat.PaintMatte, V(X - .1f, 2, -3.5f), V(.05f, 1.6f, 6.2f), NHCol.Lead); for (int k = 0; k < 22; k++) { float z = -6.3f + k * .27f, l = .24f + .2f * Mathf.Abs(Mathf.Sin(k * 2.1f)); I(NHMat.PaintChrome, V(X - .15f, 2.5f - l * .5f, z), V(.02f, l, .035f), NHCol.LightGrey); I(NHMat.PaintMatte, V(X - .15f, 1.8f - l * .3f, z), V(.04f, l * .6f, .05f), k % 3 == 0 ? NHCol.Red : k % 3 == 1 ? NHCol.Yellow : NHCol.Black); } I(NHMat.Lamp, V(X - .3f, 2.95f, -3.5f), V(.12f, .05f, 6), NHCol.ColdWhite); Light(V(X - 1.6f, 2.8f, -3.5f), Beyaz, 9, 7); foreach (float z in new[] { -5.6f, -3.2f, -1.4f }) Mob("tool_cart", X - 2.2f, .05f, z, -90); Mob("classic_laptop", X - .55f, .97f, -2, -90, .9f, false); Mob("lamba_kubbe", X - .6f, h - 2.2f, -5, 0, 1, false);
            // Jant duvarı ve lastik yığınları (sol ön)
            for (int row = 0; row < 2; row++) for (int k = 0; k < 6; k++) { float z = -8.6f + k * 1.05f, y = 1.6f + row * 1.05f; Jant(-X + .3f, y, z, 180, k + row * 2); I(NHMat.PaintChrome, V(-X + .12f, y - .46f, z), V(.12f, .03f, .5f), NHCol.Lead); } I(NHMat.Neon, V(-X + .1f, 3.25f, -6), V(.04f, .04f, 6.4f), NHCol.Magenta); I(NHMat.Neon, V(-X + .1f, 1.02f, -6), V(.04f, .04f, 6.4f), NHCol.Cyan); Light(V(-X + 1.8f, 3, -6), Beyaz, 9, 6);
            for (int k = 0; k < 3; k++) for (int q = 0; q < 4 - k; q++) { inn.Lathe(NHMat.Solid, V(-11.6f + k * .82f, .05f + q * .25f, 7.9f), new[] { new Vector2(.2f, .03f), new Vector2(.3f, 0), new Vector2(.36f, .05f), new Vector2(.37f, .12f), new Vector2(.36f, .19f), new Vector2(.3f, .24f), new Vector2(.2f, .21f), new Vector2(.19f, .12f), new Vector2(.2f, .03f) }, 26, NHCol.Rubber); } col.Box(inn.M, V(-10.8f, .5f, 7.9f), V(2.5f, 1, .8f));
            // Arka duvar
            Mob("steel_frame_shelves_03", -6.6f, .05f, Z - .45f, 180); Mob("steel_frame_shelves_03", -4, .05f, Z - .45f, 180); for (int k = 0; k < 6; k++) Mob("medical_box", -7.4f + k * .75f, 2.36f, Z - .45f, 180, .9f, false); for (int t = 0; t < 18; t++) RafKutu(t < 9 ? -7.4f + t % 3 * .8f : -4.8f + t % 3 * .8f, .12f + t % 9 / 3 * .72f, Z - .45f, t); Mob("dolap_boy", 1.6f, .05f, Z - .4f, 180); Mob("dolap_boy", 2.85f, .05f, Z - .4f, 180); Mob("kasa_silah", -1.4f, .05f, Z - .6f, 180, .8f); Mob("otomat_m", .1f, .05f, Z - .45f, 180); Ekran(-6, 3.3f, Z - .1f, 0, 2.6f, 1.2f, NHCol.Magenta, 5); Ekran(6.2f, 3.3f, Z - .1f, 0, 2.6f, 1.2f, NHCol.Cyan, 5); Mob("korean_fire_extinguisher_01", 4.2f, .05f, Z - .4f, 180, .9f, false); Mob("hoparlor", -2.6f, 2.4f, Z - .25f, 180, 1.4f, false);
        }
    }
}
