using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    public static partial class NHOlcum
    {
        /// <summary>Çamlıca'nın geniş yolunda üçgenler nereden geliyor, hangisi kapanınca kaç FPS kazanılıyor.</summary>
        public static IEnumerator CamFps(NeonHorizonGame g)
        {
            typeof(NHSave).GetField("kilit", All | System.Reflection.BindingFlags.Static).SetValue(null, true); QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); NHStreamer st = Al<NHStreamer>(g, "streamer"); at.autoWeather = false; at.raining = false; at.hour = 12;
            int en = -1, eb = 0; for (int z = 1; z < NHWorld.Chunks - 1; z++) for (int x = 1; x < NHWorld.Chunks - 1; x++) { float wx = (x + .5f) * NHWorld.ChunkSize - NHWorld.Half, wz = (z + .5f) * NHWorld.ChunkSize - NHWorld.Half; if (!NHWorld.DistrictName(new Vector3(wx, 0, wz)).ToUpper(new System.Globalization.CultureInfo("tr-TR")).Contains("ÇAMLICA")) continue; int c = z * NHWorld.Chunks + x, n = NHWorld.Bld0[c + 1] - NHWorld.Bld0[c]; if (n > eb) { eb = n; en = c; } }
            Vector2 m = new Vector2((en % NHWorld.Chunks + .5f) * NHWorld.ChunkSize - NHWorld.Half, (en / NHWorld.Chunks + .5f) * NHWorld.ChunkSize - NHWorld.Half); Vector3 sp = NeonHorizonGame.SpawnPoint(m, out float yaw0); typeof(NeonHorizonGame).GetMethod("Travel", All).Invoke(g, new object[] { sp }); float t0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(.3f);
            while (Time.realtimeSinceStartup - t0 < 9 && (st.Loaded < 25 || Al<ICollection>(st, "pending")?.Count > 0)) yield return null; yield return new WaitForSecondsRealtime(3);
            float ms = 0; long uc = 0; int cz = 0; IEnumerator Olc(float sn) { yield return null; yield return null; int k = 0; float a = Time.realtimeSinceStartup; uc = 0; while (Time.realtimeSinceStartup - a < sn) { uc += UnityEditor.UnityStats.triangles; cz = UnityEditor.UnityStats.drawCalls; k++; yield return null; } ms = (Time.realtimeSinceStartup - a) * 1000 / k; uc /= k; }
            NHWorld.Edge gy = NHWorld.Edges.Where(q => !q.bridge && !NHYol.Otoban(q) && q.lanes >= 2 && q.len > 90 && NHWorld.DistrictName(q.Mid).ToUpper(new System.Globalization.CultureInfo("tr-TR")).Contains("ÇAMLICA")).OrderByDescending(q => q.w).FirstOrDefault();
            if (gy != null)
            {
                Vector3 c = gy.At(gy.len * .5f, out Vector3 yd); c += new Vector3(yd.z, 0, -yd.x).normalized * (gy.w * .5f + 1.2f); c.y = NHWorld.SurfaceY(c.x, c.z) + .2f; typeof(NeonHorizonGame).GetMethod("Travel", All).Invoke(g, new object[] { c }); t0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(.3f); while (Time.realtimeSinceStartup - t0 < 9 && (st.Loaded < 25 || Al<ICollection>(st, "pending")?.Count > 0)) yield return null; yield return new WaitForSecondsRealtime(3);
                float yy = Mathf.Atan2(yd.x, yd.z) * Mathf.Rad2Deg; for (int i = 0; i < 4; i++) { pl.Warp(c, yy + i * 90); yield return new WaitForSecondsRealtime(.6f); yield return Olc(.8f); Yaz("geniş yol " + gy.name + " en " + gy.w.ToString("0") + " yön " + i * 90 + ": " + (1000 / ms).ToString("0") + " FPS, " + (uc / 1e6f).ToString("0.0") + " milyon üçgen, çizim " + cz); if (i == 0) Foto("camyol"); }
                typeof(NeonHorizonGame).GetMethod("Travel", All).Invoke(g, new object[] { sp }); t0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(.3f); while (Time.realtimeSinceStartup - t0 < 9 && (st.Loaded < 25 || Al<ICollection>(st, "pending")?.Count > 0)) yield return null; yield return new WaitForSecondsRealtime(3);
            }
            float ky = 0, kms = 0; for (int i = 0; i < 4; i++) { pl.Warp(sp, yaw0 + i * 90); yield return new WaitForSecondsRealtime(.6f); yield return Olc(.7f); Yaz("yön " + i * 90 + ": " + (1000 / ms).ToString("0") + " FPS, " + (uc / 1e6f).ToString("0.0") + " milyon üçgen, çizim " + cz); if (ms > kms) { kms = ms; ky = yaw0 + i * 90; } } pl.Warp(sp, ky); yield return new WaitForSecondsRealtime(1); Foto("camfps");
            string Tur(Renderer r) { if (r.GetComponentInParent<NHRig>() != null) return "insan"; if (r.GetComponentInParent<NHVehicle>() != null) return "araç"; Transform t = r.transform; string ad = new string(t.name.Where(char.IsLetter).ToArray()); Transform u = t.parent; return (u != null ? new string(u.name.Where(char.IsLetter).ToArray()) + "/" : "") + ad; }
            Dictionary<string, (long u, int n, List<Renderer> l)> gr = new Dictionary<string, (long, int, List<Renderer>)>(); foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.isVisible) continue; Mesh q = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent(out MeshFilter mf) ? mf.sharedMesh : null; if (q == null) continue; long k = 0; for (int i = 0; i < q.subMeshCount; i++) k += q.GetIndexCount(i) / 3; string ad = Tur(r); if (!gr.TryGetValue(ad, out var v)) v = (0, 0, new List<Renderer>()); v.l.Add(r); gr[ad] = (v.u + k, v.n + 1, v.l);
            }
            yield return Olc(1); float b0 = ms; long u0 = uc; int c0 = cz; Yaz("hepsi " + b0.ToString("0.0") + " ms, " + (u0 / 1e6f).ToString("0.00") + " milyon, çizim " + c0);
            foreach (var kv in gr.OrderByDescending(x => x.Value.u).Take(12).Concat(gr.OrderByDescending(x => x.Value.n).Take(12)).Distinct()) { foreach (Renderer r in kv.Value.l) if (r != null) r.forceRenderingOff = true; yield return Olc(.6f); Yaz(kv.Key + ": " + kv.Value.n + " parça, ağda " + (kv.Value.u / 1e3f).ToString("0") + " bin, çizim -" + (c0 - cz) + ", kapanınca -" + ((u0 - uc) / 1e6f).ToString("0.00") + " milyon, " + (b0 - ms).ToString("+0.0;-0.0") + " ms"); foreach (Renderer r in kv.Value.l) if (r != null) r.forceRenderingOff = false; }
            Light gun = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.type == LightType.Directional && l.enabled && l.shadows != LightShadows.None).OrderByDescending(l => l.intensity).FirstOrDefault(); if (gun != null) { LightShadows e = gun.shadows; gun.shadows = LightShadows.None; yield return Olc(.8f); Yaz("güneş gölgesi kapanınca -" + ((u0 - uc) / 1e6f).ToString("0.00") + " milyon, " + (b0 - ms).ToString("+0.0;-0.0") + " ms"); gun.shadows = e; }
            foreach (float f in new[] { .5f, .7f }) { float e = QualitySettings.lodBias; QualitySettings.lodBias = e * f; yield return new WaitForSecondsRealtime(.5f); yield return Olc(.8f); Yaz("LOD mesafesi ×" + f + ": -" + ((u0 - uc) / 1e6f).ToString("0.00") + " milyon, " + (b0 - ms).ToString("+0.0;-0.0") + " ms"); QualitySettings.lodBias = e; }
            Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
