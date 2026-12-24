using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    public enum NHHack { Yoklama, Pisst, BalikHafiza, Perde, Tutukluk, BetonAyak, Carpinti, Hararet, Dedikodu, OynakHavasi, Kontak, YesilDalga }
    [Flags] public enum NHHedefTur { Yok = 0, Insan = 1, Arac = 2, Kamera = 4, Isik = 8, Kapi = 16 }

    /// <summary>Hacklenebilen aygıt (kamera, kapı, ileride drone, taret...). NHSiberHack.Kaydet ile listeye girer. HackAl etki işe yaradıysa true döner.</summary>
    public interface INHSiberHedef { NHHedefTur Tur { get; } Vector3 Konum { get; } string Ad { get; } bool Hedeflenir { get; } bool HackAl(NHHack k, float sure); }

    /// <summary>Uygulanan her hackin haberi: polis, düşman, görev ve itibar sistemleri dinler. tam: false ise hedefin donanımı yoktu ya da aygıt tepki vermedi.</summary>
    public struct NHHackOlay { public NHHack hack; public NHSiberKisi kisi; public NHTraffic.Car trafik; public NHVehicle arac; public INHSiberHedef aygit; public Vector3 yer; public float sure; public bool tam, zararli; }

    /// <summary>Kapı gibi basit aygıtlar için hazır hedef: hack gelince verilen işi yapar.</summary>
    public class NHSiberNokta : INHSiberHedef
    {
        public NHHedefTur Tur { get; } public Vector3 Konum { get; } public string Ad { get; } public bool Hedeflenir { get; set; } = true; private readonly Func<NHHack, float, bool> yap;
        public NHSiberNokta(NHHedefTur t, Vector3 p, string ad, Func<NHHack, float, bool> yap) { Tur = t; Konum = p; Ad = ad; this.yap = yap; }
        public bool HackAl(NHHack k, float sure) => yap != null && yap(k, sure);
    }

    /// <summary>Tarama modu, hedef seçimi, bellek, yükleme, bekleme ve 12 hackin etkisi.</summary>
    public class NHSiberHack : MonoBehaviour
    {
        public const int Adet = 12;
        public class Tanim { public string ad, soz; public NHHedefTur tur; public int bellek, kademe; public float yukle, bekle, sure; public bool temel, donanim, zarar; }
        private static Tanim T(string ad, NHHedefTur t, int b, float y, float bk, float s, int kd, bool temel, bool don, bool zarar, string soz) => new Tanim { ad = ad, tur = t, bellek = b, yukle = y, bekle = bk, sure = s, kademe = kd, temel = temel, donanim = don, zarar = zarar, soz = soz };
        private const NHHedefTur In = NHHedefTur.Insan, Ar = NHHedefTur.Arac, Ka = NHHedefTur.Kamera, Is = NHHedefTur.Isik, Kp = NHHedefTur.Kapi;
        /// <summary>Sıra NHHack ile aynı. kademe: Çırak Çip'in kaçıncı kademesinde açıldığı; temel olanlar her sistemde çalışır; donanim: yalnız donanımlı NPC'de işler.</summary>
        public static readonly Tanim[] Hepsi =
        {
            T("Yoklama", In | Ar | Ka | Is | Kp, 1, .6f, 8, 12, 1, true, false, false, "Şöyle bir dürtersin; çevrede ne kadar donanım varsa kendini belli eder."),
            T("Pişşt", In | Ar | Ka, 1, .8f, 6, 7, 1, true, false, false, "Kulağının dibinden seslenir. Dönüp bakmayan İstanbullu değildir."),
            T("Balık Hafıza", In, 3, 2f, 25, 10, 2, false, true, false, "Az önce ne gördüğünü unutur. Ocağı da açık unutmuş olabilir."),
            T("Perde", In | Ka, 2, 1.4f, 12, 10, 1, false, true, false, "Gözüne tül iner. Kamerada da işler; o tülü bile göremez."),
            T("Tutukluk", In, 2, 1.2f, 14, 9, 2, false, true, false, "Silahı naz yapar. Tetiğe basar, bir şey olmaz, bir daha basar."),
            T("Beton Ayak", In, 2, 1.5f, 14, 8, 1, false, true, false, "Bacakları kaldırıma imza atar. Trafikte beklemek gibi, ama ayakta."),
            T("Çarpıntı", In, 5, 3f, 40, 0, 4, false, true, true, "Kalp pili halaya girer, sahibi oturur. Sonra uzanır."),
            T("Hararet", In | Ar | Ka, 4, 2.2f, 25, 7, 3, false, true, true, "Donanımı kaynatır. İnsan bayılır, araba yolda kalır, kamera tüter."),
            T("Dedikodu", In, 4, 2f, 35, 0, 4, false, true, false, "Hedefteki son etki komşulara yayılır. Bu mahallede sır tutulmaz."),
            T("Oynak Havası", In, 3, 1.8f, 25, 12, 3, false, true, false, "Bacak onun, ritim senin. Düğün salonu aranmaz."),
            T("Kontak", Ar | Kp, 2, 1f, 10, 12, 1, true, false, false, "Giden aracın kontağını kapatır, duranı ileri zıplatır. Kapıya da anahtar olur."),
            T("Yeşil Dalga", Is, 2, 1f, 20, 20, 1, true, false, false, "Gittiğin yönde bütün ışıklar yeşil. Şehrin en eski rüyası."),
        };
        /// <summary>Hack uygulanınca (yayılma dahil).</summary>
        public static event Action<NHHackOlay> Uygulandi;
        private static readonly List<INHSiberHedef> aygitlar = new List<INHSiberHedef>(); public static void Kaydet(INHSiberHedef h) { if (!aygitlar.Contains(h)) aygitlar.Add(h); } public static void Sil(INHSiberHedef h) => aygitlar.Remove(h);
        /// <summary>Yeşil Dalga: -1 kapalı, 0 X yolları yeşil, 1 Z yolları yeşil (NHTraffic okur).</summary>
        public static int Dalga { get; private set; } = -1;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { Uygulandi = null; aygitlar.Clear(); Dalga = -1; }

        /// <summary>Ölçüm için: Tab basılıymış gibi.</summary>
        public static bool DenemeTara;
        public NHSiberSistem s; public bool Tarama { get; private set; } public float Bellek { get; private set; } public static float BellekEnCok => NHSiber.Get(NHStat.HackBellek);
        private struct Hedef { public NHHedefTur tur; public object o; public Vector2Int dugum; public Vector3 p; public bool Ayni(in Hedef b) => tur == b.tur && ReferenceEquals(o, b.o) && dugum == b.dugum; }
        private struct Stop { public NHTraffic.Car c; public float max, bitis; }
        private Hedef hedef, yukHedef; private NHHack yukHack; private float yukT = -1, yukSure = 1, secT, dalgaT, yoklaT; private readonly float[] hazir = new float[Adet]; private readonly List<NHHack> liste = new List<NHHack>(Adet); private int sira; private NHHack secili = NHHack.Yoklama; private readonly List<Stop> duran = new List<Stop>();
        private string kartAd = "", kartAlt = "", kartHal = "", bellekYazi = ""; private int bellekSon = -1, bellekTavan = -1; private float mesajT; private string mesaj = "";

        private NHSiberEfekt efekt; private float menuT, satirT, kilitT; private void Awake() { useGUILayout = false; Bellek = BellekEnCok; efekt = gameObject.AddComponent<NHSiberEfekt>(); }
        private void OnDestroy() { foreach (Stop d in duran) if (d.c.active) d.c.max = d.max; Dalga = -1; }

        /// <summary>Bu hack şu anki işletim sistemiyle açılabiliyor mu.</summary>
        public static bool Acik(NHHack k) { Tanim t = Hepsi[(int)k]; return t.temel || NHSiber.Isletim == NHSiberId.CirakCip && NHSiber.Kademe(NHSiberId.CirakCip) >= t.kademe; }
        public float Bekleme(NHHack k) => Mathf.Max(0, hazir[(int)k] - Time.time);
        public void Doldur() => Bellek = BellekEnCok;
        private void Goster() { bool g = Tarama || yukT >= 0 || yoklaT > Time.time || mesajT > Time.time || NHSiber.GucDoluluk < .999f; if (enabled != g) enabled = g; }

        // ------------------------------------------------------------ DÖNGÜ
        /// <summary>izin: harita, dükkân ya da sohbet açık değil.</summary>
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Tanim");
        public void Tick(float dt, bool izin)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            Bellek = Mathf.Min(BellekEnCok, Bellek + NHSiber.Get(NHStat.HackDolum) * (NHSiber.UstaAcik ? 3 : 1) * dt); Etkiler();
            bool ac = izin && (NHSiberTus.Tara || DenemeTara) && !s.player.Frozen; if (ac != Tarama) { Tarama = ac; secT = 0; NHAudio.Play(NHAudio.Sfx.Click, .35f, ac ? 1.7f : 1.2f); if (!ac) hedef = default; }
            if (yukT >= 0) { yukT += dt / yukSure; if (!Gecerli(ref yukHedef) || (yukHedef.p - s.player.WorldPos).sqrMagnitude > Kare(NHSiber.Get(NHStat.TaramaMenzil) * 1.25f)) { yukT = -1; efekt.BagKes(true); Mesaj("Bağlantı koptu"); } else if (yukT >= 1) { yukT = -1; Uygula(yukHedef, yukHack); } else { Transform o = s.player.transform; efekt.Bag(o.position + o.right * -.32f + o.forward * .28f + Vector3.up * 1.12f, yukHedef.p, yukT, yukHack); } }
            efekt.Guncelle(s.cam, dt); menuT = Mathf.MoveTowards(menuT, Tarama ? 1 : 0, dt * 6); satirT += dt; kilitT += dt;
            if (Tarama)
            {
                if ((secT -= dt) <= 0) { secT = .08f; Sec(); } else if (hedef.tur != NHHedefTur.Yok && !Gecerli(ref hedef)) hedef = default;
                int d = NHSiberTus.Satir; if (d != 0 && liste.Count > 0) { sira = (sira + d + liste.Count) % liste.Count; secili = liste[sira]; satirT = 0; NHAudio.Play(NHAudio.Sfx.Click, .25f, 1.3f + sira * .06f); } if (NHSiberTus.Yukle) Baslat();
            }
            int b = Mathf.FloorToInt(Bellek), t = Mathf.FloorToInt(BellekEnCok); if (b != bellekSon || t != bellekTavan) { bellekSon = b; bellekTavan = t; bellekYazi = "BELLEK  " + b + " / " + t; } Goster();
        }
        private static float Kare(float x) => x * x;
        private void Mesaj(string m) { mesaj = m; mesajT = Time.time + 2; }

        // ------------------------------------------------------------ HEDEF
        private static bool Gecerli(ref Hedef h)
        {
            switch (h.tur)
            {
                case NHHedefTur.Insan: { NHSiberKisi k = h.o as NHSiberKisi; if (k == null || !k.isActiveAndEnabled || !k.Hedef) return false; h.p = k.Gogus; return true; }
                case NHHedefTur.Arac: { if (h.o is NHTraffic.Car c) { if (!c.active || c.t == null) return false; h.p = c.t.position + Vector3.up * .8f; return true; } NHVehicle v = h.o as NHVehicle; if (v == null) return false; h.p = v.transform.position + Vector3.up * .8f; return true; }
                case NHHedefTur.Isik: return true;
                case NHHedefTur.Yok: return false;
                default: { INHSiberHedef a = h.o as INHSiberHedef; if (a == null || a is UnityEngine.Object u && u == null || !a.Hedeflenir) return false; h.p = a.Konum; return true; }
            }
        }
        private float puan, menzil2; private Hedef aday; private Vector3 goz, ileri;
        private void Dene(NHHedefTur t, object o, Vector3 p, Vector2Int d = default)
        {
            Vector3 v = p - goz; float m2 = v.sqrMagnitude; if (m2 > menzil2 || m2 < .04f) return; float m = Mathf.Sqrt(m2), c = Vector3.Dot(v, ileri) / m; if (c < .95f) return; float aci = Mathf.Acos(Mathf.Min(1, c)) * Mathf.Rad2Deg; if (aci > 4 + 60 / (m + 6)) return;
            Hedef h = new Hedef { tur = t, o = o, dugum = d, p = p }; float q = aci + m * .03f - (h.Ayni(hedef) ? 1.5f : 0); if (q < puan) { puan = q; aday = h; }
        }
        private void Sec()
        {
            goz = s.cam.transform.position; ileri = s.cam.transform.forward; Vector3 ben = s.player.WorldPos; menzil2 = Kare(NHSiber.Get(NHStat.TaramaMenzil) + (goz - ben).magnitude); puan = 1e9f; aday = default;
            foreach (NHSiberKisi k in NHSiberKisi.Aktif) if (k.Hedef) Dene(NHHedefTur.Insan, k, k.Gogus);
            foreach (NHTraffic.Car c in s.traffic.pool) if (c.active) Dene(NHHedefTur.Arac, c, c.t.position + Vector3.up * .8f);
            foreach (NHVehicle v in NHVehicle.All) if (v != s.player.Vehicle) Dene(NHHedefTur.Arac, v, v.transform.position + Vector3.up * .8f);
            foreach (INHSiberHedef a in aygitlar) if (a.Hedeflenir) Dene(a.Tur, a, a.Konum);
            int ci = NHWorld.ChunkOf(ben.x), cj = NHWorld.ChunkOf(ben.z); for (int j = Mathf.Max(0, cj - 1); j <= Mathf.Min(39, cj + 1); j++) for (int i = Mathf.Max(0, ci - 1); i <= Mathf.Min(39, ci + 1); i++) { List<int> l = NHWorld.ChunkEdges[j * NHWorld.Chunks + i]; if (l == null) continue; foreach (int q in l) { int n = NHWorld.Edges[q].a; if (NHWorld.Signal[n] == 0) n = NHWorld.Edges[q].b; if (NHWorld.Signal[n] != 0 && (NHWorld.Nodes[n] - ben).sqrMagnitude < menzil2) Dene(NHHedefTur.Isik, null, NHWorld.Nodes[n] + Vector3.up * 4.6f, new Vector2Int(n, 0)); } }
            if (aday.tur != NHHedefTur.Yok && Physics.Linecast(goz, aday.p, out RaycastHit r, ~(1 << 2), QueryTriggerInteraction.Ignore) && (r.point - aday.p).sqrMagnitude > 7) aday = default;
            bool ayni = aday.Ayni(hedef); hedef = aday; if (!ayni) { kilitT = 0; satirT = 0; Kart(); }
        }
        private void Kart()
        {
            liste.Clear(); sira = 0; kartAd = kartAlt = kartHal = ""; if (hedef.tur == NHHedefTur.Yok) return; bool dogal = hedef.o is NHSiberKisi d0 && !d0.donanimli; for (int i = 0; i < Adet && !dogal; i++) if ((Hepsi[i].tur & hedef.tur) != 0) { if ((NHHack)i == secili) sira = liste.Count; liste.Add((NHHack)i); } if (liste.Count > 0) secili = liste[sira]; NHAudio.Play(NHAudio.Sfx.Click, .15f, 2f);
            if (hedef.o is NHSiberKisi k) { kartAd = k.Kimlik; kartAlt = k.donanimli ? "DONANIMLI" : "İmplantı yok, hacklenemez"; kartHal = k.Hal; } else if (hedef.o is NHTraffic.Car c) { kartAd = c.bike ? "Motosiklet" : NHSave.CarNames[c.type]; kartAlt = "Trafikte"; } else if (hedef.o is NHVehicle v) { kartAd = v.kind == NHVehicle.Kind.Car ? NHSave.CarNames[v.type] : v.kind == NHVehicle.Kind.Bike ? "Motosiklet" : "Tekne"; kartAlt = "Park hâlinde"; } else if (hedef.o is INHSiberHedef a) { kartAd = a.Ad; kartAlt = "Aygıt"; } else { kartAd = "Trafik ışığı"; kartAlt = "Kavşak denetleyicisi"; }
        }

        // ------------------------------------------------------------ YÜKLEME
        private void Baslat()
        {
            if (hedef.o is NHSiberKisi d0 && !d0.donanimli) { Mesaj("İmplantı yok, hacklenemez"); efekt.Hata(); return; } if (hedef.tur == NHHedefTur.Yok || liste.Count == 0) return; Tanim t = Hepsi[(int)secili]; if (yukT >= 0) { Mesaj("Önce sıradaki yüklensin"); return; }
            if (!Acik(secili)) { Mesaj(NHSiber.Isletim == NHSiberId.CirakCip ? "Çırak Çip " + NHSiber.KademeAd[t.kademe] + " ister" : "Bu iş Çırak Çip ister"); efekt.Hata(); return; } if (Bekleme(secili) > 0) { Mesaj("Daha soğumadı"); efekt.Hata(); return; } if (Bellek < t.bellek) { Mesaj("Bellek yetmiyor"); efekt.Hata(); return; }
            Bellek -= t.bellek; hazir[(int)secili] = Time.time + t.bekle * NHGelisim.Hack * NHSiber.Get(NHStat.HackBekleme); yukHedef = hedef; yukHack = secili; yukT = 0; yukSure = t.yukle * NHGelisim.Hack * NHSiber.Get(NHStat.HackYukleme) * (NHSiber.UstaAcik ? .5f : 1); NHAudio.Play(NHAudio.Sfx.Arrive, .3f, 1.8f);
        }

        // ------------------------------------------------------------ ETKİLER
        private void Uygula(Hedef h, NHHack k)
        {
            NHGelisim.Kazan(NHDal.Teknik, 7);
            Tanim t = Hepsi[(int)k]; float sure = t.sure * NHSiber.Get(NHStat.HackGuc); s.Halka(h.p, t.zarar); efekt.Isabet(h.p, k);
            if (k == NHHack.Yoklama) { yoklaT = Time.time + sure; (h.o as INHSiberHedef)?.HackAl(k, sure); Haber(k, h, sure, true); return; }
            if (h.o is NHSiberKisi kisi) { Insan(kisi, k, sure); return; }
            if (h.tur == NHHedefTur.Isik) { Vector3 f = s.player.Vehicle != null ? s.player.Vehicle.transform.forward : s.cam.transform.forward; Dalga = Mathf.Abs(f.x) > Mathf.Abs(f.z) ? 0 : 1; dalgaT = Time.time + sure; NHHud.Toast("Yol senin: önündeki ışıklar yeşil"); Haber(k, h, sure, true); return; }
            if (h.o is NHTraffic.Car c)
            {
                if (k == NHHack.Pisst) NHAudio.Play(NHAudio.Sfx.Horn, .7f, 1.1f);
                else { float b = Time.time + sure * (k == NHHack.Hararet ? 2 : 1); int i = -1; for (int q = 0; q < duran.Count; q++) if (duran[q].c == c) i = q; if (i >= 0) duran[i] = new Stop { c = c, max = duran[i].max, bitis = b }; else duran.Add(new Stop { c = c, max = c.max, bitis = b }); if (k == NHHack.Hararet) s.traffic.Scare(h.p); }
                Haber(k, h, sure, true); return;
            }
            if (h.o is NHVehicle v) { if (k == NHHack.Pisst) { v.Lights(true); NHAudio.Play(NHAudio.Sfx.Horn, .8f); } else if (k == NHHack.Kontak) { v.Lights(true); if (!v.Driven) v.vel += v.transform.forward * (v.kind == NHVehicle.Kind.Boat ? 4 : 9); } else v.vel *= .2f; Haber(k, h, sure, true); return; }
            if (h.o is INHSiberHedef a) { bool ok = a.HackAl(k, sure); if (!ok) Mesaj("Bu aygıtta işe yaramadı"); Haber(k, h, sure, ok); }
        }
        /// <summary>Hacki doğrudan bir NPC'ye uygular (görev ve test için de kullanılabilir). Çocuklarda hiçbir şey yapmaz.</summary>
        public void Insan(NHSiberKisi k, NHHack hack, float sure)
        {
            if (k == null || !k.Hedef) return; Tanim t = Hepsi[(int)hack]; Vector3 p = k.transform.position, uzak = p - s.player.WorldPos; uzak.y = 0; uzak.Normalize(); k.bak = s.player.WorldPos + Vector3.up * 1.6f; Hedef h = new Hedef { tur = NHHedefTur.Insan, o = k, p = k.Gogus };
            if (!k.donanimli) { NHHud.Toast("İmplantı yok, hacklenemez"); Haber(hack, h, 0, false); return; }
            switch (hack)
            {
                case NHHack.Pisst: k.bak = p + Vector3.Cross(Vector3.up, uzak) * (UnityEngine.Random.value < .5f ? 6 : -6) + uzak * 3 + Vector3.up * 1.5f; k.Ekle(hack, sure * (k.donanimli ? 1 : .5f)); break;
                case NHHack.Carpinti: efekt.Tepki(k, hack); Haber(hack, h, 0, true); s.traffic.Scare(p); s.Devir(k, k.transform.forward, .35f); return;
                case NHHack.Dedikodu: Haber(hack, h, 0, true); Yay(k); return;
                default: k.Ekle(hack, sure); break;
            }
            k.son = hack; efekt.Tepki(k, hack); Haber(hack, h, sure, true);
        }
        private void Yay(NHSiberKisi k)
        {
            int hak = 2 + NHSiber.Kademe(NHSiberId.CirakCip) / 2, n = 0; NHHack et = k.son; float sure = Hepsi[(int)et].sure * NHSiber.Get(NHStat.HackGuc) * .7f; Vector3 p = k.transform.position;
            for (int i = NHSiberKisi.Aktif.Count - 1; i >= 0 && n < hak; i--) { NHSiberKisi q = NHSiberKisi.Aktif[i]; if (q == k || !q.donanimli || !q.Hedef || (q.transform.position - p).sqrMagnitude > 14 * 14) continue; Insan(q, et, sure); n++; }
            NHHud.Toast(n == 0 ? "Dedikodu yayılacak kimse bulamadı" : Hepsi[(int)et].ad + " kulaktan kulağa: " + n + " kişi");
        }
        private static void Haber(NHHack k, in Hedef h, float sure, bool tam) => Uygulandi?.Invoke(new NHHackOlay { hack = k, kisi = h.o as NHSiberKisi, trafik = h.o as NHTraffic.Car, arac = h.o as NHVehicle, aygit = h.o as INHSiberHedef, yer = h.p, sure = sure, tam = tam, zararli = Hepsi[(int)k].zarar });

        private void Etkiler()
        {
            if (Dalga >= 0 && Time.time > dalgaT) Dalga = -1;
            for (int i = duran.Count - 1; i >= 0; i--) { Stop d = duran[i]; if (!d.c.active) duran.RemoveAt(i); else if (Time.time > d.bitis) { d.c.max = d.max; duran.RemoveAt(i); } else d.c.max = 0; }
            for (int i = NHSiberKisi.Etkili.Count - 1; i >= 0; i--)
            {
                NHSiberKisi k = NHSiberKisi.Etkili[i]; bool sicak = k.Var(NHHack.Hararet); if (k.kaynadi && !sicak && k.Hedef) { k.kaynadi = false; s.traffic.Scare(k.transform.position); s.Devir(k, k.transform.forward, .3f); continue; } k.kaynadi = sicak;
                bool dans = k.Var(NHHack.OynakHavasi); if (dans) k.h.Pose(2, Time.time); else if (k.dans) k.h.Pose(0, 0); k.dans = dans; if (!k.EtkiVar) { NHSiberKisi.Etkili.RemoveAt(i); continue; }
                if (!dans && k.h is NHRig r) { if (k.Var(NHHack.Pisst)) r.LookAt(k.bak); else if (k.Var(NHHack.Perde) || k.Var(NHHack.BalikHafiza)) { float a = Time.time * 1.3f + i; r.LookAt(k.transform.position + k.transform.forward * 3 + k.transform.right * (Mathf.Sin(a) * 4) + Vector3.up * 1.6f); } }
                if (!NHSiberKisi.KancaVar && !k.YalnizTutukluk && s.traffic.NearPed(k.transform.position, .5f, out Transform t, out int id) && t == k.transform) s.traffic.HoldPed(id, .25f);
            }
        }

        // ------------------------------------------------------------ EKRAN
        private static readonly Color Zemin = new Color(.02f, .015f, .05f, .74f), Soluk = new Color(.6f, .66f, .8f), Turuncu = new Color(1f, .62f, .2f);
        private void OnGUI()
        {
            NHHud hud = s.hud; if (Event.current.type != EventType.Repaint || hud == null || !hud.done || hud.hidden || hud.MapOpen || NHSiberSistem.Acik) return; hud.Styles(); float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k; const float H = 1080;
            if (yoklaT > Time.time) Isaretler(hud, k); Guc(hud);
            if (Tarama)
            {
                hud.Box(new Rect(0, 0, W, 3), NHHud.Cy); hud.Box(new Rect(0, H - 3, W, 3), NHHud.Cy); hud.Box(new Rect(W * .5f - 1, H * .5f - 1, 3, 3), NHHud.Cy); Bellekler(hud, W);
                if (hedef.tur == NHHedefTur.Yok) hud.Text(new Rect(W * .5f - 300, H * .5f + 60, 600, 30), "Hedefe bak", hud.Center, new Color(1, 1, 1, .45f)); else { Cerceve(hud, hedef, k, NHHud.Cy, true); Liste(hud, W); }
            }
            if (yukT >= 0) Cerceve(hud, yukHedef, k, NHHud.Mg, false); if (mesajT > Time.time) hud.Text(new Rect(0, H * .58f, W, 34), mesaj, hud.Center, Turuncu); GUI.matrix = m0;
        }
        private bool Ekran(Vector3 p, float k, out Vector2 q) { Vector3 v = s.cam.WorldToScreenPoint(p); q = new Vector2(v.x / k, 1080 - v.y / k); return v.z > .3f; }
        private void Isaretler(NHHud hud, float k)
        {
            Vector3 ben = s.player.WorldPos; foreach (NHSiberKisi q in NHSiberKisi.Aktif) if (q.donanimli && q.Hedef && (q.transform.position - ben).sqrMagnitude < 60 * 60 && Ekran(q.Gogus, k, out Vector2 e)) { hud.Box(new Rect(e.x - 4, e.y - 4, 8, 8), NHHud.Mg); hud.Box(new Rect(e.x - 2, e.y - 2, 4, 4), Color.white); }
            foreach (INHSiberHedef a in aygitlar) if (a.Hedeflenir && (a.Konum - ben).sqrMagnitude < 60 * 60 && Ekran(a.Konum, k, out Vector2 e)) hud.Box(new Rect(e.x - 5, e.y - 5, 10, 10), Turuncu);
        }
        private void Cerceve(NHHud hud, in Hedef h, float k, Color c, bool kart)
        {
            float yari = h.tur == NHHedefTur.Insan ? .75f : h.tur == NHHedefTur.Arac ? 1.1f : .35f; if (!Ekran(h.p, k, out Vector2 q) || !Ekran(h.p + Vector3.up * yari, k, out Vector2 u)) return; float r = Mathf.Clamp(Mathf.Abs(q.y - u.y), 14, 260), w = h.tur == NHHedefTur.Arac ? r * 1.5f : r * .7f, l = Mathf.Min(18, w * .5f);
            for (int i = 0; i < 4; i++) { float sx = i % 2 == 0 ? -1 : 1, sy = i < 2 ? -1 : 1, x = q.x + sx * w, y = q.y + sy * r; hud.Box(new Rect(sx < 0 ? x : x - l, y - 1, l, 2), c); hud.Box(new Rect(x - 1, sy < 0 ? y : y - l, 2, l), c); }
            if (!kart) { c = NHSiberEfekt.Ton(yukHack); for (int i = 0; i < 20; i++) hud.Box(new Rect(q.x - 80 + i * 8, q.y + r + 8, 6, 9), i < yukT * 20 ? c : new Color(0, 0, 0, .6f)); hud.Text(new Rect(q.x + 86, q.y + r - 2, 80, 28), Mathf.FloorToInt(yukT * 100) + "%", hud.Small, Color.white); Color g0 = GUI.color; GUI.color = c; float ib = 34 + Mathf.Sin(Time.time * 14) * 3; GUI.DrawTexture(new Rect(q.x - ib * .5f, q.y - r - 14 - ib, ib, ib), NHSiberEfekt.Ikon(yukHack)); GUI.color = g0; hud.Text(new Rect(q.x - 150, q.y + r + 14, 300, 28), Hepsi[(int)yukHack].ad, hud.Center, c); return; }
            float kx = q.x + w + 16, ky = q.y - r; hud.Text(new Rect(kx, ky, 420, 26), kartAd, hud.Mid, Color.white); hud.Text(new Rect(kx, ky + 26, 420, 22), kartAlt, hud.Small, h.o is NHSiberKisi p && p.donanimli ? NHHud.Mg : Soluk); if (kartHal.Length > 0) hud.Text(new Rect(kx, ky + 48, 520, 22), kartHal, hud.Small, Soluk);
        }
        private void Bellekler(NHHud hud, float W)
        {
            int n = Mathf.Clamp(Mathf.FloorToInt(BellekEnCok), 1, 24); float x = W * .5f - n * 9; hud.Text(new Rect(W * .5f - 200, 986, 400, 24), bellekYazi, hud.Center, NHHud.Cy); for (int i = 0; i < n; i++) { Rect r = new Rect(x + i * 18, 1016, 14, 16); hud.Box(r, new Color(1, 1, 1, .14f)); float d = Mathf.Clamp01(Bellek - i); if (d > 0) hud.Box(new Rect(r.x, r.yMax - r.height * d, r.width, r.height * d), d >= 1 ? NHHud.Cy : new Color(.1f, .9f, 1f, .4f)); }
        }
        private GUIStyle kucuk;
        private static readonly string[] TurAd = { "", "İNSAN", "ARAÇ", "", "KAMERA", "", "", "", "IŞIK" };
        private void Liste(NHHud hud, float W)
        {
            const float R = 42, G = 452; float ac0 = 1 - Mathf.Pow(1 - Mathf.Clamp01(menuT), 3), x = W - 480 + (1 - ac0) * 520, y = 196, boy = liste.Count * R + 156; Tanim st = Hepsi[(int)secili]; Color ton = NHSiberEfekt.Ton(secili);
            hud.Box(new Rect(x, y, G, boy), Zemin); hud.Box(new Rect(x, y, G, 34), new Color(ton.r * .35f, ton.g * .35f, ton.b * .35f, .8f)); hud.Box(new Rect(x, y, 4, boy), ton); hud.Box(new Rect(x, y + 34, G, 1), ton); hud.Box(new Rect(x + G - 22, y - 3, 22, 3), ton); hud.Box(new Rect(x, y + boy, 46, 3), ton); float tara = Mathf.Repeat(Time.time * .45f, 1); hud.Box(new Rect(x + 4, y + 35 + tara * (boy - 37), G - 4, 2), new Color(ton.r, ton.g, ton.b, .13f));
            int ti = (int)hedef.tur; hud.Text(new Rect(x + 16, y + 3, 300, 28), kilitT < .35f ? "BAĞLANIYOR" + new string('.', 1 + (int)(kilitT * 9) % 3) : "BAĞLANTI  " + (ti < TurAd.Length ? TurAd[ti] : "KAPI"), hud.Small, Color.white); hud.Text(new Rect(x + G - 124, y + 3, 110, 28), (hedef.p - s.player.WorldPos).magnitude.ToString("0") + " m", hud.Small, Soluk);
            for (int i = 0; i < liste.Count; i++)
            {
                NHHack h = liste[i]; Tanim t = Hepsi[(int)h]; bool sec = i == sira, ac = Acik(h), yet = Bellek >= t.bellek; float b = Bekleme(h), gel = Mathf.Clamp01(kilitT * 7 - i * .45f); if (gel <= 0) continue; gel = 1 - (1 - gel) * (1 - gel); float it = sec ? Mathf.Min(1, satirT * 9) * 10 : 0; Rect r = new Rect(x + 14 - it + (1 - gel) * 60, y + 42 + i * R, G - 26 + it, R - 5); Color tn = NHSiberEfekt.Ton(h), c = !ac ? new Color(.45f, .45f, .5f) : b > 0 || !yet ? Soluk : Color.white; c.a = gel;
                hud.Box(r, sec ? new Color(tn.r * .3f, tn.g * .3f, tn.b * .3f, .85f * gel) : new Color(1, 1, 1, .035f * gel)); if (sec) { hud.GlowRow(r, new Color(tn.r, tn.g, tn.b, .4f)); hud.Box(new Rect(r.x, r.y, 3, r.height), tn); hud.Box(new Rect(r.xMax - 12, r.y, 12, 2), tn); hud.Box(new Rect(r.xMax - 2, r.y, 2, 12), tn); }
                Rect ik = new Rect(r.x + 9, r.y + 4, 29, 29); hud.Box(ik, new Color(0, 0, 0, .5f * gel)); Color g0 = GUI.color; GUI.color = ac ? new Color(tn.r, tn.g, tn.b, (b > 0 || !yet ? .4f : 1) * gel) : new Color(.4f, .4f, .45f, gel); GUI.DrawTexture(new Rect(ik.x + 4, ik.y + 4, 21, 21), NHSiberEfekt.Ikon(h)); GUI.color = g0;
                hud.Text(new Rect(r.x + 48, r.y + 1, 220, r.height - 2), t.ad, hud.Mid, c); if (!ac) hud.Text(new Rect(r.x + 236, r.y + 2, 110, r.height - 4), "KİLİTLİ", hud.Small, c); else if (b > 0) hud.Text(new Rect(r.x + 236, r.y + 2, 110, r.height - 4), b.ToString("0") + " sn", hud.Small, Turuncu); for (int q = 0; q < t.bellek; q++) hud.Box(new Rect(r.xMax - 22 - q * 13, r.y + 11, 9, 15), yet && ac ? NHHud.Cy : q < Bellek ? new Color(.1f, .6f, .7f) : new Color(.55f, .2f, .25f)); if (b > 0) hud.Box(new Rect(r.x, r.yMax - 2, r.width * b / t.bekle, 2), Turuncu);
            }
            float ay = y + 46 + liste.Count * R; hud.Box(new Rect(x + 16, ay, G - 32, 1), new Color(1, 1, 1, .15f)); if (kucuk == null) kucuk = new GUIStyle(hud.Small) { wordWrap = true, alignment = TextAnchor.UpperLeft, fontStyle = FontStyle.Normal }; if (secili != sozHack) { sozHack = secili; float sr = st.sure * NHSiber.Get(NHStat.HackGuc); sozYazi = "Bellek " + st.bellek + "   Yükleme " + (st.yukle * NHSiber.Get(NHStat.HackYukleme)).ToString("0.0") + " sn" + (sr > 0 ? "   Etki " + sr.ToString("0") + " sn" : ""); } hud.Text(new Rect(x + 18, ay + 5, G - 36, 24), sozYazi, hud.Small, ton); hud.Text(new Rect(x + 18, ay + 31, G - 36, 66), st.soz, kucuk, new Color(.85f, .9f, 1f));
        }
        private NHHack sozHack = (NHHack)(-1); private string sozYazi = "";
        private void Guc(NHHud hud)
        {
            NHSiberId i = NHSiber.Isletim; if (i == NHSiberId.Yok) return; bool a = NHSiber.PoyrazAcik || NHSiber.DumrulAcik || NHSiber.UstaAcik; float d = NHSiber.GucDoluluk; if (!Tarama && d >= .999f) return; Rect r = new Rect(28, 1020, 220, 34); hud.Box(r, Zemin); hud.Box(new Rect(r.x, r.yMax - 4, r.width * d, 4), a ? NHHud.Mg : NHHud.Cy); hud.KeyCap(new Rect(r.x + 6, r.y + 3, 26, 26), "Z", a ? NHHud.Mg : NHHud.Cy); hud.Text(new Rect(r.x + 42, r.y, 170, 30), NHSiber.Hepsi[(int)i].ad, hud.Small, Color.white);
        }
    }
}
