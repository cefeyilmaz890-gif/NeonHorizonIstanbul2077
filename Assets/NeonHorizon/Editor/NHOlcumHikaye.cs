using System.Collections;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Hikâye ve soygunları baştan sona oynatır: her adımın gerektirdiği yere götürür, seçenekleri sırayla seçer, takılan adımı yazar.</summary>
        public static IEnumerator Hikaye(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); at.autoWeather = false; at.raining = false; at.hour = 15; typeof(NHSave).GetField("kilit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, true); Time.timeScale = 4; int takilan = 0, foto = 0;
            foreach (NHHikaye.Bolum b in NHHikaye.Hepsi())
            {
                float t0 = Time.realtimeSinceStartup; int adim = 0, soz = 0; string kisiler = ""; NHHikaye.BaslaNo(b.no); string son = ""; float sonT = Time.realtimeSinceStartup; float ilk = Time.realtimeSinceStartup;
                while (NHHikaye.Var && Time.realtimeSinceStartup - ilk < 50)
                {
                    yield return new WaitForSecondsRealtime(.12f); if (NHSocial.SozAcik) { if (foto < 3 && NHHikaye.KisiAd.Length > 0) { foto++; Time.timeScale = 1; yield return new WaitForSecondsRealtime(1); ScreenCapture.CaptureScreenshot("Library/NHAuto/hk_" + foto + ".png"); yield return new WaitForSecondsRealtime(.4f); Time.timeScale = 4; } string s = NHSocial.TestSec(b.no == "5" ? 0 : soz % 2); soz++; if (b.no == "10") Yaz("      " + s); sonT = Time.realtimeSinceStartup; continue; }
                    string a = NHHikaye.Adim; if (a != son) { son = a; adim++; sonT = Time.realtimeSinceStartup; if (NHHikaye.KisiAd.Length > 0) kisiler += NHHikaye.KisiAd + " "; yield return new WaitForSecondsRealtime(.15f); switch (NHHikaye.Komut)
                        {
                            case "git": case "surus": { NHOda.Kapi k = NHHikaye.KatHedef.k; if (NHOda.Icerde) NHOda.CikDisari(); if (NHHikaye.Komut == "git" && k != null && k.tur != NHOda.Tur.Sirket) NHOda.Git(k.ad); else { Vector3 h = NHHikaye.Hedef; yield return Git2(g, h); pl.Warp(h + Vector3.up * .3f, 0); } break; }
                            case "kat": NHOda.GitKat(NHOda.Tur.Sirket, NHHikaye.KatHedef.no, NHHikaye.KatHedef.kat); break;
                            case "is": pl.Warp(NHHikaye.Hedef + Vector3.up * .1f, 0); break; case "disari": NHOda.CikDisari(); break;
                            case "cete": yield return new WaitForSecondsRealtime(.6f); if (NHHikaye.Cete != null) { int n = NHHikaye.Cete.alive; if (n == 0) Yaz("   çete doğmadı " + a); NHHikaye.Cete.Retreat(); yield return new WaitForSecondsRealtime(.2f); if (NHHikaye.Cete != null && !NHHikaye.Cete.over) NHHikaye.Cete.Dismiss(); } break;
                            case "kac": yield return new WaitForSecondsRealtime(1.2f); if (NHPolis.Yildiz == 0) Yaz("   polis gelmedi " + a); NHPolis.Temizle(false); break;
                        } }
                    if (Time.realtimeSinceStartup - sonT > 9 && !(NHHikaye.Komut == "son")) { Yaz("   TAKILDI " + a + " oyuncu " + pl.WorldPos.ToString("0") + " hedef " + NHHikaye.Hedef.ToString("0") + " içeride " + NHOda.Icerde); takilan++; NHHikaye.Birak(""); break; }
                    if (NHHikaye.Komut == "son") { yield return new WaitForSecondsRealtime(8); ScreenCapture.CaptureScreenshot("Library/NHAuto/hk_son.png"); yield return new WaitForSecondsRealtime(7); }
                }
                Yaz("bölüm " + b.no + " " + b.ad + ": adım " + adim + " söz " + soz + " kişi " + kisiler + " süre " + (Time.realtimeSinceStartup - t0).ToString("0") + " sn, bitti " + (b.soygun || NHSave.GorevBitti("HK:" + b.no))); if (NHOda.Icerde) NHOda.CikDisari();
            }
            Time.timeScale = 1; Yaz("takılan " + takilan); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
