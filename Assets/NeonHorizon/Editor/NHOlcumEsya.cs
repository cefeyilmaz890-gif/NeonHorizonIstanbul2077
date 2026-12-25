using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Yol üstü yanlış eşya: her semtte 130 m çevredeki yolların şerit ortalarını tarar, araç boyunda sabit engel arar.</summary>
        public static IEnumerator Esya(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); at.hour = 12; typeof(NHSave).GetField("kilit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, true); HashSet<NHWorld.Edge> bakti = new HashSet<NHWorld.Edge>(); int nokta = 0, kotu = 0; float metre = 0; Collider[] c = new Collider[16]; List<Vector3> git = new List<Vector3>(); foreach (NHMapData.District d in NHMapData.Districts) { if (d.name.EndsWith("DOLGU") || d.name.StartsWith("ISL")) continue; Vector2 w = NHWorld.ToWorld(d.c); NHWorld.Edge e = NHWorld.Nearest(w.x, w.y, 300, 0x3F, out _, out float s); if (e != null) git.Add(e.At(s, out _)); }
            foreach (NHWorld.Edge e in NHWorld.Edges.Where(q => q.cls == 0 && !q.bridge && q.len > 60).OrderBy(q => (q.Mid.x * 7 + q.Mid.z * 13) % 997).Take(8)) git.Add(e.Mid);
            foreach (NHVenues.Venue v in NHVenues.All) { Quaternion vq = Quaternion.Euler(0, v.yaw, 0); float en = 99; string yol = ""; for (int i = -4; i <= 4; i++) for (int k = -4; k <= 4; k++) { Vector3 q = new Vector3(v.c.x, 0, v.c.y) + vq * new Vector3(i * v.half.x / 4, 0, k * v.half.y / 4); NHWorld.Edge e = NHWorld.Nearest(q.x, q.z, 30, 0x1F, out float uz, out _); if (e != null && !e.bridge && uz - e.w * .5f < en) { en = uz - e.w * .5f; yol = e.name + " " + i + "," + k; } } if (en < 4 || v.name.StartsWith("Buck")) Yaz("  arsa yolda: " + v.name + " " + en.ToString("0.0") + " m " + yol + " yarı " + v.half + " yön " + v.yaw); } if (System.IO.File.Exists("Library/NHAuto/esya_kisa.txt")) git = git.Where(q => (q - new Vector3(-2640, q.y, -1545)).sqrMagnitude < 700 * 700).ToList();
            foreach (Vector3 y in git)
            {
                Vector3 p = y; p.y = NHWorld.SurfaceY(p.x, p.z) + .4f; pl.Warp(p, 0); yield return new WaitForSecondsRealtime(1.7f); foreach (NHWorld.Edge e in NHWorld.Edges)
                {
                    if (e.bridge || e.cls > 4 || (e.Mid - y).sqrMagnitude > 130 * 130 || !bakti.Add(e)) continue; for (float s = 9; s < e.len - 9; s += 3.5f)
                    {
                        Vector3 m = e.At(s, out Vector3 d); metre += 3.5f; Vector3 sag = new Vector3(d.z, 0, -d.x).normalized; int sr = Mathf.Max(1, e.lanes); for (int k = 0; k < sr; k++) { Vector3 q = m + sag * ((k + .5f) / sr - .5f) * e.w * .82f; q.y = NHWorld.SurfaceY(q.x, q.z) + 1; nokta++; int n = Physics.OverlapBoxNonAlloc(q, new Vector3(.5f, .45f, .5f), c, Quaternion.LookRotation(d), ~(1 << 2), QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) { Transform t = c[i].transform; if (t.GetComponentInParent<NHVehicle>() != null || t.GetComponentInParent<NHHumanoid>() != null || t.GetComponentInParent<NHPlayer>() != null || c[i] is CharacterController || c[i].attachedRigidbody != null || t.name.StartsWith("Car") || t.name.StartsWith("Araba") || t.root.name.Contains("Trafik") || t.parent != null && t.parent.name.Contains("raf")) continue; kotu++; if (kotu < 26) Yaz("  engel " + t.name + " / " + (t.parent != null ? t.parent.name : "-") + " yol " + e.name + " sınıf " + e.cls + " şerit " + k + "/" + sr + " " + q.ToString("0")); break; } }
                    }
                }
            }
            Yaz("yol " + (metre / 1000).ToString("0.0") + " km, " + bakti.Count + " yol parçası, " + nokta + " nokta, engel " + kotu); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
