using System.Collections;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Motor sürüşü sayıyla: havada düz bir pistte, sabit adımla (60 Hz) sürülür; trafik ve yol karışmaz.</summary>
        public static IEnumerator Motor(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); typeof(NHSave).GetField("kilit", All | System.Reflection.BindingFlags.Static).SetValue(null, true); yield return new WaitForSecondsRealtime(1);
            Vector3 o = new Vector3(0, 900, 0); GameObject pist = GameObject.CreatePrimitive(PrimitiveType.Cube); pist.transform.position = o + Vector3.down * 5; pist.transform.localScale = new Vector3(6000, 10, 6000); Physics.SyncTransforms();
            NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Bike, 0, NHCol.White, o, 0, pl.transform.parent); v.Driven = true; const float dt = 1f / 60;
            void Kur(float hz) { v.Park(o, 0); for (int i = 0; i < 40; i++) v.Drive(Vector2.zero, false, false, dt, true); v.vel = Vector3.forward * hz; }
            void Sur(float x, float y, bool el = false, bool b = false) => v.Drive(new Vector2(x, y), el, b, dt, true);
            float Yon() => Mathf.DeltaAngle(0, Mathf.Atan2(v.vel.x, v.vel.z) * Mathf.Rad2Deg);
            foreach (float islak in new[] { 1f, 0f }) {
            Shader.SetGlobalFloat("_NH_Wet", islak); Yaz(islak > 0 ? "ISLAK km/h" : "KURU km/h"); foreach (bool b in new[] { false, true }) { Kur(0); float yuz = -1, on = 0, son = 0; for (int i = 0; i < 1500; i++) { Sur(0, 1, false, b); on = Mathf.Max(on, v.WheelieAngle); son = Mathf.Max(son, v.Speed); if (yuz < 0 && v.Speed > 27.78f) yuz = i * dt; } Yaz((b ? "Shift'le" : "gaz") + ": 0-100 " + yuz.ToString("0.0") + " sn, en yüksek " + (son * 3.6f).ToString("0") + " km/h, ön teker " + on.ToString("0") + "°"); }
            foreach (float hz in new[] { 5f, 12f, 20f, 28f, 40f, 55f })
            {
                Kur(hz); float t90 = -1, enY = 0, son = 0, kay = 0; float[] a = new float[91]; for (int i = 0; i <= 90; i++) { Sur(1, .35f); a[i] = v.LeanAngle; enY = Mathf.Max(enY, Mathf.Abs(v.LeanAngle)); kay = Mathf.Max(kay, Mathf.Abs(v.DriftAngle) * 57.3f); } son = Mathf.Abs(a[90]); for (int i = 0; i <= 90; i++) if (t90 < 0 && Mathf.Abs(a[i]) > son * .9f) t90 = i * dt; float y0 = Yon(), h1 = v.Speed; for (int i = 0; i < 30; i++) Sur(1, .35f); float w = Mathf.DeltaAngle(y0, Yon()) * 2;
                float s = Mathf.Sign(v.LeanAngle), ters = -1; for (int i = 0; i < 180; i++) { Sur(-1, .35f); if (v.LeanAngle * s < -son * .8f) { ters = i * dt; break; } }
                float duz = -1, asim = 0; s = Mathf.Sign(v.LeanAngle); for (int i = 0; i < 180; i++) { Sur(0, .35f); if (Mathf.Abs(v.LeanAngle) < 3) { if (duz < 0) duz = i * dt; } else if (v.LeanAngle * s < 0) asim = Mathf.Max(asim, Mathf.Abs(v.LeanAngle)); }
                Kur(hz); for (int i = 0; i < 8; i++) Sur(1, .35f); for (int i = 0; i < 90; i++) Sur(0, .35f); float dok = Mathf.Abs(Yon());
                Kur(hz); for (int i = 0; i < 90; i++) Sur(1, 1); float g1 = v.Speed; Kur(hz); for (int i = 0; i < 60; i++) Sur(1, -1); float f1 = v.Speed, fy = Mathf.Abs(Yon());
                Yaz((hz * 3.6f).ToString("0") + " km/h: yatış " + son.ToString("0") + "° (en çok " + enY.ToString("0") + "), %90 " + t90.ToString("0.00") + " sn, dönüş " + Mathf.Abs(w).ToString("0") + "°/sn, yarıçap " + (h1 / Mathf.Max(.01f, Mathf.Abs(w) * Mathf.Deg2Rad)).ToString("0") + " m, sağdan sola " + ters.ToString("0.00") + ", düzelme " + duz.ToString("0.00") + " (aşım " + asim.ToString("0") + "°), kayma " + kay.ToString("0") + "°, tuşa dokunuş " + dok.ToString("0.0") + "°, virajda gaz→" + (g1 * 3.6f).ToString("0") + ", frenle viraj →" + (f1 * 3.6f).ToString("0") + " km/h " + fy.ToString("0") + "°");
            }
            }
            Kur(27.78f); { int i = 0; for (; i < 600 && v.Speed > .5f; i++) Sur(0, -1); Yaz("100-0 fren " + (v.transform.position - o).magnitude.ToString("0.0") + " m, " + (i * dt).ToString("0.0") + " sn"); }
            Kur(16); { float en = 0; for (int i = 0; i < 60; i++) { Sur(1, .2f, true); en = Mathf.Max(en, Mathf.Abs(v.DriftAngle) * 57.3f); } float hz = v.Speed; for (int i = 0; i < 90; i++) Sur(0, .5f); Yaz("arka fren: kayma " + en.ToString("0") + "°, hız 58→" + (hz * 3.6f).ToString("0") + ", bırakınca kayma " + (Mathf.Abs(v.DriftAngle) * 57.3f).ToString("0") + "°"); }
            Kur(0); { Sur(1, 1); int i = 0; for (; i < 600 && Mathf.Abs(Mathf.DeltaAngle(0, v.transform.eulerAngles.y)) < 170; i++) Sur(1, v.Speed > 4 ? 0 : .6f); Yaz("durarak geri dönüş " + (i * dt).ToString("0.0") + " sn, genişlik " + Mathf.Abs(v.transform.position.x).ToString("0.0") + " m"); }
            Object.Destroy(v.gameObject); Object.Destroy(pist); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
