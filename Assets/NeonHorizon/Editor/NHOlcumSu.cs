using System.Collections;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Su altı görüntüsü ve Buckstar'ın önündeki sokak.</summary>
        public static IEnumerator SuAlti(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); at.autoWeather = false; at.raining = false; at.hour = 13; typeof(NHSave).GetField("kilit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, true); Al<NHHud>(g, "hud").enabled = false;
            foreach (NHVenues.Venue v in NHVenues.All) if (v.name.StartsWith("Buck")) { Yaz("arsa " + v.c + " yarı " + v.half + " yön " + v.yaw); Vector3 y = new Vector3(-2640, 0, -1545); NHWorld.Edge e = NHWorld.Nearest(y.x, y.z, 40, 0x1F, out _, out float s); y = e.At(Mathf.Max(3, s - 24), out Vector3 d); yield return Git2(g, y + Vector3.up * .4f); yield return new WaitForSecondsRealtime(2); y.y = NHWorld.SurfaceY(y.x, y.z); yield return Foto2("su_buck1", y + Vector3.up * 1.8f, y + d * 22 + Vector3.up * 1.4f, 62); yield return Foto2("su_buck2", y + Vector3.up * 34 - d * 26, y + d * 26, 60); }
            Vector3 p = new Vector3(-4300, 0, -1500); for (int i = 0; i < 60 && !NHWorld.IsWater(p.x, p.z); i++) p.x -= 40; Yaz("deniz " + p + " " + NHWorld.IsWater(p.x, p.z)); yield return Git2(g, p + Vector3.up * .3f); yield return new WaitForSecondsRealtime(3); Yaz("yüzüyor " + pl.Swimming);
            Vector3 q = pl.WorldPos; Camera c = pl.cam; pl.enabled = false; c.transform.position = new Vector3(q.x, -1.7f, q.z - 3.5f); c.transform.LookAt(new Vector3(q.x, -.8f, q.z)); yield return new WaitForSecondsRealtime(3.5f); Yaz("altta " + NHSuAlti.Altta + " sis " + RenderSettings.fogDensity.ToString("0.000")); ScreenCapture.CaptureScreenshot("Library/NHAuto/su_alti.png"); Yaz("zemin " + NHWorld.SurfaceY(q.x, q.z).ToString("0.0") + " bg " + c.backgroundColor + " " + c.clearFlags + " sis " + RenderSettings.fog); foreach (Renderer rr in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) { Bounds bb = rr.bounds; if (rr.isVisible && bb.min.x < q.x + 20 && bb.max.x > q.x - 20 && bb.min.z < q.z + 60 && bb.max.z > q.z) Yaz("   " + rr.name + " " + rr.sharedMaterial?.name + " " + rr.sharedMaterial?.shader.name + " y " + bb.min.y.ToString("0.0") + ".." + bb.max.y.ToString("0.0") + " boy " + bb.size.x.ToString("0")); } yield return new WaitForSecondsRealtime(.5f); c.transform.position = new Vector3(q.x, 1.8f, q.z - 4); yield return new WaitForSecondsRealtime(1.2f); Yaz("üstte " + !NHSuAlti.Altta + " sis " + RenderSettings.fogDensity.ToString("0.000")); ScreenCapture.CaptureScreenshot("Library/NHAuto/su_ustu.png"); yield return new WaitForSecondsRealtime(.5f); pl.enabled = true; Al<NHHud>(g, "hud").enabled = true; NHMenu mn = Al<NHMenu>(g, "menu"); foreach (NHMenu.Page s in new[] { NHMenu.Page.Main, NHMenu.Page.Credits }) { typeof(NHMenu).GetMethod("Show", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).Invoke(mn, new object[] { s }); yield return new WaitForSecondsRealtime(1.5f); ScreenCapture.CaptureScreenshot("Library/NHAuto/su_menu_" + s + ".png"); yield return new WaitForSecondsRealtime(.5f); } Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
