using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Gerçek kaplama ve mobilyayla döşenmiş iç mekânlar: Westport (otel lobisi + kulüp).</summary>
    public partial class NHVenueBuild
    {
        public readonly List<NHMob> mobs = new List<NHMob>(); public readonly List<(Vector3 p, Quaternion q, Vector3 b)> yansi = new List<(Vector3, Quaternion, Vector3)>();
        /// <summary>Mobilya. yaw 0: önü arka duvara (+Z), 180: girişe bakar.</summary>
        private void Mob(string ad, float x, float y, float z, float yaw = 0, float s = 1, bool carp = true) => mobs.Add(new NHMob { ad = ad, p = W(V(x, y, z)), yaw = YawW(yaw), s = s, carp = carp });
        private void Yansi(float x, float y, float z, float w, float h, float d) => yansi.Add((W(V(x, y, z)), Quaternion.Euler(0, YawW(0), 0), V(w, h, d)));
        /// <summary>Kaplama levhası: merkez, boy, dokunun metre cinsinden tekrarı.</summary>
        private void Kap(NHMat m, float x, float y, float z, float w, float h, float d, float t, bool carp = false) => Tex(inn, m, V(x, y, z), V(w, h, d), t, carp);
        /// <summary>Altın çıta.</summary>
        private void Cita(float x, float y, float z, float w, float h, float d) => I(NHMat.PaintChrome, V(x, y, z), V(w, h, d), NHCol.Yellow);
        private void Seritli(float x, float y, float z, float w, float h, float d, NHCol c) => I(NHMat.Lamp, V(x, y, z), V(w, h, d), c);
        private static readonly Color Sicak = new Color(1f, .78f, .52f);

        private void Sutun(float x, float z, float h, float g, NHMat m) { Kap(m, x, h * .5f, z, g, h, g, 2.2f, true); Kap(NHMat.IcMermerSiyah, x, .14f, z, g + .16f, .28f, g + .16f, 2); Cita(x, .3f, z, g + .1f, .05f, g + .1f); Cita(x, h - .45f, z, g + .1f, .05f, g + .1f); Kap(NHMat.IcMermerSiyah, x, h - .21f, z, g + .16f, .42f, g + .16f, 2); }
        /// <summary>Lambri: ahşap pano, altın çerçeve. Duvar z = sabit (yan = false) ya da x = sabit.</summary>
        private void Pano(NHMat m, bool yan, float sabit, float bas, float son, float y0, float y1, float adim, float t)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((son - bas) / adim)); float a = (son - bas) / n; for (int k = 0; k < n; k++) { float c = bas + (k + .5f) * a, h = y1 - y0, y = (y0 + y1) * .5f; if (yan) Kap(m, sabit, y, c, .08f, h, a - .1f, t); else Kap(m, c, y, sabit, a - .1f, h, .08f, t); float g = bas + k * a; if (yan) Cita(sabit, y, g, .1f, h, .05f); else Cita(g, y, sabit, .05f, h, .1f); }
        }

        /// <summary>Wyndham lobisi: x -6.8 ile 47.7, z -19.8 ile 19.7, tavan 6.4 m. Kapı x = 18.</summary>
        private void WestportLobi(float lx, float z, float h, float d)
        {
            const float x0 = -6.8f, x1 = 47.7f; float cx = (x0 + x1) * .5f, w = x1 - x0;
            // Zemin: krem mermer, siyah bordür, girişten resepsiyona lacivert halı
            Kap(NHMat.IcMermerSiyah, cx, .04f, 0, w, .03f, d - .4f, 3.2f); WynOrta(lx, -5, h); foreach (float q in new[] { x0 + 1.2f, x1 - 1.2f, x0 + 2.6f, x1 - 2.6f }) Kap(NHMat.IcMermerBeyaz, q, .047f, 0, .5f, .03f, d - 1, 3); foreach (float q in new[] { z - 6.4f, z - 7.6f }) Kap(NHMat.IcMermerBeyaz, cx, .046f, q, w, .03f, .45f, 3);
            // Tavan: ahşap kirişli kasetler, içlerinde gizli sıcak ışık
            Kap(NHMat.IcSiva, cx, h - .06f, 0, w, .05f, d - .4f, 4); for (float q = x0 + 4.2f; q < x1 - 1; q += 6.05f) Kap(NHMat.IcGul, q, h - .27f, 0, .42f, .42f, d - .4f, 1.6f); for (float q = -z + 5; q < z - 1; q += 6.6f) { Kap(NHMat.IcGul, cx, h - .29f, q, w, .44f, .42f, 1.6f); Seritli(cx, h - .13f, q + .3f, w - .5f, .05f, .06f, NHCol.WarmWhite); Seritli(cx, h - .13f, q - .3f, w - .5f, .05f, .06f, NHCol.WarmWhite); }
            // Duvarlar: resepsiyon arkasında arkadan aydınlatılmış oniks, yanlarda traverten ve gül ağacı
            Kap(NHMat.IcTraverten, cx, h * .5f, z - .36f, w, h, .1f, 4); Kap(NHMat.IcOniks, lx, 2.9f, z - .47f, 15, 4.6f, .12f, 4.6f); foreach (float y in new[] { .58f, 5.22f }) Cita(lx, y, z - .5f, 15.2f, .07f, .14f); foreach (int s in new[] { -1, 1 }) { Cita(lx + s * 7.58f, 2.9f, z - .5f, .07f, 4.7f, .14f); Seritli(lx + s * 7.75f, 2.9f, z - .43f, .08f, 4.6f, .05f, NHCol.WarmWhite); }
            Kap(NHMat.IcTraverten, x1 - .06f, h * .5f, 0, .1f, h, d - .4f, 4); Pano(NHMat.IcGul, true, x1 - .14f, -z + 1, z - 1, .2f, 3.3f, 2.4f, 1.8f); Kap(NHMat.IcTraverten, x0 + .06f, h * .5f, 0, .1f, h, d - .4f, 4); Pano(NHMat.IcGul, true, x0 + .14f, -z + 1, z - 1, .2f, 3.3f, 2.4f, 1.8f);
            foreach (float q in new[] { x0 + .16f, x1 - .16f }) { Seritli(q, 3.42f, 0, .07f, .05f, d - 2, NHCol.WarmWhite); for (int k = 0; k < 4; k++) Mob("fancy_picture_frame_01", q + (q < cx ? .06f : -.06f), 1.35f, -12.6f + k * 7.2f, q < cx ? 90 : -90, 2.4f, false); }
            foreach (int s in new[] { -1, 1 }) Sutun(lx + s * 7.6f, 10.4f, h, .9f, NHMat.IcMermerBeyaz);
            // Resepsiyon: siyah mermer banko, beyaz tabla, altın süpürgelik ışığı
            Kap(NHMat.IcMese, lx, .56f, z - 4, 13, 1.08f, .7f, 1.2f, true); for (int k = 0; k < 86; k++) inn.Cylinder(NHMat.IcMese, V(lx - 6.4f + k * .1506f, .12f, z - 4.36f), .055f, .055f, .98f, 7, NHCol.White); for (int k = 0; k < 60; k++) inn.Ellipsoid(NHMat.Paint, V(lx - 6.4f + k * .217f, .12f, z - 4.47f), Vector3.one * .08f, 7, 5, k % 2 == 0 ? NHCol.LightGrey : NHCol.DarkGrey); Kap(NHMat.IcMermerBeyaz, lx, 1.13f, z - 4.05f, 13.3f, .08f, .95f, 3); Seritli(lx, 1.05f, z - 4.42f, 12.8f, .05f, .04f, NHCol.Amber); Cita(lx, .1f, z - 4.37f, 13, .16f, .05f); 
            foreach (int s in new[] { -1, 0, 1 }) { float q = lx + s * 3.8f; I(NHMat.Paint, V(q, 1.42f, z - 3.9f), V(.56f, .36f, .04f), NHCol.Black); I(NHMat.Neon, V(q, 1.42f, z - 3.87f), V(.5f, .3f, .01f), NHCol.Blue); I(NHMat.Paint, V(q, 1.2f, z - 3.9f), V(.06f, .12f, .06f), NHCol.Chrome); Who(V(q, 0, z - 3.1f), 180, 4, s == 0 ? 6 : s < 0 ? 3 : 22); Mob("modern_ceiling_lamp_01", q, h - .3f, z - 4.1f, 0, 2.2f, false); } Mob("ceramic_vase_01", lx - 6, 1.17f, z - 4, 0, 1.4f, false); Mob("potted_plant_04", lx + 6, 1.17f, z - 4, 0, 1.5f, false); Kap(NHMat.IcGul, lx, .55f, z - .9f, 13, 1.1f, .5f, 1.8f, true); Sign(inn, "RESEPSİYON", V(lx, 4.2f, z - .62f), 7); Mob("mantel_clock_01", lx, 1.1f, z - .9f, 180, 1.8f, false);
            // Avizeler
            
            // Oturma grupları: iki yanda ikişer, chesterfield + deri berjer + mermer sehpa, hâlı üstünde
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++)
            {
                float gx = lx + s * 14.5f, gz = -9.5f + k * 11.5f; Kap(NHMat.IcHaliBej, gx, .064f, gz, 7, .025f, 6, 2.2f); foreach (int e in new[] { -1, 1 }) { Cita(gx + e * 3.52f, .066f, gz, .06f, .026f, 6.1f); Cita(gx, .066f, gz + e * 3.02f, 7.1f, .026f, .06f); } string kan = k == 0 ? "sofa_02" : "sofa_03"; float ks = k == 0 ? 1.25f : 1f;
                Mob(kan, gx, .07f, gz + 2.05f, 180, ks); Mob(kan, gx, .07f, gz - 2.05f, 0, ks); Mob("coffee_table_round_01", gx, .07f, gz, 0, 1); Mob("ceramic_vase_01", gx + .1f, .56f, gz + .1f, 0, .8f, false); foreach (int e in new[] { -1, 1 }) Mob(k == 0 ? "modern_arm_chair_01" : "mid_century_lounge_chair", gx + e * 2.5f, .07f, gz, e < 0 ? 90 : -90, 1);
                Mob("side_table_01", gx + 1.75f * (k == 0 ? 1 : 1.1f), .07f, gz + 2.1f, 0, 1, false); Mob("potted_plant_02", gx - 3, .07f, gz + 2.6f, 40, 1.35f); Mob("Chandelier_01", gx, h - .3f, gz, 0, 1.9f, false); Light(V(gx, h - 2.9f, gz), Sicak, 18, 2.6f); if (k == 0 || s > 0) { Who(V(gx - .45f, .08f, gz + 1.85f), 180, 1); Who(V(gx + .5f, .08f, gz - 1.85f), 0, 1); } if (k == 1) Who(V(gx + 2.45f, .08f, gz), -90, 1);
            }
            foreach (int s in new[] { -1, 1 }) { Mob("potted_plant_01", lx + s * 2.9f, .05f, -z + 1.6f, 0, 1.7f); Mob("potted_plant_01", lx + s * 8.6f, .05f, z - 1.6f, 90, 1.6f); }
            // Lobi bar: x 40-47, arka köşe
            float bx = 41.6f, bz = z - 3.2f; Kap(NHMat.IcOniks, bx, .56f, bz, 8.4f, 1.08f, .6f, 3, true); Kap(NHMat.IcMermerSiyah, bx, 1.13f, bz, 8.7f, .08f, .85f, 3); Seritli(bx, .1f, bz - .33f, 8.3f, .05f, .04f, NHCol.Amber); Kap(NHMat.IcGul, bx, 1.75f, z - .62f, 8.4f, 3.1f, .1f, 1.8f); for (int r0 = 0; r0 < 3; r0++) { float y = 1.25f + r0 * .62f; Kap(NHMat.IcMese, bx, y, z - .78f, 8.2f, .05f, .34f, 1.5f); Seritli(bx, y - .04f, z - .66f, 8, .02f, .04f, NHCol.WarmWhite); for (int k = 0; k < 9; k++) Mob("wine_bottles_01", bx - 3.6f + k * .9f, y + .025f, z - .8f, 180, 1.1f, false); }
            for (int k = 0; k < 6; k++) { float q = bx - 3.5f + k * 1.4f; Mob("bar_chair_round_01", q, .05f, bz - .85f, 0, 1.05f); if (k % 2 == 1) Who(V(q, .35f, bz - .85f), 0, 1); } Who(V(bx - 1, 0, bz + .9f), 180, 4, 5); foreach (int s in new[] { -1, 0, 1 }) Mob("modern_ceiling_lamp_01", bx + s * 2.6f, h - 1.6f, bz, 0, 1.6f, false); Light(V(bx, 3.2f, bz - .6f), Sicak, 13, 6); Light(V(lx, 3.6f, z - 2.4f), Sicak, 16, 7); Do(V(bx, 0, bz - 1.2f), "[E] Lobi bardan söyle", "menu", "west", 3);
            Mob("vintage_grandfather_clock_01", lx - 10.5f, .05f, z - .75f, 180, 1.15f);
            // Asansör: siyah mermer söve, fırça çelik kapı
            Kap(NHMat.IcMermerSiyah, lx + 14, 1.9f, z - .5f, 4.6f, 3.8f, .16f, 3); foreach (int s in new[] { -1, 1 }) I(NHMat.PaintChrome, V(lx + 14 + s * .56f, 1.3f, z - .6f), V(1.08f, 2.6f, .08f), NHCol.Grey); Cita(lx + 14, 2.68f, z - .6f, 2.4f, .06f, .12f); I(NHMat.Neon, V(lx + 14, 3, z - .6f), V(.7f, .2f, .05f), NHCol.Amber);
            Do(V(lx, 0, z - 5.4f), "[E] Resepsiyon: oda kirala", "otel"); Do(V(lx + 14, 0, z - 1.9f), "[E] Asansör: kat seç", "asansor", "", 2.4f); spots.Add(new Spot { act = "homeexit", p = W(V(lx + 12, .1f, z - 3.4f)), r = 0, prompt = "" }); Who(V(lx + 2.6f, 0, z - 6), 0, 0); Who(V(lx - 4, 0, -5.4f), 90, 4); Yansi(lx, 2.6f, -1, w, h, d);
        }

        /// <summary>Westport kulübünün kaplamaları: kadife paneller, siyah mermer, oniks bar, chesterfield localar. Dans pisti ve ışıklar ClubRoom'dan gelir.</summary>
        private void WestportKulup(float cx, float z, float h, float d)
        {
            const float x0 = -47.7f, x1 = -7.2f; float w = x1 - x0, m = (x0 + x1) * .5f;
            Kap(NHMat.IcMermerSiyah, m, .035f, 0, w, .025f, d - .4f, 3); foreach (float q in new[] { x0 + .08f, x1 - .08f }) { Kap(NHMat.IcLambri, q, h * .5f, 0, .1f, h, d - .4f, 3); }
            Pano(NHMat.IcKadife, true, x1 - .16f, -z + 1, z - 1, .5f, 3.6f, 1.6f, 1.4f); foreach (float y in new[] { .48f, 3.62f }) Cita(x1 - .17f, y, 0, .1f, .05f, d - 2); Seritli(x1 - .2f, 3.75f, 0, .06f, .05f, d - 2, NHCol.Amber); Kap(NHMat.IcLambri, m, h * .5f, z - .36f, w, h, .1f, 3); Kap(NHMat.IcJakar, m, 4.9f, z - .43f, w - 1, 2.4f, .06f, 2);
            for (float q = x0 + 3; q < x1 - 1; q += 4.6f) Kap(NHMat.IcLambri, q, h - .18f, 0, .3f, .32f, d - .4f, 2);
            // Bar yüzü ve arka duvar
            Kap(NHMat.IcOniks, -42.46f, .56f, 2, .06f, 1.02f, 16, 3); Kap(NHMat.IcMermerBeyaz, -43, 1.16f, 2, 1.15f, .06f, 16.2f, 3); Seritli(-42.4f, 1.1f, 2, .04f, .04f, 16, NHCol.Amber); for (int y = 0; y < 4; y++) { Kap(NHMat.IcMese, -46.75f, 1 + y * .72f, 2, .42f, .05f, 15.4f, 1.5f); Seritli(-46.95f, .97f + y * .72f, 2, .04f, .02f, 15.2f, NHCol.Amber); } Kap(NHMat.IcOniks, -47.35f, 2.2f, 2, .08f, 3.2f, 15.6f, 3); for (int k = 0; k < 11; k++) for (int y = 0; y < 4; y++) Mob("wine_bottles_01", -46.7f, 1.025f + y * .72f, -4.9f + k * 1.38f, 90, 1.25f, false); for (int k = 0; k < 6; k++) Mob("bar_chair_round_01", -41.8f, .05f, -4 + k * 2.4f, -90, 1.08f, false); for (int k = 0; k < 4; k++) Mob("modern_ceiling_lamp_01", -43, h - 1.3f, -3.8f + k * 3.9f, 0, 1.9f, false); Light(V(-42, 3.4f, 2), Sicak, 15, 8);
            // Localar
            for (int k = 0; k < 4; k++) { float q = -13 + k * 7; Kap(NHMat.IcHaliLacivert, -11.4f, .055f, q, 6.6f, .03f, 5.4f, 2); foreach (int e in new[] { -1, 1 }) Cita(-11.4f, .06f, q + e * 2.72f, 6.6f, .03f, .06f); Mob("sofa_02", -8.7f, .07f, q, -90, 1.35f); foreach (int e in new[] { -1, 1 }) Mob("sofa_02", -11.4f, .07f, q + e * 1.95f, e < 0 ? 0 : 180, 1.1f); Mob("modern_coffee_table_02", -11.3f, .07f, q, 0, 1.05f); Mob("wine_bottles_01", -11.2f, .46f, q + .1f, 90, .9f, false); int kac = r.Int(1, 4); for (int e = 0; e < kac; e++) Who(e == 0 ? V(-8.95f, .08f, q) : V(-11.4f, .08f, q + (e == 1 ? 1.75f : -1.75f)), e == 0 ? -90 : e == 1 ? 180 : 0, 1); Light(V(-10.8f, 3.2f, q), new Color(1f, .5f, .28f), 9, 7); }
            for (int k = 0; k < 3; k++) { float q = -9.5f + k * 7; I(NHMat.PaintChrome, V(-14.9f, .5f, q), V(.05f, 1, .05f), NHCol.Yellow, true); } Yansi(cx, 2.4f, 0, w, h, d);
        }

        private static readonly Color Klinik = new Color(.93f, .97f, 1f);
        /// <summary>Hasta yatağı: başı +Z duvarına; başlık paneli, monitör, serum askısı, perde.</summary>
        private void Yatak(float x, float z, bool dolu, NHCol perde)
        {
            I(NHMat.PaintChrome, V(x, .34f, z), V(.92f, .07f, 2.05f), NHCol.LightGrey); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { I(NHMat.PaintChrome, V(x + a * .4f, .17f, z + b * .85f), V(.05f, .3f, .05f), NHCol.LightGrey); inn.Cylinder(NHMat.Solid, V(x + a * .4f, 0, z + b * .85f), .06f, .06f, .05f, 8, NHCol.Black); }
            I(NHMat.Solid, V(x, .5f, z), V(.88f, .24f, 1.98f), NHCol.White, true); I(NHMat.Solid, V(x, .64f, z - .35f), V(.92f, .06f, 1.3f), perde); I(NHMat.Solid, V(x, .67f, z + .72f), V(.6f, .12f, .38f), NHCol.White); foreach (int b in new[] { -1, 1 }) Kap(NHMat.IcMese, x, .68f, z + b * 1.04f, .94f, .62f, .05f, 1.4f); foreach (int a in new[] { -1, 1 }) for (int k = 0; k < 2; k++) I(NHMat.PaintChrome, V(x + a * .48f, .78f + k * .13f, z + .2f), V(.03f, .03f, 1), NHCol.LightGrey);
            // Başucu ünitesi: oksijen çıkışları, okuma ışığı, hasta monitörü
            Kap(NHMat.IcMese, x, 1.55f, z + 1.38f, 2, .34f, .07f, 1.4f); Seritli(x, 1.76f, z + 1.36f, 1.9f, .04f, .06f, NHCol.ColdWhite); for (int k = 0; k < 4; k++) inn.Box(NHMat.Solid, V(x - .6f + k * .2f, 1.55f, z + 1.33f), V(.09f, .09f, .04f), k == 0 ? NHCol.Lime : k == 1 ? NHCol.Yellow : NHCol.LightGrey);
            I(NHMat.Paint, V(x + .78f, 1.95f, z + 1.25f), V(.46f, .34f, .1f), NHCol.LightGrey); I(NHMat.Paint, V(x + .78f, 1.96f, z + 1.195f), V(.4f, .27f, .01f), NHCol.Black); for (int k = 0; k < 3; k++) for (int q = 0; q < 6; q++) I(NHMat.Neon, V(x + .62f + q * .055f, 2.04f - k * .085f + (q == 2 ? .025f : q == 3 ? -.015f : 0), z + 1.186f), V(.05f, .009f, .008f), k == 0 ? NHCol.Lime : k == 1 ? NHCol.Cyan : NHCol.Amber);
            inn.Cylinder(NHMat.PaintChrome, V(x - .72f, 0, z + .75f), .018f, .018f, 2, 8, NHCol.LightGrey); I(NHMat.PaintChrome, V(x - .72f, 1.98f, z + .75f), V(.34f, .025f, .025f), NHCol.LightGrey); I(NHMat.IcCam, V(x - .6f, 1.8f, z + .75f), V(.13f, .26f, .05f), NHCol.Cyan); I(NHMat.Solid, V(x - .72f, .04f, z + .75f), V(.46f, .05f, .46f), NHCol.Grey); if (dolu) Who(V(x + .1f, .22f, z - .1f), 180, 1);
        }
        /// <summary>Perde: raylı, kıvrımlı.</summary>
        private void Perde(float x, float z0, float z1, NHCol c) { I(NHMat.PaintChrome, V(x, 2.75f, (z0 + z1) * .5f), V(.04f, .04f, z1 - z0), NHCol.LightGrey); int n = Mathf.RoundToInt((z1 - z0) / .16f); for (int k = 0; k < n; k++) I(NHMat.Solid, V(x + (k % 2 == 0 ? .035f : -.035f), 1.55f, z0 + (k + .5f) * (z1 - z0) / n), V(.05f, 2.35f, (z1 - z0) / n + .02f), c); }
        private void Duvar(NHMat m, float x, float z, float w, float d, float t) { Kap(m, x, FH * .5f, z, w, FH, d, t, true); bool u = w > d; I(NHMat.Solid, V(x, .95f, z), V(w + (u ? 0 : .05f), .14f, d + (u ? .05f : 0)), NHCol.Teal); I(NHMat.Solid, V(x, .08f, z), V(w + (u ? 0 : .04f), .16f, d + (u ? .04f : 0)), NHCol.DarkGrey); }
        /// <summary>Hastane: giriş salonu + banko, solda acil servis, sağda poliklinikler. Özel hastanede mermer ve meşe, devlette terrazzo ve linolyum.</summary>
        private void Hastane(float w, float d)
        {
            bool ozel = v.name.Contains("Acıbadem"); float X = w * .5f - .25f, Z = d * .5f - .25f; const float h = FH, bz = 1.6f; NHMat zemin = ozel ? NHMat.IcMermerBeyaz : NHMat.IcTerrazzo, duvar = ozel ? NHMat.IcTraverten : NHMat.IcSiva; NHCol perde = ozel ? NHCol.Cream : NHCol.Teal;
            Kap(zemin, 0, .04f, (-Z + bz) * .5f, X * 2, .03f, Z + bz, ozel ? 3.2f : 1.1f); Kap(zemin, 0, .04f, (Z + bz) * .5f, 17, .03f, Z - bz, ozel ? 3.2f : 1.1f); foreach (int s in new[] { -1, 1 }) Kap(NHMat.IcLinolyum, s * (X + 8.5f) * .5f, .04f, (Z + bz) * .5f, X - 8.5f, .03f, Z - bz, 1.2f);
            Mob("wheelchair_01", -9.8f, .05f, -11.2f, 25, 1); Mob("wheelchair_01", -11.2f, .05f, -11.4f, 5, 1); Mob("wheelchair_01", -17.4f, .05f, .2f, 140, 1); Mob("coffeecart_01", 12.6f, .05f, -11.6f, 0, 1.05f); Mob("wetfloorsign_01", 3.4f, .05f, -5.2f, 30, 1); foreach (int s in new[] { -1, 1 }) { Mob("korean_fire_extinguisher_01", s * 9.1f, .05f, 1.1f, 180, .9f, false); Mob("security_camera_02", s * 8.2f, h - .4f, -Z + .4f, 0, 1.2f, false); Mob("hanging_picture_frame_02", s * 14, 1.5f, 1.45f, 180, 1.6f, false); }
            foreach (float q in new[] { -.75f, -.5f }) NHSes.Yer("heart_monitor", W(V(X * q - 2, 1.3f, Z * .6f)), .3f, 9); NHSes.Yer("fluorescent_buzz", W(V(0, 2.8f, 0)), .07f, 14); NHSes.Yer("air_conditioner", W(V(X * .7f, 2.4f, Z * .5f)), .12f, 14);
            // Yer çizgileri: kırmızı acil, mavi poliklinik
            I(NHMat.Solid, V(-9.5f, .06f, -2.4f), V(17, .012f, .16f), NHCol.Red); I(NHMat.Solid, V(9.5f, .06f, -2.4f), V(17, .012f, .16f), NHCol.Blue); foreach (int s in new[] { -1, 1 }) I(NHMat.Solid, V(s * 1f, .06f, -7.4f), V(.16f, .012f, 10), s < 0 ? NHCol.Red : NHCol.Blue);
            Kap(NHMat.IcTavan, 0, h - .1f, 0, X * 2, .05f, Z * 2, 2.4f); for (float x = -X + 3; x < X; x += 4.8f) for (float z = -Z + 3; z < Z; z += 5.2f) { I(NHMat.PaintChrome, V(x, h - .13f, z), V(1.3f, .03f, .7f), NHCol.LightGrey); I(NHMat.Lamp, V(x, h - .145f, z), V(1.2f, .02f, .6f), NHCol.ColdWhite); }
            Kap(duvar, 0, h * .5f, Z - .06f, 17, h, .08f, 3.4f); foreach (int s in new[] { -1, 1 }) { Duvar(NHMat.IcFayans, s * (X + 8.5f) * .5f, Z - .06f, X - 8.5f, .08f, 1.6f); Duvar(duvar, s * (X - .06f), -.0f, .08f, Z * 2, 3.4f); Duvar(duvar, s * 8.5f, (Z + bz) * .5f, .2f, Z - bz, 3.4f); }
            // Banko
            Pano(NHMat.IcMese, false, Z - .16f, -8, 8, .2f, 3.2f, 2, 1.6f); Kap(ozel ? NHMat.IcMermerBeyaz : NHMat.IcMese, 0, .54f, 8.5f, 10, 1.04f, .6f, 2, true); foreach (int s in new[] { -1, 1 }) Kap(ozel ? NHMat.IcMermerBeyaz : NHMat.IcMese, s * 4.7f, .54f, 9.5f, .6f, 1.04f, 1.5f, 2, true); Kap(NHMat.IcMermerGri, 0, 1.09f, 8.45f, 10.3f, .07f, .85f, 2.5f); Seritli(0, .14f, 8.18f, 9.8f, .05f, .04f, NHCol.Cyan); Sign(inn, "DANIŞMA", V(0, 2.75f, Z - .3f), 5); Mob("wall_clock", 5.6f, 2.35f, Z - .22f, 180, 1.6f, false);
            foreach (int s in new[] { -1, 1 }) { float q = s * 2.4f; I(NHMat.Paint, V(q, 1.36f, 8.7f), V(.56f, .36f, .04f), NHCol.Black); I(NHMat.Neon, V(q, 1.36f, 8.725f), V(.5f, .3f, .01f), NHCol.Cyan); Who(V(q, 0, 9.7f), 180, 4, s < 0 ? 22 : 3); } Mob("potted_plant_04", 4.3f, 1.13f, 8.5f, 0, 1.4f, false);
            // Bekleme: sıralı metal koltuklar, sehpalar, bitkiler, sıramatik
            foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 2; k++) { float z = -10.2f + k * 3.4f, yaw = k == 0 ? 0 : 180; for (int q = 0; q < 6; q++) { Vector3 p = V(s * (5.4f + q * .68f), 0, z); Bekleme(p, yaw, ozel ? NHCol.Cream : NHCol.Teal); if (r.Chance(.38f)) Who(p, yaw, 1); } I(NHMat.PaintChrome, V(s * 7.1f, .32f, z), V(4.2f, .06f, .08f), NHCol.LightGrey); }
                Mob("coffee_table_round_01", s * 7.1f, .05f, -8.5f, 0, .8f); foreach (float q in new[] { 4.1f, 24.6f }) Mob("potted_plant_01", s * q, .05f, -11.6f, 0, 1.45f); Mob("potted_plant_02", s * 7.6f, .05f, 11.4f, 0, 1.4f);
                // Duvar kenarında yumuşak oturma
                Mob("sofa_02", s * 24.3f, .05f, -7, -s * 90, 1.15f); Mob("side_table_01", s * 24.4f, .05f, -5.2f, -s * 90, 1); Mob("fancy_picture_frame_01", s * (X - .13f), 1.5f, -7, -s * 90, 2.2f, false); Light(V(s * 8, 2.5f, -5), Klinik, 17, 4.6f); Light(V(s * 20, 2.5f, -5), Klinik, 17, 4);
            } Light(V(0, 2.6f, 4.5f), Klinik, 17, 4.5f); I(NHMat.Paint, V(3.1f, .75f, -9), V(.5f, 1.5f, .35f), NHCol.White, true); I(NHMat.Neon, V(3.1f, 1.25f, -9.19f), V(.36f, .3f, .01f), NHCol.Cyan); Who(V(3.1f, 0, -10), 0, 0); Who(V(-14, 0, -3.4f), 90, 0, 22); Who(V(12, 0, -1.4f), -90, 0, 3);
            // Acil servis: bölme camı, dört yatak
            for (float x = -X + .2f; x < -9; x += 3.36f) if (x < -20 || x > -17) { I(NHMat.IcCam, V(x + 1.6f, 1.9f, bz), V(3.2f, 2.6f, .05f), NHCol.Glass, true); I(NHMat.Solid, V(x + 1.6f, .3f, bz), V(3.3f, .6f, .12f), NHCol.White, true); I(NHMat.PaintChrome, V(x, h * .5f, bz), V(.09f, h, .13f), NHCol.LightGrey); }
            I(NHMat.Solid, V(-17.1f, 3.65f, bz), V(X - 8.6f, .95f, .14f), NHCol.White); Sign(inn, "ACİL SERVİS", V(-17.1f, 3.66f, bz - .12f), 6); for (int k = 0; k < 4; k++) { float x = -23.4f + k * 4.1f; Yatak(x, Z - 1.6f, k == 1, perde); if (k > 0) Perde(x - 2.05f, Z - 3.6f, Z - .5f, perde); } Mob("tool_cart", -11, .05f, 5, 90, .85f); Mob("medical_box", -11, .87f, 5, 90, .9f, false); Mob("drawer_cabinet", -24.9f, .05f, 5, 90, 1); Who(V(-19.6f, 0, 8), 0, 0, 22); Light(V(-20, 2.4f, 6), Klinik, 16, 3.6f); Light(V(-12.5f, 2.4f, 6), Klinik, 14, 3.2f);
            // Poliklinikler: iki muayene odası
            for (int k = 0; k < 2; k++)
            {
                float a = 8.6f + k * 8.55f, m = a + 4.2f; if (k == 1) Duvar(duvar, a, (Z + bz) * .5f, .14f, Z - bz, 3.4f); Kap(duvar, a + 1.35f, h * .5f, bz, 2.7f, h, .14f, 3.4f, true); Kap(duvar, a + 6.35f, h * .5f, bz, 4.4f, h, .14f, 3.4f, true); Kap(duvar, a + 3.4f, 3.45f, bz, 1.5f, 1.5f, .14f, 3.4f); foreach (int s in new[] { -1, 1 }) Kap(NHMat.IcMese, a + 3.42f + s * .76f, 1.35f, bz, .08f, 2.7f, .2f, 1.5f); Kap(NHMat.IcMese, a + 2.72f, 1.32f, bz + .72f, .05f, 2.6f, 1.36f, 1.5f);
                Sign(inn, k == 0 ? "DAHİLİYE" : "KARDİYOLOJİ", V(a + 3.42f, 3.2f, bz - .1f), 2.6f); Mob("metal_office_desk", m + 1.4f, .05f, 8.6f, 180, .95f); Mob("modern_arm_chair_01", m + 1.4f, .05f, 10.1f, 180, .9f); Who(V(m + 1.4f, .02f, 9.9f), 180, 1, 3); foreach (int s in new[] { -1, 1 }) Mob("dining_chair_02", m + 1.4f + s * .6f, .05f, 7, 0, 1); I(NHMat.Paint, V(m + 1.9f, 1.05f, 8.6f), V(.52f, .34f, .04f), NHCol.Black); I(NHMat.Neon, V(m + 1.9f, 1.05f, 8.625f), V(.46f, .28f, .01f), NHCol.Cyan);
                Yatak(a + 1.6f, Z - 1.6f, false, perde); Mob("drawer_cabinet", a + 8.1f, .05f, 5, -90, 1); Mob("wall_clock", m + 1.4f, 2.5f, Z - .14f, 180, 1.3f, false); I(NHMat.Neon, V(a + 4.6f, 1.9f, Z - .14f), V(1, .7f, .04f), NHCol.ColdWhite); I(NHMat.Paint, V(a + 4.6f, 1.9f, Z - .17f), V(.42f, .6f, .01f), NHCol.Black); Light(V(m, 2.4f, 6), Klinik, 14, 3.4f);
            }
            Yansi(0, 2, 0, X * 2, h, Z * 2);
        }
        private void Bekleme(Vector3 p, float yaw, NHCol c) { Matrix4x4 k = inn.M; inn.Set(k * Matrix4x4.TRS(p, Quaternion.Euler(0, yaw, 0), Vector3.one)); inn.Box(NHMat.Paint, V(0, .44f, 0), V(.56f, .05f, .5f), c, true); inn.Set(inn.M * Matrix4x4.TRS(V(0, .72f, -.27f), Quaternion.Euler(-12, 0, 0), Vector3.one)); inn.Box(NHMat.Paint, Vector3.zero, V(.56f, .5f, .04f), c, true); inn.Set(k * Matrix4x4.TRS(p, Quaternion.Euler(0, yaw, 0), Vector3.one)); foreach (int s in new[] { -1, 1 }) { inn.Box(NHMat.PaintChrome, V(s * .31f, .62f, 0), V(.04f, .04f, .42f), NHCol.LightGrey); inn.Box(NHMat.PaintChrome, V(s * .31f, .3f, 0), V(.04f, .6f, .04f), NHCol.LightGrey); } inn.Set(k); }
    }
}
