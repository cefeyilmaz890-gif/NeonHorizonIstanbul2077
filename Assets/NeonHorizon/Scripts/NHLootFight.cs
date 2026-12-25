using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    public enum NHTaraf { Cete, Soyguncu, Polis, Sirket }

    /// <summary>
    /// Çatışma: silahlı insanlar (fark et, siper al, ateş et, doldur, kuşat, kaç, teslim ol) ve oyuncunun canı/zırhı.
    /// Yol bulma yoktur; hedefe düz gider, engeli yana saparak aşar. Yerden kaldırılan her şey havuza döner.
    /// </summary>
    public partial class NHLootFight : MonoBehaviour
    {
        public enum St { Bekle, FarkEt, Siper, Ates, Doldur, Kusat, Kac, Teslim }

        /// <summary>Birlikte hareket eden grup. Spawn döndürür; olay kodu sonucu buradan izler.</summary>
        public class Squad
        {
            public NHTaraf side; public int level, pending, alive, killed, fled, surrendered; public bool hostile, over; internal bool alerted, dost; public Squad rival; public Vector3 center; public float radius; internal System.Action<Squad> done; internal NHVehicle arac; internal int inen;
            /// <summary>Hâlâ savaşabilecekler (doğmayı bekleyenler dahil).</summary>
            public int Active => alive + pending;
            /// <summary>Grubu verilen noktaya karşı uyarır.</summary>
            public void Alert(Vector3 from) => NHLootFight.Alert(this, from);
            /// <summary>Kalanları savaşmadan uzaklaştırır.</summary>
            public void Retreat() { if (me == null || over) return; pending = 0; foreach (Unit u in me.units) if (u.on && u.sq == this && u.st != St.Teslim) me.Go(u, St.Kac); me.Check(this); }
            /// <summary>Hepsini anında kaldırır; ganimet bırakmaz, done çağrılmaz.</summary>
            public void Dismiss() { if (me == null) return; over = true; pending = 0; foreach (Unit u in me.units) if (u.on && u.sq == this) me.Off(u); me.squads.Remove(this); }
        }
        private class Unit
        {
            public Transform root, gun; public MeshFilter gunF; public MeshRenderer gunR; public NHHumanoid h; public NHRig rig; public CharacterController cc; public int variant, wpn, mag, burst, shape = -1; public bool on, los, hasCover, arrived, counted, inis; public Squad sq; public St st; public Unit foe;
            public float hp, hpMax, ar, t, react, think, cool, seen, settle, flinch, low, vy, yaw, coverT, probe, steer, side, stuck, showHp, tilt, still; public int sira; public float uzak; public bool icte; public Vector3 nobet, pos, goal, cover, peek, vel, knock, last;
        }
        private struct Wpn { public float gap, dmg, err, range, reload, pitch; public int min, max, mag, pellets, shape, item; }
        // Sıra: tabanca, kısa otomatik, pompalı, tüfek, ağır tabanca. item = NHWeapons sırası.
        private static readonly Wpn[] W =
        {
            new Wpn { gap = .38f, dmg = 9, err = 1.7f, range = 55, reload = 1.7f, pitch = 1.1f, min = 2, max = 4, mag = 12, pellets = 1, shape = 0, item = 0 }, new Wpn { gap = .12f, dmg = 5, err = 2.6f, range = 50, reload = 2.1f, pitch = 1.3f, min = 4, max = 8, mag = 28, pellets = 1, shape = 1, item = 1 },
            new Wpn { gap = 1f, dmg = 5, err = 3.2f, range = 26, reload = 2.8f, pitch = .7f, min = 1, max = 2, mag = 6, pellets = 6, shape = 3, item = 2 }, new Wpn { gap = .16f, dmg = 9, err = 1.5f, range = 90, reload = 2.3f, pitch = .95f, min = 3, max = 5, mag = 26, pellets = 1, shape = 2, item = 3 },
            new Wpn { gap = .65f, dmg = 17, err = 1.6f, range = 60, reload = 2f, pitch = .82f, min = 1, max = 3, mag = 7, pellets = 1, shape = 0, item = 4 }
        };
        // Kolay, Normal, Zor, Efsane. zGuns: aynı anda oyuncuya ateş edebilecek kişi sayısı.
        private static readonly float[] zErr = { 1.7f, 1f, .76f, .56f }, zDmg = { .6f, 1f, 1.35f, 1.8f }, zHp = { .8f, 1f, 1.2f, 1.45f }, zReact = { 1.1f, .7f, .45f, .25f }; private static readonly int[] zGuns = { 2, 3, 4, 6 };

        public const int MaxUnits = 24; private const int Mask = ~(1 << 2); private static NHLootFight me; private readonly List<Unit> units = new List<Unit>(MaxUnits); private readonly List<Squad> squads = new List<Squad>(); private NHPlayer player; private NHHud hud; private Camera cam; private int shooters; private bool coverUsed; private Vector3 pLast, pVel;
        private float hp = CanTaban, ar, food, calm = 99, hurt, downT, hitAng; private int hpShown = -1, arShown = -1; private string hpText = "", arText = "";
        /// <summary>Silahlı kişiler ateş edince kalabalığı ürkütmek için (NHTraffic.Panic bağlanır). Boşsa yayalar tepkisiz kalır.</summary>
        public static System.Action<Vector3> Panic; private static float panicT;
        /// <summary>Oyuncu yere serilince, hastaneye gitmeden hemen önce. Play'e her basışta sıfırlanır.</summary>
        public static event System.Action PlayerDown;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void ResetStatics() { me = null; Panic = null; PlayerDown = null; panicT = 0; }
        internal void Setup(NHPlayer p, NHHud h, Camera c) { me = this; player = p; hud = h; cam = c; pLast = p.WorldPos; BuildFx(); }
        private void OnDestroy() { if (me == this) me = null; foreach (Mesh m in fxMesh) if (m != null) Destroy(m); foreach (Mesh m in gunMesh) if (m != null) Destroy(m); }

        // ------------------------------------------------------------ DIŞARIYA AÇIK
        /// <summary>
        /// Noktanın çevresine silahlı grup kurar (karede bir kişi doğar; toplam sınır MaxUnits). level 1-3: can, zırh ve silah kalitesi.
        /// hostile: oyuncuyu görünce saldırır (tarafsız devriyede false; vurulursa yine karşılık verir). alert: baştan uyanık.
        /// done: herkes ölünce, kaçınca ya da teslim olunca bir kez çağrılır. Sistem kurulmamışsa ya da yer yoksa null döner.
        /// </summary>
        public static Squad Spawn(Vector3 center, int count, NHTaraf side, int level = 1, bool hostile = true, bool alert = false, float radius = 7, System.Action<Squad> done = null)
        {
            if (me == null || count <= 0) return null; int free = MaxUnits; foreach (Squad q in me.squads) free -= q.Active; count = Mathf.Min(count, free); if (count <= 0) return null;
            Squad s = new Squad { side = side, level = Mathf.Clamp(level, 1, 3), pending = count, hostile = hostile, center = center, radius = Mathf.Max(1.5f, radius), done = done, alerted = alert }; me.squads.Add(s); return s;
        }
        /// <summary>İki grubu birbirine düşman eder (çete çatışması, polis baskını).</summary>
        public static void Clash(Squad a, Squad b) { if (a == null || b == null || a == b) return; a.rival = b; b.rival = a; Alert(a, b.center); Alert(b, a.center); }
        public static void Alert(Squad s, Vector3 from) { if (me == null || s == null) return; s.alerted = true; foreach (Unit u in me.units) if (u.on && u.sq == s && u.st == St.Bekle) { me.Go(u, St.FarkEt); u.react = zReact[(int)NHLootSystem.Zorluk] * Random.Range(.6f, 1.6f); Face(u, from, 999); } }
        /// <summary>Oyuncuyla çatışan kişi sayısı (müzik, polis yıldızı, hızlı yolculuk engeli için).</summary>
        public static int Fighting { get { int n = 0; if (me != null) foreach (Unit u in me.units) if (u.on && u.sq.hostile && u.foe == null && u.st != St.Bekle && u.st != St.Kac && u.st != St.Teslim) n++; return n; } }
        public static float Health => me != null ? me.hp : CanTaban; public static float Armor => me != null ? me.ar : 0; public static bool Down => me != null && me.downT > 0;

        /// <summary>Oyuncunun mermisi. En yakın silahlı kişiyi vurur; vurduysa true. Her çağrı silah sesi sayılır ve çevredekileri uyandırır.</summary>
        public static bool Hit(Vector3 o, Vector3 d, float max, int gun, float push, out Vector3 at)
        {
            at = o; if (me == null) return false; me.Noise(o, 65); Unit b = null; float bt = max; bool head = false; foreach (Unit u in me.units) if (u.on && Ray(u.pos, 1.78f - .6f * u.low, o, d, .2f, bt, out float t, out bool hd)) { b = u; bt = t; head = hd; } if (b == null) return false;
            at = o + d * bt; float far = Mathf.Lerp(1.05f, .55f, bt / Mathf.Max(1, NHWeapons.All[Mathf.Clamp(gun, 0, NHWeapons.All.Length - 1)].range)); me.Hurt(b, NHLootSystem.Damage(gun) * NHGelisim.Hasar * far * (head ? 2.2f : 1), d, push, true); return true;
        }
        /// <summary>Patlama: silahlı kişiler ve oyuncu, uzaklığa göre hasar alır.</summary>
        public static void Blast(Vector3 p, float r)
        {
            if (me == null) return; me.Noise(p, 90); foreach (Unit u in me.units) if (u.on) { Vector3 d = u.pos + Vector3.up - p; float l = d.magnitude; if (l < r) me.Hurt(u, 260 * (1 - l / r), (d / Mathf.Max(l, .1f) + Vector3.up * .5f).normalized, 7, true); }
            float m = (me.player.WorldPos + Vector3.up - p).magnitude; if (m < r) me.HurtPlayer(95 * (1 - m / r), p);
        }
        /// <summary>Oyuncuya dışarıdan hasar (araba çarpması, yangın...).</summary>
        /// <summary>Yakın dövüş: en yakın düşmana vurur, sersemletir.</summary>
        public static bool Yumruk(Vector3 o, Vector3 d, float max, float dmg, float push)
        {
            if (me == null) return false; Unit b = null; float bt = max; foreach (Unit u in me.units) if (u.on && Ray(u.pos, 1.78f - .6f * u.low, o, d, .32f, bt, out float t, out bool _)) { b = u; bt = t; } if (b == null) return false;
            me.Noise(o, 9); me.Hurt(b, dmg * NHGelisim.Hasar, d, push, true); if (b.on && b.rig != null) b.rig.Oyna("Darbe", .8f, .06f); return true;
        }
        public static void DamagePlayer(float dmg, Vector3 from) { if (me != null) me.HurtPlayer(NHSiber.HasarSuz(dmg) * NHGelisim.Koruma, from); }
        /// <summary>Can ve zırh verir; slow: can yavaş yavaş gelir. Hiçbir işe yaramayacaksa false (eşya harcanmaz).</summary>
        public static bool Heal(float h, float armor, bool slow)
        {
            if (me == null || me.downT > 0) return false; bool a = h > 0 && me.hp + me.food < CanMax - .5f, b = armor > 0 && me.ar < ArMax - .5f; if (!a && !b) return false; if (a) { if (slow) me.food = Mathf.Min(CanMax - me.hp, me.food + h); else me.hp = Mathf.Min(CanMax, me.hp + h); } if (b) me.ar = Mathf.Min(ArMax, me.ar + armor); return true;
        }
        /// <summary>Bütün grupları ganimetsiz kaldırır (yeni oyun, ara sahne).</summary>
        public static void ClearAll() { if (me == null) return; for (int i = me.squads.Count - 1; i >= 0; i--) me.squads[i].Dismiss(); foreach (Unit u in me.units) if (u.on) me.Off(u); }

        // ------------------------------------------------------------ OYUNCU
        /// <summary>Taban can ve herkese verilen hafif yelek; implantlar canı, giyim zırhı bunun üstüne ekler. DolmaBekle: hasarsız geçen süre.</summary>
        private const float CanTaban = 150, ZirhTaban = 50, DolmaBekle = 4;
        public static float CanMax => CanTaban + NHSiber.Get(NHStat.Can); private static float ArMax => ZirhTaban + NHLootSystem.Bag.Armor; private Vector3 PlayerChest => player.WorldPos + Vector3.up * (player.Vehicle != null ? .9f : player.Crouched ? .7f : 1.15f);
        private static float Absorb(ref float armor, float dmg) { float a = Mathf.Min(armor, dmg * .65f); armor -= a; return dmg - a; }
        private void HurtPlayer(float dmg, Vector3 from)
        {
            if (downT > 0 || dmg <= 0) return; if (player.Siyriliyor) dmg *= .2f; NHHis.Titre(Mathf.Clamp(dmg * .03f, .2f, .8f), .3f, .16f); if (player.Vehicle != null && player.Vehicle.kind != NHVehicle.Kind.Bike) dmg *= .45f; hp -= Absorb(ref ar, dmg); calm = 0; food = 0; hurt = Mathf.Min(1, hurt + .25f + dmg * .015f); player.Kick(Mathf.Min(2.5f, dmg * .12f)); Vector3 d = from - player.WorldPos; hitAng = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; if (hp > 0) return; if (NHSiber.OlumdenDon()) { hp = CanMax * .5f; ar = ArMax; NHHud.Toast("İkinci Kalp devrede"); return; }
            hp = 0; downT = 1.6f; player.Frozen = true; if (player.Vehicle == null && player.Rig != null) player.Rig.Oyna("Dusme", 1.7f, .1f, .2f); NHHud.Toast("Işıklar söndü..."); NHAudio.Play(NHAudio.Sfx.Crash, .7f, .5f); PlayerDown?.Invoke();
        }
        private void Vitals(float dt)
        {
            Vector3 p = player.WorldPos, v = (p - pLast) / dt; pLast = p; if (v.sqrMagnitude > 90 * 90) v = Vector3.zero; pVel = Vector3.Lerp(pVel, v, 1 - Mathf.Exp(-8 * dt)); hurt = Mathf.MoveTowards(hurt, 0, dt * 1.4f); calm += dt;
            if (downT > 0) { if ((downT -= dt) <= 0) Hospital(); return; } if (food > 0) { float k = Mathf.Min(food, 7 * dt); food -= k; hp = Mathf.Min(CanMax, hp + k); } if (calm > DolmaBekle) hp = Mathf.Min(CanMax, hp + 35 * dt); hp = Mathf.Min(hp, CanMax); ar = calm > DolmaBekle ? Mathf.MoveTowards(ar, ArMax, 20 * dt) : Mathf.Min(ar, ArMax);
        }
        private void Hospital()
        {
            downT = 0; hp = CanMax; ar = food = hurt = 0; calm = 99; player.Frozen = false; ClearAll(); Vector3 p = player.WorldPos, to = p; float b = 1e12f; foreach (NHVenues.Venue v in NHVenues.All) if (v.type == NHVenueType.Hospital) { float q = (v.c - new Vector2(p.x, p.z)).sqrMagnitude; if (q < b) { b = q; to = new Vector3(v.c.x, 0, v.c.y); } }
            long fee = System.Math.Min(NHSave.Money, 2500); if (fee > 0) NHSave.Pay(fee); if (b < 1e11f) hud.onTravel?.Invoke(to); NHHud.Toast("Hastanede uyandın. Fatura: " + NHSave.TL(fee));
        }

        // ------------------------------------------------------------ KİŞİ HAVUZU
        private Unit Get(int variant)
        {
            Unit f = null; foreach (Unit u in units) if (!u.on) { if (u.variant == variant) return u; f = u; } if (units.Count < MaxUnits) { f = new Unit(); GameObject g = new GameObject("Silahli") { layer = 2 }; g.transform.SetParent(transform, false); f.root = g.transform; f.cc = g.AddComponent<CharacterController>(); f.cc.height = 1.76f; f.cc.radius = .28f; f.cc.center = new Vector3(0, .92f, 0); f.cc.stepOffset = .4f; f.cc.slopeLimit = 52; f.cc.skinWidth = .03f; units.Add(f); }
            else if (f == null) return null; else Destroy(f.h.gameObject);   // havuz dolu: boştaki gövde başka kılığa girer
            f.variant = variant; f.h = NHModels.MakeHuman(variant, f.root); f.h.transform.localPosition = Vector3.zero; f.h.transform.localRotation = Quaternion.identity; f.rig = f.h as NHRig; f.shape = -1; GameObject s = new GameObject("Silah"); s.transform.SetParent(f.h.armR, false); s.transform.localPosition = new Vector3(0, -.66f, .05f); s.transform.localRotation = Quaternion.Euler(90, 0, 0); f.gun = s.transform; f.gunF = s.AddComponent<MeshFilter>(); f.gunR = s.AddComponent<MeshRenderer>(); return f;
        }
        private readonly Mesh[] gunMesh = new Mesh[4]; private readonly Material[][] gunMat = new Material[4][];
        private void Arm(Unit u) { int s = W[u.wpn].shape; if (u.shape == s) return; u.shape = s; if (gunMesh[s] == null) { NHMeshBuilder b = new NHMeshBuilder(); NHLootWorld.GunShape(b, s, s % 2 == 0 ? NHCol.Magenta : NHCol.Cyan); gunMesh[s] = b.ToMesh("Dusman_Silah_" + s, out gunMat[s]); } u.gunF.sharedMesh = gunMesh[s]; u.gunR.sharedMaterials = gunMat[s]; }
        /// <summary>21 güvenlik görevlisi modelidir; ayrı polis modeli yapılana kadar polis de onu kullanır.</summary>
        private static int Variant(NHTaraf s) => s == NHTaraf.Cete ? Random.Range(32, 40) : s == NHTaraf.Polis ? 21 : s == NHTaraf.Sirket ? Random.Range(24, 32) : Random.Range(1, 17);
        private static int Pick(NHTaraf s, int lv) { float r = Random.value; if (s == NHTaraf.Polis) return lv == 1 ? 0 : r < .5f ? 1 : r < .75f || lv == 2 ? 2 : 3; if (s == NHTaraf.Sirket) return lv == 1 ? (r < .5f ? 1 : 4) : r < .7f ? 3 : 1; return lv == 1 ? (r < .7f ? 0 : r < .9f ? 1 : 2) : lv == 2 ? (r < .3f ? 0 : r < .65f ? 1 : r < .85f ? 2 : 4) : r < .35f ? 1 : r < .55f ? 2 : r < .85f ? 3 : 4; }

        private bool Place(Squad s, out Vector3 at)
        {
            for (int k = 0; k < 14; k++)
            {
                float a = Random.Range(0, 6.283f), r = s.radius * Mathf.Sqrt(Random.value) * (1 + k * .08f); Vector3 p = s.center + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); if (NHWorld.IsWater(p.x, p.z) && s.center.y < 1) continue; if (!Floor(p, 1.8f, 8f, out float y)) y = NHWorld.SurfaceY(p.x, p.z); p.y = y + .06f; if (Physics.CheckCapsule(p + Vector3.up * .5f, p + Vector3.up * 1.5f, .3f, Mask, QueryTriggerInteraction.Ignore)) continue;
                bool near = false; foreach (Unit u in units) if (u.on && (u.pos - p).sqrMagnitude < 1.4f) near = true; if (near) continue; at = p; return true;
            }
            at = s.center; return false;
        }
        private void Birth(Squad s)
        {
            s.pending--; if (!Place(s, out Vector3 p)) { Check(s); return; } Unit u = Get(Variant(s.side)); if (u == null) { Check(s); return; } int z = (int)NHLootSystem.Zorluk; s.alive++; u.sq = s; u.on = true; u.counted = false; u.pos = u.goal = u.last = p; u.cc.enabled = false; u.root.position = p; u.cc.enabled = true; u.yaw = Random.Range(0, 360f); u.root.rotation = Quaternion.Euler(0, u.yaw, 0); u.root.gameObject.SetActive(true);
            u.hp = u.hpMax = (70 + 25 * s.level) * zHp[z]; u.ar = (s.side == NHTaraf.Polis ? 25 : s.side == NHTaraf.Sirket ? 45 : 0) + (s.level - 1) * 25; u.wpn = Pick(s.side, s.level); u.mag = W[u.wpn].mag; u.gun.gameObject.SetActive(true); Arm(u); u.foe = null; u.los = u.hasCover = false; u.low = u.vy = u.flinch = u.tilt = u.showHp = u.seen = u.coverT = u.probe = u.still = 0; u.burst = 0; u.cool = Random.Range(.2f, .9f); u.side = Random.value < .5f ? -1 : 1; u.think = Random.Range(0, .2f); u.vel = u.knock = Vector3.zero; u.nobet = u.pos; u.icte = false; if (u.rig != null) u.rig.low = 0; Go(u, s.alerted ? St.FarkEt : St.Bekle); u.react = zReact[z] * Random.Range(.6f, 1.6f); u.inis = false; if (s.arac != null && s.inen < 4) { u.inis = true; u.cc.enabled = false; u.gun.gameObject.SetActive(false); StartCoroutine(NHCalma.InisNpc(u.root, u.rig, s.arac, s.inen++, () => u.on && u.inis, () => { if (!u.on) { if (u.rig != null) u.rig.ikW = 0; return; } u.inis = false; u.pos = u.goal = u.last = u.root.position; u.yaw = u.root.eulerAngles.y; u.cc.enabled = true; u.gun.gameObject.SetActive(true); })); }
        }
        private void Off(Unit u) { if (!u.on) return; u.on = false; u.foe = null; u.root.gameObject.SetActive(false); foreach (Unit x in units) if (x.foe == u) x.foe = null; if (!u.counted) { u.counted = true; u.sq.alive--; } }
        /// <summary>Nişan çizgisine açıca en yakın düşmanın göğsü (oyun kolu yardımı).</summary>
        public static bool NisanHedefi(Vector3 o, Vector3 d, float aci, float max, out Vector3 hedef)
        {
            hedef = o; bool var = false; if (me == null) return false; float en = Mathf.Cos(aci * Mathf.Deg2Rad); foreach (Unit u in me.units) { if (!u.on || !u.sq.hostile || u.sq.dost || u.st == St.Teslim || u.st == St.Kac) continue; Vector3 h = u.pos + Vector3.up * (1.25f - .5f * u.low), f = h - o; float m = f.magnitude; if (m > max || m < 1.5f) continue; float c = Vector3.Dot(f / m, d); if (c > en && Clear(o, h)) { en = c; hedef = h; var = true; } } return var;
        }
        private void Check(Squad s) { if (s.over || s.Active > 0) return; s.over = true; squads.Remove(s); if (s.hostile && s.side != NHTaraf.Polis && s.killed + s.fled + s.surrendered > 1) NHHis.SonDusman(player); if (s.hostile && s.side != NHTaraf.Polis && s.killed + s.fled + s.surrendered > 1) NHHaber.Olay("çatışma", player.WorldPos, (s.killed + s.fled + s.surrendered).ToString()); s.done?.Invoke(s); }
        private void Go(Unit u, St s) { u.st = s; u.t = 0; u.settle = 0; u.arrived = false; u.stuck = 0; u.steer = 0; }

        // ------------------------------------------------------------ VURULMA
        /// <summary>Işın ile dik duran kişi: gövde yarıçapı 30 cm, üstteki 26 cm kafa (17 cm). Patlama dışında herkes bununla vurulur.</summary>
        public static bool Ray(Vector3 foot, float tall, Vector3 o, Vector3 d, float min, float max, out float t, out bool head)
        {
            head = false; Vector3 c = foot - o; float dd = d.x * d.x + d.z * d.z; t = dd > 1e-5f ? (c.x * d.x + c.z * d.z) / dd : 0; if (t < min || t > max) return false; float x = c.x - d.x * t, z = c.z - d.z * t, q = x * x + z * z, y = o.y + d.y * t - foot.y; if (q > .09f || y < 0 || y > tall) return false; head = y > tall - .26f; return !head || q < .03f;
        }
        private void Noise(Vector3 p, float r) { foreach (Unit u in units) if (u.on && u.st == St.Bekle && u.sq.hostile && (u.pos - p).sqrMagnitude < r * r) Alert(u.sq, p); }
        private void Hurt(Unit u, float dmg, Vector3 dir, float push, bool byPlayer)
        {
            if (!u.on || dmg <= 0 || u.icte || byPlayer && u.sq.dost) return; if (byPlayer) { if (u.sq.side == NHTaraf.Polis) NHPolis.Suc(u.pos, 14, "Polise saldırı"); u.sq.hostile = true; } u.hp -= Absorb(ref u.ar, dmg); u.showHp = 3; u.flinch = Mathf.Max(u.flinch, dmg > 35 ? .7f : .3f); u.tilt = Mathf.Min(1, u.tilt + dmg * .02f); u.settle = 0; u.knock += new Vector3(dir.x, 0, dir.z) * Mathf.Min(3.5f, push * .35f); if (u.hp <= 0) { Die(u, new Vector3(dir.x, .25f, dir.z) * Mathf.Max(2.5f, push)); return; }
            if (byPlayer && u.foe != null) { u.foe = null; u.los = false; } if (u.st == St.Bekle) { Alert(u.sq, u.pos - dir * 10); u.react *= .5f; return; } if (u.st == St.Teslim || u.st == St.Kac) return;
            if (u.hp / u.hpMax < .32f) { int lost = u.sq.killed + u.sq.fled + u.sq.surrendered; bool last = u.sq.Active <= 1 && lost > 0; float scared = u.sq.side == NHTaraf.Polis ? .25f : u.sq.side == NHTaraf.Sirket ? .4f : .75f; if (Random.value < scared * (last ? 1 : lost > 0 ? .6f : .3f)) { float near = (player.WorldPos - u.pos).magnitude; if (byPlayer && (near < 11 || last && near < 25)) Yield(u); else Go(u, St.Kac); return; } }
            if (u.st == St.Ates && u.hasCover && Random.value < .6f) Go(u, St.Siper);
        }
        private void Yield(Unit u) { Go(u, St.Teslim); u.gun.gameObject.SetActive(false); u.hasCover = false; Reward(u, u.pos + u.root.forward * .8f); if (!u.counted) { u.counted = true; u.sq.alive--; u.sq.surrendered++; } Check(u.sq); }
        private void Die(Unit u, Vector3 push)
        {
            bool had = u.st == St.Teslim; Vector3 p = u.pos; Squad s = u.sq; if (!u.counted) { u.counted = true; s.alive--; s.killed++; } Off(u); NHYara.Vur(u.variant, p, u.yaw, push, transform, false, push.magnitude); if (s.dost) { NHHud.Toast("Ekipten biri düştü."); Check(s); return; } if (!had) Reward(u, p); if (u.foe == null && (p - player.WorldPos).sqrMagnitude < 90 * 90) NHGelisim.Kazan(NHDal.Kavga, 8 + 3 * s.level); Check(s);
        }
        /// <summary>Yenilenin bıraktıkları: çoğu zaman para, bazen silahı, bazen tarafına uygun bir eşya.</summary>
        private static void Reward(Unit u, Vector3 p)
        {
            NHLootSource src = u.sq.side == NHTaraf.Polis ? NHLootSource.Polis : u.sq.side == NHTaraf.Sirket ? NHLootSource.Sirket : NHLootSource.Cete; if (NHLootSystem.Rng.Chance(.6f)) NHLootWorld.Put(NHLoot.Cash((int)(NHLootSystem.Rng.Range(120, 900) * u.sq.level * (u.sq.side == NHTaraf.Sirket ? 2 : 1))), p + NHLootWorld.Around(.7f));
            if (!NHLootSystem.Rng.Chance(.22f)) { NHLootWorld.Scatter(src, p, 1, .9f); return; } int t = NHLoot.RollTier(ref NHLootSystem.Rng, NHLootSystem.Luck, NHLootSystem.Zorluk); NHLootDef d = null; foreach (NHLootDef q in NHLoot.Defs) if (q.cat == NHLootCat.Silah && q.slot == W[u.wpn].item && q.lo <= t) d = q; NHLootWorld.Put(d != null ? NHLoot.Make(ref NHLootSystem.Rng, d, t) : NHLoot.Make(ref NHLootSystem.Rng, NHLootCat.Silah, t), p + NHLootWorld.Around(.9f));
        }

        // ------------------------------------------------------------ ANA DÖNGÜ
        internal void Tick(float dt)
        {
            Fx(dt); Vitals(dt); panicT -= dt; coverUsed = false; for (int i = 0; i < squads.Count; i++) if (squads[i].pending > 0) { Birth(squads[i]); break; } shooters = 0; foreach (Unit u in units) if (u.on && u.foe == null && u.st == St.Ates) shooters++;
            EkipTick(dt); for (int i = 0; i < units.Count; i++) if (units[i].on) Step(units[i], dt);
        }
        private Vector3 Chest(Unit u) => u.foe != null ? u.foe.pos + Vector3.up * (1.15f - .45f * u.foe.low) : PlayerChest;
        private Vector3 Foot(Unit u) => u.foe != null ? u.foe.pos : player.WorldPos;
        private bool HasTarget(Unit u) => u.foe != null ? u.foe.on && u.foe.st != St.Teslim : u.sq.hostile && downT <= 0;
        private void Choose(Unit u)
        {
            Unit best = null; float bd = u.sq.hostile && downT <= 0 ? (player.WorldPos - u.pos).sqrMagnitude * .8f : 1e12f; Squad r = u.sq.rival; if (r != null && !r.over) foreach (Unit x in units) { if (!x.on || x.sq != r || x.st == St.Teslim || x.st == St.Kac) continue; float d = (x.pos - u.pos).sqrMagnitude * (x == u.foe ? .7f : 1); if (d < bd) { bd = d; best = x; } } if (best != u.foe) { u.foe = best; u.los = false; u.settle = 0; }
        }
        private static bool Clear(Vector3 a, Vector3 b) { Vector3 d = b - a; float l = d.magnitude; return l < .05f || !Physics.Raycast(a, d / l, l, Mask, QueryTriggerInteraction.Ignore); }
        private static bool Floor(Vector3 p, float up, float len, out float y) { bool h = Physics.Raycast(p + Vector3.up * up, Vector3.down, out RaycastHit r, len, Mask, QueryTriggerInteraction.Ignore); y = h ? r.point.y : 0; return h; }
        private static void Face(Unit u, Vector3 p, float turn) { Vector3 d = p - u.pos; if (d.x * d.x + d.z * d.z > .01f) u.yaw = Mathf.MoveTowardsAngle(u.yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, turn); }

        private void Think(Unit u)
        {
            u.think = .2f; Choose(u); if (!HasTarget(u)) { u.los = false; return; } Vector3 eye = u.pos + Vector3.up * (1.6f - .55f * u.low), c = Chest(u), to = c - eye; float dist = to.magnitude, range = u.st != St.Bekle ? 95 : player.Crouched && u.foe == null ? 13 : 28; u.los = dist < range && Clear(eye, c);
            if (u.st != St.Bekle || !u.los) return; to.y = 0; if (dist < 3 || u.sq.alerted || Vector3.Angle(u.root.forward, to) < 62) Alert(u.sq, c);
        }
        private void Step(Unit u, float dt)
        {
            if (u.inis) { u.pos = u.root.position; return; } if (u.icte && u.sq.dost) return; Vector3 pp = player.WorldPos; float pd = (u.pos - pp).magnitude; if (pd > 170) { Squad s = u.sq; if (!u.counted) s.fled++; Off(u); Check(s); return; }
            NHVehicle car = player.Vehicle; if (car != null && car.Speed > 7 && pd < 5) { Vector3 q = u.pos - car.transform.position; if (Mathf.Abs(q.y) < 2 && Mathf.Abs(Vector3.Dot(q, car.transform.right)) < 1.2f && Mathf.Abs(Vector3.Dot(q, car.transform.forward)) < 2.7f) { u.sq.hostile = true; Alert(u.sq, car.transform.position); NHAudio.Play(NHAudio.Sfx.Door, .8f, .7f); Die(u, car.vel * .55f + Vector3.up * 2.2f); return; } }
            u.t += dt; u.cool -= dt; u.coverT -= dt; u.showHp -= dt; u.flinch -= dt; u.tilt = Mathf.MoveTowards(u.tilt, 0, dt * 3); if ((u.think -= dt) <= 0) Think(u); float dist = (Foot(u) - u.pos).magnitude; u.seen = u.los ? 0 : u.seen + dt; if (u.st >= St.FarkEt && u.st < St.Kac && !HasTarget(u)) { u.hasCover = false; u.burst = 0; Go(u, St.Bekle); }
            float speed = 0, wantLow = 0; bool aim = false; int z = (int)NHLootSystem.Zorluk; bool canShoot = u.foe != null || shooters < zGuns[z];
            switch (u.st)
            {
                case St.Bekle: if (u.sq.dost) speed = EkipDur(u, ref wantLow); break;
                case St.FarkEt: Face(u, Foot(u), 420 * dt); aim = u.t > u.react * .5f; if (u.t >= u.react) { FindCover(u); Go(u, u.hasCover ? St.Siper : St.Ates); } break;
                case St.Siper:
                    if (!u.hasCover) { Go(u, St.Ates); break; } if (!u.arrived && u.t < 5) { u.goal = u.cover; speed = 4.8f; break; } wantLow = 1; Face(u, Foot(u), 300 * dt); if (u.mag <= 0) { Go(u, St.Doldur); break; } if (u.flinch > 0) break;
                    if (u.seen > (u.sq == ekip ? 2.5f : 5) && u.cool < (u.sq == ekip ? -.8f : -2) && Flankers(u.sq) < (u.sq == ekip ? 2 : 1)) { Flank(u, dist); break; } if (u.cool <= 0 && canShoot) { Go(u, St.Ates); if (u.foe == null) shooters++; } else if (u.los && dist < 7 && u.coverT <= 0 && !coverUsed) { u.hasCover = false; FindCover(u); Go(u, u.hasCover ? St.Siper : St.Ates); } break;
                case St.Ates:
                    aim = true; Face(u, Foot(u), 380 * dt); if (u.mag <= 0) { u.burst = 0; Go(u, St.Doldur); break; }
                    if (u.hasCover) { if (!u.arrived && u.t < 2.5f) { u.goal = u.peek; speed = 2.6f; } } else if (u.coverT <= 0 && u.burst == 0) { FindCover(u); if (u.hasCover) { Go(u, St.Siper); break; } }
                    if (!u.hasCover && u.los) { if (u.arrived || u.t > 2.2f) { u.t = 0; u.arrived = false; u.side = -u.side; Vector3 r = Vector3.Cross(Vector3.up, Foot(u) - u.pos).normalized * (u.side * Random.Range(1.5f, 3.5f)), f = (Foot(u) - u.pos).normalized * (dist > 24 ? 4 : dist < 7 ? -3 : 0); u.goal = u.pos + r + f; } speed = u.burst > 0 ? .9f : 2.2f; }
                    if (!u.los) { u.settle = 0; if (u.seen > 2.2f) { u.burst = 0; Flank(u, dist); } break; } if (u.flinch > 0) break; u.settle += dt; if (u.settle < .28f || u.cool > 0) break; if (u.burst <= 0) { if (u.foe == null && shooters > zGuns[z]) { u.cool = .5f; shooters--; if (u.hasCover) Go(u, St.Siper); break; } u.burst = Random.Range(W[u.wpn].min, W[u.wpn].max + 1); }
                    Shoot(u, dist, z); if (--u.burst <= 0) { u.burst = 0; u.cool = Random.Range(.9f, 1.9f) * (z == 0 ? 1.4f : z == 3 ? .7f : 1); if (u.hasCover && Random.value < .75f) Go(u, St.Siper); } else u.cool = W[u.wpn].gap; break;
                case St.Doldur: if (u.hasCover && !u.arrived && u.t < 1.5f) { u.goal = u.cover; speed = 3.6f; } wantLow = u.hasCover || dist > 8 ? 1 : .4f; if (u.t < W[u.wpn].reload) break; u.mag = W[u.wpn].mag; NHAudio.Play(NHAudio.Sfx.Door, .22f * Near01(pd), 1.7f); Go(u, u.hasCover ? St.Siper : St.Ates); break;
                case St.Kusat: speed = 5; if (u.los && u.t > .8f && dist < 26 || u.arrived || u.t > 9) { FindCover(u); Go(u, u.los || !u.hasCover ? St.Ates : St.Siper); u.seen = 0; u.cool = .2f; } break;
                case St.Kac: speed = 5.8f; if (u.arrived || u.t < dt * 1.5f || u.stuck > .6f) { Vector3 a = u.pos - Foot(u); a.y = 0; u.goal = u.pos + Quaternion.Euler(0, Random.Range(-50f, 50f), 0) * (a.sqrMagnitude > .1f ? a.normalized : Vector3.forward) * 22; u.arrived = false; u.stuck = 0; } if (u.t > 6 && pd > 38 && !InView(u.pos) || u.t > 25) { Squad s = u.sq; if (!u.counted) { u.counted = true; s.alive--; s.fled++; } Off(u); Check(s); return; } break;
                case St.Teslim: wantLow = .95f; Face(u, pp, 120 * dt); if (u.t > 30 && !InView(u.pos) || u.t > 90) { Off(u); return; } break;
            }
            if (!u.on) return; if (u.flinch > 0) speed *= .35f; u.low = Mathf.MoveTowards(u.low, wantLow, dt * 4.5f); Walk(u, speed, dt); Pose(u, aim || u.st == St.Doldur, dt, pd);
        }
        private static float Near01(float d) => Mathf.Clamp01(1.15f - d / 80);
        private bool InView(Vector3 p) { Vector3 v = cam.WorldToViewportPoint(p + Vector3.up); return v.z > 0 && v.z < 130 && v.x > -.05f && v.x < 1.05f && v.y > -.1f && v.y < 1.1f; }
        private int Flankers(Squad s) { int n = 0; foreach (Unit x in units) if (x.on && x.sq == s && x.st == St.Kusat) n++; return n; }
        private void Flank(Unit u, float dist)
        {
            Vector3 f = Foot(u), a = u.pos - f; a.y = 0; if (a.sqrMagnitude < 1) a = Vector3.forward; float r = Mathf.Clamp(dist * .75f, 7, 16); for (int k = 0; k < 4; k++) { Vector3 g = f + Quaternion.Euler(0, u.side * Random.Range(45f, 95f), 0) * a.normalized * r; u.goal = g; if (!NHWorld.IsWater(g.x, g.z) && !Physics.CheckSphere(g + Vector3.up * 1.2f, .4f, Mask, QueryTriggerInteraction.Ignore)) break; u.side = -u.side; } u.hasCover = false; u.coverT = 0; Go(u, St.Kusat);
        }

        // ------------------------------------------------------------ SİPER
        /// <summary>Çevredeki 28 noktayı dener: göğüs hizası hedeften gizli, düz yoldan gidilebilir ve yanından ya da üstünden ateş edilebilir olmalı. Karede en çok bir arama.</summary>
        private void FindCover(Unit u)
        {
            if (coverUsed || u.coverT > 0) return; coverUsed = true; u.coverT = 2.5f; Vector3 eye = Chest(u) + Vector3.up * .3f, tf = Foot(u); float best = 1e9f, a0 = Random.Range(0, 360f);
            for (int k = 0; k < 28; k++)
            {
                float r = k < 14 ? 4.5f : 9; Vector3 p = u.pos + Quaternion.Euler(0, a0 + k * 25.7f, 0) * Vector3.forward * r; float td = Vector3.Distance(p, tf), score = r + Mathf.Abs(td - 15) * .35f; if (score >= best || td < 6 || NHWorld.IsWater(p.x, p.z)) continue; if (!Floor(p, 1.6f, 4f, out float y)) continue; p.y = y; if (Clear(p + Vector3.up * .75f, eye) || !Clear(u.pos + Vector3.up * .8f, p + Vector3.up * .8f)) continue;
                bool used = false; foreach (Unit x in units) if (x != u && x.on && x.hasCover && (x.cover - p).sqrMagnitude < 2) used = true; if (used || Physics.CheckSphere(p + Vector3.up * .9f, .3f, Mask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 s = Vector3.Cross(Vector3.up, tf - p).normalized, pk = p; bool ok = Clear(p + Vector3.up * 1.55f, eye); for (int q = 0; q < 4 && !ok; q++) { Vector3 e = p + s * ((q % 2 == 0 ? 1 : -1) * (q < 2 ? 1.1f : 2f)); if (Clear(p + Vector3.up * 1.2f, e + Vector3.up * 1.2f) && Clear(e + Vector3.up * 1.5f, eye)) { pk = e; ok = true; } } if (!ok) continue; best = score; u.cover = p; u.peek = pk; u.hasCover = true;
            }
        }

        // ------------------------------------------------------------ ATEŞ
        private static float Bell() => (Random.value + Random.value + Random.value) * 2 - 3;   // -3..3, standart sapma 1
        /// <summary>Nişan sapması (derece): silah x zorluk x uzaklık x hedefin yana hızı x kendi hareketi x hedefin eğilmesi x yeni nişan (settled saniye).</summary>
        public static float AimError(float weapon, NHZorluk z, float dist, float targetSpeed, float ownSpeed, bool targetLow, float settled) => weapon * zErr[(int)z] * (1 + dist / 28) * (1 + Mathf.Min(targetSpeed, 14) * .13f) * (1 + Mathf.Min(ownSpeed, 5) * .16f) * (targetLow ? 1.25f : 1) * Mathf.Lerp(1.7f, 1, settled / 1.4f);
        private void Shoot(Unit u, float dist, int z)
        { if (NHSiberKisi.SilahTutuk(u.h) || NHSiberKisi.Kor(u.h)) return;
            Wpn w = W[u.wpn]; u.mag--; Vector3 fwd = u.root.forward, o = u.pos + Vector3.up * (1.45f - .5f * u.low) + fwd * .35f, c = Chest(u), to = c - o; float l = to.magnitude; if (l < .1f) return; to /= l; Vector3 r = Vector3.Cross(Vector3.up, to).normalized, up = Vector3.Cross(to, r), muzzle = u.gun.position + fwd * .4f, tv = u.foe != null ? u.foe.vel : pVel; tv -= to * Vector3.Dot(tv, to); bool tl = u.foe != null ? u.foe.low > .5f : player.Crouched;
            float e = AimError(w.err, (NHZorluk)z, dist, tv.magnitude, u.vel.magnitude, tl, u.settle) * Mathf.Deg2Rad; Unit foe = u.foe; if (foe != null) e *= u.sq == ekip ? .45f : .8f;
            for (int k = 0; k < w.pellets; k++)
            {
                Vector3 d = (to + r * (Bell() * e) + up * (Bell() * e * .8f)).normalized; float max = w.range; if (Physics.Raycast(o, d, out RaycastHit h, max, Mask, QueryTriggerInteraction.Ignore)) max = h.distance; float dmg = w.dmg * Mathf.Lerp(1.1f, .6f, dist / w.range);
                if (foe != null) { if (foe.on && Ray(foe.pos, 1.78f - .6f * foe.low, o, d, .2f, max, out float t, out bool hd)) { max = t; Hurt(foe, dmg * (EkipVar && foe.sq != ekip && foe.sq.rival == ekip ? 2.3f : 1.4f) * (hd ? 1.8f : 1), d, 2.5f, false); } } else if (Ray(player.WorldPos, player.Crouched ? 1.15f : 1.78f, o, d, .2f, max, out float t2, out bool _)) { max = t2; HurtPlayer(dmg * zDmg[z], o); }
                Trace(muzzle, o + d * max, u.sq.side);
            }
            Flash(muzzle, .14f); NHAudio.Play(NHAudio.Sfx.Shot, .5f * Near01((u.pos - player.WorldPos).magnitude), w.pitch * Random.Range(.94f, 1.06f)); if (panicT <= 0) { panicT = 1; Panic?.Invoke(u.pos); }
        }

        // ------------------------------------------------------------ YÜRÜME
        private void Walk(Unit u, float speed, float dt)
        {
            Vector3 d = u.goal - u.pos; d.y = 0; float l = d.magnitude; Vector3 want = Vector3.zero; if (speed > 0 && !u.arrived) { if (l < .4f) u.arrived = true; else { d /= l; if ((u.probe -= dt) <= 0) { u.probe = .16f; Steer(u, d, Mathf.Min(1.5f, l)); } want = Quaternion.Euler(0, u.steer, 0) * d * Mathf.Min(speed, l * 5); } }
            if (want.sqrMagnitude > .01f) { Vector3 n = u.pos + want.normalized * .7f; if (NHWorld.IsWater(n.x, n.z) && n.y < 2.5f) { want = Vector3.zero; u.arrived = true; } } u.knock = Vector3.MoveTowards(u.knock, Vector3.zero, dt * 9); Vector3 h = Vector3.MoveTowards(u.vel, want, dt * 20); u.vel = h;
            bool ground = u.cc.isGrounded, rest = want == Vector3.zero && h.sqrMagnitude < .001f && u.knock.sqrMagnitude < .001f && ground; u.vy = ground ? -2 : u.vy - 18 * dt; u.still = rest ? u.still + dt : 0;
            if (u.still < .3f) { u.cc.Move((h + u.knock + Vector3.up * u.vy) * dt); u.pos = u.root.position; if (u.pos.y < NHWorld.HeightAt(u.pos.x, u.pos.z) - 2.4f) { u.cc.enabled = false; u.pos.y = Mathf.Max(NHWorld.SurfaceY(u.pos.x, u.pos.z), 0) + .2f; u.root.position = u.pos; u.cc.enabled = true; u.vy = 0; } }
            if (want.sqrMagnitude > 1) { Vector3 m = u.pos - u.last; m.y = 0; u.stuck = m.magnitude < want.magnitude * dt * .25f ? u.stuck + dt : 0; if (u.stuck > .9f) { u.side = -u.side; if (u.st != St.Kac) { u.arrived = true; u.stuck = 0; if (u.st == St.Siper) u.hasCover = false; } } } u.last = u.pos; if (speed > 3 && h.sqrMagnitude > 1) u.yaw = Mathf.MoveTowardsAngle(u.yaw, Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg, 600 * dt); u.root.rotation = Quaternion.Euler(0, u.yaw, 0);
        }
        private static readonly float[] turns = { 0, 35, -35, 70, -70, 105, -105 };
        private static void Steer(Unit u, Vector3 d, float len) { Vector3 o = u.pos + Vector3.up * .95f; for (int k = 0; k < turns.Length; k++) { float a = turns[k] * u.side; if (Physics.SphereCast(o, .27f, Quaternion.Euler(0, a, 0) * d, out _, len, Mask, QueryTriggerInteraction.Ignore)) continue; u.steer = a; if (a != 0) u.probe = .3f; return; } u.steer = 150 * u.side; u.probe = .5f; }

        /// <summary>Nişan ve eller yukarı: NHRig kolu armR yönüne götürür; NPC'de bu yalnız LookAt sürerken çalışır.</summary>
        private void Pose(Unit u, bool aim, float dt, float pd)
        {
            if (pd > 95) return; bool up = u.st == St.Teslim; u.h.transform.localRotation = Quaternion.Euler(-11 * u.tilt, 0, 6 * u.tilt * u.side); u.h.Animate(u.vel.magnitude, true, dt); if (u.rig != null) { u.rig.low = u.low; u.rig.aim = aim || up; if (aim || up) u.rig.LookAt(up ? player.WorldPos + Vector3.up * 1.6f : Chest(u) + Vector3.up * .3f); }
            if (up) { u.h.armR.localRotation = Quaternion.Euler(180, 0, 0); if (u.rig == null) u.h.armL.localRotation = Quaternion.Euler(180, 0, 0); } else if (aim) { Vector3 to = Chest(u) - (u.pos + Vector3.up * 1.4f); float pitch = u.st == St.Doldur ? 38 : -Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg; u.h.armR.localRotation = Quaternion.Euler(-90 + Mathf.Clamp(pitch, -60, 60), 0, 0); } else if (u.rig != null) u.h.armR.localRotation = Quaternion.identity;
        }

        // ------------------------------------------------------------ İZ VE ALEV (havuz)
        private readonly Mesh[] fxMesh = new Mesh[3]; private readonly Transform[] tr = new Transform[28], fl = new Transform[12]; private readonly MeshFilter[] trF = new MeshFilter[28]; private readonly float[] trT = new float[28], flT = new float[12]; private int trN, flN;
        private void BuildFx()
        {
            Material mat = null; for (int k = 0; k < 3; k++) { NHMeshBuilder b = new NHMeshBuilder(); if (k < 2) b.Beam(NHMat.Neon, Vector3.zero, Vector3.forward, .02f, k == 0 ? NHCol.Orange : NHCol.Blue); else b.Ellipsoid(NHMat.Neon, Vector3.zero, Vector3.one, 8, 6, NHCol.Amber); fxMesh[k] = b.ToMesh("Catisma_Fx_" + k, out Material[] ms); mat = ms[0]; }
            Transform Make(string n, Mesh m, out MeshFilter f) { GameObject g = new GameObject(n) { layer = 2 }; g.transform.SetParent(transform, false); f = g.AddComponent<MeshFilter>(); f.sharedMesh = m; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.SetActive(false); return g.transform; } for (int i = 0; i < tr.Length; i++) tr[i] = Make("Iz", fxMesh[0], out trF[i]); for (int i = 0; i < fl.Length; i++) fl[i] = Make("Alev", fxMesh[2], out _);
        }
        private void Trace(Vector3 a, Vector3 b, NHTaraf s) { Vector3 d = b - a; float l = d.magnitude; if (l < .2f) return; int i = trN = (trN + 1) % tr.Length; trF[i].sharedMesh = fxMesh[s == NHTaraf.Polis || s == NHTaraf.Sirket ? 1 : 0]; tr[i].SetPositionAndRotation(a, Quaternion.LookRotation(d)); tr[i].localScale = new Vector3(1, 1, l); trT[i] = .05f; tr[i].gameObject.SetActive(true); }
        private void Flash(Vector3 p, float r) { int i = flN = (flN + 1) % fl.Length; fl[i].position = p; fl[i].localScale = Vector3.one * r; flT[i] = .045f; fl[i].gameObject.SetActive(true); }
        private void Fx(float dt) { for (int i = 0; i < tr.Length; i++) if (trT[i] > 0 && (trT[i] -= dt) <= 0) tr[i].gameObject.SetActive(false); for (int i = 0; i < fl.Length; i++) if (flT[i] > 0 && (flT[i] -= dt) <= 0) fl[i].gameObject.SetActive(false); }

        // ------------------------------------------------------------ GÖSTERGELER
        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || hud == null || !hud.done || hud.hidden || hud.MapOpen || NHLootSystem.Open || player == null) return; hud.Styles(); float k = Screen.height / 1080f; Matrix4x4 m = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float w = Screen.width / k;
            if (hurt > 0) hud.Box(new Rect(0, 0, w, 1080), new Color(.75f, .02f, .06f, hurt * .2f)); if (downT > 0) hud.Box(new Rect(0, 0, w, 1080), new Color(0, 0, 0, Mathf.Clamp01(1.4f - downT))); if (hurt > .05f && downT <= 0) { float a = (hitAng - player.Yaw) * Mathf.Deg2Rad; for (int i = -2; i <= 2; i++) { float q = a + i * .07f; hud.Box(new Rect(w * .5f + Mathf.Sin(q) * 130 - 5, 540 - Mathf.Cos(q) * 130 - 5, 10, 10), new Color(1, .15f, .2f, hurt)); } }
            foreach (Unit u in units)
            {
                if (!u.on || u.st != St.FarkEt && u.showHp <= 0) continue; Vector3 s = cam.WorldToScreenPoint(u.pos + Vector3.up * (2.1f - .6f * u.low)); if (s.z < .5f || s.z > 60) continue; float x = s.x / k, y = 1080 - s.y / k; if (u.st == St.FarkEt) hud.Text(new Rect(x - 30, y - 40, 60, 40), "!", hud.Center, new Color(1, .3f, .25f)); if (u.showHp <= 0) continue; float al = Mathf.Clamp01(u.showHp); hud.Box(new Rect(x - 32, y, 64, 6), new Color(0, 0, 0, .6f * al)); hud.Box(new Rect(x - 31, y + 1, 62 * Mathf.Clamp01(u.hp / u.hpMax), 4), new Color(1, .2f, .3f, al)); if (u.ar > 0) hud.Box(new Rect(x - 31, y - 3, 62 * Mathf.Clamp01(u.ar / 100), 2), new Color(.3f, .8f, 1, al));
            }
            float max = ArMax, cm = CanMax; if ((hp < cm - .5f || max > 0 || calm < 12) && (player.social == null || !player.social.Open))
            {
                int h = Mathf.CeilToInt(hp), a = Mathf.RoundToInt(ar); if (h != hpShown) { hpShown = h; hpText = h.ToString(); } if (a != arShown) { arShown = a; arText = a.ToString(); } Rect r = new Rect(28, 984, 300, max > 0 ? 62 : 36); hud.Box(r, NHHud.Bg); hud.Box(new Rect(r.x, r.y, 4, r.height), NHHud.Mg); hud.Box(new Rect(r.x + 16, r.y + 12, 210, 12), new Color(1, 1, 1, .12f)); hud.Box(new Rect(r.x + 16, r.y + 12, 210 * Mathf.Min(1, (hp + food) / cm), 12), new Color(1, .5f, .6f, .4f)); hud.Box(new Rect(r.x + 16, r.y + 12, 210 * Mathf.Clamp01(hp / cm), 12), hp < cm * .3f ? new Color(1, .15f, .2f) : new Color(1, .3f, .45f)); hud.Text(new Rect(r.x + 236, r.y + 4, 60, 28), hpText, hud.Mid, Color.white);
                if (max > 0) { hud.Box(new Rect(r.x + 16, r.y + 40, 210, 8), new Color(1, 1, 1, .12f)); hud.Box(new Rect(r.x + 16, r.y + 40, 210 * Mathf.Clamp01(ar / max), 8), NHHud.Cy); hud.Text(new Rect(r.x + 236, r.y + 30, 60, 28), arText, hud.Small, NHHud.Cy); }
            }
            GUI.matrix = m;
        }
    }
}
