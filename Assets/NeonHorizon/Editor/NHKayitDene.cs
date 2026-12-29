using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace NeonHorizon.EditorTools
{
    /// <summary>Kaybolan ve bozulan kaydın geri dönüşünü boş üçüncü yuvada dener; oyuncunun yuvasına dokunmaz, sonunda iz bırakmaz.</summary>
    public static class NHKayitDene
    {
        public static string Dene()
        {
            string kl = Path.Combine(Application.persistentDataPath, "Kayit"), an = "NH_save_2", ilk = PlayerPrefs.GetString("NH_save", ""); FieldInfo kilit = typeof(NHSave).GetField("kilit", BindingFlags.Static | BindingFlags.NonPublic);
            string[] Dosya() => Directory.Exists(kl) ? Directory.GetFiles(kl).Where(f => Path.GetFileName(f).Contains("yuva2_")).ToArray() : new string[0];
            string[] ek = { "", "_bozuk", "_eski", "_yeni" }; if (ek.Any(e => PlayerPrefs.HasKey(an + e)) || Dosya().Length > 0) return "ATLANDI: üçüncü yuva boş değil";
            bool vardi = PlayerPrefs.HasKey("NH_yuva"); int yuva = PlayerPrefs.GetInt("NH_yuva", 0); string r = "";
            void Bak(string ad, long beklenen) { r += "\n   " + (NHSave.Money == beklenen ? "TAMAM  " : "YANLIŞ ") + ad + ": " + NHSave.Money + " beklenen " + beklenen; }
            try
            {
                kilit.SetValue(null, true); PlayerPrefs.SetInt("NH_yuva", 2); NHSave.Load(); long bos = NHSave.Money; Bak("hiç kayıt yok, yeni oyuncu", bos);
                NHKayit.Yedekle(2, "{\"surum\":1,\"money\":777123}"); PlayerPrefs.DeleteKey(an); NHSave.Load(); Bak("ana kayıt kayboldu, yedekten döndü", 777123); r += " | ana kayda yazıldı " + PlayerPrefs.HasKey(an);
                PlayerPrefs.SetString(an, "{\"surum\":1,\"mon"); NHSave.Load(); Bak("ana kayıt yarım, yedekten döndü", 777123);
                NHSirket.Kart.Add(1); NHSirket.Alinan.Add(1); NHSave.YeniOyun(); NHSave.Load(); Bak("yeni oyun eski paraya dönmedi", bos);
                r += "\n   " + (NHSirket.Kart.Count + NHSirket.Alinan.Count == 0 ? "TAMAM  " : "YANLIŞ ") + "yeni oyunda şirket kartları sıfırlandı";
                NHCarSpec x = new NHCarSpec(), y = new NHCarSpec(); int once = NHSave.Cars.Count; NHSave.AddCar(x); NHSave.AddCar(y); NHSave.RemoveCar(NHSave.Cars[1]); NHSave.AddCar(new NHCarSpec()); NHSave.RemoveCar(y);
                r += "\n   " + (NHSave.Cars.Count == once + 1 ? "TAMAM  " : "YANLIŞ ") + "bir araba silinince diğeri durdu";
            }
            finally
            {
                kilit.SetValue(null, true); foreach (string e in ek) PlayerPrefs.DeleteKey(an + e); foreach (string f in Dosya()) File.Delete(f); if (vardi) PlayerPrefs.SetInt("NH_yuva", yuva); else PlayerPrefs.DeleteKey("NH_yuva"); PlayerPrefs.Save();
            }
            return r + "\n   oyuncunun kaydı aynı " + (PlayerPrefs.GetString("NH_save", "") == ilk);
        }
    }
}
