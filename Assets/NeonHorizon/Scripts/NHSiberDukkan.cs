using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Beş Çipçi: yer, fiyat, uzmanlık ve konuşma.</summary>
    public class NHCipci
    {
        public int no, variant, enCok; public string yol, ad, yer, ipucu, ilk, parasiz, dolu, yuksek; public string[] gel, takti, soktu, sohbet; public Vector2 km; public float kat; public NHYuva[] uzman; public NHCol isik, zemin; public bool tekne;
        /// <summary>km: harita koordinatı; tezgâh en yakın kaldırıma kurulur.</summary>
        public static readonly NHCipci[] Hepsi =
        {
            new NHCipci { no = 0, variant = 7, enCok = 3, ad = "Bobin Nazmi", yer = "Kadıköy, pasajın dibi", ipucu = "[E] Bobin Nazmi'ye görün", km = new Vector2(2.4073f, 3.5591f), kat = 1f, uzman = new[] { NHYuva.Isletim, NHYuva.Beyin }, isik = NHCol.Amber, zemin = NHCol.WoodDark,
                ilk = "Gel evladım, dikkat et, oradaki radyo çalışıyor. Ben kırk sene radyo tamir ettim. İnsan da radyo gibidir: önce toz alırsın, sonra sesi açılır.",
                gel = new[] { "Hoş geldin. Lehim kokusu dokunmaz inşallah.", "Yine mi sen? Çay demledim, otur, fişini de çıkarma.", "Kafanda cızırtı var mı? Yoksa radyodandır." },
                takti = new[] { "Oldu. Üç gün deterjan değdirme, bir de mıknatıstan uzak dur.", "Bak, temiz iş. İçinde bir vida arttı ama o benimdir." }, soktu = new[] { "Çıkardım. Poşete koydum, buzdolabına koyma.", "Yerinde yeller esecek biraz. Alışırsın." },
                sohbet = new[] { "Eskiden parazit dinlerdik, Moskova çıkardı. Şimdi parazit yok, ama kimse kimseyi de duymuyor.", "Holding malı takan çok. Abonelik bitince kolunu kaldıramıyor adam. Benim işimde abonelik yok, dua var.", "Hanım \"bırak şu işi\" diyor. Bırakırsam kim tamir edecek hanımın işitme cihazını?" },
                parasiz = "Evladım bu para radyonun düğmesini almaz.", dolu = "Dolusun. Bir prize kaç fiş takılır? Sen de prizsin.", yuksek = "O kademe bana gelmez, gelse de elim titrer. Bağdat'a sor." },
            new NHCipci { no = 1, variant = 8, enCok = 4, ad = "İğne Suna", yer = "Moda, dövme atölyesi", ipucu = "[E] İğne Suna'nın koltuğuna otur", km = new Vector2(2.3402f, 2.8763f), kat = 1.1f, uzman = new[] { NHYuva.Deri, NHYuva.Goz }, isik = NHCol.Magenta, zemin = NHCol.Purple,
                ilk = "Selam. Dövme mi, göz mü, yoksa ikisinin ortası mı? Acımaz demem. Acır. Ama hikâyesi olur.",
                gel = new[] { "Geç otur. Kedi kalkmaz, sen yanına sığ.", "Yine geldin, demek ilki güzel olmuş.", "Müziği sen seç, iğneyi ben." },
                takti = new[] { "Aynaya bak. Hayır, gülerek bak, ışığı öyle oturuyor.", "Bitti. Güneşe çıkarma, eski sevgiline göster." }, soktu = new[] { "Söktüm. İster misin izini kapatayım, yoksa hatıra mı kalsın?", "Pişmanlık da deriye dahil, merak etme." },
                sohbet = new[] { "Biri gelip eski kocasının adını sildirdi, yerine plaka yazdırdı. Araba daha sadıkmış.", "Moda'nın yarısının gözü benden. O yüzden herkes birbirini biraz pembe görür.", "Lara'yı tanır mısın? Duvarı boyar, ben insanı. Aynı iş, benimki terliyor." },
                parasiz = "Bakiye mahzun. Sonra gel, koltuk kaçmaz.", dolu = "Üstünde yer kalmadı canım. Bir şey çıkaralım ya da sinirlerini genişletelim.", yuksek = "Efsane iş bende yok. Olsa da kedi üstüne yatmıştır." },
            new NHCipci { no = 2, variant = 38, enCok = 3, ad = "Kaynakçı Haydar", yer = "Ümraniye, sanayi sitesi", ipucu = "[E] Haydar Usta'ya uğra", km = new Vector2(8.95f, 7.95f), kat = .82f, uzman = new[] { NHYuva.Kol, NHYuva.Bacak }, isik = NHCol.Orange, zemin = NHCol.Rust,
                ilk = "Hoş geldin birader. Burası oto sanayi gibi, tek farkı müşteri bağırıyor. Kol mu, bacak mı? İkisi birden olursa balans ayarı benden.",
                gel = new[] { "Kaldır bakalım kolunu. Hah, gıcırdıyor.", "Çırak! Beşe on anahtar! ...Sana değil birader, buyur.", "Ucuz olsun, sağlam olsun, bugün olsun. İkisini seç." },
                takti = new[] { "Tamamdır. Bin kilometrede bir getir, yağına bakarız.", "Vurdum bir punto, fil assan kopmaz." }, soktu = new[] { "Söktük. Hurdacıya verme, ben alırım.", "Hafifledin birader, tartıya çık sevin." },
                sohbet = new[] { "Fabrika kol takıyor işçiye, işten çıkarınca geri istiyor. Ben takarım, geri istemem. Helal kol.", "Geçen biri geldi, bacağı arabadan hızlı. Ehliyet sordular adama.", "Oğlan mühendis olacak. \"Baba kaynak yapma, lazer var\" diyor. Lazerin eli nasırlı mı?" },
                parasiz = "Birader veresiye defterini kapattım, yenisi de doldu.", dolu = "Şasi kaldırmaz. Yükü azaltacağız.", yuksek = "O malın kutusunu bile açtırmazlar bana. Üç kademe, namusumuzla." },
            new NHCipci { no = 3, variant = 27, enCok = 5, ad = "Op. Dr. Levent Sezen", yer = "Bağdat Caddesi, klinik", ipucu = "[E] Dr. Levent Sezen'in kliniği", km = new Vector2(5.75f, 1.40f), yol = "Bağdat Cad", kat = 1.35f, uzman = new[] { NHYuva.Govde, NHYuva.Beyin }, isik = NHCol.ColdWhite, zemin = NHCol.White,
                ilk = "Hoş geldiniz. Randevunuz yok, görüyorum. Sorun değil, bakışlarınızda bir aciliyet var. Ayakkabılara galoş rica edeyim.",
                gel = new[] { "Tekrar hoş geldiniz. Cildiniz dinlenmiş, implantınız değil.", "Suyunuzu nasıl alırsınız? Maden suyu, limon, sessizlik.", "Lütfen rahat olun. Faturayı en sona bırakıyoruz." },
                takti = new[] { "Kusursuz. Arkadaşlarınıza benden söz edebilirsiniz, fiyattan etmeyin.", "İşlem tamam. Üç gün spor yok, cadde yürüyüşü serbest." }, soktu = new[] { "Çıkardık. Hijyenik kutusu size hediyemiz.", "Sade bir tercih. Saygı duyuyorum, anlamıyorum." },
                sohbet = new[] { "Bir hastam köpeğine ikinci kalp istedi. Köpek razı, kasko değil.", "Abıhayat'ta çalıştım, on iki yıl. Ayrılırken bir gizlilik sözleşmesi imzaladım. Uzunca bir sözleşme.", "Efsane parçalar üretilmez efendim, denk gelinir. Bana biraz sık denk geliyor." },
                parasiz = "Taksit yapıyoruz, ama bu bakiyeyle taksidin taksidi gerekir.", dolu = "Tıbben mümkün değil. Hukuken hiç değil.", yuksek = "" },
            new NHCipci { no = 4, variant = 30, enCok = 5, ad = "Kaptan Zehra", yer = "Kalamış, bağlı tekne", ipucu = "[E] Kaptan Zehra'ya seslen", km = NHMapData.LM_KALAMIS_MARINA, kat = 1.12f, uzman = new[] { NHYuva.Govde, NHYuva.Isletim }, isik = NHCol.Teal, zemin = NHCol.Navy, tekne = true,
                ilk = "Bağır da duyayım, motor çalışıyor. Sen şu İlyas'ın oğlusun. Yürüyüşünden belli, karada yürürken bile dalga kolluyorsun. Gel, sandık açık.",
                gel = new[] { "Halatı at. Yok yok, kendini at, tezgâha.", "Sahil güvenlik sorarsa balık alıyorsun.", "Deniz sakin, elim de öyle. Hangisini takalım?" },
                takti = new[] { "Tamam. Tuzlu suya gir, iyi gelir. Doktorlar aksini der, onlar yüzme bilmez.", "Oturdu. Bir haftaya senin sanırsın." }, soktu = new[] { "Çıktı. Denize atma, balıklar akıllanıyor.", "Sandığa koydum. Nereden geldiğini sorma, nereye gittiğini de." },
                sohbet = new[] { "Baban bana bir pusula bırakmıştı, kuzeyi göstermez. Neyi gösterdiğini bulunca sana veririm.", "Kadırga'nın konteynerinden düşen mal, düşmüş maldır. Ben sadece eğilip alıyorum.", "Fırtınadan korkma evladım. Çarşaf gibi denizden kork." },
                parasiz = "Deniz veresiye vermez, ben hiç vermem.", dolu = "Fazla yük alırsan batarsın. Teknede de insanda da böyle.", yuksek = "" },
        };
        public bool Uzman(NHYuva y) => System.Array.IndexOf(uzman, y) >= 0;
        /// <summary>Kademe fiyatı: usta katsayısı, uzmanlıkta %12 indirim, Tercüman pazarlığı.</summary>
        public long Fiyat(NHSiberId id, int k) => Yuvarla(NHSiber.Fiyat(id, k) * (Uzman(NHSiber.Hepsi[(int)id].yuva) ? .88f : 1)); public long KapasiteFiyat => Yuvarla(NHSiber.SiradakiKapasite);
        private long Yuvarla(float f) => (long)(f * kat * (1 - NHSiber.Get(NHStat.Pazarlik)) / 50) * 50;
    }

    /// <summary>
    /// Çipçi ekranı: solda bedende yuvalar, sağda seçili yuvanın parçaları, altta ustanın sözü ve kapasite.
    /// Fare: tıkla. Klavye: WASD/ok, Space tak-sök, E al/yükselt, C sohbet, Esc çık. Kol: çubuk/yön tuşu, A, X, B.
    /// </summary>
    public class NHSiberDukkan : MonoBehaviour
    {
        public NHSiberSistem s; public bool Acik { get; private set; }
        private class Satir { public NHSiberId id; public string ad, kisa, soz, etki, yuk, al, tak; public bool alinir, kapasite; public int k; } private readonly Satir[] satir = new Satir[6]; private int satirN;
        private NHCipci c; private int yuva, sec; private bool liste, kirli; private Vector2 fare; private float acT, tekrarT, fiyatT; private string soz = "", cuzdan = "", kapYazi = ""; private int sozNo; private Texture2D beden; private GUIStyle sar, sozStil; private readonly string[] yuvaYazi = new string[7];
        // Yuvaların bedendeki yeri (0..1) ve etiket tarafı
        private static readonly Vector2[] Nokta = { new Vector2(.535f, .085f), new Vector2(.5f, .185f), new Vector2(.47f, .045f), new Vector2(.80f, .42f), new Vector2(.40f, .74f), new Vector2(.5f, .33f), new Vector2(.24f, .30f) }; private static readonly int[] Taraf = { 1, 1, -1, 1, -1, 1, -1 }; private static readonly float[] EtiketY = { .06f, .22f, .06f, .56f, .74f, .39f, .30f };
        /// <summary>Yuvalar arası gezinme sırası (yukarıdan aşağı).</summary>
        private static readonly int[] Gez = { 2, 0, 1, 6, 5, 3, 4 };

        private void Awake() { useGUILayout = false; enabled = false; for (int i = 0; i < satir.Length; i++) satir[i] = new Satir(); }
        private void OnDestroy() { if (beden != null) Destroy(beden); NHSiber.Degisti -= Kirlet; }
        private void Kirlet() => kirli = true;

        public void Ac(NHCipci usta)
        {
            if (Acik) return; c = usta; Acik = enabled = true; acT = 0; liste = false; sec = 0; yuva = (int)usta.uzman[0]; if (NHSiber.PoyrazAcik) NHSiber.GucBitir(); s.player.Frozen = true; NHInput.Lock(false); NHSiber.Degisti -= Kirlet; NHSiber.Degisti += Kirlet; if (beden == null) beden = Ciz();
            if (!NHSiber.Tanisti(c.no)) { NHSiber.Tanis(c.no); soz = c.ilk; } else soz = Soyle(c.gel); Yenile(); NHAudio.Play(NHAudio.Sfx.Click);
        }
        public void Kapat() { if (!Acik) return; Acik = enabled = false; NHSiber.Degisti -= Kirlet; s.player.Frozen = false; s.player.Hush = Time.frameCount; NHInput.Lock(true); NHAudio.Play(NHAudio.Sfx.Click); }
        private string Soyle(string[] a) => a[sozNo++ % a.Length];

        // ------------------------------------------------------------ VERİ
        private void Yenile()
        {
            kirli = false; cuzdan = "Cüzdan: " + NHSave.TL(NHSave.Money); kapYazi = "KAPASİTE  " + NHSiber.Kullanilan + " / " + NHSiber.Kapasite;
            for (int y = 0; y < 7; y++) { string a = ""; for (int q = 0; q < NHSiber.YuvaYer[y]; q++) { NHSiberId id = NHSiber.Yuvada((NHYuva)y, q); if (id != NHSiberId.Yok) a += (a.Length > 0 ? ", " : "") + NHSiber.Hepsi[(int)id].ad; } yuvaYazi[y] = a.Length > 0 ? a : "boş"; }
            satirN = 0; foreach (NHSiber.Parca p in NHSiber.Hepsi)
            {
                if ((int)p.yuva != yuva) continue; Satir r = satir[satirN++]; int k = NHSiber.Kademe(p.id), n = k + 1; r.id = p.id; r.k = k; r.kapasite = false; r.ad = p.ad + (k > 0 ? "  ·  " + NHSiber.KademeAd[k] : ""); r.kisa = p.kisa; r.soz = p.soz; r.yuk = "Yük " + NHSiber.Yuk(p.id, k); r.alinir = n <= 5 && n <= c.enCok; r.al = n > 5 ? "En üst" : n > c.enCok ? "Burada yok" : (k == 0 ? "AL  " : NHSiber.KademeAd[n] + "  ") + NHSave.TL(c.Fiyat(p.id, n)); r.tak = k == 0 ? "" : NHSiber.Takili(p.id) ? "SÖK" : "TAK"; r.etki = EtkiYaz(p, Mathf.Max(1, k), n <= 5 && k > 0);
            }
            Satir g = satir[satirN++]; int d = NHSiber.KapasiteDuzey; bool var = d < NHSiber.KapasiteEnCok; g.id = NHSiberId.Yok; g.kapasite = true; g.k = 0; g.ad = "Sinir genişletme  " + d + " / " + NHSiber.KapasiteEnCok; g.kisa = "Kapasiteyi kalıcı olarak " + NHSiber.KapasiteAdim + " artırır"; g.soz = "Omurgada yer açılır. İlk gece rüyada kendini priz sanabilirsin."; g.etki = "Yeni kapasite: " + (NHSiber.Kapasite + (var ? NHSiber.KapasiteAdim : 0)); g.yuk = ""; g.tak = ""; g.alinir = var; g.al = var ? "AÇ  " + NHSave.TL(c.KapasiteFiyat) : "En üst"; sec = Mathf.Clamp(sec, 0, satirN - 1);
        }
        private static readonly string[] StatAd = { "Hız", "Yüzme", "Zıplama", "Havada zıplama", "Zırh", "Can", "Yakın güç", "Şarjör süresi", "Tepme", "Dağılma", "Kritik", "Sessizlik", "Düşme hasarı", "Nefes", "Hack belleği", "Bellek dolumu", "Yükleme süresi", "Hack beklemesi", "Hack etkisi", "Hack direnci", "Tarama menzili", "Gece görüşü", "Gizlenme", "Pazarlık", "Saygı", "İkinci can" };
        private static string EtkiYaz(NHSiber.Parca p, int k, bool sonraki)
        {
            string o = ""; foreach (NHSiber.Etki e in p.e) { if (o.Length > 0) o += "    "; o += StatAd[(int)e.s] + " " + Deger(e, k); if (sonraki && e.adim != 0) o += " > " + Deger(e, k + 1); } return o;
        }
        private static string Deger(NHSiber.Etki e, int k)
        {
            float v = e.ilk + e.adim * (k - 1); string i = v > 0 ? "+" : ""; switch (e.s) { case NHStat.Can: case NHStat.HackBellek: case NHStat.HavaZipla: case NHStat.Itibar: case NHStat.IkinciHayat: return i + v.ToString("0"); case NHStat.TaramaMenzil: return i + v.ToString("0") + " m"; case NHStat.HackDolum: return i + v.ToString("0.00") + "/sn"; default: return i + Mathf.RoundToInt(v * 100) + "%"; }
        }

        // ------------------------------------------------------------ İŞLEM
        private void Al(int i)
        {
            Satir r = satir[i]; if (!r.alinir) { if (r.k < 5 && !r.kapasite && c.yuksek.Length > 0) soz = c.yuksek; Hayir(); return; } long f = r.kapasite ? c.KapasiteFiyat : c.Fiyat(r.id, r.k + 1); if (NHSave.Money < f) { soz = c.parasiz; Hayir(); return; } if (!NHSave.Pay(f)) return;
            if (r.kapasite) { NHSiber.KapasiteArtir(); soz = Soyle(c.takti); } else { bool ilk = r.k == 0; bool sigdi = NHSiber.Ver(r.id, r.k + 1); if (!sigdi) soz = c.dolu + " Parça sökülü duruyor."; else if (ilk && !NHSiber.Takili(r.id)) { if (YuvaBos()) Tak(r.id); else soz = NHSiber.YuvaYer[yuva] == 1 ? "Senindir. Tak dersen eskisi çıkar, bu oturur." : "Senindir. Takmak için önce yer açalım."; } else soz = Soyle(c.takti); } Yenile();
        }
        private bool YuvaBos() => NHSiber.Yuvada((NHYuva)yuva, NHSiber.YuvaYer[yuva] - 1) == NHSiberId.Yok;
        private void Tak(NHSiberId id) { switch (NHSiber.Tak(id)) { case NHSiber.Sonuc.Oldu: soz = Soyle(c.takti); NHAudio.Play(NHAudio.Sfx.Arrive, .6f, 1.5f); break; case NHSiber.Sonuc.KapasiteDolu: soz = c.dolu; Hayir(); break; default: soz = "Orada iki parça var. Birini sökelim, sonra bakarız."; Hayir(); break; } }
        private void TakSok(int i) { Satir r = satir[i]; if (r.kapasite || r.k == 0) { Al(i); return; } if (NHSiber.Takili(r.id)) { NHSiber.Sok(r.id); soz = Soyle(c.soktu); NHAudio.Play(NHAudio.Sfx.Door, .5f, 1.4f); } else Tak(r.id); Yenile(); }
        private static void Hayir() => NHAudio.Play(NHAudio.Sfx.Click, .6f, .55f);
        private void YuvaSec(int y) { if (y == yuva) return; yuva = y; sec = 0; Yenile(); NHAudio.Play(NHAudio.Sfx.Click, .25f, 1.5f); }

        /// <summary>Klavye ve kol. dt ölçeksiz.</summary>
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Satir");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            acT += dt; if (kirli) Yenile(); if (NHInput.Down(NHKey.Esc)) { Kapat(); return; } if (acT < .2f) return; if ( NHInput.Down(NHKey.X)) { if (liste) { liste = false; return; } Kapat(); return; }
            tekrarT -= dt; Vector2 m = NHSiberTus.Menu; if (m.sqrMagnitude < .2f) tekrarT = 0;
            else if (tekrarT <= 0)
            {
                tekrarT = .19f; if (Mathf.Abs(m.x) > Mathf.Abs(m.y)) { bool l = m.x > 0; if (l != liste) { liste = l; NHAudio.Play(NHAudio.Sfx.Click, .25f, 1.5f); } }
                else { int d = m.y > 0 ? -1 : 1; if (liste) { sec = (sec + d + satirN) % satirN; NHAudio.Play(NHAudio.Sfx.Click, .25f, 1.5f); } else YuvaSec(Gez[(System.Array.IndexOf(Gez, yuva) + d + 7) % 7]); }
            }
            if (NHInput.Down(NHKey.C)) soz = Soyle(c.sohbet); if (NHInput.Down(NHKey.Space)) { if (!liste) liste = true; else TakSok(sec); } else if (NHInput.Down(NHKey.E)) { if (!liste) liste = true; else Al(sec); }
        }

        // ------------------------------------------------------------ EKRAN
        private static readonly Color Soluk = new Color(.65f, .7f, .85f);
        private void OnGUI()
        {
            NHHud hud = s.hud; if (!Acik || hud == null || !hud.done || hud.hidden) return; hud.Styles(); GUI.depth = -5; if (sar == null) { sar = new GUIStyle(hud.Small) { wordWrap = true, alignment = TextAnchor.UpperLeft, fontStyle = FontStyle.Normal, fontSize = 16 }; sozStil = new GUIStyle(hud.Sub) { alignment = TextAnchor.UpperLeft, fontSize = 23 }; }
            float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k, X = Mathf.Max(0, (W - 1720) * .5f); const float H = 1080;
            hud.Box(new Rect(0, 0, W, H), new Color(.012f, .008f, .03f, .93f)); hud.Box(new Rect(0, 0, W, 4), NHHud.Mg); hud.Text(new Rect(X + 40, 26, 800, 50), c.ad, hud.Big, Color.white); hud.Text(new Rect(X + 40, 76, 800, 28), c.yer, hud.Mid, NHHud.Cy); hud.Text(new Rect(X + 1180, 34, 500, 34), cuzdan, hud.Mid, new Color(.5f, 1f, .6f));
            Beden(hud, new Rect(X + 215, 130, 370, 740)); Parcalar(hud, X + 830); Kap(hud, new Rect(X + 40, 890, 720, 16));
            hud.Box(new Rect(X + 40, 938, 4, 88), NHHud.Mg); hud.Text(new Rect(X + 60, 934, 1290, 96), soz, sozStil, new Color(1, .95f, .86f)); if (hud.Button(new Rect(X + 1370, 938, 150, 44), "SOHBET (C)")) soz = Soyle(c.sohbet); if (hud.Button(new Rect(X + 1532, 938, 150, 44), "ÇIK (Esc)")) { Kapat(); GUI.matrix = m0; return; }
            hud.Text(new Rect(X + 40, 1042, 1500, 26), NHSiberTus.KolBagli ? "Çubuk: gez    A: tak / sök    X: al / yükselt    B: geri" : "WASD: gez    Space: tak / sök    E: al / yükselt    C: sohbet    Esc: çık", hud.Small, Soluk); GUI.matrix = m0;
        }
        private void Kap(NHHud hud, Rect r)
        {
            float b = NHSiber.Kapasite, d = NHSiber.Kullanilan, ek = 0; if (liste) { Satir q = satir[sec]; if (!q.kapasite && !NHSiber.Takili(q.id)) { ek = NHSiber.Yuk(q.id, q.k); if (NHSiber.YuvaYer[yuva] == 1) { NHSiberId e = NHSiber.Yuvada((NHYuva)yuva); if (e != NHSiberId.Yok) ek -= NHSiber.Yuk(e, NHSiber.Kademe(e)); } } }
            hud.Box(r, new Color(1, 1, 1, .12f)); hud.Box(new Rect(r.x, r.y, r.width * Mathf.Clamp01(d / b), r.height), NHHud.Cy); if (ek > 0) hud.Box(new Rect(r.x + r.width * d / b, r.y, r.width * Mathf.Min(ek, b - d) / b, r.height), d + ek > b ? new Color(1, .2f, .2f, .8f) : new Color(1f, .86f, .25f, .7f)); hud.Text(new Rect(r.x, r.y + 17, 400, 26), kapYazi, hud.Small, d + ek > b ? new Color(1, .4f, .4f) : Color.white);
        }
        private void Beden(NHHud hud, Rect r)
        {
            Color g = GUI.color; GUI.color = new Color(.25f, .75f, .95f, .9f); GUI.DrawTexture(r, beden); GUI.color = g;
            for (int y = 0; y < 7; y++)
            {
                bool on = y == yuva, dolu = NHSiber.Yuvada((NHYuva)y) != NHSiberId.Yok; Vector2 p = new Vector2(r.x + Nokta[y].x * r.width, r.y + Nokta[y].y * r.height); Rect e = new Rect(Taraf[y] > 0 ? r.xMax + 20 : r.x - 195, r.y + EtiketY[y] * r.height - 28, 190, 58); Color c1 = on ? NHHud.Mg : dolu ? NHHud.Cy : new Color(.5f, .55f, .7f);
                float ex = Taraf[y] > 0 ? e.x : e.xMax, ey = e.center.y; hud.Box(new Rect(Mathf.Min(p.x, ex), ey - 1, Mathf.Abs(ex - p.x), 2), new Color(c1.r, c1.g, c1.b, .5f)); hud.Box(new Rect(p.x - 1, Mathf.Min(p.y, ey), 2, Mathf.Abs(p.y - ey)), new Color(c1.r, c1.g, c1.b, .5f)); float b = on ? 9 : 6; hud.Box(new Rect(p.x - b, p.y - b, b * 2, b * 2), c1); if (!dolu) hud.Box(new Rect(p.x - b + 3, p.y - b + 3, b * 2 - 6, b * 2 - 6), new Color(.02f, .015f, .05f, 1));
                hud.Box(e, on ? new Color(1f, .1f, .6f, liste ? .16f : .34f) : new Color(1, 1, 1, e.Contains(Event.current.mousePosition) ? .13f : .06f)); hud.Box(new Rect(e.x, e.y, 3, e.height), c1); hud.Text(new Rect(e.x + 12, e.y + 4, 176, 22), NHSiber.YuvaAd[y], hud.Small, c1); hud.Text(new Rect(e.x + 12, e.y + 28, 176, 24), yuvaYazi[y], hud.Small, dolu ? Color.white : Soluk); if (GUI.Button(e, GUIContent.none, GUIStyle.none)) { YuvaSec(y); liste = false; }
            }
        }
        private void Parcalar(NHHud hud, float x)
        {
            hud.Text(new Rect(x, 122, 500, 34), NHSiber.YuvaAd[yuva], hud.Mid, NHHud.Mg); if (c.Uzman((NHYuva)yuva)) hud.Text(new Rect(x + 330, 122, 520, 34), "Ustanın işi: %12 indirim", hud.Small, new Color(.5f, 1f, .6f)); Event ev = Event.current; const float R = 142; bool fareOynadi = ev.type == EventType.Repaint && (ev.mousePosition - fare).sqrMagnitude > 4; if (ev.type == EventType.Repaint) fare = ev.mousePosition;
            for (int i = 0; i < satirN; i++)
            {
                Satir q = satir[i]; Rect r = new Rect(x, 164 + i * (R + 6), 850, R); bool tak = !q.kapasite && NHSiber.Takili(q.id), on = liste && i == sec; if (fareOynadi && r.Contains(ev.mousePosition)) { sec = i; liste = true; }
                Color kr = q.kapasite ? NHHud.Cy : NHSiber.KademeRenk[q.k]; hud.Box(r, new Color(1, 1, 1, on ? .12f : .05f)); hud.Box(new Rect(r.x, r.y, 4, r.height), kr); if (on) hud.Box(new Rect(r.x, r.yMax - 2, r.width, 2), NHHud.Mg); hud.Text(new Rect(r.x + 18, r.y + 6, 560, 30), q.ad, hud.Mid, q.k > 0 || q.kapasite ? Color.white : Soluk); hud.Text(new Rect(r.x + 18, r.y + 34, 560, 24), q.kisa, hud.Small, NHHud.Cy); hud.Text(new Rect(r.x + 18, r.y + 60, 590, 46), q.soz, sar, new Color(.86f, .88f, .95f)); hud.Text(new Rect(r.x + 18, r.y + 110, 820, 26), q.etki, hud.Small, new Color(1f, .82f, .45f)); hud.Text(new Rect(r.xMax - 215, r.y + 8, 90, 24), q.yuk, hud.Small, Soluk); if (tak) hud.Text(new Rect(r.xMax - 110, r.y + 8, 100, 24), "TAKILI", hud.Small, NHHud.Cy);
                if (q.alinir) { if (hud.Button(new Rect(r.xMax - 226, r.y + 36, 212, 34), q.al)) { sec = i; Al(i); return; } } else hud.Text(new Rect(r.xMax - 226, r.y + 36, 212, 34), q.al, hud.Center, Color.gray); if (q.tak.Length > 0 && hud.Button(new Rect(r.xMax - 226, r.y + 74, 212, 34), q.tak)) { sec = i; TakSok(i); return; }
            }
        }
        /// <summary>Beden silueti: kapsüllerden mesafe alanı; içi soluk, kenarı parlak. Bir kez çizilir.</summary>
        private static Texture2D Ciz()
        {
            const int w = 185, h = 370; float[] q = { .5f, .10f, .5f, .13f, .062f, .5f, .17f, .5f, .23f, .036f, .40f, .27f, .60f, .27f, .062f, .5f, .30f, .5f, .40f, .115f, .5f, .40f, .5f, .52f, .098f, .355f, .275f, .285f, .42f, .042f, .285f, .42f, .22f, .55f, .034f, .215f, .56f, .20f, .60f, .030f, .645f, .275f, .715f, .42f, .042f, .715f, .42f, .78f, .55f, .034f, .785f, .56f, .80f, .60f, .030f, .44f, .54f, .415f, .73f, .062f, .415f, .73f, .40f, .92f, .042f, .40f, .945f, .375f, .96f, .032f, .56f, .54f, .585f, .73f, .062f, .585f, .73f, .60f, .92f, .042f, .60f, .945f, .625f, .96f, .032f }; Color32[] px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { Vector2 p = new Vector2((x + .5f) / w, (y + .5f) / h * 2); float d = 1; for (int i = 0; i < q.Length; i += 5) { Vector2 a = new Vector2(q[i], q[i + 1] * 2), b = new Vector2(q[i + 2], q[i + 3] * 2) - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, b) / Mathf.Max(1e-6f, b.sqrMagnitude)), e = (p - a - b * t).magnitude - q[i + 4], n = Mathf.Clamp01(.5f + .5f * (d - e) / .03f); d = Mathf.Lerp(d, e, n) - .03f * n * (1 - n); } float ic = Mathf.Clamp01(-d * w), kenar = Mathf.Clamp01(1 - Mathf.Abs(d) * w * .55f), hale = d > 0 ? Mathf.Exp(-d * 28) * .22f : 0, cizgi = y % 6 == 0 ? .07f : 0; px[(h - 1 - y) * w + x] = new Color(1, 1, 1, Mathf.Clamp01(ic * (.15f + cizgi) + kenar * .85f + hale)); }
            Texture2D T = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; T.SetPixels32(px); T.Apply(false, true); return T;
        }
    }
}
