# NEON HORIZON: İSTANBUL 2077

> **25 Aralık 2026:** Ana belge artık `Docs/GDD_v3.3.md`. Bu belge silinmedi; içindeki fikirler oraya uyarlandı (bölüm 23). Çelişki olursa v3.3 geçerlidir.
## Oyun Tasarım Belgesi (GDD) ve Proje Raporu

Sürüm 1.0 · 25 Aralık 2026 · Motor: **Unity 6 (URP)**

**Durum etiketleri:** ✅ Var (kodda bulunuyor; hepsi elle oynanıp denenmiş değil) · 🟡 Kısmen · ⬜ Planlanan (öneri)

---

## 1. Özet

> İki çocukluk arkadaşı, dört şirketin bir düğmeyle kapatabildiği bir İstanbul'da, kimsenin malı olmaması gereken bir bilincin kaderine karışır.

| Başlık | Tanım |
|---|---|
| Tür | Açık dünya aksiyon RYO |
| Kamera | Birinci ve üçüncü şahıs |
| Mekân | 2077, İstanbul Anadolu Yakası |
| Platform | Windows PC |
| Hedef kitle | 16+ (öneri); açık dünya, hikâye ve sürüş sevenler |
| Süre hedefi | Ana hikâye 12–18 saat, toplam 30–40 saat (onay bekliyor) |

### Temel sütunlar
1. **İstanbul bir karakterdir.** Vapur, martı, kahve, mahalleli; teknoloji kadar gündelik hayat.
2. **Kardeşlik.** İlişkiler sayı olarak değil davranışla görünür.
3. **Her işe birden çok yol.** Gizlilik, hack, konuşma, para, bağlantı, çatışma.
4. **Seçim sonradan döner.** Her önemli karar en az bir kez sonraki perdede sonuç verir.
5. **Özgün kimlik.** Başka bir cyberpunk oyununun İstanbul kopyası değildir.

---

## 2. Görsel hedef

### İki kademeli hedef

| Kademe | İçerik | Koşul |
|---|---|---|
| **Ulaşılacak hedef** | GTA V'e yakın okunurluk ve yoğunluk, sinematik ışık, ıslak zemin yansımaları, dolu iç mekânlar | RTX 2060, 1080p, en az 60 FPS, 100 GB altı |
| **Uzun vadeli vizyon** | Cyberpunk 2077 düzeyi atmosfer, ışın izleme | URP'de path tracing yok. HDRP'ye geçiş ayrı bir proje sayılır; bu sürümde planlanmıyor |

Kalite farkı esas olarak ışın izlemeden değil, **doku, model, ışık yerleşimi ve animasyondan** kapatılacak.

### Bölge sahneleri

| Sahne | Işık ve atmosfer | Çevreyle anlatım | Durum |
|---|---|---|---|
| Kadıköy arka sokakları | Neon tabelaların ıslak parke taşında yansıması, buhar, dar gökyüzü | Kepenk yazıları, sökülmüş implant ilanları, kediler | 🟡 |
| Ataşehir Finans Merkezi | Soğuk beyaz ışık, sisi delen cam kuleler | Boş ve temiz meydanlar, sürekli dönen kameralar | 🟡 |
| Üsküdar iskeleleri | Boğaz sisi, sarı iskele lambaları, vapur farı | Ahşap yalıya sonradan takılmış antenler ve kablolar | 🟡 |
| Tuzla / Pendik tersaneleri | Paslı vinçler, kaynak kıvılcımı, turuncu duman | Yarım kalmış gövdeler, terk edilmiş servis durakları | ⬜ |
| Eski apartmanlar | Cepheyi kaplayan holografik sokak sanatı | Lara'nın kaybolan mahalle kayıtları | 🟡 |

---

## 3. Hikâye ve karakterler

Ayrıntılı kanon: `Docs/HIKAYE.md`. Oradaki **[YENİ]** öğeler onaylanana kadar öneridir.

### Ana karakterler

| | **Ceyhun "C"** (oynanan) | **Kerem** (yoldaş) |
|---|---|---|
| Arketip | Borçsuz kalmak isteyen yalnız operatör | Sadık tamirci, ekibin vicdanı |
| Geçmiş | Kalamış'ta babasının teknesinde yaşar | Çocukluk arkadaşı, "kardeş" |
| Yetenek | Hack, denizcilik, silah | Elektronik, mekanik, araç |
| İstek | Kimseye borçlu olmamak | Ceyhun'u kaybetmemek |
| Korku / yara | Babasının 2061'de durgun denizde kayboluşu | Ceyhun'u bir makineye kaptırmak |
| Değişmez kural | Hiçbir şirketin adamı olarak başlamaz | İhanet etmez, ama susmaz |

