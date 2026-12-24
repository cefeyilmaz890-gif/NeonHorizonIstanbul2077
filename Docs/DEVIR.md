# Devir notu (25 Aralık 2026, 01:05)

Yeni oturum buradan devam eder. İş listesi: `Docs/PLAN.md`, istekler: `Docs/ISTEKLER.md`.

## Araçlar (`Araclar/`, proje kökünden çalıştırılır)
- Derleme: `mkdir -p "$S/yeni"; timeout 45 python -X utf8 Araclar/derle.py "$S"` ($S = oturumun geçici klasörü; 119 + 15 dosya, 0 hata beklenir). `derley.py` aynı şeyi `$S/yeni/` içindeki dosyalarla yapar; Unity test ya da derleme yaparken projeye dokunmadan denemek için.
- Test: `bash Araclar/sira.sh <test> ...` arka planda. Sonuç `Library/NHAuto/rapor.txt`, resimler `Library/NHAuto/`. Testler: `y24a` silah/mini oyun/otopark, `y24b` taksi, `y24c` altı araç, `y24d` binme, `y24e` Kerem girişi, `y24f` 8 sürücü, `polis`, `polisarac`, `fps`, `yolgor`, `bosluk`, `arabalar`, `ic`. Kalan testi durdurmak: `touch Library/NHAuto/dur.txt`.
- Oyun dosyası: `Library/NHAuto/cmd.txt` içine `yapim`; raporda "YAPIM BITTI" beklenir. Ölçüm: `Builds/NeonHorizon/NeonHorizon.exe -nholcum "<tam klasör>" -screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -logFile "<dosya>"` → `surum_rapor.txt`.
- Resim birleştirme: `py -3.12 Araclar/kolaj.py cikti.jpg resimler...`
- Yedek: `Y="H:/NeonHorizonDosyaları/Yedek"`; `git bundle create "$Y/yeni.bundle" --all`, `git bundle verify`, sonra `proje.bundle` üstüne taşı; `cp -ru .git/lfs/. "$Y/lfs/"`; `cp -u ../../BLENDER_ASSETS/betik/*.py "$Y/betik/"`.

## Son ölçümler
- Unity'siz oyun, 1080p (791f659): gündüz 96, gece 88, sürüş 99 FPS; hata 0. Sürüş ölçümü geçerli değil: araba 28 m uzaklaştı.
- `y24f`: 8 araba ortalama 332 m / 30 sn, 1 takılma.
- `y24b`: 950 m, 117 sn, kendisi vardı; 165-250 m arasında dar sokakta hâlâ ileri geri yapıyor.
- `polis`: 1 ve 3 yıldız çalışıyor. **5 yıldız araçla bozuk:** 7 ekip 90 m civarında kalıp yaklaşmıyor, oyuncunun arabası da 1 hızda sıkışmış (çarpışma 2883). Sürücü değişmeden önceki testte (24 Aralık 06:40) ekipler 20-30 m'ye geliyordu.

## Açık kalanlar
1. 5 yıldız kovalamaca (yukarıda). Bakılacak yer: `NHSurucu.cs` (`acele`, `engel`, `serit`) ve `NHPolis.cs`.
2. Derleme dört malzemenin parlamasını kapatıyor (IcCity, IcEjutsu, IcKizil, IcTabela). `NHSurum.Parlat` açılışta geri açıyor; yeni oyun dosyasında denenmedi. Derlemeden sonra `git checkout -- Assets/NeonHorizon/Resources/NeonHorizon/Ic/Mat/`.
3. `usul` (dar sokakta dönmek yerine sonraki kavşağa gitme) ile sürüş ölçümü yeniden yapılacak.
4. Oyunda bakılmayanlar: marka tabelaları, yazı boyutu, yaşa göre bağırışlar, mekân otoparkları, otobüs durağı, satın alma, Ejutsu ve City's asansörleri, otomatik kaydın açılış yeri.

## PLAN.md sırası (açık maddeler)
17 dans, 19 dükkânlar ve küçük panolar, 20 sanayi ve haberler, 21 otoban, 22 kalan yanlış eşyalar, 23-30, 32, 33, 36-41, 44-47, 50-58, 59 (oyun kolu, renk körlüğü), 61 Defne'nin modeli, 63, 65, 67, 72, 75, 76, 77. Beklenen: 64 (kullanıcının ses kayıtları) ve 66 (kullanıcının oynaması). 9 (ezan) da kayıt bekliyor.
Market adları 26. maddedeki gibi: Migrom, İBM.

## CC-BY adları (jenerik ekranı için)
drollShark, White-Horse, Cpt_Panic, Hafeez Ahmed, HippoStance, Hitansh 3D, Pixel Life, hammer.gamedev, Cobalt Design (Gezgin), vinish.dev, Darmstadt Graphics Group / Eric Chadwick (Şimşek HX). ankitanimationstudio: Sketchfab Standard. tevy.dev araçları CC0.

## Kayda girmeyecekler
`Assets/Settings/DefaultVolumeProfile.asset`, `PC_RPAsset.asset`, `ProjectSettings/*`, `Packages/*`, `Assets/DoubleL`, `EEJANAI_Team`, `Kevin Iglesias`, `Versatile Studio Assets`, `Maxiomo`, `Docs/*.jpg`.
