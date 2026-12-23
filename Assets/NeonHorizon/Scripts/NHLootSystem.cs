using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonHorizon
{
    /// <summary>Ganimet, çanta ve çatışmanın tek giriş noktası. Create ile kurulur, her karede Tick ile yürür.</summary>
    public class NHLootSystem : MonoBehaviour
    {
        private static NHLootSystem me; public static NHRng Rng = new NHRng(2077); private static readonly NHLootBag empty = new NHLootBag();
        public NHPlayer player; public NHHud hud; public NHTraffic traffic; public NHWeapons guns; public Camera cam; private NHLootBag bag; private NHLootWorld world; private NHLootFight fight; private NHLootScreen screen; private System.Action<string> save; private bool dirty; private float saveT; private int gunMask;
        public static bool Ready => me != null; public static NHLootBag Bag => me != null ? me.bag : empty; public static NHZorluk Zorluk { get => Bag.zorluk; set { if (me == null || me.bag.zorluk == value) return; me.bag.zorluk = value; me.bag.Touch(); } }
        /// <summary>Dışarıdan gelen ek şans (gelişim dalı, siber donanım). Uğur eşyasıyla toplanır.</summary>
        public static float ExtraLuck; public static float Luck => Mathf.Clamp(Bag.Luck + ExtraLuck, -1, 1);
        /// <summary>Çantadan satış şu an yapılabilir mi; tezgâhta satışa geçilirse buraya koşul bağlanır. Boşsa her yerde.</summary>
        public static System.Func<bool> CanSell; public static bool Open => me != null && me.screen.IsOpen;

        private struct Raw { public float rate, spread, reload, kick; public int mag; public long ammoPrice; }
        private static Raw[] raw; private static readonly float[] dmg = new float[16];
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void ResetStatics() { RestoreGuns(); me = null; ExtraLuck = 0; CanSell = null; empty.items.Clear(); }

        /// <summary>saved: NHSave.Loot; save: NHSave.Loot'a yazan işlev (null ise kayıt yapılmaz). NHWeapons.Setup'tan önce çağrılmalı.</summary>
        public static NHLootSystem Create(NHPlayer player, NHHud hud, NHTraffic traffic, NHWeapons guns, Camera cam, Transform root, string saved, System.Action<string> save)
        {
            GameObject g = new GameObject("Ganimet_Sistemi"); g.transform.SetParent(root, false); NHLootSystem s = g.AddComponent<NHLootSystem>(); s.player = player; s.hud = hud; s.traffic = traffic; s.guns = guns; s.cam = cam; Rng = new NHRng(System.Environment.TickCount);
            s.bag = new NHLootBag(); me = s; if (!s.bag.FromText(saved)) foreach (string id in new[] { "y_simit", "y_cay", "h_bant" }) { NHLootItem i = NHLoot.Make(ref Rng, NHLoot.Find(id), 0); i.n = 2; s.bag.Add(i); }
            s.world = g.AddComponent<NHLootWorld>(); s.world.player = player; s.fight = g.AddComponent<NHLootFight>(); s.fight.Setup(player, hud, cam); s.screen = g.AddComponent<NHLootScreen>(); s.screen.sys = s; s.screen.hud = hud; s.bag.Changed += s.OnBag; s.save = save; s.ApplyGuns(); return s;
        }
        private void OnBag() { dirty = true; ApplyGuns(); }
        private void Flush() { if (!dirty) return; dirty = false; saveT = 0; save?.Invoke(bag.ToText()); }
        private void OnDestroy() { Flush(); RestoreGuns(); if (me == this) me = null; }

        /// <summary>Her karede bir kez. busy: harita, dükkân ya da sohbet açık. true dönerse çanta ekranı açıktır, oyunun geri kalanı bu kare beklemeli.</summary>
        public static bool Tick(float dt, bool busy) => me != null && me.Step(dt, busy);
        private bool Step(float dt, bool busy)
        {
            if (screen.IsOpen) { screen.Step(); return true; } if (dt > 0) { world.Tick(dt); fight.Tick(dt); } if (dirty && (saveT += Time.unscaledDeltaTime) > 3) Flush();
            if (busy || player.Frozen || NHLootFight.Down || !NHLootKeys.Bag) return false; screen.Show(); player.Frozen = true; guns.Blocked = true; Time.timeScale = 0; NHInput.Lock(false); NHAudio.Play(NHAudio.Sfx.Click); return true;
        }
        internal void CloseScreen() { screen.Hide(); player.Frozen = false; player.Hush = Time.frameCount; Time.timeScale = 1; NHInput.Lock(true); NHAudio.Play(NHAudio.Sfx.Click, .7f, .8f); Flush(); }

        // ------------------------------------------------------------ SİLAH BAĞLANTISI
        /// <summary>Ganimetten kuşanılmış silah var mı (NHSave.HasGun bunu da sayar).</summary>
        public static bool HasGun(int i) => me != null && (me.gunMask & 1 << i) != 0;
        /// <summary>Oyuncunun vuruş başına hasarı; ganimet silahının çarpanı dahil.</summary>
        public static float Damage(int gun) => gun < 0 || gun >= NHLoot.GunDamage.Length ? 25 : NHLoot.GunDamage[gun] * (dmg[gun] > 0 ? dmg[gun] : 1);
        private static void RestoreGuns()
        {
            if (raw == null) return; for (int i = 0; i < raw.Length; i++) { NHWeapons.Gun g = NHWeapons.All[i]; Raw r = raw[i]; g.rate = r.rate; g.spread = r.spread; g.reload = r.reload; g.kick = r.kick; g.mag = r.mag; g.ammoPrice = r.ammoPrice; dmg[i] = 1; } raw = null;
        }
        /// <summary>NHWeapons.All'daki değerleri asıl hallerinden başlayıp kuşanılmış silahın çarpanlarıyla yazar.</summary>
        private void ApplyGuns()
        {
            RestoreGuns(); int n = NHWeapons.All.Length; raw = new Raw[n]; gunMask = 0;
            for (int i = 0; i < n; i++)
            {
                NHWeapons.Gun g = NHWeapons.All[i]; raw[i] = new Raw { rate = g.rate, spread = g.spread, reload = g.reload, kick = g.kick, mag = g.mag, ammoPrice = g.ammoPrice }; dmg[i] = 1; NHLootItem x = bag.Equipped(NHLootCat.Silah, i); if (x == null) continue;
                NHLootStats s = NHLoot.Stats(x); gunMask |= 1 << i; dmg[i] = s.dmg; g.rate *= s.rate; g.spread *= s.spread; g.reload *= s.reload; g.kick *= s.kick; g.mag = g.kind == 2 ? 1 : Mathf.Max(1, Mathf.RoundToInt(g.mag * s.mag)); g.ammoPrice = g.ammoPrice * g.mag / raw[i].mag;
            }
        }

        // ------------------------------------------------------------ ALMA / KULLANMA / SATMA
        private static bool Loads(NHLootItem i) => i.def.cat == NHLootCat.Mermi && (i.def.slot == 7 || NHSave.HasGun(i.def.slot) || HasGun(i.def.slot));
        private static void Load(int gun, int n) { if (gun == 7 && !NHSave.HasGun(7)) NHSave.AddGun(7); NHSave.AddAmmo(gun, n); }
        internal static bool CanTake(NHLootItem i) => me != null && (i.def.cat == NHLootCat.Nakit || Loads(i) || me.bag.Room(i) > 0);
        /// <summary>Eşyayı oyuncuya verir: para cüzdana, silahı olan mermi yedeğe, kalanı çantaya. Dönen: sığmayan adet. Görev ödülü için de kullanılabilir (fresh = true).</summary>
        public static int Collect(NHLootItem i, bool fresh = true)
        {
            if (me == null || i == null) return 0; if (i.def.cat == NHLootCat.Nakit) { NHSave.Earn(i.n); NHHud.Toast("+" + NHSave.TL(i.n)); return 0; }
            if (Loads(i)) { Load(i.def.slot, i.n); NHHud.Toast("+" + i.n + " " + i.def.name); NHAudio.Play(NHAudio.Sfx.Door, .4f, 1.6f); return 0; }
            int left = me.bag.Add(i); if (left == i.n) { NHHud.Toast("Çanta dolu"); return left; } if (fresh && i.def.cat == NHLootCat.Silah) NHSave.AddAmmo(i.def.slot, NHWeapons.All[i.def.slot].mag);
            NHHud.Toast(NHLoot.TierName[i.tier] + ": " + i.Name + (i.n - left > 1 ? " x" + (i.n - left) : "") + (i.tier == 0 && Random.value < .3f && NHMetin.Sec("esya") is string cop ? "   Dibinden bir de şu çıktı: " + cop : "")); NHAudio.Play(i.tier >= 3 ? NHAudio.Sfx.Arrive : NHAudio.Sfx.Door, .5f, i.tier >= 3 ? 1.2f : 1.5f); return left;
        }
        /// <summary>Kuşan / kullan. Dönen: ekranda gösterilecek kısa mesaj.</summary>
        internal string Use(int k)
        {
            if (k < 0 || k >= bag.items.Count) return ""; NHLootItem i = bag.items[k];
            switch (i.def.cat)
            {
                case NHLootCat.Silah:
                    bag.ToggleEquip(k); if (!i.eq) return "Çıkarıldı"; for (int q = bag.items.Count - 1; q >= 0; q--) { NHLootItem a = bag.items[q]; if (a.def.cat == NHLootCat.Mermi && a.def.slot == i.def.slot) { Load(a.def.slot, a.n); bag.Take(q); } } return "Kuşanıldı: " + (i.def.slot + 1) + " tuşu";
                case NHLootCat.Giyim: bag.ToggleEquip(k); return i.eq ? "Giyildi" : "Çıkarıldı";
                case NHLootCat.Mermi: if (!Loads(i)) return "Bu mermiyi atacak silahın yok"; Load(i.def.slot, i.n); bag.Take(k); return "Yedeğe eklendi";
                case NHLootCat.Saglik: if (!NHLootFight.Heal(NHLoot.Heal(i), i.def.armor, false)) return "Zaten turp gibisin"; bag.Take(k, 1); return "Yaran sarıldı";
                case NHLootCat.Yiyecek: if (!NHLootFight.Heal(NHLoot.Heal(i), i.def.armor, true)) return "Tıka basa doysan da faydası yok, canın tam"; bag.Take(k, 1); return "Afiyet olsun";
                case NHLootCat.Parca: return "Parça: tezgâhta işe yarar";
                default: return "Bununla bir şey yapılmaz, sat gitsin";
            }
        }
        public static long Price(NHLootItem i) { if (i.def.cat != NHLootCat.Silah && i.def.cat != NHLootCat.Mermi) return NHLoot.Price(i); NHWeapons.Gun g = NHWeapons.All[i.def.slot]; return raw == null ? NHLoot.Price(i, g.price, g.ammoPrice, g.mag) : NHLoot.Price(i, g.price, raw[i.def.slot].ammoPrice, raw[i.def.slot].mag); }
        internal string Sell(int k, bool all)
        {
            if (k < 0 || k >= bag.items.Count) return ""; NHLootItem i = bag.items[k]; if (i.eq) return "Önce üstünden çıkar"; if (CanSell != null && !CanSell()) return "Burada alıcı yok"; long p = Price(i) * (all ? i.n : 1); bag.Take(k, all ? i.n : 1); NHSave.Earn(p); return "Satıldı: +" + NHSave.TL(p);
        }
        internal string DropAt(int k) { if (k < 0 || k >= bag.items.Count) return ""; if (bag.items[k].eq) return "Önce üstünden çıkar"; NHLootItem i = bag.Take(k); Vector3 p = player.WorldPos + Quaternion.Euler(0, player.Yaw, 0) * Vector3.forward * (player.Vehicle != null ? 3f : 1.1f); NHLootWorld.Put(i, p, false); return "Bırakıldı: " + i.Name; }
        /// <summary>Etkisiz kalan sivilin üstünden çıkanlar. NHTraffic.Down çağırır; çocuk modellerinde (40-43) hiçbir şey olmaz.</summary>
        public static void PedLoot(Vector3 p, int variant)
        {
            if (me == null || variant >= 40) return; if (Rng.Chance(.4f)) NHLootWorld.Put(NHLoot.Cash((int)(Rng.Range(30, 420) * (1 + NHWorld.Wealth(p.x, p.z)))), p + NHLootWorld.Around(.5f)); NHLootWorld.Scatter(NHLootSource.Sivil, p, 1, .6f);
        }
    }

    /// <summary>Çanta ekranının tuşları (NHInput'ta karşılığı olmayanlar). Kol: Y aç/kapat, A kullan, X bırak, RB sat, RT hepsini sat, LB sırala.</summary>
    public static class NHLootKeys
    {
#if ENABLE_INPUT_SYSTEM
        private static bool K(Key k) => Keyboard.current != null && Keyboard.current[k].wasPressedThisFrame;
        private static Gamepad G => Gamepad.current;
        public static bool Bag => K(Key.I) || G != null && G.buttonNorth.wasPressedThisFrame;
        public static bool Close => Bag || K(Key.Escape) || G != null && G.buttonEast.wasPressedThisFrame;
        public static bool Use => K(Key.E) || K(Key.Enter) || G != null && G.buttonSouth.wasPressedThisFrame;
        public static bool Drop => K(Key.X) || G != null && G.buttonWest.wasPressedThisFrame;
        public static bool Sell => K(Key.F) || G != null && G.rightShoulder.wasPressedThisFrame;
        public static bool SellAll => K(Key.G) || G != null && G.rightTrigger.wasPressedThisFrame;
        public static bool Sort => K(Key.R) || G != null && G.leftShoulder.wasPressedThisFrame;
        public static bool Hard => K(Key.T) || G != null && G.selectButton.wasPressedThisFrame;
        public static Vector2 Nav => NHInput.Move + (G != null ? G.dpad.ReadValue() : Vector2.zero);
        public static bool Pad => G != null && G.lastUpdateTime > (Keyboard.current != null ? Keyboard.current.lastUpdateTime : 0) && G.lastUpdateTime > (Mouse.current != null ? Mouse.current.lastUpdateTime : 0);
#else
        public static bool Bag => Input.GetKeyDown(KeyCode.I); public static bool Close => Bag || Input.GetKeyDown(KeyCode.Escape); public static bool Use => Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return); public static bool Drop => Input.GetKeyDown(KeyCode.X);
        public static bool Sell => Input.GetKeyDown(KeyCode.F); public static bool SellAll => Input.GetKeyDown(KeyCode.G); public static bool Sort => Input.GetKeyDown(KeyCode.R); public static bool Hard => Input.GetKeyDown(KeyCode.T); public static Vector2 Nav => NHInput.Move; public static bool Pad => false;
#endif
    }
}
