using System.Collections;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Altı küçük oyunu kendi kendine oynatır; resim, FPS ve sonuç yazar.</summary>
        public static IEnumerator Kucuk(NeonHorizonGame g)
        {
            NHShop sh = Al<NHShop>(g, "shop"); NHHud h = Al<NHHud>(g, "hud"); typeof(NHSave).GetField("kilit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, true); yield return new WaitForSecondsRealtime(1); string[] ad = { "bilardo", "langirt", "hokey", "dart", "penalti", "spor" };
            string sec = System.IO.File.Exists("Library/NHAuto/kucuk_liste.txt") ? System.IO.File.ReadAllText("Library/NHAuto/kucuk_liste.txt").Trim() : "012345"; for (int i = 0; i < 6; i++)
            {
                if (sec.IndexOf((char)(48 + i)) < 0) continue; NHKucuk.Oto = false; NHKucuk.Ac(sh, h, i); sh.Masa(); NHInput.Lock(true); yield return new WaitForSecondsRealtime(1.6f); if (i == 3) { Transform ko = GameObject.Find("Kucuk_Oyun").transform; foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.enabled && (l.type == LightType.Directional || (l.transform.position - ko.position).magnitude < l.range + 5)) Yaz("  ışık " + l.name + " " + l.type + " " + (l.transform.position - ko.position) + " g " + l.intensity + " r " + l.range); foreach (MeshRenderer r in ko.GetComponentsInChildren<MeshRenderer>()) Yaz("  çizim " + r.name + " " + r.sharedMaterials.Length + " " + r.bounds.center.z + " " + r.bounds.size); } ScreenCapture.CaptureScreenshot("Library/NHAuto/kc_" + ad[i] + "0.png"); float t0 = Time.realtimeSinceStartup; int k0 = Time.frameCount; yield return new WaitForSecondsRealtime(1.2f); float fps = (Time.frameCount - k0) / (Time.realtimeSinceStartup - t0); NHKucuk.Oto = true; yield return new WaitForSecondsRealtime(i == 4 ? 2.05f : 3); ScreenCapture.CaptureScreenshot("Library/NHAuto/kc_" + ad[i] + "1.png"); yield return new WaitForSecondsRealtime(.3f); Time.timeScale = 5; t0 = Time.realtimeSinceStartup; while (!NHKucuk.Bitti && Time.realtimeSinceStartup - t0 < 40) yield return null; Time.timeScale = 1; Yaz(ad[i] + " fps " + fps.ToString("0") + " bitti " + NHKucuk.Bitti + " skor " + NHKucuk.Skor(0) + "-" + NHKucuk.Skor(1) + " süre " + ((Time.realtimeSinceStartup - t0) * 5).ToString("0") + " sn: " + NHKucuk.Bilgi); sh.Close(); yield return new WaitForSecondsRealtime(.4f); Yaz("   kapandı " + !NHKucuk.Acik + " kamera " + sh.cam.enabled + " donuk " + sh.player.Frozen);
            }
            NHKucuk.Oto = false; Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
