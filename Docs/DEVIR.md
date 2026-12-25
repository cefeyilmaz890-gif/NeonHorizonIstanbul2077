# Devir notu (25 Aralık 2026, 10:25)

Yeni oturum buradan devam eder. İş listesi: `Docs/PLAN.md`, istekler: `Docs/ISTEKLER.md`.

## Son durum (25 Aralık, 12:30, bulut oturumundan)
- Açık işler `Docs/EKSIKLER.md`. Bütün değişiklikler proje dosyalarında, Unity'de hatasız derlendi; `fps` testi temiz. `polis5` yürüyüş ve yükleme değişikliklerinden önce temizdi.
- PC'deki git kaydı için `Library/NHAuto/kaydet.bat` çift tıklanır ya da çalıştırılır: `proje_ek.bundle` içindeki kayıtları alır, çalışma dosyalarına dokunmaz. Sonra `git status` temiz olmalı.
- H yedeği: `proje.bundle` (84a1600) + `proje_ek.bundle` (sonrası). Bir sonraki tam yedekte ikisi tek `proje.bundle` olur.
- `Library/NHAuto/bk_mod.txt` duruyor: `binkafa` testini modifiyeli resim kipine alır, asıl test için silinir.
- Unity menüsü "Neon Horizon/Hız ölçümü (Unity içinde)" eklendi, denenmedi.

## Araçlar (`Araclar/`, proje kökünden çalıştırılır)
- Derleme: `mkdir -p "$S/yeni"; timeout 45 python -X utf8 Araclar/derle.py "$S"` ($S = oturumun geçici klasörü; 146 + 25 dosya, 0 hata beklenir). `derley.py` aynı şeyi `$S/yeni/` içindeki dosyalarla yapar; Unity test ya da derleme yaparken projeye dokunmadan denemek için.
- Test: `bash Araclar/sira.sh <test> ...` arka planda. Sonuç `Library/NHAuto/rapor.txt`, resimler `Library/NHAuto/`. Testler: `y24a` silah/mini oyun/otopark, `y24b` taksi, `y24c` altı araç, `y24d` binme, `y24e` Kerem girişi, `y24f` 8 sürücü, `polis`, `polisarac`, `fps`, `yolgor`, `bosluk`, `arabalar`, `ic` (liste `ic_liste.txt`), `oda` (liste `oda_liste.txt`: `Ad|foto|kam|bak`; ön ekler `DUKKAN:`, `SANAYI`, `PAZAR<n>`, `SINIR<n>`, `DIS:`, `KAT:`, `EV:e`, `EV:g`, `EV:K<0-4>` muayenehane, sonuna `!` ameliyat sahnesi), `hack`, `ulasim`, `ekip`, `hikaye`, `kucuk` (liste `kucuk_liste.txt`: oyun numaraları 0-5), `bolge`, `mahalle`, `esya` (yol üstünde yanlış eşya taraması; `esya_kisa.txt` varsa yalnız Moda), `sualti`, `polis5`. Önceki koşu bitince başlatmak: `bash Library/NHAuto/bekle.sh <test>...`. Kalan testi durdurmak: `touch Library/NHAuto/dur.txt`.
- Oyun dosyası: `Library/NHAuto/cmd.txt` içine `yapim`; raporda "YAPIM BITTI" beklenir. Ölçüm: `Builds/NeonHorizon/NeonHorizon.exe -nholcum "<tam klasör>" -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -logFile "<dosya>"` → `surum_rapor.txt`.
- Resim birleştirme: `py -3.12 Araclar/kolaj.py cikti.jpg resimler...`
- Yedek: `Y="H:/NeonHorizonDosyaları/Yedek"`; `git bundle create "$Y/yeni.bundle" --all`, `git bundle verify`, sonra `proje.bundle` üstüne taşı; `cp -ru .git/lfs/. "$Y/lfs/"`; `cp -u ../../BLENDER_ASSETS/betik/*.py "$Y/betik/"`.

## Metin ve ses dosyaları
- `Resources/NeonHorizon/Metin/*.txt`: "tür | söz". `hikaye.txt` ve `soygun.txt` bölüm ve seçim biçiminde, `mahalleli.txt` 32 kişinin düzeni ve sözleri.
- `Araclar/seslendir.py ornek | uret [en çok]`: hikâye satırlarını yerelde (Chatterbox) seslendirir, whisper ile dinleyip yanlış okunanı koymaz. Ortam: `E:/NEON_HORIZON_STUDIO/TOOLS/seslendirme/ort`.
- `BLENDER_ASSETS/betik`: `eskicephe.py` (tarihi cephe), `kafe_esya_doku.py`, `kafe_doku.py`, `ikona_doku.py`, `tabela3.py`, `dukkan.py`.

## Son ölçümler
- Unity'siz oyun, 1080p (25 Aralık 10:16 yapımı, 8 yeni araba ve yeni yayalarla): gündüz 89, gece 85, Çamlıca 83-90, sürüş 84, çok yüksekten bakış 49 FPS; hata 0, takılma 0.
- Unity'siz oyun, 1080p (25 Aralık 04:07 yapımı): gündüz 97, gece 92, sürüş 98 FPS; hata 0; sürüşte 229 m, takılma 0.
- `y24f`: 8 araba ortalama 332 m / 30 sn, 2 takılma. `y24b`: hedefe 6 m kala vardı, takılma 0.
- `polis5`: ekipler geliyor, barikat kuruyor, can 34'e düştü; 77 FPS (editör).
- `esya`: 34 km yolda tek yanlış şey Buckstar'ın arsasıydı, düzeltildi.

## Açık kalanlar
1. Elle hiç oynanmayanlar: hikâyenin ve soygunların tamamı, küçük oyunlar (fareyle), gerçek oyun kolu, mahalleli konuşmaları, kedi sahiplenme, metro ve lift tuşları. Testler bunları kendi kendine oynadı.
2. Kulakla dinlenmeyenler: gerilim müziği, hack sesleri, egzoz sesi, seslendirme.
3. Bölge mücadelesinde yalnız ekip dövüşürse bir nöbet 75 sn sürüyor; oynarken uzun gelirse ekip güçlendirilecek.
4. Para dengesi hesapla ayarlandı; uzun oyunla bakılacak.
5. Yapılmayan: şapka ve kulaklık; Ara 3D Gen ile yeni insanlar; kalan iç mekânlar (72).
6. Beklenen: 64 (ses kayıtları), 66 (kullanıcının oynaması), 9 (ezan kaydı).
7. H diski USB bellek: binlerce küçük dosya yazınca kilitleniyor; oraya yalnız tek parça büyük dosya konsun. Seslendirme ortamı bu yüzden `E:/NEON_HORIZON_STUDIO/TOOLS/seslendirme` içinde.

## CC-BY adları (jenerik ekranı için)
drollShark, White-Horse, Cpt_Panic, Hafeez Ahmed, HippoStance, Hitansh 3D, Pixel Life, hammer.gamedev, Cobalt Design (Gezgin), vinish.dev, Darmstadt Graphics Group / Eric Chadwick (Şimşek HX). ankitanimationstudio: Sketchfab Standard. tevy.dev araçları CC0.

## Kayda girmeyecekler
`Assets/Settings/DefaultVolumeProfile.asset`, `PC_RPAsset.asset`, `ProjectSettings/*`, `Packages/*`, `Assets/DoubleL`, `EEJANAI_Team`, `Kevin Iglesias`, `Versatile Studio Assets`, `Maxiomo`, `Docs/*.jpg`.
