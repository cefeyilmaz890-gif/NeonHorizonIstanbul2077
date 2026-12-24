using System.Collections;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Hack menüsü, veri bağı, isabet ve süren etkiler: donanımlı yayaların arkasına geçilir, her hack sırayla yüklenir, resim ve etki kaydı alınır.</summary>
        public static IEnumerator Hack(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHSiberHack h = Object.FindAnyObjectByType<NHSiberHack>(); System.Type T = typeof(NHSiberHack); int olay = 0; NHSiberHack.Uygulandi += o => { olay++; Yaz("  uygulandı " + o.hack + " tam " + o.tam + " süre " + o.sure.ToString("0.0")); };
            Al<NHAtmosphere>(g, "atmo").hour = 20.5f; yield return Git2(g, NHWorld.Ground(-2790, -1379, .5f)); yield return new WaitForSecondsRealtime(4); T.GetMethod("Doldur").Invoke(h, null);
            foreach (NHHack k in new[] { NHHack.Pisst, NHHack.Hararet, NHHack.OynakHavasi, NHHack.BetonAyak, NHHack.Perde })
            {
                NHSiberKisi q = NHSiberKisi.Aktif.Where(z => z.Hedef && z.donanimli && !z.EtkiVar && z.gameObject.activeInHierarchy).OrderBy(z => (z.transform.position - pl.WorldPos).sqrMagnitude).FirstOrDefault(); if (q == null) { Yaz("donanımlı yaya yok"); break; }
                Vector3 y = q.transform.forward; y.y = 0; y.Normalize(); pl.Warp(q.transform.position - y * 4.5f + Vector3.up * .2f, Quaternion.LookRotation(y).eulerAngles.y); NHSiberHack.DenemeTara = true; h.Doldur(); yield return new WaitForSecondsRealtime(.7f); h.Doldur();
                System.Reflection.FieldInfo ls = T.GetField("liste", All), sr = T.GetField("sira", All), sc = T.GetField("secili", All); System.Collections.Generic.List<NHHack> L = (System.Collections.Generic.List<NHHack>)ls.GetValue(h); int i = L.IndexOf(k); Yaz(k + " listede " + i + "/" + L.Count + " açık " + NHSiberHack.Acik(k)); if (i >= 0) { sr.SetValue(h, i); sc.SetValue(h, k); } yield return null; Cek("hk_" + k + "0"); yield return new WaitForSecondsRealtime(.25f);
                T.GetMethod("Baslat", All).Invoke(h, null); yield return new WaitForSecondsRealtime(.45f); Cek("hk_" + k + "1"); float t0 = Time.time; int o0 = olay; while (olay == o0 && Time.time - t0 < 6) yield return null; if (olay == o0) { h.Insan(q, k, 7); Object.FindAnyObjectByType<NHSiberEfekt>().Isabet(q.Gogus, k); Yaz("  doğrudan uygulandı"); } yield return new WaitForSecondsRealtime(.35f); NHSiberHack.DenemeTara = false; yield return new WaitForSecondsRealtime(.35f); Cek("hk_" + k + "2"); int f = Time.frameCount; float r0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(1.5f); Yaz("  fps " + ((Time.frameCount - f) / (Time.realtimeSinceStartup - r0)).ToString("0"));
            }
            Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
