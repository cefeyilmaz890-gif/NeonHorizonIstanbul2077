using System.Collections;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Arabanın giremediği yerde duran oyuncuya polis inip yaya geliyor mu.</summary>
        public static IEnumerator YayaPolis(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); Al<NHAtmosphere>(g, "atmo").hour = 12; typeof(NHSave).GetField("kilit", All | System.Reflection.BindingFlags.Static).SetValue(null, true); yield return new WaitForSecondsRealtime(2); Vector3 o = pl.WorldPos; int tur = 0;
            for (int i = 0; i < 6000 && tur < 2; i++)
            {
                float r = 40 + i * .25f, a = i * 2.4f; Vector3 q = o + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); if (NHWorld.IsWater(q.x, q.z)) continue; bool uzak = NHWorld.Nearest(q.x, q.z, 32, 0x3F, out _, out _) == null, var = NHWorld.Nearest(q.x, q.z, 52, 0x3F, out _, out _) != null; if (!uzak || !var) continue;
                yield return Git2(g, new Vector3(q.x, NHWorld.SurfaceY(q.x, q.z) + .3f, q.z)); yield return new WaitForSecondsRealtime(1.5f); Vector3 p = pl.WorldPos; if (p.y > NHWorld.SurfaceY(p.x, p.z) + 1.5f || Physics.CheckSphere(p + Vector3.up * 1.2f, .5f, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue; int acik = 0; for (int k = 0; k < 16; k++) if (!Physics.Raycast(p + Vector3.up * 1.5f, Quaternion.Euler(0, k * 22.5f, 0) * Vector3.forward, 34, ~(1 << 2), QueryTriggerInteraction.Ignore)) acik++; if (acik < 4) { i += 40; continue; }
                tur++; NHPolis.Ara(3, "test"); int inen = 0; float t0 = Time.realtimeSinceStartup, ilk = -1, sn = -1; Vector3 dur = p; Yaz("yer " + p + " açık yön " + acik);
                while (Time.realtimeSinceStartup - t0 < 40) { yield return new WaitForSecondsRealtime(1); NHLootFight.Heal(80, 40, false); if (NHPolis.Inen > inen) { inen = NHPolis.Inen; if (ilk < 0) ilk = Time.realtimeSinceStartup - t0; Yaz("   inen " + inen + ", " + (Time.realtimeSinceStartup - t0).ToString("0") + ". sn" + NHPolis.Durum()); } if (sn < 0 && NHLootFight.Fighting > 0) sn = Time.realtimeSinceStartup - t0; if (ilk > 0 && sn > 0 && Time.realtimeSinceStartup - t0 > ilk + 12) break; }
                Yaz("tur " + tur + ": ilk iniş " + ilk.ToString("0") + ". sn, çatışma " + sn.ToString("0") + ". sn, inen " + inen + NHPolis.Durum()); ScreenCapture.CaptureScreenshot("Library/NHAuto/yp_" + tur + ".png"); yield return null; yield return null; i += 1500;
            }
            Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
