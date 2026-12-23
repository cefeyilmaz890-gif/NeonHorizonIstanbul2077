namespace NeonHorizon
{
    /// <summary>
    /// Defne'nin sözleri. 28 yaşında, Moda'daki Cızırtı Plak ve Kahve'nin sahibi. Ses mühendisliği okudu, Uluğbey'den istifa etti.
    /// Rahat, esprili, kimseyi bunaltmaz; cilvesi yalnız Kerem'e, oyuncuya dost sıcaklığı. Biçim: NHGraf açıklaması.
    /// </summary>
    public static class NHDefneMetinDefne
    {
        public const string Metin = @"
// ================================================================ TANIŞMA
# def_ilk @defne! [!def_tanis] {def_tanis}
Defne: Hoş geldin. Plak bakıyorsan sağ taraf, kahve bakıyorsan sol taraf, dert anlatacaksan tabure var.
- Ben Ceyhun, Kerem'in arkadaşı {defne+3} -> def_ilk_kerem
- Kahveyle başlayalım -> def_ilk_kahve
- Bu devirde plak satılıyor mu? -> def_ilk_plak
# def_ilk_kerem
Defne: Sen C'sin! Kerem'in anlattığı hikâyelerin yarısı seninle başlıyor, öbür yarısı seninle kötü bitiyor.
- İftira, hepsini o başlatıyor {defne+2} -> def_ilk_son
  Biliyorum. Anlatırken kulakları kızarıyor, oradan yakalıyorum.
- Umarım iyi şeyler anlatmıştır -> def_ilk_son
  “Kardeşim” diye başlıyor hep. Gerisi önemli değil, değil mi?
# def_ilk_kahve
Defne: Güzel. Türk kahvesi var, filtre var. Bir de makine var, onu konuşmuyoruz, geçen hafta küstü.
- Türk kahvesi, orta {defne+1} -> def_ilk_ad
  Orta içen insan genelde dengeli olur derler. Göreceğiz.
- Şekersiz filtre -> def_ilk_ad
  Gece çalışan biri. Ya da uyumaktan kaçan biri.
- Makineyi Kerem'e tamir ettirsek? {defne+2} -> def_ilk_ad
  Kerem mi? Dur, sen onun C'si misin? Makineyi zaten o küstürdü.
# def_ilk_ad
Defne: Ben Defne. Dükkân da benim, borcu da. Adı Cızırtı, çünkü içeride en dürüst konuşan şey o.
- Ceyhun ben. Memnun oldum -> def_ilk_son
  Ben de. Kerem'den adını o kadar duydum ki bir an eski müşterim sandım.
# def_ilk_plak
Defne: Satılıyor. İnsanlar kulağına akan müziğin kendilerinin olmadığını anlayınca buraya geliyor. Abonelik biter, plak kalır.
- Mantıklı {defne+2} -> def_ilk_ad
  Mantıklı ama kârlı değil. Muhasebecim bu cümleyi her ay tekrar ediyor.
- Cızırtıyı kim ne yapsın? -> def_ilk_ad
  Cızırtı, plağın “yaşadım” deme şekli. Bir gün anlarsın, acelesi yok.
# def_ilk_son
Defne: Kapı hep açık. Bir şey almak zorunda değilsin, ama bardağı kendin yıkarsan gözüme girersin.
- Bardağı yıkarım {def_bardak} -> son
  Kerem altı aydır “birazdan” diyor. Sen şimdiden öndesin.
- Bir dahakine uzun otururum -> son
  Otur tabii. Tabure rahatsız, bilerek öyle; kimse çok uzun dertlenmesin diye.

// ================================================================ GÜNDELİK
# def_merhaba_sabah @defne [saat<12]
Defne: Günaydın! Sabahları sessiz plak çalıyorum, mahalle yavaş yavaş açılsın diye.
- Bugün ne çalıyor? -> def_sabah_plak
- Kahve ne âlemde? -> def_kahve
- Uyanamadım daha {defne+1} -> son
  Belli. Yüzünde yastık izi var, kimseye söylemem.
# def_sabah_plak
Defne: Bir ud taksimi. Kaydın sonunda biri kapıyı açıyor, usta çalmayı bırakmadan “gel” diyor. Tek kelime, en sevdiğim yeri orası.
- O kapıyı açan kimmiş? {defne+2} -> def_sabah_kim
- Bana da sakin geldi -> son
  İyi o zaman. Beş dakika dur, sonra şehre karışırsın.
# def_sabah_kim
Defne: Kimse bilmiyor. Ben çaycı diye hayal ediyorum. Kerem “alacaklı” diyor. İkimiz de haklı olabiliriz.
- Bence çocuğu {defne+3,def_ud} -> son
  Bunu hiç düşünmemiştim. Bundan sonra öyle dinleyeceğim, haberin olsun.
- Kerem haklı, sesi tedirgin -> son
  Ses tonundan borç anlayan iki kişi tanıyorum, ikisi de aynı motoru sökmüş.
# def_kahve
Defne: Çekirdek Yemen'den değil artık, Ümraniye'de bir serada yetişiyor. Ama kavuran Halit Usta hâlâ aynı, o yüzden bozulmadı.
- Bir tane alayım {para-60,defne+1} -> def_kahve_ic
- Kokusu yetti -> son
  Koku bizden. Zaten yarısını koklayıp gidiyorlar, esnaflık böyle batıyor.
# def_kahve_ic
~ Fincanın yanında küçük bir lokum var. Defne “dükkânın raconu” diye göz ucuyla gösteriyor.
Defne: Nasıl olmuş? Dürüst ol, ben eleştiriye açığım. Üç saniye kadar.
- Çok iyi olmuş {defne+1} -> son
  Bir, iki... Tamam, süre dolmadan kurtardın kendini.
- Biraz yanık sanki {defne+2} -> son
  Yanık değil, karakterli! Şaka şaka, haklısın. Kavururken telefon çaldı.
- Annemin kahvesi gibi {defne+3} -> son
  Bunu fiyat listesinin üstüne yazdıracağım. Teşekkür ederim Ceyhun.

# def_aksam @defne [saat>=18]
Defne: Kapanışa yakın geldin, en güzel saat. Müşteri azalır, müzik kısılmaz.
- Günün nasıl geçti? {defne+1} -> def_gun
- Yalnız mı kapatıyorsun? -> def_kapanis
- Bir şarkı seçeyim mi? -> def_secim
# def_gun
Defne: Sabah bir beyefendi geldi, dedesinin plağını sattı. Öğleden sonra geri geldi, aynı plağı satın aldı. Beş kuruş almadım, olur mu öyle şey.
- Batacaksın bu gidişle {defne+1} -> son
  Kerem de öyle diyor. Sonra gidip müşterinin torununa bedava oyuncak tamir ediyor.
- İyi yapmışsın {defne+3} -> son
  Kapıdan çıkarken plağa sarılmıştı. O görüntünün fiyatı yok, varsa da ben soramam.
# def_kapanis
Defne: Genelde öyle. Kepengi indirirken yan dükkândan Selma Hanım el sallıyor, ben de ona sallıyorum. Güvenlik sistemimiz bu.
- Yatağan paketinden iyidir {defne+2} -> son
  Kesinlikle. Selma Hanım'ın terliği şarj istemiyor.
- Bir şey olursa ara beni {defne+2,def_ara} -> son
  Ararım. Ama önce Selma Hanım'ı ararım, alınma. Daha yakın.
# def_secim
Defne: Seç bakalım. Ama uyarayım, seçimine göre hakkında sessizce karar vereceğim.
- Eski bir Anadolu rock {defne+2} -> son
  Tamam, bu geceki kapanış senin. Selma Hanım da sever, duvarı iki kere tıklatır.
- Dalga sesi olan bir şey {defne+2} -> son
  Denizci işte. Bende 2031 Heybeliada kaydı var, on iki dakika sadece deniz. İki kişi satın aldı, biri sensin.
- En çok satanı koy -> son
  Hımm. Kararımı verdim ama söylemeyeceğim. Şaka, güzel plaktır o.

# def_yagmur @defne [yagmur]
Defne: İçeri gir, içeri! Yağmurda plak dinlemenin cızırtısı iki katına çıkar, bedava orkestra.
- Islanan plak olmasın? {defne+1} -> def_yagmur_plak
- Bu yağmur asitli diyorlar -> son
  Asitliymiş. Şemsiyeye bir şey olmuyor da saksıdaki sardunya surat asıyor.
- Biraz bekleyeyim burada {defne+1} -> def_yagmur_bekle
# def_yagmur_plak
Defne: Arka raf iki kere ıslandı. Birincisinde ağladım, ikincisinde rafı yirmi santim yükselttim. Büyümek böyle bir şey galiba.
- Yardım lazım olursa buradayım {defne+2} -> son
  Lazım olur. Bir gün “gel” dersem kolların sıvalı gel.
- Ağlamak ayıp değil {defne+2} -> son
  Değil tabii. Müşteri görmesin yeter, plaktan indirim ister.
# def_yagmur_bekle
~ Camda damlalar yarışıyor. Defne bir tanesine parasını yatırmış gibi bakıyor.
Defne: Soldaki kazanacak. Ben hep soldakini tutarım, hep kaybederim.
- Sağdakine bir çay bahse girerim {defne+2} -> son
  Kaybettim bile! Çayın geliyor. Bu damla işini federasyona bağlamak lazım.
- Bu sefer soldaki alacak {defne+2} -> son
  Aldı! Ceyhun, gelişin uğurluymuş. Loto oynayan biri olsaydım şimdi koşardım.

# def_gecmis @defne [defne>=45]
Defne: Bugün eski iş yerimden biri aradı. Uluğbey'den. “Geri dön, masan duruyor” diyor. Masa duruyorsa bir sorun var bence.
- Orada ne yapıyordun? -> def_gecmis_is
- Dönmeyi düşünüyor musun? -> def_gecmis_don
- Masayı iste, dükkâna koyarız {defne+2} -> son
  Çok güldüm. Gerçekten isteyeceğim, meşeydi masa.
# def_gecmis_is
Defne: Ses tasarlıyordum. Yapay sesler. Bir gün benden “üzgünmüş gibi” konuşan bir ses istediler, borç hatırlatma servisi için.
- Ne yaptın? {defne+1} -> def_gecmis_istifa
- İyi para vardır onda -> def_gecmis_para
# def_gecmis_istifa
Defne: Sesi yaptım, dinledim, sildim, istifa ettim. Hepsi bir öğle arasında. Yemek kartım bile dolu kaldı.
- Cesaret isterdi {defne+3,def_istifa} -> son
  Cesaret mi, öfke mi, hâlâ bilmiyorum. Ama o gece deliksiz uyudum.
- Pişman oldun mu? {defne+2,def_istifa} -> son
  Kira günü geldiğinde on dakika kadar. Sonra bir plak koyuyorum, geçiyor.
- Birileri yine yapmıştır {defne-1,def_istifa} -> son
  Yapmıştır. Ama benim sesimle yapmadı. Bazen elinden gelen o kadar.
# def_gecmis_para
Defne: Vardı. Maaşım şimdikinin dört katıydı. Uykum da şimdikinin dörtte biri.
- Uyku daha pahalıymış {defne+2} -> def_gecmis_istifa
- Dört katı da az değil ama -> def_gecmis_istifa
  Değil tabii. Param yetmeyince ben de hatırlıyorum bunu, melek değilim.
# def_gecmis_don
Defne: Yok. Sabah dükkânın kapısını açarken anahtar biraz takılıyor ya, o sesi kimse bana veremez orada.
- Kerem yağlasın onu {defne+1} -> son
  Sakın! Ona da söyledim, o kilit benim çalar saatim.
- Doğru karar bence {defne+2} -> son
  Doğru mu bilmem ama benim kararım. Eksiğiyle beraber.

# def_menemen @defne [!def_menemen]
Defne: Ceyhun, çok ciddi bir soru soracağım, arkadaşlığımızın geleceği buna bağlı. Menemen soğanlı mı olur, soğansız mı?
- Soğanlı {def_menemen=1,defne+1} -> def_menemen_sogan
- Soğansız {def_menemen=2,defne+1} -> def_menemen_siz
- Kim pişiriyorsa o bilir {def_menemen=3,defne+2} -> son
  Diplomat! Seni Birleşmiş Milletler'e yollamak lazım. Yolda acıkırsan soğanlı ye.
# def_menemen_sogan
Defne: Oh be! Kerem'le bu yüzden iki tava kullanıyoruz. İki tava Ceyhun, iki ayrı sünger.
- Barış masası kurayım mı? {defne+1} -> son
  Kurma, seviyoruz bu kavgayı. Pazar sabahlarımız onunla geçiyor.
- Haklı olan sensin {defne+2,kerem-1} -> son
  Bunu kayda alayım, Kerem'e mesaj sesi yapacağım.
# def_menemen_siz
Defne: Sen de mi! Kerem seni önceden doldurdu, itiraf et.
- Kendi fikrim, yemin ederim {defne+1} -> son
  Yemin bile aynı onun gibi. Birlikte büyümek bulaşıcıymış.
- Bana rüşvet teklif etti {defne+2} -> son
  Ne verdi? Umarım tornavida değildir, o tornavida benim.

# def_kedi @defne
Defne: Dikkat et, basma. Kırkbeşlik yerde yatıyor. Dükkânın müdürü o, ben vekâleten bakıyorum.
- Neden Kırkbeşlik? -> def_kedi_ad
- Sevebilir miyim? {defne+1} -> def_kedi_sev
- Kedili dükkân güven veriyor {defne+2} -> son
  Değil mi? Vergi memuru bile önce onu seviyor, sonra defteri istiyor.
# def_kedi_ad
Defne: Kırk beş devirle dönüyor çünkü. Mama kabını görünce otuz üçten kırk beşe çıkıyor, videosu var.
- Göster {defne+2} -> son
  ~ On dakika kedi videosu izliyorsunuz. Hiçbiri kısa değil, hiçbirinden pişman değilsin.
- Ben de öyleyim yemekte -> son
  Hepimiz öyleyiz. Kırkbeşlik en azından inkâr etmiyor.
# def_kedi_sev
~ Kırkbeşlik elini kokluyor, bir an düşünüyor, sonra başını avucuna bırakıyor.
Defne: Kabul edildin. Kerem'i üç ay bekletti, hâlâ bozuk çalar ona.
- Balık kokuyorumdur {defne+1} -> son
  Olabilir. Aşkın yarısı koku zaten, öbür yarısı mama.
- Üç ay mı? Kerem'e söyleyeceğim {defne+2} -> son
  Söyle söyle! “Ben sabırla kazandım” diye övünür, hazırlıklı ol.

# def_tavla @defne [saat>=14]
Defne: Tavla biliyor musun? Dükkân sessiz, Kerem de geçen haftaki yenilgisinin yasını tutuyor.
- At zarı {tavla+1} -> def_tavla_oyna
- Kerem'i yenmek kolay {defne+1} -> son
  Kolay değil! Tamam, biraz kolay. Zar atarken türkü söylüyor, dikkati dağılıyor.
- Başka gün -> son
  Kaçışını not ettim. Tarihini de yazdım.
# def_tavla_oyna
Defne: Şeş beş! Bak, daha oturmadan ayıp oldu sana. Hamleni düşün, acele yok.
- Kapı al, sağlam oyna {defne+2} -> def_tavla_sabir
- Pulu aç, riske gir {defne+2} -> def_tavla_risk
- Kırkbeşlik'in pulu devirmesini bekle {defne+3} -> son
  ~ Kedi tam zamanında tahtadan geçiyor. Defne: “Müdür beraberlik dedi. İtiraz yok.”
# def_tavla_sabir
Defne: Sabırlısın. Kerem olsa şimdi üç pulu birden açmış, “planım var” demişti. Planı hiç olmadı.
- Sonunda yendim mi? -> son
  Bir pulla yendin. Çay benden, rövanş senden.
- Planım seni yormak -> son
  Ben yorulmam ki, bütün gün taburede oturuyorum. Ama güzel denemeydi.
# def_tavla_risk
Defne: Aa, cesur. Mars oluyorsun bu arada, haberin olsun.
- Olsun, güzel oyundu {defne+2} -> son
  İşte böyle kaybedilir! Kerem'e bir gün ders verir misin? Kaybetme dersi.
- Zar hileli {defne+1} -> son
  Zar dayımdan kalma. Hileliyse de aile yadigârı, saygı göster.

# def_plak_al @defne [para>=2000,!def_plak]
Defne: Sana bir şey ayırdım. Denizcinin evinde olması lazım. “Boğaz'da Gece”, kapağı biraz yırtık, içi sağlam.
- Alıyorum {para-450,defne+4,def_plak} -> def_plak_aldi
- Pikabım yok ki {defne+1} -> def_plak_pikap
- Yırtık kapağa para vermem {defne-1} -> son
  Kapağı yırtık diye bıraktığın şeyleri bir gün konuşuruz seninle.
# def_plak_aldi
Defne: Hayırlı olsun. Kapağın içinde el yazısı var: “Sahilde beklerim, 1978.” Kim bekledi, geldi mi, bilmiyorum.
- Gelmiştir {defne+2} -> son
  Ben de öyle diyorum. Yoksa plağı bu kadar güzel saklamazdı.
- Beklemek de bir şey {defne+2} -> son
  Bunu bir yere yazacağım. Fiyat etiketinin arkasına.
# def_plak_pikap
Defne: Kerem'de söküp unuttuğu bir pikap var. Topla desen toplar. Yeter ki “yapamazsın” de.
- “Yapamazsın” diyeceğim {def_pikap,defne+2,kerem+1} -> son
  Bir saate hazır olur. Fazla vida çıkarsa sorma, her seferinde çıkıyor.
- Tekne ıslak, bozulur -> son
  Doğru. O zaman gelir burada dinlersin, tabure senin.
# def_plak_sonra @defne! [def_plak]
Defne: “Boğaz'da Gece” nasıl? İkinci yüzün sonunda bir cızırtı var, onu bozuk sanma. Vapur düdüğü o.
- Fark ettim, tüylerim ürperdi {defne+3} -> son
  Kaydı Kanlıca'da bir yalının balkonunda yapmışlar. Vapur programda yokmuş, en güzel nota o olmuş.
- Daha dinleyemedim {defne+1} -> son
  Acelesi yok. Plak seni bekler, yüz yıldır bekliyor zaten.

# def_sehir @defne
Defne: Karşı kaldırıma yeni ekran astılar. Bütün gün bana kahve reklamı gösteriyor. Ben kahveciyim!
- Tarafsız ol, tadına bak {defne+2} -> son
  Baktım. Köpüğü güzel, gerisi matematik.
- Lara'ya söyleyeyim, boyasın {defne+2,lara+1} -> def_sehir_lara
- Reklam engelleyici tak -> son
  Taktım, bu sefer de “engelleyici” reklamı çıkıyor. Şehir insanı yeniyor bazen.
# def_sehir_lara
Defne: Söyleme! Yani... söyle de ben söylememiş olayım. Turuncu yakışır oraya.
- Ben bir şey duymadım {defne+2,def_ekran} -> son
  İşte dost dediğin. Kahven hazır, para konuşma.
- Suç ortağıyız artık {defne+3,def_ekran} -> son
  Adliyeye giderken sandviç yaparım. Soğansız istersen, sana özel.
# def_ekran_son @defne! [def_ekran]
Defne: Sabah bir geldim, ekranın çerçevesi turuncu, köşede de küçücük bir martı. Zabıta “kim yaptı” dedi, “martı” dedim.
- Zabıta ne dedi? {defne+2} -> son
  “Tutanağa ne yazayım?” dedi. Adam haklı, zor durum. Çay verdim, oturdu.
- Lara'nın eli belli {lara+1,defne+1} -> son
  Kesinlikle. Martının bakışında bile muhalefet var.

# def_hayal @defne [defne>=60]
Defne: Bir hayalim var, kimseye pek anlatmadım. Mahalle mahalle ses toplamak. Ümraniye'nin sabahı, Kadıköy'ün iskelesi... Hepsi bir plağa.
- Ben de teknenin sesini vereyim {defne+3,def_ses=1} -> son
  Halat gıcırtısı! Onu istiyorum. Bir gece mikrofonla gelirim, Kerem horlamaz inşallah.
- Balıkçı iskelesinden başla {defne+3,def_ses=2} -> son
  Rıza Reis'in “taze bunlar!” diye bağırışı birinci parça olur o zaman. Açılış gibi açılış.
- Kim dinler ki? {defne-2} -> def_hayal_kim
# def_hayal_kim
Defne: Belki kimse. Ama bir sokak yok olduğunda elimizde sesi kalsın istiyorum. Bir kişi dinlese yeter.
- Haklısın, düşünmeden söyledim {defne+3,def_ses=3} -> son
  Olur öyle. İlk kopyayı sana veriyorum o zaman, dinlemek zorundasın.
- O bir kişi ben olayım {defne+4,def_ses=3} -> son
  Tamam, satış rekoru kırdık bile. Bir!
# def_hayal_son @defne! [def_ses]
Defne: Plağın ilk parçasını kaydettim! Sabah altıda Moda sahili. Bir balıkçı, iki martı, bir de uykusunu alamamış ben.
- Dinlet {defne+2} -> def_hayal_dinle
- Adı ne olacak? {defne+1} -> son
  “Cızırtı, Birinci Yüz.” Kerem “Ustamın Sesleri” dedi, onu oylamaya bile koymadım.
# def_hayal_dinle
~ Dalga, uzak bir motor, sonra Defne'nin fısıltısı: “Kerem, sus, kayıtta.” Ardından Kerem'in kahkahası.
Defne: Onu kesmeyeceğim. Zaten o sabahın sesi buydu.
- En güzel yeri orası {defne+3} -> son
  Bence de. Ona söyleme, bir hafta şımarır.
- Kerem duysa telif ister {defne+2} -> son
  Telif olarak menemen verdim. Soğanlı.

# def_kerem_soru @defne [def_tanis]
Defne: Sen onu benden önce tanıyorsun. Söylesene, Kerem çocukken de her şeyi söker miydi?
- Televizyonu sökmüştü, maç günü {defne+2} -> def_kerem_maç
- Söker ama hep birine yardım için {defne+3,kerem+1} -> son
  İşte ona tutuldum ben. Kendi musluğu damlıyor, gitmiş bakkalın dolabını yapıyor.
- Sırlarını satmam {defne+2} -> son
  Saygı duydum. Baklava versem? Peki, denemem lazımdı.
# def_kerem_maç
Defne: Maç günü mü? Mahalle ne yaptı?
- Radyodan dinledik, gol sevinci on saniye geç geldi {defne+3} -> son
  Bunu anlatırken neden hiç bahsetmedi? Bu akşam masaya bu konu geliyor.
- Kerem golü kendisi canlandırdı {defne+3} -> son
  Kesin yere yatıp sevinmiştir. Hâlâ öyle. Bulaşık bitince bile.
# def_tanisma @defne [def_tanis]
Defne: Kerem'le nasıl tanıştığımızı o sana nasıl anlattı? Merak ediyorum, her seferinde kendini biraz daha kahraman yapıyor.
- Pikabı bir bakışta tamir etmiş -> def_tanisma_dogru
- Hiç anlatmadı {defne+1} -> def_tanisma_dogru
# def_tanisma_dogru
Defne: Pikap üç kere bozuldu. Üçüncüsünde kabloyu kendisi gevşetmiş, tekrar gelebilsin diye. Gördüm ama söylemedim.
- Söyledin mi sonra? {defne+2} -> son
  Birinci yılımızda. Yüzünün rengi trafik ışığı gibi değişti. Hâlâ söyler: “O kablo zaten gevşekti.”
- Klasik Kerem {defne+2,kerem+1} -> son
  Klasik. Bir “kahve içelim mi” demek için üç kere tornavida taşıdı adam.
# def_kerem_yorgun @defne [def_tanis,kerem<50]
Defne: Kerem bu ara biraz durgun. Aranıza girmek istemem ama ikinizi de severim. Arasan iyi olur.
- Ararım, haklısın {defne+3,kerem+2} -> son
  Sağ ol. “Defne söyledi” deme, kendin istemiş ol. Zaten istiyorsun.
- O beni arasın {defne-2} -> son
  Olur, siz bekleyin. İki inatçı, bir telefon. Telefona üzülüyorum.
- Sana bir şey dedi mi? {defne+1} -> son
  Demedi. Demeyince anlıyorum zaten. Motorla konuşuyorsa bir derdi vardır.

# def_implant @defne [saat>=12]
Defne: Bir müşteri geldi, kulağında Tercüman var, şarkıları anında çeviriyor. “Aşk acısı” yerine “duygusal rahatsızlık” demiş. Türküye!
- “Çarşambayı sel aldı”yı çevirse? {defne+3} -> son
  “Salı sonrası su baskını.” Yaptık, gerçekten böyle dedi. Yarım saat güldük.
- Sen takar mıydın? {defne+1} -> def_implant_sen
- Yakında türkü de abonelik olur {defne+2} -> son
  Olmasın diye satıyorum işte plağı. Elimdeki tek silah bu, bir de Kırkbeşlik.
# def_implant_sen
Defne: Takmam ama takanı da yargılamam. Halit Usta'nın kolu öyle, o kol olmasa kahvesiz kalırdık. Alet kötü değil, abonelik kötü.
- Güzel ayırdın {defne+2} -> son
  Kerem'le üç saat tartışıp buraya vardık. Üçüncü saatte ikimiz de acıkmıştık.
- Kerem duymasın bunu {defne+1} -> son
  Duydu. “Kolu severim, şirketi sevmem” dedi. Biraz katıdır ama özü sağlamdır.

# def_para @defne [para>=1000000]
Defne: Ceyhun, mahallede bir şey konuşuluyor: Cebin dolmuş. Sevindim. Yüzün de gülsün biraz, onu göremedim.
- Bir şey değişmedi ki {defne+2} -> son
  İyi. Değişirse söylerim. Dost dediğin cüzdanın değil, suratın hakkında konuşur.
- Dükkâna ortak olayım {defne+1} -> def_para_ortak
- Para rahatlatıyor insanı -> son
  Rahatlatır, inkâr edenin kirası yoktur. Yeter ki koltuğu alırken masayı satma.
# def_para_ortak
Defne: Olmaz. Dostla ortak olunca ya dost gidiyor ya dükkân. Ama plak alırsan hayır demem, ticaret başka.
- O zaman üç plak ver, sen seç {para-1200,defne+4} -> son
  Biri sabah, biri gece, biri de kavga ettiğin gün için. Sonuncuyu sakla, lazım oluyor.
- Haklısın, kalsın {defne+2} -> son
  Teklifin yeter. Yeminle içim ısındı.

# def_ozur @defne! [defne<20]
Defne: Ceyhun. Kapıyı kapatmadım, ama bu ara bana karşı biraz kırıcıydın. Bunu içimde tutmak istemiyorum.
- Haklısın, özür dilerim {defne+20} -> son
  Tamam. Uzatmayı sevmem. Otur, kahve soğumasın.
- Kastım o değildi {defne+12} -> son
  Olabilir. Ben sana nasıl geldiğini söyledim, gerisi sende. Hadi, barıştık say.

# def_gece @defne [gece,saat>=21]
Defne: Şu saatte Moda'yı seviyorum. Ekranlar kısılıyor, insanlar kendi sesiyle konuşmaya başlıyor.
- Sen de geç kaldın ama {defne+1} -> son
  Kerem alacak beni. “Yarım saate oradayım” dedi, yani bir plağın iki yüzü kadar vaktim var.
- Denizi duyuyor musun? {defne+2} -> def_gece_deniz
- Kepengi ben indireyim {defne+2} -> son
  Sol tarafı takılır, bir omuz at. Oldu! Selma Hanım'dan alkış geldi, duydun mu?
# def_gece_deniz
Defne: Duyuyorum. Lisedeyken Ayvalık'ta pencere açık uyurdum. Buraya gelince ilk sene uyuyamadım, meğer yanlış yöne yatıyormuşum. Deniz bu tarafta.
- Ayvalık'ı özlüyor musun? {defne+2} -> son
  Domatesini, annemi, bir de kimsenin acele etmemesini. Bu sırayla değil, annem duymasın.
- Şehir de insana alışıyor {defne+2} -> son
  Alışıyor, evet. Bir sabah bakıyorsun, simitçi susamı senin sevdiğin taraftan uzatıyor.

# def_siradan @defne
Defne: Hoş geldin. Bugün bir şey olmadı, anlatayım: Hiç. Ne güzel değil mi?
- En sevdiğim haber {defne+1} -> son
  Bence de. Otur, birlikte hiçbir şey yapalım.
- Bana sıkıcı geldi -> son
  Sana fırtına lazım denizci. Benim şemsiyem bir tane.
- O zaman ben bir şey anlatayım {defne+2} -> son
  Anlat. Kahveyi koyuyorum, en baştan başla, atlayarak anlatma.

# def_kerem_hediye @defne [saat>=11,!def_hediye]
Defne: Bana akıl ver. Kerem'in doğum günü yaklaşıyor. Ne alsam “niye masraf ettin” deyip üç gün onunla uyuyor.
- Babasından kalan saati tamir ettir {def_hediye=1,defne+4,kerem+2} -> son
  Çekmecedeki saat! Kendisi tamir edemedi, eli varmıyor. Ceyhun, bu çok güzel fikir.
- Kaliteli tornavida takımı {def_hediye=2,defne+2} -> son
  Benimkini geri verirse olur. Tamam, bu iki kişiye birden hediye.
- Birlikte bir gün, telefonsuz {def_hediye=3,defne+3} -> son
  Büyükada, iki bisiklet, sıfır motor. İlk yarım saat eli ayağı titrer, sonra açılır.
# def_hediye_son @defne! [def_hediye]
Defne: Hediye meselesi oldu! Kerem hiçbir şey demedi. Kerem! Beş dakika sustu, inanabiliyor musun?
- Beş dakika rekor {defne+2} -> son
  Ölçtüm, dört dakika elli. Sonra sarıldı, sonra “niye masraf ettin” dedi. Düzen yerinde.
- Ağladı mı? {defne+2} -> son
  “Gözüme lehim dumanı kaçtı” dedi. Evde lehim yoktu.

# def_siddet @defne! [olay_siddet>=2]
Defne: Ceyhun, bir şey soracağım, kızmadan. Dün sokakta silah sesi duyduk. Mahalle seni konuşuyor. İyi misin?
- Mecbur kaldım {defne+1} -> def_siddet_dinle
- Karışma bu işe {defne-3} -> son
  Karışmam. Ama kapımın önünden geçerken elin titriyordu, onu da görmemiş olamam.
- İyiyim, sağ ol sorduğun için {defne+3} -> def_siddet_dinle
# def_siddet_dinle
Defne: Seni yargılamıyorum. Sadece akşam eve sağ dön diyorum. Kerem sen aramayınca telefonu elinden bırakmıyor.
- Dikkat edeceğim {defne+2,kerem+1} -> son
  Söz mü? Tamam. Şimdi otur, ellerin ısınsın biraz.
- Bunu bilmiyordum {defne+2} -> son
  Söylemez ki. “Şarjı bitmiştir” der, kendi kendine. Artık biliyorsun.

// ================================================================ TELEFONDA DEFNE
# def_tel @ara_defne [saat>=9]
Defne: Efendim Ceyhun? Bir saniye, müziği kısayım. Tamam, seni duyuyorum.
- Dükkân açık mı? -> def_tel_acik
- Kerem yanında mı? -> def_tel_kerem
- Sesini duyayım dedim {defne+2} -> def_tel_nasil
- Sonra ararım -> son
  Ara tabii. Açmazsam elim köpüktedir, küsme.
# def_tel_acik
Defne: On ile on bir arası buradayım. Yani sabah on, gece on bir. Kapı kapalıysa Selma Hanım'a sor, benden iyi bilir.
- Yolu göster {hedef:cizirti} -> son
  Haritana attım. Tabela biraz eğri, Kerem astı, dokunmaya kıyamıyorum.
- Uğrarım bir ara -> son
  “Bir ara” deyip altı ay sonra gelen var. Sen onlardan olma.
# def_tel_kerem
Defne: Değil, sanayide. “Beş dakikalık iş” dedi, o yüzden yemeği ikiye değil dörde koydum.
- Onu beklerken aç kalma {defne+1} -> son
  Kalır mıyım? Ben çoktan yedim. Onunkini de biraz yemiş olabilirim.
- Bir şey lazım mı? {defne+3} -> son
  Sağ ol, lazım değil. Ama sorman çok kibar, bunu Kerem'e örnek göstereceğim.
# def_tel_nasil
Defne: Ne güzel. İyiyim ben. Kırkbeşlik de iyi, az önce faturaların üstüne yattı, ödememe izin vermiyor.
- Akıllı kedi {defne+1} -> son
  Çok. Müdürlük boşuna verilmedi.
- Sana bir selam vereyim dedim {defne+2} -> son
  Aleykümselam, başım gözüm üstüne. Denizde dikkat et, hava dönecek diyorlar.
# def_tel_gece @ara_defne [saat<9]
Defne: Ceyhun? Saat kaç? Bir şey mi oldu, iyi misin?
- Uyku tutmadı {defne+1} -> def_tel_gece_uyku
- Yanlış bastım, uyu sen {defne-1} -> son
  Tamam. Korkuttun ama. Yarın kahveyi sen ısmarlıyorsun.
- İyiyim, sabah ararım -> son
  Sabah onda dükkândayım. Şimdi uyu, sen de insansın.
# def_tel_gece_uyku
Defne: Bana da olur. Bak, yöntemim var: Gözünü kapat, bir plağın ilk on saniyesini hayal et. Şarkı başlamadan uyuyorsun.
- Deneyeceğim {defne+2} -> son
  Dene. Olmazsa ara ama açmam, uyuyor olacağım. Yöntem çok iyi çünkü.
- Bende deniz sesi var {defne+1} -> son
  Doğru, sende orijinali var. O zaman sus ve dinle. İyi geceler kaptan.
";
    }
}
