using System.Collections;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Son hız: en uzun düz yolda tam gaz; aynı araba sırayla dört sınıfın motoruyla sürülür.</summary>
        public static IEnumerator Hiz(NeonHorizonGame g)
        {
            const System.Reflection.BindingFlags A = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance;
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); at.hour = 12; typeof(NHSave).GetField("kilit", A).SetValue(null, true);
            NHWorld.Edge e = NHWorld.Edges.Where(x => x.cls <= 1).OrderByDescending(x => x.len).First(); Yaz("yol " + e.len.ToString("0") + " m");
            Vector3 b0 = e.At(8, out Vector3 bd); yield return Git2(g, b0 + Vector3.up * .3f); yield return new WaitForSecondsRealtime(2);
            NHTraffic tr = Object.FindFirstObjectByType<NHTraffic>(); tr.gameObject.SendMessage("OnDisable", SendMessageOptions.DontRequireReceiver); tr.enabled = false; foreach (NHTraffic.Car x in tr.pool) if (x.t != null) x.t.gameObject.SetActive(false);
            NHVehicle a = NHVehicle.CreateSpec(new NHCarSpec { type = NHModels.Sport, paint = 2, id = "THIZ" }, b0 + Vector3.up * .3f, Mathf.Atan2(bd.x, bd.z) * Mathf.Rad2Deg, pl.transform.parent); NHCalma.Bin(pl, a, false, pl.cam); float t0 = Time.time; yield return new WaitForSecondsRealtime(1); while (NHCalma.Suruyor && Time.time - t0 < 9) yield return null; Yaz("bindi " + (pl.Vehicle == a));
            System.Reflection.FieldInfo ft = typeof(NHVehicle).GetField("type", A);
            foreach ((string ad, int tip) in new[] { ("sedan", NHModels.Sedan), ("getz", NHModels.Getz), ("spor", NHModels.Sport), ("hiper", NHModels.Hiper) })
            {
                ft.SetValue(a, tip); a.Park(b0 + Vector3.up * .3f, Mathf.Atan2(bd.x, bd.z) * Mathf.Rad2Deg); a.vel = Vector3.zero; yield return new WaitForSecondsRealtime(1.5f);
                float s0 = Time.time, yuz = -1, son = 0, yol = 8, k = 0; Vector3 o = a.transform.position;
                while (Time.time - s0 < 26 && yol < e.len - 60) { Vector3 h = e.At(Mathf.Min(e.len, yol + 10 + a.Speed * .5f), out _) - a.transform.position; h.y = 0; NHVehicle.Auto = new Vector3(Mathf.Clamp(Vector3.SignedAngle(a.transform.forward, h, Vector3.up) / 14f, -1, 1), 1, 0); yol += Vector3.Dot(a.transform.position - o, a.transform.forward); o = a.transform.position; if (a.Speed > son) { son = a.Speed; k = Time.time - s0; } if (yuz < 0 && a.Speed >= 27.78f) yuz = Time.time - s0; yield return null; }
                Yaz(ad + ": en yüksek " + (son * 3.6f).ToString("0") + " km/h (" + k.ToString("0.0") + " sn'de), 0-100 " + yuz.ToString("0.0") + " sn, yol " + yol.ToString("0") + " m");
            }
            NHVehicle.Auto = null; Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
