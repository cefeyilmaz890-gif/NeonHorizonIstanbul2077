using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Oyuncu ayarları (PlayerPrefs'te saklanır).</summary>
    public static class NHSettings
    {
        public static float Master = .8f, Music = .55f, Sfx = .85f, Sens = 1f, Fov = 62f, Yazi = 1f; public static int RenkKor; public static bool Sesli = true; public static bool InvertY, Reflections = true, RotateMap = true, VSync; public static int Near = 2, Prop = 420, Lights = 36, Cars = 54, Peds = 46, Day = 24;
        private static float F(string k, float d) => PlayerPrefs.GetFloat("NH_" + k, d); private static int I(string k, int d) => PlayerPrefs.GetInt("NH_" + k, d);
        /// <summary>Kayıtlı ayar yoksa Inspector değerleri kullanılır.</summary>
        public static void Load(int near, float prop, int lights, int cars, int peds, float day, bool refl)
        {
            Master = F("master", .8f); Music = F("music", .55f); Sfx = F("sfx", .85f); Sens = F("sens", 1f); Fov = F("fov", 62f); Yazi = Mathf.Clamp(F("yazi", 1f), 1f, 1.4f); Sesli = I("sesli", 1) == 1; RenkKor = Mathf.Clamp(I("renkkor", 0), 0, 3); InvertY = I("inv", 0) == 1; RotateMap = I("rot", 1) == 1; VSync = I("vs", 0) == 1; Reflections = I("refl", refl ? 1 : 0) == 1; Near = I("near", near); Prop = I("prop", (int)prop); Lights = I("lights", lights); Cars = I("cars", cars); Peds = I("peds", peds); Day = I("day", (int)day);
        }
        public static void Save()
        {
            PlayerPrefs.SetFloat("NH_master", Master); PlayerPrefs.SetFloat("NH_music", Music); PlayerPrefs.SetFloat("NH_sfx", Sfx); PlayerPrefs.SetFloat("NH_sens", Sens); PlayerPrefs.SetFloat("NH_fov", Fov); PlayerPrefs.SetFloat("NH_yazi", Yazi); PlayerPrefs.SetInt("NH_sesli", Sesli ? 1 : 0); PlayerPrefs.SetInt("NH_renkkor", RenkKor); PlayerPrefs.SetInt("NH_inv", InvertY ? 1 : 0); PlayerPrefs.SetInt("NH_rot", RotateMap ? 1 : 0); PlayerPrefs.SetInt("NH_vs", VSync ? 1 : 0); PlayerPrefs.SetInt("NH_refl", Reflections ? 1 : 0); PlayerPrefs.SetInt("NH_near", Near); PlayerPrefs.SetInt("NH_prop", Prop); PlayerPrefs.SetInt("NH_lights", Lights); PlayerPrefs.SetInt("NH_cars", Cars); PlayerPrefs.SetInt("NH_peds", Peds); PlayerPrefs.SetInt("NH_day", Day); PlayerPrefs.Save();
        }
        public static void Reset() { foreach (string k in new[] { "master", "music", "sfx", "sens", "fov", "yazi", "renkkor", "sesli", "inv", "rot", "vs", "refl", "near", "prop", "lights", "cars", "peds", "day" }) PlayerPrefs.DeleteKey("NH_" + k); }
    }
}
