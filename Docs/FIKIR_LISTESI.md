# Fikir listesi: geliştirme süresini kısaltmak (26 Aralık 2026)

Gelecek için fikirler. Onaylanan madde `PLAN.md`ye taşınır.

**Kural:** Cyberpunk 2077'den hiçbir model, doku, ses, animasyon, kod, isim ya da sayı tablosu projeye girmez (Blender'da değiştirilmiş hâli de). CD Projekt'in malıdır: [fan içerik kuralları](https://cdprojektred.com/fan-content/), [REDmod lisansı](https://cdn-l-cyberpunk.cdprojektred.com/redmod_eula_en.pdf). Yalnız yöntem alınır.

## 1. Oyun klasöründe ne gördük

Salt okuma; `.archive` paketleri açılmadı. İncelenen: dosya adları ve boyutları, yapılandırma bölüm adları, oyunla gelen resmî mod aracı REDmod'un veri ve betik klasörleri (yalnız yapı ve sayım).

| Gözlem | Anlamı |
|---|---|
| 82 GB; 80 GB'ı 57 paket dosyasında | İçerik koddan ayrı ve bölüm bölüm paketli |
| Video paketi 13,4 GB, şehrin pişmiş dolaylı ışığı (GI) 11,9 GB, ses bankası 8,9 GB, karakter görünümü 7 GB | En büyük kalemler ekran videoları, ışık, ses ve görünüm |
| 2753 `.tweak` metin dosyası; yaklaşık 76 bin kayıt, neredeyse hepsi bir üst kayıttan türüyor | Yeni eşya ya da düşman sıfırdan yazılmıyor: şablon alınıp yalnız farkı yazılıyor |
| Betikler `core` (ortak sistemler) ve `cyberpunk` (oyuna özel) diye ayrı; koşul ve etki parçaları ayrı klasörlerde | Görev ve yetenekler küçük hazır parçalardan birleştiriliyor |
| Ayarlarda ayrı `Lipsync`, `Dialog`, `AppearanceDefinitions`, `LevelOfDetail` bölümleri | Dudak, konuşma, görünüm çeşitleri ve detay seviyeleri ayrı sistemler |
| PhysX, Bink (video), Oodle (sıkıştırma) kütüphaneleri | Büyük stüdyo da hazır ara yazılım kullanıyor |

## 2. Bizdeki durum

- 179 C# dosyası, yaklaşık 22 bin satır.
- Kodda yaklaşık 2500 `new Vector3(` var: yerleştirmenin büyük kısmı elle koda yazılıyor. **En büyük zaman kaybı büyük olasılıkla burada.**
- ScriptableObject geçen yalnız 3 dosya; konuşma metinleri `.cs` dosyalarında.
- `BLENDER_ASSETS\betik` altında doku, insan, silah, araba ve harita betikleri zaten var.

## 3. Zaman kazandıracak işler (öncelik sırasıyla)

