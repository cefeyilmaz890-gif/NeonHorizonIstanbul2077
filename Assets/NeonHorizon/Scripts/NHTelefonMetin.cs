namespace NeonHorizon
{
    /// <summary>
    /// Telefon metinleri: kendiliğinden gelen mesajlar (@sms), olaylara gelen mesajlar (@olay_...), gelen aramalar (@gelen), rehberden aramalar (@ara_...) ve haberler.
    /// kisi=... mesajın düştüğü sohbettir; yazılmazsa ilk konuşan kişidir. Tayfa: Kerem, Lara, Defne ve oyuncunun ortak grubu.
    /// </summary>
    public static class NHTelefonMetin
    {
        public const string Metin = @"
// ================================================================ TAYFA GRUBU
# grp_ad @sms! [def_tanis] kisi=Tayfa
Kerem: Grup kurdum. Adını “Tayfa” koydum, kaptan C, itiraz istemiyorum
Defne: Ben ne oluyorum?
Kerem: Sen limansın
Lara: Şu an ekranı kapattım, yüzümü yıkayıp geleceğim
- Lara haklı, çok tatlı oldu bu {kerem+1,lara+1} -> son
  Kerem: Kıskanmayın, size de liman bulunur
  Defne: Ekran görüntüsünü aldım, çerçeveletiyorum
- Ben tayfayım, kaptan Defne olsun {defne+2} -> son
  Defne: Kabul. İlk emir: Kerem ekmek alsın
  Kerem: Emredersin kaptan
# grp_yemek @sms [def_tanis,saat>=16,saat<22] kisi=Tayfa
Kerem: Akşam ne yiyoruz? Oylama. 1 lahmacun 2 lahmacun
Lara: Üçüncü seçenek istiyorum
Kerem: 3 iki lahmacun
- 3 {kerem+2} -> son
  Kerem: Kardeşim benim
  Defne: Salata getiriyorum, itiraz edene de getiriyorum
- Lara seçsin bu sefer {lara+3} -> son
  Lara: Balık. Teşekkür ederim C, tarihe geçtin
  Kerem: Balığın içine lahmacun sarsak?
- Yetişemem, bana da ayırın {defne+1} -> son
  Defne: Ayırdım. Kerem'in ulaşamayacağı rafta
# grp_uyku @sms [def_tanis,gece] kisi=Tayfa
Defne: Uyanık olan var mı? Karşı ekran gece yarısı kahve reklamına başladı, odam bordo oldu
Lara: Ben uyanığım. Bordo güzel renk, tadını çıkar
Kerem: Ben uyuyorum
- Kerem uyurken de yazıyor {kerem+1,defne+1} -> son
  Kerem: Yetenek
  Defne: Yanımda horluyor, yazan kim bilmiyorum
- Perde yerine battaniye as {defne+2} -> son
  Defne: Astım. Kırkbeşlik tırmandı. Artık perdem de tüylü
# grp_foto @sms [uc_foto] kisi=Tayfa
Lara: Fotoğrafı bastım. Dört kopya. Kerem'inkinin arkasına “bükmeyin” yazdım
Kerem: Cüzdanıma koymak için azıcık büktüm
Lara: Kerem
- Benimki dümenin yanında duracak {lara+3} -> son
  Lara: İyi yer. Orada bir fotoğraf daha vardı zaten. Yalnız kalmasın
- Kerem'e bir kopya daha lazım {kerem+1,lara+1} -> son
  Lara: Biliyordum, altı kopya basmıştım
# grp_vapur @sms [def_tanis] kisi=Tayfa
Defne: Pazar Büyükada? Piknik, battaniye, sıfır ekran
Kerem: Sıfır ekran derken telefon da mı
Defne: “Telefon da mı” diye soran birinci kişi oldun, tebrikler
- Ben varım, tekneyle gideriz {defne+2,kerem+2,lara+2} -> son
  Lara: Tekneyse kamera getiririm. Ekran değil o, lens
  Kerem: Avukat gibi kız ya
- Hava bozacak diyorlar -> son
  Kerem: Sol dizim sakin, bozmaz
  Defne: Meteorolojiden sonra diz de onayladı, gidiyoruz

// ================================================================ KEREM
# sms_ker_vida @sms
Kerem: C bende bir vida var. Senin motordan mı benim tosttan mı bilmiyorum
- Boyu ne kadar? {kerem+1} -> son
  Orta
  Tosttan değilse motoru çalıştırma
  Şaka şaka
  Ama çalıştırma
- Sende hep fazla vida kalıyor {kerem+2} -> son
  Fazla değil yedek. Üretici cömert davranmış
# sms_ker_cay @sms [saat>=10,saat<20]
Kerem: Çay koydum, üç bardak çıktı. Biri benim, biri senin, biri senin geç kalma payın
- Yoldayım {kerem+2} -> son
  Yoldayım dediğinde genelde yataktasın
- Bugün gelemem, sen iç {kerem-1} -> son
  Üçünü de içtim. Uyuyamazsam seni arayacağım
# sms_ker_defne @sms [def_tanis,kerem>=50]
Kerem: Kardeşim acil. Defne “bir şeyim yok” dedi. Bu ne demek
- Bir şeyi var demek {kerem+1} -> sms_ker_defne2
- Belki gerçekten yoktur {defne+1} -> sms_ker_defne2
# sms_ker_defne2
Kerem: Sordum. Gerçekten bir şeyi yokmuş. “Olsa söylerim Kerem” dedi. Bu kadar kolay olabilir mi C, alışık değilim
- Şanslı adamsın {kerem+3,defne+1} -> son
  Biliyorum. Kalktım bulaşıkları yıkadım, sevinçten
- Sen yine de çiçek al {kerem+2,defne+2} -> son
  Aldım. Sardunya. Kırkbeşlik yedi. Yine de mutlu oldu, ikisi de
# sms_ker_ilan @sms [araba>=2]
Kerem: İki araban oldu lan, galeri mi açıyorsun
- Biri senin için duruyor {kerem+4} -> son
  Ne diyorsun sen
  Ciddi misin
  Anahtarı sakın bana verme, uyuyamam
- Biri yazlık biri kışlık {kerem+1} -> son
  Zengin esprisi yapma bana, tost yiyorum
# sms_ker_yagmur @sms [yagmur]
Kerem: Yağmur var, teknenin baş tarafındaki lombozu kapattın mı
- Kapattım {kerem+1} -> son
  Aferin
  Kapatmadıysan ben kapattım zaten, geçerken uğradım
- Eyvah {kerem+2} -> son
  Sakin. Kapattım geçerken. Battaniyeni de içeri aldım, borcun bir çay
# sms_ker_pazar @sms [ker_pazar]
Kerem: Annem “Ceyhun'un kabı geldi mi” diyor. Kap gelmemiş. C o kap 2041'den
- Pazar günü getiriyorum {kerem+2} -> son
  Dolu getirme sakın, yarış başlar
- Kerem... kap denize düştü {kerem+1} -> son
  Ben bu mesajı görmedim
  Dalgıç biliyor musun

// ================================================================ LARA
# sms_lar_renk @sms
Lara: Hızlı soru. Turuncu mu, kırmızı mı? On saniyen var, elimde rulo damlıyor
- Turuncu {lara+2} -> son
  Biliyordum. Turuncu sürmüştüm zaten
- Kırmızı {lara+1} -> son
  Cesur. Yarısını kırmızı yaptım. Yarın geçince “bu ne” dersen sensin
- Ayakkabına damlıyor mu? {lara+2} -> son
  Damlıyor. Artık ayakkabım da eser
# sms_lar_kedi @sms [lara>=35]
Lara: Bir kedi buldum. Ben onu bulmadım, o beni buldu. Çantamda uyuyor, kıpırdayamıyorum
- Adını koy {lara+2} -> son
  “Montaj” dedim. Çünkü her sahneye giriyor
- Defne'ye götür {defne+1,lara+1} -> son
  Götürdüm. Kırkbeşlik tısladı, sonra yan yana uyudular. İki dakikalık savaş belgeseli
# sms_lar_sergi @sms [lar_belge]
Lara: Gösterime gelen teyzelerden biri mesaj atmış: “Kızım filminde bizim kapı görünüyor, kilidi değiştirelim mi?”
- Değiştirsin tabii {lara+1} -> son
  Kapı 2064'te yıkılmış C. Bunu bir türlü yazamadım ona
- Ona ne yazdın? {lara+3} -> son
  “Kilit sağlam teyzeciğim” yazdım. Bir kalp yolladı
# sms_lar_ask @sms [ask]
Lara: Uyudun mu
- Hayır {lara+2} -> son
  İyi
  Bir şey yok. Uyumadığını bilmek istedim
- Uyudum, rüyamda yazıyorum {lara+3} -> son
  Rüyanda da yazım hatasız mısın
  İyi geceler kaptan
# sms_lar_gece @sms [gece]
Lara: Kadıköy'de bir sokakta ışıklar gitti. On dakikadır herkes balkonda. Kimse içeri girmek istemiyor
- Yakınım, geleyim mi? {lara+3} -> son
  Gel. Kamera kapalı. Bu sefer sadece bakacağım
- Çek, kaçırma {lara+1} -> son
  Karanlığı çekmek zor. Bir adam türkü söylüyor, onu kaydettim

// ================================================================ DEFNE
# sms_def_selam @sms! [def_tanis]
Defne: Merhaba Ceyhun, ben Defne. Numaranı Kerem verdi. Yani “al, bir sürü sayı, oku” diye telefonunu verdi
- Merhaba, kaydettim {defne+2} -> son
  Nasıl kaydettin? Kerem beni “DEFNE ARANACAK” diye kaydetmiş, iki yıldır değiştirmedi
- Bardağı yıkadım bu arada [def_bardak] {defne+3} -> son
  Gördüm! Kerem'e gösterdim, “fotomontaj” dedi
# sms_def_kahve @sms [def_tanis,saat>=9,saat<20]
Defne: Yeni kahve geldi. Halit Usta “ilk bardağı aceleci olmayan biri içsin” dedi. Aklıma sen geldin, Kerem'i geçtim
- Geliyorum {defne+2,hedef:cizirti} -> son
  Acele etme, konu o zaten
- Bana bir bardak ayır {defne+1} -> son
  Ayırdım. Üstünde adın var. Kırkbeşlik'in bakışı da var
# sms_def_ud @sms [def_ud]
Defne: O taksimi yine dinledim. Dediğin gibi, kapıyı açan çocuğuymuş gibi. Usta “gel” derken gülümsüyor, bu sefer duydum
- Sesten gülümseme duyulur mu? {defne+2} -> son
  Duyulur. Okulda öğrettikleri tek işe yarar şey buydu
- Güzel yakaladın {defne+2} -> son
  Sen yakaladın, ben kulaklığı taktım
# sms_def_kerem @sms [def_tanis,kerem>=55]
Defne: Kerem'e söyleme, dün bütün gece bir müşterinin işitme cihazını yaptı. Para da almamış. Ona kızamıyorum, sana yazıyorum
- Kızılacak şey değil bu {defne+2,kerem+1} -> son
  Değil. Yanına çorba bıraktım. Sevgi dediğin bazen mercimek
- Ben ona paralı bir iş bulurum {defne+3,kerem+2} -> son
  Siz ikiniz aynısınız aslında. Biriniz motor, biriniz tekne
# sms_def_istifa @sms [def_istifa]
Defne: Eski iş yerine cevap yazdım. Tek cümle: “Masayı satarsanız haber verin.”
- Ne dediler? {defne+2} -> son
  “Demirbaş.” O masa benden kıdemliymiş, saygı duydum
- Helal {defne+2} -> son
  Kerem'e okudum, ayağa kalkıp alkışladı. Evde ikimiz vardık

// ================================================================ RIZA REİS, MUHTAR, SELMA HANIM VE SOKAKTAN TANIDIKLAR
# sms_riza_lodos @sms
Rıza Reis: lodos geliyo tekneni bagla
- Bağladım reis, sağ ol {riza+1} -> son
  iyi
  ben de bagladim seninkini. iki kere bagli oldu
- Uygulama hava güzel diyor -> son
  uygulama denize cikti mi hic
# sms_riza_foto @sms
Rıza Reis: (fotoğraf: tamamen siyah)
Rıza Reis: bak balik ne buyuk
- Reis, parmağın merceği kapatıyor {riza+1} -> son
  (fotoğraf: bir başparmak, arkasında küçük bir kuyruk)
  simdi oldu
- Maşallah, dev gibi {riza+1} -> son
  dimi. torun da begendi
# sms_riza_dost @sms [riza>=3]
Rıza Reis: kaptan sana bi sey diycem. yanimdaki yer bos artik. sabahlari gel
- Yarın oradayım reis {riza+2} -> son
  cayi ben getiririm sen simidi
- Uykucuyum ben {riza+1} -> son
  balik da oyle diyodu. bak nerde simdi
# sms_muhtar @sms [itibar>=5]
Muhtar Şükran: Ceyhun oğlum, sokak aydınlatması için imza topluyoruz. Ekrandan imza olmuyor, lamba yanmadığı için masada karanlıkta oturuyorum.
- Adımı yazın {itibar+4} -> son
  Yazdım. İki yüz on dördüncü sıradasın. Dün iki yüz on ikiydi, yavaş yavaş.
- El feneri getireyim {itibar+3} -> son
  Sen gülüyorsun ama masada el feneri var zaten. Pili de benden.
# sms_selma @sms [def_ara]
Selma Hanım: Evladım ben Selma, Defne'nin komşusu. Numaranı duvardaki listeden aldım, “bir şey olursa” yazıyor. Bir şey olmadı, deniyorum.
- Buradayım Selma Hanım {defne+2} -> son
  Aferin, on saniyede cevap verdin. Yatağan'ı da denedim, hâlâ sırada bekliyorum.
- Terliğinizin ünü yayıldı {defne+1} -> son
  Terlik ihtiyaten duruyor. Bugüne kadar iki kere uçtu, ikisinde de isabet.
# sms_genc1 @sms [genc=1]
Mahalle genci: Abi ben o iş teklifi olan. Üniformayı giydim. Bugün bizim sokağa yolladılar, simitçiye ceza yaz dediler. Yazmadım
- Doğrusunu yapmışsın {itibar+2} -> son
  “Bakış açım dardı” dedim, görmemişim. Simitçi iki simit verdi. Rüşvet sayılmaz, değil mi abi
- İşinden olma sakın {itibar+1} -> son
  Olmam. Olursam da sokağa yüzüm açık çıkarım
# sms_genc2 @sms [genc=2]
Mahalle genci: Abi ben o iş teklifi olan. Üniformayı almadım. Şimdi tamir öğreniyorum, ellerim yağ, annem gururlu, çamaşır makinesi değil
- Aferin sana {itibar+2} -> son
  Sağ ol abi. İlk maaşla sana bir çay borcum var, yazdım kenara
- Pişman mısın? {itibar+1} -> son
  Ay sonunda azıcık. Ay başında hiç
# sms_isitici @sms [sok_isitici]
Öğrenci: Abi Kerem Abi geldi! Isıtıcıyı yaptı, para almadı, üstüne menemen yaptı. Tavayı da bıraktı, “emanet” dedi
- Soğansız mıydı? {kerem+1} -> son
  Evet! Nereden bildin
- Sınav nasıl geçti? {itibar+1} -> son
  Sıcak geçti abi. İlk defa kalemi hissederek yazdım

// ================================================================ BANKA, İKİNCİ EL, DOLANDIRICI, ŞİRKETLER
# sms_banka @sms [para<20000]
Boğazbank: Sayın müşterimiz, size özel krediniz hazır. Faiz oranını duygusal durumunuza göre belirledik.
- Şu an çok sakinim -> son
  Tebrikler, sakin müşteri oranı: yüzde 4,9. Lütfen bu mesajı okurken nefesinizi değiştirmeyin.
- İstemiyorum -> son
  Tercihiniz kaydedildi. Üzgün olduğunuzu not ettik. Yeni oran: yüzde 6,2.
# sms_banka_zengin @sms [para>=1500000]
Boğazbank: Sayın Ceyhun, bakiyeniz sizi “Boğaz Platin” ailesine taşıdı. Artık şubede sizi ayakta karşılıyoruz.
- Şube kaldı mı ki? -> son
  Bir tane. Müze olarak hizmet veriyor. Karşılayan personelimiz balmumudur.
- Oturarak da olur -> son
  Talebiniz iletildi. Balmumu personel için sandalye siparişi verildi.
# sms_dolandir @sms
Bilinmeyen numara: Merhaba ben torununuz telefonum denize düştü acil 5.000 TL lazım
- Benim çocuğum bile yok -> sms_dolandir2
- Hangi torunum? -> sms_dolandir2
- Al yavrum, dikkat et {para-5000,dolandi} -> son
  Teşekkürler dedecim çok iyisin
  Vicdanım rahat etmedi. Etti. Hoşça kal
# sms_dolandir2
Bilinmeyen numara: Tamam o zaman ben sizin DEDENİZ. Telefonum denize düştü
- Dedem iyi yüzerdi, dalsın alsın -> son
  Abi komikmiş. Ekipçe güldük. Listeden siliyoruz seni
- Aynı denize bu kadar telefon düşmez -> son
  Balıkçı mısınız? Biz de gerçekten telefon arıyoruz, ikinci el, uygun
# sms_dolandir_yine @sms [dolandi]
Bilinmeyen numara: Dedecim ben yine torunun. Bu sefer motor da düştü denize
- Yeter evladım -> son
  Haklısın dede. Ellerinden öperim, ciddi
- Tekneyle çıkarmaya geliyorum, konum at -> son
  Bu kişi sizi engelledi
# sms_ikinciel @sms
Elden İlan: “Az kullanılmış martı kovucu, satış sebebi: martılar kazandı.” Aramanıza uygun 1 yeni ilan var.
- Son ne olur? -> sms_ikinciel2
- İlgilenmiyorum -> son
  Aramanız kaydedildi: “ilgilenmiyorum”. Benzer 40 ilan bulundu.
# sms_ikinciel2
Elden İlan: Satıcı yazdı: Son bu. Kovucu çalışıyor ama martı umursamıyor. Çaya da değişirim.
- Çaya anlaştık -> son
  Satıcı yazdı: Yarın iskeledeyim. Beni tanırsın, başımda martı var.
- Martılar haklı -> son
  Satıcı yazdı: Ben de bu sonuca vardım. İlanı kaldırıyorum, simit aldım onlara.
# sms_abone @sms
Uluğbey: Değerli abonemiz, bu mesajı okuduğunuz için hesabınıza 1 TL borç yansıtılmıştır. Okumayı bıraktığınızda 1 TL daha yansıtılacaktır.
- İtiraz ediyorum -> son
  İtirazınız sıraya alındı. Sıra numaranız: 4.118.902. Bekleme müziği sizin için seçildi.
- Okumadım ki -> son
  Okumadığınızı okuduğumuz için teşekkür ederiz.
# sms_yemek @sms [saat>=11,saat<23]
Hızlı Tabak: Kuryeniz kapıda! Sipariş vermediniz ama verecekmiş gibi baktınız, tahmin ettik: 1 lahmacun.
- Kim baktı? -> son
  Telefonunuz. İnkâr etmeyin, dün üç kere uygulamamızın önünden geçtiniz.
- Alırım, getirsin {para-140} -> son
  Afiyet olsun! Puanınız: 5 yıldız. Biz size verdik, kibardınız.
- Kuryeye bir su verin benden {para-20} -> son
  Kurye Emre'den not: “Abi kimsin bilmiyorum, suyu içtim, tertemiz adamsın.”

// ================================================================ OYNANIŞTAN GELEN OLAYLAR  (NHTelefon.Olay)
# oly_siddet1 @olay_siddet
Kerem: C, bizim sokakta silah sesi duyuldu diyorlar. Sen misin? Sen değilsin de. Sen misin?
- İyiyim, geçti {kerem+1} -> son
  Tamam. Konum at bana. Sormadan at, soracağım zaten
- Karışma Kerem {kerem-3} -> son
  Karışırım. İşim bu. Sen istemesen de karışırım
# oly_siddet2 @olay_siddet [olay_siddet>=3]
Kerem: Bu üçüncü C. Saymıyorum sanma. Ben motor tamir ederim, seni nereden sökeyim
- Haklısın, duruyorum {kerem+3} -> son
  Dur. Gel bir çay iç, elin silah değil bardak tutsun
- Başka yol bırakmadılar {kerem+1} -> son
  O zaman bir dahakine beni de çağır. Yolu birlikte ararız
# oly_siddet3 @olay_siddet [itibar<=-10]
Muhtar Şükran: Oğlum, mahalleli korkuyor. Seni tanıyorum, kötü çocuk değilsin. Ama tanımayan çok. Bir düşün bunu.
- Özür dilerim, düzelteceğim {itibar+5} -> son
  Lafını not ettim. Kalemle yazdım, silinmiyor.
- Onlar başlattı {itibar-1} -> son
  Olabilir evladım. Camı kırılan bakkal için fark etmiyor.
# oly_araba @olay_araba
Kerem: Yeni araba almışsın?? Bana haber vermeden?? Motor sesini dinleteceksin, telefonu kaputa daya
- Dayıyorum, dinle {kerem+3} -> son
  ...
  Ağlamıyorum. Kompresyon çok güzel
- Sürpriz olacaktı {kerem+2} -> son
  Oldu. Şimdi in aşağı, on dakikadır bekliyorum
# oly_araba2 @olay_araba [def_tanis]
Defne: Kerem “C araba almış” diye bütün dükkânı ayağa kaldırdı. Hayırlı olsun! Müşteriler alkışladı, seni tanımıyorlar
- Bir tur attırırım {defne+2} -> son
  Olur. Torpidoda plak çalar varsa çok yükselirsin gözümde
- Teşekkür ederim onlara {defne+1} -> son
  Söyledim. Bir amca “kaza bela görmesin” dedi, en güzeli o
# oly_silah @olay_silah
Lara: Silah Dünyası'ndan çıktığını gördüm. Takip etmiyorum, oradaki duvarı boyuyordum. Bir şey söylememi bekliyorsun, söylemiyorum
- Korunmak için {lara+1} -> son
  Umarım hep o çekmecede kalır. Bunu dileyecek kadar önemsiyorum seni
- Söyle, dinlerim {lara+3} -> son
  Tamam. Onu tutan elini değil, bırakan elini tutmak isterim. Bitti, gidip boyama döneyim
# oly_zengin @olay_zengin
Boğazbank: Hesabınıza yüksek tutarlı bir giriş oldu. Kutlarız! Danışmanınız, danışmanınızın danışmanı ve ben sizi aramak istiyoruz.
- Aramayın -> son
  Aramama hizmetimiz aylık 90 TL. Sizi seviyoruz, ilk ay ücretsiz.
- Kim arıyor beni? -> son
  Ben, Boğazbank. Duygularım yok ama bakiyenize karşı bir şeyler hissediyorum.
# oly_balik @olay_balik
Rıza Reis: buyuk balik tutmussun iskele konusuyo
- Şans reis {riza+1} -> son
  sans degil. baban da oyle tutardi, sus pus
- Senin yerinde tuttum {riza+2} -> son
  biliyom. yarin o yeri degistiriyom
# oly_hastane @olay_hastane [def_tanis]
Defne: Hastanedeymişsin! Kerem yolda, ayakkabılarının teki farklı, görürsen söyleme. İyi misin?
- İyiyim, birkaç sıyrık {defne+3,kerem+2} -> son
  Oh. Çorba yolda. Hastane çorbasını içme, onu ben de içmem
- Kerem'i geri çevir, gerek yok {defne+1} -> son
  Onu kim çevirebilmiş ki ben çevireyim. Sen yatağın kenarında yer aç
# oly_efsane @olay_efsane
Kerem: Sanayide laf dolaşıyor, eline efsane bir parça geçmiş. Dokunmam. Bakarım sadece. Dokunurum
- Gel bak, dokun da {kerem+3} -> son
  Eldivenle geliyorum. Defne ilk defa eldiven taktığımı duyunca duygulandı
- Kim söyledi bunu? {kerem+1} -> son
  Sanayi. Sanayide sır, iki çay süresi yaşar
# oly_kesinti @olay_kesinti
Lara: Elektrik gitti. Bütün şehir bir an sustu, duydun mu? O “tık” sesini kaydettim sanırım
- Duydum, sonra köpekler başladı {lara+3} -> son
  Evet! Köpekler, sonra bir gülme, sonra tencere sesi. Sıralama hep böyle
- Sende mum var mı? {lara+2} -> son
  Boyalı bir tane var. Yakınca mavi damlıyor, tahmin et kimin

// ================================================================ GELEN ARAMALAR
# gel_ker_is @gelen [saat>=9,saat<23]
Kerem: C, elin boş mu? Bir teyzenin asansörü iki kat arasında kalmış, teyze içinde çay demlemiş. Fikir lazım bana.
- Sigortayı kapat aç {kerem+2} -> son
  Kapattım açtım, indi! Teyze “acelesi yoktu” diyor, çayını bitirmemiş.
- Teyzeyi ver telefona {kerem+2} -> son
  ~ Teyze: “Evladım, burası serin, manzara yok ama kafam dinç. Arkadaşına söyle, on dakika daha uğraşsın.”
- Kapıyı zorlama, tekniker çağır {kerem+1} -> son
  Tekniker benim lan! Tamam, sakinim. Kılavuz açıyorum. Kılavuz Korece. Hallederim.
# gel_def_kedi @gelen [def_tanis,saat>=9,saat<23]
Defne: Ceyhun, rahatsız etmiyorum ya? Kırkbeşlik çatıya çıktı, Kerem de peşinden. Şimdi ikisi de inemiyor.
- Kedi iner, Kerem'e merdiven bul {defne+2,kerem+1} -> son
  Kedi indi bile, mamanın sesini duydu. Kerem'e de tost gösterdim, geliyor.
- Telefonu Kerem'e ver {kerem+2} -> son
  Kerem: Kardeşim manzara muhteşem. Aşağı bakmıyorum. Bir şarkı söylesene bana.
- Geliyorum {defne+3,kerem+2} -> son
  Gelme gelme, itfaiye geldi. Yani Selma Hanım geldi, elinde süpürge.
# gel_lar_ses @gelen [lara>=30]
Lara: Konuşma, sadece dinle. Duyuyor musun?
~ Telefonun öbür ucunda rüzgâr, uzakta bir vapur, bir de çok hafif bir akordeon.
- Akordeon nereden geliyor? {lara+3} -> son
  Bilmiyorum! Üç gecedir arıyorum. Bulmak istediğimden emin değilim, belki bulunmaması daha güzel.
- Bir şey duymadım {lara-1} -> son
  Akordeon vardı C. Olsun. Bir dahakine kulağını yaklaştır.
- (Sus ve dinle) {lara+3} -> son
  Teşekkür ederim. Sen susunca iyi susuyorsun. Kapatıyorum.
# gel_anket @gelen
Kibar ses: Merhaba, Yatağan Güvenlik müşteri memnuniyeti. Kendinizi bir ile on arasında ne kadar güvende hissediyorsunuz?
- Siz arayana kadar ondu -> son
  Kaydettim: “Çok memnun.” Teşekkür ederiz.
- Müşteriniz değilim ki -> son
  Henüz değilsiniz, doğru. Bu cevabı sevdik. İyi günler.
- Sen kendini nasıl hissediyorsun? -> gel_anket2
# gel_anket2
Kibar ses: Ben... Bu soru metnimde yok. Sekiz? Sekiz diyelim. Kimse sormamıştı, bir saniye, puanı yükseltiyorum.
- İyi vardiyalar sana -> son
  Sağ olun. Bu görüşme kalite için kaydedildi. Bunu ben de dinleyeceğim sanırım.
# gel_riza @gelen [saat>=5,saat<22]
Rıza Reis: ALO! DUYUYON MU BENİ? TORUN GÖRÜNTÜLÜ ARADI, KAPATAMIYORUM, SENİ ARADIM! Ne olacak şimdi?
- Kırmızı düğmeye bas reis {riza+1} -> son
  BASTIM! Televizyon kapandı! Neyse, o da lazım değildi. SAĞ OL KAPTAN!
- Torunla konuş işte, ne güzel {riza+2} -> son
  Doğru diyosun. Yirmi dakikadır balığa bakıyo çocuk, ben de ona. HADİ KAPAT SEN!
# gel_anne @gelen [saat>=10,saat<21,kerem>=50]
Kerem'in annesi: Ceyhun, yavrum, ben Kerem'in annesi. Kerem'i aramıyorum, ona kızgınım. Seni arıyorum. Yemek yedin mi?
- Yedim, ellerinize sağlık {kerem+1} -> son
  Yalan söyleme, sesin aç geliyor. Kerem'le bir kap yolladım. Yarısını yolda yer, o yüzden iki kap yolladım.
- Yemedim daha {kerem+2} -> son
  Biliyordum! Ana yüreği. On dakikaya biri kapında olur, Kerem'e kızgınlığım geçti, onu yolluyorum.
- Kerem ne yaptı? {kerem+1} -> son
  Tenceremi motorda kullanmış! Tencerede piston kaynatmış Ceyhun! Yıkamış getirmiş, bir de “tertemiz” diyor.

// ================================================================ REHBERDEN ARAMALAR
# ara_riza1 @ara_riza [saat>=5,saat<22]
Rıza Reis: ALO! Kim o? Kaptan sen misin? Dur, motoru susturayım. Hah. Söyle.
- Balık nasıl bugün? {riza+1} -> son
  Balık iyi, ben orta. Sabahtan beri iki sarıkanat, bir palamut. Palamut kaçtı ama say sen onu.
- Hava ne diyor reis? {riza+1} -> ara_riza_hava
- Babamı anlatsana {riza+2} -> ara_riza_baba
# ara_riza_hava
Rıza Reis: Akşama döner. Sırtım söylüyor. Uygulaman ne diyor?
- “Açık” diyor -> son
  Uygulamanın sırtı yok. Şemsiyeni al.
- Aynısını diyor -> son
  Bak sen! Demek ki sırtımı dinliyorlar.
# ara_riza_baba
Rıza Reis: İlyas'ı mı? Az konuşurdu. Bir gün bana “Rıza, deniz borç vermez, emanet verir” dedi. O gün anlamadım, şimdi her sabah aklımda.
- Bu lafı bana hiç söylemedi {riza+2} -> son
  Söyleyecekti. Neyse, bende duruyordu, sana verdim. Emanet yerini buldu.
- D iskelesindeki komşu da onu anlattı [ilyas_iz] {riza+2} -> son
  Halat hikâyesi mi? Benim halatı da bağlamıştı. Meğer bütün marinayı tek başına bağlarmış adam.
- Sağ ol reis {riza+2} -> son
  Sen sağ ol kaptan. Hadi, balık bekliyor. Beklemiyor da, ben öyle diyorum.
# ara_riza_uyku @ara_riza [saat>=22|saat<5]
~ Telefon uzun uzun çalıyor. Açılınca önce horultu, sonra bir öksürük.
Rıza Reis: Balık mı var?
- Yok reis, uyu sen -> son
  Balık yoksa niye aradın? Hadi iyi geceler. Balık olursa ara.
# ara_muhtar1 @ara_muhtar [saat>=8,saat<21]
Muhtar Şükran: Buyurun, muhtarlık. İkametgâh salı, dert her gün. Siz hangisi?
- Dert -> ara_muhtar_dert
- Yardım edilecek bir şey var mı? {itibar+1} -> son
  Olmaz mı evladım? Şimdilik yolda birine yardım et, benden say. Çeteleyi ben tutuyorum.
- Kolay gelsin demek için aradım {itibar+1} -> son
  Vallahi mi? Kırk yıldır ilk. Bunu deftere yazıyorum: “Bugün biri kolay gelsin dedi.”
# ara_muhtar_dert
Muhtar Şükran: Anlat. Önümde bir çay, bir de kırk yıllık sabır var. İkisi de sıcak.
- Şehir çok hızlı değişiyor -> son
  Değişsin evladım. Değişmeyen bir şeyi elinde tut, yeter. Bende o şey bu mühür. Sende ne, onu bul.
- Mahalle bana kırgın mı? {itibar+1} -> son
  Kırgınlık uzaktan büyür, yakından küçülür. Gel otur kahvede, bir hafta sonra kim neye kırıldı unutur.
# ara_muhtar_kapali @ara_muhtar [saat>=21|saat<8]
Muhtar Şükran: Muhtarlığımız kapalıdır. Yangınsa itfaiyeyi, hırsızsa karakolu, uyku tutmadıysa sütü deneyin. Bip.
- (Bir şey demeden bekle) -> son
  Bekliyorum hâlâ. Bant değilim, uyanığım. Bir şey yoksa iyi geceler yavrum.
";

        /// <summary>kimlik | kaynak | başlık | metin | koşul (VEYA için /) | olay. Koşul ve olay boş kalabilir; olaysız haber kendiliğinden yayılır.</summary>
        public const string Haberler = @"
vapur|Boğaz Postası|Vapurda çay zammı ertelendi|Şehir hatlarında çaya yapılacak zam, yolcuların bardakları iade etmemesi üzerine ertelendi. İdare “önce bardaklar” dedi.||
marti|Boğaz Postası|Martı, teslimat dronunu evlat edindi|Kadıköy'de bir martı, çatısına düşen drona üç gündür balık taşıyor. Kargo şirketi “ikisi de memnun” açıklaması yaptı.||
kopru|Trafik Anonsu|Köprüde bakım çalışması|Bu gece sağ şeritte bakım var. Sürücülere vapuru, sabrı ya da evde kalmayı denemeleri öneriliyor.|gece|
simit|Mahalle Gazetesi|Simidin susamı sayıldı|Bir öğrenci grubu ortalama bir simitte 1.204 susam saydı. Simitçiler sonucu eksik buldu, yeniden sayım istedi.||
baglanti|Uluğbey Duyuru|Planlı iyileştirme|Kısa süreli bağlantı kaybı yaşayabilirsiniz. Bu süre içinde çevrenizdeki insanlarla konuşmanız durumunda sorumluluk kabul edilmez.||
uyku|Abıhayat Duyuru|Uyku paketi yenilendi|Sekiz saatlik uyku artık standart pakette altı saat olarak sunuluyor. Rüyalar ayrıca ücretlendirilir.||
robot|Yatağan Duyuru|Robotlara nezaket güncellemesi|Robotlarımız artık kimlik sorarken “rica etsem” diyecek. Cevap verilmemesi hâlinde uygulanan işlem değişmedi.||
liman|Kadırga Duyuru|Limanda yeni saatler|Haydarpaşa'da gece sevkiyatı uzatıldı. Gürültü şikâyetleri için bir form açıldı, form da yalnız gece doldurulabiliyor.||
hava_yagmur|Meteoroloji|Yağmur sürüyor|Anadolu Yakası'nda yağış etkili. Tahminimiz, emeklilerin ve kaporta ustalarının dizleriyle uyumludur.|yagmur|
hava_acik|Meteoroloji|Hava açık, görüş uzun|Bugün Adalar çıplak gözle görülüyor. Donanımlı gözlerin manzaraya yazı eklememesi rica olunur.|!yagmur,!gece|
kedi|Mahalle Gazetesi|Moda'nın en yaşlı kedisi 23 yaşında|“Muavin” adlı kedi doğum gününü bir ayakkabı kutusunda kutladı. Pastayı mahalleli yedi, kutu kediye kaldı.||
firin|Mahalle Gazetesi|Ümraniye'de askıda ekmek rekoru|Askıya bir günde 312 ekmek bırakıldı. Fırıncı: “Alan da utanmıyor, bırakan da söylemiyor. Olması gereken bu.”||
kira|Ekonomi Hattı|Kirayı belirleyen yazılım kirada kaldı|Yazılım şirketinin ev sahibi, zammı aynı yazılımla hesaplayınca firma taşınmak zorunda kaldı.||
dolmus|Trafik Anonsu|Şoförlü dolmuşa koruma talebi|Yolcular “para uzatma kültürü yaşasın” diyerek imza topladı. İmza kâğıdı arkadan öne elden ele ulaştırıldı.||
yunus|Boğaz Postası|Boğaz'da yunus sürüsü|Sabah saatlerinde on dört yunus görüldü. İki sürücü köprüde durup izledi, arkadakiler ilk kez korna çalmadı.||
sergi|Şehir Sesi|Duvarlarda martı imzası|Bir haftada yedi reklam panosunun çerçevesi boyandı. Hepsinde küçük bir martı var. Belediye temizledi, mahalleli geri çizdi.|lar_suc/def_ekran/lara>=50|
belgesel|Şehir Sesi|“Kaybolan Mahalleler” sokakta gösterildi|Fikirtepe'de duvara yansıtılan belgeseli yüzlerce kişi izledi. Gösterim bitince kimse kalkmadı, sohbet sabaha sürdü.|lar_belge|
cizirti|Mahalle Gazetesi|Moda'da cuma akşamları keman|Cızırtı Plak ve Kahve'de cuma dinletileri başladı. Oturacak yer yok, ayakta yer var, kaldırımda daha çok yer var.|kemanci|
plak|Mahalle Gazetesi|Bir plağa sığan sabah|Modalı bir plakçı, mahalle seslerinden plak hazırlıyor. İlk parçada dalga, martı ve kahkaha var.|def_ses|
cesme|Mahalle Gazetesi|Kuruyan çeşme yeniden akıyor|Komşuların onardığı çeşmenin kitabesine isim yazılmadı. Usta “bir komşu yaptırdı” demekle yetindi.|cesme|
kol|Şehir Sesi|Kilitlenen kollar mahallede açılıyor|Ödemesi geciken donanımların uzaktan kapatılmasına tepki büyüyor. Adını vermeyen bir usta: “Çay içemeyen adama fatura mı sorulur?”|ker_kol|
defter|Mahalle Gazetesi|Veresiye defterinde temiz sayfa|Bir bakkalın en eski borcunu tanımadığı biri kapattı. Bakkal o sayfayı yırtmadı, köşesini kıvırdı.|defter|
okul|Boğaz Postası|Denizcilik lisesine rekor başvuru|Öğrencilere neden denizciliği seçtikleri soruldu. En çok verilen cevap: “Orada çekmiyor.”||
mac|Spor Servisi|Hakem sistemi kendi kararını inceledi|Tartışmalı pozisyonu 41 dakika izleyen sistem sonunda “emin değilim” dedi. Tribün ayakta alkışladı.||
tencere|Spor Servisi|Derbi öncesi tek kural: tencere yok|Geçen maç ses rekoru kıran taraftarın mutfak eşyası getirmesi yasaklandı. Taraftar kapaklar için görüşme istiyor.|saat>=15|
sabah|Trafik Anonsu|Sabah yoğunluğu|Kozyatağı yönünde trafik durma noktasında. Durma noktasına kurulan çay ocağında ise işler akıcı.|saat>=7,saat<11|
kayip|Duyuru Panosu|Kayıp kedi: Bir gözü mavi, bir gözü kiralık|Adı Paşa. Balıkçı tezgâhlarına zaafı var. Gören “geç oldu, eve gel” desin, kendisi anlar.||
cirak|Duyuru Panosu|Aranıyor: Sabırlı çırak|Bostancı Oto Sanayi'de vida saymayı bilen, türküye dayanıklı çırak aranıyor. Çay sınırsız.||
torun|Boğaz Postası|“Ben torununuz” dolandırıcılarına dikkat|Denize düşen telefon hikâyesiyle para isteniyor. Balıkçılar bugüne dek denizden hiç telefon çıkmadığını söyledi.||
siddet1|Son Dakika|Sokakta silah sesleri|Görgü tanıkları bir çatışma bildirdi. Yatağan “en kısa sürede” geleceğini duyurdu, mahalleli camları kendi süpürdü.||siddet
siddet2|Son Dakika|Esnaf kepenk indirdi|Peş peşe yaşanan olaylardan sonra bazı dükkânlar erken kapandı. Bir esnaf: “Biz kavga değil, siftah istiyoruz.”|olay_siddet>=2|siddet
kesinti|Son Dakika|Elektrik kesintisi|Bazı mahallelerde elektrik yok. Balkon sohbetlerinde ise son on yılın en yüksek katılımı görülüyor.||kesinti
kaza|Trafik Anonsu|Zincirleme kaza|Sürücüler tutanağı beklerken çay söyledi. Yol açıldı, çay bitmediği için kimse gitmedi.||kaza
balik|Mahalle Gazetesi|İskelede günün balığı|Kadıköy Balıkçı İskelesi'nde bir denizci günün en büyüğünü tuttu. Rıza Reis “ben de o boyda kaçırdım” dedi.||balik
soygun|Son Dakika|Soygun girişimi|Zanlılar şoförsüz taksiyle kaçmaya kalkınca araç hız sınırına uydu. İkisi de kırmızı ışıkta yakalandı.||soygun
konvoy|Trafik Anonsu|Düğün konvoyu|Bağdat Caddesi'nde konvoy var. Kornalar iyi niyetli. Damadın çikolatayı takside unuttuğu bildiriliyor.||konvoy
efsane|Şehir Sesi|Kayıp parça söylentisi|Koleksiyoncuların yıllardır aradığı bir donanımın el değiştirdiği konuşuluyor. Sanayi “bizde değil” dedi, üç kere.||efsane
";
    }
}
