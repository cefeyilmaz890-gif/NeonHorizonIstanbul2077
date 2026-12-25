using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kapıdan girilen ayrı iç mekânlar (camiler, Kemal Usta, Cafer Erol, TESAK, Haldun Taner). Oda, 450 m yukarıda kurulur, çıkınca silinir. Odaların kendisi NHOdaYer.cs'de.</summary>
    public partial class NHOda : MonoBehaviour
    {
        public enum Tur { Cami, Waffle, Seker, Kutuphane, Tiyatro, Plak, Dukkan, Kule, Kilise, KizKulesi, Sirket, Depo, Metro, Ev, Klinik }
        public class Kapi { public Tur tur; public string ad; public Vector2 p; public float yaw, olcek = 1; public char esya; public int no; }
        private struct Nokta { public Vector3 p; public float r; public string yazi; public System.Action is_; }
        private class Kisi { public NHHumanoid h; public float faz; public int poz; }

        private static NHOda me; public static bool Icerde => me != null && me.oda != null; private Kapi simdi; /// <summary>İçinde bulunulan oda; dışarıdaysa null.</summary>
        public static Kapi Simdi => Icerde ? me.simdi : null; private static List<Kapi> kapilar;
        private NHPlayer pl; private GameObject oda; private Vector3 kok, cikis; private float cikisYaw; private Kapi yakin; private int secili = -1;
        private readonly List<Nokta> noktalar = new List<Nokta>(); private readonly List<Kisi> kisiler = new List<Kisi>(); private readonly List<NHMob> mobs = new List<NHMob>(); private readonly List<(Vector3 p, Quaternion q, Vector3 b)> yansi = new List<(Vector3, Quaternion, Vector3)>();
        private NHMeshBuilder b; private NHCollision c; private float O = 1; private Vector3 giris; private System.Action<float> canli;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { me = null; kapilar = null; }
        public static NHOda Kur(Transform k, NHPlayer p) { me = new GameObject("Odalar").AddComponent<NHOda>(); me.transform.SetParent(k, false); me.pl = p; Kapilar(); NHYapi.Heykel(me.transform); return me; }
        private void OnDestroy() { if (me == this) me = null; }

        /// <summary>Kapıların yeri: haritadaki gerçek dükkânlar ve elle kurulan yapılar. yaw: dışarı bakan yön.</summary>
        public static List<Kapi> Kapilar()
        {
            if (kapilar != null) return kapilar; kapilar = new List<Kapi>(); CultureInfo tr = new CultureInfo("tr-TR");
            foreach (NHWorld.Poi p in NHWorld.Pois) { string s = (p.name ?? "").ToLower(tr); if (p.w <= 0) continue; if (s.Contains("kemal usta")) kapilar.Add(new Kapi { tur = Tur.Waffle, ad = "Kemal Usta Waffles", p = p.s, yaw = p.yaw + 180 }); else if (p.name == NHDefne.Dukkan) kapilar.Add(new Kapi { tur = Tur.Plak, ad = p.name, p = p.s, yaw = p.yaw + 180 }); else if (s.Contains("cafer erol")) kapilar.Add(new Kapi { tur = Tur.Seker, ad = "Şekerci Cafer Erol", p = p.s, yaw = p.yaw + 180 }); }
            foreach (string s in new[] { "CAMI_USKUDAR", "CAMI_KADIKOY", "CAMI_UMRANIYE" }) { NHWorld.Reserve r = NHWorld.GetReserve(s); Matrix4x4 m = Matrix4x4.TRS(new Vector3(r.c.x, 0, r.c.y), Quaternion.Euler(0, 151, 0), new Vector3(.92f, 1, .92f)); Vector3 q = m.MultiplyPoint3x4(new Vector3(0, 0, -9.6f)); kapilar.Add(new Kapi { tur = Tur.Cami, ad = s.EndsWith("KADIKOY") ? "Kadıköy Camii" : s.EndsWith("UMRANIYE") ? "Ümraniye Camii" : "Üsküdar Camii", p = new Vector2(q.x, q.z), yaw = 151 + 180 }); }
            NHWorld.Reserve cc = NHWorld.GetReserve("CAMLICA_CAMII"); Vector3 cq = Quaternion.Euler(0, cc.yaw, 0) * new Vector3(0, 0, NHCamlica.KapiZ); kapilar.Add(new Kapi { tur = Tur.Cami, ad = "Çamlıca Camii", p = cc.c + new Vector2(cq.x, cq.z), yaw = cc.yaw + 180, olcek = 1.7f });
            { NHWorld.Reserve kr = NHWorld.GetReserve("CAMLICA_KULESI"); if (kr.name != null) { Vector3 kq = Quaternion.Euler(0, kr.yaw, 0) * new Vector3(0, 0, -19.4f); kapilar.Add(new Kapi { tur = Tur.Kule, ad = "Çamlıca Kulesi", p = kr.c + new Vector2(kq.x, kq.z), yaw = kr.yaw + 180 }); } }
            kapilar.AddRange(NHPetrol.Kapilar()); kapilar.AddRange(NHKilise.Kapilar()); kapilar.AddRange(NHSirket.Kapilar()); kapilar.AddRange(NHDepo.Kapilar()); kapilar.AddRange(NHMetro.Kapilar()); kapilar.Add(new Kapi { tur = Tur.KizKulesi, ad = "Kız Kulesi balkonu", p = NHKizKulesi.Giris(NHWorld.ToWorld(NHMapData.LM_KIZ_KULESI)), yaw = 180 });
            foreach (NHYapi.Kapi k in NHYapi.Kapilar()) kapilar.Add(new Kapi { tur = k.tiyatro ? Tur.Tiyatro : Tur.Kutuphane, ad = k.ad, p = k.p, yaw = k.yaw });
            return kapilar;
        }

        public static bool Yakin(Vector3 p, out string s)
        {
            s = ""; if (me == null) return false; me.yakin = null; me.secili = -1;
            if (Icerde)
            {
                Vector3 q = p - me.kok; if ((new Vector2(q.x - me.giris.x, q.z - me.giris.z)).magnitude < 1.5f) { me.secili = -2; s = "[E] Dışarı çık"; return true; } float en = 99; for (int i = 0; i < me.noktalar.Count; i++) { Nokta n = me.noktalar[i]; float d = (n.p - q).magnitude; if (d < n.r && d < en) { en = d; me.secili = i; s = n.yazi; } } return true;
            }
            if (p.y > 400) return false; Vector2 w = new Vector2(p.x, p.z); foreach (Kapi k in kapilar) { float r = k.tur == Tur.Cami ? 5f * k.olcek : 3.4f; if ((k.p - w).sqrMagnitude < r * r) { me.yakin = k; s = "[E] " + k.ad + ": içeri gir"; return true; } } if ((p - NHYapi.TombiliP).sqrMagnitude < 5) { me.secili = -3; s = "[E] Tombili'yi sev"; return true; } return false;
        }
        public static void Kullan() { if (me == null) return; if (me.yakin != null) me.Gir(me.yakin); else if (me.secili == -2) me.Cik(true); else if (me.secili == -3) NHHud.Toast("Tombili: Ziverbey'in en rahat kedisi. Bir an sen de onun gibi yaslanıp dünyayı boş vermek istedin."); else if (me.secili >= 0) me.noktalar[me.secili].is_(); }
        /// <summary>Test ve hızlı seyahat için: ada göre gir.</summary>
        public static bool Git(string ad) { foreach (Kapi k in Kapilar()) if (k.ad == ad) { me.Gir(k); return true; } return false; }
        public static Vector3 Kok => me == null ? Vector3.zero : me.kok;

        /// <summary>Ölçüm için: şirket ya da depo katına doğrudan.</summary>
        public static bool GitKat(Tur t, int no, char kat) { Kapi k = Kapilar().Find(q => q.tur == t && q.no == no); if (k == null || me == null) return false; me.Gir(new Kapi { tur = t, no = no, esya = kat, ad = k.ad, p = k.p, yaw = k.yaw }); return true; }
        private void Gir(Kapi k)
        {
            Cik(false); simdi = k; Vector3 d = Quaternion.Euler(0, k.yaw, 0) * Vector3.forward; cikis = new Vector3(k.p.x, 0, k.p.y) + d * (k.tur == Tur.Cami ? 2.5f : 1.6f); cikis.y = Zemin(cikis); if (Physics.Raycast(cikis + Vector3.up * 6, Vector3.down, out RaycastHit h, 9, ~(1 << 2), QueryTriggerInteraction.Ignore)) cikis.y = Mathf.Max(cikis.y, h.point.y); cikis.y += .1f; cikisYaw = k.yaw; if (k.tur == Tur.Ev) cikis = evDonus + Vector3.up * .05f; if (k.tur == Tur.Klinik) cikis = klDonus + Vector3.up * .05f;
            kok = new Vector3(k.p.x, 450, k.p.y); if (k.tur == Tur.Kule) { NHWorld.Reserve kr = NHWorld.GetReserve("CAMLICA_KULESI"); kok = new Vector3(kr.c.x, NHWorld.HeightAt(kr.c.x, kr.c.y) + KuleKat, kr.c.y); } if (k.tur == Tur.KizKulesi) kok = NHKizKulesi.Balkon(NHWorld.ToWorld(NHMapData.LM_KIZ_KULESI)); b = new NHMeshBuilder(); c = new NHCollision(); O = k.olcek; canli = null; oda = new GameObject("Oda_" + k.ad); oda.transform.SetParent(transform, false); oda.transform.position = kok;
            switch (k.tur) { case Tur.Cami: Cami(); break; case Tur.Waffle: Waffle(); break; case Tur.Seker: Seker(); break; case Tur.Kutuphane: Kutuphane(); break; case Tur.Plak: Plak(); break; case Tur.Dukkan: Dukkan(k); break; case Tur.Kule: Kule(k); break; case Tur.Kilise: Kilise(k); break; case Tur.KizKulesi: KizBalkon(); break; case Tur.Sirket: Sirket(k); break; case Tur.Depo: Depo(k); break; case Tur.Ev: Ev(k); break; case Tur.Klinik: Klinik(k); break; case Tur.Metro: Metro(k); break; default: Tiyatro(); break; }
            GameObject g = b.ToObject("Ic", oda.transform, false); g.transform.localPosition = Vector3.zero; c.AddTo(g); StartCoroutine(NHMob.Dose(new List<NHMob>(mobs), oda.transform, new List<(Vector3, Quaternion, Vector3)>(yansi), 12)); NHLife.OdaIc = k.tur != Tur.KizKulesi; NHSes.Cal("door_open", .6f);
            void S(string a, float x, float y, float z, float v, float r) => NHSes.Yer(a, kok + new Vector3(x, y, z), v, r, oda.transform); if (k.tur == Tur.Waffle) { S("fridge_hum", -3, 1, 3, .22f, 9); S("coffee_maker", 2, 1.2f, 3, .3f, 8); S("range_hood", 0, 2.4f, 3, .16f, 10); } else if (k.tur == Tur.Seker) S("fridge_hum", 0, 1, 3, .16f, 9); else if (k.tur == Tur.Plak) { S("record_crackle", -2.2f, 1.1f, 2.6f, .5f, 9); S("coffee_maker", 3.4f, 1.2f, 3.4f, .2f, 6); NHDefne.Ice(kok + new Vector3(.4f, 0, 3.15f)); } else if (k.tur == Tur.Dukkan) { if ("MTDFRY".IndexOf(k.esya) >= 0) S("fridge_hum", 0, 1, 3, .16f, 10); if (k.esya == 'F') S("coffee_maker", 2, 1.2f, 3, .25f, 8); if (k.esya == 'Y' || k.esya == 'R') S("range_hood", -1.5f, 2.4f, 4, .15f, 10); } else if (k.tur == Tur.Kutuphane) S("clockwork", 3, 2, 6, .3f, 11);
            if (k.tur == Tur.Kule || k.tur == Tur.KizKulesi) pl.Warp(kok + giris + new Vector3(0, .1f, -1.8f), 180); else if (((k.tur == Tur.Sirket || k.tur == Tur.Depo) && k.esya != '0' || k.tur == Tur.Ev || k.tur == Tur.Metro && k.esya != 'p')) pl.Warp(kok + girisNokta, 0); else pl.Warp(kok + giris + new Vector3(0, .1f, 1.7f), 0); NHHud.Toast(k.ad);
        }
        private static float Zemin(Vector3 p) => NHWorld.SurfaceY(p.x, p.z);
        public static void CikDisari() { if (me != null && Icerde) me.Cik(true); }
        private void Cik(bool tasi) { DurbunKapat(); EtiketSil(); otelKule = -1; kanatlar.Clear(); NHDefne.Ice(null); if (oda != null) Destroy(oda); oda = null; b = null; c = null; canli = null; noktalar.Clear(); kisiler.Clear(); mobs.Clear(); yansi.Clear(); NHLife.OdaIc = false; if (tasi) { NHSes.Cal("door_close", .6f); pl.Warp(cikis, cikisYaw); pl.Sitting = false; NHDepo.Cikti(cikis, cikisYaw); } }

        private void Update()
        {
            if (oda == null) return; float t = Time.time; foreach (Kisi k in kisiler) if (k.h != null) k.h.Pose(k.poz, t + k.faz); canli?.Invoke(t); DurbunGuncelle();
            if ((pl.transform.position - kok).sqrMagnitude > 90 * 90 || pl.transform.position.y < kok.y - 6) Cik(pl.transform.position.y > 400);   // başka yere ışınlandı ya da düştü
        }

        // ------------------------------------------------------------ YAPI TAŞLARI (oda ekseninde; O ile ölçeklenir)
        private Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * O;
        /// <summary>Gerçek kaplamalı kutu.</summary>
        private void K(NHMat m, float x, float y, float z, float w, float h, float d, float t, bool carp = false) { b.TexBox(m, V(x, y, z), V(w, h, d), t, true); if (carp) c.Box(b.M, V(x, y, z), V(w, h, d)); }
        private void B(NHMat m, float x, float y, float z, float w, float h, float d, NHCol col, bool carp = false) { b.Box(m, V(x, y, z), V(w, h, d), col, true); if (carp) c.Box(b.M, V(x, y, z), V(w, h, d)); }
        private void Cita(float x, float y, float z, float w, float h, float d) => B(NHMat.PaintChrome, x, y, z, w, h, d, NHCol.Yellow);
        private void Sil(NHMat m, float x, float y, float z, float r0, float r1, float h, int seg, NHCol col) => b.Cylinder(m, V(x, y, z), r0 * O, r1 * O, h * O, seg, col);
        private void Mob(string ad, float x, float y, float z, float yaw = 0, float s = 1, bool carp = true) => mobs.Add(new NHMob { ad = ad, p = kok + V(x, y, z), yaw = yaw, s = s, carp = carp });
        private void Isik(float x, float y, float z, Color r, float menzil, float g) { Light l = new GameObject("Isik").AddComponent<Light>(); l.transform.SetParent(oda.transform, false); l.transform.localPosition = V(x, y, z); l.type = LightType.Point; l.color = r; l.range = menzil * O; l.intensity = g * O * O * .58f; l.shadows = LightShadows.None; }
        private NHHumanoid Kim(int variant, float x, float y, float z, float yaw, int poz) { NHHumanoid h = NHModels.MakeHuman(variant, oda.transform); h.transform.localPosition = V(x, y, z) + (poz == 1 ? Vector3.down * .46f : Vector3.zero); h.transform.localRotation = Quaternion.Euler(0, yaw, 0); h.gameObject.SetActive(true); kisiler.Add(new Kisi { h = h, faz = Random.value * 9, poz = poz }); return h; }
        private void Do(float x, float y, float z, float r, string yazi, System.Action a) => noktalar.Add(new Nokta { p = V(x, y, z), r = r * O, yazi = yazi, is_ = a });
        /// <summary>Tabela; yaw 180: girişten içeri bakana dönük yüz -Z'dir, yaw 0 da odur.</summary>
        private void Yazi(string t, float x, float y, float z, float w, float yaw = 0) { NHMat m = NHVenueBuild.TabelaUV(t, out Vector2 a, out Vector2 e); Matrix4x4 k = b.M; b.Set(V(x, y, z), yaw); float h = w / 8, g = w * .5f; b.Box(NHMat.Solid, Vector3.zero, new Vector3(w + .14f, h + .1f, .06f), NHCol.Black, true); b.Quad(m, new Vector3(-g, -h * .5f, -.04f), new Vector3(-g, h * .5f, -.04f), new Vector3(g, h * .5f, -.04f), new Vector3(g, -h * .5f, -.04f), a, e); b.Set(k); }
        /// <summary>İçi görünen kutu oda: zemin, tavan, dört duvar.</summary>
        private void Kutu(float w, float d, float h, NHMat zemin, float zt, NHMat duvar, float dt, NHMat tavan, float tt)
        {
            K(zemin, 0, -.1f, 0, w + 1, .2f, d + 1, zt, true); K(tavan, 0, h + .1f, 0, w + 1, .2f, d + 1, tt, true); foreach (int s in new[] { -1, 1 }) { K(duvar, s * (w * .5f + .15f), h * .5f, 0, .3f, h, d + .6f, dt, true); K(duvar, 0, h * .5f, s * (d * .5f + .15f), w + .6f, h, .3f, dt, true); } yansi.Add((kok + V(0, h * .45f, 0), Quaternion.identity, V(w, h, d)));
        }
        /// <summary>İki kanatlı ahşap kapı, giriş duvarında (z = -d/2).</summary>
        private void GirisKapisi(float z, float en, float boy, NHMat m) { giris = V(0, 0, z + .1f); K(m, 0, boy * .5f, z + .03f, en + .5f, boy + .25f, .1f, 1.5f); foreach (int s in new[] { -1, 1 }) { K(m, s * en * .25f, boy * .5f, z + .1f, en * .5f - .03f, boy, .08f, 1.2f); Cita(s * .12f, boy * .45f, z + .17f, .04f, .5f, .05f); } if (boy < 3) Yazi("ÇIKIŞ", 0, boy + .32f, z + .12f, 1.3f, 180); }
        private void Menu(string baslik, params (string n, long p, string soz)[] l) => pl.shop.Ac(baslik, l);
    }
}
