using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Şoförsüz taksi: haritada seçilen yere çağrılır, gerçek yoldan gelir, taksimetreyle götürür. Yolculuk F ile atlanabilir.</summary>
    public class NHTaksi : MonoBehaviour
    {
        private const float Acilis = 90, Km = 45; private static NHTaksi me;
        private NHPlayer pl; private NHTraffic tr; private NHHud hud; private NHAtmosphere atmo; private NHVehicle v; private NHSurucu s; private Vector2 hedef; private string ad; private int hal; private float bekle, yol, laf; private Vector3 son;   // hal: 0 yok, 1 geliyor, 2 bekliyor, 3 yolda, 4 gidiyor
        private static readonly string[] Laf = { "Taksi: Emniyet kemerinizi takınız. Ben takamıyorum, kolum yok.", "Taksi: Sohbet modu açık. Hava güzel, trafik değil.", "Taksi: Köprüden mi gidelim, köprüden mi?", "Taksi: Bozuk param yok. Zaten hiç param yok.", "Taksi: Önceki yolcu simit unuttu. Yemedim." };
        public static void Kur(Transform kok, NHPlayer p, NHTraffic t, NHHud h, NHAtmosphere a) { if (me != null) return; me = new GameObject("Taksi").AddComponent<NHTaksi>(); me.transform.SetParent(kok, false); me.pl = p; me.tr = t; me.hud = h; me.atmo = a; }
        private static Vector2 Duz(Vector3 p) => new Vector2(p.x, p.z);
        private static long Ucret(float m) => 5 * Mathf.RoundToInt((Acilis + Km * m / 1000f) / 5);

        public static void Cagir(Vector2 nereye, string yer)
        {
            if (me == null || me.hal == 3) return; NHPlayer pl = me.pl; Vector3 p = pl.WorldPos;
            if (NHPolis.Yildiz > 0) { NHHud.Toast("Taksi: Arananlara hizmet veremiyoruz, iyi kaçmalar"); return; } if (pl.Vehicle != null || pl.Ride != null) { NHHud.Toast("Taksi çağırmak için araçtan in"); return; } if (NHWorld.IsWater(nereye.x, nereye.y)) { NHHud.Toast("Taksi: Yüzme bilmiyorum"); return; }
            NHWorld.Edge e = NHWorld.Nearest(p.x, p.z, 90, 0x3F, out _, out float s0); if (e == null) { NHHud.Toast("Yakında taksinin girebileceği yol yok"); return; }
            float tah = Uzun(NHNav.Route(Duz(p), nereye)); if (tah < 150) { NHHud.Toast(tah <= 0 ? "Taksi: Oraya yol bulamadım" : "Taksi: Orası yürüme mesafesi, ayıp olmasın"); return; } if (NHSave.Money < Ucret(tah)) { NHHud.Toast("Paran yetmiyor: yaklaşık " + NHSave.TL(Ucret(tah)) + " tutar"); return; }
            // Taksi, oyuncuya gelen yolun 90 m gerisinde belirir; görünen yerde ışınlanmaz.
            NHWorld.Edge b = null; float bs = 0, en = 1e9f; Vector3 bak = pl.cam.transform.forward; for (int i = 0; i < 24; i++) { float a = i * 15 * Mathf.Deg2Rad; Vector2 d = new Vector2(Mathf.Sin(a), Mathf.Cos(a)), q = Duz(p) + d * 95; NHWorld.Edge k = NHWorld.Nearest(q.x, q.y, 40, 0x3F, out float u, out float ss); if (k == null || k.bridge) continue; float puan = u + (d.x * bak.x + d.y * bak.z) * 60; if (puan < en) { en = puan; b = k; bs = ss; } }
            if (b == null) { b = e; bs = s0; } me.Kaldir(); Vector3 g = b.At(bs, out Vector3 yon); float yaw = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg; Vector3 sag = new Vector3(yon.z, 0, -yon.x); me.v = NHVehicle.Create(NHVehicle.Kind.Car, 4, NHCol.Yellow, NHWorld.Ground(g.x + sag.x * b.w * .22f, g.z + sag.z * b.w * .22f, .3f), yaw, me.transform); me.v.Driven = true; me.s = new NHSurucu { v = me.v, hiz = 14, usul = true };
            Vector3 al = e.At(s0, out _); me.s.Rota(Duz(al)); me.hedef = nereye; me.ad = yer; me.hal = 1; me.bekle = 0; NHHud.Toast("Taksi yola çıktı: " + yer + ", yaklaşık " + NHSave.TL(Ucret(tah)));
        }
        private static float Uzun(System.Collections.Generic.List<Vector2> r) { float l = 0; for (int i = 1; i < r.Count; i++) l += (r[i] - r[i - 1]).magnitude; return l; }
        private void Kaldir() { if (v != null) Destroy(v.gameObject); v = null; s = null; hal = 0; }
        private void Birak() { hal = 4; bekle = 0; if (s != null) { s.dur = false; Vector3 p = v.transform.position, q = p + v.transform.forward * 260; s.Rota(Duz(q)); } }
        private void Ode() { long u = Ucret(yol); NHSave.Pay(System.Math.Min(u, NHSave.Money)); NHHud.Toast("Taksimetre: " + NHSave.TL(u) + ". Taksi: Beş yıldız verirseniz sevinirim"); }

        // ---- El etme ve durak
        private static NHTraffic.Car elde; private static float bakT; public static bool Durakta { get; private set; }
        /// <summary>Yakından boş taksi geçiyorsa ya da metro girişindeki taksi direğinin yanındaysan.</summary>
        public static bool ElEt(Vector3 p, out string yazi)
        {
            yazi = ""; if (me == null || me.hal != 0 || me.pl.Vehicle != null) return false; Durakta = DurakYakin(p); if (Durakta) { elde = null; yazi = "[E] Taksi durağı: taksi iste"; return true; } if (Time.time > bakT) { bakT = Time.time + .2f; elde = null; float en = 17 * 17; foreach (NHTraffic.Car c in me.tr.pool) { if (!c.active || c.bike || c.type != NHModels.Taxi) continue; float u = (c.t.position - p).sqrMagnitude; if (u < en) { en = u; elde = c; } } }
            if (elde == null || !elde.active) return false; yazi = "[E] Taksiye el et"; return true;
        }
        private static bool DurakYakin(Vector3 p) { foreach (NHMetro.Ist s in NHMetro.Hepsi) if ((s.p - Duz(p)).sqrMagnitude < 100) { Vector3 k = Quaternion.Euler(0, s.yaw, 0) * new Vector3(-NHMetro.HZ - 1.5f, 0, -NHMetro.HX - .3f); if ((Duz(p) - s.p - Duz(k)).sqrMagnitude < 2.2f) return true; } return false; }
        public static void ElEtKullan(NHShop shop)
        {
            NHTraffic.Car c = elde; List<(string, string, long, System.Action)> m = new List<(string, string, long, System.Action)>(); Vector3 p = me.pl.WorldPos; void Ekle(string ad, Vector2 q) { float d = (q - Duz(p)).magnitude; if (d < 200) return; m.Add((ad, (d * 1.25f / 1000).ToString("0.0") + " km, tutar taksimetreden, yaklaşık " + NHSave.TL(Ucret(d * 1.25f)), 0, () => { shop.Close(); Cagir(q, ad); if (me.v == null || me.hal != 1 || c == null || !c.active || (c.t.position - me.pl.WorldPos).sqrMagnitude > 1600) return; Vector3 y = c.t.position; Quaternion r = c.t.rotation; me.tr.Take(c); Destroy(me.v.gameObject); me.v = NHVehicle.Create(NHVehicle.Kind.Car, 4, NHCol.Yellow, y + Vector3.up * .1f, r.eulerAngles.y, me.transform); me.v.Driven = true; me.s = new NHSurucu { v = me.v, hiz = 9, usul = true }; NHWorld.Edge e = NHWorld.Nearest(me.pl.WorldPos.x, me.pl.WorldPos.z, 90, 0x3F, out _, out float s0); if (e != null) me.s.Rota(Duz(e.At(s0, out _))); NHHud.Toast("Taksi: Hoş geldin, " + ad + " diyorsun. Bin bakalım."); })); }
            NHMap hr = me.hud.map; if (hr != null && hr.HasTarget) Ekle("Haritadaki işaretim", hr.Target); foreach (NHMetro.Ist s in NHMetro.Hepsi) if (s.hat == 0 || s.sira % 2 == 0) Ekle(s.ad, s.p + Duz(Quaternion.Euler(0, s.yaw, 0) * new Vector3(0, 0, -7))); m.Sort((a, b) => a.Item1 == "Haritadaki işaretim" ? -1 : b.Item1 == "Haritadaki işaretim" ? 1 : 0); shop.Sec("TAKSİ: NEREYE?", m);
        }

        /// <summary>Taksi yanındaysa biniş yazısı; NHPlayer çağırır.</summary>
        public static bool Yaninda(Vector3 p, out string yazi) { yazi = null; if (me == null || me.v == null || me.hal != 2 || (me.v.transform.position - p).sqrMagnitude > 16) return false; yazi = "[E] Taksiye bin: " + me.ad; return true; }
        public static void Bin()
        {
            if (me == null || me.v == null) return; me.pl.Yolcu(me.v.transform); me.hal = 3; me.yol = 0; me.laf = 6; me.bekle = 0; me.son = me.v.transform.position; me.s.dur = false; me.s.hiz = 17; me.s.Rota(me.hedef); NHSes.Cal("door_open", .4f);
        }
        /// <summary>Yolcuyken alt yazı ve inebilir mi.</summary>
        public static bool Yolda(Transform t, out bool yavas, out string yazi)
        {
            yavas = false; yazi = null; if (me == null || me.v == null || me.v.transform != t) return false; yavas = me.v.Speed < 3; yazi = "Taksimetre " + NHSave.TL(Ucret(me.yol)) + "   [F] Yolu atla" + (yavas ? "   [E] İn" : ""); return true;
        }

        private void Update()
        {
            if (hal == 0) return; if (v == null) { hal = 0; return; } float dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0) return; s.Tick(dt, tr); Vector3 p = v.transform.position; float u = (p - pl.WorldPos).magnitude; bekle += dt;
            switch (hal)
            {
                case 1:
                    if (s.Vardi || u < 9) { s.dur = true; if (v.Speed < 1) { hal = 2; bekle = 0; NHAudio.Play(NHAudio.Sfx.Arrive, .5f, 1.3f); NHHud.Toast("Taksin geldi"); } }
                    else if (bekle > 75 || s.Takilma > 4) { Kaldir(); NHHud.Toast("Taksi: Trafikte kaldım, yeniden çağırır mısın?"); } break;
                case 2: if (bekle > 60 || u > 120) { NHHud.Toast("Taksi beklemekten sıkılıp gitti"); Birak(); } break;
                case 3:
                    if (pl.Ride != v.transform) { Ode(); Birak(); break; }
                    float d = (p - son).magnitude; if (d < 20) yol += d; son = p; if ((laf -= dt) < 0) { laf = Random.Range(35f, 60f); NHHud.Toast(Laf[Random.Range(0, Laf.Length)]); }
                    if (s.Vardi) { s.dur = true; if (v.Speed < 1) { pl.Indir(); NHHud.Toast("Geldik: " + ad); Ode(); Birak(); } break; }
                    if (NHInput.Down(NHKey.F) || s.Takilma > 5)
                    {
                        float kalan = Uzun(NHNav.Route(Duz(p), hedef)); yol += kalan; if (atmo != null) atmo.hour = (atmo.hour + (3 + kalan / 1000f * 2.5f) / 60f) % 24; Ode(); Kaldir(); hud.onTravel?.Invoke(new Vector3(hedef.x, 0, hedef.y));
                    }
                    break;
                case 4: if (u > 90 || bekle > 40) Kaldir(); break;
            }
        }
    }
}