| # | Fikir | Ne yapılır | Emek | Kazanç |
|---|---|---|---|---|
| 1 | **Sahnede yerleştirme** | Yeni mekânlarda eşya, koda koordinat yazmak yerine Unity sahnesinde prefab olarak dizilir; kod yalnız işaret noktalarını okur | Orta | Çok yüksek |
| 2 | **Oda ve cephe kiti** | Duvar, kapı, pencere, tezgâh, raf aynı ölçü ızgarasında modüller; yeni dükkân birleştirilerek kurulur | Orta | Çok yüksek |
| 3 | **Veri şablonları** | Silah, düşman, eşya, implant ScriptableObject olur; "temel + fark" mantığı | Orta | Yüksek |
| 4 | **Konuşmaları koddan ayırmak** | [Ink](https://github.com/inkle/ink-unity-integration) (ücretsiz, MIT) ile metin ve seçimler ayrı dosyada; `PLAN.md`deki "görünür sonuçlar" da kolaylaşır | Orta | Yüksek |
| 5 | **Otomatik dudak hareketi** | [uLipSync](https://github.com/hecomi/uLipSync) (ücretsiz, MIT) sesten ağız oynatır; Türkçe sesli harflerle ayarlanır. Karakterlerde ağız şekilleri (blend shape) gerekir | Az-orta | Yüksek |
| 6 | **Parça değiştirerek kalabalık** | Birkaç gövde + değişen saç, üst, alt, renk = onlarca farklı mahalleli | Orta | Yüksek |
| 7 | **Koşul ve etki parçaları** | "Parası var", "esnaf seviyor", "gece" gibi koşullar ve "para ver", "ilişki artır" gibi etkiler bir kez yazılır, görevlerde birleştirilir | Orta | Yüksek |
| 8 | **Otomatik kontrol turu** | Her mekâna ışınlanıp resim ve FPS kaydı; eksik doku ve düşük FPS tek turda görülür | Az | Orta-yüksek |

## 4. Blender'da kendimiz yapabileceklerimiz

Kendi modellerimiz ya da lisansı uygun (CC0 gibi) modellerle:

- **Toplu dışa aktarma betiği:** klasördeki her modeli aynı ölçek, eksen ve adlandırmayla FBX yapar.
- **Geometry Nodes üreticileri:** tabela, balkon, klima dış ünitesi, kablo demeti, çatı eşyası; tek düğümden onlarca çeşit. Sonuç FBX'e sabitlenip aktarılır.
- **Ortak doku atlası / trim sheet:** çok sayıda cephe tek malzemeyi paylaşır; hem hızlı yapılır hem hızlı çalışır.
- **Otomatik LOD:** Decimate ile iki düşük detay kopyası üreten betik.
- **Renk ve kir çeşitleri:** aynı modelden boyalı, paslı, neonlu sürümler.
- **Kıyafet ve saç parçaları:** 6. madde için, aynı iskelete bağlı.

## 5. Gelecek için oyun fikirleri

- **Reklam ekranları:** kendi uydurma İstanbul markalarımız; kısa döngü video yerine kayan doku (yer kaplamaz).
- **Marka listesi:** her marka tek veri kaydı (ad, renk, logo, slogan); tabela, ekran ve radyo reklamı aynı kayıttan üretilir.
- **Gece ışığını pişirmek:** sabit iç mekânlarda hazır ışık haritası; FPS kazandırır, ama paket boyutu büyür.
- **Cihaz ailesi:** kahve makinesi, kepenk, asansör, otomat tek "aygıt" temelinden türer; hepsi hacklenebilir.
- **Fotoğraf modu:** ucuz bir özellik; tanıtım görselleri de buradan çıkar.

## 6. Önerilen sıra

1 ve 2 (yeni mekân yapımını hızlandırır), sonra 4 ve 7 (görev yazımını hızlandırır), sonra 5.

Eski mekânlar çalıştığı sürece taşınmaz; yeni yöntem yalnız yeni işlerde kullanılır.

## Büyük şehirde hız: açık kaynaklardan yöntem (26 Aralık 2026)

Yalnız arama özetleri okundu; konuşmaların ve yazıların tamamı okunmadı. Çamlıca bakışları için denenecek fikirler, henüz ölçülmedi.

| Yöntem | Kaynak | Bizde deneme |
|---|---|---|
| Gölge çizimi kalabalık şehirde pahalı; uzak gölge haritasıyla görünmeyenleri elemek | [Shadows Optimizations in Cyberpunk 2077, SIGGRAPH 2021](https://history.siggraph.org/learning/shadows-optimizations-in-cyberpunk-2077-by-dybisz-and-witanowski) | Uzak nesnelerde gölge atmayı kapatıp Çamlıca 180° ve 270° ölçmek |
| Bakılmayan yükseklikteki içeriği bellekten çıkarmak | [2019 röportaj haberi](https://wccftech.com/cyberpunk-2077-to-feature-vertical-asset-streaming-to-maximize-visual-quality-of-the-game/) | Tepeden bakışta görünmeyen iç ve alt detayları yüklememek |
| Dünyayı katmanlı parçalar hâlinde kurup sistem sistem yüklemek | [Building Night City: The Technology, GDC](https://gdcvault.com/play/1028981/Building-Night-City-The-Technology) | NHStreamer'da uzak parçalar için sade sürüm (LOD) |
