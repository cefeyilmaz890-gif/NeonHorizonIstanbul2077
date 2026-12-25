using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Çatışma hissi: sanal kolla sıyrılma, nişan yardımı, son düşmanda ağır çekim.</summary>
        public static IEnumerator His(NeonHorizonGame g)
        {
            const System.Reflection.BindingFlags A = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance;
            NHPlayer pl = Al<NHPlayer>(g, "player"); Al<NHAtmosphere>(g, "atmo").hour = 12; typeof(NHSave).GetField("kilit", A).SetValue(null, true); yield return new WaitForSecondsRealtime(2); NHInput.Lock(true);
            Gamepad k = InputSystem.AddDevice<Gamepad>("NHHisKol"); yield return null; void Kol(Vector2 sol, float lt, bool a) { GamepadState s = new GamepadState { leftStick = sol, leftTrigger = lt }; if (a) s = s.WithButton(GamepadButton.South); InputSystem.QueueStateEvent(k, s); }
            NHWeapons w = Object.FindFirstObjectByType<NHWeapons>(); typeof(NHWeapons).GetField("cur", A).SetValue(w, 0); ((int[])typeof(NHWeapons).GetField("mag", A).GetValue(w))[0] = 12; yield return new WaitForSecondsRealtime(.5f);
            Vector3 p0 = pl.WorldPos; GameObject kg = new GameObject("tcam"); Camera kc = kg.AddComponent<Camera>(); kc.CopyFrom(pl.cam); kc.depth = 50; kc.fieldOfView = 50; UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(kc).renderPostProcessing = true; kc.enabled = false;
            foreach ((string ad, Vector2 y) in new[] { ("ileri", Vector2.up), ("sag", Vector2.right), ("geri", Vector2.down) })
            {
                Kol(Vector2.zero, 1, false); yield return new WaitForSecondsRealtime(.5f); float fov = pl.AimFov; Kol(y, 1, false); yield return null; yield return null; p0 = pl.WorldPos; Kol(y, 1, true); yield return null; yield return null; bool b = pl.Siyriliyor; kc.enabled = true; Vector3 kr = Vector3.Cross(Vector3.up, pl.WorldPos - p0 + pl.cam.transform.forward * .01f); kr.y = 0; kr.Normalize(); float t0 = Time.time, sn = 0; Kol(y, 1, false); int n = 0;
                while (pl.Siyriliyor && Time.time - t0 < 2) { sn = Time.time - t0; kc.transform.position = pl.WorldPos + kr * 3.6f + Vector3.up * 1.2f; kc.transform.LookAt(pl.WorldPos + Vector3.up * .6f); if (sn > .12f + n * .14f && n < 3) { ScreenCapture.CaptureScreenshot("Library/NHAuto/his_" + ad + n + ".png"); n++; } yield return null; }
                kc.enabled = false; Yaz("sıyrılma " + ad + " " + b + " nişan " + fov.ToString("0") + " süre " + sn.ToString("0.00") + " yol " + (pl.WorldPos - p0).magnitude.ToString("0.0") + " m, gövde düz " + (Quaternion.Angle(pl.Beden.transform.localRotation, Quaternion.identity) < 1)); Kol(Vector2.zero, 0, false); yield return new WaitForSecondsRealtime(1.1f);
            }
            // Düşman: nişanı hedefin biraz yanına koy, yardım yaklaştırıyor mu
            Vector3 f = pl.cam.transform.forward; f.y = 0; f.Normalize(); NHLootFight.Squad sq = NHLootFight.Spawn(pl.WorldPos + f * 16, 2, NHTaraf.Cete, 1, true, false, 1); yield return new WaitForSecondsRealtime(.6f); Kol(Vector2.zero, 1, false); yield return new WaitForSecondsRealtime(.4f);
            float Aci() { return NHLootFight.NisanHedefi(pl.cam.transform.position, pl.cam.transform.forward, 40, 80, out Vector3 h) ? Vector3.Angle(pl.cam.transform.forward, h - pl.cam.transform.position) : -1; }
            float a0 = Aci(); if (a0 > 4 && NHLootFight.NisanHedefi(pl.cam.transform.position, pl.cam.transform.forward, 40, 80, out Vector3 hd)) { Vector3 l = Quaternion.LookRotation(hd - pl.cam.transform.position).eulerAngles, s = pl.cam.transform.eulerAngles; pl.Cevir(Mathf.DeltaAngle(s.y, l.y) + 3.5f, Mathf.DeltaAngle(s.x, l.x), 90); yield return null; yield return null; a0 = Aci(); }
            int y0 = NHHis.YardimSay; yield return new WaitForSecondsRealtime(.7f); Yaz("nişan yardımı: " + a0.ToString("0.0") + " dereceden " + Aci().ToString("0.0") + " dereceye, kare " + (NHHis.YardimSay - y0)); ScreenCapture.CaptureScreenshot("Library/NHAuto/his_nisan.png"); yield return null; yield return null;
            int c0 = NHHis.AgirSay; Kol(Vector2.zero, 0, false); float r0 = Time.realtimeSinceStartup; for (int i = 0; i < 12 && sq != null && !sq.over; i++) { NHLootFight.Blast(sq.center, 14); yield return new WaitForSecondsRealtime(.3f); } float en = 1; for (int i = 0; i < 20; i++) { en = Mathf.Min(en, Time.timeScale); yield return new WaitForSecondsRealtime(.05f); }
            yield return new WaitForSecondsRealtime(.5f); Yaz("ağır çekim " + (NHHis.AgirSay - c0) + " en yavaş " + en.ToString("0.00") + " sonra hız " + Time.timeScale.ToString("0.00") + ", grup dağıldı " + (sq == null || sq.over)); InputSystem.RemoveDevice(k); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
