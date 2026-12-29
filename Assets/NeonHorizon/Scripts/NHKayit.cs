using System.IO;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kayıtların dosya yedekleri: yuva başına son 5 kopya. Ana kayıt bozulursa en yeni sağlam kopya buradan döner.</summary>
    public static class NHKayit
    {
        private const int Kopya = 5; private static string Klasor => Path.Combine(Application.persistentDataPath, "Kayit");
        private static string[] Dosyalar(int yuva) { if (!Directory.Exists(Klasor)) return new string[0]; string[] l = Directory.GetFiles(Klasor, "yuva" + yuva + "_2*.json"); System.Array.Sort(l, string.CompareOrdinal); System.Array.Reverse(l); return l; }
        /// <summary>Yedek yazar; en yeni kopya aynıysa yazmaz. Sabit ad verilirse o kopya silinmeden durur (sürüm geçişi).</summary>
        public static void Yedekle(int yuva, string s, string sabit = null)
        {
            if (string.IsNullOrEmpty(s) || s.Length < 3) return;
            try
            {
                Directory.CreateDirectory(Klasor); string[] l = Dosyalar(yuva); if (sabit == null && l.Length > 0 && File.ReadAllText(l[0]) == s) return;
                string y = Path.Combine(Klasor, "yuva" + yuva + "_" + (sabit ?? System.DateTime.UtcNow.ToString("yyyyMMdd_HHmmss", System.Globalization.CultureInfo.InvariantCulture)) + ".json"); if (File.Exists(y)) return;
                string g = y + ".tmp"; File.WriteAllText(g, s); File.Move(g, y);   // yarım kalan yazma yedek sayılmaz
                if (sabit == null) for (int i = Kopya - 1; i < l.Length; i++) File.Delete(l[i]);
            }
            catch (System.Exception e) { Debug.LogWarning("NEON HORIZON: kayıt yedeği yazılamadı: " + e.Message); }
        }
        /// <summary>Yeni oyunda eski yedekleri "eski_" adıyla ayırır; silinmez ama yeni oyuna geri dönmez.</summary>
        public static void Ayir(int yuva)
        {
            try { foreach (string f in Dosyalar(yuva)) { string h = Path.Combine(Klasor, "eski_" + Path.GetFileName(f)); File.Copy(f, h, true); File.Delete(f); } }
            catch (System.Exception e) { Debug.LogWarning("NEON HORIZON: eski yedekler ayrılamadı: " + e.Message); }
        }
        /// <summary>En yeniden eskiye yedek metinleri.</summary>
        public static System.Collections.Generic.IEnumerable<string> Yedekler(int yuva)
        {
            string[] l; try { l = Dosyalar(yuva); } catch (System.Exception) { yield break; }
            foreach (string f in l) { string s = null; try { s = File.ReadAllText(f); } catch (System.Exception) { } if (!string.IsNullOrEmpty(s)) yield return s; }
        }
    }
}
