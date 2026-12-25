using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    public enum NHEmir { Takip, Saldir, Koru, Bekle }

    /// <summary>Kiralık ekip: telefondan çağrılır, Y tuşuyla emir alır. Takip et: arkandan gelir, sana bulaşana karşılık verir. Saldır: 70 m içindeki düşmana gider. Koru: yanından ayrılmaz, yalnız sana yaklaşanı vurur. Bekle: olduğu yeri tutar.</summary>
    public partial class NHLootFight
    {
        private static Squad ekip; private static NHEmir emir; private float ekT, ekLaf; private static readonly string[] emirAd = { "Takip et", "Saldır", "Koru", "Bekle" };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void EkipSifir() { ekip = null; emir = NHEmir.Takip; }
        public static bool EkipVar => me != null && ekip != null && !ekip.over && ekip.Active > 0; public static int EkipSay => EkipVar ? ekip.Active : 0; public static NHEmir Emir => emir;
        public static bool EkipCagir(int n)
        {
            if (me == null || EkipVar) return false; Vector3 p = me.player.WorldPos, g = -me.cam.transform.forward; g.y = 0; Vector3 q = p + g.normalized * 9; if (NHWorld.IsWater(q.x, q.z)) q = p + Vector3.right * 2; q.y = p.y; ekip = Spawn(q, n, NHTaraf.Sirket, 2, false, false, 3); if (ekip == null) return false; ekip.dost = true; ekip.done = _ => NHHud.Toast("Ekipten ses gelmiyor."); emir = NHEmir.Takip; return true;
        }
        public static IEnumerable<Vector3> EkipYerleri() { if (me != null) foreach (Unit u in me.units) if (u.on && u.sq == ekip) yield return u.pos; }
        public static void EkipGonder() { if (!EkipVar) return; ekip.done = null; ekip.Retreat(); ekip = null; NHHud.Toast("Ekip dağıldı: 'Lazım olursan ararız.'"); }
        public static void EmirVer(NHEmir e)
        {
            if (!EkipVar) return; emir = e; if (e == NHEmir.Bekle || e == NHEmir.Takip) ekip.rival = null; int k = 0; foreach (Unit u in me.units) if (u.on && u.sq == ekip) { u.nobet = u.pos; u.sira = k++; if (e == NHEmir.Takip && u.foe != null) { u.foe = null; me.Go(u, St.Bekle); } u.arrived = false; }
            NHSes.Cal("relay_click", .3f, 1.4f); NHHud.Toast("Ekip: " + new[] { "Arkandayız.", "Gidiyoruz, eğil!", "Etrafını sardık.", "Burayı tutuyoruz." }[(int)e] + "   [Y] " + emirAd[((int)e + 1) % 4]);
        }
        /// <summary>Her karede: düşman seçimi, geride kalanı toplama, tuş.</summary>
        private void EkipTick(float dt)
        {
            if (ekip == null) return; if (!EkipVar) { ekip = null; return; } if (NHInput.Down(NHKey.Y) && !player.Frozen && !player.shop.Open) EmirVer((NHEmir)(((int)emir + 1) % 4)); if ((ekT -= dt) > 0) return; ekT = .35f; Vector3 p = player.WorldPos; bool arac = player.Vehicle != null || player.Ride != null; int k = 0;
            // En yakın düşman grup: emre göre menzil
            Squad en = null; float menzil = emir == NHEmir.Saldir ? 70 : emir == NHEmir.Koru ? 22 : emir == NHEmir.Takip ? 34 : 38, b = menzil * menzil; foreach (Unit x in units) { if (!x.on || !x.sq.hostile || x.sq.dost || x.st == St.Teslim || x.st == St.Kac) continue; if (emir != NHEmir.Saldir && x.st == St.Bekle) continue; float d = (x.pos - p).sqrMagnitude; if (d < b) { b = d; en = x.sq; } } if (ekip.rival != en) { ekip.rival = en; if (en != null) { if (en.rival == null || en.rival.over) en.rival = ekip; if (!en.alerted) Alert(en, p); foreach (Unit u in units) if (u.on && u.sq == ekip && u.st == St.Bekle) { Choose(u); if (u.foe != null) { Go(u, St.FarkEt); u.react = .25f; } } } }
            foreach (Unit u in units)
            {
                if (!u.on || u.sq != ekip) continue; u.sira = k++; bool gizle = arac && emir != NHEmir.Bekle; if (u.root.gameObject.activeSelf == gizle) { u.root.gameObject.SetActive(!gizle); if (!gizle) EkYer(u, p); } if (gizle) { u.pos = p; u.foe = null; if (u.st != St.Bekle) Go(u, St.Bekle); u.icte = true; continue; } u.icte = false; float ud = (u.pos - p).magnitude; u.uzak = ud > 8 && emir != NHEmir.Bekle && u.st == St.Bekle ? u.uzak + .35f : 0; if (emir != NHEmir.Bekle && (ud > 48 || u.uzak > 3.5f)) { u.uzak = 0; EkYer(u, p); } if (u.st == St.Bekle && u.hp < u.hpMax) u.hp = Mathf.Min(u.hpMax, u.hp + 3);
            }
        }
        private void EkYer(Unit u, Vector3 p) { Vector3 f = cam.transform.forward; f.y = 0; f.Normalize(); Vector3 r = new Vector3(f.z, 0, -f.x), q = p - f * (5 + u.sira) + r * (u.sira % 2 == 0 ? 1.4f : -1.4f); if (!Floor(q, 1.8f, 6, out float y)) y = NHWorld.SurfaceY(q.x, q.z); q.y = y + .05f; u.cc.enabled = false; u.root.position = u.pos = u.last = q; u.cc.enabled = true; u.vy = 0; u.still = 0; Go(u, St.Bekle); }
        /// <summary>Çatışma yokken duruş: takipte arkada, korumada çevrede, beklemede yerinde.</summary>
        private float EkipDur(Unit u, ref float low)
        {
            Vector3 p = player.WorldPos, h; float yaw = player.Yaw; if (emir == NHEmir.Bekle) { h = u.nobet; low = 1; } else if (emir == NHEmir.Koru) h = p + Quaternion.Euler(0, u.sira * 120 + 60, 0) * Vector3.forward * 2.6f; else h = p + Quaternion.Euler(0, yaw + (u.sira % 2 == 0 ? 152 : -152), 0) * Vector3.forward * (2.4f + u.sira * .9f);
            float l = new Vector2(h.x - u.pos.x, h.z - u.pos.z).magnitude; u.goal = h; if (l > 1.1f) u.arrived = false; if (l > 1.1f || !u.arrived && l > .4f) return l > 7 ? 7.2f : l > 2.5f ? 4.6f : 2.4f; Face(u, emir == NHEmir.Koru ? u.pos + (u.pos - p) : u.pos + Quaternion.Euler(0, yaw, 0) * Vector3.forward, 160 * Time.deltaTime); return 0;
        }
    }
}
