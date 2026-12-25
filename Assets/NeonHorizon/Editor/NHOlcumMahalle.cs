using System.Collections;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Mahalleli: yerleşim, işe yürüyüş, konuşma ve hatırlama; sanayide lifte alma; dükkân kapılarının önü.</summary>
        public static IEnumerator Mahalle(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); NHShop sh = Al<NHShop>(g, "shop"); at.autoWeather = false; at.raining = false; at.hour = 11; typeof(NHSave).GetField("kilit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, true); Yaz("kişi " + NHMahalleli.Say + ": " + NHMahalleli.Kontrol());
            foreach (int n in new[] { 0, 11 }) { at.hour = 11; Vector3 y = NHMahalleli.YerOf(n, 0); yield return Git2(g, y + new Vector3(22, .5f, 0)); yield return new WaitForSecondsRealtime(2.5f); Yaz(NHMahalleli.Hal(n)); yield return Foto2("mh_" + n, y + (pl.WorldPos - y).normalized * 4 + Vector3.up * 1.7f, y + Vector3.up, 50); at.hour = 17.9f; yield return new WaitForSecondsRealtime(7); Yaz("akşam " + NHMahalleli.Hal(n)); }
            NHMahalleli.TestKonus(0); yield return new WaitForSecondsRealtime(1.2f); ScreenCapture.CaptureScreenshot("Library/NHAuto/mh_konus.png"); yield return new WaitForSecondsRealtime(.4f); NHSocial.TestSec(0); yield return new WaitForSecondsRealtime(.6f); for (int i = 0; i < 4 && NHSocial.SozAcik; i++) { NHSocial.TestSec(0); yield return new WaitForSecondsRealtime(.4f); } Yaz("konuşma " + NHMahalleli.Hal(0));
            // Sanayi lifti
            Matrix4x4 M; { NHWorld.Reserve sr = NHWorld.GetReserve("SANAYI_0"); yield return Git2(g, new Vector3(sr.c.x, NHWorld.HeightAt(sr.c.x, sr.c.y) + 1, sr.c.y)); yield return new WaitForSecondsRealtime(3); bool var = NHSanayi.BosLift(pl.WorldPos, out M); Yaz("boş lift " + var); if (var) { pl.Warp(M.MultiplyPoint3x4(new Vector3(2, .3f, -5)), 0); yield return new WaitForSecondsRealtime(2); NHVehicle v = null; foreach (NHVehicle q in NHVehicle.All) if (q != null && q.kind == NHVehicle.Kind.Car && !q.polis) { v = q; break; } if (v != null) { v.Park(M.MultiplyPoint3x4(new Vector3(-1.6f, .1f, -9)), 0); yield return new WaitForSecondsRealtime(1); Yaz("ipucu " + pl.Prompt); NHSanayi.Kullan(); yield return new WaitForSecondsRealtime(3.4f); ScreenCapture.CaptureScreenshot("Library/NHAuto/mh_lift.png"); yield return new WaitForSecondsRealtime(.5f); Yaz("lift açık " + sh.Open + " yükseklik " + (v.transform.position.y - M.MultiplyPoint3x4(Vector3.zero).y).ToString("0.00")); sh.Close(); yield return new WaitForSecondsRealtime(1); Yaz("indi " + (v.transform.position - M.MultiplyPoint3x4(new Vector3(-1.6f, 0, -9.5f))).magnitude.ToString("0.0") + " m, çalışır " + v.enabled); } } }
            Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
