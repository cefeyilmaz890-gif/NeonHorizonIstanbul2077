using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Bölge mücadelesi: çete semtinde nöbetçilerle dövüş, güç düşüyor mu; sanal oyun kolu; renk körlüğü kipleri.</summary>
        public static IEnumerator Bolge(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); NHMap map = Al<NHMap>(g, "map"); at.autoWeather = false; at.raining = false; at.hour = 15; typeof(NHSave).GetField("kilit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, true); Yaz("serbest " + NHBolge.Serbest + " / " + NHBolge.Toplam);
            Vector3 y = pl.WorldPos; foreach (NHMapData.District d in NHMapData.Districts) if (NHBolge.HaritaAlt(d.name).Length > 0 && NHGorev.SemtYeri(d.title, 5, out y, out _)) { Yaz("semt " + NHNames.Pretty(d.name) + " " + NHBolge.HaritaAlt(d.name)); break; } yield return Git2(g, y + Vector3.up * .5f); yield return new WaitForSecondsRealtime(1);
            NHLootFight.EkipCagir(3); NHLootFight.EmirVer(NHEmir.Saldir); for (int tur = 0; tur < 2; tur++) { bool ok = NHBolge.TestNobet(); Yaz("nöbet " + ok + " " + NHBolge.Durum); if (!ok) break; Vector3 c = NHBolge.Grup.center, o = pl.WorldPos, m = Vector3.MoveTowards(c, o, 14); m.y = NHWorld.SurfaceY(m.x, m.z) + .3f; pl.Warp(m, 0); if (tur == 0) yield return Foto2("bl_nobet", m + Vector3.up * 2.2f, c + Vector3.up, 60); float t0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(4); NHLootFight.Squad sq = NHBolge.Grup; if (sq != null) { Yaz("   ayakta " + sq.alive + " bekleyen " + sq.pending + " uzaklık " + (sq.center - pl.WorldPos).magnitude.ToString("0") + " savaşan " + NHLootFight.Fighting); NHLootFight.Alert(sq, pl.WorldPos); } while (NHBolge.Grup != null && Time.realtimeSinceStartup - t0 < 45) { yield return new WaitForSecondsRealtime(.4f); NHLootFight.Heal(40, 2, true); if (sq != null && NHLootFight.EkipSay == 0) NHLootFight.EkipCagir(3); } Yaz("   " + (Time.realtimeSinceStartup - t0).ToString("0") + " sn: " + NHBolge.Son + " " + NHBolge.HaritaAlt("YELDEGIRMENI") + " " + NHBolge.Durum + (NHBolge.Grup != null ? " BİTMEDİ" : "")); }
            NHLootFight.EkipGonder(); yield return new WaitForSecondsRealtime(1);
            for (int i = 0; i < 4; i++) { NHSettings.RenkKor = i; yield return new WaitForSecondsRealtime(.4f); ScreenCapture.CaptureScreenshot("Library/NHAuto/bl_renk" + i + ".png"); yield return new WaitForSecondsRealtime(.3f); } NHSettings.RenkKor = 0;
            // Sanal kol
            Gamepad k = InputSystem.AddDevice<Gamepad>("NHTestKol"); NHInput.Lock(true); yield return null; Vector3 b0 = pl.WorldPos; InputSystem.QueueStateEvent(k, new GamepadState { leftStick = Vector2.up }); yield return new WaitForSecondsRealtime(1.5f); Yaz("kol yürüyüş " + (pl.WorldPos - b0).magnitude.ToString("0.0") + " m"); InputSystem.QueueStateEvent(k, new GamepadState { rightStick = Vector2.right }); yield return null; yield return null; Yaz("kol bakış " + NHInput.Look.x.ToString("0.00"));
            InputSystem.QueueStateEvent(k, new GamepadState { rightTrigger = 1 }); yield return null; bool at1 = false; for (int i = 0; i < 5; i++) { at1 |= NHInput.Fire; yield return null; } InputSystem.QueueStateEvent(k, new GamepadState { leftTrigger = 1 }); bool ni = false; for (int i = 0; i < 5; i++) { ni |= NHInput.Aim; yield return null; } Yaz("kol ateş " + at1 + " nişan " + ni); InputSystem.QueueStateEvent(k, new GamepadState());
            (string, GamepadButton[], NHKey)[] t = { ("X etkileşim", new[] { GamepadButton.West }, NHKey.E), ("Start menü", new[] { GamepadButton.Start }, NHKey.Esc), ("yukarı telefon", new[] { GamepadButton.DpadUp }, NHKey.P), ("aşağı sohbet", new[] { GamepadButton.DpadDown }, NHKey.C), ("RB+A korna", new[] { GamepadButton.RightShoulder, GamepadButton.South }, NHKey.G), ("RB+B iş", new[] { GamepadButton.RightShoulder, GamepadButton.East }, NHKey.J), ("RB+aşağı emir", new[] { GamepadButton.RightShoulder, GamepadButton.DpadDown }, NHKey.Y) };
            pl.Frozen = true; foreach ((string ad, GamepadButton[] q, NHKey n) in t) { if (q.Length > 1) { InputSystem.QueueStateEvent(k, new GamepadState(q[0])); yield return null; yield return null; } InputSystem.QueueStateEvent(k, new GamepadState(q)); bool ok = false; for (int i = 0; i < 4; i++) { yield return null; ok |= NHInput.Down(n); } InputSystem.QueueStateEvent(k, new GamepadState()); yield return null; yield return null; Yaz("kol " + ad + " " + ok); } InputSystem.RemoveDevice(k); pl.Frozen = false;
            yield return new WaitForSecondsRealtime(.5f); Al<NHHud>(g, "hud").OpenMap(); yield return new WaitForSecondsRealtime(1.2f); ScreenCapture.CaptureScreenshot("Library/NHAuto/bl_harita.png"); yield return new WaitForSecondsRealtime(.5f); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
