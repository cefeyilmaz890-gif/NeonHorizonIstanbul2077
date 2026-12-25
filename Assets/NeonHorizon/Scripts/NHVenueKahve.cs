using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Bayramefendi Osmanlı Kahvecisi: önde asma ışıklı açık bahçe, içeride kum ocaklı tezgâh, sedir köşesi ve salon; üst katlar kapalı.
    /// Mobilyalar kullanıcının kafe fotoğraflarından ölçü alınarak modellendi (taba deri koltuk, çıtalı metal sandalye, oval konsol, dalgalı ayna, servis dolabı).
    /// </summary>
    public partial class NHVenueBuild
    {
        // ------------------------------------------------------------ KAFE MOBİLYASI (diğer kafeler de kullanır)
        private void Yerlestir(float x, float y, float z, float yaw, System.Action a) { Matrix4x4 k = inn.M; inn.Set(k * Matrix4x4.TRS(V(x, y, z), Quaternion.Euler(0, yaw, 0), Vector3.one)); a(); inn.Set(k); }
        /// <summary>Taba deri, sırtı kavrayan alçak koltuk. Oturan yaw yönüne bakar.</summary>
        private void TabaKoltuk(float x, float y, float z, float yaw, bool kisi = false)
        {
            Yerlestir(x, y, z, yaw, () =>
            {
                foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) inn.Lathe(NHMat.Paint, V(s * .23f, 0, f * .2f), new[] { new Vector2(.016f, 0), new Vector2(.03f, .25f) }, 10, NHCol.WoodDark); inn.Cylinder(NHMat.Paint, V(0, .24f, 0), .31f, .32f, .035f, 28, NHCol.WoodDark);
                Deri(new[] { new Vector2(.02f, .275f), new Vector2(.31f, .275f), new Vector2(.335f, .31f), new Vector2(.335f, .4f), new Vector2(.31f, .445f), new Vector2(.2f, .465f), new Vector2(.001f, .47f) }, 28);
                const int N = 22; const float A = 118; Vector3 P(float a, float r, float h) => V(Mathf.Sin(a) * r, h, -Mathf.Cos(a) * r);   // sırt: yanlara doğru alçalan yay
                (Vector3 i0, Vector3 i1, Vector3 t, Vector3 o1, Vector3 o0) K(int i) { float u = i / (float)N * 2 - 1, a = u * A * Mathf.Deg2Rad, h = Mathf.Lerp(.8f, .53f, Mathf.Pow(Mathf.Abs(u), 2.2f)); return (P(a, .285f, .43f), P(a, .3f, h - .03f), P(a, .335f, h), P(a, .375f, h - .035f), P(a, .355f, .3f)); }
                for (int i = 0; i < N; i++) { var p = K(i); var q = K(i + 1); float u0 = i / 9f, u1 = (i + 1) / 9f; void Q(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float v) => inn.Quad(NHMat.IcTabaDeri, a, b, c, d, new Vector2(u0, v), new Vector2(u1, v + .5f)); Q(q.i0, q.i1, p.i1, p.i0, 0); Q(q.i1, q.t, p.t, p.i1, .5f); Q(q.t, q.o1, p.o1, p.t, .6f); Q(q.o1, q.o0, p.o0, p.o1, 1); }
                foreach (int k in new[] { 0, N }) { var p = K(k); if (k == 0) { inn.Quad(NHMat.IcTabaDeri, p.o0, p.i0, p.i1, p.o1, Vector2.zero, Vector2.one * .3f); inn.Quad(NHMat.IcTabaDeri, p.o1, p.i1, p.t, p.t, Vector2.zero, Vector2.one * .1f); } else { inn.Quad(NHMat.IcTabaDeri, p.i0, p.o0, p.o1, p.i1, Vector2.zero, Vector2.one * .3f); inn.Quad(NHMat.IcTabaDeri, p.i1, p.o1, p.t, p.t, Vector2.zero, Vector2.one * .1f); } }
                col.Box(inn.M, V(0, .35f, 0), V(.62f, .7f, .62f)); if (kisi) OturanEkle(0, 0, .03f, 0);
            });
        }
        /// <summary>Kaplamalı dönel yüzey: uv çevre ve yükseklikten.</summary>
        private void Deri(Vector2[] pr, int seg, NHMat m = NHMat.IcTabaDeri) { for (int i = 0; i < seg; i++) { float a = i * Mathf.PI * 2 / seg, b = (i + 1) * Mathf.PI * 2 / seg; for (int k = 0; k + 1 < pr.Length; k++) { Vector3 P(float t, Vector2 q) => V(Mathf.Sin(t) * q.x, q.y, Mathf.Cos(t) * q.x); inn.Quad(m, P(b, pr[k]), P(b, pr[k + 1]), P(a, pr[k + 1]), P(a, pr[k]), new Vector2(i * 3f / seg, k * .12f), new Vector2((i + 1) * 3f / seg, (k + 1) * .12f)); } } }
        private void OturanEkle(float x, float y, float z, float yaw, int v = -1) { Vector3 p = inn.M.MultiplyPoint3x4(V(x, y, z)); Vector3 f = inn.M.MultiplyVector(Quaternion.Euler(0, yaw, 0) * Vector3.forward); actors.Add(new Actor { p = p, yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg, pose = 1, variant = v < 0 ? r.Int(1, 17) : v, scale = 1 }); }

        /// <summary>Çıtalı metal bahçe sandalyesi: boru iskelet, oturakta ve sırtta kavisli çıtalar.</summary>
        private void CitaSandalye(float x, float y, float z, float yaw, NHCol c, bool kisi = false)
        {
            Yerlestir(x, y, z, yaw, () =>
            {
                foreach (int s in new[] { -1, 1 }) { Yol(inn, NHMat.Paint, new[] { V(s * .24f, 0, .24f), V(s * .225f, .43f, .2f), V(s * .22f, .445f, .1f), V(s * .22f, .44f, -.17f), V(s * .215f, .5f, -.215f), V(s * .2f, .76f, -.27f), V(s * .15f, .82f, -.285f), V(0, .835f, -.295f) }, .026f, c); inn.Beam(NHMat.Paint, V(s * .225f, .43f, -.12f), V(s * .25f, 0, -.27f), .026f, c); }
                for (int i = 0; i < 9; i++) { float q = .19f - i * .043f; for (int k = 0; k < 4; k++) { float a = -.21f + k * .105f, b = a + .105f; float H(float u) => .452f - (1 - u * u / .0441f) * .012f; inn.Quad(NHMat.Paint, V(a, H(a), q - .015f), V(a, H(a), q + .015f), V(b, H(b), q + .015f), V(b, H(b), q - .015f), c); inn.Quad(NHMat.Paint, V(b, H(b) - .008f, q - .015f), V(b, H(b) - .008f, q + .015f), V(a, H(a) - .008f, q + .015f), V(a, H(a) - .008f, q - .015f), c); } }
                for (int i = 0; i < 5; i++) { float h = .56f + i * .052f, d = -.225f - (h - .5f) * .2f; Yol(inn, NHMat.Paint, new[] { V(-.205f, h, d), V(-.1f, h, d - .028f), V(.1f, h, d - .028f), V(.205f, h, d) }, .022f, c); }
                if (kisi) OturanEkle(0, 0, .02f, 0);
            });
        }
        /// <summary>Kare mermer tablalı, dökme ayaklı masa; üstünde fincan, su bardağı ve lokum.</summary>
        private void MermerMasa(float x, float y, float z, float en, int dolu, NHCol sandalye, bool taba = false, NHMat tabla = NHMat.IcKafeTas)
        {
            Tex(inn, tabla, V(x, y + .74f, z), V(en, .03f, en), .9f, false); inn.Cylinder(NHMat.Paint, V(x, y, z), .22f, .2f, .02f, 24, NHCol.Black); inn.Cylinder(NHMat.Paint, V(x, y + .02f, z), .035f, .03f, .69f, 14, NHCol.Black); I(NHMat.Paint, V(x, y + .715f, z), V(en * .55f, .02f, en * .55f), NHCol.Black); col.Box(inn.M, V(x, y + .4f, z), V(en, .8f, en)); MasaUstu(x, y, z, en, dolu);
            for (int k = 0; k < 4; k++)
            {
                if (k >= 2 && en < .75f) break; float a = k * Mathf.PI * .5f + (en < .75f && k == 1 ? Mathf.PI * .5f : 0), sx = Mathf.Sin(a), sz = Mathf.Cos(a), u = en * .5f + (taba ? .38f : .3f), yaw = a * Mathf.Rad2Deg + 180 + r.Range(-9f, 9f); bool o = k < dolu; if (taba) TabaKoltuk(x + sx * u, y, z + sz * u, yaw, o); else CitaSandalye(x + sx * u, y, z + sz * u, yaw, sandalye, o); if (o) Fincan(x + sx * en * .28f, y + .755f, z + sz * en * .28f);
            }
            inn.Lathe(NHMat.Paint, V(x, y + .755f, z), new[] { new Vector2(.05f, 0), new Vector2(.075f, .012f), new Vector2(.072f, .014f) }, 16, NHCol.Amber); for (int k = 0; k < 4; k++) I(NHMat.PaintMatte, V(x - .02f + k % 2 * .036f, y + .782f, z - .018f + k / 2 * .036f), V(.026f, .024f, .026f), k % 2 == 0 ? NHCol.Pink : NHCol.Cream);
        }
        private void Fincan(float x, float y, float z) { inn.Lathe(NHMat.Paint, V(x, y, z), new[] { new Vector2(.03f, 0), new Vector2(.062f, .01f), new Vector2(.06f, .013f), new Vector2(.02f, .008f) }, 18, NHCol.White); inn.Lathe(NHMat.Paint, V(x, y + .008f, z), new[] { new Vector2(.018f, 0), new Vector2(.031f, .03f), new Vector2(.033f, .05f), new Vector2(.029f, .048f) }, 18, NHCol.White); inn.Cylinder(NHMat.Paint, V(x, y + .046f, z), .029f, .029f, .003f, 14, NHCol.WoodDark); inn.Cylinder(NHMat.Neon, V(x, y + .036f, z), .0325f, .033f, .003f, 18, NHCol.Amber); }

        /// <summary>Uzun oval konsol, üstünde pembe kuru çiçekli vazo ve küçük pirinç lamba.</summary>
        private void OvalKonsol(float x, float y, float z, float yaw, float w = 1.9f)
        {
            Yerlestir(x, y, z, yaw, () =>
            {
                const float D = .46f; Vector3 Kk(int i, float sis, float h) { float a = i * Mathf.PI * 2 / 32, e = w * .5f - D * .5f; return V(Mathf.Cos(a) * (D * .5f + sis) + (Mathf.Cos(a) >= 0 ? e : -e), h, Mathf.Sin(a) * (D * .5f + sis)); }
                for (int i = 0; i < 32; i++) { inn.Quad(NHMat.PaintMatte, Kk(i, .02f, .72f), Kk(i, .02f, .79f), Kk(i + 1, .02f, .79f), Kk(i + 1, .02f, .72f), NHCol.WoodDark); inn.Quad(NHMat.PaintMatte, Kk(i + 1, .02f, .79f), Kk(i, .02f, .79f), Kk(i, -.02f, .795f), Kk(i + 1, -.02f, .795f), NHCol.WoodDark); inn.Quad(NHMat.Paint, V(0, .796f, 0), V(0, .796f, 0), Kk(i + 1, -.02f, .796f), Kk(i, -.02f, .796f), NHCol.White); }
                foreach (int s in new[] { -1, 1 }) for (int k = -2; k <= 2; k++) inn.Cylinder(NHMat.PaintMatte, V(s * (w * .5f - .36f) + k * .06f, 0, 0), .035f, .035f, .72f, 12, NHCol.WoodDark); I(NHMat.PaintMatte, V(0, .2f, 0), V(w - .7f, .05f, .3f), NHCol.WoodDark); col.Box(inn.M, V(0, .4f, 0), V(w, .8f, D)); Vazo(-w * .5f + .32f, .797f, 0);
                inn.Lathe(NHMat.PaintChrome, V(w * .5f - .4f, .797f, 0), new[] { new Vector2(.06f, 0), new Vector2(.05f, .015f), new Vector2(.01f, .03f), new Vector2(.01f, .15f) }, 18, NHCol.Yellow); inn.Lathe(NHMat.Lamp, V(w * .5f - .4f, .93f, 0), new[] { new Vector2(.1f, 0), new Vector2(.075f, .05f), new Vector2(.001f, .075f) }, 18, NHCol.WarmWhite);
            });
        }
        private void Vazo(float x, float y, float z)
        {
            inn.Lathe(NHMat.PaintMatte, V(x, y, z), new[] { new Vector2(.055f, 0), new Vector2(.085f, .04f), new Vector2(.09f, .17f), new Vector2(.07f, .24f), new Vector2(.05f, .27f), new Vector2(.055f, .3f), new Vector2(.043f, .3f) }, 22, NHCol.P11); for (int i = 0; i < 15; i++) { float a = i * 2.4f, e = .05f + .016f * i % .16f; Vector3 p = V(x, y + .28f, z), q = V(x + Mathf.Cos(a) * e, y + .52f + r.Range(-.05f, .1f), z + Mathf.Sin(a) * e * .8f); inn.Beam(NHMat.PaintMatte, p, q, .006f, NHCol.Magenta); for (int k = 0; k < 9; k++) { Vector3 t = Vector3.Lerp(p, q, .35f + k * .075f); inn.Beam(NHMat.PaintMatte, t, t + V(Mathf.Cos(a + k * 2.1f) * .035f, .032f, Mathf.Sin(a + k * 2.1f) * .035f), .009f, k % 3 == 0 ? NHCol.Pink : NHCol.Magenta); } }
        }
        /// <summary>Dalgalı kalın çerçeveli duvar aynası; yüzü -z.</summary>
        private void DalgaAyna(float x, float y, float z, float yaw, float s = 1)
        {
            Yerlestir(x, y, z, yaw, () =>
            {
                const int N = 48; Vector3 P(int i, float e, float d) { float a = i * Mathf.PI * 2 / N, q = 1 + .1f * Mathf.Sin(a * 2 + .7f) + .055f * Mathf.Sin(a * 3 + 2); return V(Mathf.Cos(a) * (.42f * q + e) * s, Mathf.Sin(a) * (.66f * q + e) * s, d); }
                for (int i = 0; i < N; i++) { inn.Quad(NHMat.Paint, P(i, .07f, 0), P(i, .055f, -.05f), P(i + 1, .055f, -.05f), P(i + 1, .07f, 0), NHCol.WoodDark); inn.Quad(NHMat.Paint, P(i, .055f, -.05f), P(i, .01f, -.055f), P(i + 1, .01f, -.055f), P(i + 1, .055f, -.05f), NHCol.WoodDark); inn.Quad(NHMat.Paint, P(i, .01f, -.055f), P(i, 0, -.02f), P(i + 1, 0, -.02f), P(i + 1, .01f, -.055f), NHCol.WoodDark); inn.Quad(NHMat.PaintChrome, P(i, 0, -.02f), V(0, 0, -.02f), V(0, 0, -.02f), P(i + 1, 0, -.02f), NHCol.White); }
            });
        }
        /// <summary>Tepsi bırakma ve çöp dolabı: siyah ahşap gövde, yuvarlak çöp ağzı, tepsi rafları.</summary>
        private void ServisDolabi(float x, float y, float z, float yaw)
        {
            Yerlestir(x, y, z, yaw, () =>
            {
                foreach (int s in new[] { -1, 1 }) Tex(inn, NHMat.IcKaraAhsap, V(s * .62f, .5f, 0), V(.04f, 1, .55f), 1, false); Tex(inn, NHMat.IcKaraAhsap, V(0, .5f, .26f), V(1.24f, 1, .03f), 1, false); Tex(inn, NHMat.IcKaraAhsap, V(0, 1.01f, 0), V(1.34f, .04f, .6f), 1, false); Tex(inn, NHMat.IcKaraAhsap, V(.31f, .5f, -.25f), V(.58f, .94f, .03f), 1, false); foreach (int s in new[] { -1, 1 }) I(NHMat.PaintMatte, V(s * .65f, 1.08f, .02f), V(.03f, .12f, .56f), NHCol.Black); I(NHMat.PaintMatte, V(0, 1.08f, .28f), V(1.32f, .12f, .03f), NHCol.Black);
                inn.Cylinder(NHMat.Paint, V(.31f, 1.03f, -.02f), .13f, .13f, .006f, 24, NHCol.Black); for (int k = 0; k < 4; k++) { I(NHMat.PaintMatte, V(-.3f, .14f + k * .23f, 0), V(.56f, .02f, .5f), NHCol.DarkGrey); if (k < 3) for (int q = 0; q < 1 + k; q++) I(NHMat.Paint, V(-.3f, .165f + k * .23f + q * .02f, -.02f), V(.42f, .014f, .32f), q % 2 == 0 ? NHCol.Brick : NHCol.WoodDark); } I(NHMat.PaintMatte, V(.31f, .62f, -.268f), V(.12f, .12f, .004f), NHCol.LightGrey); I(NHMat.PaintChrome, V(.08f, .5f, -.275f), V(.015f, .18f, .02f), NHCol.Chrome); col.Box(inn.M, V(0, .55f, 0), V(1.3f, 1.1f, .6f));
            });
        }
        private void RaySpot(float x, float y, float z, float boy, int n, float yaw = 0) => Yerlestir(x, y, z, yaw, () => { I(NHMat.Paint, V(0, 0, 0), V(boy, .03f, .035f), NHCol.Black); for (int i = 0; i < n; i++) { float q = (i - (n - 1) * .5f) * boy / n; inn.Beam(NHMat.Paint, V(q, -.01f, 0), V(q, -.09f, 0), .018f, NHCol.Black); inn.Beam(NHMat.Paint, V(q, -.07f, .03f), V(q, -.25f, -.06f), .085f, NHCol.Black); inn.Beam(NHMat.Lamp, V(q, -.25f, -.06f), V(q, -.256f, -.063f), .068f, NHCol.WarmWhite); } });
        /// <summary>Kattaki yeşil ışıklı acil çıkış camı.</summary>
        private void CikisIsigi(float x, float y, float z, float yaw) => Yerlestir(x, y, z, yaw, () => { I(NHMat.Paint, V(0, .13f, 0), V(.4f, .06f, .06f), NHCol.LightGrey); I(NHMat.Neon, V(0, 0, 0), V(.38f, .2f, .012f), NHCol.Teal); I(NHMat.Lamp, V(-.1f, .015f, -.008f), V(.035f, .09f, .004f), NHCol.White); inn.Quad(NHMat.Lamp, V(-.1f, -.075f, -.009f), V(-.15f, -.02f, -.009f), V(-.05f, -.02f, -.009f), V(-.1f, -.075f, -.009f), NHCol.White); inn.Ellipsoid(NHMat.Lamp, V(.1f, .06f, -.008f), V(.015f, .016f, .004f), 8, 6, NHCol.White); inn.Beam(NHMat.Lamp, V(.1f, .035f, -.008f), V(.085f, -.02f, -.008f), .022f, NHCol.White); inn.Beam(NHMat.Lamp, V(.085f, -.02f, -.008f), V(.12f, -.075f, -.008f), .013f, NHCol.White); inn.Beam(NHMat.Lamp, V(.085f, -.02f, -.008f), V(.04f, -.055f, -.008f), .013f, NHCol.White); inn.Beam(NHMat.Lamp, V(.1f, .025f, -.008f), V(.145f, 0, -.008f), .011f, NHCol.White); });
        /// <summary>Kendi çizimimiz: iri yapraklı ya da tepeli manzara tablosu.</summary>
        private void YaprakTablo(float x, float y, float z, float yaw, float w, float h, bool manzara) => Yerlestir(x, y, z, yaw, () =>
        {
            I(NHMat.PaintMatte, V(0, 0, 0), V(w + .09f, h + .09f, .045f), NHCol.Brick); I(NHMat.PaintMatte, V(0, 0, -.018f), V(w, h, .02f), manzara ? NHCol.P11 : NHCol.Black); NHCol[] c = { NHCol.Leaf1, NHCol.Leaf2, NHCol.Leaf3, NHCol.Teal, NHCol.Green };
            if (manzara) for (int k = 0; k < 4; k++) { float d = -.03f - k * .0012f; for (int i = 0; i < 16; i++) { float a = -w * .5f + i * w / 16, b = a + w / 16; float H(float q) => h * (.12f - k * .15f) + Mathf.Sin(q * (3 + k) + k * 2) * h * .07f; inn.Quad(NHMat.PaintMatte, V(a, -h * .5f, d), V(a, H(a), d), V(b, H(b), d), V(b, -h * .5f, d), c[(4 - k + 1) % 5]); } }
            else for (int i = 0; i < 26; i++) { float a = r.Range(0, 6.28f), u = r.Range(.14f, .24f) * w, g = u * .32f; Vector3 p = V(r.Range(-.34f, .34f) * w, r.Range(-.34f, .34f) * h, -.03f - i * .0004f), f = V(Mathf.Cos(a), Mathf.Sin(a), 0), s = V(-f.y, f.x, 0); Vector3 e0 = p - f * u * .5f, e1 = p + f * u * .5f, m0 = p + s * g * .5f, m1 = p - s * g * .5f; NHCol q = i % 9 == 4 ? NHCol.Orange : c[i % 5]; inn.Quad(NHMat.PaintMatte, e0, m0, e1, m1, q); inn.Quad(NHMat.PaintMatte, e0 + V(0, 0, -.0002f), p + s * .004f + V(0, 0, -.0002f), e1 + V(0, 0, -.0002f), p - s * .004f + V(0, 0, -.0002f), NHCol.P11); }
        });

        /// <summary>Osmanlı sediri: ahşap kasa, dokuma minder, sırt yastıkları. Yüzü -z.</summary>
        private void Sedir(float x, float y, float z, float w, float yaw, int kisi)
        {
            Yerlestir(x, y, z, yaw, () =>
            {
                Tex(inn, NHMat.IcEskiMese, V(0, .16f, 0), V(w, .32f, .85f), 1, false); for (float q = -w * .5f + .25f; q < w * .5f; q += .5f) I(NHMat.Paint, V(q, .16f, -.43f), V(.3f, .2f, .012f), NHCol.WoodDark); Tex(inn, NHMat.IcJakar, V(0, .4f, -.02f), V(w - .04f, .17f, .84f), .8f, false); int n = Mathf.Max(2, Mathf.RoundToInt(w / .75f)); for (int i = 0; i < n; i++) Yerlestir((i - (n - 1) * .5f) * w / n, .7f, .3f, 0, () => { Matrix4x4 k = inn.M; inn.Set(k * Matrix4x4.Rotate(Quaternion.Euler(13, 0, 0))); Tex(inn, i % 2 == 0 ? NHMat.IcKadife : NHMat.IcJakar, V(0, 0, 0), V(w / n - .05f, .46f, .15f), .7f, false); inn.Set(k); });
                col.Box(inn.M, V(0, .3f, 0), V(w, .6f, .9f)); for (int i = 0; i < kisi; i++) OturanEkle((i - (kisi - 1) * .5f) * w / (kisi + .4f), .03f, -.12f, 180 + r.Range(-12f, 12f));
            });
        }
        /// <summary>Dövme bakır tepsili alçak sehpa.</summary>
        private void Siniler(float x, float y, float z)
        {
            for (int k = 0; k < 6; k++) { float a = k * Mathf.PI / 3; inn.Beam(NHMat.Paint, V(x + Mathf.Cos(a) * .3f, y, z + Mathf.Sin(a) * .3f), V(x + Mathf.Cos(a) * .24f, y + .4f, z + Mathf.Sin(a) * .24f), .04f, NHCol.WoodDark); } inn.Lathe(NHMat.PaintChrome, V(x, y + .4f, z), new[] { new Vector2(.02f, 0), new Vector2(.42f, .005f), new Vector2(.46f, .035f), new Vector2(.44f, .035f), new Vector2(.41f, .015f), new Vector2(.001f, .013f) }, 36, NHCol.Orange); col.Box(inn.M, V(x, y + .22f, z), V(.7f, .44f, .7f));
            for (int k = 0; k < 3; k++) Fincan(x + Mathf.Cos(k * 2.1f) * .24f, y + .416f, z + Mathf.Sin(k * 2.1f) * .24f); inn.Lathe(NHMat.PaintChrome, V(x, y + .415f, z), new[] { new Vector2(.06f, 0), new Vector2(.075f, .05f), new Vector2(.045f, .11f), new Vector2(.055f, .14f), new Vector2(.047f, .14f) }, 20, NHCol.Amber); inn.Beam(NHMat.Paint, V(x + .05f, y + .53f, z), V(x + .22f, y + .57f, z), .014f, NHCol.WoodDark);
        }
        private void Nargile(float x, float y, float z) { inn.Lathe(NHMat.Paint, V(x, y, z), new[] { new Vector2(.09f, 0), new Vector2(.13f, .06f), new Vector2(.12f, .14f), new Vector2(.045f, .24f), new Vector2(.035f, .3f) }, 22, NHCol.Teal); inn.Cylinder(NHMat.Neon, V(x, y + .05f, z), .131f, .131f, .012f, 22, NHCol.Cyan); inn.Lathe(NHMat.PaintChrome, V(x, y + .3f, z), new[] { new Vector2(.03f, 0), new Vector2(.045f, .04f), new Vector2(.018f, .1f), new Vector2(.03f, .17f), new Vector2(.016f, .24f), new Vector2(.02f, .38f), new Vector2(.09f, .4f), new Vector2(.02f, .41f), new Vector2(.035f, .47f) }, 18, NHCol.Amber); List<Vector3> h = new List<Vector3>(); for (int i = 0; i < 22; i++) { float a = i * .42f, q = .16f + i * .008f; h.Add(V(x + Mathf.Cos(a) * q, y + Mathf.Max(.03f, .36f - i * .045f), z + Mathf.Sin(a) * q)); } Yol(inn, NHMat.PaintMatte, h, .022f, NHCol.Brick); }

        // ------------------------------------------------------------ MEKÂN
        private void Kahve()
        {
            float z = Shop(20, 15, NHCol.WoodDark, NHCol.Cream, NHMat.FacadeApt, 3, NHCol.Amber); const float X = 9.7f, H = FH - .08f; float on = -z;
            // Kabuk: taş zemin, siyah ahşap etek, sıva, ahşap kirişli tavan
            Tex(inn, NHMat.IcKafeTas, V(0, .03f, .05f), V(X * 2, .03f, z * 2 - .5f), 3.4f, false); Tex(inn, NHMat.IcSiva, V(0, H, 0), V(X * 2, .03f, z * 2 - .4f), 2.4f, false); for (int i = 0; i < 7; i++) Tex(inn, NHMat.IcEskiMese, V(0, H - .1f, on + 1.6f + i * 2), V(X * 2, .17f, .16f), 1.4f, false);
            foreach (int s in new[] { -1, 1 }) { Tex(inn, NHMat.IcSiva, V(s * (X + .04f), 2.5f, 0), V(.05f, 3.3f, z * 2 - .4f), 2.2f, false); Tex(inn, NHMat.IcKaraAhsap, V(s * X, .56f, 0), V(.07f, 1.1f, z * 2 - .4f), 1.1f, false); I(NHMat.PaintMatte, V(s * (X - .03f), 1.13f, 0), V(.09f, .05f, z * 2 - .4f), NHCol.Black); for (float q = on + .8f; q < z - .4f; q += .42f) I(NHMat.PaintMatte, V(s * (X - .037f), .56f, q), V(.006f, 1.06f, .012f), NHCol.Black); I(NHMat.Neon, V(s * (X - .05f), 1.17f, 0), V(.02f, .018f, z * 2 - .6f), NHCol.Amber); }
            Tex(inn, NHMat.IcCini, V(0, 2.1f, z - .33f), V(X * 2, H, .05f), 1.5f, false);
            // Tezgâh: çıtalı eski meşe, mermer üst, kum ocağı ve cezveler
            float tz = z - 2.6f; Tex(inn, NHMat.IcEskiMese, V(3.6f, .52f, tz), V(9.4f, 1.04f, .7f), 1.2f); for (float q = -1; q < 8.3f; q += .16f) I(NHMat.Paint, V(q, .56f, tz - .36f), V(.07f, .92f, .03f), NHCol.WoodDark); Tex(inn, NHMat.IcMermerKrem, V(3.6f, 1.065f, tz), V(9.6f, .05f, .84f), 1.6f, false); I(NHMat.Neon, V(3.6f, .06f, tz - .37f), V(9.4f, .03f, .02f), NHCol.Amber);
            I(NHMat.PaintChrome, V(1.1f, 1.14f, tz), V(1.3f, .11f, .62f), NHCol.Orange, true); I(NHMat.PaintMatte, V(1.1f, 1.198f, tz), V(1.2f, .012f, .52f), NHCol.Sand); for (int k = 0; k < 6; k++) { float cx = .65f + k % 3 * .44f, cz = tz - .13f + k / 3 * .27f; inn.Lathe(NHMat.PaintChrome, V(cx, 1.19f, cz), new[] { new Vector2(.05f, 0), new Vector2(.06f, .035f), new Vector2(.036f, .085f), new Vector2(.046f, .11f), new Vector2(.038f, .11f) }, 18, NHCol.Orange); inn.Cylinder(NHMat.PaintMatte, V(cx, 1.275f, cz), .035f, .035f, .012f, 14, NHCol.WoodDark); inn.Beam(NHMat.Paint, V(cx + .04f, 1.285f, cz), V(cx + .2f, 1.32f, cz - .05f), .013f, NHCol.WoodDark); }
            Mob("pasta_dolap", 3.6f, 1.09f, tz, 180, 1.15f, false); Mob("espresso", 6.2f, 1.09f, tz + .05f, 180, 1, false); Mob("cashregister_01", 7.7f, 1.09f, tz, 180, 1, false); for (int k = 0; k < 9; k++) Fincan(4.95f + k % 3 * .14f, 1.09f, tz - .2f + k / 3 * .14f); inn.Lathe(NHMat.PaintChrome, V(-.4f, 1.09f, tz), new[] { new Vector2(.12f, 0), new Vector2(.1f, .05f), new Vector2(.17f, .14f), new Vector2(.19f, .32f), new Vector2(.13f, .46f), new Vector2(.05f, .5f), new Vector2(.07f, .54f), new Vector2(.03f, .6f), new Vector2(.001f, .63f) }, 26, NHCol.Amber); inn.Beam(NHMat.PaintChrome, V(-.4f, 1.24f, tz - .16f), V(-.4f, 1.22f, tz - .27f), .025f, NHCol.Amber);   // semaver
            // Arka raflar: kavanozlar, bakır cezveler, fincanlar
            foreach (float y in new[] { 1.5f, 2.05f, 2.6f }) { Tex(inn, NHMat.IcEskiMese, V(3.6f, y, z - .52f), V(8.8f, .045f, .34f), 1.2f, false); I(NHMat.Neon, V(3.6f, y - .03f, z - .68f), V(8.7f, .012f, .012f), NHCol.WarmWhite); for (int k = 0; k < 24; k++) { float q = -.6f + k * .365f; int t = (k * 7 + (int)(y * 10)) % 5; if (t < 2) { inn.Lathe(NHMat.Paint, V(q, y + .022f, z - .52f), new[] { new Vector2(.065f, 0), new Vector2(.075f, .02f), new Vector2(.075f, .2f), new Vector2(.05f, .24f) }, 16, t == 0 ? NHCol.WoodDark : NHCol.Rust); inn.Cylinder(NHMat.PaintChrome, V(q, y + .26f, z - .52f), .055f, .055f, .03f, 16, NHCol.Amber); I(NHMat.PaintMatte, V(q, y + .12f, z - .597f), V(.08f, .07f, .004f), NHCol.Cream); } else if (t == 2) { inn.Lathe(NHMat.PaintChrome, V(q, y + .022f, z - .52f), new[] { new Vector2(.07f, 0), new Vector2(.08f, .05f), new Vector2(.05f, .13f), new Vector2(.062f, .16f) }, 18, NHCol.Orange); inn.Beam(NHMat.Paint, V(q + .06f, y + .17f, z - .52f), V(q + .22f, y + .2f, z - .54f), .014f, NHCol.WoodDark); } else for (int j = 0; j < 3; j++) Fincan(q - .06f + j % 2 * .13f, y + .023f + j / 2 * .0f, z - .57f + j / 2 * .12f); } }
            Who(V(1.1f, 0, tz + .85f), 180, 21, 13); Who(V(6.9f, 0, tz + .8f), 180, 4, 11); Do(V(4, 0, tz - 1.3f), "[E] Kahve söyle", "menu", "kahve");
            // Sol arka: sedir köşesi
            Tex(inn, NHMat.IcHaliBej, V(-6.4f, .05f, z - 3), V(5.6f, .02f, 4.4f), 2, false); Sedir(-6.2f, 0, z - .95f, 5.4f, 0, 3); Sedir(X * -1 + .6f, 0, z - 3.7f, 3.2f, -90, 1); Siniler(-6.9f, .05f, z - 2.5f); Siniler(-4.9f, .05f, z - 2.4f); Nargile(-5.9f, .06f, z - 2.9f); YaprakTablo(-7.4f, 2.35f, z - .39f, 0, 1.25f, 1.25f, false); YaprakTablo(-4.9f, 2.35f, z - .39f, 0, 1.5f, .95f, true); Mob("lantern_chandelier_01", -6.4f, H - 1.15f, z - 3, 0, 1, false);
            // Orta ve ön: mermer masalar, taba koltuklu cam kenarı
            MermerMasa(-6.9f, 0, on + 2.1f, .8f, 3, NHCol.WoodDark, true); MermerMasa(-3.4f, 0, on + 4.6f, .8f, 2, NHCol.DarkGrey); MermerMasa(-7.3f, 0, on + 5.6f, .7f, 1, NHCol.DarkGrey); MermerMasa(4, 0, on + 2.2f, .8f, 2, NHCol.WoodDark, true); MermerMasa(7.6f, 0, on + 2.3f, .7f, 2, NHCol.DarkGrey); MermerMasa(3.6f, 0, on + 5.5f, .8f, 1, NHCol.DarkGrey); MermerMasa(6.8f, 0, on + 5.9f, .8f, 3, NHCol.DarkGrey, false, NHMat.IcEskiMese);
            // Salonun ortası: halılı taba koltuk köşesi, uzun ortak masa, duvar dibi ikilileri, sarkan lambalar
            Tex(inn, NHMat.IcHaliBej, V(-3.1f, .052f, .15f), V(3.4f, .02f, 3), 2, false); TabaKoltuk(-4.3f, .05f, .9f, 115, true); TabaKoltuk(-4.3f, .05f, -.6f, 65); TabaKoltuk(-1.9f, .05f, .9f, -115); TabaKoltuk(-1.9f, .05f, -.6f, -65, true); Siniler(-3.1f, .06f, .15f);
            Tex(inn, NHMat.IcEskiMese, V(4.4f, .74f, .7f), V(3.6f, .06f, .95f), 1.2f); foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) inn.Beam(NHMat.PaintMatte, V(4.4f + s * 1.6f, .04f, .7f + q * .36f), V(4.4f + s * 1.45f, .72f, .7f + q * .3f), .05f, NHCol.Black); for (int i = 0; i < 4; i++) foreach (int s in new[] { -1, 1 }) CitaSandalye(3.1f + i * .87f, 0, .7f + s * .82f, s < 0 ? 0 : 180, i % 2 == 0 ? NHCol.DarkGrey : NHCol.WoodDark, (i + (s + 1) / 2) % 3 != 1); for (int i = 0; i < 5; i++) Fincan(3 + i * .7f, .775f, .7f + (i % 2 - .5f) * .5f); Vazo(4.4f, .775f, .7f);
            MermerMasa(8.4f, 0, -.9f, .7f, 1, NHCol.DarkGrey); MermerMasa(-8.4f, 0, -.2f, .7f, 2, NHCol.WoodDark); MermerMasa(1.5f, 0, on + 3.9f, .7f, 2, NHCol.DarkGrey, false, NHMat.IcEskiMese);
            foreach (float q in new[] { 3.2f, 4.4f, 5.6f }) { inn.Beam(NHMat.PaintMatte, V(q, H, .7f), V(q, 2.35f, .7f), .012f, NHCol.Black); inn.Lathe(NHMat.PaintChrome, V(q, 2.05f, .7f), new[] { new Vector2(.2f, 0), new Vector2(.19f, .05f), new Vector2(.1f, .2f), new Vector2(.03f, .3f) }, 22, NHCol.Orange); inn.Ellipsoid(NHMat.Lamp, V(q, 2.08f, .7f), V(.055f, .055f, .055f), 12, 8, NHCol.WarmWhite); }
            YaprakTablo(-X + .06f, 2.3f, -.2f, -90, 1.1f, 1.5f, false); YaprakTablo(X - .06f, 2.3f, -1.6f, 90, 1.5f, 1, true); Mob("potted_plant_02", -X + .6f, .04f, 1.6f, 40);
            // Sağ duvar: konsol, ayna, tablo; giriş yanı servis dolabı ve uyarılar
            OvalKonsol(X - .4f, 0, 1.6f, 90); DalgaAyna(X - .06f, 2.25f, 1.6f, 90); ServisDolabi(-X + .45f, 0, on + 3.9f, -90); YanginTupu(X - .13f, .5f, 3.1f, 90); DuvarLevha(2, X - .06f, 1.75f, 3.1f, 90, .34f, .34f, NHCol.White); DuvarLevha(4, X - .06f, 1.75f, 4.1f, 90, .5f, .5f, NHCol.Sand); foreach (float q in new[] { -.4f, 3.7f }) Priz(X - .05f, .38f, q, 90); foreach (float q in new[] { on + 2.6f, on + 5.6f }) Priz(-X + .05f, .38f, q, -90); KafeCikis(1.4f, H - .45f, on + 1.1f, 180); KayganLevha(-1.6f, .05f, on + 2.3f, 25); Kamera(X - .16f, H - .35f, z - 1.2f, 90); Kamera(-X + .16f, H - .35f, on + .8f, -90); foreach (float q in new[] { on + 1.6f, 2.4f }) { Hoparlor(X - .2f, H - .5f, q, 90); Hoparlor(-X + .2f, H - .5f, q, -90); } CicekliVazo(X - .4f, .815f, 1.05f); SirtCantasi(-6.15f, .05f, on + 2.9f, 200, NHCol.DarkGrey); SirtCantasi(4.75f, .05f, on + 2.9f, 160, NHCol.Navy); ElCantasi(-2.7f, .05f, on + 5.2f, 30, NHMat.IcTabaDeri); ElCantasi(8.2f, .05f, on + 3, 200, NHMat.IcKadife); Mob("wetfloorsign_01", -1.9f, .04f, on + 6.6f, 25); Mob("korean_fire_extinguisher_01", X - .3f, .04f, on + 1, 0); CikisIsigi(0, 3.35f, on + .45f, 180); Mob("security_camera_02", -X + .25f, 3.4f, z - .6f, 135, 1, false); Mob("pachira_aquatica_01", -X + .7f, .04f, on + 1, 0); Mob("potted_plant_02", X - .6f, .04f, z - 4.2f, 0);
            foreach (float q in new[] { on + 2.2f, on + 5.4f }) { RaySpot(-5, H - .22f, q, 6, 4); RaySpot(5, H - .22f, q, 6, 4); } RaySpot(3.6f, H - .22f, tz - .6f, 8, 5); Yansi(0, 1.9f, 0, X * 2, FH, z * 2); Light(V(3.6f, 2.8f, tz - 1), new Color(1, .76f, .48f), 9, 5); Light(V(-6.4f, 2.6f, z - 3), new Color(1, .66f, .36f), 8, 5);
            // Bahçe: çit saksıları, asma ışıklar, şemsiyeli masalar
            float b0 = -z - 6.2f, b1 = -z - 2.1f; foreach (int s in new[] { -1, 1 }) { CitSaksi(s * 9.4f, (b0 + b1) * .5f, 4.4f, 90); CitSaksi(s * 5.9f, b0 - .3f, 6.6f, 0); foreach (float q in new[] { b0, b1 }) { ext.Box(NHMat.Paint, V(s * 9.4f, 1.7f, q), V(.08f, 3.4f, .08f), NHCol.Black); } MermerMasa(s * 7.6f, .02f, -z - 3.7f, .8f, s < 0 ? 3 : 2, NHCol.DarkGrey); MermerMasa(s * 4.6f, .02f, -z - 4.6f, .8f, s < 0 ? 1 : 3, NHCol.DarkGrey); Parasol(s * 6.1f, .02f, -z - 4.2f, NHCol.Cream); }
            for (int k = 0; k < 4; k++) { float q = Mathf.Lerp(b0, b1, k / 3f); Vector3 on2 = V(-9.4f, 3.3f, q); for (int i = 1; i <= 16; i++) { float u = i / 16f; Vector3 p = V(-9.4f + 18.8f * u, 3.3f - Mathf.Sin(u * Mathf.PI) * .35f, q); inn.Beam(NHMat.PaintMatte, on2, p, .012f, NHCol.Black); if (i < 16) inn.Ellipsoid(NHMat.Lamp, p + V(0, -.05f, 0), V(.03f, .042f, .03f), 8, 6, k % 2 == 0 ? NHCol.WarmWhite : NHCol.Amber); on2 = p; } }
            Do(V(-2.4f, 0, -z - 3.4f), "[E] Bahçede kahve söyle", "menu", "kahve", 2);
        }
        /// <summary>Alçak siyah saksı içinde sık yapraklı çit.</summary>
        private void CitSaksi(float x, float z, float w, float yaw)
        {
            Yerlestir(x, 0, z, yaw, () => { Tex(inn, NHMat.IcKaraAhsap, V(0, .24f, 0), V(w, .48f, .36f), 1, false); I(NHMat.Neon, V(0, .06f, 0), V(w + .01f, .015f, .37f), NHCol.Amber); col.Box(inn.M, V(0, .5f, 0), V(w, 1, .36f)); int n = Mathf.RoundToInt(w * 95); for (int i = 0; i < n; i++) { Vector3 p = V(r.Range(-w * .49f, w * .49f), r.Range(.46f, .98f), r.Range(-.17f, .17f)); Quaternion q = Quaternion.Euler(r.Range(-60, 60), r.Range(0, 360), r.Range(-50, 50)); Vector3 a = q * V(.045f, 0, 0), b = q * V(0, 0, .075f); NHCol c = (NHCol)((int)NHCol.Leaf1 + r.Int(0, 3)); inn.Quad(NHMat.PaintMatte, p - b, p - a, p + b, p + a, c); inn.Quad(NHMat.PaintMatte, p + a, p + b, p - a, p - b, c); } });
        }
    }
}
