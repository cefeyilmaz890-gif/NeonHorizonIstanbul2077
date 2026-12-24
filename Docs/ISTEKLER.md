# Senden istenenler (Gemini ve GPT)

Hepsi `H:\NeonHorizonDosyaları` içine. Dosya adını aynen yaz, gerisini ben oyuna bağlarım.

## GPT'ye çizdirilecekler

### 1. Defne karakter föyü (en önemlisi) -> `Defne_Foy.png`
> Character model sheet for a video game, one original adult woman, age 28, Turkish, warm olive skin, slightly full figure, long wavy dark brown hair, brown eyes, small nose stud, friendly confident smile. Clothes: mustard yellow knit cardigan over a black vintage band-style t-shirt with an abstract vinyl record print and no text, high-waist dark jeans, worn brown ankle boots, thin silver rings, over-ear headphones around the neck. Full body, neutral A-pose, same person in four views side by side: front, left side, back, right side. Same height and scale, feet on the same line. Flat even lighting, plain light grey background, no shadows, no text, no logos. Wide image, highest resolution.

### 2. Defne yüz -> `Defne_Yuz.png`
> The same woman as in the attached sheet. Head and shoulders, front view and left profile side by side, neutral expression, hair behind the ears, flat even lighting, plain light grey background, no text.

(İlk resmi ekleyip öyle iste, aynı kişi çıksın.)

### 3. Plak kapakları -> `Plak_Kapaklari.png`
> A 4 by 4 grid of sixteen original fictional vinyl album covers, square, equal size, no gaps, retro Anatolian psychedelic rock, synthwave and jazz styles, bold shapes and colours, no text, no real artists, no logos.

## Gemini'ye yazdırılacaklar

### 4. Dükkân ürünleri -> `metin\urunler.txt`
> Türkçe yaz. 2077 İstanbul'unda geçen bir oyun için dükkân ürünleri listesi. Her satır tam olarak şu biçimde olsun, başka hiçbir şey yazma: `Tür | Ürün adı | Fiyat | Açıklama`. Türler ve satır sayısı: tekel 25, market 40, manav 25, kafe 25, lokanta 25, balıkçı malzemesi 20, elektronik 30, kıyafet 30, petrol market 20. Fiyat yalnız sayı (TL, simit 20, çay 40 olacak şekilde dengeli). Açıklama en çok 12 kelime, esprili ama saygılı, mahalle ağzıyla. Gerçek marka adı kullanma. Aynı espriyi tekrarlama.

### 5. Pazarlık sözleri -> `metin\pazarlik.txt`
> Türkçe yaz. Semt pazarında pazarlık konuşmaları. Her satır tam olarak şu biçimde olsun: `Satıcı | Satıcının sözü | Oyuncu cevabı A | Kabul tepkisi | Oyuncu cevabı B | Red tepkisi`. Satıcı şunlardan biri: Manav, Balıkçı, Peynirci, Giysici, Zeytinci, Oyuncakçı. 60 satır. Her söz en çok 18 kelime, doğal İstanbul pazarcı ağzı, küfür yok, `|` işaretini yalnız ayırmak için kullan.

### 6. Polis sözleri -> `metin\polis.txt`
> Türkçe yaz. 2077 İstanbul'unda geçen bir oyunda polis kovalamacası sözleri. Her satır tam olarak şu biçimde olsun, başka hiçbir şey yazma: `tür | söz`. Türler ve satır sayısı: `sağaçek` 40 (megafondan sağa çek emri), `uyarı` 25 (tek yıldız, ilk ikaz), `hız` 25 (oyuncu çok hızlı), `dur` 20 (oyuncu durdu, araçtan indiriyor), `kovalama` 30 (genel kovalama), `son` 25 (dört beş yıldız, son ihtar), `yaya` 25 (oyuncu yaya kaçıyor), `telsiz_takip` 30 (ekipler telsizde kendi arasında), `telsiz_destek` 20 (destek ve barikat çağrısı), `telsiz_kayıp` 25 (izi kaybettiler), `kaybetti` 15 (takibi bıraktılar), `yakaladı` 15 (yakaladılar). Tür adlarını aynen böyle küçük harfle yaz. Her söz en çok 16 kelime. Bazı satırlarda şu yer tutucuları aynen kullan, oyun doldurur: `{cadde}`, `{semt}`, `{hız}`. Bunlara ek getirme, yani "{semt} yönüne" yaz, "{semt}'e" yazma. Dil: gerçek İstanbul trafik polisi ağzı, yarısı ciddi yarısı esprili, küfür ve hakaret yok, gerçek kişi, parti ve marka adı yok, aynı espriyi tekrarlama.
