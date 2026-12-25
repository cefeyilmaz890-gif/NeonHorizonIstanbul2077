using System.Text;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Konuşma sesi: metnin özetine (fnv1a) göre Resources/Ses/Konus altından okur; dosya yoksa sessiz kalır. Sesler Araclar/seslendir.py ile üretilir, tamamen yapaydır.</summary>
    public static class NHSesli
    {
        private static AudioSource k; public static int Calan;
        public static string Ozet(string s) { uint h = 2166136261; foreach (byte b in Encoding.UTF8.GetBytes(s)) h = (h ^ b) * 16777619; return h.ToString("x8"); }
        public static bool Oku(string metin)
        {
            Sus(); if (!NHSettings.Sesli || string.IsNullOrEmpty(metin)) return false; AudioClip c = Resources.Load<AudioClip>("NeonHorizon/Ses/Konus/" + Ozet(metin.Trim())); if (c == null) return false;
            if (k == null) { GameObject g = new GameObject("Konusma_Sesi"); Object.DontDestroyOnLoad(g); k = g.AddComponent<AudioSource>(); k.spatialBlend = 0; k.ignoreListenerPause = true; } k.clip = c; k.volume = Mathf.Clamp01(NHSettings.Master * NHSettings.Sfx * 1.35f); k.Play(); Calan++; return true;
        }
        public static void Sus() { if (k != null && k.isPlaying) k.Stop(); }
    }
}
