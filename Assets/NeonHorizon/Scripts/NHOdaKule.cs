using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace NeonHorizon
{
    /// <summary>Çamlıca Kulesi seyir katı: kulenin gerçek yüksekliğinde halka salon. Camların ardında gerçek şehir var; dürbünler çalışıyor.</summary>
    public partial class NHOda
    {
        public const float KuleKat = 145.5f; private Camera durbun; private float durYon, durEgim, durFov; private Vector3 durYer;
        private static List<(string ad, Vector3 p)> Manzara()
        {
            List<(string, Vector3)> l = new List<(string, Vector3)>(); void L(string ad, Vector2 p) => l.Add((ad, new Vector3(p.x, NHWorld.HeightAt(p.x, p.y) + 12, p.y))); L("Kız Kulesi", NHWorld.ToWorld(NHMapData.LM_KIZ_KULESI)); L("Kalamış Marina", NHWorld.ToWorld(NHMapData.LM_KALAMIS_MARINA)); L("Balıkçı barınağı", NHWorld.ToWorld(NHMapData.LM_BALIKCI)); NHWorld.Reserve c = NHWorld.GetReserve("CAMLICA_CAMII"); if (c.name != null) L("Çamlıca Camii", c.c);
            foreach (NHVenues.Venue v in NHVenues.All) if (v.name == "Optimum Outlet" || v.name == "City's İstanbul" || v.name == "Wyndham Grand Kalamış" || v.name == "Hilton Kozyatağı" || v.name == "BeforeLife") L(v.name, v.c); return l;
        }

        /// <summary>Halka dilimi: r0-r1 arası, kaplamalı. alt: yüzü aşağı.</summary>
        private void Halka(NHMat m, float r0, float r1, float y, float t, bool alt, NHCol? renk = null)
        {
            const int N = 72; int bol = renk.HasValue ? 1 : Mathf.Max(1, Mathf.CeilToInt((r1 - r0) / 3)); for (int k = 0; k < N; k++) for (int q = 0; q < bol; q++)
            {
                float a = k * Mathf.PI * 2 / N, e = (k + 1) * Mathf.PI * 2 / N, u = Mathf.Lerp(r0, r1, q / (float)bol), w = Mathf.Lerp(r0, r1, (q + 1f) / bol); Vector3 A = Yon(a, u, y), B1 = Yon(a, w, y), C = Yon(e, w, y), D = Yon(e, u, y); if (renk.HasValue) { if (alt) b.Quad(m, D, C, B1, A, renk.Value); else b.Quad(m, A, B1, C, D, renk.Value); continue; }
                NHMeshBuilder.Sub s = b.Get(m); Vector3 n = alt ? Vector3.down : Vector3.up; Color32 ak = new Color32(255, 255, 255, 255); int o = s.v.Count; foreach (Vector3 v in new[] { A, B1, C, D }) b.Vert(s, v, n, new Vector2(v.x, v.z) / t, Vector3.right, ak); if (alt) { s.i.Add(o); s.i.Add(o + 2); s.i.Add(o + 1); s.i.Add(o); s.i.Add(o + 3); s.i.Add(o + 2); } else { s.i.Add(o); s.i.Add(o + 1); s.i.Add(o + 2); s.i.Add(o); s.i.Add(o + 2); s.i.Add(o + 3); }
            }
        }
        private void Kule(Kapi k)
        {
            const float R = 16.4f, Rc = 4.4f, H = 4.1f; NHRng z = new NHRng(2077); void Eksen(float derece, float r) => b.Set(Yon(derece * Mathf.Deg2Rad, r, 0), derece);   // yerel +z dışarı
            Vector3 Y(float derece, float r, float y) => Yon(derece * Mathf.Deg2Rad, r, y);
            Halka(NHMat.IcKafeTas, Rc - .2f, 12.6f, 0, 2.4f, false); Halka(NHMat.IcParke, 12.6f, R, .02f, 1.6f, false); Halka(NHMat.Neon, 12.52f, 12.6f, .024f, 1, false, NHCol.Magenta); Halka(NHMat.IcSiva, Rc - .2f, R + .4f, H, 2.4f, true); Halka(NHMat.Neon, 7.2f, 7.34f, H - .02f, 1, true, NHCol.Cyan); Halka(NHMat.Neon, 11.9f, 12.04f, H - .02f, 1, true, NHCol.Magenta); c.Box(b.M, new Vector3(0, -.25f, 0), new Vector3(36, .5f, 36));
            // Cam cephe
            for (int i = 0; i < 36; i++)
            {
                float d = i * 10; Eksen(d, R); b.Box(NHMat.Paint, new Vector3(0, H * .5f, 0), new Vector3(.12f, H, .22f), NHCol.DarkGrey, true); b.Box(NHMat.Neon, new Vector3(0, H * .5f, -.115f), new Vector3(.018f, H - .8f, .01f), i % 6 == 0 ? NHCol.Magenta : NHCol.Violet, true); Eksen(d + 5, R * Mathf.Cos(5 * Mathf.Deg2Rad)); float w = 2 * R * Mathf.Sin(5 * Mathf.Deg2Rad);
                b.TexBox(NHMat.IcKaraAhsap, new Vector3(0, .24f, -.1f), new Vector3(w, .48f, .34f), 1.2f, true); b.Box(NHMat.PaintMatte, new Vector3(0, .5f, -.12f), new Vector3(w, .05f, .44f), NHCol.Black, true); b.Box(NHMat.Paint, new Vector3(0, H - .12f, 0), new Vector3(w, .24f, .24f), NHCol.DarkGrey, true); b.Beam(NHMat.PaintChrome, new Vector3(-w * .5f, 1.08f, -.62f), new Vector3(w * .5f, 1.08f, -.62f), .05f, NHCol.Chrome); b.Beam(NHMat.PaintChrome, new Vector3(-w * .5f, 0, -.62f), new Vector3(-w * .5f, 1.08f, -.62f), .035f, NHCol.Chrome);
                foreach (int s in new[] { -1, 1 }) { Vector3 p0 = new Vector3(-w * .5f * s, .5f, 0), p1 = new Vector3(-w * .5f * s, H - .2f, 0), p2 = new Vector3(w * .5f * s, H - .2f, 0), p3 = new Vector3(w * .5f * s, .5f, 0); b.Quad(NHMat.IcCam, p0, p1, p2, p3, Vector2.zero, Vector2.one); } c.Box(b.M, new Vector3(0, H * .5f, -.2f), new Vector3(w + .3f, H, .9f));
            }
            // Çekirdek: ahşap paneller, iki asansör, ekranlar
            for (int i = 0; i < 16; i++) { float d = i * 22.5f, w = 2 * Rc * Mathf.Tan(11.25f * Mathf.Deg2Rad); Eksen(d, Rc); b.TexBox(i % 4 == 0 ? NHMat.IcMermerSiyah : NHMat.IcEskiMese, new Vector3(0, H * .5f, -.1f), new Vector3(w, H, .2f), 1.6f, true); c.Box(b.M, new Vector3(0, H * .5f, -.4f), new Vector3(w, H, .8f)); b.Box(NHMat.Neon, new Vector3(-w * .5f, H * .5f, .02f), new Vector3(.03f, H, .03f), NHCol.Amber, true); }
            giris = Y(180, Rc + .25f, 0); Eksen(180, Rc); foreach (int s in new[] { -1, 1 }) b.Box(NHMat.PaintChrome, new Vector3(s * .42f, 1.15f, .03f), new Vector3(.82f, 2.3f, .05f), NHCol.Chrome, true); b.Box(NHMat.Neon, new Vector3(0, 2.4f, .05f), new Vector3(1.8f, .05f, .04f), NHCol.Cyan, true); b.Reset(); Etiket("ASANSÖR", giris.x, 2.62f, giris.z - .06f, .16f, 0, new Color(.6f, 1, 1));
            Vector3 q0 = Y(180, Rc + .3f, 0); Etiket("ÇAMLICA KULESİ SEYİR KATI  148 m", q0.x, 3.15f, q0.z - .05f, .2f, 0, new Color(1, .8f, .4f), 3.4f);
            // Dürbünler ve manzara levhaları: her levha gerçek yönüne bakar
            Vector3 gk = kok; List<(string ad, Vector3 p)> man = Manzara(); List<float> dolu = new List<float>();
            foreach ((string ad, Vector3 p) in man)
            {
                Vector3 v = p - gk; float d = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, km = new Vector2(v.x, v.z).magnitude / 1000; if (dolu.Exists(x => Mathf.Abs(Mathf.DeltaAngle(x, d)) < 14)) continue; dolu.Add(d); Eksen(d, R - 1.15f);
                b.Lathe(NHMat.Paint, Vector3.zero, new[] { new Vector2(.2f, 0), new Vector2(.19f, .03f), new Vector2(.05f, .06f), new Vector2(.045f, 1.12f) }, 18, NHCol.DarkGrey); b.Box(NHMat.Paint, new Vector3(0, 1.2f, 0), new Vector3(.26f, .13f, .3f), NHCol.Navy, true); foreach (int s in new[] { -1, 1 }) { b.Beam(NHMat.Paint, new Vector3(s * .07f, 1.25f, -.24f), new Vector3(s * .07f, 1.25f, .3f), .1f, NHCol.Navy); b.Beam(NHMat.PaintChrome, new Vector3(s * .07f, 1.25f, .3f), new Vector3(s * .07f, 1.25f, .33f), .115f, NHCol.Chrome); b.Beam(NHMat.PaintMatte, new Vector3(s * .035f, 1.25f, -.24f), new Vector3(s * .035f, 1.25f, -.29f), .045f, NHCol.Black); } b.Box(NHMat.Neon, new Vector3(0, 1.13f, -.16f), new Vector3(.12f, .02f, .01f), NHCol.Lime, true); c.Box(b.M, new Vector3(0, .7f, 0), new Vector3(.4f, 1.4f, .5f)); b.Reset();
                Vector3 le = Y(d + 3.6f, R - .72f, .74f); Etiket(ad + "\n" + km.ToString("0.0") + " km", le.x, .82f, le.z, .085f, d, new Color(.75f, 1, 1)); Vector3 dp = Y(d, R - 1.75f, .1f), goz = Y(d, R + .9f, 1.5f); string isim = ad; float yon = d, eg = Mathf.Atan2(-(v.y - 1.5f), new Vector2(v.x, v.z).magnitude) * Mathf.Rad2Deg; Do(dp.x, dp.y, dp.z, 1.1f, "[E] Dürbünle bak: " + ad + " (10 TL)", () => { if (durbun == null && NHSave.Pay(10)) DurbunAc(gk + goz, yon, eg); });
            }
            // Bar ve oturma: kuzeyde yay tezgâh
            for (int i = -5; i <= 5; i++) { Eksen(i * 7f, 8.2f); b.TexBox(NHMat.IcKaraAhsap, new Vector3(0, .52f, 0), new Vector3(1.06f, 1.04f, .55f), 1.1f, true); b.TexBox(NHMat.IcMermerBeyaz, new Vector3(0, 1.06f, .05f), new Vector3(1.1f, .05f, .75f), 1.4f, true); b.Box(NHMat.Neon, new Vector3(0, .08f, .285f), new Vector3(1.06f, .03f, .02f), NHCol.Cyan, true); c.Box(b.M, new Vector3(0, .55f, 0), new Vector3(1.1f, 1.1f, .7f)); if (i % 2 == 0 && Mathf.Abs(i) < 5) { Vector3 t = Y(i * 7f, 9.25f, 0); Mob("bar_chair_round_01", t.x, 0, t.z, i * 7f); } }
            b.Reset(); { Vector3 t = Y(-14, 8.2f, 1.09f); Mob("espresso", t.x, t.y, t.z, -14 + 180, 1, false); t = Y(14, 8.2f, 1.09f); Mob("cashregister_01", t.x, t.y, t.z, 14 + 180, 1, false); t = Y(0, 8.2f, 1.09f); Mob("pasta_dolap", t.x, t.y, t.z, 180, 1, false); t = Y(-4, 6.9f, 0); Kim(21, t.x, 0, t.z, -4, 4); t = Y(0, 9.1f, 0); Sat("SEYİR BAR", t.x, t.z, 1.5f, "[E] Barda bir şey iç", new[] { G("Türk kahvesi", 140, "148 metrede köpüğü bile hafif.", 6), G("Limonata", 160, "Buz gibi, manzara bedava.", 7), G("Kule kokteyli (alkolsüz)", 280, "Pembe, dumanlı ve pahalı.", 8), G("Tiramisu", 240, "Kaşık kaşık İstanbul.", 14) }); }
            foreach (float d in new[] { 52f, 78f, 104f, 256f, 282f, 308f }) { Vector3 t = Y(d, 13.2f, 0); Mob("round_wooden_table_01", t.x, .02f, t.z, d, .8f); foreach (int s in new[] { -1, 1 }) { Vector3 u = Y(d + s * 4.6f, 13.3f, 0); Mob("mid_century_lounge_chair", u.x, .02f, u.z, d - s * 90 + 180 * 0); } if (z.Chance(.6f)) { Vector3 u = Y(d + 4.6f, 13.3f, 0); Kim(z.Int(1, 17), u.x, .02f, u.z, d - 90, 1); } }
            foreach (float d in new[] { 130f, 230f, 160f, 200f, 28f, 332f }) { Vector3 t = Y(d, 5.4f, 0); Mob("pachira_aquatica_01", t.x, 0, t.z, d * 3); }
            for (int i = 0; i < 7; i++) { float d = 25 + i * 47 + z.Range(-8f, 8f); Vector3 t = Y(d, R - 1.5f, .02f); Kim(z.Int(1, 17), t.x, t.y, t.z, d, i % 3 == 0 ? 4 : 0); }
            for (int i = 0; i < 24; i++) { Vector3 t = Y(i * 15, 9.6f, H - .06f); b.Cylinder(NHMat.Lamp, t, .09f, .09f, .03f, 14, NHCol.WarmWhite); } for (int i = 0; i < 6; i++) { Vector3 t = Y(i * 60 + 30, 9.8f, H - .9f); Isik(t.x, t.y, t.z, i % 2 == 0 ? Sicak : new Color(.8f, .75f, 1), 9, 1.5f); }
        }

/// <summary>Kız Kulesi'nin seyir balkonu: taş ve korkuluk kulenin kendisinden gelir, burada kapı, dürbünler ve ziyaretçiler var.</summary>
        private void KizBalkon()
        {
            giris = V(0, 0, -3.75f); Vector3 gk = kok; foreach ((float x, float z, float yon, string ad) in new[] { (5.4f, -4.2f, 115f, "Üsküdar kıyısı"), (-5.4f, 4.2f, 300f, "Tarihî yarımada"), (4.2f, 5.4f, 20f, "Boğaz Köprüsü") })
            {
                b.Lathe(NHMat.Paint, V(x, 0, z), new[] { new Vector2(.2f, 0), new Vector2(.19f, .03f), new Vector2(.05f, .06f), new Vector2(.045f, 1.12f) }, 18, NHCol.DarkGrey); Quaternion q = Quaternion.Euler(0, yon, 0); b.Beam(NHMat.Paint, V(x, 1.25f, z) - q * V(0, 0, .25f), V(x, 1.25f, z) + q * V(0, 0, .3f), .16f, NHCol.Navy); b.Beam(NHMat.PaintChrome, V(x, 1.25f, z) + q * V(0, 0, .3f), V(x, 1.25f, z) + q * V(0, 0, .34f), .17f, NHCol.Chrome); b.Box(NHMat.Neon, V(x, 1.13f, z), V(.2f, .02f, .2f), NHCol.Cyan);
                float yy = yon; Vector3 goz = V(x, 1.6f, z) + q * V(0, 0, 1.5f); Do(x - Mathf.Sign(x) * .5f, .1f, z - Mathf.Sign(z) * .4f, 1.4f, "[E] Dürbünle bak: " + ad + " (10 TL)", () => { if (durbun == null && NHSave.Pay(10)) DurbunAc(gk + goz, yy, 2); });
            }
            Kim(12, -4.6f, 0, -5, 200, 0); Kim(3, 5.3f, 0, 1.2f, 90, 4); Isik(0, 2.6f, -4.6f, Sicak, 8, 1.4f);
            Do(-4.6f, 1, -4.6f, 1.7f, "[E] Efsaneyi sor", () => NHSocial.Sor("Kule bekçisi", "Bir kız varmış, yılandan korunsun diye buraya kapatmışlar. Yılan üzüm sepetinden çıkmış.", ("Doğru mu bu?", () => NHHud.Toast("Bekçi: Kimi inanır, kimi güler. Ama kimse sepete elini bakmadan sokmaz.")), ("Şimdi kim yaşıyor?", () => NHHud.Toast("Bekçi: Martılar, ben ve gece ikide çalan bir telefon.")), ("Eyvallah", null)));
        }
                private void DurbunAc(Vector3 p, float yon, float egim)
        {
            Camera a = Camera.main; if (a == null) return; durbun = new GameObject("Durbun").AddComponent<Camera>(); durbun.CopyFrom(a); durbun.depth = a.depth + 5; NHTekKamera.Devral(a, durbun); durbun.transform.SetParent(oda.transform, true); durYer = p; durYon = yon; durEgim = egim; durFov = 14; durbun.fieldOfView = durFov; durbun.transform.SetPositionAndRotation(p, Quaternion.Euler(egim, yon, 0)); pl.Frozen = true; durT = Time.unscaledTime + .3f; NHSes.Cal("door_open", .3f, 1.6f); NHHud.Toast("Fare: bak, tekerlek: yakınlaştır, E: bırak");
        }
        private float durT;
        private void DurbunGuncelle()
        {
            if (durbun == null) return; Vector2 m = NHInput.Look; durYon += m.x * durFov / 60; durEgim = Mathf.Clamp(durEgim - m.y * durFov / 60, -30, 60); durFov = Mathf.Clamp(durFov * (1 - Mathf.Clamp(NHInput.Scroll, -1, 1) * .15f), 3, 40); durbun.fieldOfView = Mathf.Lerp(durbun.fieldOfView, durFov, 1 - Mathf.Exp(-10 * Time.deltaTime)); durbun.transform.SetPositionAndRotation(durYer, Quaternion.Euler(durEgim, durYon, 0));
            if (Time.unscaledTime > durT && NHInput.Down(NHKey.E)) DurbunKapat();
        }
        private void DurbunKapat() { if (durbun == null) return; Destroy(durbun.gameObject); durbun = null; pl.Frozen = false; pl.Hush = Time.frameCount; }
    }

    /// <summary>İkinci kamera açıkken ana kamera durur: yoksa bütün şehir iki kez çizilir. İkinci kamera silinince ana kamera kendiliğinden açılır.</summary>
    public class NHTekKamera : MonoBehaviour
    {
        private Camera ana;
        public static void Devral(Camera a, Camera b)
        {
            UniversalAdditionalCameraData x = a.GetUniversalAdditionalCameraData(), y = b.GetUniversalAdditionalCameraData(); y.renderPostProcessing = x.renderPostProcessing; y.antialiasing = x.antialiasing; y.antialiasingQuality = x.antialiasingQuality; y.volumeLayerMask = x.volumeLayerMask; y.volumeTrigger = x.volumeTrigger; y.stopNaN = x.stopNaN;
            b.gameObject.AddComponent<NHTekKamera>().ana = a; a.enabled = false; b.enabled = true;
        }
        private void OnDestroy() { if (ana != null) ana.enabled = true; }
    }
}
