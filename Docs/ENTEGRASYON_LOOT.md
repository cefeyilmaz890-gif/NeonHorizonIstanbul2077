# Ganimet / çanta / çatışma: bağlama

Yeni dosyalar: `NHLoot.cs`, `NHLootBag.cs`, `NHLootWorld.cs`, `NHLootSystem.cs`, `NHLootScreen.cs`, `NHLootFight.cs`.
Aşağıdaki değişiklikler uygulanmadan oyun derlenir ama sistem hiç çalışmaz. Hepsi birlikte uygulanmalı.
Her ESKİ metin kendi dosyasında bir kez geçer. Yollar `Assets/NeonHorizon/Scripts/` altındadır.

### 1. NHSave.cs — kayıt alanı
ESKİ
```
public string last = ""; }
```
YENİ
```
public string last = "", loot = ""; }
```

### 2. NHSave.cs — kayıt alanına erişim
ESKİ
```
public static int Lara => d.lara;
```
YENİ
```
public static string Loot { get => d.loot ?? ""; set { d.loot = value; Write(); } } public static int Lara => d.lara;
```

### 3. NHSave.cs — çantadan kuşanılan silah da "var" sayılır
ESKİ
```
public static bool HasGun(int i) => (d.guns & 1 << i) != 0;
```
YENİ
```
public static bool HasGun(int i) => (d.guns & 1 << i) != 0 || NHLootSystem.HasGun(i);
```

### 4. NHWeapons.cs — kuşanmadan çıkarılan silah elden iner
ESKİ
```
if (cur < 0) return; Gun g = All[cur];
```
YENİ
```
if (cur >= 0 && !NHSave.HasGun(cur)) Equip(cur); if (cur < 0) return; Gun g = All[cur];
```

### 5. NHWeapons.cs — mermi silahlı kişilere de değer
ESKİ
```
if (traffic.HitPed(o, d, max, g.push, out Vector3 hp))
```
YENİ
```
if (NHLootFight.Hit(o, d, max, cur, g.push, out Vector3 hp) || traffic.HitPed(o, d, max, g.push, out hp))
```

### 6. NHWeapons.cs — roket silahlı kişiye çarpınca patlar
ESKİ
```
if (traffic.HitPed(s.t.position, m / Mathf.Max(l, 1e-4f), l, 1, out Vector3 _)) boom = true;
```
YENİ
```
if (NHLootFight.Hit(s.t.position, m / Mathf.Max(l, 1e-4f), l + .3f, 8, 1, out Vector3 _) || traffic.HitPed(s.t.position, m / Mathf.Max(l, 1e-4f), l, 1, out Vector3 _)) boom = true;
```

### 7. NHWeapons.cs — patlama hasarı (oyuncu da alır)
ESKİ
```
traffic.Blast(p, 7.5f);
```
YENİ
```
traffic.Blast(p, 7.5f); NHLootFight.Blast(p, 7.5f);
```

### 8. NHPlayer.cs — yerden alma ipucu ve E tuşu
ESKİ
```
Prompt = ""; Vector3 p = transform.position; if (social != null
```
YENİ
```
Prompt = ""; Vector3 p = transform.position; if (NHLootWorld.Near(p, out string lq)) { Prompt = lq; if (NHInput.Down(NHKey.E)) NHLootWorld.Take(); return; } if (social != null
```

### 9. NHTraffic.cs — düşman ateşinde yayalar kaçar, oyuncunun itibarı düşmez
ESKİ
```
public void Scare(Vector3 p) {
```
YENİ
```
public void Panic(Vector3 p) { scare = 5; scareP = p; } public void Scare(Vector3 p) {
```

### 10. NHTraffic.cs — etkisiz kalan yayadan para / eşya
ESKİ
```
private void Down(Ped p, Vector3 push) {
```
YENİ
```
private void Down(Ped p, Vector3 push) { NHLootSystem.PedLoot(p.pos, p.v);
```

