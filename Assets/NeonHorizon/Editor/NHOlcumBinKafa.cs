using System.Collections;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Her araç türünde binerken kafa tavanı ne kadar geçiyor (cm); eski ve yeni hâl.</summary>
        public static IEnumerator BinKafa(NeonHorizonGame g)
        {
            typeof(NHSave).GetField("kilit", All | System.Reflection.BindingFlags.Static).SetValue(null, true); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); at.autoWeather = false; at.raining = false; at.hour = 11; NHPlayer pl = Al<NHPlayer>(g, "player"); yield return new WaitForSecondsRealtime(2); Vector3 bas = pl.transform.position; float yaw = pl.Yaw; System.Reflection.FieldInfo fs = typeof(NHCalma).GetField("surucu", All), fm = typeof(NHCalma).GetField("me", All | System.Reflection.BindingFlags.Static);
            GameObject kg = new GameObject("tcam"); Camera c = kg.AddComponent<Camera>(); c.CopyFrom(pl.cam); c.depth = 50; c.fieldOfView = 42; UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(c).renderPostProcessing = true;
            for (int tp = System.IO.File.Exists("Library/NHAuto/bk_bas.txt") ? int.Parse(System.IO.File.ReadAllText("Library/NHAuto/bk_bas.txt")) : 0; tp < NHModels.CarTypes; tp++)
            {
                string yz = ""; float tavan = 0, tepe = 0; for (int e = 1; e < 2; e++)
                {
                    NHCalma.TavanKapali = e == 0; Vector3 p = bas + Quaternion.Euler(0, yaw, 0) * Vector3.forward * 6; p.y = NHWorld.SurfaceY(p.x, p.z) + .1f; NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, tp, NHCol.White, p, yaw + 90, pl.transform.parent); yield return new WaitForSecondsRealtime(.35f); if (System.IO.File.Exists("Library/NHAuto/bk_mod.txt"))
                    {   // modifiyeli hâli, önden ve arkadan
                        v.SetSpec(new NHCarSpec { type = tp, paint = 1 + tp % 6, front = 3, rear = 3, skirt = 2, hood = 2, spoiler = 3, rim = tp % 2 * 3, rimCol = 3, rimSize = 2, neon = 1 + tp % 8, vinyl = tp % 2 * 2, vinylCol = 3, ride = 1, exhaust = 2 });
                        for (int q = 0; q < 2; q++) { c.transform.position = v.transform.TransformPoint(new Vector3(q == 0 ? 3.1f : -3.1f, 1.7f, q == 0 ? 4.9f : -4.9f)); c.transform.LookAt(v.transform.TransformPoint(new Vector3(0, .55f, 0))); yield return new WaitForSecondsRealtime(.3f); Foto("bk_" + tp + "_d" + q); yield return new WaitForSecondsRealtime(.15f); }
                        Object.Destroy(v.gameObject); continue;
                    }
                    tavan = NHCalma.IcTavan(v); tepe = 0; foreach (MeshFilter f in v.GetComponentsInChildren<MeshFilter>()) if (f.sharedMesh != null) tepe = Mathf.Max(tepe, v.transform.InverseTransformPoint(f.GetComponent<Renderer>().bounds.max).y);
                    pl.Warp(v.transform.TransformPoint(new Vector3(-NHModels.Yari(tp).x - .7f, .2f, NHModels.Kapi(tp).x)), yaw); yield return null; NHCalma.Bin(pl, v, e == 1, pl.cam); float t0 = Time.time, en = -9, sur = -9, surX = 0; int kare = 0, tasan = 0; bool cek = false; NHRig r = (NHRig)pl.Beden;
                    while (NHCalma.Suruyor && Time.time - t0 < 7)
                    {
                        yield return new WaitForEndOfFrame(); c.transform.position = v.transform.TransformPoint(new Vector3(-4.2f, tepe + .5f, NHModels.Kapi(tp).x + 2.2f)); c.transform.LookAt(v.transform.TransformPoint(new Vector3(-.3f, tepe * .62f, NHModels.Kapi(tp).x)));
                        float Bak(NHRig q) { Vector3 b = v.transform.InverseTransformPoint(q.Bas); return Mathf.Abs(b.x) < NHModels.Yari(tp).x - .2f ? b.y + q.BasUstu - tavan : -9; }
                        if (r.ikW > .5f) { float k = Bak(r); if (k > en) en = k; } if (!cek && sur > .1f) { cek = true; Foto("bk_" + tp + "_s"); } if (fm.GetValue(null) is NHCalma m && fs.GetValue(m) is NHRig sr && sr != null) { float q = Bak(sr); kare++; if (q > .02f) tasan++; if (tp == 3 && kare < 60 && (kare < 6 || kare % 6 == 0)) Yaz("  sürücü kare " + kare + " taşma " + (q * 100).ToString("0") + " ikArac " + (sr.ikArac != null) + " tavan " + sr.ikTavan.ToString("0.00") + " ikW " + sr.ikW + " açık " + sr.isActiveAndEnabled + " görünür " + sr.GetComponentsInChildren<Renderer>().Any(z => z.isVisible)); if (q > sur) { sur = q; surX = v.transform.InverseTransformPoint(sr.Bas).x; } }
                    }
                    yz += (e == 0 ? " eski " : " yeni ") + (en * 100).ToString("0") + (sur > -8 ? " sürücü " + (sur * 100).ToString("0") + " (x " + surX.ToString("0.00") + ", taşan kare " + tasan + "/" + kare + ", kenar " + r.ikKenar.ToString("0.00") + ")" : ""); if (tp >= NHModels.Elektro && pl.Vehicle != null)
                    {   // içeriden ve dışarıdan resim
                        System.Reflection.FieldInfo ff = typeof(NHPlayer).GetField("fps", All); ff.SetValue(pl, true); c.enabled = false; yield return new WaitForSecondsRealtime(.5f); Foto("bk_" + tp + "_ic"); yield return new WaitForSecondsRealtime(.2f); ff.SetValue(pl, false); c.enabled = true;
                        for (int q = 0; q < 2; q++) { c.transform.position = v.transform.TransformPoint(new Vector3(q == 0 ? 3f : -3.1f, 1.5f, q == 0 ? 4.6f : -4.8f)); c.transform.LookAt(v.transform.TransformPoint(new Vector3(0, .6f, 0))); yield return new WaitForSecondsRealtime(.25f); Foto("bk_" + tp + "_d" + q); yield return new WaitForSecondsRealtime(.15f); }
                    }
                    if (pl.Vehicle != null) pl.ForceExit(); yield return null; Object.Destroy(v.gameObject); pl.Warp(bas, yaw); yield return null;
                }
                Yaz(tp + " yükseklik " + tepe.ToString("0.00") + " iç tavan " + tavan.ToString("0.00") + yz + " cm");
            }
            NHCalma.TavanKapali = false; Object.Destroy(kg); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