### Diğer karakterler
- **Lara Aksu:** dijital sanatçı ve bağımsız medyacı. Romantizm mümkün, zorunlu değil. ✅
- **Defne:** kendi konuşma akışı ve ilişki değeri olan yan karakter. ✅ (HIKAYE.md'ye henüz işlenmemiş)
- **SEY-7:** yedi insanın örüntüsünden doğan bilinç. Düşman olarak başlar, ortak olabilir. 🟡
- **Ferda Arkan, Tuna Saygın, Dr. Nermin Aksu, İlyas Kaptan:** ⬜ onay bekliyor.

### Bağ, sadakat ve hayatta kalma ⬜
Kerem ihanet etmez; bu yüzden seçimler sadakatini değil **yakınlığını, riskini ve yanında olup olmayacağını** değiştirir.

| Seçim | Kerem'e etkisi | Oyuna etkisi |
|---|---|---|
| Bağlantı krizini söylemek | Yakınlık artar | Sonraki görevde planı birlikte kurarsınız |
| Saklamak | Öğrenince araya mesafe girer | Bazı işlere gelmez |
| Tedavisi için şirket parçasını kabul etmek | Hayatı güvende, borçlanırsınız | Konsey anlaşması yolu açılır |
| Parçayı reddetmek | İyileşme uzar | Kerem bir süre sahaya çıkamaz, yeni bir yan iş açılır |
| Onu geride bırakıp iş almak | Sitem eder | Ortak hareketler kilitlenir |

Kerem'in kalıcı ölümü önerilmez: kanonun 2. kuralı ve son sahne (sabah onun araması) buna dayanıyor.

### Yapı
4 perde, 28 görev: **Kıvılcım → Derinlik → Çatlak → Ufuk**. Finaller seçim bayraklarına ve SEY-7 güvenine bağlı. İlk oynanabilir hedef yalnız Görev 1–3.

---

## 4. Dünya

### Siyasi ve toplumsal iklim
İklim krizi, ekonomik çöküş ve göç şehri değiştirdi. Kimlik, sağlık implantı, ulaşım, para ve hafıza desteği şirket altyapısında. Hayat kolaylaştı ama bir düğmeyle kapatılabilir hâle geldi.

### Şirketler

| Şirket | Görünen yüz | Gerçek güç |
|---|---|---|
| Abıhayat | Sağlık, biyoteknoloji | Sinir sistemi, hafıza |
| Yatağan | Güvenlik | Özel ordu, tahmin sistemi |
| Uluğbey | Telekom | Veri omurgası |
| Kadırga | Denizcilik, lojistik | Liman, kaçak sevkiyat |

### Sokak çeteleri ✅
| Çete | Reis |
|---|---|
| Kepenkçiler | Kepenk Rıfkı |
| Usturalar | Jilet Nermin |
| Kara Poyraz | Reis Poyraz |
| Parazitler | Cızırtı Bekir |
| Dikenler | Diken Zehra |

Nöbetçiler yenildikçe çetenin gücü düşer, sıfırlanınca reisle çatışma açılır. Kazanılan semt her gün fon öder ve bazen geri saldırıya uğrar.

### Bölgeler

| Bölge | Kimlik | Oynanış | Gruplar (öneri) | Durum |
|---|---|---|---|---|
| Ataşehir ve Finans Merkezi | Kurumsal, steril | Sızma, veri hırsızlığı, drone | Yatağan güvenliği, yöneticiler | 🟡 |
| Kadıköy / Moda / Bahariye | Yeraltı, isyan, neon pazar | Müzik mekânı, hacker işleri, implant kliniği | Çeteler, esnaf, korsan yayıncılar | ✅ |
| Üsküdar / Kuzguncuk / Beylerbeyi / Çengelköy | Eski doku, kaçakçı kıyısı | Tekne kaçakçılığı, gece teslimatı | Kadırga'nın kayıt dışı ağı | 🟡 (Çengelköy ⬜) |
| Bostancı / Maltepe / Tuzla | Sanayi ve kıyı yayılması | Araç parçalama, modifiye, tersane baskını | Parça atölyeleri, liman işçileri | 🟡 Bostancı; Maltepe, Tuzla ⬜ |
| Aydos ve Şile çeperi | Kirli orman, boşaltılmış toprak | Göçebe takası, araçla keşif | Göçebeler, başıboş yapay zekâ sığınakları | ⬜ |

**Genişleme önerisi:** Haritanın sınırında Kuşak Duvarı ve kapalı tüneller zaten var ✅. Maltepe–Tuzla ve Aydos–Şile, bu tünellerden geçilen ayrı yüklenen bölgeler olarak eklenebilir.

### Sokak kültürü
Kahvede okey ve tavla, büfe, sokak kedisi, balık tutma, kurye işleri, sokak yarışı. Mahalle yaptıklarını hatırlar; olaylar ertesi sabah Neon FM bülteninde ve kahvede duyulur. ✅

---

## 5. Oynanış

### Ana döngü
İş al (telefon, mahalleli, hikâye) → bölgeye git (yürü, sür, tekne, toplu taşıma) → yöntem seç → ödül al (TL, gelişim, ilişki) → donanım ve mahalle güçlensin.

### Çatışma, gizlilik, hack

| Sistem | İçerik | Durum | Sıradaki iyileştirme |
|---|---|---|---|
| Silah | 9 silah, şarjör, nişan, geri tepme, bomba, roket | ✅ | Siper alma, düşman taktikleri |
| Yakın dövüş | Yumruk, tekme, takla | 🟡 | Karşılama, bitirici hareket |
| Gizlilik | Eğik yürüme | 🟡 | Görüş konisi, ses, alarm kademeleri |
| Hack | Kamera, kapı gibi aygıtlar; polis ve görev tepkisi | ✅ | Drone ve taret hedefleri |
| Siber donanım | Göz, işletim sistemi, beyin, kol, bacak, gövde, deri; kapasite sınırı | ✅ | Görünür parçalar, yan etkiler |
| Polis | 0–5 yıldız, ihbar, barikat, araçlı kovalamaca | ✅ | Ataşehir'e özel güvenlik drone'ları |

### Araçlar

| Ortam | Tasarım | Durum |
|---|---|---|
| Dar Kadıköy sokakları | Motosiklet üstün; arabada dikkatli sürüş | ✅ fizik, 🟡 denge |
| E-5 / TEM | Yüksek hız, turbo, kovalamaca | 🟡 |
| Sahil yolu | Sokak yarışı, üç rakip | ✅ |
| Boğaz | Sürat teknesi, motoryat, yelkenli | ✅ |
| Kaçakçılık teknesi | Yük, devriye atlatma, sisli gece | ⬜ |
| Toplu taşıma | Vapur, tramvay, metro, dolmuş, minibüs, taksi | ✅ |

### İki arkadaş: yoldaş ve co-op
- **Şimdi:** Ceyhun oynanır; Kerem ve Lara buluşulan, konuşulan karakterlerdir. ✅ Ayrıca emirle yönetilen kiralık ekip vardır (takip, saldır, koru, bekle). ✅
- **Sıradaki ⬜:** Kerem aynı emir sistemiyle sahaya gelir; araç tamiri, drone desteği ve yere düşen Ceyhun'u kaldırma yetenekleri eklenir.
- **Ortak hareket ⬜:** yakınlık yüksekse "sen hackle, ben tutayım" gibi iki kişilik fırsatlar.
- **Çevrim içi co-op ⬜:** bu kapsamın dışında. Kayıt, görev ve trafik sistemleri tek oyunculu yazıldığı için sonradan eklemek büyük iştir.

### Gelişim ağaçları

**Ceyhun ✅** (yaptıkça gelişir, her dal 0–10)

| Dal | Nasıl gelişir |
|---|---|
| Kavga | Çatışmada düşman indirdikçe |
| Sürüş | Hızlı sürüp drift attıkça |
| Teknik | Hack ve ganimet |
| Muhabbet | Konuşma ve mahalleye karışma |

**Kerem ⬜**

| Dal | 1. kademe | 2. kademe | 3. kademe |
|---|---|---|---|
| Atölye | Sahada araç tamiri | Ucuz modifiye | Özel araç çağırma |
| Devre | Kamera kör etme | Drone gözcü | Taret ele geçirme |
| Omuz omuza | Daha dayanıklı | Ceyhun'u kaldırma | İkili bitirici |

---

## 6. Ses ve yerelleştirme

| Katman | Tasarım | Durum |
|---|---|---|
| Müzik | Saz, ney, darbuka + karanlık synthwave ve endüstriyel vuruş | 🟡 kodla sentezlenen müzik; geleneksel çalgılar ⬜ |
| Dinamik müzik | Tehlike arttıkça gerilim katmanı girer | ✅ |
| Şehir sesi | Vapur düdüğü, martı, yağmur, trafik, ezan | 🟡 gerçek kayıtlar bekliyor |
| Radyo | Neon FM haberleri; korsan yayın | ✅ haber, ⬜ korsan yayın |
| Seslendirme | Hikâye ve soygunlarda yapay sesler | 🟡 kulakla denetlenecek |

### Dil tonu
Anadolu Yakası konuşması: kısa, sıcak, iğneli. "Ulan C, hâlâ uyuyor musun?", "Bizim başka türlü günümüz mü var?" Argo karaktere ve semte göre değişir; her cümleye serpilmez. Kurumsal dil ise kibar, soğuk ve edilgendir. Asıl dil Türkçe; İngilizce altyazı ⬜.

---

## 7. Teknik yapılabilirlik

### Mevcut durum
- Unity 6000.7, URP 17.7, C#; yaklaşık 170 kod dosyası, 21 bin satır.
- Harita OpenStreetMap ölçülerinden üretiliyor; bölgesel yükleme ve yakın-uzak detay var.
- Derlenmiş oyun (editör dışında), 1080p (25 Aralık ölçümü): gündüz 89, gece 85, sürüş 84, çok yüksekten bakış 49 FPS; ölçümde hata ve takılma yok.

### Varlık üretim hattı
1. **Kaynak:** ücretsiz ve ticari kullanıma açık modeller (CC0, CC-BY), Poly Haven dokuları, kendi üretimimiz. Ticari oyunlardan model veya doku alınmaz.
2. **Hazırlık:** Blender betikleriyle ölçek, sadeleştirme, kaplama.
3. **İçe aktarma:** Unity; LOD ve çarpışma ağı.
4. **Kayıt:** her varlığın kaynağı ve lisansı listelenir.
5. **Denetim:** otomatik test ve ekran görüntüsü.

### Optimizasyon öncelikleri

| Sorun | Çözüm |
|---|---|
| Sokak eşyaları yaklaşık 7 milyon üçgen | Uzak mahallede sade ağ |
| Sürüşte bellek çöpü | Havuzlama |
| Yüksekten bakışta 49 FPS | Uzak blok birleştirme, gölge mesafesi |
| Işık sayısı | Semt bazlı bütçe, pişirilmiş yansımalar |
| Kalabalık | Uzakta basit animasyon ve model |

---

## 8. Yol haritası

Süreler **kaba tahmindir**: tek tasarımcı ve yapay zekâ destekli, yarı zamanlı çalışma varsayılmıştır.

| Aşama | İçerik | Bitti sayılma ölçütü | Tahmin |
|---|---|---|---|
| **0. Sağlamlaştırma** | Elle oynama, hata ve denge | Baştan sona çökme ve kilitlenme yok | 2–4 hafta |
| **1. Dikey kesit** | Görev 1–3, Kadıköy–Moda, Kerem yoldaşlığı, temel gizlilik | 60–90 dakikalık, dışarıdan biri yardımsız bitirebiliyor, 60 FPS | 2–3 ay |
| **2. Pre-Alpha** | Perde I–II, Ataşehir ve Üsküdar cilası, ara sahneler | Seçim bayrakları sonuç veriyor | 4–6 ay |
| **3. Alpha** | 28 görevin tamamı oynanabilir, tüm ana sistemler | İçerik eksik olabilir, sistem eksik olamaz | +6–9 ay |
| **Sonrası** | Maltepe–Tuzla, Aydos–Şile, şöhret, baş düşmanlar, özel günler | Ayrı karar | Belirsiz |

### Riskler

| Risk | Etki | Önlem |
|---|---|---|
| Kapsam büyümesi | Hiçbir şey bitmez | Görev 1–3 bitmeden yeni büyük sistem yok |
| Elle denenmemiş içerik | Gizli hatalar | Aşama 0, dış oyuncu testi |
| Gerçek marka ve mekân adları | Yayın engeli | Yayından önce tarama ve ad değişimi ya da izin; şirket adlarında marka araştırması |
| Lisans yükümlülükleri | Kaldırılma | Jenerikte CC-BY adları, OpenStreetMap katkıcıları (ODbL) |
| Görsel beklenti | Hayal kırıklığı | İki kademeli hedef (bölüm 2) |

---

## 9. Onay bekleyen kararlar
1. HIKAYE.md'deki **[YENİ]** karakterler ve 12–18 saatlik ana hikâye.
2. Bu belgedeki Kerem sadakat tablosu ve gelişim ağacı.
3. Kerem için kalıcı ölüm olmaması.
4. Yeni bölgelerin ayrı yüklenen alanlar olması.
