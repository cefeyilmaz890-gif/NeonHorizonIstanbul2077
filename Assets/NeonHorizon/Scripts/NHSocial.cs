using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Serbest yaşam: telefon (P), sokakta sohbet (C), Kerem ve Lara ile buluşma, ilişki, mahalle hafızası, balık tutma, tekne, büfe.
    /// Yeni sohbet eklemek için Topics listesine, sokak olayı için Events listesine satır ekle.
    /// </summary>
    public class NHSocial : MonoBehaviour
    {
        public NHPlayer player; public NHHud hud; public NHTraffic traffic; public NHAtmosphere atmo; public NHLife life; public NHMap map; public NHStreamer streamer;
        public bool Open { get; private set; } public static bool SozAcik => me != null && me.Open; public static string TestSec(int k) { if (!SozAcik) return ""; string s = me.who + ": " + me.text; me.Pick(Mathf.Min(k, me.opts.Count - 1)); return s; }
        private class Opt { public string t; public Action a; public Opt(string t, Action a) { this.t = t; this.a = a; } }
        private class Spot { public Vector3 p; public float r; public string prompt; public Action act; }
        private class Place { public string name; public Vector3 p; public int kind; }   // 0 bar 1 sahil 2 iskele 3 tekne 4 yemek
        private class Friend { public bool sabit; public Vector3 dansYer; public string name; public NHHumanoid h; public int state; public Vector3 pos; public float yaw, last = -99; public Place at; public int talk; }   // state 0 yok 1 yanında 2 mekânda bekliyor
        private Friend kerem, lara; private readonly List<Spot> spots = new List<Spot>(); private readonly List<Place> places = new List<Place>(); private readonly List<Vector3> trail = new List<Vector3>();
        private string who = "", text = ""; private readonly List<Opt> opts = new List<Opt>(); private float openT, rollT, rowY; private int sel; private Spot cur; private int ped = -1, evPed = -1; private float evT = 70, callT = 14; private int evId; private string hint = ""; private NHRng rng = new NHRng(2077);
        private float fish; private int fishState; private Vector3 fishPos; private static NHSocial me; private readonly HashSet<int> told = new HashSet<int>();

        // ------------------------------------------------------------ KURULUM
        public void Setup()
        {
            me = this; NHDefne.Goster = Akit; NHDefne.Yaninda = ad => (ad == "Lara" ? lara : kerem).state == 1; NHDefne.Ara = ad => Call(ad == "Lara" ? lara : kerem); rng = new NHRng((int)(DateTime.Now.Ticks & 0xFFFFFF)); kerem = Make("Kerem", 5); lara = Make("Lara", 2);
            void Pl(string n, int k, Vector3 p) => places.Add(new Place { name = n, kind = k, p = p });
            foreach (NHVenues.Venue v in NHVenues.All) { if (v.name == "BeforeLife") Pl("BeforeLife", 0, NeonHorizonGame.SpawnPoint(v.c, out _)); if (v.name == "Kızılkayalar") Pl("Kızılkayalar", 4, NeonHorizonGame.SpawnPoint(v.c, out _)); }
            Vector3 sh = NHLandmarks.Shores[0]; Pl("Caddebostan Sahili", 1, sh); Pl("Kadıköy Balıkçı İskelesi", 2, NHLandmarks.FishSpot); Pl("Teknen (Kalamış)", 3, NHLandmarks.BoatSpot);
            foreach (Vector3 k in NHLandmarks.Shores) Add(k, 5, "[E] Otur, denizi seyret", Sit);
            foreach (Vector3 p in NHLandmarks.FishRods) Add(p, 1.9f, "[E] Olta at", Fish); Add(NHLandmarks.FishFood, 2.8f, "[E] Balık ekmek tezgâhı", FishFood); Add(NHLandmarks.FishTea, 2.6f, "[E] Tabureye otur, çay söyle", () => { if (NHSave.Pay(25)) { Sit(); Say("Çaycı", "Buyur kaptan, tavşan kanı. Bardağı geri getir ama, geçen hafta üç tane eksik çıktı."); } });
            Add(NHLandmarks.BoatSpot, 4.5f, "[E] Teknene çık", Boat);
        }
        private Friend Make(string n, int variant) { NHHumanoid h = NHRig.Make(n, transform); if (h == null) h = NHModels.MakeHuman(variant, transform); h.gameObject.SetActive(false); return new Friend { name = n, h = h }; }
        private void Add(Vector3 p, float r, string s, Action a) => spots.Add(new Spot { p = p, r = r, prompt = s, act = a });
        /// <summary>Test aracı için: arkadaşı yanına çağırır.</summary>
        public void Summon(bool l) => Join(l ? lara : kerem); public float KeremVakit => kerem.last; public Vector3 PlacePos(int i) => places[i].p; public int PlaceCount => places.Count; public string PlaceName(int i) => places[i].name; public void DebugTalk() => Street(0);

        // ------------------------------------------------------------ DİYALOG
        /// <summary>Dışarıdan konuşma penceresi: seçilen yazının işi çalışır; iş yeni pencere açmazsa kapanır.</summary>
        public static void Sor(string kim, string soz, params (string, Action)[] sec) { if (me == null) return; Opt[] o = new Opt[sec.Length]; for (int i = 0; i < o.Length; i++) o[i] = new Opt(sec[i].Item1, sec[i].Item2); me.Say(kim, soz, o); }
        private void Say(string w, string t, params Opt[] o) { who = w; text = t; NHSesli.Oku(t); opts.Clear(); opts.AddRange(o); if (o.Length == 0) opts.Add(new Opt("Eyvallah", null)); if (!Open) { Open = true; player.Frozen = true; player.Prompt = ""; } openT = 0; sel = 0; rowY = 0; }
        /// <summary>Diyalog grafiğindeki bir sohbeti bu ekranda yürütür.</summary>
        private void Akit(NHAkis a)
        {
            if (a.Bitti) { Close(); return; } List<Opt> o = new List<Opt>();
            if (a.SecimVar) for (int i = 0; i < a.Secenekler.Count; i++) { int k = i; NHSecenek x = a.Secenekler[i]; o.Add(new Opt(x.bedel > 0 ? x.metin + "  (" + NHSave.TL(x.bedel) + ")" : x.metin, () => { a.Sec(k); Akit(a); })); } else o.Add(new Opt(a.SonSoz ? "Eyvallah" : "Devam", () => { a.Ilerle(); Akit(a); }));
            Say(a.Kim, new string(a.Metin.ToCharArray()), o.ToArray());
        }
        private void Close() { NHSesli.Sus(); Open = false; opts.Clear(); player.Frozen = false; player.Hush = Time.frameCount; }
        /// <summary>Tekerlek (ya da W/S) seçer, F onaylar, Esc kapatır.</summary>
        private void Choose(float dt)
        {
            rollT -= dt; float w = NHInput.Scroll, m = NHInput.Move.y; int d = w > .01f || m > .5f ? -1 : w < -.01f || m < -.5f ? 1 : 0;
            if (d != 0 && rollT <= 0 && opts.Count > 1) { sel = (sel + d + opts.Count) % opts.Count; rollT = Mathf.Abs(w) > .01f ? .06f : .2f; NHAudio.Play(NHAudio.Sfx.Click, .25f, 1.5f); }
            rowY = Mathf.Lerp(rowY, sel, 1 - Mathf.Exp(-22 * dt)); if (openT < .25f) return; if (NHInput.Down(NHKey.F)) Pick(sel); else if (NHInput.Down(NHKey.Esc)) Close();
        }
        private float gelT; private void Pick(int i) { if (i < 0 || i >= opts.Count) return; Action a = opts[i].a; NHAudio.Play(NHAudio.Sfx.Click); string t0 = text; if (a == null) { Close(); return; } if (Time.time > gelT) { gelT = Time.time + 3; NHGelisim.Kazan(NHDal.Muhabbet, 1.5f); } a(); if (Open && ReferenceEquals(t0, text)) Close(); }
        private static string Heart(int v) => v >= 85 ? "çok yakın" : v >= 60 ? "yakın" : v >= 35 ? "iyi" : v >= 15 ? "mesafeli" : "soğuk";
        private void Bond(Friend f, int d) { NHSave.Bond(f == lara, d); if (d != 0) NHHud.Toast(f.name + (d > 0 ? " bunu sevdi" : " buna bozuldu")); }
        private int Bond(Friend f) => f == lara ? NHSave.Lara : NHSave.Kerem;
        private int District => NHWorld.DistrictAt(player.WorldPos.x, player.WorldPos.z);
        public static void OnViolence(Vector3 p) { if (me == null) return; int d = NHWorld.DistrictAt(p.x, p.z); NHSave.Rep(d, -4); NHTelefon.Olay("siddet"); foreach (Friend f in new[] { me.kerem, me.lara }) if (f.state == 1 && Time.time - f.last > 40) { f.last = Time.time; NHSave.Bond(f == me.lara, -2); NHHud.Toast(f == me.lara ? "Lara: Bunu görmemiş olmayı isterdim." : "Kerem: E, ne yapıyorsun lan? Millet bakıyor!"); } }

        // ------------------------------------------------------------ E TUŞU NOKTALARI
        public bool Near(Vector3 p, out string s)
        {
            s = ""; cur = null; if (Open) return true; if (fishState > 0) { s = fishState == 2 ? "[E] ÇEK!" : "Bekle..."; return true; }
            float b = 1e9f; foreach (Spot q in spots) { Vector3 d = q.p - p; if (Mathf.Abs(d.y) > 3) continue; d.y = 0; float l = d.magnitude; if (l < q.r && l < b) { b = l; cur = q; } }
            if (cur == null) foreach (Vector3 k in streamer.Kiosks()) if ((k - p).sqrMagnitude < 2.6f * 2.6f) { cur = new Spot { p = k, prompt = "[E] Büfe", act = Kiosk }; break; }
            if (cur == null) return false; s = cur.prompt; return true;
        }
        public void Use() { if (Open) return; if (fishState > 0) { Pull(); return; } cur?.act(); }
        private void Sit() { player.Sitting = true; NHHud.Toast(NHAtmosphere.Night > .5f ? "Işıklar suya vuruyor. Kalkmak için yürü." : "Martılar, vapur düdüğü... Kalkmak için yürü."); foreach (Friend f in new[] { kerem, lara }) if (f.state == 1 && Time.time - f.last > 60) { Friend g = f; Hang(g, 1); break; } }
        private Opt Buy(string n, long c, string say) => new Opt(n + "  (" + NHSave.TL(c) + ")", () => { if (NHSave.Pay(c)) NHHud.Toast(say); });
        private void Kiosk() { int w = NHMapData.Wealth(District); long k = w < 0 ? 1 : w > 0 ? 3 : 2; Say("Büfeci", w < 0 ? "Hoş geldin gardaş. Veresiye yok, geçen defter doldu taştı." : w > 0 ? "Hoş geldiniz efendim. Soğuk demleme de var, glutensiz simit de." : "Buyur usta, ne vereyim?", Buy("Simit ve çay", 20 * k, "Simit çıtır, çay sıcak."), Buy("Kaşarlı tost", 45 * k, "Bol kaşarlı, kenarı yanık. Tam kıvamında."), Buy("Şalgam suyu", 25 * k, "Acılı olanından. Gözün açıldı."), new Opt("Kolay gelsin", null)); }
        private void FishFood() => Say("Balıkçı Rıza", "Uskumru yeni çıktı, daha oltayı soruyor! Soğan bol olsun mu?", Buy("Balık ekmek", 120, "Limonu parmaklarından aktı. İstanbul bu işte."), Buy("Midye dolma, 5 tane", 75, "Bir tane daha derken yirmiyi buldun."), Buy("Turşu suyu", 30, "Yüzün buruştu ama değdi."), new Opt("Eyvallah reis", null));
        private void Boat() => Say("Teknen: İlyas Kaptan", "Halatlar gıcırdıyor, güvertede yağmur kokusu var. Dümenin yanında eski fotoğraf duruyor.",
            new Opt("Uyu, sabaha uyan", () => { atmo.hour = 8; NHHud.Toast("Martı sesiyle uyandın. Günaydın kaptan."); }), new Opt("Güvertede otur, 2 saat geçsin", () => { atmo.hour = (atmo.hour + 2) % 24; NHHud.Toast("Saat " + atmo.Clock + ". Deniz çarşaf gibi."); }),
            new Opt("Fotoğrafa bak", () => Say("Ceyhun", "Babam ve ben. Dümeni ilk tuttuğum gün. O gece \"fırtına\" dediler... Deniz dümdüzdü.")), new Opt("İskeleye dön", null));

        // ------------------------------------------------------------ BALIK
        private void Fish() { fishState = 1; fish = rng.Range(3f, 8f); fishPos = player.WorldPos; NHHud.Toast("Oltayı attın. Misina gerilince E'ye bas."); }
        private void Pull()
        {
            if (fishState == 1) { fishState = 0; NHHud.Toast("Erken çektin, yem gitti."); return; } fishState = 0; float r = rng.Value;
            if (r < .16f) NHHud.Toast(rng.Chance(.5f) ? "Eski bir çizme! Yanındaki amca gülmekten kırıldı." : "Paslı bir implant çıktı. Bunu kim attı acaba?"); else if (r < .6f) { NHSave.Earn(60); NHHud.Toast("Üç istavrit! Rıza Reis 60 TL'ye aldı."); } else if (r < .85f) { NHSave.Earn(180); NHHud.Toast("Sarıkanat! 180 TL."); } else if (r < .97f) { NHSave.Earn(420); NHHud.Toast("Lüfer! İskele alkışladı. 420 TL."); } else { NHSave.Earn(1500); NHHud.Toast("KOCA BİR PALAMUT! 1.500 TL ve bir haftalık hava."); }
        }

        // ------------------------------------------------------------ TELEFON
        private Opt EkipOpt() => NHLootFight.EkipVar ? new Opt("Ekibi gönder", () => NHLootFight.EkipGonder()) : new Opt("Ekip çağır (3 kişi, 2.400 TL)", () => { if (NHPolis.Yildiz > 2) { NHHud.Toast("Ekip: Üstün çok sıcak, bu gece gelmeyiz."); return; } if (NHSave.Money < 2400) { NHHud.Toast("Paran yetmiyor: ekip 2.400 TL istiyor."); return; } if (NHLootFight.EkipCagir(3)) { NHSave.Pay(2400); NHHud.Toast("Ekip yanında. Emir vermek için Y'ye bas: takip, saldır, koru, bekle."); } else NHHud.Toast("Ekip: Şu an ortalık kalabalık, birazdan ara."); });
        private void Phone()
        {
            Opt F(Friend f) => new Opt(f.name + "  (" + Heart(Bond(f)) + ")" + (f.state == 1 ? "  yanında" : f.state == 2 ? "  " + f.at.name + "'de bekliyor" : ""), () => Call(f));
            Say("TELEFON  " + atmo.Clock, "Kimi arıyorsun?", F(kerem), F(lara), EkipOpt(), new Opt("Kapat", null));
        }
        private void Call(Friend f)
        {
            if (f.state != 0) { Say(f.name, f == lara ? "Buradayım E. Telefonla değil, yüz yüze konuşalım." : "Lan yanındayım ya, kafan mı güzel?", new Opt("Bugünlük dağılalım", () => { f.state = 0; f.h.gameObject.SetActive(false); NHHud.Toast(f.name + " evine gitti"); }), new Opt("Tamam", null)); return; }
            if (Bond(f) < 10) { Say(f.name, f == lara ? "Şu an konuşmak istemiyorum E. Bana biraz zaman ver." : "Sana kırgınım kardeşim. Ama kapıyı kapatmam, bilirsin.", new Opt("Özür dilerim", () => { NHSave.Bond(f == lara, 8); Say(f.name, f == lara ? "Söylemen iyi geldi. Sonra ararsın." : "Tamam lan tamam. Ağlatma beni."); })); return; }
            bool late = atmo.hour > 1 && atmo.hour < 7; Say(f.name, f == lara ? (late ? "Saatten haberin var mı? İyi ki uyumuyordum. Ne oldu?" : "Efendim E? Duvar boyuyordum, ellerim mavi.") : late ? "Ulan E, rüyamda motor çalışıyordu, uyandırdın. Ne var?" : "Söyle kardeşim, elimde anahtar, kulağım sende.",
                new Opt("Dışarı çıkalım", () => Invite(f)), new Opt("Yanıma gel, dolaşalım", () => { Join(f); Say(f.name, f == lara ? "Yakınlardayım zaten. Geliyorum." : "İki dakikaya oradayım. Çayı söyle."); }), new Opt("Nasılsın?", () => Chat(f, true)), new Opt("Görüşürüz", null));
        }
        private void Invite(Friend f) { List<Opt> o = new List<Opt>(); foreach (Place p in places) { Place q = p; o.Add(new Opt(q.name, () => { f.state = 2; f.at = q; f.pos = q.p + new Vector3(1.4f, 0, .8f); map.SetTarget(new Vector2(q.p.x, q.p.z)); Say(f.name, f == lara ? q.kind == 0 ? "Müzik iyiyse dans ederim, baştan söyleyeyim." : "Olur. Güneş batmadan ışığı yakalamak istiyorum." : q.kind == 4 ? "Islak hamburger mi? Yoldayım bile." : "Tamamdır, ben çıkıyorum. Geç kalma!"); })); } Say(f.name, "Nereye?", o.ToArray()); }
        private void Beside(Friend f) { Transform t = player.transform; Vector3 fw = Vector3.ProjectOnPlane(t.forward, Vector3.up).normalized, r = Vector3.Cross(Vector3.up, fw); f.pos = t.position + r * (f == lara ? 1.3f : -1.4f) - fw * .3f; f.yaw = Yaw(fw); }
        private void Join(Friend f) { f.state = 1; Beside(f); f.last = Time.time - 30; }

        // ------------------------------------------------------------ ARKADAŞ SOHBETİ
        private static readonly string[] KeremTalk = { "Hatırlıyor musun, ilkokulda babanın telsizini söküp radyo yapmıştık? Adam üç gün balıkçılarla değil, Boğaz FM'le konuştu.", "Bostancı'da bir usta motorun sesinden arızayı buluyor. Ben de sesinden ustanın aç olduğunu buldum, lahmacun söyledim.", "Bazen diyorum ki dükkân açalım. \"E ve K Elektromekanik.\" Tabelası neon olsun ama kısa devre yapmasın.", "Şu implantlara güvenmiyorum E. İnsanın kafasının içi de kiralık olur mu?", "Annem seni soruyor. \"E zayıflamış mı?\" diyor. Beni soran yok, bana \"çöpü at\" diyor." };
        private static readonly string[] LaraTalk = { "Fikirtepe'de bir duvar vardı, altmış yıllık. Dün üstüne reklam ekranı astılar. Ben de gece gidip ekranın çerçevesini boyadım.", "İnsanlar deniz manzarasını ekrandan izliyor artık. Deniz iki sokak aşağıda E. İki sokak.", "Annem de resim yapardı. Mavi en çok ona yakışırdı... Neyse, boş ver.", "Bir belgesel çekiyorum: \"Kaybolan Mahalleler\". Ümraniye'de bir teyze bana sarma yedirdi, kamerayı açamadım bile.", "Şirketler şehri temiz gösteriyor. Oysa İstanbul biraz dağınıkken güzel." };
        private void Chat(Friend f, bool phone = false)
        {
            if (NHDefne.Sohbet(f.name, phone)) return; string[] T = f == lara ? LaraTalk : KeremTalk; string t = T[f.talk++ % T.Length]; Say(f.name, t,
                new Opt(f == lara ? "Anlatsana, dinliyorum" : "Güldürme beni ya", () => { Bond(f, 2); Say(f.name, f == lara ? "Gerçekten dinliyorsun. Bu şehirde nadir bulunan bir şey bu." : "Gülmek bedava kardeşim, bir o zamlanmadı."); }),
                new Opt(f == lara ? "Birlikte bir şeyler yapalım" : "Sen olmasan ne yapardım", () => { Bond(f, 3); Say(f.name, f == lara ? "Kamerayı sen tutarsın, ben koşarım. Anlaştık." : "Motoru çalıştıramazdın mesela. Ama sağ ol lan."); }),
                new Opt("Bunları dert etme", () => { Bond(f, -1); Say(f.name, f == lara ? "Dert etmeyen çok zaten. Ben edeceğim." : "Birimiz etsin de E, ikimiz birden batmayalım."); }), new Opt(phone ? "Kapatmam lazım" : "Hadi yürüyelim", null));
        }
        private void Hang(Friend f, int kind)
        {
            f.last = Time.time; long cost = kind == 0 ? 480 : kind == 4 ? 360 : 0; bool L = f == lara; if (cost > 0 && !NHSave.Pay(cost)) return; atmo.hour = (atmo.hour + 1) % 24; int b = Bond(f);
            string s = kind == 0 ? L ? "Bas göğsünde atıyor. Lara ışıkların altında sana doğru dönüyor: \"Burada kimse kimseyi izlemiyormuş gibi.\"" : "Kerem barmenle üç dakikada kardeş oldu: \"Abi bu da E, denizci ama içi temiz!\"" : kind == 4 ? L ? "Lara sosu çenesine bulaştırdı, silmedi: \"Bu benim en dürüst hâlim.\"" : "Kerem dördüncü hamburgerde: \"Bu son. Yani bu tepsinin sonu.\"" :
                kind == 2 ? L ? "Lara iskeledeki amcaların ellerini çiziyor: \"Bak, misina izleri. Harita gibi.\"" : "Kerem oltayı ağaca taktı. Denizdesiniz. Ağaç nerede buldu, kimse anlamadı." : kind == 3 ? L ? "Lara güverteye uzanıyor: \"Şehir buradan bakınca affedilebilir duruyor.\"" : "Kerem motoru dinliyor: \"Öksürüyor ama inatçı. Sahibine çekmiş.\"" : L ? "Dalga sesi konuşmayı yavaşlatıyor. Lara: \"Bana kimseye söylemediğin bir şey söyle.\"" : "Çekirdek poşeti ortada. Kerem: \"On sene sonra da burada oturur muyuz sence?\"";
            List<Opt> o = new List<Opt> { new Opt(L ? "Babamı hâlâ rüyamda görüyorum" : "Otururuz kardeşim. Söz.", () => { Bond(f, 5); Say(f.name, L ? "Omzunu omzuna yaslıyor. \"Söylediğin için teşekkür ederim.\"" : "\"Söz ağızdan bir kere çıkar E.\" Çayını seninkine tokuşturuyor."); }), new Opt("Sus, anın tadını çıkaralım", () => { Bond(f, 3); Say(f.name, L ? "Gülümsüyor. İkiniz de susuyorsunuz, rahatsız etmeyen cinsten." : "\"Sen iste, ben susarım.\" Dört saniye dayanıyor."); }) };
            if (L && b >= 60 && !NHSave.Love) o.Add(new Opt("Senden hoşlanıyorum Lara", () => { NHSave.Love = true; Bond(f, 8); Say("Lara", "\"Biliyorum. Sen söyle diye bekliyordum.\" Elini tutuyor. \"Ama acele yok E. Şehir de biz de yavaş yavaş.\""); })); else if (L && NHSave.Love) o.Add(new Opt("Elini tut", () => { Bond(f, 4); Say("Lara", "Parmaklarında mavi boya var. Eline bulaşıyor, ikiniz de silmiyorsunuz."); })); o.Add(new Opt("İşlerim var, kalkalım", () => { Bond(f, -2); Say(f.name, L ? "\"Hep bir işin var.\"" : "\"Git git, dünya sensiz batar.\""); })); Say(f.name, s, o.ToArray());
        }

        // ------------------------------------------------------------ SOKAK SOHBETİ
        private class Topic { public string semt = ""; public int w; public string n, a, b, ra, rb; public int da, db; public Topic(int w, string n, string a, string ra, int da, string b, string rb, int db) { this.w = w; this.n = n; this.a = a; this.ra = ra; this.da = da; this.b = b; this.rb = rb; this.db = db; } }
        // w: -1 fakir semt, 0 her yer, 1 zengin semt
        private static readonly Topic[] Topics =
        {
            new Topic(0, "Selamünaleyküm. Yağmur asitli diyorlar ama ben elli yıldır aynı şemsiyeyi kullanıyorum.", "Aleykümselam dayı, sağlam şemsiyeymiş", "Eski mal tabii. Şimdikiler yağmur görünce güncelleme istiyor.", 2, "Dikkat et kendine", "Sen de evladım, sen de.", 1),
            new Topic(0, "Maçı izledin mi? Hakem yapay zekâ, yine de penaltıyı görmedi!", "Vallahi netti penaltı", "Hah! Bir doğru konuşan da sensin.", 2, "Bence değildi", "Sen de mi hakemden yanasın? Allah allah...", -1),
            new Topic(0, "Vapur rötarlıymış. Martılar da sinirli, simidimi kaptılar.", "Gel sana simit ısmarlayayım", "Yok canım, niyetin yeter. Allah razı olsun.", 3, "Martı haklıdır", "İstanbul'da hep martı haklı zaten.", 1),
            new Topic(0, "Kedi gördün mü buralarda? Adı Paşa. Bir gözü mavi, bir gözü kiralık.", "Görürsem haber veririm", "Sütçünün oraya gelir hep. Sağ ol!", 2, "Kediler döner, merak etme", "Döner de... bu sefer aşı kartını da götürmüş.", 1),
            new Topic(0, "Bir çay içimi vaktin var mı? Yok mu? Kimsenin yok zaten.", "Çaya vakit bulunur", "İşte bunu duymak istemiştim. Bir dahakine benden!", 3, "Acelem var abla", "Hadi yolun açık olsun.", 0),
            new Topic(0, "Torun bana implant alacakmış. \"Unutmazsın dede\" diyor. Bazı şeyleri unutmak iyidir be evladım.", "Haklısın dede", "Yaşayan bilir. Hadi selametle.", 3, "Torunun seni düşünüyor", "O da doğru. Kerata iyi çocuk.", 2),
            new Topic(0, "Bu saatte minibüs kaldı mı? Şoförsüz olanına binmem, kiminle kavga edeceğim?", "Durak iki sokak aşağıda", "Hay yaşa! Para uzatacak adam da var mıdır?", 2, "Yürümek sağlıktır", "Dizlerime söyle onu.", 0),
            new Topic(0, "ULUĞBEY'in ağı yine gitti. Üç saniye. Mahallece birbirimize baktık, meğer komşum varmış.", "Belki daha sık gitmeli", "Vallahi iyi olur. Adı Nurten'miş.", 2, "Bana da oldu", "Hepimize oluyor da kimse söylemiyor...", 1),
            new Topic(0, "ABIHAYAT kliniğine gittim, başım ağrıyor dedim. Bana abonelik sattılar.", "Nane limon iç, geçer", "Annem gibi konuştun. Yapacağım.", 2, "İptal ettir hemen", "İptal için de premium lazımmış!", 1),
            new Topic(0, "Boğaz'da yunus görmüşler. Gerçek yunus! Drone değil.", "Nerede, gidip bakayım?", "Kız Kulesi'nin orada. Sabah erken git.", 2, "Emin misin drone olmadığına?", "Balık kokuyordu diyorlar, drone kokmaz.", 1),
            new Topic(0, "Düğünümüz var cumartesi, sokağı kapatıyoruz. Gelirsen altın şart değil.", "Halay başı benim!", "Mendili hazırla o zaman!", 3, "Hayırlı olsun", "Darısı başına!", 2),
            new Topic(0, "Falımda deniz çıktı, yol çıktı, bir de mavi saçlı biri. Sana mı benziyor bu fal?", "Belki de benim falım", "O zaman kıymetini bil, fincan kırılmasın.", 2, "Fala inanma", "Falsız da kalma derler.", 1),
            new Topic(-1, "Sokak lambası altı aydır yanmıyor. Belediyeye yazdım, \"karanlık mod\" dediler.", "Bir arkadaşım var, tamir eder", "Sahi mi? Çocuklar akşam korkuyor. Allah razı olsun.", 4, "Alışıyor insan", "Alışmamak lazım aslında.", 0),
            new Topic(-1, "Kirayı yine artırdılar. Ev sahibi de değil, algoritma artırıyor. Algoritmaya nasıl dert anlatırsın?", "Bir çaresi bulunur abla", "İnşallah evladım. Sarma yaptım, ister misin?", 3, "Her yer öyle", "Öyle. Ama Kalamış'ta değil.", 0),
            new Topic(-1, "Fabrikada on iki saat çalıştım. Robotlar bile mola veriyor, bana \"kotan var\" dediler.", "Eline sağlık, hakkın ödenmez", "Bunu diyen ilk kişisin bu ay.", 3, "İş bul başka", "Bulsam durur muyum kardeşim...", -2),
            new Topic(-1, "Bizim çocuk çok akıllı, eski telefonlardan robot yaptı. Kurs parası ararız.", "Al, çorbada tuzum olsun  (500 TL)", "Olmaz öyle... Tamam ama ustası olunca sana da yapacak!", 8, "Çocuk halleder, zeki belli", "Halleder inşallah.", 1),
            new Topic(-1, "Elektrik dün gece dört saat yoktu. Mum yaktık, komşular geldi, saz çaldık. Kötü de olmadı.", "Keşke ben de olsaydım", "Bir dahakine gel. Elektrik nasılsa yine gider.", 3, "Geçmiş olsun", "Sağ ol kardeş.", 1),
            new Topic(-1, "Hurdacıyım ben. Dün çöpte üç aylık robot süpürge buldum. Zenginin çöpü bizim vitrin.", "Kolay gelsin usta", "Eyvallah. Parça lazım olursa beni bul.", 2, "İşine yarar mı?", "Her şey işe yarar, yeter ki eğilip al.", 1),
            new Topic(-1, "Bu mahallede herkes herkesi tanır. Seni tanımıyorum ama yürüyüşün düzgün.", "Misafirim, saygım var", "Baş göz üstüne. Aç mısın?", 4, "Geçiyordum", "Geç bakalım, dikkatli geç.", 0),
            new Topic(-1, "KADIRGA bizim sokağı depo yapacakmış. Annemin cevizi var orada. Dünyada vermem.", "Yanınızdayım", "Bir imza bir imzadır. Yaz adını.", 4, "Şirketle uğraşılmaz", "Ceviz ağacı da kolay sökülmez.", -1),
            new Topic(1, "Köpeğimin psikoloğu bugün izinliymiş. Bütün planımız altüst oldu.", "Zor bir gün olmalı", "Anlayan biri! Çok naziksiniz.", 2, "Köpeğin adı ne?", "Baron. Ama kendisi Kemal'e bakıyor.", 2),
            new Topic(1, "Sahilde drone taksi gürültüsünden yoga yapamıyoruz. Dilekçe verdik.", "Dalgayı dinleyin", "Dalganın uygulamasını indirdim aslında.", 1, "Ümraniye'de ışık bile yok", "Ciddi misiniz? Hiç... hiç duymamıştım.", 2),
            new Topic(1, "Marina aidatı yine artmış. Tekneyi satıp daha büyüğünü mü alsam?", "Küçük tekne iyidir", "Romantik bir bakış. Düşüneceğim.", 1, "Benimki babadan kalma", "En kıymetlisi odur. Satmayın sakın.", 3),
            new Topic(1, "YATAĞAN'ın güvenlik paketini aldık. Kapıda robot var ama bana da kimlik soruyor.", "Robotla sohbet edin", "Denedim. Şikâyetimi kayda aldı.", 1, "Komşu daha iyi korur", "Komşularımı tanımıyorum ki...", 2),
            new Topic(1, "Buranın kahvesi on yıl önce otuz liraydı, inanır mısınız?", "Çay hâlâ ucuz", "Nerede? Lütfen adres verin.", 2, "İnanırım", "Ah o günler...", 1),
            new Topic(1, "Bağdat Caddesi'nde yürümek terapi gibi. Vitrin bakmak bedava sonuçta.", "Bedava olan az kaldı", "Ne güzel söylediniz.", 2, "Ben kaybolmaya çıktım", "En güzel yürüyüş odur.", 2),
            new Topic(0, "Radyoda eski bir şarkı çaldı, annem mutfakta ağladı. Şarkı mı güzeldi, annem mi yoruldu bilemedim.", "İkisi de olabilir", "Eve erken gideyim ben bu akşam.", 3, "Sarıl annene", "Sarılacağım. Sağ ol.", 4),
            new Topic(0, "Bana mı baktın? Tanıdım sandım. Yüzün denizci yüzü.", "Kalamış'tanım, teknem var", "Belli! Rüzgârın hayırlı olsun.", 2, "Karıştırdın", "Olur öyle, şehir büyük.", 0),
        };
        private static List<Topic> konu;
        /// <summary>Koddaki sohbetler + Metin/sokak.txt. Satır: Semt(fakir|orta|zengin) | söz | cevap A | tepki | cevap B | tepki</summary>
        private static List<Topic> Konular()
        {
            if (konu != null) return konu; konu = new List<Topic>(Topics); TextAsset f = Resources.Load<TextAsset>("NeonHorizon/Metin/sokak"); if (f != null) foreach (string s in f.text.Split('\n')) { string[] q = s.Split('|'); if (q.Length != 6) continue; for (int i = 0; i < 6; i++) q[i] = q[i].Trim(); int p = q[0].IndexOf('('); if (p < 1) continue; string sinif = q[0].Substring(p); konu.Add(new Topic(sinif.StartsWith("(fakir") ? -1 : sinif.StartsWith("(zengin") ? 1 : 0, q[1], q[2], q[3], 2, q[4], q[5], 1) { semt = Buyuk(q[0].Substring(0, p)) }); } return konu;
        }
        private static string Buyuk(string s) => s.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
        public static int KonuSay => Konular().Count;
        /// <summary>Önce bu semtin anlatılmamış sözü, sonra aynı gelir grubundan biri. Havuzun yarısı anlatılmadan hiçbir söz tekrarlanmaz.</summary>
        private Topic KonuSec(int w)
        {
            List<Topic> l = Konular(); if (told.Count > l.Count / 2) told.Clear(); string yer = Buyuk(NHWorld.DistrictName(player.WorldPos)); int en = -1, n = 0; if (rng.Chance(.7f)) for (int i = 0; i < l.Count; i++) if (l[i].semt != "" && yer.Contains(l[i].semt) && !told.Contains(i) && rng.Int(0, ++n) == 0) en = i;
            if (en < 0) { n = 0; for (int i = 0; i < l.Count; i++) if ((l[i].w == 0 || l[i].w == w) && !told.Contains(i) && rng.Int(0, ++n) == 0) en = i; } if (en < 0) { told.Clear(); en = 0; } told.Add(en); return l[en];
        }
        private static string Selam(int n) { string s = Hello[n % Hello.Length]; return n % Hello.Length != 1 ? s : NHAtmosphere.Night > .5f ? s : "İyi günler"; }
        private static readonly string[] Hello = { "Selam", "İyi akşamlar", "Kolay gelsin", "Merhaba" };
        private void Street(int id)
        {
            ped = id; NHKim.Su = traffic.PedModel(id); Vector3 me0 = player.WorldPos; if (id >= 0) traffic.HoldPed(id, 60); int d = District, w = NHMapData.Wealth(d), rep = NHSave.Rep(d); if (rep <= -8 && rng.Chance(.6f)) { Say("Mahalleli", "Seni tanıyorum ben. Geçen gün ortalığı birbirine katan sensin. Bizden uzak dur."); return; }
            if (id >= 0 && id == evPed) { evPed = -1; Events(NHKim.Uygun(EvKim[evId], traffic.PedModel(id)) ? evId : OlaySec(id)); return; }
            // Çocukla yalnız çocuk sohbeti: yetişkin konuları ve para istemeler çıkmaz.
            if (id >= 0 && NHKim.CocukMu(NHKim.Su)) { if (NHDefne.Basla("sokak")) return; string[] cl = { "Beşe kadar sayacağım, sen saklan. Bir, iki, üç...", "Ayakkabımın ışığı yanıyor! Bak, zıplayınca daha çok yanıyor.", "Annem şu pencereden bakıyor. El salla, tanışmış olun.", "Bugün hiç yere basmadan parka gittim. Sadece kaldırım taşına bastım, o sayılmıyor.", "Büyüyünce vapur olacağım. Kaptan değil, vapur." }; Say("Çocuk", cl[rng.Int(0, cl.Length)], new Opt("Çak bir beşlik!", () => { NHSave.Rep(d, 1); Say("Çocuk", "Şlak! Bu en iyisiydi."); }), new Opt("Dikkatli oyna, görüşürüz", null)); return; } if (rng.Chance(.65f) && NHDefne.Basla("sokak")) return;
            if (atmo.hour >= 1 && atmo.hour < 5 && rng.Chance(.55f)) { string gk = new[] { "Yabancı", "Gececi", "Kurye", "Sarhoş", "Tamirci", "Öğrenci" }[rng.Int(0, 6)]; if (!NHKim.Uygun(gk, NHKim.Su)) gk = "Gececi"; string gs = NHMetin.Sec("gece", gk); if (gs != null) { Say(gk, gs, new Opt("Hayırlı geceler", null), new Opt("Gel bir çay içelim  (40 TL)", () => CayIc(gk, w, d))); return; } }
            Topic t = KonuSec(w);
            string nm = w < 0 ? "Mahalleli" : w > 0 ? "Semt sakini" : "Yoldan geçen"; if (rep >= 15) nm += "  (seni tanıyor)";
            Say(nm, (rep >= 15 ? "Oo, hoş geldin! " : "") + t.n, new Opt(t.a, () => { if (t.a.Contains("(500 TL)") && !NHSave.Pay(500)) return; NHSave.Rep(d, t.da); Say(nm, t.ra); }), new Opt(t.b, () => { NHSave.Rep(d, t.db); Say(nm, t.rb); }), new Opt("Gel bir çay içelim  (40 TL)", () => CayIc(nm, w, d)), new Opt("Görüşürüz", null));
        }
        private static readonly string[] CayF = { "Çayı iki eliyle tutuyor. \"Bu ay ilk defa biri bana bir şey ısmarladı. Unutmam.\"", "\"Demi güzelmiş. Bizim sokakta üç kişi iş arıyor, sen bir şey duyarsan bize de haber et.\"", "\"Çöp bidonlarına bakmadan geçme. Zenginin attığı bizde üç ay çalışır.\"", "\"Gece arka sokaklardan geçme. Çeteler oralarda pusu kuruyor.\"" },
            CayO = { "Bardağın buğusuna bakıyor. \"Eskiden vapurda içerdik. Yanında simit, karşıda Kız Kulesi.\"", "\"Açık olsun demeyi unuttum ama neyse. Ellerine sağlık.\"", "\"Oto Sanayi'de araban için iyi usta var. Kaporta işini orada hallet.\"", "\"Polis peşine düşerse düz yolda kaçma. Ara sokağa gir, gözden kaybol.\"" },
            CayZ = { "\"Porselen değil mi bu? Yok, cam daha güzelmiş aslında.\" Bardağı ışığa tutuyor.", "\"Şekersiz lütfen. Neyse, bir şeker olsun. İki olsun hatta.\"", "\"Birinin bana karşılıksız bir şey ısmarladığını hatırlamıyorum. Garip hissettim.\"", "\"Şirketlerin deposunda ne varsa kilit altında. Ama kilidin de bir fiyatı var.\"" };
        private void CayIc(string nm, int w, int d)
        {
            if (!NHSave.Pay(40)) { Say(nm, "\"Cebin boş galiba. Dert değil, bir dahakine ben ısmarlarım.\""); return; }
            string[] l = w < 0 ? CayF : w > 0 ? CayZ : CayO; NHSave.Rep(d, 5); atmo.hour = (atmo.hour + .25f) % 24; NHSokak.Cay(player.WorldPos); Say(nm, l[rng.Int(0, l.Length)], new Opt("Afiyet olsun", null));
        }
        private const int EvCount = 7; private static readonly string[] EvKim = { "Teyze", "Tavlacı amca", "Çocuk", "", "Simitçi", "Kaybolmuş turist", "Sokak müzisyeni" };
        /// <summary>Bu yayaya yakışan bir olay; çocuk olayı yetişkinde çıkmaz.</summary>
        private int OlaySec(int id) { int m = traffic.PedModel(id), en = 3, n = 0; for (int i = 0; i < EvCount; i++) if (NHKim.Uygun(EvKim[i], m) && rng.Int(0, ++n) == 0) en = i; return en; }
        private void Events(int e)
        {
            int d = District; Opt End(string t, string r, int rep, long money = 0) => new Opt(t, () => { if (money < 0 && !NHSave.Pay(-money)) return; if (money > 0) NHSave.Earn(money); NHSave.Rep(d, rep); Say("", r); });
            switch (e)
            {
                case 0: Say("Teyze", "Evladım, poşetlerin sapı koptu. Üç kat da asansörsüz... Bir el atıver.", End("Tabii teyzem, ver bana", "Üç kat, dört poşet. Cebine zorla iki mandalina koydu.", 5), End("Belim tutuk teyze", "\"Olsun evladım\" dedi ama bakışı kaldı sende.", -1)); break;
                case 1: Say("Tavlacı amca", "Karşımdaki kaçtı! Bir el atsana, yenersen iki yüz benden.", new Opt("At zarları", () => { if (rng.Chance(.5f)) { NHSave.Earn(200); NHSave.Rep(d, 2); Say("Tavlacı amca", "Düşeş! Hile var bunda! Al paranı, yarın rövanş."); } else { NHSave.Rep(d, 3); Say("Tavlacı amca", "Mars ettim seni! Çaylar senden, para istemem."); } }), End("Tavla bilmem amca", "\"Gençlik nereye gidiyor...\"", 0)); break;
                case 2: Say("Çocuk", "Abi top ağaca kaçtı! Drone'la denedik, drone da kaçtı.", End("Çıkıp alırım", "Topu indirdin, drone'u da. Mahalle takımına kaptan seçildin.", 5), End("Yenisini al  (150 TL)", "Çocuklar bağırarak koştu: \"Abi zenginmiş!\"", 3, -150)); break;
                case 3: Say("Kavgalı iki komşu", "\"Klimasının suyu benim balkona damlıyor!\" \"Çiçek suluyoruz işte!\" İkisi de sana dönüyor: \"Sen söyle!\"", End("Hortum takın, çiçeğe aksın", "Bir sessizlik oldu. Sonra ikisi birden: \"Aklın yolu bir.\"", 5), End("Beni karıştırmayın", "Kavga kaldığı yerden sürdü.", 0)); break;
                case 4: Say("Simitçi", "Tablayı kaldırıma koydum, YATAĞAN'ın robotu ceza yazdı. \"İzinsiz ticaret\" diyor. Simit bu, füze değil!", End("Cezayı ben öderim  (300 TL)", "Simitçi elini kalbine koydu. Bundan sonra senden para almayacakmış.", 7, -300), End("Robotu lafa tut", "Robota hava durumunu sordun. Kırk saniye anlattı, simitçi çoktan köşeyi dönmüştü.", 5)); break;
                case 5: Say("Kaybolmuş turist", "Excuse me... Galata? Bana dediler: \"Hemen şurası.\" Üç saattir yürüyorum.", End("Yanlış yakadasın dostum, vapura bin", "Kahkaha attı. Teşekkür için bahşiş bıraktı.", 2, 250), End("Hemen şurası", "Dördüncü saatine doğru yürüdü.", -2)); break;
                default: Say("Sokak müzisyeni", "Bağlamayı neon tellerle değiştirdim. Bir türkü çalayım mı? Beğenirsen atarsın üç beş.", End("Çal bakalım  (50 TL)", "Sokak bir an 2077'yi unuttu. İki kişi durup dinledi, biri eşlik etti.", 4, -50), End("Başka zaman", "\"Türkü bekler abi, türkü hep bekler.\"", 0)); break;
            }
        }

        // ------------------------------------------------------------ DÖNGÜ
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Topic");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            hint = ""; openT += dt; Vector3 p = player.WorldPos; bool foot = player.Vehicle == null && player.Ride == null;
            if (foot && player.Grounded && trail.Count > 0 && (trail[trail.Count - 1] - player.transform.position).sqrMagnitude > 144) { trail.Clear(); foreach (Friend q in new[] { kerem, lara }) if (q.state == 1) Beside(q); }   // ışınlanma ya da araçtan iniş
            if (foot && player.Grounded && (trail.Count == 0 || (trail[trail.Count - 1] - p).sqrMagnitude > .3f)) { trail.Add(player.transform.position); if (trail.Count > 260) trail.RemoveRange(0, 60); }
            Move(kerem, 3, dt, foot); Move(lara, 6, dt, foot);
            if (Open) { hud.Cool(dt); Choose(dt); if (!Open && ped >= 0) { traffic.HoldPed(ped, .4f); ped = -1; } return; }
            if (fishState > 0) { if ((p - fishPos).sqrMagnitude > 4) { fishState = 0; NHHud.Toast("Oltayı bıraktın"); } else if ((fish -= dt) < 0) { if (fishState == 1) { fishState = 2; fish = 1.3f; NHHud.Toast("VURDU!"); NHAudio.Play(NHAudio.Sfx.Click); } else { fishState = 0; NHHud.Toast("Kaçtı! Bir dahaki sefere."); } } }
            if (!NHSave.Met && (callT -= dt) < 0) { NHSave.Met = true; Say("Kerem arıyor", "Ulan E, hâlâ uyuyor musun? Akşam oldu, haberin var mı?", new Opt("Saatin ne önemi var? İş var mı?", () => Say("Kerem", "Var da önce bir ayıl. Kapının önündeyim, in aşağı. Sahile inip çay içeriz, işi orada konuşuruz.")), new Opt("Uyuyordum, sonra ararım", () => Say("Kerem", "Geç kaldın, kapının önündeyim. İn aşağı, sahile gidiyoruz. İtiraz yok, çayı ben ısmarlıyorum."))); return; }
            if (NHInput.Down(NHKey.P)) { if (!NHTelefon.Ac()) Phone(); return; } if (!foot) return; if (NHDefne.Yakin(p, out string dq)) { hint = dq; if (NHInput.Down(NHKey.C)) NHDefne.Konus(); return; }
            Friend f = null; foreach (Friend q in new[] { kerem, lara }) if (q.state > 0 && (q.pos - p).sqrMagnitude < 3.2f * 3.2f && (f == null || (q.pos - p).sqrMagnitude < (f.pos - p).sqrMagnitude)) f = q;
            if (f != null)
            {
                Place at = null; foreach (Place q in places) if ((q.p - p).sqrMagnitude < 22 * 22) at = q; if (f.state == 2) { f.state = 1; NHHud.Toast(f == lara ? "Lara: Geldin. Güzel." : "Kerem: Nerede kaldın? Kök saldım burada!"); }
                bool can = at != null && Time.time - f.last > 45; hint = "[C] " + f.name + (can ? " ile vakit geçir" : " ile konuş"); if (NHInput.Down(NHKey.C)) { if (f.h is NHRig r) r.LookAt(player.transform.position + Vector3.up * 1.6f); f.yaw = Yaw(p - f.pos); if (can) Hang(f, at.kind); else Chat(f); } return;
            }
            if (NHMahalleli.Yakin(p, out string mq)) { hint = mq; if (NHInput.Down(NHKey.C)) NHMahalleli.Konus(); return; }
            if ((evT -= dt) < 0) { evT = rng.Range(80, 170); if (traffic.NearPed(p, 26, out _, out int id)) { evPed = id; evId = OlaySec(id); traffic.HoldPed(id, 45); } }
            if (!NHCalma.Suruyor && traffic.NearPed(p, 2.6f, out _, out int n)) { hint = n == evPed ? "[C] Yardım ister gibi bakıyor" : "[C] " + Selam(n) + " de"; if (NHInput.Down(NHKey.C)) Street(n); }
        }
        private static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        private void Move(Friend f, int back, float dt, bool foot)
        {
            bool on = f.state == 2 ? (f.pos - player.WorldPos).sqrMagnitude < 120 * 120 : f.state == 1 && foot && !NHKiraat.Icerde && !NHOda.Icerde; if (f.h.gameObject.activeSelf != on) { f.h.gameObject.SetActive(on); if (on && f.state == 1) Beside(f); } if (!on) return;
            float v = 0, uz = new Vector2(player.WorldPos.x - f.pos.x, player.WorldPos.z - f.pos.z).magnitude; bool durgun = player.SpeedKmh < 1.2f;
            if (f.state != 1 || uz > 6.5f || !durgun && uz > 2.3f) f.sabit = false; else if (durgun && uz < 4.5f) { if (!f.sabit) f.dansYer = Vector3.zero; f.sabit = true; }
            if (f.sabit && f.state == 1)
            {
                // Oyuncu dururken iz takip edilmez; dansta oyuncunun önünde kendi yerine geçer.
                Vector3 hd = f.pos; if (player.Dancing) { if (f.dansYer == Vector3.zero) { Vector3 q = player.WorldPos + Quaternion.Euler(0, player.Rig != null ? player.Rig.transform.eulerAngles.y + (f == lara ? -38 : 38) : 0, 0) * Vector3.forward * 1.9f; q.y = NHWorld.SurfaceY(q.x, q.z); if (Mathf.Abs(q.y - player.WorldPos.y) > .6f) q.y = player.WorldPos.y; Vector3 y0 = player.WorldPos + Vector3.up; f.dansYer = Physics.Linecast(y0, q + Vector3.up, ~(1 << 2), QueryTriggerInteraction.Ignore) ? f.pos : q; } hd = f.dansYer; } else f.dansYer = Vector3.zero;
                Vector3 e = hd - f.pos; if (e.magnitude > .12f) { v = 1.7f; f.pos = Vector3.MoveTowards(f.pos, hd, v * dt); f.yaw = Mathf.MoveTowardsAngle(f.yaw, Yaw(e), 400 * dt); } else f.yaw = Mathf.MoveTowardsAngle(f.yaw, Yaw(player.WorldPos - f.pos), 200 * dt);
            }
            else if (f.state == 1 && trail.Count > 0)
            {
                Vector3 goal = trail[Mathf.Max(0, trail.Count - back)]; Vector3 d = goal - f.pos; if (d.sqrMagnitude > 40 * 40) f.pos = goal; else { int near = 0; float bd = 1e9f; for (int i = 0; i < trail.Count; i++) { float q = (trail[i] - f.pos).sqrMagnitude; if (q <= bd) { bd = q; near = i; } } int nx = Mathf.Min(near + 1, Mathf.Max(0, trail.Count - back)); if (nx >= near && d.magnitude > .5f && (player.transform.position - f.pos).magnitude > (f == lara ? 2.6f : 1.9f)) { Vector3 s = trail[nx] - f.pos; v = Mathf.Clamp(d.magnitude * 1.3f, 1.2f, 7.8f); f.pos = Vector3.MoveTowards(f.pos, trail[nx], v * dt); if (s.sqrMagnitude > .004f) f.yaw = Mathf.MoveTowardsAngle(f.yaw, Yaw(s), 400 * dt); } }
            }
            else f.yaw = Mathf.MoveTowardsAngle(f.yaw, Yaw(player.WorldPos - f.pos), 120 * dt);
            f.h.transform.SetPositionAndRotation(f.pos, Quaternion.Euler(0, f.yaw, 0)); if (player.Sitting && f.state == 1 && v < .1f) { f.h.transform.position += Vector3.down * .46f; f.h.Pose(1, Time.time); } else if (player.Dancing && f.state == 1 && v < .1f) f.h.Pose(2, Time.time); else f.h.Animate(v, true, dt);
        }

        // ------------------------------------------------------------ EKRAN
        private static readonly System.Globalization.CultureInfo TR = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
        private void OnGUI()
        {
            if (hud == null || !hud.done || hud.hidden || hud.MapOpen) return; hud.Styles(); float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k, H = 1080f;
            if (hint.Length > 0) hud.Hint(W * .5f, H * .78f, hint, NHHud.Ye);
            if (evPed >= 0 && traffic.PedPos(evPed, out Vector3 ep)) { Vector3 s = hud.cam.WorldToScreenPoint(ep + Vector3.up * 2.25f); if (s.z > 0 && s.z < 40) hud.Text(new Rect(s.x / k - 30, H - s.y / k - 26, 60, 44), "!", hud.Center, new Color(1, .8f, .2f)); }
            if (Open)
            {
                // Kutu yok: konuşma altyazı gibi altta, seçenekler hemen üstünde; seçili satır parlar ve F simgesini taşır.
                bool la = who.StartsWith("Lara"), ke = who.StartsWith("Kerem"); Color wc = la ? NHHud.Cy : ke ? new Color(1, .6f, .2f) : NHHud.Mg; float a = Mathf.Clamp01(openT / .18f), w = Mathf.Min(1120, W - 120), th = hud.Sub.CalcHeight(new GUIContent(text), w), ty = H - 62 - th;
                const float R = 44; float oy = ty - 66 - opts.Count * R; hud.Shade(new Rect(0, oy - 90, W, H - oy + 90), .78f);
                hud.Glyph(new Rect((W - w) * .5f, ty - 38 * NHSettings.Yazi, w, 32 * NHSettings.Yazi), (who == "Ceyhun" ? "E" : who).ToUpper(TR), hud.Sub, new Color(wc.r, wc.g, wc.b, a)); hud.Glyph(new Rect((W - w) * .5f, ty, w, th + 6), text, hud.Sub, new Color(1, 1, 1, a));
                float ow = 0; foreach (Opt o in opts) ow = Mathf.Max(ow, hud.Pick.CalcSize(new GUIContent(o.t)).x); float x = Mathf.Clamp((W - ow) * .5f, 90, Mathf.Max(90, W - 40 - ow)), oa = Mathf.Clamp01((openT - .1f) / .15f);
                Rect bar = new Rect(x - 14, oy + rowY * R + 2, ow + 130, R - 4); hud.GlowRow(bar, new Color(1, .86f, .25f, .34f * oa)); hud.Box(new Rect(bar.x, bar.y, 3, bar.height), new Color(1, .86f, .25f, oa)); hud.KeyCap(new Rect(bar.x - 44, bar.y + 4, 32, 32), "F", new Color(1, .86f, .25f, oa));
                for (int i = 0; i < opts.Count; i++) { float f = Mathf.Clamp01((openT - .1f - i * .05f) / .15f); hud.Glyph(new Rect(x + (1 - f) * 18, oy + i * R, ow + 30, R), opts[i].t, hud.Pick, i == sel ? new Color(1, .93f, .6f, f) : new Color(.9f, .97f, 1f, f)); }
            }
            GUI.matrix = m0;
        }
    }
}
