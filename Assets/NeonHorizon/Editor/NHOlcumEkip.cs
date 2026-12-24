using System.Collections;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Ekip: çağır, takip, bekle, koru, saldır (karşısına çete). Taksi: metro direğinde ve yolda el etme.</summary>
        public static IEnumerator Ekip(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); NHTraffic tr = Al<NHTraffic>(g, "traffic"); at.autoWeather = false; at.raining = false; at.hour = 14; typeof(NHSave).GetField("kilit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, true); NHMetro.Ist s = NHMetro.Hepsi[0]; Quaternion r = Quaternion.Euler(0, s.yaw, 0); Vector3 p = new Vector3(s.p.x, NHWorld.HeightAt(s.p.x, s.p.y), s.p.y);
            yield return Git2(g, p + r * new Vector3(0, .5f, -9)); pl.Warp(p + r * new Vector3(-NHMetro.HZ - 1.5f, .5f, -NHMetro.HX - 1.3f), 0); yield return new WaitForSecondsRealtime(2); Yaz("durak ipucu " + pl.Prompt); yield return Foto2("ek_durak", p + r * new Vector3(-NHMetro.HZ - 4, 1.8f, -NHMetro.HX - 4), p + r * new Vector3(-NHMetro.HZ - 1, 1.4f, -NHMetro.HX), 58);
            // Yolda el etme: yakındaki boş taksiye git
            NHTraffic.Car t = null; for (int k = 0; k < 40 && t == null; k++) { foreach (NHTraffic.Car c in tr.pool) if (c.active && !c.bike && c.type == NHModels.Taxi) { t = c; break; } if (t == null) yield return new WaitForSecondsRealtime(.5f); }
            int tk = 0; foreach (NHTraffic.Car c in tr.pool) if (c.active && c.type == NHModels.Taxi) tk++; Yaz("sarı taksi " + tk + " / etkin " + tr.pool.FindAll(c => c.active).Count);
            if (t != null) { Vector3 q = t.t.position + t.t.right * 7; string y = null; bool ok = false; pl.Warp(new Vector3(q.x, NHWorld.SurfaceY(q.x, q.z) + .3f, q.z), 0); for (int k = 0; k < 120 && !ok; k++) { yield return new WaitForSecondsRealtime(.2f); ok = NHTaksi.ElEt(pl.WorldPos, out y); } Yaz("el etme " + ok + " " + y); }
            // Ekip
            yield return Git2(g, p + r * new Vector3(0, .5f, -9)); yield return new WaitForSecondsRealtime(1); Yaz("ekip " + NHLootFight.EkipCagir(3)); yield return new WaitForSecondsRealtime(3); Yaz("kişi " + NHLootFight.EkipSay + " emir " + NHLootFight.Emir); Vector3 f = pl.cam.transform.forward; f.y = 0; f.Normalize(); Vector3 o = pl.WorldPos; yield return Foto2("ek_takip", o + f * 5 + Vector3.up * 1.9f, o + Vector3.up - f * 2, 60); Yaz("takip uzaklık " + Uz(pl));
            NHLootFight.EmirVer(NHEmir.Bekle); Vector3 yer = o; pl.Warp(o + r * new Vector3(20, .3f, 0), 0); yield return new WaitForSecondsRealtime(3); Yaz("bekle uzaklık " + Uz(pl)); NHLootFight.EmirVer(NHEmir.Takip); yield return new WaitForSecondsRealtime(6); Yaz("yeniden takip uzaklık " + Uz(pl));
            NHLootFight.EmirVer(NHEmir.Koru); yield return new WaitForSecondsRealtime(3); Yaz("koru uzaklık " + Uz(pl)); o = pl.WorldPos; yield return Foto2("ek_koru", o + new Vector3(4, 2.4f, 4), o + Vector3.up, 60);
            NHLootFight.EmirVer(NHEmir.Saldir); NHLootFight.Squad d = NHLootFight.Spawn(YolUstu(o, 22), 3, NHTaraf.Cete, 1, true, true, 3); float t0 = Time.realtimeSinceStartup; int k0 = Time.frameCount; yield return new WaitForSecondsRealtime(5); Yaz("çatışma fps " + ((Time.frameCount - k0) / (Time.realtimeSinceStartup - t0)).ToString("0")); yield return Foto2("ek_saldir", pl.WorldPos + new Vector3(3, 2.6f, 3), pl.WorldPos + r * new Vector3(-12, 0, 0), 66);
            while (d != null && !d.over && Time.realtimeSinceStartup - t0 < 45) yield return new WaitForSecondsRealtime(.5f); Yaz("çete bitti " + (d == null || d.over) + " süre " + (Time.realtimeSinceStartup - t0).ToString("0") + " sn, vurulan " + d?.killed + " kaçan " + d?.fled + " teslim " + d?.surrendered + ", ekip " + NHLootFight.EkipSay);
            NHLootFight.EkipGonder(); yield return new WaitForSecondsRealtime(1); Yaz("gönderildi, ekip var " + NHLootFight.EkipVar); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
        private static Vector3 YolUstu(Vector3 o, float u) { NHWorld.Edge e = NHWorld.Nearest(o.x, o.z, 60, 0x3F, out _, out float s); if (e == null) return o + Vector3.right * u; Vector3 a = e.At(s + u, out _), b = e.At(s - u, out _); if ((b - o).sqrMagnitude > (a - o).sqrMagnitude) a = b; a.y = NHWorld.SurfaceY(a.x, a.z); return a; }
        private static string Uz(NHPlayer pl) { string s = ""; foreach (Vector3 q in NHLootFight.EkipYerleri()) s += (q - pl.WorldPos).magnitude.ToString("0.0") + " "; return s; }
    }
}
