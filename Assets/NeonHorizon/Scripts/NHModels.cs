using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kod ile modellenmiş araç, motor, tekne, vapur, AV ve insan parçaları.</summary>
    public static class NHModels
    {
        private static readonly NHCol[] paints = { NHCol.Black, NHCol.DarkGrey, NHCol.LightGrey, NHCol.White, NHCol.Red, NHCol.Navy, NHCol.Purple, NHCol.Teal, NHCol.Orange, NHCol.Blue };
        public static NHCol RandomPaint(ref NHRng r) => paints[r.Int(0, paints.Length)];

        public const int Sedan = 0, Hatch = 1, Suv = 2, Sport = 3, Taxi = 4, Dolmus = 5, Hiper = 6, Lodos = 7, Poyraz = 8, Kombi = 9, Polis = 10, Getz = 11, Minibus = 12, Panelvan = 13, Kamyonet = 14, Ambulans = 15, Otobus = 16, Kamyon = 17, Elektro = 18, Sardalya = 19, Kasirga = 20, Firtina = 21, Ralli = 22, Aga = 23, Karabatak = 24, Alev = 25, CarTypes = 26;   // 18 ve sonrası: dokulu (NHMat.ArabaDoku)
        public static bool Buyuk(int t) => t >= Minibus && t <= Kamyon;
        private static readonly float[] boyA = { 2.375f, 2.025f, 2.275f, 2.25f, 2.025f, 2.725f, 2.6f, 2.25f }, enA = { .97f, .89f, .94f, 1f, .92f, .96f, .97f, .95f }, tavA = { 1.39f, 1.58f, 1.36f, 1.16f, 1.64f, 1.43f, 1.51f, 1.27f }, belA = { .93f, 1.02f, .9f, .78f, 1.08f, 1f, 1f, .86f };
        /// <summary>Birinci şahısta göz yüksekliği (yalnız dokulu arabalar).</summary>
        public static float GozY(int t) => tavA[t - Elektro] - .2f;
        /// <summary>Ağır, yavaş hızlanan ve yüksek araç mı?</summary>
        public static bool Agir(int t) => t == Dolmus || Buyuk(t) && t != Kamyonet;
        /// <summary>Satılmayan, yalnız görevde ya da hatta görülen araç.</summary>
        public static bool Resmi(int t) => t == Polis || t == Ambulans || t == Otobus;
        /// <summary>Yarı genişlik, yarı boy (çarpışma ve takip mesafesi).</summary>
        public static Vector2 Yari(int t) => t switch { Dolmus => new Vector2(.92f, 2.5f), Getz => new Vector2(.9f, 1.92f), Minibus => new Vector2(.92f, 2.04f), Panelvan => new Vector2(1.02f, 2.98f), Kamyonet => new Vector2(.97f, 2.65f), Ambulans => new Vector2(1.2f, 3.65f), Otobus => new Vector2(1.25f, 5.7f), Kamyon => new Vector2(1.25f, 4.76f), _ => t >= Elektro ? new Vector2(enA[t - Elektro], boyA[t - Elektro]) : new Vector2(.9f, 2.1f) };
        /// <summary>Sürücü kapısının z'si ve sürücünün göz yüksekliği.</summary>
        public static Vector2 Kapi(int t) => t switch { Minibus => new Vector2(.75f, 1.75f), Panelvan => new Vector2(1.1f, 1.72f), Kamyonet => new Vector2(.3f, 1.45f), Ambulans => new Vector2(1.7f, 1.95f), Otobus => new Vector2(4.7f, 2.05f), Kamyon => new Vector2(3.75f, 2.8f), _ => Vector2.zero };
        /// <summary>Trafikte ve park yerlerinde görülme sıklığı; r 0-19.</summary>
        private static readonly int[] turler = { Sedan, Sedan, Hatch, Suv, Suv, Kombi, Kamyonet, Poyraz, Lodos, Elektro, Elektro, Sardalya, Sardalya, Sardalya, Karabatak, Karabatak, Kasirga, Aga, Alev, Hiper }; private static int turN;
        /// <summary>Trafikteki ve park hâlindeki araba dağılımı (r: 0-19). Nadir modeller seyrek çıkar.</summary>
        public static int Tur(int r) { int t = turler[Mathf.Clamp(r, 0, 19)]; if (t == Hiper) { int n = System.Threading.Interlocked.Increment(ref turN) % 3; return n == 0 ? Hiper : n == 1 ? Firtina : Ralli; } return t; }
        public static bool Hizli(int t) => t == Sport || t == Hiper || t == Lodos || t == Poyraz || t == Elektro || t == Kasirga || t == Firtina || t == Alev;
        public static readonly float[] WheelZ = { 1.35f, 1.25f, 1.45f, 1.35f, 1.35f, 1.7f, 1.442f, 1.375f, 1.475f, 1.36f, 1.46f, 1.212f, 1.47f, 1.83f, 1.6f, 2.05f, 2.75f, 3.3f, 1.447f, 1.271f, 1.268f, 1.308f, 1.284f, 1.528f, 1.547f, 1.331f };
        /// <summary>Dingillerin gövde ortasına göre kayması.</summary>
        private static readonly float[] WheelO = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, -.155f, .175f, .13f, .657f, .445f, .233f, 0, 0, 0, 0, 0, 0, 0, 0 };
        private static readonly float[] tekX = { .835f, .782f, .83f, .89f, .817f, .743f, .832f, .836f };
        public static readonly float[] WheelR = { .34f, .33f, .40f, .35f, .34f, .37f, .396f, .372f, .367f, .334f, .335f, .287f, .326f, .352f, .39f, .372f, .42f, .514f, .37f, .332f, .326f, .331f, .364f, .369f, .371f, .386f };

        public static void Wheel(NHMeshBuilder b, Matrix4x4 at, Vector3 p, float r, float w, NHCol? rim = null)
        {
            Matrix4x4 keep = b.M; b.Set(at * Matrix4x4.TRS(p, Quaternion.Euler(0, 0, 90), Vector3.one));
            b.Lathe(NHMat.Solid, Vector3.zero, new[] { new Vector2(.01f, -w * .5f), new Vector2(r * .62f, -w * .5f), new Vector2(r * .94f, -w * .5f), new Vector2(r, -w * .32f), new Vector2(r, w * .32f), new Vector2(r * .94f, w * .5f), new Vector2(r * .62f, w * .5f), new Vector2(.01f, w * .5f) }, 14, NHCol.Rubber);
            b.Cylinder(NHMat.Paint, new Vector3(0, w * .5f, 0), r * .6f, r * .55f, .015f, 8, NHCol.Chrome);
            b.Lathe(NHMat.Paint, new Vector3(0, -w * .5f - .015f, 0), new[] { new Vector2(.001f, 0), new Vector2(r * .55f, 0), new Vector2(r * .6f, .015f) }, 8, NHCol.Chrome);
            if (rim.HasValue) b.Lathe(NHMat.Neon, new Vector3(0, w * .5f + .004f, 0), new[] { new Vector2(r * .72f, 0), new Vector2(r * .64f, .012f) }, 14, rim.Value);
            b.Set(keep);
        }

        public static void Car(NHMeshBuilder b, int type, NHCol paint, bool beams, bool wheels, NHCarSpec spec = null)
        {
            Matrix4x4 m = b.M; float w = .92f; float[] z, ht, hb, y0, y1; float roofY, c0, c1, r0, r1;
            if (type == Taxi && spec == null) paint = NHCol.Yellow; NHMat pm = NHMat.Paint; NHCol glass = NHCol.Glass; if (spec != null) { paint = NHCarSpec.Paints[Mathf.Clamp(spec.paint, 0, NHCarSpec.Paints.Length - 1)]; pm = spec.finish == 1 ? NHMat.PaintMatte : spec.finish == 2 ? NHMat.PaintChrome : NHMat.Paint; if (spec.tint > 0) glass = NHCol.Black; }
            switch (type)
            {
                case Hatch: z = new[] { -1.95f, -1.75f, -.6f, .75f, 1.75f, 2.0f }; y1 = new[] { .82f, .98f, .95f, .93f, .78f, .60f }; roofY = 1.50f; c0 = -1.75f; r0 = -1.35f; r1 = .15f; c1 = .95f; break;
                case Getz: z = new[] { -1.83f, -1.6f, -.6f, .75f, 1.6f, 1.98f }; y1 = new[] { .9f, .95f, .9f, .88f, .84f, .62f }; roofY = 1.43f; c0 = -1.65f; r0 = -1.35f; r1 = .1f; c1 = .95f; w = .82f; break;
                case Suv: z = new[] { -2.2f, -2.1f, -.6f, .95f, 2.05f, 2.25f }; y1 = new[] { 1.0f, 1.15f, 1.12f, 1.12f, 1.0f, .78f }; roofY = 1.86f; c0 = -2.05f; r0 = -1.8f; r1 = .35f; c1 = 1.05f; w = .98f; break;
                case Sport: z = new[] { -2.15f, -2.0f, -.7f, .6f, 1.75f, 2.25f }; y1 = new[] { .84f, .92f, .82f, .78f, .62f, .44f }; roofY = 1.17f; c0 = -1.45f; r0 = -.75f; r1 = .0f; c1 = .95f; w = .98f; break;
                case Dolmus: z = new[] { -2.7f, -2.65f, -.6f, 1.6f, 2.4f, 2.6f }; y1 = new[] { 1.1f, 1.2f, 1.2f, 1.2f, 1.05f, .8f }; roofY = 2.45f; c0 = -2.65f; r0 = -2.55f; r1 = 1.2f; c1 = 1.95f; w = 1.02f; break;
                case Hiper: z = new[] { -2.09f, -1.9f, -.6f, .8f, 1.9f, 2.4f }; y1 = new[] { .93f, .98f, .84f, .84f, .8f, .6f }; roofY = 1.18f; c0 = -1.5f; r0 = -.6f; r1 = .3f; c1 = 1.3f; w = .95f; break;
                case Lodos: z = new[] { -2.31f, -2.1f, -.6f, .8f, 1.8f, 2.31f }; y1 = new[] { .81f, .88f, .84f, .82f, .78f, .53f }; roofY = 1.17f; c0 = -1.35f; r0 = -.5f; r1 = .1f; c1 = 1.1f; w = .98f; break;
                case Poyraz: z = new[] { -2.54f, -2.3f, -.6f, .7f, 1.9f, 2.54f }; y1 = new[] { .92f, .95f, .95f, .97f, .95f, .84f }; roofY = 1.41f; c0 = -1.7f; r0 = -.8f; r1 = .0f; c1 = .75f; w = .96f; break;
                case Kombi: z = new[] { -2.19f, -2.05f, -.6f, .8f, 1.7f, 2.19f }; y1 = new[] { .87f, .9f, .88f, .88f, .85f, .72f }; roofY = 1.57f; c0 = -1.85f; r0 = -1.6f; r1 = .2f; c1 = 1f; w = .9f; break;
                case Polis: z = new[] { -2.6f, -2.3f, -.6f, .7f, 1.7f, 2.4f }; y1 = new[] { 1f, 1.05f, .95f, .93f, .88f, .76f }; roofY = 1.45f; c0 = -1.95f; r0 = -1.1f; r1 = .05f; c1 = .95f; w = .93f; break;
                case Minibus: case Panelvan: case Ambulans: case Otobus: case Kamyon: { float L = Yari(type).y; z = new[] { -L, -L + .1f, -.6f, L - 1.2f, L - .4f, L }; y1 = new[] { 1.1f, 1.2f, 1.2f, 1.2f, 1.1f, .9f }; roofY = type == Minibus ? 2.4f : type == Panelvan ? 2.55f : type == Ambulans ? 2.85f : type == Otobus ? 2.9f : 3.2f; c0 = -L + .05f; r0 = -L + .15f; r1 = L - 1.6f; c1 = L - .8f; w = Yari(type).x; break; }
                case Kamyonet: z = new[] { -2.65f, -2.5f, -.6f, .9f, 2.1f, 2.65f }; y1 = new[] { 1.2f, 1.25f, 1.2f, 1.15f, 1.12f, .95f }; roofY = 1.8f; c0 = -1.3f; r0 = -1f; r1 = .4f; c1 = 1.2f; w = .95f; break;
                case Elektro: case Sardalya: case Kasirga: case Firtina: case Ralli: case Aga: case Karabatak: case Alev: { int e = type - Elektro; float L = boyA[e], B = belA[e]; z = new[] { -L, -L + .16f, -.6f, .8f, L - .45f, L }; y1 = new[] { B - .04f, B + .04f, B, B - .02f, B - .16f, B - .3f }; roofY = tavA[e]; c0 = -L * .72f; r0 = -L * .38f; r1 = .1f; c1 = 1f; w = enA[e]; break; }
                default: z = new[] { -2.25f, -2.1f, -.8f, .75f, 1.95f, 2.25f }; y1 = new[] { .85f, .98f, .94f, .92f, .78f, .58f }; roofY = 1.42f; c0 = -1.6f; r0 = -.95f; r1 = .1f; c1 = .95f; break;
            }
            hb = new[] { w * .84f, w * .95f, w, w, w * .95f, w * .78f }; ht = new[] { w * .8f, w * .9f, w * .95f, w * .95f, w * .88f, w * .7f }; float gc = type == Suv ? .38f : type == Sport ? .2f : .28f;
            y0 = new[] { gc + .16f, gc, gc, gc, gc, gc + .08f };
            string bl = "Araba_" + type + (spec != null || !wheels ? "_0" : beams ? "_1" : "_2"); bool ready = NHBlend.Has(bl); int[] mark = ready ? NHBlend.Mark(b) : null;   // Blender gövdesi: paletli parçalar damgalanır, ışıklar koddan
            b.Hull(pm, z, ht, hb, y0, y1, paint);
            // Kabin: camlar + tavan
            float by = y1[2] - .02f, gw = w * .9f, tw = w * .72f;
            b.Hull(NHMat.Paint, new[] { c0, r0, r1, c1 }, new[] { gw, tw, tw, gw }, new[] { gw, gw, gw, gw }, new[] { by, by, by, by - .02f }, new[] { by + .02f, roofY, roofY, by + .01f }, glass, false);
            b.Box(pm, new Vector3(0, roofY + .015f, (r0 + r1) * .5f), new Vector3(tw * 2 + .02f, .05f, r1 - r0 + .06f), type == Sport ? NHCol.Black : paint);
            for (int s = -1; s <= 1; s += 2)
            {
                b.Beam(pm, new Vector3(s * (gw + .01f), by, c1), new Vector3(s * (tw + .01f), roofY, r1), .06f, paint); b.Beam(pm, new Vector3(s * (gw + .01f), by, c0), new Vector3(s * (tw + .01f), roofY, r0), .08f, paint);
                float mz = (r0 + r1) * .5f - .1f; b.Beam(NHMat.Paint, new Vector3(s * (gw + .01f), by, mz), new Vector3(s * (tw + .01f), roofY, mz), .07f, NHCol.Black);
                b.Box(pm, new Vector3(s * (w + .1f), by + .08f, c1 - .25f), new Vector3(.2f, .13f, .1f), paint);
                b.Box(NHMat.Solid, new Vector3(s * w * 1.005f, gc + .05f, 0), new Vector3(.05f, .12f, 2.1f), NHCol.Black);
            }
            float fz = z[5], rz = z[0]; bool dosya = ready && type >= Hiper;   // yeni arabaların farı ve stopu kendi modelinden
            if (!dosya) for (int s = -1; s <= 1; s += 2)
            {
                // Far: iki mercek + ince gündüz ışığı. Stop: üst şerit + dış köşe
                for (int k = 0; k < 2; k++) b.Box(NHMat.Lamp, new Vector3(s * (w * .55f + (k * 2 - 1) * .085f), y1[5] - .058f, fz + .008f), new Vector3(.105f, .052f, .03f), NHCol.ColdWhite);
                b.Box(NHMat.Lamp, new Vector3(s * w * .56f, y1[5] - .112f, fz + .01f), new Vector3(.38f, .014f, .03f), NHCol.ColdWhite); b.Box(NHMat.Lamp, new Vector3(s * (w * .56f + .195f), y1[5] - .08f, fz + .006f), new Vector3(.014f, .075f, .03f), NHCol.ColdWhite);
                b.Box(NHMat.Neon, new Vector3(s * w * .55f, y1[0] - .085f, rz - .012f), new Vector3(.40f, .022f, .04f), NHCol.Red); b.Box(NHMat.Neon, new Vector3(s * (w * .55f + .19f), y1[0] - .125f, rz - .01f), new Vector3(.022f, .10f, .04f), NHCol.Red); b.Box(NHMat.Neon, new Vector3(s * (w * .55f + .04f), y1[0] - .14f, rz - .01f), new Vector3(.20f, .03f, .035f), NHCol.Red);
            }
            if (!dosya) b.Box(NHMat.Neon, new Vector3(0, y1[0] - .085f, rz - .012f), new Vector3(w * .8f, .012f, .035f), NHCol.Red);
            b.Box(NHMat.Solid, new Vector3(0, gc + .2f, fz - .06f), new Vector3(w * 1.2f, .16f, .14f), NHCol.Black); b.Box(NHMat.Solid, new Vector3(0, gc + .28f, rz - .01f), new Vector3(.52f, .12f, .03f), NHCol.White);
            if (type == Taxi) b.Box(NHMat.Neon, new Vector3(0, roofY + .13f, -.4f), new Vector3(.6f, .18f, .2f), NHCol.Amber);
            if (ready) { NHBlend.Cut(b, mark); NHBlend.Stamp(b, bl, paint, pm, glass); if (type >= Elektro && !wheels) Kokpit(b, type); }
            if (spec != null) Mods(b, spec, type, paint, pm, w, z, y1, gc, roofY, r0);
            if (type == Sport && spec == null)
            {
                if (!ready) b.Box(NHMat.Paint, new Vector3(0, 1.12f, -2.02f), new Vector3(1.7f, .04f, .34f), NHCol.Black, true); if (!ready) b.Box(NHMat.Paint, new Vector3(-.6f, 1f, -1.98f), new Vector3(.05f, .24f, .15f), NHCol.Black); if (!ready) b.Box(NHMat.Paint, new Vector3(.6f, 1f, -1.98f), new Vector3(.05f, .24f, .15f), NHCol.Black);
                for (int s = -1; s <= 1; s += 2) b.Box(NHMat.Neon, new Vector3(s * w * 1.02f, gc + .02f, 0), new Vector3(.03f, .03f, 2f), NHCol.Cyan);
                b.GroundGlow(new Vector3(0, .06f, 0), 2.6f, new Color32(0, 110, 140, 255));
            }
            if (dosya && spec == null)
            {
                // 2077: eşik neonları ve alt ışık
                NHCol nc = type == Hiper ? NHCol.Magenta : type == Lodos ? NHCol.Cyan : type == Poyraz ? NHCol.Amber : type == Polis ? NHCol.Blue : type == Getz || type == Kamyonet || type == Otobus ? NHCol.Cyan : type == Ambulans ? NHCol.Red : type == Firtina || type == Alev ? NHCol.Magenta : type == Elektro || type == Sardalya ? NHCol.Cyan : type == Kasirga ? NHCol.Violet : type >= Minibus ? NHCol.Amber : NHCol.Lime; for (int s = -1; s <= 1; s += 2) b.Box(NHMat.Neon, new Vector3(s * w * .9f, .17f, 0), new Vector3(.03f, .025f, WheelZ[type] * 1.25f), nc); if (type != Kombi && (type < Minibus || type == Firtina || type == Alev || type == Kasirga)) b.GroundGlow(new Vector3(0, .06f, 0), 2.5f, type == Hiper ? new Color32(130, 0, 80, 255) : type == Lodos ? new Color32(0, 105, 135, 255) : type == Polis ? new Color32(0, 45, 150, 255) : new Color32(120, 70, 0, 255));
            }
            if (type == Dolmus) b.Box(NHMat.Neon, new Vector3(0, 2.2f, 1.62f), new Vector3(1.2f, .16f, .05f), NHCol.Amber);
            if (beams) for (int s = -1; s <= 1; s += 2)
            {
                Vector3 h = new Vector3(s * .55f, .09f, fz + .2f); b.GlowQuad(h + new Vector3(-1.5f, 0, 11f), h + new Vector3(-.25f, 0, 0), h + new Vector3(.25f, 0, 0), h + new Vector3(1.5f, 0, 11f), 1, new Color32(120, 125, 140, 255));
                b.GlowQuad(h + new Vector3(1.5f, 0, 11f), h + new Vector3(.25f, 0, 0), h + new Vector3(-.25f, 0, 0), h + new Vector3(-1.5f, 0, 11f), 1, new Color32(120, 125, 140, 255));
            }
            if (wheels && ready && spec == null) { if (type == Sport) for (int k = 0; k < 4; k++) { Vector3 q = WheelPos(type, k); b.Set(m * Matrix4x4.TRS(q, Quaternion.Euler(0, 0, q.x < 0 ? 90 : -90), Vector3.one)); b.Lathe(NHMat.Neon, new Vector3(0, .119f, 0), new[] { new Vector2(WheelR[type] * .72f, 0), new Vector2(WheelR[type] * .64f, .012f) }, 14, NHCol.Cyan); b.Set(m); } }
            else if (wheels) for (int k = 0; k < 4; k++) if (spec != null) Rim(b, m, WheelPos(type, k), WheelR[type], spec, k % 2 == 0); else Wheel(b, m, WheelPos(type, k), WheelR[type], .23f, type == Sport ? NHCol.Cyan : (NHCol?)null);
            b.Set(m);
        }
        /// <summary>Dokulu arabaların içi: camlar dışarıdan filmli, içeriden açık olduğundan yalnız birinci şahısta görünür.</summary>
        private static void Kokpit(NHMeshBuilder b, int type)
        {
            Vector3 V(float x, float y, float q) => new Vector3(x, y, q); float g = GozY(type), t = tavA[type - Elektro], w = enA[type - Elektro] * .78f; NHCol n = type == Firtina || type == Alev ? NHCol.Magenta : type == Aga ? NHCol.Amber : NHCol.Cyan, k = type == Aga ? NHCol.WoodDark : NHCol.Black; const float dz = .92f, sx = -.36f;
            b.Box(NHMat.Solid, V(0, g - .42f, dz + .1f), V(w * 2, .2f, .5f), NHCol.Black, true); b.Box(NHMat.Solid, V(0, g - .305f, dz + .16f), V(w * 1.96f, .03f, .44f), NHCol.DarkGrey); b.Box(NHMat.PaintMatte, V(.2f, g - .4f, dz - .155f), V(w * 1.2f, .05f, .012f), k == NHCol.Black ? NHCol.Lead : k); b.Box(NHMat.Neon, V(0, g - .335f, dz - .155f), V(w * 1.9f, .006f, .008f), n);
            b.Box(NHMat.Solid, V(sx, g - .27f, dz - .02f), V(.4f, .1f, .16f), NHCol.Black, true); b.Box(NHMat.Neon, V(sx - .09f, g - .272f, dz - .104f), V(.1f, .05f, .004f), n); b.Box(NHMat.Lamp, V(sx + .02f, g - .262f, dz - .104f), V(.05f, .012f, .004f), NHCol.ColdWhite); b.Box(NHMat.Neon, V(sx + .1f, g - .285f, dz - .104f), V(.09f, .01f, .004f), NHCol.Red);
            b.Box(NHMat.PaintMatte, V(0, g - .29f, dz - .1f), V(.3f, .17f, .018f), NHCol.Black, true); b.Box(NHMat.Neon, V(-.04f, g - .285f, dz - .111f), V(.17f, .11f, .003f), NHCol.Navy); for (int i = 0; i < 4; i++) b.Box(NHMat.Neon, V(.095f, g - .245f - i * .028f, dz - .112f), V(.06f, .012f, .003f), i == 1 ? NHCol.Amber : n); b.Beam(NHMat.Neon, V(-.1f, g - .33f, dz - .114f), V(.02f, g - .25f, dz - .114f), .006f, n);
            b.Box(NHMat.Solid, V(0, g - .7f, .35f), V(.26f, .3f, 1.1f), NHCol.Black, true); b.Box(NHMat.PaintChrome, V(0, g - .54f, .42f), V(.04f, .1f, .04f), NHCol.Chrome);
            Vector3 dc = V(sx, g - .37f, dz - .27f), du = new Vector3(0, .94f, .34f); for (int i = 0; i < 20; i++) { Vector3 D(int q) { float a = q * Mathf.PI / 10; return dc + (Vector3.right * Mathf.Cos(a) + du * Mathf.Sin(a)) * .175f; } b.Beam(NHMat.Solid, D(i), D(i + 1), .026f, NHCol.Black); }
            foreach (int s in new[] { -1, 1 }) b.Beam(NHMat.PaintMatte, dc, dc + Vector3.right * s * .17f, .03f, NHCol.DarkGrey); b.Beam(NHMat.PaintMatte, dc, dc - du * .17f, .03f, NHCol.DarkGrey); b.Beam(NHMat.Solid, dc, dc + V(0, -.04f, .2f), .06f, NHCol.Black);
            foreach (int s in new[] { -1, 1 })
            {
                b.Beam(NHMat.Solid, V(s * w * .99f, g - .3f, 1.2f), V(s * w * .8f, t - .06f, .32f), .055f, NHCol.Black); b.Beam(NHMat.Solid, V(s * w * .8f, t - .06f, .32f), V(s * w * .8f, t - .06f, -.9f), .05f, NHCol.Black); b.Beam(NHMat.Solid, V(s * w, g - .4f, -.32f), V(s * w * .8f, t - .06f, -.36f), .07f, NHCol.Black);
                b.Box(NHMat.Solid, V(s * w, g - .5f, .2f), V(.07f, .36f, 1.6f), NHCol.Black, true); b.Box(NHMat.Neon, V(s * (w - .038f), g - .37f, .25f), V(.004f, .006f, 1.2f), n); b.Box(NHMat.PaintMatte, V(s * .36f, g - .68f, 0), V(.5f, .16f, .5f), k); b.Box(NHMat.PaintMatte, V(s * .36f, g - .38f, -.3f), V(.48f, .62f, .13f), k); b.Box(NHMat.PaintMatte, V(s * .36f, g - .01f, -.33f), V(.26f, .16f, .09f), k);
            }
            b.Box(NHMat.Solid, V(0, t - .05f, -.28f), V(w * 1.62f, .02f, 1.2f), NHCol.DarkGrey); b.Box(NHMat.Solid, V(0, t - .13f, .34f), V(.22f, .06f, .02f), NHCol.Black);
        }
        /// <summary>Modifiye parçaları: tampon, etek, kaput, rüzgarlık, vinil, egzoz, alt neon.</summary>
        private static void Mods(NHMeshBuilder b, NHCarSpec s, int type, NHCol paint, NHMat pm, float w, float[] z, float[] y1, float gc, float roofY, float r0)
        {
            Vector3 V(float x, float y, float q) => new Vector3(x, y, q); float fz = z[5], rz = z[0]; NHCol K = NHCol.Black, vc = NHCarSpec.Paints[Mathf.Clamp(s.vinylCol, 0, NHCarSpec.Paints.Length - 1)], n = NHCarSpec.Neons[Mathf.Clamp(s.neon, 0, 8)];
            if (s.front > 0)
            {   // yuvarlatılmış dudak, altta ince splitter, hava girişleri tampona gömülü
                float o = .05f + s.front * .035f, on = fz + o + .03f; b.Kavis(pm, V(0, gc + .1f, fz + o * .5f - .02f), w * 1.8f, .28f, o + .12f, .15f, .015f, .45f, paint); b.Kavis(NHMat.Solid, V(0, gc - .06f, fz + o * .6f), w * 1.94f, .03f, o + .24f, .13f, 0, .25f, K); b.Kavis(NHMat.Solid, V(0, gc + .1f, on - .03f), w * (s.front > 2 ? 1.05f : .8f), .16f, .08f, .03f, 0, .3f, K);
                if (s.front > 1) { foreach (int q in new[] { -1, 1 }) b.Kavis(NHMat.Solid, V(q * w * .7f, gc + .1f, on - .1f), .22f, .11f, .07f, 0, 0, .4f, K); for (int k = -1; k <= 1; k++) b.Kavis(NHMat.PaintMatte, V(0, gc + .1f + k * .045f, on + .002f), w * .74f, .012f, .02f, .015f, 0, .2f, NHCol.DarkGrey); }
                if (s.front > 2) foreach (int q in new[] { -1, 1 }) for (int k = 0; k < 2; k++) b.Kavis(NHMat.Solid, V(q * (w * .93f - k * .02f), gc + .06f + k * .08f, fz - .1f), .28f, .014f, .08f, 0, .02f, .3f, K, true);
                if (s.front > 3) b.Kavis(NHMat.Neon, V(0, gc + .235f, on - .015f), w * 1.4f, .02f, .03f, .06f, 0, .2f, s.neon > 0 ? n : NHCol.Cyan);
            }
            if (s.rear > 0)
            {
                float o = .05f + s.rear * .03f; b.Kavis(pm, V(0, gc + .16f, rz - o * .5f + .02f), w * 1.8f, .32f, o + .1f, -.09f, .015f, .35f, paint); b.Kavis(NHMat.Solid, V(0, gc + .03f, rz - o * .6f), w * 1.42f, .16f, o + .13f, -.04f, 0, .3f, K);
                if (s.rear > 1) for (int k = -2; k <= 2; k++) b.Kavis(NHMat.Solid, V(k * .24f, gc + .01f, rz - o - .05f), .24f, .17f, .018f, 0, 0, .45f, NHCol.DarkGrey, true);
                if (s.rear > 2) foreach (int q in new[] { -1, 1 }) b.Kavis(NHMat.Solid, V(q * w * .72f, gc + .21f, rz - o - .005f), .2f, .1f, .05f, 0, 0, .5f, K);
                if (s.rear > 3) b.Kavis(NHMat.Neon, V(0, gc + .3f, rz - o - .005f), w * 1.4f, .02f, .04f, -.05f, 0, .2f, NHCol.Red);
            }
            if (s.skirt > 0) foreach (int q in new[] { -1, 1 })
                {
                    float sl = z[4] - z[1] - 1.65f, kal = .06f + s.skirt * .015f; b.Kavis(pm, V(q * w * .985f, gc + .03f, 0), sl, .14f, kal, q * .03f, 0, .6f, paint, true); if (s.skirt == 2) b.Kavis(NHMat.Solid, V(q * (w + .035f), gc - .035f, 0), sl, .016f, .1f, q * .04f, .01f, .4f, K, true);
                    if (s.skirt == 3) b.Kavis(NHMat.Neon, V(q * (w + kal * .5f - .006f), gc + .04f, 0), sl * .82f, .018f, .02f, q * .02f, 0, .1f, s.neon > 0 ? n : NHCol.Cyan, true);
                }
            float hz = (z[3] + z[4]) * .5f + .1f, hy = Mathf.Lerp(y1[3], y1[4], .55f); void Kep(float x, float en, float yuk) { b.Ellipsoid(pm, V(x, hy + .005f, hz - .06f), V(en * .5f, yuk, .4f), 24, 12, paint); b.Kavis(NHMat.Solid, V(x, hy + yuk * .42f, hz + .22f), en * .72f, yuk * .55f, .12f, .05f, 0, .5f, K); }   // arkaya akan hava kepçesi
            if (s.hood == 1) Kep(0, .62f, .1f); else if (s.hood == 2) foreach (int q in new[] { -1, 1 }) Kep(q * .34f, .34f, .1f); else if (s.hood == 3) { Vector3 a = V(-w * .84f, y1[3] + .012f, z[3] + .12f), c = V(w * .8f, y1[4] + .012f, z[4]); b.Quad(NHMat.PaintMatte, a, V(-w * .8f, c.y, c.z), c, V(w * .84f, a.y, a.z), K); for (int k = 0; k < 4; k++) b.Kavis(NHMat.Solid, V(0, hy + .03f, hz - .15f + k * .1f), .5f, .025f, .06f, .02f, 0, .3f, NHCol.DarkGrey); }
            float ty = y1[1], tz = type == Dolmus || type == Suv ? r0 : z[1] + .1f; if (type == Dolmus || type == Suv || type == Hatch) ty = roofY - .02f; if (type == Hatch) tz = r0; if (s.spoiler > 0)
            {
                float[] hh = { 0, .05f, .17f, .32f, .3f, .24f }, ww = { 0, .85f, .86f, .97f, .95f, .92f }; float y = ty + hh[s.spoiler], q = tz - .12f; NHCol sc = s.spoiler >= 3 ? K : paint; NHMat sm = s.spoiler >= 3 ? NHMat.PaintMatte : pm; b.Kavis(sm, V(0, y, q), w * 2 * ww[s.spoiler], s.spoiler == 1 ? .05f : .04f, s.spoiler == 1 ? .18f : .32f, s.spoiler < 3 ? -.05f : 0, s.spoiler < 3 ? -.03f : .015f, s.spoiler < 3 ? .5f : .12f, sc); if (s.spoiler > 1) foreach (int e in new[] { -1, 1 }) { b.Beam(NHMat.Solid, V(e * w * .56f, ty - .02f, q + .13f), V(e * w * .6f, y, q + .04f), .035f, K); b.Beam(NHMat.Solid, V(e * w * .56f, ty - .02f, q + .06f), V(e * w * .6f, y, q - .03f), .035f, K); } if (s.spoiler >= 3) foreach (int e in new[] { -1, 1 }) b.Kavis(sm, V(e * w * ww[s.spoiler], y + .015f, q), .36f, .14f, .018f, 0, .02f, .35f, sc, true); if (s.spoiler == 4) b.Kavis(sm, V(0, y - .13f, q + .04f), w * 1.7f, .03f, .24f, 0, .01f, .15f, sc); if (s.spoiler == 5) foreach (int e in new[] { -1, 1 }) b.Beam(pm, V(e * w * .9f, y, q), V(e * w * 1.02f, y + .32f, q - .24f), .09f, paint);
            }
            if (s.exhaust > 0) { int c = s.exhaust == 3 ? 4 : s.exhaust == 1 ? 2 : 1; for (int k = 0; k < c; k++) { float x = c == 1 ? .5f : c == 2 ? (k * 2 - 1) * .5f : (k < 2 ? -1 : 1) * (.42f + (k % 2) * .16f), rr = s.exhaust == 2 ? .1f : .055f; Matrix4x4 kM = b.M; b.Set(kM * Matrix4x4.TRS(V(x, gc + .02f, rz - .02f), Quaternion.Euler(-90, 0, 0), Vector3.one)); b.Lathe(NHMat.PaintChrome, Vector3.zero, new[] { new Vector2(rr, 0), new Vector2(rr, .24f), new Vector2(rr * .8f, .24f), new Vector2(rr * .75f, .1f), new Vector2(.004f, .1f) }, 10, NHCol.Chrome); b.Set(kM); } }
            if (s.neon > 0) { Color nc = Pal(n) * .8f; Color32 g = nc; g.a = 255; b.GroundGlow(V(0, .05f, 0), 2.9f, g); foreach (int q in new[] { -1, 1 }) b.Box(NHMat.Neon, V(q * w * .9f, gc - .05f, 0), V(.03f, .03f, z[4] - z[1] - 1.7f), n, true); }
            // vinil
            float sy = gc + .3f, sh = y1[2] - gc - .3f, sx = w + (NHBlend.Has("Araba_" + type + "_0") ? .024f : .012f), lift = NHBlend.Has("Araba_" + type + "_0") ? .018f : 0; void Side(float za, float zb, float ya, float yb) { foreach (int q in new[] { -1, 1 }) { if (q < 0) b.Quad(pm, V(-sx, ya, zb), V(-sx, yb, zb), V(-sx, yb, za), V(-sx, ya, za), vc); else b.Quad(pm, V(sx, ya, za), V(sx, yb, za), V(sx, yb, zb), V(sx, ya, zb), vc); } } void TriS(Vector2 a, Vector2 c, Vector2 d) { b.Quad(pm, V(sx, a.y, a.x), V(sx, c.y, c.x), V(sx, d.y, d.x), V(sx, d.y, d.x), vc); b.Quad(pm, V(-sx, d.y, d.x), V(-sx, c.y, c.x), V(-sx, a.y, a.x), V(-sx, a.y, a.x), vc); b.Quad(pm, V(sx, d.y, d.x), V(sx, c.y, c.x), V(sx, a.y, a.x), V(sx, a.y, a.x), vc); b.Quad(pm, V(-sx, a.y, a.x), V(-sx, c.y, c.x), V(-sx, d.y, d.x), V(-sx, d.y, d.x), vc); }
            switch (s.vinyl)
            {
                case 1: foreach (int q in new[] { -1, 1 }) { float x = q * .24f; b.Quad(pm, V(x - .12f, y1[3] + .016f + lift, z[3] + .22f), V(x - .12f, y1[4] + .016f + lift, z[4]), V(x + .12f, y1[4] + .016f + lift, z[4]), V(x + .12f, y1[3] + .016f + lift, z[3] + .22f), vc); b.Box(pm, V(x, roofY + .045f, r0 * .5f), V(.24f, .012f, Mathf.Abs(r0) + .1f), vc); } break;
                case 2: Side(z[1] + .1f, z[4] - .05f, sy + sh * .35f, sy + sh * .55f); Side(z[1] + .1f, z[4] - .05f, sy + sh * .62f, sy + sh * .68f); break;
                case 3: for (int k = 0; k < 6; k++) { float q = z[4] - .1f - k * .16f; TriS(new Vector2(q, sy), new Vector2(q - .1f, sy + sh * .75f), new Vector2(q - .95f - k * .1f, sy + sh * (.2f + .12f * k))); } break;
                case 4: for (int k = 0; k < 12; k++) { float q = z[1] + .2f + k * .28f; if (q + .28f < z[4]) Side(q, q + .28f, sy + (k % 2) * sh * .35f, sy + sh * .35f + (k % 2) * sh * .35f); } break;
                case 5: for (int k = 0; k < 7; k++) { float q = z[1] + .3f + k * .46f; if (q + .8f < z[4] + .1f) { TriS(new Vector2(q, sy + sh * .1f), new Vector2(q + .32f, sy + sh * .8f), new Vector2(q + .8f, sy + sh * .35f)); } } break;
                case 6: Side(-.42f, .32f, sy + .02f, sy + sh * .95f); foreach (int q in new[] { -1, 1 }) foreach (float u in new[] { -.2f, .1f }) { b.Box(NHMat.Solid, V(q * (sx + .004f), sy + sh * .5f, u), V(.006f, sh * .62f, .06f), K); b.Box(NHMat.Solid, V(q * (sx + .004f), sy + sh * .78f, u - .06f), V(.006f, .05f, .16f), K); } break;
            }
        }
        private static Color Pal(NHCol c) => NHMaterials.Pal[(int)c];
        /// <summary>Modifiye jant: 6 model, 8 renk, 4 boyut.</summary>
        public static void Rim(NHMeshBuilder b, Matrix4x4 at, Vector3 p, float r, NHCarSpec s, bool left)
        {
            Matrix4x4 keep = b.M; b.Set(at * Matrix4x4.TRS(p, Quaternion.Euler(0, 0, left ? 90 : -90), Vector3.one)); float w = .23f + s.rimSize * .015f, q = r * (.62f + s.rimSize * .07f); NHCol c = NHCarSpec.Rims[Mathf.Clamp(s.rimCol, 0, 7)];
            b.Lathe(NHMat.Solid, Vector3.zero, new[] { new Vector2(.01f, -w * .5f), new Vector2(q, -w * .5f), new Vector2(r * .97f, -w * .5f), new Vector2(r, -w * .32f), new Vector2(r, w * .32f), new Vector2(r * .97f, w * .5f), new Vector2(q, w * .5f), new Vector2(q * .98f, w * .2f), new Vector2(.01f, w * .2f) }, 18, NHCol.Rubber); b.Lathe(NHMat.PaintChrome, new Vector3(0, w * .5f, 0), new[] { new Vector2(q * 1.03f, .002f), new Vector2(q * .9f, .012f), new Vector2(q * .88f, -.05f) }, 18, c); b.Cylinder(NHMat.Paint, new Vector3(0, w * .3f, 0), r * .16f, r * .13f, w * .24f, 8, c); int n = s.rim == 0 ? 8 : s.rim == 1 ? 5 : s.rim == 2 ? 10 : s.rim == 3 ? 6 : s.rim == 4 ? 12 : 0;
            if (n == 0) b.Cylinder(NHMat.PaintChrome, new Vector3(0, w * .42f, 0), q * .95f, q * .8f, .03f, 18, c); for (int k = 0; k < n; k++) { float a = k * Mathf.PI * 2 / n, tw = s.rim == 4 ? .45f : 0; Vector3 e = new Vector3(Mathf.Cos(a + tw) * q * .93f, w * .46f, Mathf.Sin(a + tw) * q * .93f); b.Beam(NHMat.Paint, new Vector3(Mathf.Cos(a) * r * .1f, w * .46f, Mathf.Sin(a) * r * .1f), e, s.rim == 1 ? .07f : s.rim == 3 ? .055f : .035f, c); if (s.rim == 3) { Vector3 f = new Vector3(Mathf.Cos(a + .28f) * q * .93f, w * .46f, Mathf.Sin(a + .28f) * q * .93f); b.Beam(NHMat.Paint, new Vector3(Mathf.Cos(a) * q * .4f, w * .46f, Mathf.Sin(a) * q * .4f), f, .04f, c); } }
            if (s.brakes > 0) b.Box(NHMat.Paint, new Vector3(r * .42f, w * .3f, 0), new Vector3(.08f, .06f, .18f), s.brakes == 2 ? NHCol.Yellow : NHCol.Red); b.Set(keep);
        }
        public static Vector3 WheelPos(int type, int k) => new Vector3((k % 2 == 0 ? -1 : 1) * (type == Dolmus ? .9f : type == Suv ? .87f : type == Hiper ? .845f : type == Lodos ? .85f : type == Poyraz ? .825f : type == Kombi ? .788f : type == Polis ? .8f : type == Getz ? .7f : type == Minibus ? .78f : type == Panelvan ? .855f : type == Kamyonet ? .8f : type == Ambulans ? .86f : type == Otobus ? .905f : type == Kamyon ? .93f : type >= Elektro ? tekX[type - Elektro] : .82f), WheelR[type], (k < 2 ? 1 : -1) * WheelZ[type] + WheelO[type]);

        public static void Bike(NHMeshBuilder b, NHCol paint, bool rider, int part = 0)
        {
            Matrix4x4 m = b.M;
            if (part == 2) { for (int s = -1; s <= 1; s += 2) { b.Beam(NHMat.Paint, new Vector3(s * .1f, .36f, .76f), new Vector3(s * .1f, 1.02f, .52f), .05f, NHCol.Chrome); b.Beam(NHMat.Solid, new Vector3(s * .05f, 1.03f, .5f), new Vector3(s * .36f, 1.08f, .38f), .045f, NHCol.Black); } b.Box(NHMat.Lamp, new Vector3(0, .88f, .8f), new Vector3(.17f, .1f, .05f), NHCol.ColdWhite); return; }
            if (part == 0) Wheel(b, m, new Vector3(0, .33f, .74f), .33f, .14f, NHCol.Magenta); if (part == 0) Wheel(b, m, new Vector3(0, .33f, -.70f), .33f, .19f, NHCol.Magenta);
            b.Hull(NHMat.Paint, new[] { -.98f, -.45f, .05f, .5f, .78f }, new[] { .07f, .14f, .17f, .14f, .05f }, new[] { .05f, .13f, .18f, .13f, .05f }, new[] { .78f, .52f, .38f, .45f, .72f }, new[] { .90f, .82f, .98f, 1.02f, .90f }, paint);
            b.Box(NHMat.Solid, new Vector3(0, .84f, -.42f), new Vector3(.27f, .08f, .62f), NHCol.Black); b.Box(NHMat.Solid, new Vector3(0, .42f, .02f), new Vector3(.3f, .34f, .42f), NHCol.DarkGrey, true);
            for (int s = -1; s <= 1; s += 2)
            {
                if (part == 0) b.Beam(NHMat.Paint, new Vector3(s * .1f, .36f, .76f), new Vector3(s * .1f, 1.02f, .52f), .05f, NHCol.Chrome); b.Beam(NHMat.Paint, new Vector3(s * .1f, .36f, -.70f), new Vector3(s * .1f, .55f, -.1f), .06f, NHCol.DarkGrey);
                if (part == 0) b.Beam(NHMat.Solid, new Vector3(s * .05f, 1.03f, .5f), new Vector3(s * .36f, 1.08f, .38f), .045f, NHCol.Black); b.Box(NHMat.Neon, new Vector3(s * .185f, .62f, .1f), new Vector3(.015f, .03f, .7f), NHCol.Cyan);
            }
            if (part == 0) b.Box(NHMat.Lamp, new Vector3(0, .88f, .8f), new Vector3(.17f, .1f, .05f), NHCol.ColdWhite); b.Box(NHMat.Neon, new Vector3(0, .86f, -1f), new Vector3(.16f, .05f, .04f), NHCol.Red);
            b.GroundGlow(new Vector3(0, .06f, 0), 1.5f, new Color32(120, 0, 90, 255));
            if (rider)
            {
                b.Ellipsoid(NHMat.Solid, new Vector3(0, 1.2f, -.18f), new Vector3(.21f, .34f, .17f), 8, 5, NHCol.Jacket); b.Ellipsoid(NHMat.Paint, new Vector3(0, 1.62f, .02f), new Vector3(.14f, .16f, .16f), 9, 6, NHCol.Black); b.Box(NHMat.Neon, new Vector3(0, 1.63f, .16f), new Vector3(.18f, .04f, .03f), NHCol.Cyan);
                for (int s = -1; s <= 1; s += 2)
                {
                    b.Beam(NHMat.Solid, new Vector3(s * .19f, 1.38f, -.1f), new Vector3(s * .33f, 1.08f, .36f), .1f, NHCol.Jacket); b.Beam(NHMat.Solid, new Vector3(s * .12f, .92f, -.3f), new Vector3(s * .23f, .82f, .12f), .15f, NHCol.Denim); b.Beam(NHMat.Solid, new Vector3(s * .23f, .82f, .12f), new Vector3(s * .2f, .4f, -.1f), .12f, NHCol.Denim);
                }
            }
            b.Set(m);
        }

        /// <summary>Uçan araç (AV).</summary>
        public static void AV(NHMeshBuilder b)
        {
            b.Hull(NHMat.Paint, new[] { -4f, -3.4f, -.5f, 2.4f, 4.2f }, new[] { 1f, 1.4f, 1.5f, 1.1f, .3f }, new[] { .8f, 1.3f, 1.5f, 1.2f, .4f }, new[] { .3f, 0, -.2f, 0, .4f }, new[] { 1.5f, 1.9f, 2f, 1.5f, .7f }, NHCol.Black);
            b.Hull(NHMat.Paint, new[] { .4f, 1.6f, 3.2f }, new[] { .9f, .8f, .4f }, new[] { 1.1f, 1f, .6f }, new[] { 1.6f, 1.4f, 1f }, new[] { 2.4f, 2.1f, 1.2f }, NHCol.Glass);
            for (int s = -1; s <= 1; s += 2) for (int f = -1; f <= 1; f += 2)
            {
                Vector3 p = new Vector3(s * 2.4f, .5f, f * 2.3f); b.Box(NHMat.Paint, p, new Vector3(1.3f, .7f, 1.7f), NHCol.DarkGrey, true); b.Beam(NHMat.Paint, p, new Vector3(s * 1.2f, .9f, f * 1.8f), .3f, NHCol.Grey); b.Box(NHMat.Neon, p - Vector3.up * .4f, new Vector3(1f, .1f, 1.3f), NHCol.Cyan, true);
            }
            b.Box(NHMat.Neon, new Vector3(0, 1.5f, -4.05f), new Vector3(1.8f, .15f, .1f), NHCol.Red); b.Box(NHMat.Lamp, new Vector3(0, .6f, 4.25f), new Vector3(.6f, .2f, .1f), NHCol.ColdWhite);
        }

        public static void Tram(NHMeshBuilder b)
        {
            for (int k = -1; k <= 1; k++)
            {
                float z = k * 9.6f; b.Box(NHMat.Paint, new Vector3(0, .95f, z), new Vector3(2.6f, 1.2f, 9.2f), NHCol.Red, true); b.Box(NHMat.Paint, new Vector3(0, 2.2f, z), new Vector3(2.5f, 1.3f, 9.2f), NHCol.Glass); b.Box(NHMat.Paint, new Vector3(0, 3.1f, z), new Vector3(2.6f, .5f, 9.2f), NHCol.White);
                b.Box(NHMat.Lamp, new Vector3(0, 2.7f, z), new Vector3(2.52f, .12f, 8.6f), NHCol.WarmWhite); b.Box(NHMat.Neon, new Vector3(0, .5f, z), new Vector3(2.64f, .07f, 9.2f), NHCol.Magenta); if (k < 1) b.Box(NHMat.Solid, new Vector3(0, 1.8f, z + 4.8f), new Vector3(2.2f, 2.6f, .5f), NHCol.Black);
            }
            b.Box(NHMat.Lamp, new Vector3(0, .8f, 14.25f), new Vector3(1.8f, .2f, .06f), NHCol.ColdWhite); b.Box(NHMat.Lamp, new Vector3(0, .8f, -14.25f), new Vector3(1.8f, .2f, .06f), NHCol.ColdWhite);
        }

        /// <summary>Kadıköy-Moda nostaljik tramvayı.</summary>
        public static void OldTram(NHMeshBuilder b)
        {
            b.Box(NHMat.Paint, new Vector3(0, 1f, 0), new Vector3(2.2f, 1.1f, 8.4f), NHCol.Red, true); b.Box(NHMat.Paint, new Vector3(0, 2.05f, 0), new Vector3(2.1f, 1f, 8.3f), NHCol.Glass); b.Box(NHMat.Paint, new Vector3(0, 2.75f, 0), new Vector3(2.3f, .4f, 8.6f), NHCol.Cream); b.Box(NHMat.Paint, new Vector3(0, 3.05f, 0), new Vector3(1.3f, .3f, 7f), NHCol.Cream); b.Box(NHMat.Lamp, new Vector3(0, 2.5f, 0), new Vector3(2.14f, .1f, 7.6f), NHCol.WarmWhite); for (int k = -4; k <= 4; k++) foreach (int s in new[] { -1, 1 }) b.Box(NHMat.Paint, new Vector3(s * 1.07f, 2.05f, k * 1.02f), new Vector3(.05f, 1f, .1f), NHCol.Red); foreach (int s in new[] { -1, 1 }) { b.Box(NHMat.Neon, new Vector3(0, 2.75f, s * 4.32f), new Vector3(1.3f, .24f, .03f), NHCol.Amber); b.Box(NHMat.Lamp, new Vector3(0, 1.1f, s * 4.24f), new Vector3(.3f, .3f, .05f), NHCol.WarmWhite); b.Box(NHMat.Solid, new Vector3(0, .35f, s * 2.4f), new Vector3(1.6f, .5f, 1.8f), NHCol.Black, true); } b.Beam(NHMat.Solid, new Vector3(0, 3.2f, 0), new Vector3(0, 5.4f, -1.8f), .06f, NHCol.DarkGrey);
        }

        // ------------------------------------------------------------ İNSAN
        /// <summary>part: 0 gövde (pivot kalça), 1 baş, 2 kol (pivot omuz), 3 bacak (pivot kalça)</summary>
        public static void Human(NHMeshBuilder b, int part, int variant)
        {
            NHRng r = new NHRng(variant * 31 + 7); NHCol[] tops = { NHCol.Jacket, NHCol.Black, NHCol.Purple, NHCol.Navy, NHCol.Cream, NHCol.Red, NHCol.Teal, NHCol.DarkGrey, NHCol.Orange }, bots = { NHCol.Denim, NHCol.Black, NHCol.DarkGrey, NHCol.Navy };
            NHCol top = tops[r.Int(0, tops.Length)], bot = bots[r.Int(0, bots.Length)], skin = (NHCol)((int)NHCol.Skin1 + r.Int(0, 3)), neon = NHCity.NeonCol(ref r); if (variant == 0) { top = NHCol.Black; bot = NHCol.DarkGrey; neon = NHCol.Cyan; } NHCol[] hairs = { NHCol.Hair, NHCol.Black, NHCol.Pink, NHCol.Teal, NHCol.LightGrey, NHCol.Hair }; NHCol hair = hairs[r.Int(0, hairs.Length)]; bool visor = r.Chance(.4f), coat = r.Chance(.35f), pack = r.Chance(.3f); if (variant == 0) { hair = NHCol.Hair; visor = true; coat = false; } if (variant >= 20) { bool guard = variant == 21; top = guard ? NHCol.Black : variant % 2 == 0 ? NHCol.Cyan : NHCol.Magenta; bot = guard ? NHCol.Black : NHCol.Chrome; hair = guard ? NHCol.Black : variant == 20 ? NHCol.Pink : variant == 22 ? NHCol.LightGrey : NHCol.Violet; neon = variant % 2 == 0 ? NHCol.Magenta : NHCol.Cyan; visor = true; coat = false; pack = false; }
            switch (part)
            {
                case 0:
                    b.Lathe(NHMat.Solid, Vector3.zero, new[] { new Vector2(.01f, -.06f), new Vector2(.16f, -.05f), new Vector2(.165f, .08f), new Vector2(.155f, .2f), new Vector2(.19f, .38f), new Vector2(.2f, .47f), new Vector2(.12f, .56f), new Vector2(.055f, .58f), new Vector2(.05f, .66f) }, 10, top, 1f, .66f);
                    if (coat) b.Lathe(NHMat.Solid, Vector3.zero, new[] { new Vector2(.24f, -.42f), new Vector2(.18f, .1f), new Vector2(.2f, .3f) }, 10, top, 1f, .75f);
                    if (variant >= 20 && variant != 21) { b.Lathe(NHMat.Neon, new Vector3(0, .1f, 0), new[] { new Vector2(.168f, 0), new Vector2(.166f, .02f) }, 10, neon, 1f, .7f); b.Lathe(NHMat.PaintChrome, new Vector3(0, -.2f, 0), new[] { new Vector2(.2f, 0), new Vector2(.17f, .2f) }, 12, NHCol.Chrome, 1f, .8f); }
                    b.Box(NHMat.Neon, new Vector3(0, .3f, .135f), new Vector3(.02f, .3f, .015f), neon); b.Box(NHMat.Solid, new Vector3(0, .02f, 0), new Vector3(.34f, .05f, .24f), NHCol.Black);
                    if (pack) { b.Box(NHMat.Solid, new Vector3(0, .3f, -.2f), new Vector3(.28f, .38f, .16f), NHCol.DarkGrey, true); b.Box(NHMat.Neon, new Vector3(0, .4f, -.285f), new Vector3(.16f, .03f, .01f), neon); }
                    break;
                case 1:
                    b.Ellipsoid(NHMat.Solid, new Vector3(0, .13f, .01f), new Vector3(.088f, .12f, .1f), 10, 7, skin); b.Ellipsoid(NHMat.Solid, new Vector3(0, .165f, -.018f), new Vector3(.1f, .105f, .106f), 10, 6, hair); if (variant >= 20 && variant != 21) b.Ellipsoid(NHMat.Solid, new Vector3(0, .05f, -.1f), new Vector3(.085f, .2f, .05f), 8, 5, hair); b.Box(NHMat.Solid, new Vector3(0, .115f, .112f), new Vector3(.022f, .035f, .025f), skin);
                    if (visor) b.Box(NHMat.Neon, new Vector3(0, .145f, .1f), new Vector3(.15f, .03f, .03f), neon); else for (int s = -1; s <= 1; s += 2) b.Box(NHMat.Solid, new Vector3(s * .035f, .145f, .104f), new Vector3(.022f, .012f, .01f), NHCol.Black);
                    break;
                case 2:
                    b.Lathe(NHMat.Solid, new Vector3(0, -.58f, 0), new[] { new Vector2(.035f, 0), new Vector2(.045f, .25f), new Vector2(.055f, .52f), new Vector2(.05f, .6f), new Vector2(.005f, .63f) }, 7, top); b.Ellipsoid(NHMat.Solid, new Vector3(0, -.63f, .01f), new Vector3(.036f, .07f, .045f), 6, 4, skin); break;
                default:
                    b.Lathe(NHMat.Solid, new Vector3(0, -.84f, 0), new[] { new Vector2(.05f, 0), new Vector2(.055f, .35f), new Vector2(.07f, .45f), new Vector2(.085f, .8f), new Vector2(.01f, .86f) }, 8, bot); b.Hull(NHMat.Solid, new[] { -.08f, .06f, .18f }, new[] { .045f, .05f, .035f }, new[] { .05f, .055f, .045f }, new[] { -.92f, -.92f, -.92f }, new[] { -.78f, -.79f, -.87f }, NHCol.Boot); b.Box(NHMat.Neon, new Vector3(0, -.905f, .02f), new Vector3(.112f, .014f, .2f), neon); break;
            }
        }
        public const float Hip = .92f, Shoulder = 1.38f, HeadY = 1.55f;

        // ------------------------------------------------------------ MESH ÖNBELLEĞİ
        private static readonly Dictionary<int, KeyValuePair<Mesh, Material[]>> cache = new Dictionary<int, KeyValuePair<Mesh, Material[]>>();
        public static void ClearCache() => cache.Clear();
        public static GameObject Make(string name, int key, System.Action<NHMeshBuilder> build, Transform parent, string bl = null, NHCol paint = NHBlend.Marker)
        {
            if (!cache.TryGetValue(key, out KeyValuePair<Mesh, Material[]> e) || e.Key == null)
            {
                NHMeshBuilder b = new NHMeshBuilder(); build(b); NHBlend.Apply(b, bl, paint); Mesh m = b.ToMesh(name, out Material[] mats); cache[key] = e = new KeyValuePair<Mesh, Material[]>(m, mats);
            }
            GameObject go = new GameObject(name); go.transform.SetParent(parent, false); go.AddComponent<MeshFilter>().sharedMesh = e.Key; go.AddComponent<MeshRenderer>().sharedMaterials = e.Value; return go;
        }
        public static GameObject MakeCar(int type, NHCol paint, bool beams, bool wheels, Transform p) => Make("Car", 1000 + type * 1000 + (int)paint * 4 + (beams ? 1 : 0) + (wheels ? 2 : 0), b => Car(b, type, paint, beams, wheels), p);
        public static GameObject MakeBike(NHCol paint, bool rider, Transform p) => Make("Motorcycle", 20000 + (int)paint * 2 + (rider ? 1 : 0), b => Bike(b, paint, rider), p, rider ? "Motor_1" : "Motor_0", paint);
        /// <summary>Sürülen motorun hareketli parçaları: 0 gövde, 1 gidon-çatal, 2 ön teker, 3 arka teker.</summary>
        public static GameObject MakeBikePart(int part, NHCol paint, Transform p) => part < 2 ? Make("BikePart", 21000 + (int)paint * 2 + part, b => Bike(b, paint, false, part + 1), p, "Motor_" + (part + 2), paint) : Make("BikeWheel", 31010 + part, b => BikeWheel(b, part == 2), p, "Teker_" + (part + 4));
        public static void BikeWheel(NHMeshBuilder b, bool front) => Wheel(b, Matrix4x4.identity, Vector3.zero, .33f, front ? .14f : .19f, NHCol.Magenta);
        public static GameObject MakeBoat(int type, Transform p) => (type == 2 ? NHTekne.Yelken(p) : null) ?? Make("Boat", 30000 + type, b => NHTekne.Ciz(b, type), p, "Tekne2_" + type);
        public static GameObject MakeWheel(int type, Transform p) => type >= Hiper && NHBlend.Has("Teker_A" + type) ? Make("Wheel", 31500 + type, b => NHBlend.Stamp(b, "Teker_A" + type, NHCol.Black), p) : Make("Wheel", 31000 + type, b => Wheel(b, Matrix4x4.identity, Vector3.zero, WheelR[type], .23f, type == Sport ? NHCol.Cyan : (NHCol?)null), p, "Teker_" + type);
        /// <summary>Ekranda bu orandan küçük kalınca hiç çizilmez (tek kademeli LOD).</summary>
        public static void UzaktaKapat(GameObject g, float oran) { LODGroup l = g.AddComponent<LODGroup>(); l.SetLODs(new[] { new LOD(oran, g.GetComponentsInChildren<Renderer>()) }); l.RecalculateBounds(); }
        public static GameObject MakeAV(Transform p) => Make("AV", 32000, AV, p, "AV");
        public static GameObject MakeOldTram(Transform p) => Make("OldTram", 32002, OldTram, p, "NostaljikTramvay");
        public static GameObject MakeTram(Transform p) => Make("Tram", 32001, Tram, p, "Tramvay");
        private static readonly Dictionary<int, GameObject> npc = new Dictionary<int, GameObject>();
        /// <summary>Sokak insanı türleri: 1-16 her yerde, 24-31 varlıklı semt, 32-39 emekçi semt. 20-23 sahne ve güvenlik, 40-43 çocuk.</summary>
        public static int Street(int k) => k % 4 == 1 ? 24 + k / 4 % 8 : k % 4 == 3 ? 32 + k / 4 % 8 : 1 + k / 2 % 16;
        /// <summary>İnsan modellerini açılışta belleğe alır; oyun sırasında takılma olmaz.</summary>
        public static void LoadPeople() { for (int i = 1; i < 44; i++) if (!npc.ContainsKey(i)) npc[i] = Resources.Load<GameObject>("NeonHorizon/Npc/N" + i); }
        public static NHHumanoid MakeHuman(int variant, Transform p)
        {
            if (!npc.TryGetValue(variant, out GameObject pf)) npc[variant] = pf = Resources.Load<GameObject>("NeonHorizon/Npc/N" + variant); if (pf != null) return NHSiberGorunum.Tak(Object.Instantiate(pf, p, false).GetComponent<NHHumanoid>(), variant);
            GameObject g = new GameObject("Human_" + variant); g.transform.SetParent(p, false); NHHumanoid h = g.AddComponent<NHHumanoid>();
            Transform P(int part, Vector3 at) { Transform t = Make("P" + part, 40000 + variant * 4 + part, b => Human(b, part, variant), g.transform, "Insan_" + variant + "_" + part).transform; t.localPosition = at; return t; }
            h.torso = P(0, new Vector3(0, Hip, 0)); h.head = P(1, new Vector3(0, HeadY, 0)); h.armL = P(2, new Vector3(-.235f, Shoulder, 0)); h.armR = P(2, new Vector3(.235f, Shoulder, 0)); h.legL = P(3, new Vector3(-.09f, Hip, 0)); h.legR = P(3, new Vector3(.09f, Hip, 0));
            return h;
        }
    }
}