### 11. NeonHorizonGame.cs — kurulum (guns.Setup'tan önce olmalı)
ESKİ
```
guns.cam = cam; guns.Setup();
```
YENİ
```
guns.cam = cam; NHLootSystem.Create(player, hud, traffic, guns, cam, root, NHSave.Loot, s => NHSave.Loot = s); NHLootFight.Panic = traffic.Panic; guns.Setup();
```

### 12. NeonHorizonGame.cs — her kare; çanta açıkken oyunun kalanı bekler
ESKİ
```
bool wasMap = hud.MapOpen || shop.Open || social.Open;
```
YENİ
```
if (NHLootSystem.Tick(dt, hud.MapOpen || shop.Open || social.Open)) { streamer.Tick(player.WorldPos, 1); atmo.Tick(dt); return; } bool wasMap = hud.MapOpen || shop.Open || social.Open;
```

### 13. NHHud.cs — yardım kutusu (isteğe bağlı)
ESKİ
```
"Esc  menü     H  bu kutuyu aç / kapat"
```
YENİ
```
"I  çanta     Esc  menü     H  bu kutu"
```

## Tuşlar
`I` ya da kolda `Y`: çanta. `NHKey`e ekleme gerekmez; tuşlar `NHLootKeys` içinde okunur. Başka bir sistem `I` ya da `Y` kullanacaksa tek yer orası.

## Olay kodundan kullanım
```
NHLootFight.Squad cete = NHLootFight.Spawn(yer, 5, NHTaraf.Cete, level: 2, done: s => NHHud.Toast("Ortalık duruldu"));
NHLootFight.Squad polis = NHLootFight.Spawn(yer2, 4, NHTaraf.Polis, hostile: false);
NHLootFight.Clash(cete, polis);              // birbirleriyle çatışırlar
NHLootWorld.Scatter(NHLootSource.Sandik, yer, 3);   // 3 atışlık ganimet
Debug.Log(NHLoot.SelfTestReport());          // 100.000 atışlık sınama
```
`done` geri çağrısı `Dismiss()` ve `ClearAll()` ile (oyuncu hastaneye düşünce de) çağrılmaz; `squad.over` değerine bakın.

## Durum
Unity dışında sınandı: kademe yüzdeleri, çanta (yığın, kuşanma, kayıt gidiş dönüşü, 20.000 rastgele işlem), mermi-gövde hesabı, isabet oranları. Bu dosyadaki değişiklikler bir kopyaya uygulanıp derlendi.

Unity'de hiç denenmedi, ilk açılışta bakılacaklar:
- Düşmanın duruşu: silah elde mi, nişan yönü, siperde eğilme, teslimde eller yukarı.
- Siper bulma: şehirdeki çarpışma yüzeyleri yeterli mi. Araçlar 2. katmanda olduğu için siper sayılmaz, mermiyi de kesmez.
- Çanta ekranının yerleşimi, fare / klavye / kol gezinmesi, yazıların sığması.
- Işık sütunu ve yerdeki modellerin görünüşü, can çubuğunun yeri.
- Hastaneye taşınma (hud.onTravel), kare hızı (24 kişi, 48 ganimet).

Eksikler:
- Sandık, dolap, bagaj, çöp gibi yerler ve kilitler yok; yalnız dağılım tabloları ve `Scatter` hazır.
- Parça ile tezgâhta yükseltme yok; parçalar yalnız satılır.
- Giyim zırh / şans verir, karakterin görünüşünü değiştirmez.
- Polisin ayrı modeli yok (N21 güvenlik modeli). Düşmanların el silahı basit kutulardan.
- Yol bulma yok: düşman düz gider, engeli yana saparak aşar; karmaşık iç mekânda takılabilir.
- Oyuncunun mermisi önce silahlı kişiye bakar; arada duran yaya mermiyi kesmez. Düşman mermisi yayaya değmez.
- Kolda ateş ve nişan NHInput'ta tanımlı değil (yalnız fare). Çanta kolla kullanılır.
- Can ve zırh kaydedilmez; oyun canı 100 ile açar.
- Satış her yerde yapılır; tezgâha bağlamak için `NHLootSystem.CanSell`.
