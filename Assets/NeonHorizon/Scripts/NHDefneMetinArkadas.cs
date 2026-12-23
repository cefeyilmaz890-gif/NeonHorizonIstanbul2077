namespace NeonHorizon
{
    /// <summary>Kerem, Lara ve üçünün (Defne dahil) birlikte sohbetleri. Biçim: NHGraf açıklaması.</summary>
    public static class NHDefneMetinArkadas
    {
        public const string Metin = @"
// ================================================================ KEREM
# ker_dukkan @kerem
Kerem: C, bir şey soracağım, gülme. Dükkân açsak adı ne olsun? “C ve K Elektromekanik” diyorum, içime siniyor.
- Neden önce benim harfim? {kerem+2} -> ker_dukkan_harf
- “Kerem Usta ve Çırağı” {kerem+2} -> son
  Çırak sen misin? Tamam, sabah altıda gel, yerleri sil, çayı demle.
- Önce kirayı düşün {kerem-1} -> ker_dukkan_kira
# ker_dukkan_harf
Kerem: Alfabetik kardeşim, alfabetik. Yoksa sana iltimas mı geçeceğim?
- Tabelayı ben boyarım {kerem+3,ker_dukkan=1} -> son
  Eğri boyarsın, ben de düzeltmem. Millet “şu eğri tabelalı dükkân” diye bulur bizi.
- Ortaksam kasa bende {kerem+1,ker_dukkan=1} -> son
  Kasada ne olacak ki? İki somun, bir düğme, Defne'nin tokası.
# ker_dukkan_kira
Kerem: Düşündüm. Bostancı'da yer var, kirası uygun. Çatısı akıyor ama damlaların yerini ezberledim.
- Çatıyı birlikte yaparız {kerem+4,ker_dukkan=2} -> son
  İşte bunu duymak istedim. Sen merdiveni tut, ben düşerim, klasik düzen.
- Moda'ya yakın olsun {kerem+2,defne+1} -> son
  Moda'da kira mı ödenir lan? Defne'nin arka odasında iki metrekare var, oraya sığarız.
- Vazgeç bence {kerem-3} -> son
  Sen vazgeç dersen vazgeçmem ama bir hafta moralim bozulur. Bil yani.
# ker_dukkan_son @kerem! [ker_dukkan,kerem>=70]
Kerem: Dükkâna baktım. Mal sahibi yaşlı bir amca. “Ne yapacaksınız?” dedi, “bozulanı yaparız” dedim. Kirayı düşürdü.
- Hayırlısı olsun kardeşim {kerem+3} -> son
  Olsun. İlk işimiz amcanın radyosu. Ücret almayacağım, itiraz istemem.
- Kapora lazım mı? {kerem+2} -> ker_kapora
# ker_kapora
Kerem: Lazım da senden istemeye dilim varmaz. Yani... istemiyorum ama soruyorsan lazım.
- Al, borç değil ortaklık {para-15000,kerem+8,ker_ortak} -> son
  Lan... Gözüme bir şey kaçtı. Tamam, ortak. Bundan sonra çay parasını da bölüşürüz.
- Şu an sıkışığım {kerem+1} -> son
  Canın sağ olsun. Zaten amca bekler, acelesi yok, kemik gibi oturuyor orada.

# ker_defne @kerem [def_tanis,!telefonda]
Kerem: Defne'yle tanıştın ya, sana bir şey soracağım. Nasıl buldun? Dürüst ol. Ama iyi bir şey söyle.
- Sana fazla iyi {kerem+3,defne+1} -> ker_defne_biliyor
- Dükkânı da kendi gibi, sıcak {kerem+4,defne+2} -> son
  Değil mi lan? Kapıdan giriyorum, omzumdan bir şey iniyor. Ne iniyorsa.
- Menemen konusunda haklı [def_menemen=1] {kerem-1,defne+2} -> son
  Bitti. Arkadaşlığımız buraya kadarmış. Soğancısın sen.
- Soğansız konusunda yanındayım [def_menemen=2] {kerem+3} -> son
  Biliyordum! Kan çeker derler. Kan bağımız yok ama tava bağımız var.
# ker_defne_biliyor
Kerem: Biliyorum oğlum. Her sabah uyanınca “fark etmemiş daha” diyorum, seviniyorum.
- Fark etmiş de kalmış {kerem+4} -> son
  ... Şimdi böyle bir şey diyorsun, ben ne diyeyim. Yürü, yürü, gözüm sulandı rüzgârdan.
- Pikabın kablosunu da biliyor {kerem+3} -> son
  O kablo zaten gevşekti! Kaç kere anlatacağım size bunu!

# ker_implant @kerem [saat>=10]
Kerem: Geçen biri geldi, kolu kilitlenmiş. Güncelleme parasını ödememiş diye kolunu kapatmışlar. Adam çayını sol eliyle içti.
- Açabildin mi? {kerem+2} -> ker_implant_ac
- Okumadan imzalarsan olur {kerem-2} -> ker_implant_imza
- O yüzden mi istemiyorsun implantı? {kerem+1} -> ker_implant_korku
# ker_implant_ac
Kerem: Açtım. İki kablo, bir de dua. Para uzattı, almadım. Kolu açılınca ilk ne yaptı biliyor musun? Kızının saçını ördü.
- Eline sağlık {kerem+3,ker_kol} -> son
  Sağ ol. Şirket duyarsa başım belaya girer. Duymasın, sen de duymadın.
- Risk alıyorsun {kerem+1,ker_kol} -> son
  Alıyorum. Birinin eli kapanmışken elim kolum bağlı duramam, hem de kelimesi kelimesine.
# ker_implant_imza
Kerem: Kırk altı sayfa sözleşme C. Kolu kopmuş adama kırk altı sayfa okutuyorlar. Sen okur muydun?
- Okumazdım, haklısın {kerem+3} -> son
  Kimse okumaz. Onlar da onu biliyor zaten. Neyse, sinirlendim, simit alalım.
- Ben yine de okurdum {kerem-1} -> son
  Okursun, biliyorum. İlkokulda çikolatanın arkasını okuyordun. İki tane çikolata yemiştim o arada.
# ker_implant_korku
Kerem: Korku değil. İnsanın kafasının içi evidir. Evime kiracı almam, hele kirayı ben ödeyeceksem.
- Yarın hayatını kurtarırsa? {kerem+1} -> son
  O zaman konuşuruz. O zaman bile önce sana sorarım, sonra doktora.
- Doğru söylüyorsun {kerem+2} -> son
  Bazen doğru söylediğime ben de şaşırıyorum. Not al bunu, nadir oluyor.

# ker_mac @kerem [saat>=17]
Kerem: Akşam maç var. Kahvede mi izleyelim, teknede radyodan mı? Kahvede çay bardağı havada uçuyor, uyarayım.
- Kahvede, kalabalıkla {kerem+3} -> ker_mac_kahve
- Teknede, radyodan {kerem+3} -> ker_mac_tekne
- Maçla aram yok -> son
  Yalan! On yaşındayken duvara takım yazdın, babam sildirdi. Sildiren de bendim gerçi, gammazladım.
# ker_mac_kahve
Kerem: Tamam. Ön masa bizim, arkamızda Hayri Abi oturur, her pozisyona “ben demiştim” der. Bir kere demedi.
- O masaya çaylar benden {para-150,kerem+4} -> son
  Kral hareket! Hayri Abi bunu da demiştim diyecek, hazır ol.
- Hayri Abi'yle iddiaya girelim {kerem+2} -> son
  Girme, kaybedince seksen yaşında oluyor, kazanınca on sekiz.
# ker_mac_tekne
Kerem: Baban gibi. O da radyoyu direğe asardı, gol olunca düdük çalardı. Marina şikâyet ederdi, sonra onlar da çalardı.
- Düdük hâlâ duruyor {kerem+4} -> son
  Duruyor mu? O zaman bu akşam çalıyoruz. Yenilsek de çalıyoruz.
- Onu hatırlaman iyi geldi {kerem+4} -> son
  Hatırlarım tabii. O tekne benim de çocukluğum C, kirasız oturmuşum.

# ker_anne @kerem [saat>=9]
Kerem: Annem yine seni sordu. “Ceyhun üşütmesin, atkısı var mı?” diyor. Ben iki gün hastayım, bana “perdeyi tak” dedi.
- Ellerinden öperim, söyle {kerem+2} -> ker_anne_yemek
- Atkıyı kaybettim, söyleme {kerem+2} -> son
  Onu ben mi söylerim? Kadın üç günde örer, kaybettiğini duyarsa iki tane örer, ikincisi ceza.
- Sen iyi misin peki? {kerem+3} -> son
  Bak, soran da oldu. İyiyim. Yani öksürüyorum ama tempolu, müzik gibi.
# ker_anne_yemek
Kerem: Pazar günü sofraya bekliyor. Yaprak sarma, mercimek köftesi. Defne de geliyor, annem ona da seni övüyor artık.
- Geliyorum, pazar oradayım {kerem+4,ker_pazar} -> son
  Aç gel. Tok gelirsen annem alınır, aç gelirsen iki gün yürüyemezsin.
- Bu pazar zor {kerem-1} -> son
  Tamam, söylerim. Bir kap ayırır sana. O kabı geri getir, koleksiyonu eksiliyor.
# ker_pazar_son @kerem! [ker_pazar]
Kerem: Pazar günkü sofrayı unutamıyorum. Annem sana dördüncü tabağı koyarken gözündeki korkuyu gördüm.
- Üçüncüde bitmişti her şey {kerem+3} -> son
  “Beğenmedin mi?” dedi, yedin. Beğendin, yine koydu. O masanın çıkışı yok kardeşim.
- Hâlâ sarma rüyası görüyorum {kerem+3} -> son
  Güzel rüya. Annem “arada gelsin” dedi. “Arada” yarın demek.

# ker_cocukluk @kerem [kerem>=55]
Kerem: Hatırlıyor musun, sizin çatıdan havalanacağız diye uçurtma yapmıştık? Tente bezinden. Baban aylarca tenteyi aradı.
- Sen “rüzgâr yeter” demiştin {kerem+2} -> ker_cocuk_dizin
- Babam biliyordu bence {kerem+3} -> ker_cocuk_baba
# ker_cocuk_dizin
Kerem: Yetti ya işte, bir metre uçtum. Aşağı doğru ama uçtum. Dizimdeki iz duruyor, hava dönünce sızlıyor, meteoroloji benden soruyor.
- Yarın hava nasıl? {kerem+2} -> son
  Dur... Sol diz sakin. Güneşli. Bir şey olursa sol dize şikâyet edersin.
- Beni ağlattın o gün {kerem+2} -> son
  Sen ağladın, ben düştüm. Hesapta bir gariplik var ama seviyorum bu dostluğu.
# ker_cocuk_baba
Kerem: Biliyordu tabii. Uçurtmanın ipini kim düğümlemişti sanıyorsun? Biz o düğümü atamazdık. Denizci düğümüydü.
- ... Hiç fark etmemişim {kerem+5,ker_dugum} -> son
  Ben de geçen sene ustalıktan anladım. Söyleyecektim, doğru günü bekledim. Bugünmüş.
- O hep böyleydi {kerem+4,ker_dugum} -> son
  Sessiz sessiz yanımızdaydı. Sen de öylesin bazen, farkında değilsin.

# ker_araba @kerem [araba>=1]
Kerem: Yeni arabanın sesini dinledim. Üçüncü viteste hafif bir “tık” var. Onu bana bırak, gece uyuyamam yoksa.
- Al, ne istersen yap {kerem+3} -> son
  Ne istersem mi? Bu cümleyi bana bir daha söyleme C, tanıkların olmadığı yerde hele.
- Tık karakteri onun {kerem+1} -> son
  Karaktermiş. Pistonun karakteri mi olur? Tamam, bir hafta. Sonra kaçırıyorum arabayı.
- Beraber bakalım {kerem+4} -> son
  İşte o! Sen feneri tut. Yanlış yere tutacaksın, ben de söyleneceğim, güzel olacak.

# ker_yagmur @kerem [yagmur]
Kerem: Yağmur başladı mı aklıma sizin sokak gelir. Leğenleri kapının önüne dizip kâğıttan filo kurardık. Seninkiler hep batardı.
- Senin gemilerin naylondu, hile {kerem+3} -> son
  Ar-ge'ydi o! On yaşında ar-ge yapıyordum, kıymetim bilinmedi.
- Şimdi de batıyor bazen {kerem+3} -> son
  Batarsa çıkarırız. Yüzmeyi benden öğrenmedin ama çıkarmayı benden öğrendin.

# ker_para @kerem [para<5000]
Kerem: C, lafı uzatmayacağım. Elin dar bu ara, yürüyüşünden belli. Bende biraz var, sormadan söylüyorum.
- Al dersen almam {kerem+2} -> son
  Biliyorum, o yüzden buzdolabını doldurdum. Teknedekini. Anahtar saksının altındaymış, değiştir onu.
- Bir haftalığına alayım {para+5000,kerem+3} -> son
  Al. “Bir hafta” deyip not etme sakın, yoksa seninle konuşmam bir hafta.
- Bana acımana gerek yok {kerem-2} -> son
  Acımak mı? Lan altı yaşında simidinin yarısını kim verdi bana? Hesap kapatıyorum, sus.

# ker_tel_nasil @kerem [telefonda]
Kerem: Nasılım? Ellerim yağ, karnım aç, keyfim yerinde. Sıralama hep aynı, gün değişiyor.
- Ne üstünde çalışıyorsun? {kerem+2} -> ker_tel_is
- Defne nasıl? {kerem+2,defne+1} -> son
  Maşallah, benden iyi. Kırkbeşlik'le bir olup beni evin üçüncü kişisi yaptılar.
- Yemeğini ye önce {kerem+2} -> son
  Annem gibi konuştun. Tamam, bir dürüm söylüyorum. İki. İki dürüm.
# ker_tel_is
Kerem: Bir ekmek makinesi. Kendini fırın sanıyor, bağırıyor. Sahibi “geceleri konuşuyor” dedi, haklıymış, radyo çekiyormuş.
- Hangi kanal? {kerem+2} -> son
  Boğaz FM. Makine benden zevkli. Sökmeye kıyamadım, kadına “özellik” dedim.
- Kapat gitsin -> son
  Kapatılmaz. O makine yalnız yaşayan birinin mutfağında C. Bırak konuşsun.

// ================================================================ LARA
# lar_duvar @lara
Lara: Şu duvara bak. Dört kat boya, altında 2040'tan bir “kiralık oda” yazısı. Şehir unutmuyor, üstünü boyuyorlar sadece.
- Kazıyıp açalım mı? {lara+3} -> lar_duvar_ac
- Fotoğrafını çekelim {lara+2} -> son
  Çek. Ama ışık soldan gelsin, sen de kadraja girme. Tamam, gölgen kalabilir.
- Duvar işte {lara-2} -> son
  Bir gün bir duvarı özleyeceksin C. O gün beni ara, “demiştim” demeyeceğim. Belki bir kere.
# lar_duvar_ac
Lara: Tırnağınla olmaz, bende spatula var. Neden çantamda spatula var, onu sorma.
- Neden çantanda spatula var? {lara+2} -> son
  Çünkü mala sığmadı. Hadi, bekçi iki sokak ötede, yedi dakikamız var.
- Ben nöbet tutarım {lara+3,lar_suc} -> son
  Islık çalarsan kaçarım, türkü söylersen kalırım. Şarkı söylersen utancımdan kaçarım.
# lar_suc_son @lara! [lar_suc]
Lara: Hatırlıyor musun, o duvardaki yazıyı açmıştık? Dün altına biri cevap yazmış: “Oda hâlâ boş.” Tüylerim diken diken oldu.
- Belki gerçekten boştur {lara+3} -> son
  Kapıyı çaldım. Yaşlı bir adam açtı, “kırk yıldır soran olmadı” dedi. Çay içtik, belgesele girdi.
- Biri seninle eğleniyor {lara+1} -> son
  Olabilir. Güzel eğleniyor ama. Şehirle şakalaşmanın en ucuz yolu.

# lar_belgesel @lara [!lar_belge]
Lara: “Kaybolan Mahalleler” için bir ses arıyorum. Anlatıcı. Profesyonel istemiyorum, bir şey kaybetmiş biri gibi konuşsun.
- Ben okurum {lara+5,lar_belge=1} -> lar_belge_sen
- Defne tanır böyle birini {lara+2,defne+1,lar_belge=2} -> son
  Defne'nin kulağı altın. Onu ararım. Sen de ararsın, ikimizi birden kıramaz.
- Yapay ses kullan {lara-3} -> son
  Kaybolan mahalleyi, mahalleyi kaybettiren şeye mi okutayım? Şaka yaptığını varsayıyorum.
# lar_belge_sen
Lara: Sen mi? Bir cümle söyle bakayım. “Burada bir fırın vardı.” Öyle, düz söyle.
- Burada bir fırın vardı {lara+3} -> son
  ... Tamam. Seni buldum. Bir daha söyleme, kayıtta söyle. Bozulmasın.
- “Vardı” derken yutkundum {lara+3} -> son
  Fark ettim. O yutkunmayı kesmeyeceğim, film zaten oradan başlayacak.
# lar_belge_son @lara! [lar_belge]
Lara: Belgeselin ilk on dakikası bitti. Fikirtepe'de duvara yansıttım, sandalye getirdiler. On yedi sandalye saydım, biri beşikti.
- Keşke orada olsaydım {lara+3} -> son
  Ön sırada bir sandalye boş kaldı. Senin içindi, kimseye oturtmadım.
- Ne dediler? {lara+3} -> son
  Bir kadın “bizim pencere” dedi, başka bir şey demedi. Daha iyi bir eleştiri okumadım.

# lar_mavi @lara [lara>=40]
Lara: Saçım neden mavi, onu soran çok oluyor. Sen hiç sormadın. Bu da bir çeşit cevap sanırım.
- Anlatmak istersen dinlerim {lara+4} -> lar_mavi_anne
- Yakışıyor, sebep aramadım {lara+3} -> son
  İşte en tembel ve en güzel iltifat. Kabul ediyorum.
- Denizle karışıyor, seni bulamıyorum {lara+3} -> son
  Güzel. Bulunmak istemediğim günler için birebir. Bugün o günlerden değil.
# lar_mavi_anne
Lara: Annem resim yaparken mutlaka bir yere mavi koyardı. “Göz orada dinlensin” derdi. Ben de insanlar bana bakınca dinlensin diye...
- Dinleniyorum {lara+5,lar_mavi} -> son
  ~ Bir an sana bakıyor, sonra kapüşonunu çekiyor: “Bunu söyleyip yürümeye devam edemezsin C. Yürü.”
- Annen gurur duyardı {lara+3,lar_mavi} -> son
  Bilmiyorum. Bilmek isterdim. Neyse, konu değiştirme hakkımı kullanıyorum.
- Ben daha çok yoruluyorum ama {lara+2} -> son
  Hah! O da sanatın bir işlevi. Alış.

# lar_gece @lara [gece]
Lara: Gece yürümeyi seviyorum. Gündüz şehir bir şey satıyor, gece bir şey itiraf ediyor.
- Bu gece ne itiraf ediyor? {lara+3} -> lar_gece_itiraf
- Üşümüyor musun? {lara+2} -> son
  Üşüyorum. Ceketini isteyecektim, vazgeçtim, klişe oldu. Ama verirsen itiraz etmem.
- Gece tehlikeli {lara-1} -> son
  Gündüz imzalattıkları kâğıtlar daha tehlikeli. Gece en azından ayak sesi duyuyorsun.
# lar_gece_itiraf
Lara: Yorgun olduğunu. Bak, şu apartmanda dört pencere yanıyor. Dördü de mavi, ekran ışığı. Biri turuncu, bak, orada biri konuşuyor.
- Turuncu pencereye gidelim {lara+3} -> son
  “İyi akşamlar, pencerenizi beğendik.” Bunu bir gün gerçekten yapacağım, sen de yanımda olacaksın.
- Bizim pencere ne renk? {lara+4} -> son
  Teknenin lumbozu mu? Sarı. Biraz kirli sarı. En sevdiğim renk olabilir, maviden sonra.

# lar_yagmur @lara [yagmur]
Lara: Yağmurda neon suya akıyor, bak. Reklam panosu yerde anlamsız bir resim oluyor. Şehrin en iyi sergisi, giriş bedava.
- Şu mor birikinti benim favorim {lara+3} -> son
  İyi göz. Kompozisyonu bozmadan etrafından dolaş. Bastın. C, bastın!
- Bir çay içelim, ıslandın {lara+3} -> son
  Olur. Ama camın kenarı. Sergiyi yarıda bırakmam.

# lar_ask @lara [ask]
Lara: Dün gece bir şey çizdim, sana göstermeyecektim. Teknenin dümeninde bir el. Senin elin, parmağındaki yara izinden belli.
- Ne zaman baktın o kadar dikkatli? {lara+4} -> son
  Hep bakıyorum. Sen denize bakarken müsait oluyor.
- Bende kalsın mı? {lara+3} -> son
  Hayır, bende kalsın. Sende aslı var, bana kopyası lazım.
- O izin hikâyesi komik ama {lara+4} -> son
  Biliyorum, konserve kapağı. Kerem anlattı. Ben yine de fırtına diye anlatacağım herkese.

# lar_soru @lara [lara>=55]
Lara: Bir soru. Yarın sabah uyandın, bütün ekranlar kapanmış. İlk ne yaparsın?
- Kerem'i ararım, telefonsuz {lara+2,kerem+1} -> son
  Camına taş atarak yani. O zaten uyanmış olur, sevinçten.
- Seni bulmaya çıkarım {lara+5} -> son
  Bulamazsın, ben de seni aramaya çıkmış olurum. İskelede buluşalım, anlaştık mı?
- Biraz daha uyurum {lara+3} -> son
  Dürüst cevap. Belki de devrim budur, herkes iyice uyur.

# lar_siradan @lara
Lara: Bugün hiçbir şeyin peşinde değilim. Kamera çantada, boya evde. Biraz garip hissediyorum, elim kolum boş.
- O elle bir simit tut {lara+3} -> son
  Yarısını martıya veriyorum, baştan söyleyeyim. Kendi yarımdan vereceğim, korkma.
- Dinlenmek de iş {lara+2} -> son
  Kötü yapıyorum ama işi. On dakikadır dinleniyorum, üç fikir buldum.
- Bir iş bulalım sana {lara+1} -> son
  Bulma! Bugün ekmek alıp eve gitmiş bir insan olmak istiyorum. Belki yolda bir duvara bakarım.

# lar_tel_nasil @lara [telefonda]
Lara: İyiyim. Bir buçuk saattir bir teyzenin balkonundayım, sokağı çekiyorum. Teyze beni yemekle rehin aldı.
- Kaçmana yardım edeyim mi? {lara+2} -> son
  Sakın. İçli köfte geliyor. Bu operasyon uzun sürecek.
- Balkondan ne görünüyor? {lara+3} -> son
  Çamaşır, iki kedi, bir de yıkılacak bina. Teyze her birinin adını biliyor. Binanınkini de.
- Teyzeye selam {lara+2} -> son
  Söyledim. “Evli mi?” diye soruyor. Kapatıyorum ben.

# lar_siddet @lara! [olay_siddet>=3]
Lara: Bir görüntü düştü önüme C. Sokakta silah, koşan insanlar. Yüzün net değil ama yürüyüşün belli. Silmedim, sana soruyorum.
- Kendimi korudum {lara+2} -> son
  Buna inanmak istiyorum. İnanıyorum da. Ama o karede koşan bir çocuk var, onu da gör.
- Sil onu {lara-4} -> son
  Ben kimsenin dosyasını silmem, seninkini de. Ama yayınlamam da. Bunun ne demek olduğunu düşün.
- Haklısın, o yola girmek istemiyorum {lara+4} -> son
  Bunu duymam lazımdı. Hadi yürüyelim biraz. Hiç konuşmasak da olur.

// ================================================================ KEREM + LARA (Defne yokken)
# eki_yemek @ekip
Kerem: Karar verin artık! Yarım saattir “fark etmez” diyorsunuz, midem ikinize de küstü.
Lara: Fark etmez dedim çünkü ne desem lahmacuna bağlıyorsun.
- Lahmacun {kerem+2} -> eki_lahmacun
- Balık ekmek {lara+2,kerem+1} -> son
  Lara: Teşekkürler. Deniz kenarında, ayakta, medeniyetin zirvesi.
  Kerem: Tamam ama turşu suyunu ben ısmarlarım, acısından.
- Herkes kendi yemeğini alsın -> son
  Kerem: Kardeşlik bitti, resmen bitti. Ben sizin tabaktan da yiyeceğim ama.
# eki_lahmacun
Kerem: Demokrasi kazandı!
Lara: Bir oy sen, bir oy C. Buna koalisyon denir.
- Yanında ayran, Lara'ya iki limon {lara+3,kerem+2} -> son
  Lara: Limonu hatırladın. Peki, muhalefeti yumuşattın.
- Azınlık haklarını koruyoruz {lara+2,kerem+1} -> son
  Kerem: Yazın bir kenara, bir dahaki sefer Lara seçer. Umarım lahmacun seçer.

# eki_resim @ekip
Lara: Kerem, kıpırdama iki dakika. Profilini çiziyorum.
Kerem: Burnumu küçük yap. Yani gerçekçi küçük. Anladın sen.
- Burnu şehrin simgesi, dokunma {lara+2,kerem+1} -> son
  Kerem: Kız Kulesi, Çamlıca, Kerem'in burnu. Turist çeker valla.
- Bana bak, ben çizilirim {lara+3} -> son
  Lara: Senin yüzün zor. Tam çiziyorum, bir şey düşünüyorsun, değişiyor.
- Kerem iki dakika duramaz -> son
  Kerem: Dururum! Bak duruyorum. Sıkıldım. Kaç saniye oldu?
  Lara: On bir.

# eki_inanc @ekip
Kerem: Ben diyorum ki bu şehir kendi kendini tamir eder. Lara diyor ki etmez, birileri ışığı tutmalı.
Lara: Ve o birileri hep yoruluyor Kerem. Bir düşün bunu.
- Lara haklı {lara+3} -> eki_isik
- Kerem haklı {kerem+3} -> eki_tamir
- Biriniz ışığı tutsun, biriniz tamir etsin {lara+2,kerem+2} -> son
  Lara: Diplomat olmuş bu çocuk.
  Kerem: Defne'nin kahvesinden. Kafa açıyor.
# eki_isik
Lara: Teşekkür ederim. Yazılı da isterim.
Kerem: Tamam, ışığı ben tutarım. Zaten hep feneri ben tutuyorum, C yanlış yere tutuyor.
- Doğru, itiraf ediyorum {kerem+2} -> son
  Kerem: Kayda geçti. Lara, kamerayı kapatma sakın.
# eki_tamir
Kerem: Şehir makine gibi. Bir dişli atlar, öbürü yükü alır. Teknik konuşuyorum.
Lara: Yükü alan dişlinin adı da var ama. Onu diyorum ben.
- O dişliye bir çay borcumuz var {lara+2,kerem+2} -> son
  Lara: Bunu bir duvara yazacağım. Çay kısmını da.

# eki_gece @ekip [gece]
Kerem: Şu anda annem olsa “bu saatte sokakta ne işiniz var” derdi. Vallahi ne işimiz var?
Lara: Yaşıyoruz Kerem. Bu saatte ucuz.
- Bir tur daha, sonra tekne {lara+2,kerem+2} -> son
  Kerem: “Bir tur daha” dediğinde sabah oluyor hep. Neyse, montum kalın.
- Şarkı söyleyelim {kerem+3,lara+1} -> son
  Kerem: ♪ Yavaş yavaş geliyor bahar... ♪
  Lara: Üçüncü kattan terlik gelecek şimdi. Şimdi. Geldi.
- Herkes evine, yorgunum {lara-1} -> son
  Lara: Tamam. Yazık oldu bu geceye, yarın gece belki böyle olmaz.

// ================================================================ KEREM + DEFNE (oyuncu dükkânda, Kerem yanında)
# cif_giris @cift [def_tanis]
Kerem: Hanımefendi, bir şikâyetim var. Bu dükkânda çok güzel biri çalışıyor, müşterinin eli ayağına dolaşıyor.
Defne: Şikâyet formu arkada, beyefendi. Doldururken bana bakmayın, yazınız kayıyor.
- Ben bir plaklara bakayım {defne+2,kerem+2} -> cif_plak
- Ben de buradayım, hatırlatayım {defne+2,kerem+1} -> son
  Defne: Ay Ceyhun! Kusura bakma. Bu adam gelince ses ayarım bozuluyor.
  Kerem: Bizi ayıran tek şey sensin kardeşim. Yani ortadaki masa. Çayını oraya koydum.
# cif_plak
~ Rafların arkasından gülüşlerini duyuyorsun. Kerem fısıldadığını sanıyor, bütün Moda duyuyor.
Defne: Yakandaki yağ lekesi kalp şeklinde. Bilerek mi yaptın?
Kerem: Yok ama öyle bir ustalığım varmış demek ki.
- Kalp değil o, conta izi {kerem+2,defne+2} -> son
  Defne: Ceyhun, bu contayı çerçeveletirim ben.
  Kerem: Bozma şurada kurduğum havayı lan!
- Duymamış gibi yap {defne+2} -> son
  Kerem: C'nin sırtı bize dönük ama omuzları gülüyor, bak.

# cif_menemen @cift [def_menemen]
Defne: Kerem, Ceyhun da cevap verdi menemen meselesine. Mahkeme kararı gibi, saygı göstereceksin.
Kerem: Benim temyiz hakkım var. Ustam, soğan dediğin menemenin sesini bastırır, sen sesçisin, anlarsın.
- Yarı soğanlı yarı soğansız {defne+2,kerem+2} -> son
  Defne: Tek tavada mı? Sınır çizgisi ne olacak?
  Kerem: Biber. Biberden sınır. C, sen dâhisin.
- Ben ikisini de yerim {defne+2,kerem+2} -> son
  Kerem: En akıllımız bu. Karnı hep tok, vicdanı hep rahat.
- Bu kavgaya bir daha girmem {defne+1} -> son
  Defne: Akıllıca. Pazar günü yine de gel, izleyici sırası kahvaltılı.

# cif_yorgun @cift [saat>=17]
Defne: Ellerine bak, yine kesmişsin. Otur şuraya.
Kerem: Bir şey değil Defnem, vida benden daha kötü durumda.
~ Defne çekmeceden küçük bir kutu çıkarıyor. Kutunun üstünde “Kerem” yazıyor. Belli ki sık açılıyor.
- Seni düşünen biri olması güzel {kerem+4,defne+2} -> son
  Kerem: Güzel mi? Şu kutuya bak C. Üstünde adım yazıyor. Bana kimse kutu ayırmamıştı.
  Defne: Çünkü kimsenin çekmecesi bu kadar yara bandı görmemiştir. Kıpırdama.
- Eldiven diye bir şey var {defne+3} -> son
  Defne: Teşekkür ederim Ceyhun! Yalnız değilmişim.
  Kerem: Eldivenle vidayı hissedemiyorum. Tamam, tamam, bakma öyle. Takacağım.

# cif_dans @cift [gece]
~ Defne plağı çeviriyor. Yavaş bir vals. Kerem elini üstüne siliyor, sonra uzatıyor.
Kerem: Usta, bir dans? Ayağına basarsam bakım garantisi veriyorum.
Defne: Geçen sefer verdiğin garanti hâlâ sürüyor, sol ayak parmağım şahit.
- Müziği biraz açıyorum {defne+3,kerem+3} -> son
  ~ Dükkânın ortasında, plak kutularının arasında dönüyorlar. Kırkbeşlik tezgâhtan jüri gibi izliyor.
  Kerem: Sakın bunu tekneye götürüp anlatma. Anlat ya, anlat.
- Ben çayları tazeleyeyim {defne+2,kerem+2} -> son
  Defne: Üç dakika sonra gel. Bu parçanın sonu güzel, kaçırmak istemiyoruz.

# cif_calisma @cift
Kerem: Defne'nin mikserini yaptım. Sesçiler buna “mikser” diyor, ben de mutfaktaki sandım, çırpıcı taktım.
Defne: Bir haftadır bas sesini çırpıyor, inanır mısın, fena da olmadı.
- Patentini alın {defne+2,kerem+2} -> son
  Kerem: Adı hazır: Çırpılmış bas. Defne'nin payı yüzde elli bir, patron o.
  Defne: Kırk dokuzu da kedinin. Sana maaş veriyoruz.
- Ustaya bir daha emanet etme {defne+2,kerem+1} -> son
  Defne: Ederim. Bozsa da güldürüyor, garanti kapsamı geniş.

# cif_is @cift [saat>=12]
Defne: Büyük bir firma dükkânı almak istedi. İsim kalsın, rafları biz dolduralım, dediler. Kerem'e söyledim, tek kelime etmedi.
Kerem: Etmedim çünkü dükkân senin. Ne desen yanındayım. İçimden bağırdım ama, onu da söyleyeyim.
- Sen ne istiyorsun Defne? {defne+4} -> son
  Defne: Kapıyı ben açayım, ben kapatayım. Bu kadar. Yarın da böyle söyleyeceğim onlara.
  Kerem: Bağırabilir miyim artık? Helal olsun!
- Teklif iyiyse düşün {defne+1} -> son
  Defne: Düşündüm. İki gece. İkinci gecenin sonunda rüyamda dükkânda reklam çaldı, kalkıp plak sildim.
- Kerem'in susması büyük olay {kerem+2,defne+2} -> son
  Defne: Öyle! Bir insan susarak bu kadar gürültü yapabilir mi, yapıyor.

// ================================================================ ÜÇÜ BİRDEN (Defne + Kerem + Lara)
# uc_foto @uclu
Lara: Kimse poz vermesin. Yan yana duracaksanız bile yanlışlıkla durun.
Defne: Kerem, omzuma yanlışlıkla mı sarıldın?
Kerem: Tamamen kaza. Tutanak tutalım, bir süre böyle kalmamız gerekecek.
- Beni de alın kadraja {lara+2,defne+2,kerem+2} -> uc_foto_cek
- Ben çekeyim, Lara da girsin {lara+4,defne+1} -> uc_foto_lara
# uc_foto_cek
Lara: Üç, iki... C, denize değil bize bak. Gözün hep kaçıyor.
Defne: Kırkbeşlik de girdi, tamam, aile tamam.
- Bunu saklayalım {lara+2,defne+2,kerem+2,uc_foto} -> son
  Lara: Basacağım. Ekranda değil, kâğıtta. Kâğıt şarj istemiyor.
# uc_foto_lara
Lara: Ben mi? Ben hep bu taraftayım, öbür tarafta ellerimi nereye koyacağımı bilmiyorum.
Defne: Koluma gir. Oldu işte. Bak, tam sığdık.
- Kıpırdamayın, çok güzel {lara+3,defne+2,kerem+1,uc_foto} -> son
  Lara: On yıldır ilk defa bir fotoğrafta varım. Bulanıksa söyleme, öyle severim.
  Kerem: Bulanık değil, C'nin eli titremiş. Demek ki duygulanmış, vay be.
# uc_foto_son @uclu! [uc_foto]
Defne: Fotoğrafı tezgâhın arkasına astım. Müşteriler “aileniz mi?” diye soruyor.
Kerem: Ne diyorsun peki?
Defne: “Evet” diyorum. Ne uzatayım.
- Doğru söylüyorsun {defne+3,kerem+2,lara+2} -> son
  Lara: Kimse bana bakmasın, gözüme boya kaçtı.
  Kerem: Bugün boya yapmadın ki.
- Kirayı da bölüşelim o zaman {kerem+2,defne+2} -> son
  Kerem: Aile dediğin zaten ortak borçtur. Hoş geldin kardeşim.

# uc_oyun @uclu
Defne: Oyun oynuyoruz. Ben bir ses çalacağım, ne olduğunu bileceksiniz. Kaybeden bardakları yıkar.
Kerem: Ben hazırım. Kulağımla motor teşhis ediyorum ben.
Lara: Kerem'in kaybedeceği şimdiden belli, en çok o konuşuyor.
~ Defne düğmeye basıyor: Metalik bir gıcırtı, arkasından boğuk bir “tok”.
- Vapurun iskeleye yanaşması {defne+3} -> uc_oyun_dogru
- Eski bir asansör {kerem+1} -> uc_oyun_yanlis
- Kerem'in dizi {lara+2,defne+2} -> uc_oyun_diz
# uc_oyun_dogru
Defne: Doğru! Halat gerilirken çıkan ses. Denizciye haksızlık oldu biraz.
Kerem: İtiraz ediyorum, bu adam o sesle uyuyor zaten!
- Bardaklar seni bekliyor Kerem {kerem+1,lara+1,defne+1} -> son
  Lara: Ben kurularım. Yıkamaya acıdım, kurulamaya yardım ederim.
- Hep beraber yıkayalım {kerem+3,defne+2,lara+2} -> son
  Defne: O lavabo iki kişilik ama deneriz. Kerem sen köpük olma, çekil.
# uc_oyun_yanlis
Defne: Yaklaştın, vapurdu. İskeleye yanaşma anı.
Lara: Denizci vapuru tanımadı. Bunu bir duvara yazmam lazım.
- Yaz, altına imza atarım {lara+3} -> son
  Lara: Sportmence. Bardakların yarısı benden o zaman.
- Uykusuzum, sayılmaz {kerem+2} -> son
  Kerem: Sayılmaz tabii! Ben de uykusuzum, ben de yıkamıyorum. Kural kuraldır.
# uc_oyun_diz
~ Üç saniyelik sessizlik. Sonra Lara gülmekten tabureden kayıyor.
Defne: Yanlış ama puan veriyorum. Bugüne kadarki en iyi cevap.
Kerem: Dizim bir gün hakkını arayacak, avukatı da ben olacağım.
- Dizine çay ısmarlıyorum {para-75,kerem+4,defne+2,lara+1} -> son
  Kerem: Sol dizim şekersiz içiyor. Eyvallah kardeşim.
- Tamam tamam, bardaklar bende {defne+3,kerem+2} -> son
  Defne: Kerem, bak ve öğren. Gönüllü diye bir şey varmış.

# uc_sehir @uclu [saat>=16]
Lara: Yirmi yıl sonra bu sokakta ne kalır sizce? Tek şey söyleyin.
Kerem: Kedi. Kedi her türlü kalır.
Defne: Selma Hanım. Kadın bizi de gömer, tabelayı da.
- Biz kalırız {defne+3,kerem+3,lara+3} -> uc_sehir_biz
- Deniz {lara+3} -> son
  Lara: Umarım. Onu bile taşımaya kalkarlar, ihale açarlar.
  Kerem: Taşısınlar bakalım, C arkasından gider, geri getirir.
- Hiçbir şey kalmaz {lara-1,defne-1} -> son
  Defne: Olsun. Bugün var ya. Çayını iç, bugün soğuyor.
# uc_sehir_biz
Defne: Yaşlanınca aynı masaya otururuz. Kerem duymaz, Lara dinlemez, sen de denize bakarsın. Hiçbir şey değişmez yani.
Kerem: Ne dedin?
Lara: Başladı bile.
- O masayı şimdiden ayırtıyorum {defne+3,kerem+2,lara+2} -> son
  Defne: Ayrıldı. Cam kenarı, rezervasyon adı “Bizimkiler”.
- Kerem'in kulağına aparat alalım {kerem+2,lara+1} -> son
  Kerem: Abonelikli olmasın da ne takarsanız takın.

# uc_yagmur @uclu [yagmur]
Kerem: Yağmur bastırdı, dükkânda mahsur kaldık. Bir plak, bir demlik, dört insan. Allah'tan iyi yerde yakalandık.
Defne: Beş. Kırkbeşlik alındı şimdi.
Lara: Elektrik de gidip geliyor. Gelsin gitsin, mum var mı?
- Mumu ben yakarım {defne+2,lara+2} -> uc_yagmur_hikaye
- Ben biraz sigortaya bakayım {kerem+2} -> son
  Kerem: Dur, beraber bakalım. Sen feneri tut.
  Lara: Yanlış yere tutuyor yine, buradan görüyorum.
# uc_yagmur_hikaye
~ Mum ışığında herkes sırayla bir şey anlatıyor. Sıra sana geliyor, üçü de bekliyor.
Defne: Zorunda değilsin. Ama biz sabaha kadar buradayız, yağmur öyle diyor.
- Babamın bana öğrettiği düğümü anlat {defne+4,kerem+4,lara+4} -> son
  ~ Kimse lafını kesmiyor. Bitince Kerem masadaki ipi sana uzatıyor. Dördünüz de o düğümü öğreniyorsunuz.
- Komik bir şey uydur {kerem+3,defne+2,lara+2} -> son
  Kerem: Bu hiç yaşanmadı! Yaşansa yanında ben olurdum. Ama güzel anlattın, devam et.
- Susup dinlemeyi seç {lara+2,defne+2} -> son
  Lara: Bu da bir hikâye. Sessiz olanlarından.
";
    }
}
