using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace NeonHorizon
{
    /// <summary>Fotoğraf modu (O): zaman durur, kamera oyuncunun 60 m çevresinde serbest gezer, Space kareyi kaydeder.</summary>
    public class NHFoto : MonoBehaviour
    {
        private const float Menzil = 60; private NHPlayer pl; private NHHud hud; private Camera ana, kam; private float yaw, pitch, fov, egik; private int cek; private bool gizle; private string haber = ""; private float haberT; public bool Acik => kam != null; public string SonDosya { get; private set; } = "";
        public static string Klasor => Path.Combine(Application.persistentDataPath, "Fotograflar");
        public static NHFoto Kur(Transform kok, NHPlayer p, NHHud h, Camera c) { NHFoto f = new GameObject("Foto").AddComponent<NHFoto>(); f.transform.SetParent(kok, false); f.pl = p; f.hud = h; f.ana = c; return f; }
        public void Ac()
        {
            if (Acik) return; kam = new GameObject("FotoKamera").AddComponent<Camera>(); kam.CopyFrom(ana); kam.depth = ana.depth + 10; UniversalAdditionalCameraData a = ana.GetUniversalAdditionalCameraData(), b = kam.GetUniversalAdditionalCameraData(); b.renderPostProcessing = true; b.antialiasing = a.antialiasing; b.antialiasingQuality = a.antialiasingQuality; b.volumeLayerMask = a.volumeLayerMask; ana.enabled = false;
            kam.transform.SetPositionAndRotation(ana.transform.position, ana.transform.rotation); Vector3 e = ana.transform.eulerAngles; yaw = e.y; pitch = Mathf.DeltaAngle(0, e.x); fov = ana.fieldOfView; egik = 0; gizle = false; haberT = 0; Time.timeScale = 0; pl.Frozen = true; hud.hidden = true; NHAudio.Play(NHAudio.Sfx.Click);
        }
        public void Kapat() { if (!Acik) return; Destroy(kam.gameObject); kam = null; ana.enabled = true; Time.timeScale = 1; pl.Frozen = false; hud.hidden = false; }
        /// <summary>Mod açıkken true: oyun kendi tuşlarını o karede işlemez.</summary>
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHFoto");
        public bool Tick(float dt, bool acilabilir)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (!Acik) { if (!acilabilir || Time.timeScale == 0 || !NHInput.Down(NHKey.O)) return false; Ac(); return true; } if (cek > 0) { cek--; return true; } haberT -= dt;
            if (NHInput.Down(NHKey.O) || NHInput.Down(NHKey.Esc)) { Kapat(); return true; } Vector2 l = NHInput.Look, m = NHInput.Move; yaw += l.x * .11f * NHSettings.Sens * fov / 62; pitch = Mathf.Clamp(pitch - l.y * .11f * NHSettings.Sens * fov / 62 * (NHSettings.InvertY ? -1 : 1), -88, 88); fov = Mathf.Clamp(fov - NHInput.Scroll * 4, 12, 95);
            if (NHInput.Held(NHKey.Q)) egik += 30 * dt; if (NHInput.Held(NHKey.E)) egik -= 30 * dt; egik = Mathf.Clamp(egik, -45, 45); if (NHInput.Down(NHKey.H)) gizle = !gizle; Quaternion q = Quaternion.Euler(pitch, yaw, egik); Vector3 p = kam.transform.position + Quaternion.Euler(pitch, yaw, 0) * new Vector3(m.x, 0, m.y) * (dt * (NHInput.Held(NHKey.Shift) ? 16 : 4.5f)), o = pl.WorldPos + Vector3.up * 1.5f; p = o + Vector3.ClampMagnitude(p - o, Menzil); p.y = Mathf.Max(p.y, NHWorld.SurfaceY(p.x, p.z) + .25f); kam.transform.SetPositionAndRotation(p, q); kam.fieldOfView = fov;
            if (NHInput.Down(NHKey.Space)) Cek(); return true;
        }
        public void Cek()
        {
            try { Directory.CreateDirectory(Klasor); SonDosya = Path.Combine(Klasor, "NeonHorizon_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png"); ScreenCapture.CaptureScreenshot(SonDosya); cek = 2; haber = "Kaydedildi: " + SonDosya; }
            catch (IOException e) { haber = "Kaydedilemedi: " + e.Message; } haberT = 4; NHAudio.Play(NHAudio.Sfx.Click, 1, 1.4f);
        }
        private void OnDestroy() { if (kam != null) Destroy(kam.gameObject); }
        private void OnGUI()
        {
            if (!Acik || cek > 0 || Event.current.type != EventType.Repaint) return; hud.Styles(); float k = Screen.height / 1080f, W = Screen.width / k; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); if (haberT > 0) { hud.Box(new Rect(0, 24, W, 40), new Color(.02f, .015f, .05f, .75f)); hud.Text(new Rect(28, 28, W - 40, 32), haber, hud.Small, NHHud.Ye); }
            if (!gizle) { hud.Box(new Rect(0, 1000, W, 80), new Color(.02f, .015f, .05f, .75f)); hud.Text(new Rect(28, 1008, W - 40, 30), "FOTOĞRAF    Space çek    Tekerlek yakınlaş    Q / E eğ    O kapat", hud.Small, NHHud.Cy); hud.Text(new Rect(28, 1040, W - 40, 30), "WASD gez    Shift hızlı    H bu yazıyı gizle    Açı " + fov.ToString("0") + "°", hud.Small, Color.white); } GUI.matrix = m0;
        }
    }
}
