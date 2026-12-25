using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>FPS ölçümü (NHAuto "fps"): duran kalabalık yer, hızlı sürüş ve en kötü karelerin sebebi. Sonuç rapor.txt'ye yazılır.</summary>
    public static partial class NHOlcum
    {
        private const BindingFlags All = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private static T Al<T>(object o, string n) where T : class => o.GetType().GetField(n, All)?.GetValue(o) as T;
        private static readonly string Yol = Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/NHAuto/rapor.txt"));
        private static void Yaz(string s) => File.AppendAllText(Yol, System.DateTime.Now.ToString("HH:mm:ss ") + s + "\n");
        private static string S(double v, string f = "0.0") => v.ToString(f, CultureInfo.InvariantCulture);

        public static IEnumerator Kos(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHTraffic tr = Al<NHTraffic>(g, "traffic"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); at.autoWeather = false; at.raining = false; at.hour = 11;
            EditorWindow oyun = Resources.FindObjectsOfTypeAll<EditorWindow>().FirstOrDefault(w => w.GetType().Name == "GameView"); if (oyun != null) oyun.maximized = true; yield return new WaitForSecondsRealtime(1.5f);
            Yaz("ÖLÇÜM ekran " + Screen.width + "x" + Screen.height + " ayar near " + NHSettings.Near + " prop " + NHSettings.Prop + " ışık " + NHSettings.Lights + " araç " + NHSettings.Cars + " yaya " + NHSettings.Peds + " vsync " + NHSettings.VSync);
            { Vector3 w = pl.WorldPos; int cx = NHWorld.ChunkOf(w.x), cz = NHWorld.ChunkOf(w.z); string m = ""; for (int k = 0; k < 3; k++) { long a0 = System.GC.GetTotalMemory(true); System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew(); NHChunkData q = NHChunkData.BuildNear(cx, cz); long a1 = System.GC.GetTotalMemory(false); double ur = sw.Elapsed.TotalMilliseconds; q.Paketle(); m += " | üretim " + S(ur) + " ms " + S((a1 - a0) / 1048576.0) + " MB, paket " + S(sw.Elapsed.TotalMilliseconds - ur) + " ms"; q.Bosalt(); } Yaz("mahalle" + m); }
            yield return Olc("gündüz duran", 3, null, false); at.hour = 22; yield return new WaitForSecondsRealtime(1); yield return Olc("gece duran", 3, null, false); at.hour = 17;
            // Aynı yol: önce ve sonra ölçümleri karşılaştırılabilir. Takılan araba yolun ilerisine konur.
            Vector2 me = new Vector2(pl.WorldPos.x, pl.WorldPos.z); List<Vector2> rota = NHNav.Route(me, NHWorld.ToWorld(new Vector2(9.0f, 7.75f))); float uz = 0; for (int i = 1; i < rota.Count; i++) uz += (rota[i] - rota[i - 1]).magnitude; if (rota.Count < 3) { Yaz("rota yok"); EditorApplication.isPlaying = false; yield break; }
            NHVehicle car = NHVehicle.Create(NHVehicle.Kind.Car, NHModels.Sport, NHCol.Red, pl.WorldPos + Vector3.up - pl.transform.right * 7.5f, pl.Yaw, g.transform); typeof(NHPlayer).GetMethod("Enter", All).Invoke(pl, new object[] { car });
            // Araba ray üstünde gibi sabit 32 m/sn (115 km/s) ile rotayı izler: her ölçüm aynı mahalleleri aynı hızda yükler.
            float yol = 0, kalan = 0, hizMs = 32; int ri = 0; NHVehicle.Auto = Vector3.zero;
            void Sur()
            {
                float ds = hizMs * Mathf.Min(Time.deltaTime, .1f); yol += ds; kalan += ds; while (ri < rota.Count - 2 && kalan > (rota[ri + 1] - rota[ri]).magnitude) { kalan -= (rota[ri + 1] - rota[ri]).magnitude; ri++; }
                Vector2 d = rota[ri + 1] - rota[ri], q = rota[ri] + d.normalized * kalan; float yon = Mathf.LerpAngle(car.transform.eulerAngles.y, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 1 - Mathf.Exp(-6 * Time.deltaTime)); car.Park(NHWorld.Ground(q.x, q.y, .1f), yon); car.vel = new Vector3(d.x, 0, d.y).normalized * hizMs;
            }
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime) { Sur(); yield return null; }
            yield return Olc("hızlı sürüş", 20, Sur, false); Yaz("   gidilen " + S(yol, "0") + " m / rota " + S(uz, "0") + " m"); hizMs = 50; yield return Olc("180 km/s sürüş, sebep", 10, Sur, true); Yaz("   gidilen " + S(yol, "0") + " m, konum " + pl.WorldPos); if (oyun != null) oyun.maximized = false;
            NHVehicle.Auto = null; Yaz("OLCUM BITTI"); EditorApplication.isPlaying = false;
        }

        private static void Cek(string n) => ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(Yol), n + ".png"));
        /// <summary>NHAuto "duzelt": hızlı düzeltmelerin denetimi (park arabası, dükkân zemini, Defne, konuşan-model uyumu, yoldaki eşya).</summary>
        public static IEnumerator Duzelt(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); NHStreamer st = Al<NHStreamer>(g, "streamer"); NHTraffic tr = Al<NHTraffic>(g, "traffic"); at.autoWeather = false; at.raining = false; at.hour = 12; Camera cam = Camera.main;
            IEnumerator Git(Vector3 w) { typeof(NeonHorizonGame).GetMethod("Travel", All).Invoke(g, new object[] { w }); float t = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(.4f); while (Time.realtimeSinceStartup - t < 6 && !st.ReadyAt(w)) yield return null; yield return new WaitForSecondsRealtime(1.2f); }
            IEnumerator Foto(string ad, Vector3 nere, Vector3 bak) { Camera k = new GameObject("k").AddComponent<Camera>(); k.CopyFrom(cam); k.depth = 60; k.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; k.fieldOfView = 65; k.transform.SetPositionAndRotation(nere, Quaternion.LookRotation(bak - nere)); yield return new WaitForSecondsRealtime(.4f); Cek(ad); yield return new WaitForSecondsRealtime(.3f); Object.Destroy(k.gameObject); }
            Yaz("yoldan kalkan blok " + NHWorld.YoldanKalkan + ", kalan " + string.Join(" ", NHWorld.Decors.GroupBy(d => d.kind).OrderBy(x => x.Key).Select(x => "tür" + x.Key + "=" + x.Count())));
            // Konuşan-model tablosu
            int[] sokak = Enumerable.Range(0, 200).Select(NHModels.Street).Distinct().OrderBy(x => x).ToArray(); Yaz("sokak modelleri " + sokak.Length + "; yayada karşılığı olmayan konuşan: " + string.Join(", ", NHKim.Adlar.Where(a => !sokak.Any(m => NHKim.Uygun(a, m))))); int yan = 0; foreach (int m in sokak) for (int k = 0; k < 60; k++) { NHKim.Su = m; NHDugum d = NHDefne.Graf.Giris("sokak", Bag(), NHDefne.Durum); if (d != null && !NHKim.Uygun(d.Kisi, m)) yan++; } NHKim.Su = -1; Yaz("uyumsuz konuşma " + yan + " / " + sokak.Length * 60);
            // Kerem'in daveti
            { NHDefne d = GameObject.Find("Defne_ve_Telefon").GetComponent<NHDefne>(); NHMap mp = Al<NHMap>(g, "map"); int tan = NHDefne.Durum.Al("def_tanis"), ok0 = NHTelefon.Okunmamis; mp.ClearTarget(); NHDefne.Durum.Yaz("def_tanis", 0); typeof(NHDefne).GetField("davet", All).SetValue(d, false); typeof(NHDefne).GetField("davetT", All).SetValue(d, .2f); yield return new WaitForSecondsRealtime(2); Yaz("davet: hedef " + mp.HasTarget + " uzaklık " + S((mp.Target - new Vector2(NHDefne.Yer.x, NHDefne.Yer.z)).magnitude) + " m, okunmamış " + ok0 + " -> " + NHTelefon.Okunmamis + ", serbest " + !pl.Frozen); Cek("d_davet"); yield return new WaitForSecondsRealtime(.3f); NHDefne.Durum.Yaz("def_tanis", tan); }
            // Dükkân zeminleri
            string bat = ""; int mek = 0; foreach (NHVenues.Venue v in NHVenues.All) { if (v.free) continue; mek++; float taban = NHWorld.HeightAt(v.c.x, v.c.y) + .26f, en = -99; Quaternion q = Quaternion.Euler(0, v.yaw, 0); for (float x = -.75f; x <= .76f; x += .125f) for (float z = -.75f; z <= .76f; z += .125f) { Vector3 w = q * new Vector3(x * v.half.x, 0, z * v.half.y); en = Mathf.Max(en, NHWorld.HeightAt(v.c.x + w.x, v.c.y + w.z) - taban); } if (en > .05f) bat += " " + v.name + " +" + S(en); } Yaz("mekân " + mek + ", içine toprak giren:" + (bat == "" ? " yok" : bat));
            foreach (string ad in new[] { "Silah Dünyası Kadıköy", "Silah Dünyası Ümraniye" }) { NHVenues.Venue v = NHVenues.All.First(x => x.name == ad); Quaternion q = Quaternion.Euler(0, v.yaw, 0); Vector3 o = new Vector3(v.c.x, NHWorld.HeightAt(v.c.x, v.c.y) + .26f, v.c.y); yield return Git(o + q * new Vector3(0, .3f, -24)); yield return Foto(ad.EndsWith("Kadıköy") ? "d_silah1" : "d_silah2", o + q * new Vector3(4, 2.2f, -27.5f), o + q * new Vector3(-1, 1.2f, -17)); if (ad.EndsWith("Kadıköy")) yield return Foto("d_silah_dis", o + q * new Vector3(9, 4, -50), o + q * new Vector3(0, 2, -22)); }
            // Defne
            yield return Git(NHDefne.Yer + Vector3.right * 2); GameObject df = GameObject.Find("Defne_ve_Telefon"); Yaz("Defne 12.00 görünür " + Al<NHHumanoid>(df.GetComponent<NHDefne>(), "govde").gameObject.activeSelf + " yer " + NHDefne.Yer + " ipucu " + NHDefne.Yakin(NHDefne.Yer + Vector3.right, out string ip) + " " + ip); Transform dt = Al<NHHumanoid>(df.GetComponent<NHDefne>(), "govde").transform; pl.Warp(NHDefne.Yer - dt.right * 5, 0); yield return new WaitForSecondsRealtime(.8f); yield return Foto("d_defne", dt.position + dt.forward * 2.6f + Vector3.up * 1.5f, dt.position + Vector3.up * 1.1f);
            // Park hâlindeki araba
            Vector3 me = pl.WorldPos; NHPark a = null; float en2 = 1e9f; foreach (object n in Al<IDictionary>(st, "near").Values) { List<NHPark> l = Al<List<NHPark>>(n, "parks"); if (l == null) continue; foreach (NHPark q in l) { float d = (q.p - me).sqrMagnitude; if (d < en2) { en2 = d; a = q; } } }
            if (a == null) Yaz("park arabası yok"); else
            {
                Vector3 yan2 = a.p + a.q * new Vector3(2.2f, .3f, 0); pl.Warp(yan2, 0); yield return new WaitForSecondsRealtime(.6f); int kutu = Physics.OverlapSphere(a.p + Vector3.up, .6f).Count(c => c.name == "Park"); yield return Foto("d_park1", a.p + a.q * new Vector3(5, 3, 5), a.p); NHPark bul = st.YakinPark(pl.WorldPos, 1.6f); Yaz("park arabası parça " + a.parca.Count + " kutu " + kutu + " bulundu " + (bul == a) + " istem '" + pl.Prompt + "'");
                if (bul != null) { NHVehicle v = st.ParkAl(bul, pl.transform.parent); typeof(NHPlayer).GetMethod("Enter", All).Invoke(pl, new object[] { v }); Vector3 b0 = v.transform.position; NHVehicle.Auto = new Vector3(0, 1, 0); yield return new WaitForSecondsRealtime(1.6f); NHVehicle.Auto = null; Yaz("alındı, sürülen " + S((v.transform.position - b0).magnitude) + " m, eski yerde kutu " + Physics.OverlapSphere(bul.p + Vector3.up, .6f).Count(c => c.name == "Park")); yield return Foto("d_park2", bul.p + bul.q * new Vector3(5, 3, 5), bul.p); }
            }
            Yaz("OLCUM BITTI"); EditorApplication.isPlaying = false;
        }
        private static INHBaglam Bag() => (INHBaglam)typeof(NHDefne).GetField("bag", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);

        /// <summary>NHAuto "yerler": semt semt duran FPS; gündüz açık, gece yağmurlu. Her yerde dört yöne bakılır.</summary>
        public static IEnumerator Yerler(NeonHorizonGame g)
        {
            NHPlayer pl = Al<NHPlayer>(g, "player"); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); NHStreamer st = Al<NHStreamer>(g, "streamer"); at.autoWeather = false; EditorWindow oyun = Resources.FindObjectsOfTypeAll<EditorWindow>().FirstOrDefault(w => w.GetType().Name == "GameView"); if (oyun != null) oyun.maximized = true; yield return null;
            HashSet<string> gor = new HashSet<string>(); List<Vector2> yer = new List<Vector2>(); foreach (string ad in new[] { "KADIKÖY", "FİKİRTEPE", "ATAŞEHİR", "ÜMRANİYE", "ÇAMLICA" })
            {   // Semtin bina yoğunluğu en yüksek mahallesi
                int en = -1, eb = 0; for (int z = 1; z < NHWorld.Chunks - 1; z++) for (int x = 1; x < NHWorld.Chunks - 1; x++) { float wx = (x + .5f) * NHWorld.ChunkSize - NHWorld.Half, wz = (z + .5f) * NHWorld.ChunkSize - NHWorld.Half; if (!NHWorld.DistrictName(new Vector3(wx, 0, wz)).ToUpper(new CultureInfo("tr-TR")).Contains(ad)) continue; int c = z * NHWorld.Chunks + x, n = NHWorld.Bld0[c + 1] - NHWorld.Bld0[c]; if (n > eb) { eb = n; en = c; } }
                if (en < 0) { Yaz("yer yok: " + ad); continue; } Vector2 m = new Vector2((en % NHWorld.Chunks + .5f) * NHWorld.ChunkSize - NHWorld.Half, (en / NHWorld.Chunks + .5f) * NHWorld.ChunkSize - NHWorld.Half); Vector3 sp = NeonHorizonGame.SpawnPoint(m, out float yaw);
                typeof(NeonHorizonGame).GetMethod("Travel", All).Invoke(g, new object[] { sp }); float t0 = Time.realtimeSinceStartup; yield return new WaitForSecondsRealtime(.3f); while (Time.realtimeSinceStartup - t0 < 7 && (st.Loaded < 25 || Al<ICollection>(st, "pending")?.Count > 0)) yield return null; yield return new WaitForSecondsRealtime(.6f);
                for (int gece = 0; gece < 2; gece++)
                {
                    at.hour = gece > 0 ? 22 : 12; at.raining = gece > 0; foreach (string f in new[] { "rain", "wet" }) typeof(NHAtmosphere).GetField(f, All)?.SetValue(at, (float)gece); yield return new WaitForSecondsRealtime(.4f); float b0 = Time.realtimeSinceStartup; Vector3 k = pl.WorldPos;
                    yield return Olc(ad + (gece > 0 ? " gece yağmur" : " gündüz"), 1.6f, () => pl.Warp(k, yaw + Mathf.Floor((Time.realtimeSinceStartup - b0) / .4f) * 90), false);
                }
            }
            if (oyun != null) oyun.maximized = false; Yaz("OLCUM BITTI"); EditorApplication.isPlaying = false;
        }

        private static IEnumerator Olc(string ad, float sure, System.Action kare, bool sebep)
        {
            List<float> ms = new List<float>(4096); double gpu = 0, cpu = 0; int gn = 0; FrameTiming[] ft = new FrameTiming[1]; int gc0 = System.GC.CollectionCount(0); double by0 = NHPaket.BuyumeMB;
            using ProfilerRecorder dc = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"), tri = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"), sp = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count"), al = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            double ds = 0, ts = 0, ss = 0, als = 0; if (sebep) { ProfilerDriver.ClearAllFrames(); ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true; }
            Dictionary<string, float[]> top = new Dictionary<string, float[]>(); int islenen = -1; List<(float, string)> kotu = new List<(float, string)>(); float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < sure)
            {
                kare?.Invoke(); FrameTimingManager.CaptureFrameTimings(); yield return null;
                ms.Add(Time.unscaledDeltaTime * 1000); if (FrameTimingManager.GetLatestTimings(1, ft) > 0) { gpu += ft[0].gpuFrameTime; cpu += ft[0].cpuMainThreadFrameTime; gn++; }
                ds += dc.LastValue; ts += tri.LastValue; ss += sp.LastValue; als += al.LastValue;
            }
            float[] o = ms.OrderBy(x => x).ToArray(); int n = o.Length; if (n < 5) { Yaz("-- " + ad + ": kare yok"); yield break; } float P(double q) => o[Mathf.Min(n - 1, (int)(n * q))];
            Yaz("-- " + ad + (sebep ? " (profil açık, sayılar ağır)" : "") + ": FPS ort " + S(1000 / o.Average(), "0") + " | ms orta " + S(P(.5)) + " %95 " + S(P(.95)) + " %99 " + S(P(.99)) + " en kötü " + S(o[n - 1]) + " | >16,7ms %" + S(100.0 * o.Count(x => x > 16.7f) / n) + " >33ms " + o.Count(x => x > 33.3f) + " kare | CPU " + S(cpu / Mathf.Max(1, gn)) + " GPU " + S(gpu / Mathf.Max(1, gn)) + " | çizim " + S(ds / n, "0") + " setpass " + S(ss / n, "0") + " üçgen " + S(ts / n / 1e6, "0.00") + "M | çöp " + S(als / n / 1024) + " KB/kare, GC " + (System.GC.CollectionCount(0) - gc0) + ", toplam " + S(als / 1048576) + " MB, liste büyümesi " + S(NHPaket.BuyumeMB - by0) + " MB, havuz " + S(NHPaket.HavuzMB) + " MB");
            if (!sebep) yield break; ProfilerDriver.enabled = false; yield return null;
            int f0 = Mathf.Max(ProfilerDriver.firstFrameIndex, 0), f1 = ProfilerDriver.lastFrameIndex; int say = 0;
            for (int f = f0; f <= f1; f++)
            {
                using HierarchyFrameDataView v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnSelfTime, false);
                if (v == null || !v.valid) continue; say++; Dictionary<string, float> k = new Dictionary<string, float>(); Gez(v, v.GetRootItemID(), k); foreach (KeyValuePair<string, float> q in k) { if (!top.TryGetValue(q.Key, out float[] a)) top[q.Key] = a = new float[2]; a[0] += q.Value; a[1] = Mathf.Max(a[1], q.Value); }
                kotu.Add((v.frameTimeMs, string.Join(", ", k.OrderByDescending(x => x.Value).Take(7).Select(x => x.Key + " " + S(x.Value)))));
            }
            for (int f = f0; f <= f1; f++) for (int th = 1; th < 200; th++) { using RawFrameDataView w = ProfilerDriver.GetRawFrameDataView(f, th); if (w == null || !w.valid) break; if (w.threadGroupName != "NH") continue; int gid = w.GetMarkerId("GC.Alloc"); if (gid == FrameDataView.invalidMarkerId) continue; string ust = "?"; for (int s = 0; s < w.sampleCount; s++) { if (w.GetSampleMarkerId(s) != gid) { if (w.GetSampleChildrenCount(s) > 0) ust = "[arka] " + w.GetSampleName(s); continue; } long by = w.GetSampleMetadataAsLong(s, 0); string us = ust + (by >= 1 << 20 ? " [>1MB]" : by >= 1 << 16 ? " [>64K]" : by >= 1 << 10 ? " [>1K]" : " [küçük]"); cop.TryGetValue(us, out float ge); cop[us] = ge + by; } }
            if (say == 0) { Yaz("   profil karesi yok"); yield break; }
            StringBuilder b = new StringBuilder("   profil " + say + " kare, ortalama öz süre (ms / en yüksek):\n"); foreach (KeyValuePair<string, float[]> q in top.OrderByDescending(x => x.Value[0]).Take(28)) b.Append("      ").Append(q.Key).Append("  ").Append(S(q.Value[0] / say, "0.00")).Append(" / ").Append(S(q.Value[1])).Append('\n');
            b.Append("   en kötü kareler:\n"); foreach ((float, string) q in kotu.OrderByDescending(x => x.Item1).Take(8)) b.Append("      ").Append(S(q.Item1)).Append(" ms: ").Append(q.Item2).Append('\n'); b.Append("   çöp (KB/kare, ana iş parçacığı):\n"); foreach (KeyValuePair<string, float> q in cop.OrderByDescending(x => x.Value).Take(14)) b.Append("      ").Append(q.Key).Append("  ").Append(S(q.Value / say / 1024, "0.0")).Append('\n'); cop.Clear(); Yaz(b.ToString());
        }
        private static readonly Dictionary<string, float> cop = new Dictionary<string, float>();
        private static void Gez(HierarchyFrameDataView v, int id, Dictionary<string, float> k)
        {
            List<int> c = new List<int>(); v.GetItemChildren(id, c);
            foreach (int i in c) { string ad = v.GetItemName(i); if (ad == "EditorLoop") continue; float t = v.GetItemColumnDataAsFloat(i, HierarchyFrameDataView.columnSelfTime); k.TryGetValue(ad, out float e); k[ad] = e + t; float g = v.GetItemColumnDataAsFloat(i, HierarchyFrameDataView.columnGcMemory); if (g > 0) { List<int> d = new List<int>(); v.GetItemChildren(i, d); foreach (int j in d) if (v.GetItemName(j) != "GC.Alloc") g -= v.GetItemColumnDataAsFloat(j, HierarchyFrameDataView.columnGcMemory); if (g > 0 && ad != "GC.Alloc") { cop.TryGetValue(ad, out float ge); cop[ad] = ge + g; } } Gez(v, i, k); }
        }
    }
}
