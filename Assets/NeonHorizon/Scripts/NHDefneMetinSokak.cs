namespace NeonHorizon
{
    /// <summary>
    /// Sokaktaki insanlar: esnaf, taksici, balıkçı, öğrenci, emekli, beyaz yaka, Çipçi müşterisi... semte, gelire, saate, havaya göre.
    /// zengin: -1 emekçi semt, 0 orta, 1 varlıklı. itibar: bulunulan semtteki itibar.
    /// </summary>
    public static class NHDefneMetinSokak
    {
        public const string Metin = @"
// ================================================================ HER YERDE
# sok_taksici @sokak
Taksici: Boş bekliyorum kardeşim. Şoförsüzler hiç mola vermiyor, ben verince de müşteri geliyor. Denk gelemedik hayatla.
- Şoförsüze binen var mı hâlâ? {itibar+1} -> sok_taksi_binen
- Köprü yolu nasıl? -> sok_taksi_yol
- Hayırlı işler {itibar+1} -> son
  Sağ ol. Bak bu lafı makineye kimse söylemiyor, o yüzden bereketi yok onların.
# sok_taksi_binen
Taksici: Binen çok da ağlayan yok içinde. Benim takside en az üç kişi nişan attı, iki kişi barıştı. Makine peçete uzatmaz ki.
- Sen ne diyorsun ağlayana? {itibar+2} -> son
  “Hangi köprüden gidelim?” diyorum. Uzun yolu seçerse anlatmak istiyor, kısa yolu seçerse susuyorum.
- Taksimetre açık mı ağlarken? {itibar+1} -> son
  Açık tabii, dert benim değil. Ama son iki lirayı almam. İnsanlık.
# sok_taksi_yol
Taksici: Nasıl olsun, kırmızı. Harita “yirmi dakika” diyor. Harita benim yirmi beş yıldır orada oturduğumu bilmiyor.
- Kestirme yol biliyorsundur {itibar+1} -> son
  Bilirim ama söylemem. Söylersem yarın harita da öğrenir, elimde bir o kaldı.
- Denizden gideceğim ben {itibar+2} -> son
  Tekneci misin? Yakışır. Denizde de korna var mı? Yoksa hiç özenmiyorum.

# sok_ogrenci @sokak [saat>=8]
Öğrenci: Pardon, bir anket yapıyorum, bir dakikanızı alır. Yirmi dakika sürüyor aslında ama öyle deyince kimse durmuyor.
- Dürüstlüğün için sor bakalım {itibar+2} -> sok_ogr_soru
- Hangi bölüm? {itibar+1} -> sok_ogr_bolum
- Vaktim yok ama başarılar -> son
  Teşekkürler. Bunu da yazıyorum: “Kibar ret.” Grafikte ayrı renk.
# sok_ogr_soru
Öğrenci: Soru bir: Komşunuzun adını biliyor musunuz? Soru iki: Peki yönlendiricisinin adını?
- İkincisini biliyorum, utandım {itibar+2} -> son
  Herkes öyle diyor. Tezin sonucu şimdiden belli de hocam “örneklem büyüsün” diyor.
- Komşularım martı, hepsini tanırım {itibar+2} -> son
  “Diğer” kutucuğunu ilk defa işaretliyorum, çok heyecanlandım.
# sok_ogr_bolum
Öğrenci: Şehir plancılığı. Hocamız ilk ders “bu şehir planlanmaz, onunla anlaşılır” dedi. Dört yıldır anlaşmaya çalışıyorum.
- Anlaşabildin mi? {itibar+1} -> son
  Kaldırımla anlaştık. Kavşakla görüşmeler sürüyor.
- İş var mı sonunda? -> son
  Var, dört şirket. Yok, dört şirket. İkisi de aynı cümle, dikkat ettiniz mi?

# sok_ogr_aksam @sokak [saat>=18]
Öğrenci: Abi, bir şey soracağım. Sınav haftası üçümüz bir odada kalıyoruz, ısıtıcı bozuldu. Tamirci bilir misin, ucuzundan?
- Kerem diye biri var, söyle “C yolladı” {itibar+4,kerem+1,sok_isitici} -> son
  “C yolladı.” Şifre gibi, çok havalı. Allah razı olsun abi.
- Al, yenisini alın {para-900,itibar+6} -> son
  Olmaz... Yani olur ama borç yazıyorum. Mezun olunca şantiyene bedava proje çizerim.
- Kalın giyinin {itibar-1} -> son
  Üç kat giydik zaten. Dördüncü katta kalem tutamıyoruz.

# sok_emekli @sokak [saat>=9]
Emekli öğretmen: Otuz dört yıl sınıfa girdim. Şimdi bankta oturuyorum, güvercinler dağınık oturuyor, içim gidiyor, “sıraya geçin” diyeceğim.
- Ne öğretirdiniz? {itibar+2} -> sok_emekli_ders
- Güvercinler dinliyor mu? {itibar+1} -> son
  Sizin kuşaktan daha iyi dinliyorlar, alınma. Teneffüste de simit istiyorlar.
- Elinizden öperim hocam {itibar+3} -> son
  Sağ ol evladım. Bak, sırtını dik tut. Şimdi oldu.
# sok_emekli_ders
Emekli öğretmen: Tarih. Son senemde bir çocuk sordu: “Hocam bunları kulağımızdaki şey zaten biliyor, biz niye öğreniyoruz?”
- Ne cevap verdiniz? {itibar+2} -> sok_emekli_cevap
- Haklı bir soruymuş -> sok_emekli_cevap
# sok_emekli_cevap
Emekli öğretmen: “O biliyor ama umurunda değil. Senin umurunda olsun diye.” Geçen gün o çocuk aradı, öğretmen olmuş.
- Sınıfı kazanmışsınız {itibar+3} -> son
  Bir kişi yeter evladım. Bir kişi hep yeter.
- Tüylerim diken diken oldu {itibar+2} -> son
  Olsun. Tüy de bir işe yarasın.

# sok_kurye @sokak
Kurye: Abi şu binanın girişi nerede? Uygulama “kapıdasınız” diyor, önümde duvar var, duvarda da bana gülen bir kedi resmi.
- Arka sokaktan, mavi kapı {itibar+2} -> son
  Vay, yaşa! Dört dakikam kalmıştı. Üç. Koşuyorum!
- Kedi Lara'nın işi olabilir {itibar+1,lara+1} -> son
  Kimse o, eline sağlık. On beş dakikadır en iyi arkadaşım bu kedi.
- Çorba soğumasın, camdan seslen {itibar+2} -> son
  “Çorbaaa!” Bak, üç pencere birden açıldı. Şimdi sorun hangisi olduğu.

# sok_seyyar @sokak [saat>=16]
Kestaneci: Kestane kebap, yemesi sevap! Tezgâh plazma ama kestane kestane. Üç nesildir aynı maşa.
- Yüz gram ver ustam {para-80,itibar+3} -> son
  Buyur, içine iki tane fazladan attım. Biri yolda, biri düşünürken.
- Maşanın hikâyesi ne? {itibar+3} -> sok_masa
- Kokusu bütün sokağı doldurmuş {itibar+1} -> son
  Reklam panosu tutamadım, kokuyu saldım. Belediye kokuya ruhsat sormuyor daha.
# sok_masa
Kestaneci: Dedemin. Kar bastıran bir gece bu maşayla kapı açmış, içeride bir aile donmak üzereymiş. Ondan beri evde duvara asardık, ben indirdim.
- İyi ki indirmişsin {itibar+3} -> son
  Çalışsın istedim. Duvarda duran hatıra yaşlanıyor, elde duran genç kalıyor.
- O aile ne olmuş? {itibar+3} -> son
  O evin küçük kızı büyümüş, babamla evlenmiş. Anam olur. Yani maşa olmasa ben de yokum.

# sok_gece_isci @sokak [saat>=23|saat<6]
Gece bekçisi: Bu saatte yürüyen üç çeşit insan var: âşık, dertli, bir de tuvalete kalkıp anahtarı içeride unutan. Sen hangisisin?
- Biraz birincisi {itibar+2} -> son
  Allah kavuştursun. Bak düdük çalarım sana, romantik olsun. Hafiften.
- İkincisi galiba {itibar+3} -> sok_gece_dert
- Üçüncüsü olsam üstümde terlik olurdu {itibar+2} -> son
  Geçen gece takım elbiseli biri terlikliydi, hüküm vermiyorum artık.
# sok_gece_dert
Gece bekçisi: Gece bir derdi üçe katlar, sabah ikiye böler. Hesap ortada, sabaha kadar karar verme.
- Tecrübeyle sabit gibi {itibar+2} -> son
  Yirmi iki yıl gece çalıştım. Bu sokakta ağlayan her lambanın sırrı bende.
- Sana kim bakıyor peki? {itibar+4} -> son
  ... Kimse sormamıştı. Karım bakıyor. Termosun altına not koyuyor her gece. Bak, bugünkü: “Şapkanı tak.”

# sok_yagmur @sokak [yagmur]
Şemsiyeci: Şemsiye var! Akıllısı var, akılsızı var. Akıllısı yağmuru önceden söylüyor, akılsızı açılıyor. Hangisi?
- Akılsızı ver {para-150,itibar+2} -> son
  Doğru seçim. Akıllısı dün “güneşli” dedi, altında ıslandım.
- Bana bir şey olmaz -> son
  Bunu diyen herkes yarın burada, hapşırarak. Yerim belli.
- Sen niye ıslanıyorsun peki? {itibar+2} -> son
  Terzi kendi söküğünü dikemezmiş. Hem ıslak satıcıdan daha çok alıyorlar, meslek sırrı.

# sok_tanidik @sokak [itibar>=15]
Mahalleli: Sen şu bizim semtte iyiliği konuşulan değil misin? Bakkal anlattı, çay senden para almasın diye tembih etmiş.
- Abartıyorlar {itibar+1} -> sok_tanidik_iste
- Bir ihtiyacınız var mı? {itibar+3} -> sok_tanidik_iste
# sok_tanidik_iste
Mahalleli: Bir ricamız var aslında. Köşedeki çeşmeyi onaracağız, para topluyoruz. Zorunda değilsin, haberin olsun dedik.
- Benden de olsun {para-1000,itibar+8,cesme} -> son
  Hay Allah razı olsun! Adını yazalım mı? Yazmayalım mı? Peki, “bir komşu” yazarız.
- Paraya değil işe gelirim {itibar+5,cesme} -> son
  Daha iyi! Cumartesi sabah, kürek bizden. Çay sınırsız, börek sınırlı.
- Bu sefer olmaz {itibar-1} -> son
  Canın sağ olsun. Çeşme akınca yine gel, su bedava.
# sok_cesme @sokak! [cesme,itibar>=10]
Mahalleli: Çeşme aktı! İlk bardağı bir çocuk içti, “soğuk” dedi, hepimiz alkışladık. Çeşmenin üstüne küçük bir martı kabartması yaptılar.
- Benden bir şey koymayın demiştim {itibar+2} -> son
  Koymadık ki. Martı kendisi geldi. Ustanın lafı bu, bana değil.
- Bir bardak içeyim {itibar+3} -> son
  Buyur. Yavaş iç, dişe vuruyor. Elli yıldır böyle su akmamıştı burada.

# sok_kotu @sokak [itibar<=-5]
Esnaf: Kusura bakma, tezgâhı topluyorum. Sen gelince ortalık karışıyor, camım yeni takıldı daha.
- Zararını karşılayayım {para-750,itibar+8} -> son
  ... Bunu beklemiyordum. Tamam. İnsan hata yapar. Bir çay koyayım bari.
- Kimseye zararım yok {itibar-1} -> son
  Olmasın. Cam da olmasın diye dua ediyor.
- Haklısın, geçiyorum {itibar+2} -> son
  Geç. Bir daha sakin gel, sakin gelene kapımız açık.

# sok_konusan @sokak
Telefonla konuşan: Yok anne, yedim. Yedim diyorum. Şu an yanımda biri var, sor istersen! Pardon, anneme yemek yediğimi söyler misiniz?
- Yedi teyzeciğim, iki tabak {itibar+3} -> son
  “Kim o, sesi terbiyeli” diyor. Hayatımı kurtardınız, sağ olun!
- Yemedi teyze, solgun {itibar+2} -> son
  Yandım! Akşama dört saat köfte tarifi dinleyeceğim. Ama haklısınız, yemedim.
- Beni karıştırma {itibar-1} -> son
  “Beni karıştırma diyor anne.” “Haklı” diyor annem. Neyse.

# sok_muzik @sokak [saat>=17]
Sokak kemancısı: İstek alıyorum. Ama uyarayım, bildiğim beş parça var, üçü aynı parçanın farklı hızı.
- En yavaşını çal {para-50,itibar+3} -> son
  ~ Keman bir sokağı susturacak kadar alçak sesle başlıyor. Bitince kimse hemen yürümüyor.
- En hızlısını çal {para-50,itibar+3} -> son
  ~ İki çocuk dans etmeye başlıyor, bir teyze poşetiyle tempo tutuyor. Üç dakikalık düğün.
- Defne'nin dükkânında çalsana [def_tanis] {itibar+2,defne+3,kemanci} -> son
  Cızırtı mı? Önünden geçip içeri giremiyordum utancımdan. Gideceğim, söz.
- Kolay gelsin, dinleyip geçeyim -> son
  ~ Başıyla selam veriyor. Yay telin üstünde, sokak bir anlığına yavaşlıyor.
# def_kemanci @defne! [kemanci]
Defne: Bir kemancı geldi, “beni bir kaptan yolladı” dedi. Cuma akşamları çalacak. Dükkân doldu, bardak yetmedi!
- Beşinci parçayı öğrenmiş mi? {defne+3} -> son
  Altıncıyı bile! Altıncı da birincinin tersten çalınmışı ama olsun.
- Bardak getireyim mi? {defne+2} -> son
  Getir! Kerem kavanozdan içiyor şu an, “moda” diyor. Moda'dayız, haklı.

# sok_cocuk @sokak [saat>=9,saat<20]
Çocuk: Abi, sen gerçek kaptan mısın? Arkadaşım “değildir” diyor, üç bilyesine iddiaya girdik.
- Gerçek kaptanım, tekne babamın {itibar+3} -> son
  Kazandım! Üç bilye! Bir gün bizi de gezdirir misin? Annem izin verirse, onu da gezdir.
- Bilyenin birini isterim {itibar+3} -> son
  Tamam ama mavisi olmaz, maviyi kimseye vermem. Al bu yeşil. İyi bak.
- Kaptan değilim, tayfayım {itibar+2} -> son
  Tayfa daha havalı! Kaptan sadece bakıyor, tayfa iş yapıyor.

# sok_cocuk_kedi @sokak [saat>=9,saat<20]
Çocuk: Şşt, yavaş yürü! Şu arabanın altında kedi var, yavruları uyuyor. Ben nöbetçiyim.
- Nöbeti devralayım mı? {itibar+3} -> son
  Olmaz, sen büyüksün, ayak sesin çok. Ama yarın mama getirirsen seni yedek nöbetçi yazarım.
- Kaç yavru var? {itibar+2} -> son
  Dört! Birinin adı Pil, çünkü hiç bitmiyor. Ötekiler daha isim beğenmedi.

# sok_cocuk_robot @sokak [saat>=9,saat<20]
Çocuk: Robotumu ben yaptım! Bir kolu tost makinesinden. Selam verince ekmek kokuyor.
- Adı ne? {itibar+2} -> son
  Kıtır. Ablam “Tostçu” diyor ama o buna alınıyor. Yani bence alınıyor.
- Başka ne yapabiliyor? {itibar+3} -> son
  Düz yürüyor. Duvara kadar. Sonra düşünüyor. Dedem “bazı insanlar da öyle” dedi.

# sok_cocuk_sek @sokak [saat>=9,saat<20]
Çocuk: Burası lav, burası timsah, şurası da güvenli. Sen şu an timsahın üstünde duruyorsun.
- Güvenliye zıpla {itibar+3} -> son
  Oldu! Büyükler genelde lava basıyor. Sende iş var.
- Timsahla konuşup anlaş {itibar+3} -> son
  Bu hiç aklıma gelmemişti! Tamam, artık timsah bizden. Lav hâlâ lav ama.

# sok_cocuk_odev @sokak [saat>=14,saat<20]
Çocuk: Öğretmen “gelecekte ne olmak istiyorsun” diye sordu. Ben “uykusunu almış” yazdım. Kabul etmedi.
- Bence en iyi cevap o {itibar+2} -> son
  Annem de öyle dedi, sonra bir iç çekti. Şimdi alta “bir de astronot” yazdım.
- Bir de sevdiğin işi yaz {itibar+3} -> son
  Dondurmacıların tadına bakan biri var mı? Varsa onu yazacağım. Yoksa ben kurarım.

# sok_cocuk_ucurtma @sokak [saat>=9,saat<19]
Çocuk: Uçurtmam bir teslimat dronuna takıldı. Şimdi Üsküdar'da bir yerde pizza dağıtıyor.
- Yenisini birlikte yaparız {itibar+3} -> son
  Çıtası benden, ipi senden! Kuyruğuna “bu bir uçurtmadır” yazacağız, dronlar okusun.
- Al, yenisine katkım olsun {para-100,itibar+4} -> son
  Teşekkür ederim! Önce anneme göstereceğim, “kimden aldın” diye soruyor. Adını da söyleyeyim mi?

# sok_cocuk_dis @sokak [saat>=9,saat<20]
Çocuk: Bak, dişim düştü! Yerine titanyum istedim. Dişçi “önce kendi dişin çıksın” dedi. Sıkıcı.
- Kendi dişin daha havalı {itibar+2} -> son
  Öyle mi? Tamam, bekleriz. Bu arada pipeti dişimin boşluğundan içiyorum, onu yetişkinler yapamaz.
- Düşeni ne yaptın? {itibar+2} -> son
  Çatıya attım. Karga aldı. Şimdi mahallede dişli bir karga var, haberiniz olsun.

# sok_cocuk_vapur @sokak [saat>=9,saat<20]
Çocuk: Vapurda martıya simit attım, simidi geri attı! Gerçekten! Kimse inanmıyor.
- Ben inanıyorum {itibar+3} -> son
  Sonunda! Bir kişi daha bulursam üç kişi oluyoruz. Üç kişi olunca gerçek sayılıyor.
- Belki bayattı {itibar+2} -> son
  Bayattı... Ama ince davranmış, “istemem” demek yerine geri verdi. Kibar martı.

# sok_cocuk_gizli @sokak [saat>=9,saat<20]
Çocuk: Gizli kulübümüz var. Yerini söyleyemem. Ama şu mavi kapının arkasında.
- Duymamış olayım {itibar+3} -> son
  İşte bu yüzden seni üye yapabiliriz! Aidat iki bisküvi. Çikolatalı olursa başkan yardımcısı bile olursun.
- Kaç kişisiniz? {itibar+2} -> son
  Üç kişi ve bir kaplumbağa. Oylamada kaplumbağa hep çekimser, o yüzden kararlar uzun sürüyor.

# sok_cocuk_yagmur @sokak [saat>=9,saat<20]
Çocuk: Su birikintisinde neon tabelayı ters okudum. Yeni bir dil buldum!
- Bana bir kelime öğret {itibar+3} -> son
  “Evhak.” Yani kahve. Teyzeme öyle dedim, yine de çay verdi.
- Peki adım ters nasıl olur? {itibar+2} -> son
  Dur, düşüneyim... Senin adın düzken bile havalı. Tersini akşama çalışırım.

# sok_cocuk_top @sokak [saat>=9,saat<20]
Çocuk: Maçta kaleci lazım! Bizimkini annesi çağırdı. Yemekte köfte varmış, gelmez artık.
- Bir şut tutarım {itibar+4} -> son
  Tuttun! Tamam, iki bacağının arasından geçti ama tuttun sayıyoruz. Misafir hakkı.
- Köfteye karşı şansınız yok {itibar+2} -> son
  Biliyoruz... Biz de maçı köfte arası diye durdurduk. Beşte ikinci yarı.

# sok_evlilik @sokak [saat>=12]
Damat adayı: Pardon, bu kravat bu gömleğe oldu mu? Kız istemeye gidiyorum, çikolatayı da takside unuttum.
- Kravatı çıkar, rahat ol {itibar+2} -> son
  Çıkardım. Oh! Nefes alıyormuşum. Tamam, şimdi sadece korkuyorum.
- Al bununla çikolata yetiştir {para-300,itibar+5} -> son
  Abi sen kimsin ya? Düğüne geliyorsun, konuşma bitti. Adını söyle, masa ayıracağım!
- Kahve tuzlu gelirse yüzünü buruşturma {itibar+3} -> son
  Antrenman yapıyorum bir haftadır. Sabah çayıma tuz attım, annem doktora götürecekti.

# sok_kapici @sokak [saat<12]
Apartman görevlisi: On iki katın ekmeğini dağıttım. Robot da dağıtabilir ama robot kapıyı çalınca Müzeyyen Hanım açmıyor.
- Seninle iki çift laf ediyordur {itibar+2} -> son
  Her sabah aynı laf: “Hava nasıl?” Pencere var evde. Laf olsun diye soruyor, ben de laf olsun diye anlatıyorum.
- On iki kat merdiven mi? {itibar+2} -> son
  Asansör var da orada kimseyle karşılaşmıyorsun. Merdiven haber ajansı gibi.

// ================================================================ EMEKÇİ SEMTLER
# sok_tekstil @sokak [zengin=-1]
Tekstil işçisi: Vardiyadan çıktım. Bugün bin iki yüz fermuar diktim. Sokakta gördüğüm her montun önüne bakıyorum artık.
- Benimkini de siz mi diktiniz? {itibar+2} -> son
  Dur... Dikiş çift. Bizim Nurhan'ın eli bu! Yarın söyleyeceğim, sevinir.
- Kaça çalışıyorsunuz? {itibar+2} -> sok_tekstil_para
- Dinlenin biraz {itibar+1} -> son
  Evde de iş var ama o iş benim işim. Farkı büyük.
# sok_tekstil_para
Tekstil işçisi: Bin iki yüz fermuar, bir mont parası etmiyor. Hesabı yaptık, sonra hesabı yapan arkadaşı başka bölüme aldılar.
- Birlikte durun {itibar+4} -> son
  Duruyoruz. Öğle arasında hep beraber yiyoruz artık. Küçük görünür ama eskiden on dakikamız ayrı ayrıydı.
- Böyle gelmiş böyle gider {itibar-2} -> son
  Gitmesin diye konuşuyoruz işte kardeşim. Neyse, iyi akşamlar.

# sok_umr_bakkal @sokak [semt=UMRANIYE|semt=FIKIRTEPE|semt=ICERENKOY]
Bakkal: Gel gel, içeri bak, gerçek domates geldi. Bahçeden. Şekli bozuk, tadı düzgün, insan gibi.
- İki kilo tart {para-180,itibar+4} -> son
  Al. İçine bir de biber koydum, yalnız kalmasın domates.
- Veresiye defteri duruyor mu? {itibar+2} -> sok_defter
- Marketler sizi zorluyor mu? {itibar+2} -> son
  Zorluyor. Ama market kimsenin evinin anahtarını saklamıyor. Bende on dört anahtar var, hepsinin hikâyesi ayrı.
# sok_defter
Bakkal: Duruyor. Üçüncü cilt. Uygulamaya geçir dediler, uygulama “ödeyemeyecek” dediğine satmıyor. Defter öyle bir şey demiyor.
- En eski borcu ben kapatayım {para-1500,itibar+10,defter} -> son
  Kimin olduğunu söylemem, sen de sorma. Ama bu akşam bir evde ışık daha rahat yanacak. Berhudar ol.
- Defter iyi ki var {itibar+2} -> son
  Var tabii. Kapağı da dedemin gömlek kumaşı, bak, çizgili.

# sok_fikir @sokak [semt=FIKIRTEPE]
Fikirtepeli: Şu boşluğu görüyor musun, iki kulenin arası? Orası bizim evdi. Dördüncü kat, solda. Şimdi sol taraf komple rüzgâr.
- Neler kaldı aklında? {itibar+3} -> sok_fikir_ev
- Parasını verdiler mi bari? {itibar+1} -> son
  Verdiler. Para bitti, sol taraf hâlâ rüzgâr.
- Bir arkadaşım bunları kaydediyor {itibar+3,lara+2} -> son
  Mavi saçlı kız mı? Tanıyorum onu! Annem ona sarma verdi. Bize “anlatın” diyen ilk kişiydi.
# sok_fikir_ev
Fikirtepeli: Mutfağın karosunda bir çatlak. Annem onu “Kızılırmak” diye anlatırdı bize, coğrafyayı oradan öğrendim.
- Güzel anneymiş {itibar+3} -> son
  Hâlâ öyle. Yeni evde karo dümdüz, “bu evde ırmak yok” diyor.
- Çatlak bile özleniyor demek {itibar+2} -> son
  En çok o özleniyor. Sağlam yerleri hatırlamıyorum bile.

# sok_umr_usta @sokak [semt=UMRANIYE|semt=OTO_SANAYI,saat>=8,saat<20]
Sanayi ustası: Kaportadan anlar mısın? Yok? Güzel, anlayan gelince fiyatı tartışıyor. Ne lazım?
- Bir arkadaş için eski parça bakıyorum {itibar+1,kerem+1} -> son
  Kerem mi? Bütün sanayi onu tanır. Borcu yok, alacağı var, onu da istemeye utanıyor. Söyle, sandığı ayırdım.
- Şirket arabası da geliyor mu? {itibar+2} -> sok_umr_sirket
- Selam verip geçiyordum {itibar+2} -> son
  Aleykümselam! Selam bedava, çay da. Otur, tabure yağlı ama alışırsın.
# sok_umr_sirket
Sanayi ustası: Geliyor. Kaputu açınca “yetkisiz müdahale” diye bağırıyor. Ben de “sus” diyorum. Yarısı susuyor, inan.
- Öbür yarısı? {itibar+1} -> son
  Öbür yarısını battaniyeyle örtüyoruz. Papağan taktiği. Baba mesleği, incelik ister.
- Garantisi bozulmuyor mu? -> son
  Bozuluyor. Ama yürüyor. Garantili duran arabadan iyidir.

# sok_umr_genc @sokak [zengin=-1,saat>=15]
Mahalle genci: Kardeş, bir fikir lazım. Bana Yatağan'dan iş teklifi geldi. Üniforma, maaş, sigorta. Mahalle “alma” diyor, buzdolabı “al” diyor.
- Buzdolabını dinle {itibar+1,genc=1} -> son
  Annem de sessizce öyle diyor. Tamam. Ama mahalleye karşı görev verirlerse çıkarım, bu da sana sözüm.
- Mahalleyi dinle {itibar+2,genc=2} -> sok_genc_is
- İkisi de haklı, zor iş {itibar+2} -> son
  Zor iş, evet. Sen de çözemedin, rahatladım vallahi.
# sok_genc_is
Mahalle genci: Dinleyeyim de mahalle maaş vermiyor abi. Başka bir kapı biliyor musun?
- Bostancı'da Kerem'e uğra, çırak arıyor {itibar+4,kerem+2} -> son
  Motor sökmeyi severim ben! Takması biraz... Öğrenirim. Yarın sabah oradayım.
- İskelede Rıza Reis'e sor {itibar+3} -> son
  Balık mı? Deniz tutuyor beni ama aç kalmak daha çok tutuyor. Gideceğim.
- Bilmiyorum, kolay gelsin {itibar-1} -> son
  Eyvallah. Dinledin ya, o da bir şey.

# sok_umr_teyze @sokak [zengin=-1]
Teyze: Oğlum, şu ekranda ne yazıyor, okuyamıyorum. “Randevunuz onaylandı” mı diyor, “iptal” mi?
- Onaylandı, yarın dokuzda {itibar+3} -> sok_teyze_sag
- Gelin beraber bakalım {itibar+4} -> sok_teyze_sag
- Acelem var teyze {itibar-2} -> son
  Olsun yavrum. Birine sorarım. Allah işini rast getirsin.
# sok_teyze_sag
Teyze: Oh, şükür. Üç aydır bekliyorum. Kızım “gözüne çip taktır” diyor. Oğlum, ben gözüme gözlük bile yakıştıramadım.
- Gözlük size çok yakışır {itibar+3} -> son
  Hınzır! Al bu mandalinayı. Al dedim, geri çevrilmez.
- Randevuya götüreyim isterseniz {itibar+6} -> son
  Ay yok, komşunun kızı götürecek. Ama sormanı akşam herkese anlatacağım. Adın ne senin?

// ================================================================ VARLIKLI SEMTLER
# sok_beyaz @sokak [zengin=1,saat>=8,saat<21]
Beyaz yaka: Toplantıdan kaçtım. “Mikrofonum bozuk” dedim. Şu an orada benim yerime yapay ben konuşuyor, benden daha hevesli.
- Fark eden olmadı mı? {itibar+1} -> sok_beyaz_fark
- Sahile in, ayakkabını çıkar {itibar+2} -> son
  Çorabımla kuma bastım en son sekiz yaşında. Biliyor musun... Tamam, iniyorum.
- Zor hayat {itibar-1} -> son
  Dalga geçtiğini anladım. Haklısın da, ama yine de biraz zor.
# sok_beyaz_fark
Beyaz yaka: Müdürüm mesaj atmış: “Bugün çok iyisin.” İki yıldır ilk defa. Makineyi mi kıskanayım, terfi mi isteyeyim?
- Terfiyi iste, makineye pay ver {itibar+2} -> son
  Yüzde on? Elektriğini ödüyorum zaten. Yüzde beş.
- İstifa et {itibar+1,istifa} -> son
  Bunu her gün içimden diyorum. İlk defa bir başkası dedi. Garip, daha gerçek duyuldu.
- Belki müdür de yapaydır {itibar+3} -> son
  ... Bir dakika. Hiç göz kırpmıyor o adam. Bir dakika!

# sok_kalamis @sokak [semt=KALAMIS|semt=KIZILTOPRAK|semt=FENERBAHCE]
Yat sahibi: Şu ahşap tekne sizin mi? İlyas Kaptan yazıyor kıçında. Bütün marinada boyası dökülen bir o var, bir de o güzel duruyor.
- Babamın adı {itibar+3} -> sok_kalamis_baba
- Satılık değil, sormadan söyleyeyim {itibar+2} -> son
  Sormayacaktım. Yani soracaktım ama şimdi utandım.
- Boyasını bu bahar yapacağım {itibar+1} -> son
  Yapma. Ben teknemi her yıl boyatıyorum, hiçbir yılını hatırlamıyorum.
# sok_kalamis_baba
Yat sahibi: Hatırlıyorum onu. Acemiyken halatımı yanlış bağlamıştım, gece fırtınada kalkıp düzeltmiş. Sabah “kediler oynamış” dedi.
- Tam ona göre bir laf {itibar+4,ilyas_iz} -> son
  Teşekkür edemedim hiç. Size edeyim. Bir şey lazım olursa D iskelesi, on dört numara.
- Bunu bilmiyordum {itibar+4,ilyas_iz} -> son
  İyi insanlar anlatmaz, başkasından duyarsınız. On altı yıl gecikti, kusura bakmayın.

# sok_cadde @sokak [semt=CIFTEHAVUZLAR|semt=SUADIYE|semt=ERENKOY|semt=CADDEBOSTAN]
Butik sahibi: Vitrindeki manken bana sabah “günaydın” dedi. Ben kurmadım onu. Üreticiyi aradım, “size alışmış” dediler.
- Siz de ona günaydın deyin {itibar+2} -> son
  Diyorum zaten. Bugün kazağımı beğenmedi, onu da söyledi. Haklıydı.
- Fişini çekin {itibar+1} -> son
  Çektim, pilden bakıyor. Çok kırgın bakıyor, geri taktım.
- Satışa etkisi var mı? -> son
  Yüzde otuz arttı. İnsanlar iltifata gelirmiş, kazağa değil.

# sok_cadde_yasli @sokak [zengin=1,saat>=10]
Eski semt sakini: Ben buranın bahçeli hâlini bilirim. Şu gökdelenin yerinde bir incir ağacı vardı. Düşen inciri paylaşamazdık, şimdi kat paylaşamıyorlar.
- İncir ne oldu? {itibar+3} -> sok_incir
- Şehir büyüyor işte {itibar-1} -> son
  Büyüyor evladım. Biz küçülüyoruz, denk geliyor.
- Siz yine de buradasınız {itibar+3} -> son
  Buradayım. İnadımdan. İnat da bir çeşit kök.
# sok_incir
Eski semt sakini: Bir dalını kestim, saksıya diktim. Yedinci katta, balkonda. Geçen yaz üç incir verdi. Biri martının, biri komşunun, biri benim.
- Bir dal da ben isterim {itibar+4,incir} -> son
  Baharda gel, vereyim. Teknede mi büyüteceksin? İncir tuza dayanır, inatçıdır, bana benzer.
- Martıya da pay vermişsiniz {itibar+3} -> son
  Vermedim, aldı. Ama usulüyle aldı, itiraz edemedim.

# sok_spor @sokak [semt=CADDEBOSTAN|semt=SUADIYE|semt=BOSTANCI|semt=FENERBAHCE,saat<22]
Sahil koşucusu: Bacaklarım Çekirge Tier 2. Günde kırk kilometre koşuyorum. Yorulmuyorum. Sorun da bu, artık koştuğumu anlamıyorum.
- Kapatıp yürümeyi dene {itibar+3} -> son
  Kapattım. Ah... Dizim! Dizim ağrıyor! Ne kadar özlemişim, ha ha!
- Nereye koşuyorsun ki? {itibar+2} -> son
  Bostancı'ya. Oradan geri. Şimdi sen sorunca biraz anlamsız geldi.
- Nerede taktırdın? {itibar+1} -> son
  Caddedeki klinikte. Memnunum ama her ay “bacak güncellemesi” parası var. Durursam haciz mi gelecek bacağa, bilmiyorum.

# sok_dadi @sokak [zengin=1,saat>=9,saat<20]
Çocuk bakıcısı: Çocuğun üç dil bilen robotu var, beşinci dadısı benim. Robottan masal istemiyor, benim uydurduğumu istiyor.
- Ne anlatıyorsun? {itibar+3} -> son
  Vapura binip Mars'a giden bir kedi. Her gün aynı iskelede iniyor aslında, çocuk daha fark etmedi.
- Robot kıskanıyordur {itibar+2} -> son
  Dün bana “o kedi bilimsel değil” dedi. Çocuk da ona “sen de değilsin” dedi. Zam istedim.

// ================================================================ KADIKÖY, MODA, ÜSKÜDAR, HAYDARPAŞA, ADALAR
# sok_kad_esnaf @sokak [semt=KADIKOY_MERKEZ]
Balık pazarı esnafı: Buyur abi, buyur! Hamsi değil bu, hamsinin sosyetesi! Karadeniz'den sabah geldi, akşama tavada!
- Yarım kilo ver {para-220,itibar+3} -> son
  Tamamdır! Kafasını alayım mı? Alayım. Limonu benden, tuzu denizden.
- Çiftlik balığı mı bu? {itibar+1} -> sok_kad_ciftlik
- Sesin güzel, türkü söyle {itibar+3} -> son
  Söyledim zaten! “Hamsi beşe!” Bak nakarat geliyor: “Akşam pazarıııı!”
# sok_kad_ciftlik
Balık pazarı esnafı: Yanına yaklaş, sessiz konuşalım. Şu taraf çiftlik, bu taraf deniz. Herkese söylemem, sen sordun diye.
- Deniz tarafından ver {para-300,itibar+4} -> son
  Bilen adam başka oluyor. Pulunu temizletmem, evde temizle, mutfak deniz koksun.
- Dürüst esnafmışsın {itibar+3} -> son
  Kırk yıldır buradayım. Yalan söylesem beş yılda zengin olurdum, on beş yılda yalnız.

# sok_kad_plak @sokak [semt=KADIKOY_MERKEZ|semt=MODA|semt=YELDEGIRMENI]
Sahaf: Şiir kitabı ister misin? Okuması on dakika, unutması kırk yıl.
- En kısasını ver {para-90,itibar+3} -> son
  Bu tek dize: “Deniz bitti, sen bitmedin.” Yazan bilinmiyor. Bence bir kaptan.
- Okuyan kaldı mı? {itibar+2} -> sok_sahaf
- Ben roman severim {itibar+1} -> son
  Roman şurada, dramı burada, kahvesi yan dükkânda. Defne'ye benden selam, iki kitap borcu var bana.
# sok_sahaf
Sahaf: Kaldı. Geçen kış bir genç geldi, kitabı kokladı, ağladı. Dedesinin evi öyle kokarmış. Aldı götürdü, para üstünü unuttu, zarfta saklıyorum.
- Döner mi sence? {itibar+3} -> son
  Kitap bitince döner. Kalın kitaptı, bekliyorum.
- Koku satıyorsun demek {itibar+2} -> son
  Kâğıt, toz, biraz da nem. Parfüm firması formülünü istedi. “Zaman” dedim, şişelemeye çalışıyorlar.

# sok_moda @sokak [semt=MODA]
Çay bahçesi garsonu: Kenar masa boşaldı, koş! O masa için insanlar burada yaşlanıyor.
- Bir çay getir {para-35,itibar+2} -> son
  ~ Çay gelmeden önce manzara geliyor. Karşıda ışıklar, aşağıda dalga. Garson seni acele ettirmiyor.
- O masayı bekleyen birine ver {itibar+4} -> son
  Şu köşedeki çifte veriyorum. Elli yıl önce burada tanışmışlar. Şimdi size bakıp el sallıyorlar, bak.
- Hep bu kadar kalabalık mı? {itibar+1} -> son
  Güneş batarken evet. Güneş bedava ya, belki ondan.

# sok_moda_sanat @sokak [semt=MODA|semt=YELDEGIRMENI,saat>=14]
Ressam: Sahilin resmini yapıyorum, dokuz yıldır. Aynı kayalık. Her gün başka bir yerinden eksiliyor, yetişemiyorum.
- Bugün neresi eksik? {itibar+2} -> son
  Sağdaki küçük taş. Dün gece dalga almış. Resimde duruyor ama, orada kimse alamaz.
- Satıyor musun? {itibar+1} -> sok_ressam_sat
- Lara'yı tanıyor musun? {lara+2,itibar+1} -> son
  Tanımaz mıyım? O duvarlara hızlı çiziyor, ben buraya yavaş. Aynı işi yapıyoruz, o koşarak.
# sok_ressam_sat
Ressam: Birincisini sattım, pişman oldum. O gün bugündür satmıyorum, takas ediyorum. Bir şey ver, resim al.
- Al, cebimdeki midye kabuğu {itibar+4,ressam} -> son
  Bu kayalıktan mı? Tamam, sana küçük boy veriyorum. Kabuk da benim resimde yerini alacak.
- Bir türkü söyleyeyim {itibar+3} -> son
  ~ Sesin iki kere çatlıyor. Ressam gözünü kırpmadan dinliyor, sonra: “Bunun karşılığı büyük boy ama kurumadı daha.”
- Parayla olmuyorsa kalsın -> son
  Kalsın. Kayalık da burada, sen de. Biri eksilmeden gel.

# sok_uskudar @sokak [semt=USKUDAR]
Çaycı: Kız Kulesi'ne karşı çay, buyur. Kule bedava, çay otuz lira. Tersini deneyen oldu, kuleyi satamadı.
- Ver bir tane, şekerli {para-30,itibar+2} -> son
  Afiyet olsun. İki şeker koydum, biri kule için.
- En çok kim geliyor buraya? {itibar+3} -> son
  Konuşmak isteyip konuşamayanlar. Kuleye bakıyorlar, kule de onlara. Bir çay içimi sonra biri anlatmaya başlıyor.
- Martılar da müşteri mi? {itibar+2} -> son
  Veresiye takılıyorlar. Şu topal olanın hesabı kabarık.

# sok_uskudar_usta @sokak [semt=USKUDAR|semt=ACIBADEM]
Kayıkçı: Motor yok, ekran yok, kürek var. Turist “bu nostalji mi?” diye sordu. Yok, dedim, sırtım ağrıyor, o yüzden gerçek.
- Akıntı nasıl bugün? {itibar+3} -> son
  Sinsi. Üstü çarşaf, altı kavga. Denizciysen anlarsın, değilsen vapura bin.
- Bana da öğret kürek çekmeyi {itibar+2} -> son
  Bir: Omuzla değil, belle. İki: Boğaz'la kavga etme. Üçüncüsü yok, ikincisini yapabilen çıkmadı.

# sok_haydar @sokak [semt=HAYDARPASA]
Eski demiryolcu: Son treni ben kaldırdım. Düdüğü biraz uzun tuttum o gün. Amirim “kural dışı” dedi, sonra mendilini çıkardı.
- Düdük sizde mi hâlâ? {itibar+3} -> sok_haydar_duduk
- Tren geri gelir mi? {itibar+2} -> son
  Ray duruyor evladım. Ray durdukça gelir. Söküldüğü gün söyle bana, o gün umudu keserim.
# sok_haydar_duduk
Eski demiryolcu: Cebimde. Çalmam ama. Çalarsam birisi gerçekten tren gelecek sanır, yazık.
- Bir kere, benim için {itibar+4} -> son
  ~ Kısa bir düdük. Garın merdivenindeki bir yolcu başını kaldırıyor. Sonra ikisi birbirine selam veriyor.
- Haklısınız, dursun cebinizde {itibar+3} -> son
  Dursun. Bazı sesler çalınmadan da duyuluyor.

# sok_ada @sokak [semt=KADIKOY_MERKEZ|semt=BOSTANCI]
Adalı: Büyükada'dan indim, dönüş vapurunu bekliyorum. Bizde iki hız var: yavaş ve bisiklet. Gelirsen şehirli yürüyüşünü iskelede bırak.
- Nereye gitmeli? {itibar+2} -> sok_ada_yer
- Kışın sıkılmıyor musunuz? {itibar+2} -> son
  Kışın ada bize kalıyor. Kırk kişiyiz, kırkımız da birbirimize küsüz, yine de aynı sobada oturuyoruz.
- Mimoza zamanı mı? {itibar+3} -> son
  Şubatta gel. Bütün ada sarı kokar. Kokunun rengi olmaz deme, gel gör.
# sok_ada_yer
Adalı: Yukarı çık. Yol seni bir yere götürür, neresi olduğu önemli değil. Manzarayı bulunca oturup sus.
- Fayton var mı? {itibar+1} -> son
  Yok, çok şükür. Atlar emekli oldu, şu tepedeki çayırda. Elma götürürsen seni tanırlar.
- Susmasını bilirim {itibar+3} -> son
  Denizciymişsin, belli. O zaman akşam vapurunu kaçır, sofra kuruyoruz.

# sok_bos_iskele @sokak [semt=BOSTANCI]
Balıkçı: Lodos geliyor, bak martılar karaya döndü. Uygulama “hafif esinti” diyor. Martı yıllardır yanılmadı, uygulama iki ayda bir özür diliyor.
- Tekneyi bağlayayım o zaman {itibar+3} -> son
  Çift halat. Baş tarafı kısa tut. Babadan öğrenmişsin gibi bakıyorsun, tamam, sen biliyorsun.
- Bugün ne çıktı? {itibar+2} -> sok_balik_ne
- Bana da olta öğret {itibar+2} -> son
  Olta kolay, beklemek zor. Beklemeyi biliyorsan oltayı beş dakikada öğretirim.
# sok_balik_ne
Balıkçı: Beş istavrit, bir lastik, bir de konuşan oyuncak. Oyuncak hâlâ çalışıyor, “beni bırakma” dedi. Torunuma götürüyorum, ne yapayım.
- Lastik ne marka? {itibar+2} -> son
  Bak buna güldüm. İki yüz beşe elli beş. Üç tane daha çıkarsa araba alacağım.
- Torunun çok sevinir {itibar+3} -> son
  Sevinir. Denizden çıkan oyuncak, mağazadan çıkana benzemez. Hikâyesi içinde geliyor.

# sok_atasehir @sokak [semt=ATASEHIR|semt=KOZYATAGI,saat>=7,saat<22]
Plaza çalışanı: Asansörde üç dakika geçiriyorum, günde dört kere. Yılda iki gün eder. Bir gün emekliliğimi asansörden isteyeceğim.
- Kaçıncı kat? {itibar+1} -> son
  Altmış ikinci. Bulut görüyoruz. Bulut toplantıya girmiyor, ona imreniyorum.
- Merdiven kullan {itibar+1} -> son
  Bir gün denedim. Kırkıncı katta birisiyle tanıştım, o da pes etmiş oturuyordu. Şimdi her cuma orada çay içiyoruz.
- Öğlen nerede yiyorsun? {itibar+2} -> sok_plaza_yemek
# sok_plaza_yemek
Plaza çalışanı: Masada, barın içinden. Barda “ızgara köfte aromalı” yazıyor. Köftenin bundan haberi yok bence.
- Arka sokakta esnaf lokantası var {itibar+4} -> son
  Gerçekten mi? Tabak, kaşık, sulu yemek? Şu an gözüm doldu, ciddiyim. Adını yaz.
- Afiyet olsun yine de -> son
  Sağ olun. Aromalı teşekkürler.

# sok_sirket @sokak [semt=ATASEHIR|semt=KOZYATAGI|semt=ALTUNIZADE]
Şirket güvenliği: Burada durmak serbest, beklemek yasak. Farkı ben de bilmiyorum, tabelada öyle yazıyor.
- Yürüyormuş gibi durayım {itibar+2} -> son
  Olur. Ben de bakıyormuş gibi bakmayayım. Böyle geçiniyoruz.
- Kaç saattir ayaktasın? {itibar+3} -> son
  Dokuz. Bacak Pehlivan değil, bildiğin bacak. Sorman iyi geldi ama, on dakika daha dururum.
- Tabelayı kim yazdı? {itibar+1} -> son
  Kimse. Üç kişiye sordum, üçü de öbürünü gösterdi. Tabela hepimizden kıdemli.

# sok_camlica @sokak [semt=CAMLICA|semt=ALTUNIZADE]
Piknikçi: Gel otur, mangal yandı, köz tam kıvamında. Tanımıyoruz seni ama aç insanın yüzünü tanırız.
- Bir köfte alırım, ellerinize sağlık {itibar+4} -> son
  Bir köfte olmaz, bir ekmek olur. Hanım, soğan koy! Soğan seviyor musun? Koy koy.
- Çay getirsem kabul olur mu? {itibar+4} -> son
  Kabulden de öte! Bizim damat termosu evde unuttu, iki saattir özür diliyor.
- Karnım tok, afiyet olsun {itibar+1} -> son
  Tok insan mangal kokusunda yalan söyler. Neyse, tepsi burada, fikrin değişirse gel.

// ================================================================ SİBER DONANIM (Çipçi müşterileri)
# sok_cip_kol @sokak
Çipçi müşterisi: Kolum ayna gibi, bak. Pehlivan, Tier 3. Buzdolabını tek elle kaldırıyorum. Kavanoz kapağını açamıyorum, kırıyorum.
- Kavanozu bana ver {itibar+2} -> son
  Sen de açamadın! Turşu kurmuş annem, belli ki onu da Pehlivan kapatmış.
- Kim taktı? {itibar+1} -> sok_cip_usta
- Eski kolunu özlüyor musun? {itibar+3} -> sok_cip_ozlem
# sok_cip_usta
Çipçi müşterisi: Pasajda bir Çipçi. İşi temiz, muayenehanesi değil. Tavanda balık ağı var, “dekor” dedi. Garantisi sözlü.
- Sözlü garanti ne ki? {itibar+1} -> son
  “Bir şey olursa gel, çay içeriz” dedi. Klinikteki garanti yirmi sayfa ama çay yoktu.
- Şirket kliniği daha güvenli değil mi? -> son
  Güvenli. Ama kolun yeri, saati, neyi tuttuğu hep onlarda. Benimki nerede olduğumu bilmiyor, ben de her zaman bilmiyorum zaten.
# sok_cip_ozlem
Çipçi müşterisi: Kızımın elini tutuyorum, sıcaklığı sayı olarak görüyorum. Otuz altı buçuk. Eskiden sadece “sıcak” derdim.
- Sayıyı kapat, “sıcak” de yine {itibar+4} -> son
  ... Kapatılabiliyormuş. Üç yıldır bakmamışım ayara. Sağ ol. Gerçekten sağ ol.
- En azından tutabiliyorsun {itibar+3} -> son
  Doğru. İş kazasından sonra bir yıl hiç tutamadım. Sayı da olsa razıyım.

# sok_cip_goz @sokak [saat>=10]
Çipçi müşterisi: Göz taktırdım, Şahin Göz. Karşı kıyıda adamın gazetesini okuyorum. Bulmacasını da çözdüm, sesimi duyuramıyorum.
- Yedi harfli ne sormuş? {itibar+2} -> son
  “Özlem duyulan yer.” Adam “tatil” yazmış. Beş harf o! Buradan delireceğim.
- Mahremiyet diye bir şey var {itibar+2} -> son
  Var, haklısın. Pencerelere bakmamayı kendime kural yaptım. Bulmaca istisna, bulmaca kamu hizmeti.
- Yakını görebiliyor musun? {itibar+1} -> son
  Yakını bulanık. Şu an bir sesle konuşuyorum desem yeridir. Yakışıklı ses ama.

# sok_cip_ucuz @sokak [zengin=-1]
Çipçi müşterisi: Bana bak, bir şey soracağım. Çipçi “ikinci el ama az kullanılmış” dedi. Beyin çipi. Önceki sahibinin rüyalarını görüyorum.
- Rüyalar güzel mi? {itibar+2} -> sok_cip_ruya
- Hemen geri götür {itibar+3} -> son
  Götüreceğim de... Dün gece rüyada biri bana “geç kaldın oğlum” dedi. Benim annem hiç öyle demedi. Bir gece daha dursun.
- Paranı geri al {itibar+2} -> son
  Çipçiler para iade etmiyor, akraba oluyor. Şimdi her bayram arıyor beni.
# sok_cip_ruya
Çipçi müşterisi: Hep aynı bahçe. Erik ağacı, bir de mavi leğen. Gördüğüm en huzurlu yer. Kimin bahçesiyse bulup teşekkür etmek istiyorum.
- Arkadaşım kaybolan yerleri arıyor {itibar+3,lara+2,bahce} -> son
  Mavi saçlı mı? Söyle ona: Erik solda, leğenin kenarı kırık. Belki tanıyan çıkar.
- Belki senin bahçendir artık {itibar+3} -> son
  Bunu hiç böyle düşünmedim. Kira ödemediğim tek yer olur.
# lar_bahce @lara! [bahce]
Lara: Yolladığın adamın rüyasını duydum. Erik ağacı, mavi leğen. C, o bahçe bende var. Küçükyalı, 2059, arşivde bir fotoğraf.
- Adama gösterdin mi? {lara+4} -> son
  Gösterdim. Uzun süre baktı, “leğenin kırığı bu tarafta değildi” dedi. Sonra ikimiz de sustuk.
- Çip kimindi peki? {lara+3} -> son
  Bilmiyorum. Bir insanın bahçesi başkasının kafasında dolaşıyor. Bu şehirde kaç bahçe böyle geziyor, onu merak ediyorum.

# sok_cip_genc @sokak [saat>=12]
Dövmeli genç: Kolumdaki neon dövme müziğe göre yanıp sönüyor. Dün anneannemin yanında ninni çaldı, düz mavi yandı, kadın “aferin” dedi.
- Saygılı dövmeymiş {itibar+2} -> son
  Değil mi? Cumartesi kulüpte tanıyamazsın onu, bambaşka biri.
- Acıdı mı yaptırırken? {itibar+1} -> son
  Yok da kaşınıyor bazen. Reklam almaya başlamış meğer, kapattırdım. Kolum bir ara pizza gösteriyordu.
";
    }
}
