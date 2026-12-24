using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Hilton kule katları. Asansörden seçilen kat, kulenin gerçek yüksekliğinde kurulur: ortada asansör, çevresinde halka koridor, yedi oda. Pencereden gerçek şehir görünür.</summary>
    public partial class NHOda
    {
        public const int IlkKat = 3, KatSayisi = 20; public const float KatBoyu = 3.2f; private const float DY = 360f / 28;
        private class Kanat { public Transform t; public Collider c; public float yaw, hedef, simdi; }
        private readonly List<Kanat> kanatlar = new List<Kanat>(); private NHVenueBuild otel; private int otelKule = -1, otelKat, hoparlor;

        // ------------------------------------------------------------ KİRA: "kule|kat|oda|gece"
        private static bool Kira(out int kule, out int kat, out int no, out int gece) { kule = kat = no = gece = 0; string[] q = NHSave.Otel.Split('|'); return q.Length == 4 && int.TryParse(q[0], out kule) && int.TryParse(q[1], out kat) && int.TryParse(q[2], out no) && int.TryParse(q[3], out gece); }
        private static int No(int kule, int kat, int no) => kat * 100 + kule * 10 + no + 1;
        /// <summary>Oyuncu kule katındayken lobi içi çizilmez.</summary>
        public static bool Katta(NHVenueBuild v) => me != null && me.oda != null && me.otelKule >= 0 && me.otel == v;
        public static string OtelOdam => Kira(out int a, out int b, out int c, out int g) ? "Oda " + No(a, b, c) + " (" + (a == 0 ? "sol" : "sağ") + " kule, " + b + ". kat)" : "";
        private static NHVenueBuild Otel() { foreach (NHVenueBuild v in NHLife.Venues) if (v.v.type == NHVenueType.Hotel) return v; return null; }
        /// <summary>Resepsiyon: oda kirala, süre uzat, çıkış yap.</summary>
        public static void Resepsiyon()
        {
            if (me == null) return; NHShop s = me.pl.shop; List<(string, string, long, System.Action)> l = new List<(string, string, long, System.Action)>(); void Ver(int kule, int kat, int no, int gece) { s.Close(); NHSave.Otel = kule + "|" + kat + "|" + no + "|" + gece; NHHud.Toast("Kartın hazır: " + OtelOdam + ", " + gece + " gece. Asansör sağda."); }
            if (Kira(out int a, out int b, out int c, out int g)) { l.Add(("Süreyi uzat", OtelOdam + ", kalan " + g + " gece", b == 22 ? 60000 : b > 14 ? 14000 : 6500, () => Ver(a, b, c, g + 1))); l.Add(("Çıkış yap", "Kartını bırak", 0, () => { s.Close(); NHSave.Otel = ""; NHHud.Toast("Resepsiyon: Yine bekleriz efendim."); })); }
            else { l.Add(("Standart oda, 1 gece", "Alt katlar", 6500, () => Ver(Random.Range(0, 2), Random.Range(4, 11), Random.Range(0, 7), 1))); l.Add(("Standart oda, 3 gece", "Alt katlar, indirimli", 17500, () => Ver(Random.Range(0, 2), Random.Range(4, 11), Random.Range(0, 7), 3))); l.Add(("Deluxe oda, 1 gece", "Yüksek kat, şehir manzarası", 14000, () => Ver(Random.Range(0, 2), Random.Range(15, 21), Random.Range(0, 7), 1))); l.Add(("Kral Dairesi, 1 gece", "En üst kat, ayrı salon ve jakuzi", 60000, () => Ver(1, 22, 2, 1))); }
            s.Sec("HILTON RESEPSİYON", l);
        }
        /// <summary>Asansör paneli.</summary>
        public static void Asansor()
        {
            if (me == null) return; NHShop s = me.pl.shop; List<(string, string, long, System.Action)> l = new List<(string, string, long, System.Action)>(); if (Kira(out int a, out int b, out int c, out _)) l.Add(("Odam", OtelOdam, 0, () => { s.Close(); KataGit(a, b); }));
            l.Add(("Lobi", "Resepsiyon, restoran, bar", 0, () => { s.Close(); Lobiye(); })); l.Add(("Sol kule", "Kat seç", 0, () => Katlar(0))); l.Add(("Sağ kule", "Kat seç", 0, () => Katlar(1))); l.Add(("Çatı terası", "Açık hava", 0, () => { s.Close(); NHVenueBuild v = Otel(); me.Cik(false); me.pl.Warp(v.homePos, 0); NHHud.Toast("Çatı terası. İnmek için asansöre gel"); })); s.Sec("ASANSÖR", l);
            void Katlar(int kule) { List<(string, string, long, System.Action)> k = new List<(string, string, long, System.Action)>(); for (int i = IlkKat + KatSayisi - 1; i >= IlkKat; i--) { int kat = i; k.Add((kat + ". kat", kat == 22 ? kule == 1 ? "Kral Dairesi katı" : "Üst kat odaları" : kat > 14 ? "Deluxe odalar" : "Standart odalar", 0, () => { s.Close(); KataGit(kule, kat); })); } s.Sec(kule == 0 ? "SOL KULE" : "SAĞ KULE", k); }
        }
        private static void Lobiye() { NHVenueBuild v = Otel(); me.Cik(false); foreach (NHVenueBuild.Spot q in v.spots) if (q.act == "homeexit") me.pl.Warp(q.p, q.yaw); NHSes.Cal("door_open", .4f); }

        public static bool KataGit(int kule, int kat)
        {
            NHVenueBuild v = Otel(); if (me == null || v == null) return false; me.Cik(false); me.KatKur(v, kule, Mathf.Clamp(kat, IlkKat, IlkKat + KatSayisi - 1)); return true;
        }
        private void KatKur(NHVenueBuild v, int kule, int kat)
        {
            otel = v; otelKule = kule; otelKat = kat; Matrix4x4 vm = v.ext.M; kok = vm.MultiplyPoint3x4(new Vector3(kule == 0 ? -29 : 29, 7.2f + (kat - IlkKat) * KatBoyu, 4)); Vector3 ileri = vm.MultiplyVector(Vector3.forward); float vy = Mathf.Atan2(ileri.x, ileri.z) * Mathf.Rad2Deg; foreach (NHVenueBuild.Spot q in v.spots) if (q.act == "homeexit") { cikis = q.p; cikisYaw = q.yaw; }
            b = new NHMeshBuilder(); c = new NHCollision(); O = 1; oda = new GameObject("Kat_" + kat); oda.transform.SetParent(transform, false); oda.transform.position = kok; giris = new Vector3(0, -50, 0); kanatlar.Clear();
            const float ri = 4.7f, za = 4.235f, H = 2.95f, rd = 11.62f; bool suitKat = kule == 1 && kat == 22; Kira(out int kk, out int kt, out int kn, out int gece); bool benim(int i) => gece > 0 && kk == kule && kt == kat && kn == i; NHRng z = new NHRng(kat * 71 + kule * 1009 + 5); int temiz = z.Int(0, 6), misafir = (temiz + z.Int(1, 6)) % 7; if (suitKat) { temiz = 5; misafir = 0; }
            Color sicak = new Color(1f, .8f, .56f); float yon = 0; Matrix4x4 R = Matrix4x4.identity; float Yon(int i) => vy + 135 + DY * 4 * i;
            // Oda ekseni: orijin kule ortası, +Z pencereye
            void Eksen(Matrix4x4 m, float y) { R = m; yon = y; b.Set(m); } void OdaEksen(float y) => Eksen(Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, y, 0), Vector3.one), y);
            // Odanın içinde bir köşe: yarıçap r, oda yönünden aci kadar sapma, yüzün baktığı ek açı
            void Kose(float y, float r, float aci, float bak) { Vector3 p = Quaternion.Euler(0, y + aci, 0) * new Vector3(0, 0, r); Eksen(Matrix4x4.TRS(p, Quaternion.Euler(0, y + aci + bak, 0), Vector3.one), y + aci + bak); }
            Vector3 P(float x, float y, float d) => R.MultiplyPoint3x4(new Vector3(x, y, d)); void M(string ad, float x, float y, float d, float ek = 0, float s = 1, bool carp = true) { Vector3 p = P(x, y, d); Mob(ad, p.x, p.y, p.z, yon + ek, s, carp); }
            void Is(float x, float y, float d, Color r, float menzil, float g) { Vector3 p = P(x, y, d); Isik(p.x, p.y, p.z, r, menzil, g); } void Dn(float x, float d, float r, string yazi, System.Action a) { Vector3 p = P(x, .1f, d); Do(p.x, p.y, p.z, r, yazi, a); } void Ki(int var, float x, float d, float ek, int poz) { Vector3 p = P(x, 0, d); Kim(var, p.x, p.y, p.z, yon + ek, poz); }
            void Dilim(NHMat m, float r0, float r1, float y, float t, bool alt) { const int N = 56; NHMeshBuilder.Sub s = b.Get(m); for (int k = 0; k < N; k++) for (int q = 0; q < 4; q++) { float a = k * Mathf.PI * 2 / N, e = (k + 1) * Mathf.PI * 2 / N, i = Mathf.Lerp(r0, r1, q / 4f), o = Mathf.Lerp(r0, r1, (q + 1) / 4f); Vector3 U(float g, float rr) => new Vector3(Mathf.Cos(g) * rr, y, Mathf.Sin(g) * rr); Vector3[] v4 = { U(a, i), U(e, i), U(e, o), U(a, o) }; int n = -1; foreach (Vector3 g in v4) { int j = b.Vert(s, g, alt ? Vector3.down : Vector3.up, new Vector2(g.x / t, g.z / t), Vector3.right, new Color32(255, 255, 255, 255)); if (n < 0) n = j; } int[] w = alt ? new[] { 0, 2, 1, 0, 3, 2 } : new[] { 0, 1, 2, 0, 2, 3 }; foreach (int j in w) s.i.Add(n + j); } }

            // Döşeme, tavan, asansör çekirdeği
            OdaEksen(0); Dilim(NHMat.IcMermerKrem, 0, ri, .01f, 2.4f, false); Dilim(NHMat.IcHaliLacivert, 2.6f, 4, .018f, 1.8f, false); Dilim(NHMat.IcMese, ri - .1f, 12, .01f, 1.8f, false); Dilim(NHMat.IcTavan, 0, 12, H, 1.2f, true); c.Box(b.M, new Vector3(0, -.15f, 0), new Vector3(24, .3f, 24)); c.Box(b.M, new Vector3(0, H + .15f, 0), new Vector3(24, .3f, 24));
            for (int i = 0; i < 7; i++)
            {
                OdaEksen(Yon(i)); K(i % 7 == 0 ? NHMat.IcMermerSiyah : NHMat.IcGul, 0, H * .5f, 1.98f, 2.06f, H, .2f, 1.8f, true); foreach (int s in new[] { -1, 1 }) Cita(s * .98f, H * .5f, 2.1f, .03f, H, .03f); B(NHMat.Lamp, 0, H - .03f, 3.2f, 1.5f, .03f, .1f, NHCol.WarmWhite); B(NHMat.Neon, 0, .1f, 2.1f, 1.9f, .025f, .02f, NHCol.Cyan);
                if (i == 0) { foreach (int s in new[] { -1, 1 }) B(NHMat.PaintChrome, s * .4f, 1.1f, 2.1f, .78f, 2.2f, .05f, NHCol.Chrome); B(NHMat.Solid, 0, 1.1f, 2.13f, .015f, 2.2f, .01f, NHCol.Black); B(NHMat.Neon, 0, 2.42f, 2.1f, .5f, .1f, .03f, NHCol.Amber); Dn(0, 2.6f, 1.15f, "[E] Asansör: kat seç", Asansor); }
                else if (i == 3) { M("side_table_01", 0, 0, 2.35f, 0, .8f, false); M("brass_vase_03", 0, .52f, 2.35f, 0, 1.2f, false); } else if (i % 2 == 1) M("fancy_picture_frame_01", 0, 1.35f, 2.12f, 0, 1, false);
            }
            foreach (int i in new[] { 0, 2, 4 }) { OdaEksen(Yon(i) + DY * 2); Is(0, 2, 3.2f, sicak, 7.5f, 3); }

            for (int i = 0; i < 7; i++)
            {
                float Y = Yon(i); bool salon = suitKat && i == 1, suit = suitKat && i == 2, ben = benim(i), acik = i == temiz || i == misafir, dolu = ben || acik || salon && benim(2) || suitKat && (salon || suit); int oda_ = i;
                // Koridor duvarı, kapı ve oda numarası
                OdaEksen(Y); foreach (int s in new[] { -1, 1 }) { K(NHMat.IcSiva, s * 1.31f, H * .5f, za, 1.5f, H, .14f, 2.2f, true); K(NHMat.IcGul, s * 1.31f, .5f, za - .08f, 1.5f, 1, .03f, 1.2f); Cita(s * 1.31f, 1.02f, za - .09f, 1.5f, .025f, .03f); K(NHMat.IcGul, s * .56f, 1.12f, za, .1f, 2.24f, .24f, 1); } K(NHMat.IcSiva, 0, 2.6f, za, 1.14f, .72f, .14f, 2.2f, true); K(NHMat.IcGul, 0, 2.2f, za, 1.2f, .1f, .24f, 1); B(NHMat.Lamp, 1.5f, 1.75f, za - .13f, .1f, .3f, .1f, NHCol.WarmWhite); Cita(1.5f, 1.56f, za - .13f, .13f, .04f, .13f);
                B(NHMat.Solid, -.92f, 1.55f, za - .1f, .46f, .26f, .03f, NHCol.Black); Rakam(No(kule, kat, i), -.92f, 1.55f, za - .125f, .13f, ben ? NHCol.Lime : NHCol.Cyan); B(NHMat.Neon, .8f, 1.12f, za - .12f, .06f, .09f, .02f, ben || acik ? NHCol.Lime : NHCol.Red);
                NHMeshBuilder kb = new NHMeshBuilder(); kb.TexBox(NHMat.IcGul, new Vector3(.51f, 1.08f, 0), new Vector3(1.02f, 2.15f, .06f), 1.3f, true); foreach (int s in new[] { -1, 1 }) { kb.Box(NHMat.PaintChrome, new Vector3(.9f, 1.05f, s * .07f), new Vector3(.16f, .025f, .03f), NHCol.Chrome, true); foreach (float q in new[] { .45f, 1.55f }) kb.Box(NHMat.PaintChrome, new Vector3(.51f, q, s * .034f), new Vector3(.8f, .015f, .006f), NHCol.Yellow, true); }
                GameObject kg = kb.ToObject("Kapi" + i, oda.transform, false); kg.transform.localPosition = P(-.51f, 0, za); BoxCollider bc = kg.AddComponent<BoxCollider>(); bc.center = new Vector3(.51f, 1.08f, 0); bc.size = new Vector3(1.02f, 2.15f, .1f); Kanat kn_ = new Kanat { t = kg.transform, c = bc, yaw = Y, hedef = i == temiz ? -98 : 0, simdi = i == temiz ? -98 : 0 }; kanatlar.Add(kn_);
                if (salon) { } else if (ben || acik) Dn(0, za, 1.25f, ben ? "[E] Kartını okut: kendi odan" : i == misafir ? "[E] Kapıyı aç (içeriden müzik geliyor)" : "[E] Kapı (oda temizleniyor)", () => { kn_.hedef = kn_.hedef == 0 ? -98 : 0; NHSes.Cal(kn_.hedef == 0 ? "door_close" : "door_open", .5f); });
                else { string soz = suit ? "Kral Dairesi. Kart ister: resepsiyondan kiralayabilirsin." : new[] { "Kapıda yazıyor: Rahatsız etmeyin.", "İçeriden ses geldi: Oda servisi istemedik!", "İçeriden horlama geliyor. Uyandırma.", "Kart okuyucu kırmızı yandı: Bu oda senin değil.", "İçeriden televizyon sesi geliyor, açan yok.", "İçeriden biri: Kim o? Yanlış oda!" }[(i * 5 + kat) % 6]; Dn(0, za - .4f, .95f, "[E] Kapıyı çal", () => { NHSes.Cal("doorbell", .35f); NHHud.Toast(soz); }); }
                // Odalar arası duvar; Kral Dairesi'nde salonla yatak odası birleşik
                Kose(Y, 0, DY * 2, 0); if (suitKat && i == 1) { K(NHMat.IcSiva, 0, H * .5f, 5.7f, .14f, H, 2.1f, 2.2f, true); K(NHMat.IcGul, 0, H * .5f, 6.78f, .22f, H, .1f, 1); K(NHMat.IcGul, 0, H * .5f, 11.2f, .22f, H, .9f, 1, true); } else K(NHMat.IcSiva, 0, H * .5f, 8.15f, .14f, H, 7, 2.2f, true);
                // Dış duvar: iki cam (±yarım dilim), ortada dolu ayak, kenarlarda yarım ayak
                foreach (int s in new[] { -1, 0, 1 }) if (s == 0) { Kose(Y, rd, 0, 180); K(NHMat.IcGul, 0, H * .5f, 0, 2.66f, H, .16f, 1.4f, true); }
                    else
                    {
                        Kose(Y, rd - .05f, s * DY * 2, 180); K(NHMat.IcSiva, 0, H * .5f, 0, 2.7f, H, .16f, 2.2f, true); Kose(Y, rd, s * DY, 180); b.Quad(NHMat.IcCam, new Vector3(1.3f, .42f, -.05f), new Vector3(1.3f, 2.7f, -.05f), new Vector3(-1.3f, 2.7f, -.05f), new Vector3(-1.3f, .42f, -.05f), NHCol.White); K(NHMat.IcGul, 0, .2f, .02f, 2.66f, .42f, .2f, 1.2f); K(NHMat.IcGul, 0, 2.82f, .02f, 2.66f, .26f, .2f, 1.2f); c.Box(b.M, new Vector3(0, H * .5f, 0), new Vector3(2.7f, H, .14f)); B(NHMat.PaintChrome, 0, 1.55f, -.03f, .04f, 2.3f, .05f, NHCol.DarkGrey);
                        if (!dolu) continue; foreach (int e in new[] { -1, 1 }) { K(NHMat.IcGul, e * 1.28f, 1.56f, .16f, .14f, 2.4f, .34f, 1.2f); Cita(e * 1.2f, 1.56f, .34f, .025f, 2.4f, .02f); for (int q = 0; q < 6; q++) Sil(NHMat.Solid, e * (1.13f - q * .062f), .04f, .24f + (q % 2) * .05f, .042f, .036f, 2.72f, 8, NHCol.Teal); for (int q = 0; q < 4; q++) Sil(NHMat.Solid, e * (.75f - q * .05f), .04f, .14f + (q % 2) * .03f, .028f, .024f, 2.72f, 7, NHCol.White); } B(NHMat.PaintChrome, 0, 2.74f, .26f, 2.5f, .03f, .03f, NHCol.Yellow); B(NHMat.Neon, 0, .02f, .14f, 2.4f, .02f, .02f, NHCol.Cyan); if (s > 0) { for (int q = 0; q < 5; q++) B(NHMat.Neon, .35f - (q % 3) * .035f, 2.12f - q * .075f, .1f, .34f - (q % 3) * .07f, .016f, .004f, q == 0 ? NHCol.Magenta : NHCol.Cyan); for (int q = 0; q < 6; q++) B(NHMat.Neon, .5f - q * .06f, 1.6f + (q * 7 % 5) * .012f, .1f, .03f, .06f + (q * 7 % 5) * .024f, .004f, NHCol.Cyan); }
                    }
                if (!dolu) continue; OdaEksen(Y); yansi.Add((kok + P(0, 1.4f, 8), Quaternion.Euler(0, Y, 0), new Vector3(8, H, 7.6f)));
                if (salon) Salon(Y); else Yatak(Y, i == misafir && !ben, i == temiz && !ben, ben, suit);
            }

            void Yatak(float Y, bool konuk, bool temizlik, bool ben, bool suit)
            {
                // Tavanda ışıklı yuvarlak göbek
                OdaEksen(Y); Sil(NHMat.Lamp, 0, H - .09f, 8.8f, 1.95f, 1.95f, .035f, 40, NHCol.WarmWhite); Sil(NHMat.Solid, 0, H - .13f, 8.8f, 1.86f, 1.9f, .05f, 40, NHCol.Cream); Is(.6f, 1.95f, 8.6f, sicak, 11, 5.5f); Is(1, 2, 5.6f, sicak, 6, 2.4f);
                Halı(0, 9.1f, 3.4f, 2.6f); foreach (int s in new[] { -1, 0, 1 }) { Kose(Y, rd - .12f, 0, 180); float qy = 1.75f - s * .26f, qx = s * .13f; B(NHMat.Lamp, qx, qy, .02f, .3f, .2f, .02f, NHCol.Amber); foreach (int e in new[] { -1, 1 }) { Cita(qx + e * .17f, qy, .07f, .02f, .24f, .06f); Cita(qx, qy + e * .12f, .07f, .36f, .02f, .06f); } }
                // Yatak: sağ duvarda, dilimli başlık, asma lambalar
                Kose(Y, 8.9f, DY * 2, -90); NHCol ten = NHCol.Cream; K(NHMat.IcGul, 0, 1.15f, .1f, 3.7f, 2.3f, .05f, 1.4f); for (int q = 0; q < 13; q++) { Sil(NHMat.Solid, -1.2f + q * .2f, .3f, .15f, .1f, .1f, 1.4f, 12, ten); b.Ellipsoid(NHMat.Solid, new Vector3(-1.2f + q * .2f, 1.7f, .15f), new Vector3(.1f, .06f, .1f), 12, 6, ten); } B(NHMat.Solid, 0, .22f, 1.2f, 1.98f, .3f, 2.05f, ten, true); B(NHMat.Solid, 0, .47f, 1.2f, 1.9f, .22f, 2, NHCol.White); b.Ellipsoid(NHMat.Solid, new Vector3(0, .57f, 1.35f), new Vector3(.98f, .1f, .9f), 26, 10, NHCol.White);
                foreach (int s in new[] { -1, 1 }) { b.Ellipsoid(NHMat.Solid, new Vector3(s * .47f, .74f, .42f), new Vector3(.4f, .2f, .13f), 18, 10, NHCol.White); b.Ellipsoid(NHMat.Solid, new Vector3(s * .45f, .69f, .62f), new Vector3(.33f, .15f, .1f), 16, 10, s < 0 ? NHCol.Teal : ten); K(NHMat.IcGul, s * 1.42f, .27f, .38f, .62f, .5f, .5f, 1, true); B(NHMat.PaintChrome, s * 1.42f, .53f, .38f, .66f, .03f, .54f, NHCol.Chrome); B(NHMat.PaintChrome, s * 1.42f, 2.2f, .36f, .012f, 1.5f, .012f, NHCol.Chrome); Sil(NHMat.Lamp, s * 1.42f, 1.18f, .36f, .11f, .11f, .24f, 18, NHCol.WarmWhite); foreach (int e in new[] { -1, 1 }) foreach (float h in new[] { 1.12f, 1.48f }) { B(NHMat.PaintChrome, s * 1.42f, h, .36f + e * .16f, .34f, .016f, .016f, NHCol.Chrome); B(NHMat.PaintChrome, s * 1.42f + e * .16f, h, .36f, .016f, .016f, .34f, NHCol.Chrome); } }
                B(NHMat.Neon, 0, 1.92f, .15f, 2.6f, .025f, .03f, suit ? NHCol.Amber : NHCol.Cyan); if (suit) Cita(0, 2.32f, .13f, 3.7f, .04f, .05f); if (ben) Dn(0, 2.5f, 1.4f, "[E] Uyu (bir gece)", Uyu); M("vintage_telephone_wall_clock", 1.42f, 1.9f, .14f, 0, .6f, false);
                // Televizyon duvarı ve masa
                if (!suit) { Kose(Y, 8.7f, -DY * 2, 90); K(NHMat.IcGul, 0, .52f, .24f, 1.7f, .12f, .36f, 1, true); B(NHMat.Paint, 0, 1.35f, .11f, 1.5f, .86f, .05f, NHCol.Black); B(NHMat.Neon, 0, 1.35f, .14f, 1.42f, .78f, .005f, NHCol.Navy); B(NHMat.Neon, -.3f, 1.42f, .146f, .6f, .06f, .004f, NHCol.Magenta); B(NHMat.Neon, -.2f, 1.28f, .146f, .8f, .03f, .004f, NHCol.Cyan); K(NHMat.IcGul, -1.6f, .45f, .3f, .7f, .9f, .5f, 1.2f, true); M("vintage_electric_kettle", -1.6f, .9f, .3f, 0, .9f, false); M("wine_bottles_01", 1.55f, .02f, .35f, 0, .8f, false); }
                Kose(Y, 10.75f, -DY, 180); K(NHMat.IcGul, 0, .75f, 0, 1.7f, .07f, .6f, 1.2f, true); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) { K(NHMat.IcGul, s * .78f, .4f, e * .24f, .06f, .64f, .06f, 1); Cita(s * .78f, .06f, e * .24f, .065f, .12f, .065f); } M("classic_laptop", -.2f, .79f, 0, 0, .8f, false); M("modern_arm_chair_01", .05f, 0, .75f, 170, .82f, false); B(NHMat.PaintChrome, .6f, 1.05f, -.1f, .02f, .55f, .02f, NHCol.Chrome); b.Ellipsoid(NHMat.Lamp, new Vector3(.52f, 1.3f, 0), new Vector3(.1f, .04f, .07f), 12, 8, NHCol.WarmWhite);
                Kose(Y, 10.8f, DY, 180); B(NHMat.Solid, 0, .22f, 0, 2, .36f, .7f, ten, true); b.Ellipsoid(NHMat.Solid, new Vector3(0, .42f, 0), new Vector3(1, .07f, .36f), 22, 8, ten); foreach (int s in new[] { -1, 1 }) b.Ellipsoid(NHMat.Solid, new Vector3(s * .78f, .58f, -.12f), new Vector3(.22f, .18f, .09f), 14, 8, s < 0 ? NHCol.Teal : NHCol.Grey);
                // Dolap ve boy aynası
                Kose(Y, 6.1f, DY * 2, -90); K(NHMat.IcGul, 0, 1.2f, .34f, 1.5f, 2.4f, .5f, 1.4f, true); foreach (int s in new[] { -1, 1 }) Cita(s * .06f, 1.15f, .61f, .02f, .5f, .03f); B(NHMat.Neon, 0, 2.44f, .56f, 1.4f, .02f, .02f, NHCol.Cyan); Banyo(Y, suit);
                OdaEksen(Y); if (temizlik) { Ki(8, .9f, 7.5f, 200, 4); M("wicker_basket_02", 1.5f, 0, 6.9f, 20, 1.2f, false); M("wetfloorsign_01", .1f, 0, 6.6f, 160, 1, false); Sil(NHMat.Paint, .2f, .02f, 9.4f, .19f, .19f, .09f, 24, NHCol.White); Sil(NHMat.Neon, .2f, .11f, 9.4f, .06f, .06f, .01f, 16, NHCol.Cyan); }
                if (konuk) { Ki(5, -.5f, 8.6f, 60, 4); Ki(3, .6f, 8.9f, 250, 4); Kose(Y, 8.9f, DY * 2, -90); Ki(7, 0, 2.2f, 0, 1); OdaEksen(Y); M("vintage_suitcase", -1.5f, 0, 7.6f, 30, .5f, false); Dn(.1f, 8.4f, 1.7f, "[E] Selam ver", () => NHHud.Toast(new[] { "Misafir: Buyur gel, zaten oda servisi üç kişilik geldi.", "Misafir: Manzaraya bak be! Köprü buradan ip gibi görünüyor.", "Misafir: Yanlış oda mı? Olsun, bir çay iç öyle git." }[Random.Range(0, 3)])); }
                if (ben) Dn(-.4f, 9.6f, 1, "[E] Manzaraya bak", () => NHHud.Toast(NHAtmosphere.Night > .5f ? "Kozyatağı ışıl ışıl. Aşağıda E-5 kırmızı bir nehir gibi akıyor." : "Buradan Adalar bile seçiliyor. Şehir sessiz, ne güzel yalan."));
            }
            void Halı(float x, float d, float w, float l)
            {   // Beyaz zeminde turkuaz eşkenar desen
                B(NHMat.Solid, x, .02f, d, w, .014f, l, NHCol.White); int nx = Mathf.RoundToInt(w / .34f), nz = Mathf.RoundToInt(l / .3f); for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { float cx = x - w * .5f + (i + .5f) * w / nx, cz = d - l * .5f + (j + .5f) * l / nz, q = (i + j) % 2 == 0 ? .07f : -.07f; b.Quad(NHMat.Solid, new Vector3(cx - .13f, .029f, cz - .06f - q * .5f), new Vector3(cx - .05f, .029f, cz + .11f), new Vector3(cx + .13f, .029f, cz + .06f + q * .5f), new Vector3(cx + .05f, .029f, cz - .11f), (i * 3 + j) % 5 == 0 ? NHCol.Grey : NHCol.Teal); }
            }
            void Banyo(float Y, bool suit)
            {
                OdaEksen(Y); const float x0 = -.78f, z0 = 4.31f, z1 = 7.15f; K(NHMat.IcMermerBeyaz, -1.95f, .015f, 5.75f, 2.4f, .02f, 2.8f, 1.6f); foreach ((float a, float e) in new[] { (z0, 5.05f), (5.95f, z1) }) K(NHMat.IcTraverten, x0, H * .5f, (a + e) * .5f, .1f, H, e - a, 2, true); K(NHMat.IcTraverten, x0, 2.6f, 5.5f, .1f, .7f, .92f, 2, true); foreach (float q in new[] { 5.05f, 5.95f }) K(NHMat.IcGul, x0, 1.12f, q, .16f, 2.25f, .06f, 1); K(NHMat.IcTraverten, -2.08f, H * .5f, z1, 2.7f, H, .1f, 2, true); Is(-1.7f, 2.1f, 5.7f, new Color(1, .95f, .88f), 5, 3.2f);
                // Tezgâh: damarlı taş, altın süslü ayak, arkadan ışıklı ayna
                K(NHMat.IcOniks, -2, .82f, 6.82f, 2.1f, .16f, .56f, 1.4f, true); K(NHMat.IcOniks, -2, 1.04f, 7.08f, 2.1f, .28f, .04f, 1.4f); foreach (int s in new[] { -1, 1 }) { b.Ellipsoid(NHMat.Paint, new Vector3(-2 + s * .5f, .905f, 6.78f), new Vector3(.27f, .012f, .17f), 24, 6, NHCol.White); B(NHMat.PaintChrome, -2 + s * .5f, 1.04f, 6.98f, .03f, .03f, .2f, NHCol.Chrome); for (int q = 0; q < 3; q++) for (int k = 0; k < 10; k++) { float a = k * Mathf.PI / 5, e = a + Mathf.PI / 5; b.Beam(NHMat.PaintChrome, new Vector3(-2 + s * .96f, .14f + q * .25f + Mathf.Sin(a) * .12f, 6.82f + Mathf.Cos(a) * .2f), new Vector3(-2 + s * .96f, .14f + q * .25f + Mathf.Sin(e) * .12f, 6.82f + Mathf.Cos(e) * .2f), .014f, NHCol.Yellow); } B(NHMat.Solid, -2 + s * .22f, .62f, 6.52f, .2f, .5f, .03f, NHCol.White); } for (int q = 0; q < 4; q++) b.Ellipsoid(NHMat.Solid, new Vector3(-2.55f + q * .36f, .3f, 6.85f), new Vector3(.17f, .09f, .2f), 12, 8, NHCol.White); Cita(-2, .2f, 6.82f, 1.9f, .02f, .46f);
                B(NHMat.Lamp, -2, 1.72f, 7.075f, 1.9f, .96f, .02f, NHCol.ColdWhite); B(NHMat.PaintChrome, -2, 1.72f, 7.06f, 1.78f, .84f, .02f, NHCol.Chrome); B(NHMat.Neon, -1.35f, 1.98f, 7.045f, .3f, .02f, .004f, NHCol.Cyan); B(NHMat.Neon, -1.4f, 1.92f, 7.045f, .2f, .015f, .004f, NHCol.Magenta); foreach (float h in new[] { 1.15f, 2.1f }) B(NHMat.Lamp, x0 - .06f, h, 6.55f, .01f, .025f, 1.1f, NHCol.ColdWhite); for (int q = 0; q < 4; q++) Sil(NHMat.Solid, -2.12f + q * .08f, .9f, 6.98f, .022f, .022f, .1f, 10, q % 2 == 0 ? NHCol.Cream : NHCol.Amber);
                // Klozet
                B(NHMat.Paint, -1.35f, .22f, 4.72f, .3f, .4f, .42f, NHCol.White, true); b.Ellipsoid(NHMat.Paint, new Vector3(-1.35f, .42f, 4.82f), new Vector3(.2f, .05f, .27f), 20, 8, NHCol.White); B(NHMat.PaintChrome, -1.35f, 1.05f, 4.36f, .24f, .16f, .02f, NHCol.Chrome);
                // Küvet: kavisli dilimli duvar, cam bölme, tepe duşu
                Kose(Y, 5.95f, -DY * 2, 90); B(NHMat.Solid, 0, .28f, .47f, 1.75f, .54f, .72f, NHCol.Cream, true); b.Ellipsoid(NHMat.Paint, new Vector3(0, .553f, .47f), new Vector3(.76f, .012f, .28f), 28, 6, NHCol.White); b.Ellipsoid(NHMat.IcCam, new Vector3(0, .565f, .47f), new Vector3(.7f, .008f, .24f), 24, 6, NHCol.Cyan); for (int q = 0; q < 24; q++) Sil(NHMat.Solid, -.88f + q * .0765f, .55f, .1f, .036f, .036f, 2.3f, 8, q % 2 == 0 ? NHCol.Grey : NHCol.LightGrey); b.Quad(NHMat.IcCam, new Vector3(-.85f, .56f, .82f), new Vector3(-.85f, 2.3f, .82f), new Vector3(.1f, 2.3f, .82f), new Vector3(.1f, .56f, .82f), NHCol.White); b.Quad(NHMat.IcCam, new Vector3(.1f, .56f, .82f), new Vector3(.1f, 2.3f, .82f), new Vector3(-.85f, 2.3f, .82f), new Vector3(-.85f, .56f, .82f), NHCol.White); B(NHMat.PaintChrome, -.38f, 1.35f, .85f, .6f, .02f, .02f, NHCol.Chrome); B(NHMat.Solid, -.38f, 1.12f, .86f, .42f, .5f, .03f, NHCol.White); Sil(NHMat.PaintChrome, .45f, 2.5f, .45f, .14f, .14f, .03f, 20, NHCol.Chrome); B(NHMat.PaintChrome, .45f, 2.74f, .45f, .025f, .45f, .025f, NHCol.Chrome);
            }
            void Salon(float Y)
            {   // Kral Dairesi salonu: koltuk takımı, bar, jakuzi
                OdaEksen(Y); Is(0, 1.9f, 8.6f, sicak, 11, 5.5f); Is(0, 2, 5.6f, sicak, 6, 2.4f); Sil(NHMat.Lamp, 0, H - .09f, 8.2f, 1.75f, 1.75f, .035f, 40, NHCol.WarmWhite); Sil(NHMat.PaintChrome, 0, H - .13f, 8.2f, 1.66f, 1.7f, .05f, 40, NHCol.Yellow); M("Chandelier_03", 0, H - .1f, 8.2f, 0, 1.1f, false); Halı(0, 8, 3.8f, 3); M("sofa_03", 0, 0, 6.7f, 0, 1); M("modern_coffee_table_02", 0, 0, 8, 0, 1); M("mid_century_lounge_chair", -1.7f, 0, 8.5f, 120, 1); M("mid_century_lounge_chair", 1.6f, 0, 8.7f, 240, 1); M("tea_set_01", 0, .42f, 8, 0, .8f, false);
                Kose(Y, 7.2f, -DY * 2, 90); K(NHMat.IcOniks, 0, .55f, 1, 2, 1.1f, .4f, 1.6f, true); K(NHMat.IcMermerSiyah, 0, 1.12f, 1, 2.15f, .06f, .6f, 1.6f); for (int r = 0; r < 3; r++) { K(NHMat.IcGul, 0, 1.2f + r * .42f, .2f, 2, .03f, .24f, 1); B(NHMat.Neon, 0, 1.23f + r * .42f, .1f, 1.9f, .012f, .012f, NHCol.Amber); for (int q = 0; q < 10; q++) { NHCol s = new[] { NHCol.Green, NHCol.Amber, NHCol.WoodDark, NHCol.Red, NHCol.White }[(q + r * 2) % 5]; Sil(NHMat.Paint, -.85f + q * .19f, 1.22f + r * .42f, .2f, .035f, .035f, .2f, 10, s); Sil(NHMat.Paint, -.85f + q * .19f, 1.42f + r * .42f, .2f, .03f, .012f, .09f, 10, NHCol.Black); } } M("bar_chair_round_01", -.5f, 0, 1.6f, 180, 1); M("bar_chair_round_01", .5f, 0, 1.6f, 180, 1);
                OdaEksen(Y); Sil(NHMat.IcMermerBeyaz, -.6f, 0, 10.35f, 1.12f, 1.12f, .5f, 32, NHCol.White); Sil(NHMat.Neon, -.6f, .5f, 10.35f, 1, 1, .015f, 32, NHCol.Cyan); Sil(NHMat.IcCam, -.6f, .52f, 10.35f, 1, 1, .01f, 32, NHCol.White); c.Box(b.M, new Vector3(-.6f, .25f, 10.35f), new Vector3(2, .5f, 2)); M("potted_plant_04", 2.4f, 0, 10.4f, 0, 1.6f); Dn(-.6f, 9.1f, 1.1f, "[E] Jakuzi", () => NHHud.Toast("Su tam kıvamında. Aşağıda şehir koşturuyor, sen koşturmuyorsun."));
            }

            GameObject g = b.ToObject("Ic", oda.transform, false); g.transform.localPosition = Vector3.zero; c.AddTo(g); StartCoroutine(NHMob.Dose(new List<NHMob>(mobs), oda.transform, new List<(Vector3, Quaternion, Vector3)>(yansi), 12)); NHLife.OdaIc = true; NHSes.Cal("door_open", .5f); foreach (Kanat k in kanatlar) Dondur(k); canli = t => { foreach (Kanat k in kanatlar) if (k.simdi != k.hedef) { k.simdi = Mathf.MoveTowards(k.simdi, k.hedef, Time.deltaTime * 190); Dondur(k); } };
            OdaEksen(Yon(0)); pl.Warp(kok + P(0, .1f, 3), Yon(0)); NHHud.Toast("Hilton, " + (kule == 0 ? "sol" : "sağ") + " kule, " + kat + ". kat");
        }
        private static void Dondur(Kanat k) { k.t.localRotation = Quaternion.Euler(0, k.yaw + k.simdi, 0); k.c.enabled = k.simdi == 0; }
        /// <summary>Kendi odasında uyku: bir gece düşer. Son geceden sonra kart, kattan ayrılınca biter.</summary>
        private void Uyu()
        {
            if (!Kira(out int a, out int k, out int n, out int g)) { NHHud.Toast("Kartının süresi doldu. Resepsiyona uğra."); return; } pl.shop.atmo.hour = 9; NHSave.Otel = g > 1 ? a + "|" + k + "|" + n + "|" + (g - 1) : ""; NHHud.Toast(g > 1 ? "Bulut gibi yatak. Günaydın! Kalan gece: " + (g - 1) : "Bulut gibi yatak. Günaydın! Kart süren doldu, çıkışta resepsiyona uğra.");
        }
        /// <summary>Yedi parçalı neon rakamlar; -Z'den bakana dönük.</summary>
        private void Rakam(int sayi, float x, float y, float z, float h, NHCol renk)
        {
            string s = sayi.ToString(); float w = h * .5f, ara = w * 1.45f; string[] p = { "abcdef", "bc", "abged", "abgcd", "fgbc", "afgcd", "afgedc", "abc", "abcdefg", "abcdfg" }; for (int i = 0; i < s.Length; i++) { float cx = x + (i - (s.Length - 1) * .5f) * ara; foreach (char k in p[s[i] - '0']) { bool yatay = k == 'a' || k == 'g' || k == 'd'; float py = k == 'a' ? h * .5f : k == 'd' ? -h * .5f : k == 'g' ? 0 : k == 'f' || k == 'b' ? h * .25f : -h * .25f, px = yatay ? 0 : k == 'b' || k == 'c' ? w * .5f : -w * .5f; B(NHMat.Neon, cx + px, y + py, z, yatay ? w : .014f, yatay ? .014f : h * .5f, .01f, renk); } }
        }
    }
}
