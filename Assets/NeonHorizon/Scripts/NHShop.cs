using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Alışveriş menüleri, araba galerisi, modifiye garajı ve silahlar.</summary>
    public class NHShop : MonoBehaviour
    {
        public class Item { public string n, sub = ""; public long price; public System.Func<bool> have; public System.Action buy; }
        public NHPlayer player; public NHHud hud; public NHAtmosphere atmo; public NHLife life; public NeonHorizonGame game; public Camera cam; public bool Open => mode != 0 || NHTavla.Acik || NHOkey.Acik || NHBatak.Acik; public void Masa() { if (Open) Freeze(true); } private int mode; private string title = ""; private readonly List<Item> items = new List<Item>(); private float scroll; private NHVenueBuild place;
        private NHVehicle car; private NHCarSpec work; private int cat; private float ang = 215, pitch = 14, zoom = 6.6f; private Vector3 lot; private float lotYaw; private GameObject preview; private float danceT;

        // ------------------------------------------------------------ ETKİLEŞİM
        public void Do(NHVenueBuild b, NHVenueBuild.Spot s)
        {
            place = b; if (s.act != "talk" && s.act != "view" && s.act != "dance" && player.Rig != null) player.Rig.Oyna("Dugme", 1.5f, .2f, .5f); switch (s.act)
            {
                case "menu": Menu(s.arg); break; case "guns": Guns(); break; case "furn": Furn(); break; case "dealer": Dealer(b); break; case "sell": Sell(); break; case "mod": Garage(b, s); break; case "talk": NHHud.Toast(s.arg); break; case "view": NHHud.Toast(NHAtmosphere.Night > .5f ? "Adaların ışıkları suya vuruyor..." : "Marmara ayaklarının altında."); break;
                case "heal": if (NHSave.Pay(500)) NHHud.Toast("Doktor: Turp gibisin. Geçmiş olsun."); break; case "fuel": if (NHSave.Pay(1200)) NHHud.Toast("Depo dolduruldu. İyi yolculuklar!"); break; case "afk": atmo.hour = (atmo.hour + 1) % 24; NHHud.Toast("AFK... 1 saat geçti  (" + atmo.Clock + ")"); break; case "hotel": if (NHSave.Pay(6500)) { atmo.hour = 9; NHHud.Toast("Güzel bir uyku çektin. Günaydın!"); } break; case "sleep": atmo.hour = 8; NHHud.Toast("Kendi yatağın gibisi yok. Günaydın!"); break; case "dance": danceT = 12; NHHud.Toast("Pist senin!"); break;
                case "home": player.Warp(NHVenueBuild.Apartment, NHVenueBuild.ApartmentYaw); { string ks = Random.value < .6f ? NHMetin.Sec("komsu", new[] { "Selda Hanım", "Metin Bey", "Fatma Teyze", "Tarık Bey", "Nilgün Hanım", "Haluk Bey", "Derya Hanım", "Cemal Bey", "Aylin Hanım", "Bülent Bey", "Seda Hanım", "Kadir Bey", "Ebru Hanım", "Sinan Bey", "Pınar Hanım" }[Random.Range(0, 15)]) : null; NHHud.Toast(ks == null ? "Evine hoş geldin" : "Kapıda komşun: " + ks); } break; case "down": foreach (NHVenueBuild.Spot q in b.spots) if (q.act == "homeexit") player.Warp(q.p, q.yaw); break; case "otel": NHOda.Resepsiyon(); break; case "asansor": NHOda.Asansor(); break; case "lobby": foreach (NHVenueBuild.Spot q in b.spots) if (q.act == "homeexit") player.Warp(q.p, q.yaw); break; case "lift": player.Warp(b.homePos, s.yaw); NHHud.Toast("Çatı terası. İnmek için asansöre gel"); break;
            }
        }
        /// <summary>Oda içindeki tezgâhlar için hazır menü.</summary>
        public void Ac(string baslik, params (string n, long p, string soz)[] l) { place = null; items.Clear(); foreach ((string n, long p, string soz) i in l) Food(i.n, i.p, i.soz); Show(baslik); }
        /// <summary>Hazır eylemli menü (asansör, resepsiyon).</summary>
        public void Sec(string baslik, List<(string n, string alt, long p, System.Action is_)> l) { place = null; items.Clear(); foreach ((string n, string alt, long p, System.Action is_) i in l) items.Add(new Item { n = i.n, sub = i.alt, price = i.p, buy = i.is_ }); Show(baslik); }
        private void Show(string t) { title = t; mode = 1; scroll = 0; Freeze(true); } private void Freeze(bool on) { player.Frozen = on; NHInput.Lock(!on); }
        public void Close() { NHTavla.Kapat(); NHOkey.Kapat(); NHBatak.Kapat(); if (mode == 2 && car != null) { car.SetSpec(car.Spec); } if (preview != null) Destroy(preview); mode = 0; Freeze(false); if (mode == 0) items.Clear(); }
        private void Food(string n, long p, string say) => items.Add(new Item { n = n, price = p, buy = () => { NHHud.Toast(say); string k = n.ToLowerInvariant(); foreach (string i in new[] { "çay", "kahve", "latte", "mocha", "ayran", "su", "tonik", "kokteyl", "içece" }) if (k == i || i != "su" && k.Contains(i)) { if (player.Rig != null) player.Rig.Oyna("Icme", 3.4f, .25f, 2.6f); break; } } });
        private void Menu(string m)
        {
            items.Clear(); switch (m)
            {
                case "doner": Food("Islak hamburger", 90, "Sarımsaklı sos parmaklarına aktı. Efsane."); Food("Yarım ekmek döner", 180, "Bol soğanlı döner. Doydun."); Food("Dürüm", 210, "Dürüm sıcacık."); Food("Kaşarlı tost", 130, "Uzayan kaşar..."); Food("Ayran", 40, "Buz gibi ayran!"); Show("KIZILKAYALAR"); if (place != null && place.v.type != NHVenueType.Doner) title = "KEBAP KÖŞESİ"; break;
                case "buck": Food("Filtre kahve", 95, "Kafein yüklendi."); Food("Buzlu latte", 145, "Serin serin."); Food("Neon mocha", 170, "Bardak karanlıkta parlıyor."); Food("San Sebastian", 210, "Ağızda dağılıyor."); Show("BUCKSTAR COFFEE"); break; case "kahve": items.Add(new Item { n = "Tavla oyna (bahis 250 TL)", sub = "Mars iki kat", price = 0, buy = () => { Close(); NHTavla.Ac(hud, 250); if (NHTavla.Acik) Freeze(true); } }); items.Add(new Item { n = "Türk kahvesi ve fal", price = 80, buy = () => NHHud.Toast(NHMetin.Sec("fal") ?? "Yol görünüyor.") }); Food("Osmanlı kahvesi", 110, "Damla sakızlı, enfes."); Food("Çay", 25, "Tavşan kanı."); Food("Lokum tabağı", 90, "Çifte kavrulmuş."); Food("Nargile köşesi", 350, "Biraz sohbet, biraz tavla."); Show("KAHVE MENÜSÜ"); break;
                case "net": Food("1 saat masa", 60, "GG WP!"); Food("5 saat gece paketi", 220, "Gece uzun."); Food("Enerji içeceği", 75, "Refleks +10"); Food("Kaşarlı tost", 90, "Klavyeye kırıntı düştü."); Food("VIP oda", 400, "240 Hz ekranların keyfini çıkar."); Show("EJUTSU INTERNET CAFE"); break; case "club": Food("Neon tonik (alkolsüz)", 240, "Bardağın dibi mavi yanıyor."); Food("Pembe siber kokteyl", 420, "Işıklar biraz daha parlak sanki."); Food("Su", 60, "Akıllıca."); Food("VIP loca", 6500, "Locan hazır. Gece senin."); Show("BeforeLife BAR"); break;
                case "west": Food("Westport tonik (alkolsüz)", 220, "Kaptanın önerisi."); Food("Liman kokteyli", 390, "Tuzlu, turunçgilli."); Food("Peynir tabağı", 460, "Paylaşmalık."); Food("Kaptan locası", 7200, "Marina manzaralı loca senin."); Show("WESTPORT BAR"); break; case "sushi": Food("Somon nigiri", 320, "Taptaze."); Food("Dragon roll", 450, "Şov gibi tabak."); Food("Ramen", 280, "Bol erişteli."); Show("SUSHI 2077"); break; case "burger": Food("Lab burger", 260, "Çift köfte, erimiş peynir."); Food("Sentetik tavuk", 220, "Gerçeğinden farksız."); Food("Patates", 95, "Çıtır."); Show("BURGER LAB"); break; case "tatli": Food("Künefe", 190, "Antep fıstıklı."); Food("Dondurma", 90, "Üç top."); Food("Baklava", 240, "Kırk kat."); Show("TATLICI"); break; case "market": Food("Su", 20, "Ferahladın."); Food("Sandviç", 110, "İdare eder."); Food("Oto kokusu", 85, "Çam kokusu."); Food("Kahve", 60, "Yola devam."); Show("PETROL OFİSİ MARKET"); break;
                case "giyim": Food("Neon şeritli ceket", 2400, "Ceket dolabına gitti."); Food("Spor ayakkabı", 1900, "Tabanı ışıklı!"); Food("Siber gözlük", 1250, "Dünya daha pembe."); Food("Kapüşonlu", 950, "Yumuşacık."); Show("MAĞAZA"); break; case "tekno": Food("Kulaklık", 1600, "Bas sağlam."); Food("Holo saat", 3200, "Saat havada duruyor."); Food("Plak: Boğaz Gecesi", 450, "Koleksiyona eklendi."); Food("Robot köpek", 8900, "Hav! (bip)"); Show("MAĞAZA"); break; case "pazar": Food("1 kg domates", 35, "Abla/abi bunlar bahçe malı."); Food("Karpuz", 90, "Kesmece!"); Food("Peluş ayı", 160, "Çok tatlı."); Food("Tişört", 120, "Üç alana bir bedava değil."); Show("SEMT PAZARI"); break;
            }
        }
        private void Guns()
        {
            items.Clear(); for (int i = 0; i < NHWeapons.All.Length; i++) { int k = i; NHWeapons.Gun g = NHWeapons.All[i]; if (!NHSave.HasGun(k)) items.Add(new Item { n = g.n, sub = "Şarjör " + g.mag + "  |  menzil " + (g.kind == 1 ? "atış" : g.range + " m") + "  |  tuş " + (k + 1), price = g.price, buy = () => { NHWeapons.Buy(k); NHHud.Toast(g.n + " alındı, " + (k + 1) + " tuşuyla kuşan"); Guns(); } }); else items.Add(new Item { n = "Mermi: " + g.n, sub = "Yedek: " + NHSave.Ammo(k), price = g.ammoPrice, buy = () => { NHSave.AddAmmo(k, g.mag * 3); Guns(); } }); } float keep = scroll; Show("SİLAH DÜNYASI"); scroll = keep;
        }
        private void Furn() { items.Clear(); for (int i = 0; i < NHLife.FurnNames.Length; i++) { int k = i; items.Add(new Item { n = NHLife.FurnNames[i], sub = "City's İstanbul'daki evine teslim", price = NHLife.FurnPrice[i], have = () => NHSave.HasFurn(k), buy = () => { NHSave.AddFurn(k); NHHud.Toast(NHLife.FurnNames[k] + " evine kuruldu"); } }); } Show("MOBİLYA SARAYI"); }
        private void Dealer(NHVenueBuild b)
        {
            items.Clear(); lot = b.homePos; lotYaw = b.homeYaw; NHRng r = new NHRng(b.v.name.Length * 31 + (int)b.v.c.x); foreach (int t in new[] { 0, 1, 2, 3, 5, 9, 8, 7, 6 }) { int ty = t, pc = r.Int(0, NHCarSpec.Paints.Length); long p = (long)(NHSave.CarPrice[t] * r.Range(.93f, 1.08f) / 1000) * 1000; items.Add(new Item { n = NHSave.CarNames[t], sub = "0 km, anahtar teslim", price = p, buy = () => { NHCarSpec s = new NHCarSpec { type = ty, paint = pc }; if (ty == NHModels.Sport) { s.rim = 1; s.spoiler = 2; } NHSave.AddCar(s); Spawn(s); NHHud.Toast("Hayırlı olsun! Araban galerinin önünde"); Close(); } }); }
            foreach (NHCarSpec c in NHSave.Cars) { NHCarSpec s = c; items.Add(new Item { n = "Garajım: " + NHSave.CarNames[s.type], sub = "Buraya getirt", price = 750, buy = () => { Spawn(s); NHHud.Toast("Araban getirildi"); Close(); } }); } Show(b.v.name.ToUpper());
        }
        private void Spawn(NHCarSpec s) { foreach (NHVehicle v in new List<NHVehicle>(NHVehicle.All)) if (v != player.Vehicle && v.Spec != null && v.Spec.id == s.id && s.id != "") Destroy(v.gameObject); NHVehicle.CreateSpec(s, lot + Vector3.up * .2f, lotYaw, game.transform); }
        public void SpawnOwned(Vector3 p, float yaw) { if (NHSave.Cars.Count == 0) return; NHVehicle.CreateSpec(NHSave.Cars[NHSave.Cars.Count - 1], p, yaw, game.transform); }
        private void Sell()
        {
            NHVehicle v = player.Vehicle; if (v == null || v.kind != NHVehicle.Kind.Car) { NHHud.Toast("Sadece araba alıyoruz"); return; } NHCarSpec s = v.Spec ?? new NHCarSpec { type = v.type }; long val = NHSave.Value(s) / 1000 * 1000; items.Clear(); items.Add(new Item { n = NHSave.CarNames[s.type] + " sat: " + NHSave.TL(val), sub = s.owned ? "Ruhsatlı, değerinde alırız" : "Ruhsatı yok... parça fiyatına", price = 0, buy = () => { player.ForceExit(); if (s.owned) NHSave.RemoveCar(s); Destroy(v.gameObject); NHSave.Earn(val); NHHud.Toast("Satıldı: +" + NHSave.TL(val)); Close(); } }); Show("ARABANI SAT");
        }

        // ------------------------------------------------------------ MODİFİYE GARAJI
        private void Garage(NHVenueBuild b, NHVenueBuild.Spot s)
        {
            car = player.Vehicle; if (car == null || car.kind != NHVehicle.Kind.Car) { NHHud.Toast("Garaja arabayla gir"); return; } if (car.Spec == null) car.SetSpec(new NHCarSpec { type = car.type, paint = NHCarSpec.PaintIndex(car.basePaint), rim = car.type == NHModels.Sport ? 1 : 0 }); if (car.Hasar > 4) { long onar = (long)(car.Hasar * 70) / 100 * 100 + 200; if (NHSave.Pay(onar)) { car.SetSpec(car.Spec); NHHud.Toast("Kaporta ve motor onarıldı: " + NHSave.TL(onar)); } else NHHud.Toast("Onarım " + NHSave.TL(onar) + " tutuyor, paran yetmiyor"); } work = car.Spec.Copy(); car.Park(s.p, s.yaw); cat = 0; ang = s.yaw + 35; mode = 2; Freeze(true);
        }
        private long Cost() { long c = 0; for (int k = 0; k < NHGarage.Parts.Length; k++) if (work.Get(k) != car.Spec.Get(k)) c += Mathf.Max(1500, NHGarage.Parts[k].Cost(work.Get(k))); return c; }

        public void Tick(float dt)
        {
            if (Open && NHInput.Down(NHKey.Esc)) { NHAudio.Play(NHAudio.Sfx.Click); Close(); return; }
            if (mode == 2 && car != null) { Vector3 t = car.transform.position + Vector3.up * .75f; Quaternion q = Quaternion.Euler(pitch, ang, 0); ang += dt * 5; cam.transform.position = t + q * new Vector3(-1.4f, 0, -zoom); cam.transform.rotation = q; cam.fieldOfView = 48; return; }
            if (danceT > 0) { danceT -= dt; player.Dancing = danceT > 0 && NHInput.Move.sqrMagnitude < .1f; if (NHInput.Move.sqrMagnitude > .1f) danceT = 0; } else player.Dancing = false;
        }

        // ------------------------------------------------------------ ARAYÜZ
        private void OnGUI()
        {
            if (mode == 0 || hud == null || !hud.done) return; hud.Styles(); GUI.depth = -5; float k = Screen.height / 1080f; Matrix4x4 m = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k; if (mode == 1) List(W); else GarageUI(W); GUI.matrix = m;
        }
        private void List(float W)
        {
            Rect p = new Rect(W * .5f - 380, 150, 760, 780); hud.Box(p, new Color(.015f, .01f, .04f, .92f)); hud.Box(new Rect(p.x, p.y, p.width, 4), NHHud.Mg); hud.Text(new Rect(p.x + 32, p.y + 22, 480, 50), title, hud.Big, Color.white); hud.Text(new Rect(p.x + 32, p.y + 72, 480, 30), "Cüzdan: " + NHSave.TL(NHSave.Money), hud.Mid, NHHud.Cy); int per = 9, st = Mathf.Clamp(Mathf.RoundToInt(scroll), 0, Mathf.Max(0, items.Count - per)); Event e = Event.current; if (e.type == EventType.ScrollWheel) { scroll = Mathf.Clamp(scroll + Mathf.Sign(e.delta.y), 0, Mathf.Max(0, items.Count - per)); e.Use(); }
            for (int i = 0; i < per && st + i < items.Count; i++) { Item q = items[st + i]; Rect r = new Rect(p.x + 28, p.y + 120 + i * 64, 704, 56); bool h = q.have != null && q.have(); hud.Box(r, new Color(1, 1, 1, r.Contains(e.mousePosition) ? .13f : .06f)); hud.Text(new Rect(r.x + 16, r.y + 4, 420, 28), q.n, hud.Mid, h ? Color.gray : Color.white); hud.Text(new Rect(r.x + 16, r.y + 30, 420, 22), q.sub, hud.Small, new Color(.65f, .7f, .85f)); if (h) hud.Text(new Rect(r.x + 520, r.y, 170, 56), "SENDE VAR", hud.Center, NHHud.Cy); else if (hud.Button(new Rect(r.x + 500, r.y + 8, 190, 40), q.price > 0 ? NHSave.TL(q.price) : "ONAYLA")) { if (q.price <= 0 || NHSave.Pay(q.price)) { q.buy?.Invoke(); return; } } }
            if (hud.Button(new Rect(p.x + 28, p.yMax - 66, 200, 44), "KAPAT (Esc)")) Close(); if (items.Count > per) hud.Text(new Rect(p.x + 250, p.yMax - 66, 460, 44), "Tekerlek ile kaydır  (" + (st + 1) + "-" + Mathf.Min(items.Count, st + per) + " / " + items.Count + ")", hud.Small, Color.gray);
        }
        private void GarageUI(float W)
        {
            Rect p = new Rect(0, 0, 520, 1080); hud.Box(p, new Color(.015f, .01f, .04f, .86f)); hud.Box(new Rect(520, 0, 3, 1080), NHHud.Mg); hud.Text(new Rect(32, 26, 480, 50), "UNDERGROUND GARAJ", hud.Big, Color.white); hud.Text(new Rect(32, 76, 460, 30), NHSave.CarNames[work.type] + "   |   " + NHSave.TL(NHSave.Money), hud.Small, NHHud.Cy);
            for (int i = 0; i < 5; i++) { Rect r = new Rect(28 + (i % 3) * 158, 116 + i / 3 * 48, 150, 40); if (hud.Button(r, "")) cat = i; hud.Text(r, NHGarage.Cats[i], new GUIStyle(hud.Center) { fontSize = 14 }, cat == i ? NHHud.Cy : Color.white); } float y = 228; for (int k = 0; k < NHGarage.Parts.Length; k++)
            {
                NHGarage.Part g = NHGarage.Parts[k]; if (g.cat != NHGarage.Cats[cat]) continue; int v = work.Get(k); hud.Box(new Rect(28, y, 466, 84), new Color(1, 1, 1, .055f)); hud.Text(new Rect(44, y + 6, 300, 26), g.name, hud.Mid, Color.white); int cost = work.Get(k) != car.Spec.Get(k) ? Mathf.Max(1500, g.Cost(v)) : 0; hud.Text(new Rect(330, y + 6, 160, 26), cost > 0 ? NHSave.TL(cost) : "takılı", hud.Small, cost > 0 ? NHHud.Mg : Color.gray); int nv = v; if (hud.Button(new Rect(44, y + 38, 44, 36), "<")) nv = (v + g.opt.Length - 1) % g.opt.Length; if (hud.Button(new Rect(434, y + 38, 44, 36), ">")) nv = (v + 1) % g.opt.Length; if (g.name.StartsWith("Renk") || g.name == "Vinil rengi") { Color c = NHMaterials.Pal[(int)NHCarSpec.Paints[v]]; hud.Box(new Rect(100, y + 38, 322, 36), c); hud.Text(new Rect(100, y + 38, 322, 36), g.opt[v] + " / " + g.opt.Length, hud.Center, Color.white); } else hud.Text(new Rect(100, y + 38, 322, 36), g.opt[v] + "   " + (v + 1) + "/" + g.opt.Length, hud.Center, NHHud.Cy); if (nv != v) { work.Set(k, nv); car.SetSpec(work, false); } y += 92;
            }
            float[] st = { .45f + .13f * work.engine + .06f * work.turbo, .4f + .1f * work.engine + .12f * work.turbo, .45f + .22f * work.tires + .03f * work.ride, .4f + .26f * work.brakes, .1f + .3f * work.nitro }; string[] sn = { "Son hız", "Hızlanma", "Yol tutuş", "Fren", "Nitro" }; hud.Box(new Rect(W - 380, 40, 340, 196), NHHud.Bg); for (int i = 0; i < 5; i++) { hud.Text(new Rect(W - 362, 52 + i * 35, 110, 26), sn[i], hud.Small, Color.white); hud.Box(new Rect(W - 250, 62 + i * 35, 190, 8), new Color(1, 1, 1, .13f)); hud.Box(new Rect(W - 250, 62 + i * 35, 190 * Mathf.Clamp01(st[i]), 8), i % 2 == 0 ? NHHud.Cy : NHHud.Mg); }
            long tot = Cost(); hud.Text(new Rect(32, 924, 460, 34), "Toplam: " + NHSave.TL(tot), hud.Mid, tot > NHSave.Money ? NHHud.Mg : Color.white); if (hud.Button(new Rect(28, 968, 230, 52), "SATIN AL") && tot > 0 && NHSave.Pay(tot)) { NHCarSpec s = work.Copy(); if (s.owned) { int i = NHSave.Cars.FindIndex(c => c.id == s.id); if (i >= 0) NHSave.Cars[i] = s; NHSave.Write(); } car.Spec = s; car.SetSpec(s); work = s.Copy(); NHHud.Toast("Parçalar takıldı!"); } if (hud.Button(new Rect(270, 968, 224, 52), "GARAJDAN ÇIK")) { Close(); return; } hud.Text(new Rect(540, 1036, 700, 30), "Sürükle: döndür    Tekerlek: yakınlaştır    Esc: çık (alınmayan parçalar sökülür)", hud.Small, new Color(.8f, .85f, 1));
            Event e = Event.current; if (e.mousePosition.x > 524) { if (e.type == EventType.MouseDrag) { ang += e.delta.x * .35f; pitch = Mathf.Clamp(pitch + e.delta.y * .25f, 2, 55); e.Use(); } else if (e.type == EventType.ScrollWheel) { zoom = Mathf.Clamp(zoom + Mathf.Sign(e.delta.y) * .4f, 3.8f, 8.5f); e.Use(); } }
        }
    }
}
