using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace NeonHorizon.EditorTools
{
    /// <summary>Unity'siz oyun: çift tıkla açılan dosyayı Builds/NeonHorizon içine kurar.</summary>
    public static class NHYapim
    {
        public const string Exe = "Builds/NeonHorizon/NeonHorizon.exe";
        [MenuItem("Neon Horizon/Oyun dosyasını yap")]
        public static void Yap() => UnityEngine.Debug.Log(Kur());
        public static string Kur()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Exe)); BuildReport r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(), locationPathName = Exe, target = BuildTarget.StandaloneWindows64, options = BuildOptions.None });
            string h = string.Join("\n", r.steps.SelectMany(s => s.messages).Where(m => m.type == UnityEngine.LogType.Error || m.type == UnityEngine.LogType.Exception).Select(m => m.content).Distinct().Take(12));
            return "YAPIM " + r.summary.result + ", " + (r.summary.totalSize / 1048576f).ToString("0") + " MB, " + r.summary.totalTime.TotalMinutes.ToString("0.0") + " dk, hata " + r.summary.totalErrors + (h.Length > 0 ? "\n" + h : "");
        }
    }
}
