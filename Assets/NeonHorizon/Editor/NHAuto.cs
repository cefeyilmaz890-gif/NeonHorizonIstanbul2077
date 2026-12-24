using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NeonHorizon.EditorTools
{
    /// <summary>
    /// Tıklamadan test aracı. Library/NHAuto/cmd.txt dosyasına "refresh", "setup" veya "test" yazılınca çalışır,
    /// sonucu Library/NHAuto/rapor.txt dosyasına ve ekran görüntülerine yazar. Build'e girmez.
    /// </summary>
    [InitializeOnLoad]
    public static class NHAuto
    {
        private static readonly string Dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Library/NHAuto"));
        private const string On = "NHAuto_on", Save = "NHAuto_save", Had = "NHAuto_had", T0 = "NHAuto_t0";
        private static double next, mark; private static int step, frames, spot; private static float worst;
        private static readonly HashSet<string> seen = new HashSet<string>();
        private static readonly string[] Spots = { "iskele", "umraniye", "caddebostan", "bayrak", "tekne", "sohbet" };

        static NHAuto()
        {
            Directory.CreateDirectory(Dir); EditorApplication.update += Tick;
            Application.logMessageReceived += OnLog; EditorApplication.playModeStateChanged += OnPlay;
        }

        private static void Log(string s) => File.AppendAllText(Path.Combine(Dir, "rapor.txt"), DateTime.Now.ToString("HH:mm:ss ") + s + "\n");

        private static void OnLog(string m, string st, LogType t)
        {
            if (!SessionState.GetBool(On, false) || t == LogType.Log || !seen.Add(m) || seen.Count > 40) return;
            Log("[" + t + "] " + m + (t == LogType.Exception || t == LogType.Error ? "\n" + st : ""));
        }

        private static void OnPlay(PlayModeStateChange c)
        {
            if (c == PlayModeStateChange.ExitingPlayMode) NHVehicle.Auto = null; if (c != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(On, false)) return;
            // Oyuncunun kaydı testten önceki hâline döner.
            if (SessionState.GetBool(Had, false)) PlayerPrefs.SetString("NH_save", SessionState.GetString(Save, "")); else PlayerPrefs.DeleteKey("NH_save");
            PlayerPrefs.SetInt("NH_yuva", SessionState.GetInt("NHAuto_yuva", 0)); string es = SessionState.GetString("NHAuto_eski", ""); if (es.Length > 2) PlayerPrefs.SetString("NH_save_eski", es); else PlayerPrefs.DeleteKey("NH_save_eski"); PlayerPrefs.Save(); SessionState.SetBool(On, false); Log("BITTI");
        }

        private static void Tick()
        {
            if (EditorApplication.isPlaying) { if (!SessionState.GetBool(On, false)) return; string dur = Path.Combine(Dir, "dur.txt"); if (File.Exists(dur)) { File.Delete(dur); Log("DURDURULDU"); EditorApplication.isPlaying = false; return; } Test(); return; }
            if (EditorApplication.timeSinceStartup < next || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
            next = EditorApplication.timeSinceStartup + 1; string f = Path.Combine(Dir, "cmd.txt"); if (!File.Exists(f)) return;
            string cmd = File.ReadAllText(f).Trim(); File.Delete(f);
            try
            {
                if (cmd == "refresh") { Log("refresh"); AssetDatabase.Refresh(); }
                else if (cmd == "animaktar") { Log(NHKarakter.EkAnimasyon()); Log("ANIM HAZIR"); }
                else if (cmd == "probe") { File.WriteAllText(Path.Combine(Dir, "probe.txt"), NHKarakter.Build()); Log("PROBE"); }
                else if (cmd == "gemiaktar") { Log(NHIcAktar.Gemi() + "\nGEMI HAZIR"); }
                else if (cmd == "icaktar") { Log(NHIcAktar.Run() + "\nICAKTAR HAZIR"); }
                else if (cmd == "doku") { Log(NHBlenderAktar.Import() + "\nDOKU HAZIR"); }
                else if (cmd == "blender") { Log(NHBlenderAktar.Run() + "AKTARILDI"); }
                else if (cmd == "gercek") { Log(NHBlenderAktar.Real() + "\nGERCEK HAZIR"); }
                else if (cmd == "urp") { NHSetup.Urp(); Log("URP HAZIR"); }
                else if (cmd == "insan") { Log(NHKarakter.People().Trim()); Log("INSANLAR HAZIR"); }
                else if (cmd == "kalabalik") { Crowd(); Log("KALABALIK"); }
                else if (cmd == "portre") { Portrait(); Log("PORTRE"); }
                else if (cmd == "setup") { KeepOpenScene(); NHSetup.BuildScene(); Log("SAHNE KURULDU: " + SceneManager.GetActiveScene().path); }
                else if (cmd == "fps" || cmd == "yerler" || cmd == "duzelt" || cmd == "yon" || cmd == "ic" || cmd == "gemi" || cmd == "anim" || cmd == "oda" || cmd == "yapi" || cmd == "defne" || cmd == "tekne" || cmd == "test" || cmd == "isik" || cmd == "surus" || cmd == "sokak" || cmd == "tus" || cmd == "egil" || cmd == "yeni" || cmd == "gez" || cmd == "polis" || cmd == "olay")
                {
                    KeepOpenScene(); SessionState.SetInt("NHAuto_yuva", PlayerPrefs.GetInt("NH_yuva", 0)); PlayerPrefs.SetInt("NH_yuva", 0); SessionState.SetBool(Had, PlayerPrefs.HasKey("NH_save")); SessionState.SetString(Save, PlayerPrefs.GetString("NH_save", "")); SessionState.SetString("NHAuto_eski", PlayerPrefs.GetString("NH_save_eski", ""));
                    SessionState.SetFloat(T0, (float)EditorApplication.timeSinceStartup); SessionState.SetBool(On, true); SessionState.SetBool("NHAuto_fps", cmd == "fps" || cmd == "yerler" || cmd == "duzelt" || cmd == "yon" || cmd == "ic" || cmd == "gemi" || cmd == "anim" || cmd == "oda" || cmd == "yapi" || cmd == "defne" || cmd == "tekne"); SessionState.SetString("NHAuto_kos", cmd); SessionState.SetBool("NHAuto_duzelt", cmd == "duzelt"); SessionState.SetBool("NHAuto_yerler", cmd == "yerler"); SessionState.SetBool("NHAuto_isik", cmd == "isik"); SessionState.SetBool("NHAuto_sokak", cmd == "sokak"); SessionState.SetBool("NHAuto_tus", cmd == "tus"); SessionState.SetBool("NHAuto_egil", cmd == "egil"); SessionState.SetBool("NHAuto_yeni", cmd == "yeni"); SessionState.SetBool("NHAuto_gez", cmd == "gez"); SessionState.SetBool("NHAuto_polis", cmd == "polis"); SessionState.SetBool("NHAuto_olay", cmd == "olay"); if (cmd == "tus") NHVehicle.Auto = Vector3.zero; SessionState.SetBool("NHAuto_surus", cmd == "surus"); step = lum = spot = 0; mark = 0; seen.Clear(); Log("TEST BASLADI"); EditorApplication.isPlaying = true;
                }
            }
            catch (Exception e) { Log("HATA " + e); }
        }

        /// <summary>Kaydedilmemiş açık sahneyi atmaz, dosyaya yazar.</summary>
        private static void KeepOpenScene()
        {
            Scene s = SceneManager.GetActiveScene(); if (!s.isDirty) return;
            string p = string.IsNullOrEmpty(s.path) ? AssetDatabase.GenerateUniqueAssetPath("Assets/Scenes/Yedek_AcikSahne.unity") : s.path;
            EditorSceneManager.SaveScene(s, p); Log("Açık sahne kaydedildi: " + p);
        }

        /// <summary>Bütün diyalogları rastgele seçimlerle sonuna kadar gezer, balık tutmayı ve büfeleri dener.</summary>
        private static void SelfTest(NHSocial s, NHPlayer pl)
        {
            const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic; Type T = typeof(NHSocial); System.Random rnd = new System.Random(7); int runs = 0, picks = 0, stuck = 0, bad = 0; MethodInfo pick = T.GetMethod("Pick", F), close = T.GetMethod("Close", F); object kerem = T.GetField("kerem", F).GetValue(s), lara = T.GetField("lara", F).GetValue(s); System.Collections.IList opts = (System.Collections.IList)T.GetField("opts", F).GetValue(s);
            void Run(string m, params object[] a) { for (int k = 0; k < 40; k++) try { runs++; T.GetMethod(m, F, null, Array.ConvertAll(a, x => x.GetType()), null).Invoke(s, a); int q = 0; while (s.Open && q++ < 25) { picks++; pick.Invoke(s, new object[] { rnd.Next(opts.Count) }); } if (s.Open) { stuck++; close.Invoke(s, null); } } catch (Exception e) { bad++; Log("HATA " + m + ": " + (e.InnerException ?? e)); break; } }
            if (s.Open) close.Invoke(s, null); Run("Phone"); Run("Kiosk"); Run("FishFood"); Run("Boat"); Run("Sit"); Run("Street", -1); for (int i = 0; i < 7; i++) Run("Events", i); foreach (object f in new[] { kerem, lara }) { Run("Chat", f, false); for (int i = 0; i < 5; i++) { NHSave.Earn(50000); Run("Hang", f, i); } }
            for (int i = 0; i < 60; i++) { T.GetMethod("Fish", F).Invoke(s, null); T.GetField("fishState", F).SetValue(s, 2); T.GetMethod("Pull", F).Invoke(s, null); }
            int ks = 0; foreach (Vector3 k in Get<NHStreamer>(s, "streamer").Kiosks()) ks++; Log("Sosyal test: " + runs + " konuşma, " + picks + " seçim, takılan " + stuck + ", hata " + bad + ", yakındaki büfe " + ks + ", donuk " + pl.Frozen + ", ilişki K" + NHSave.Kerem + " L" + NHSave.Lara);
        }
        /// <summary>Bütün insanları yürürken, dururken ve yakından çizer (insan0..3.png).</summary>
        private static void Crowd()
        {
            GameObject root = new GameObject("NHKalabalik") { hideFlags = HideFlags.HideAndDontSave }; root.transform.position = new Vector3(0, -3000, 0); List<string> ad = new List<string>(); for (int i = 1; i < 44; i++) if (Resources.Load<GameObject>("NeonHorizon/Npc/N" + i) != null) ad.Add("Npc/N" + i); ad.Add("Chr_Ceyhun"); ad.Add("Chr_Kerem"); ad.Add("Chr_Lara"); string[] kl = { "dur", "yuru", "dur", "kos" };
            for (int i = 0; i < ad.Count; i++) { GameObject g = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("NeonHorizon/" + ad[i]), root.transform); g.transform.localPosition = new Vector3(i % 15 * .85f, 0, i / 15 * 30); g.transform.localRotation = Quaternion.Euler(0, 155, 0); NHRig r = g.GetComponent<NHRig>(); LODGroup lg = g.GetComponent<LODGroup>(); if (lg != null) lg.ForceLOD(0); if (ad[i] == "Chr_Lara") continue; string k = kl[i % 4]; if (k != "dur" && r.anim != null && r.anim.runtimeAnimatorController != null) k += r.anim.runtimeAnimatorController.name == "Kadin" ? "_k" : "_e"; if (r.anim == null || r.anim.runtimeAnimatorController == null) { Log("HATA denetleyicisiz " + ad[i]); continue; } AnimationClip c = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/NeonHorizon/Karakter/Insan/Anim/" + k + ".anim"); c.SampleAnimation(r.anim.gameObject, i * .137f % c.length); Transform h = g.GetComponentsInChildren<Transform>().First(t => t.name.EndsWith(":Hips")); h.localPosition *= r.hipK; }
            Light l = new GameObject("l") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Light>(); l.transform.SetParent(root.transform); l.type = LightType.Directional; l.intensity = 2.2f; l.shadows = LightShadows.Soft; l.transform.rotation = Quaternion.Euler(35, 30, 0); GameObject yer = GameObject.CreatePrimitive(PrimitiveType.Cube); yer.hideFlags = HideFlags.HideAndDontSave; yer.transform.SetParent(root.transform); yer.transform.localPosition = new Vector3(6, -.05f, 45); yer.transform.localScale = new Vector3(40, .1f, 110);
            Camera cam = new GameObject("c") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Camera>(); cam.transform.SetParent(root.transform); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.45f, .5f, .56f); cam.farClipPlane = 22; cam.nearClipPlane = .1f;
            void Snap(string n, Vector3 p, float fov, int W, int H) { cam.transform.localPosition = p; cam.fieldOfView = fov; RenderTexture rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; Texture2D t = new Texture2D(W, H, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0); File.WriteAllBytes(Path.Combine(Dir, n + ".png"), t.EncodeToPNG()); cam.targetTexture = null; RenderTexture.active = null; }
            for (int q = 0; q < 3; q++) { Snap("insan" + q, new Vector3(5.95f, 1.0f, q * 30 - 9), 14.5f, 1900, 340); Snap("insanyuz" + q, new Vector3(1.7f, 1.62f, q * 30 - 3.2f), 9, 1900, 460); } UnityEngine.Object.DestroyImmediate(root);
        }

        /// <summary>Üç karakteri yan yana çizip portre.png yazar.</summary>
        private static void Portrait()
        {
            GameObject root = new GameObject("NHPortre") { hideFlags = HideFlags.HideAndDontSave }; root.transform.position = new Vector3(0, -3000, 0); string[] who = { "Ceyhun", "Kerem", "Lara" }; int x = 0;
            foreach (string w in who) for (int k = 0; k < 2; k++) { GameObject pf = Resources.Load<GameObject>("NeonHorizon/Chr_" + w); if (pf == null) continue; GameObject g = UnityEngine.Object.Instantiate(pf, root.transform); g.transform.localPosition = new Vector3(x++ * 1.05f, 0, 0); g.transform.localRotation = Quaternion.Euler(0, 180 + (k == 0 ? -12 : 40), 0); AnimationClip c = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/NeonHorizon/Karakter/" + w + (k == 0 ? "_bekle.anim" : "_yuru.anim")); Transform m = g.transform.Find("Model"); if (c != null && m != null) c.SampleAnimation(m.gameObject, .25f); }
            Light l = new GameObject("l") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Light>(); l.transform.SetParent(root.transform); l.type = LightType.Directional; l.intensity = 1.6f; l.transform.rotation = Quaternion.Euler(28, 25, 0);
            Camera cam = new GameObject("c") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Camera>(); cam.transform.SetParent(root.transform); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.32f, .36f, .42f); cam.farClipPlane = 60;
            void Snap(string n, Vector3 p, float fov, int W, int H) { cam.transform.localPosition = p; cam.fieldOfView = fov; RenderTexture rt = new RenderTexture(W, H, 24); cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; Texture2D t = new Texture2D(W, H, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0); File.WriteAllBytes(Path.Combine(Dir, n + ".png"), t.EncodeToPNG()); RenderTexture.active = null; cam.targetTexture = null; UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(t); }
            Snap("portre", new Vector3(2.62f, 1f, -7), 18, 1300, 480); Snap("yuz_c", new Vector3(0, 1.66f, -2.2f), 14, 420, 420); Snap("yuz_k", new Vector3(2.1f, 1.64f, -2.2f), 14, 420, 420); Snap("yuz_l", new Vector3(4.2f, 1.55f, -2.2f), 14, 420, 420); foreach (Transform c in root.transform) c.gameObject.SetActive(false); cam.gameObject.SetActive(true); l.gameObject.SetActive(true); GameObject lp = Resources.Load<GameObject>("NeonHorizon/Chr_Lara"); float[] ys = { 180, 135, 75, 0 }; for (int k = 0; k < 4; k++) { GameObject g = UnityEngine.Object.Instantiate(lp, root.transform); g.transform.localPosition = new Vector3(20 + k * .8f, 0, 0); g.transform.localRotation = Quaternion.Euler(0, ys[k], 0); AnimationClip c = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/NeonHorizon/Karakter/Lara_bekle.anim"); if (c != null && k != 3) c.SampleAnimation(g.transform.Find("Model").gameObject, .25f); }
            Snap("lara_boy", new Vector3(21.2f, .9f, -7), 16, 1500, 960); Snap("lara_yuz", new Vector3(20, 1.55f, -2.4f), 14, 700, 700); Snap("lara_yan", new Vector3(20.8f, 1.5f, -2.4f), 16, 700, 700); UnityEngine.Object.DestroyImmediate(root);
        }

        private static T Get<T>(object o, string n) where T : class => o.GetType().GetField(n, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.GetValue(o) as T;
        /// <summary>İşleri baştan sona oynatır: 50 m'lik adımlarla hedefe taşır.</summary>
        private static bool isSurer;
        private static System.Collections.IEnumerator KiraatOyna(NeonHorizonGame g)
        {
            NHPlayer pl = Get<NHPlayer>(g, "player"); NHSocial so = pl.social; NHKiraat k = UnityEngine.Object.FindAnyObjectByType<NHKiraat>(); MethodInfo sec = typeof(NHSocial).GetMethod("Pick", BindingFlags.Instance | BindingFlags.NonPublic); WaitForSecondsRealtime B(float t) => new WaitForSecondsRealtime(t); List<int> l = NHKiraat.Yerler(); Log("   kıraathane " + l.Count + ": " + string.Join(", ", l.Select(i => NHWorld.Pois[i].name + " " + NHWorld.Pois[i].s.ToString("0")))); System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew(); Log("   okey " + NHOkeyEl.Dene(30) + " " + sw.ElapsedMilliseconds + " ms"); sw.Restart(); Log("   batak " + NHBatakEl.Dene(200) + " " + sw.ElapsedMilliseconds + " ms"); yield return null;
            NHWorld.Poi p = NHWorld.Pois[l[0]]; Vector3 d = Quaternion.Euler(0, p.yaw + 180, 0) * Vector3.forward, w = new Vector3(p.s.x, 0, p.s.y) + d * 7; w.y = NHWorld.SurfaceY(w.x, w.z) + .2f; pl.Warp(w, p.yaw); yield return B(4); Shot("ki0"); yield return B(.4f); pl.Warp(w - d * 5, p.yaw); yield return B(.3f); bool y = NHKiraat.Yakin(pl.WorldPos, out string s); Log("   kapı " + y + " '" + s + "'"); NHKiraat.Kullan(); yield return B(1.5f); Vector3 o = pl.WorldPos; Log("   içerde " + NHKiraat.Icerde + " y " + o.y.ToString("0.0")); Shot("ki1"); yield return B(.4f); pl.Warp(o + new Vector3(4.4f, 0, 2.7f), 290); yield return B(1); Shot("ki2"); yield return B(.4f); pl.Warp(o + new Vector3(-1.5f, 0, 5f), 120); yield return B(1); Shot("ki3"); yield return B(.4f); int f0 = Time.frameCount; yield return B(2); Log("   içeride FPS " + (Time.frameCount - f0) / 2);
            for (int oy = 0; oy < 2; oy++) { pl.Warp(o + new Vector3(-2.2f, 0, 1.9f), 0); yield return B(.4f); NHKiraat.Yakin(pl.WorldPos, out s); Log("   masa '" + s + "'"); NHKiraat.Kullan(); yield return B(.3f); sec.Invoke(so, new object[] { oy }); yield return B(6); bool acik = oy == 0 ? NHOkey.Acik : NHBatak.Acik; Shot("ki" + (4 + oy * 2)); yield return B(.4f); string r = ""; int n = 0; float enU = 0; while (r == "" && n++ < 900) { float t0 = Time.realtimeSinceStartup; r = oy == 0 ? NHOkey.TestAdim() : NHBatak.TestAdim(); enU = Mathf.Max(enU, Time.realtimeSinceStartup - t0); if (n == 45) { yield return null; Shot("ki" + (5 + oy * 2)); yield return B(.4f); } if (n % 4 == 0) yield return null; } Log("   " + (oy == 0 ? "okey" : "batak") + " açık " + acik + " adım " + n + " en uzun " + (enU * 1000).ToString("0") + " ms | " + r); NHKiraat.Kalk(); yield return B(.4f); Log("   kalktı " + !(NHOkey.Acik || NHBatak.Acik) + " donuk " + pl.Frozen); }
            pl.Warp(o, 180); yield return B(.4f); foreach (string t in new[] { "yarış", "kaçış", "çatışma", "kedi" }) NHHaber.Olay(t, pl.WorldPos, "3"); int bk = NHHaber.Bekleyen; NHAtmosphere at = Get<NHAtmosphere>(g, "atmo"); at.hour = 5.98f; yield return B(3); Log("   haber bekleyen " + bk + " bülten " + NHHaber.Bulten.Count + ": " + string.Join(" / ", NHHaber.Bulten)); yield return B(4); Shot("ki8"); yield return B(.4f); NHKiraat.Yakin(pl.WorldPos, out s); NHKiraat.Kullan(); yield return B(1); Log("   çıkış '" + s + "' içerde " + NHKiraat.Icerde + " y " + (pl.WorldPos.y - NHWorld.SurfaceY(pl.WorldPos.x, pl.WorldPos.z)).ToString("0.0")); isSurer = false;
        }
        private static System.Collections.IEnumerator GorevOyna(NeonHorizonGame g)
        {
            NHGorev n = Get<NHIs>(g, "isler").gorev; NHPlayer pl = Get<NHPlayer>(g, "player"); NHSocial so = pl.social; MethodInfo sec = typeof(NHSocial).GetMethod("Pick", BindingFlags.Instance | BindingFlags.NonPublic), bin = typeof(NHPlayer).GetMethod("Enter", BindingFlags.Instance | BindingFlags.NonPublic); WaitForSecondsRealtime B(float t) => new WaitForSecondsRealtime(t); List<NHGorev.Kayit> l = NHGorev.Hepsi();
            Log("   görev " + l.Count + " berber " + NHBerber.Yerler().Count + " tavla " + NHTavlaTahta.Dene(12)); yield return null; n.Ilan(null); yield return B(.6f); Shot("go0"); yield return B(.3f); sec.Invoke(so, new object[] { 4 }); yield return B(.3f); Log("   ilan kapandı " + !so.Open);
            foreach (NHGorev.Is tur in new[] { NHGorev.Is.Paket, NHGorev.Is.Kedi, NHGorev.Is.Cete, NHGorev.Is.Yolcu, NHGorev.Is.Araba })
            {
                int i = l.FindIndex(x => x.tur == tur); long para = NHSave.Money; bool ok = n.Al(i); Vector3 h = n.Hedef; Vector2 uz = new Vector2(h.x - pl.WorldPos.x, h.z - pl.WorldPos.z); pl.Warp(h + Quaternion.Euler(0, 30, 0) * Vector3.forward * 2.5f, 180); float t0 = Time.realtimeSinceStartup; while (!so.Open && Time.realtimeSinceStartup - t0 < 6) yield return null; string s0 = l[i].ad + " (" + tur + ", " + l[i].semt + ") alındı " + ok + " uzaklık " + uz.magnitude.ToString("0") + " konuştu " + so.Open; yield return B(1.2f); if (tur == NHGorev.Is.Paket) { Shot("go1"); yield return B(.3f); } sec.Invoke(so, new object[] { 0 }); yield return B(.5f); s0 += " aşama " + n.Durum;
                if (tur == NHGorev.Is.Yolcu || tur == NHGorev.Is.Araba) { if (tur == NHGorev.Is.Yolcu) { NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, NHModels.Sedan, NHCol.P3, pl.WorldPos + Vector3.up * .4f, 0, g.transform); yield return B(.3f); bin.Invoke(pl, new object[] { v }); yield return B(2); s0 += " bindi " + n.YolcuBindi; v.transform.position = n.Hedef + Vector3.up * .6f; v.vel = Vector3.zero; yield return B(2); } else { pl.Warp(n.Hedef + Vector3.right * 12, 0); yield return B(2.5f); s0 += " araba " + (n.Calinan != null) + " hırsız " + (n.Cete == null ? 0 : n.Cete.Active); if (n.Cete != null) n.Cete.Dismiss(); if (n.Calinan != null) { NHVehicle v = n.Calinan; bin.Invoke(pl, new object[] { v }); yield return B(1); s0 += " aşama " + n.Durum; v.transform.position = n.Hedef + Vector3.up * .6f; v.vel = Vector3.zero; yield return B(2); } } }
                else if (tur == NHGorev.Is.Kedi) { pl.Warp(n.KediYer + Vector3.right * 2, 270); yield return B(.1f); Shot("go2"); yield return B(.8f); s0 += " aşama " + n.Durum; pl.Warp(n.Hedef + Vector3.right * 2, 0); yield return B(1); } else if (tur == NHGorev.Is.Cete) { pl.Warp(n.Hedef + Vector3.right * 30, 270); yield return B(3); s0 += " çete " + (n.Cete == null ? 0 : n.Cete.Active); if (n.Cete != null) { n.Cete.Retreat(); float tc = Time.realtimeSinceStartup; while (n.Durum != NHGorev.Asama.Yok && Time.realtimeSinceStartup - tc < 25) yield return null; s0 += " dağılma " + (Time.realtimeSinceStartup - tc).ToString("0") + " sn"; } } else { pl.Warp(n.Hedef + Vector3.right, 0); yield return B(1); }
                Log("   " + s0 + " | bitti " + (n.Durum == NHGorev.Asama.Yok) + " para " + (NHSave.Money - para) + " kayıt " + NHSave.GorevBitti(l[i].ad)); if (so.Open) { yield return B(.4f); sec.Invoke(so, new object[] { 0 }); } if (n.Durum != NHGorev.Asama.Yok) n.Birak(""); if (pl.Vehicle != null) pl.ForceExit(); yield return B(.5f);
            }
            NHShop sh = Get<NHShop>(g, "shop"); NHTavla.Ac(Get<NHHud>(g, "hud"), 250); yield return B(1.5f); string r = ""; int adim = 0; while (adim++ < 4000 && r == "") { if (adim == 60) { yield return B(1.3f); Shot("go3"); yield return B(.3f); } r = NHTavla.TestAdim(); if (adim % 4 == 0) yield return null; } Log("   tavla " + r + " adım " + adim); sh.Close(); yield return null; Log("   tavla kapandı " + !sh.Open + " donuk " + pl.Frozen);
            if (NHBerber.Yerler().Count > 0) { NHWorld.Poi o = NHWorld.Pois[NHBerber.Yerler()[0]]; Vector3 d = Quaternion.Euler(0, o.yaw + 180, 0) * Vector3.forward; pl.Warp(NHWorld.Ground(o.s.x, o.s.y, .3f) + d * 1.6f, o.yaw + 180); yield return B(1.5f); string pr = pl.Prompt; NHSave.Sac = 4; int bo = NHBerber.Uygula(pl); yield return B(.3f); Transform kt = pl.transform; Camera kc = new GameObject("SacKamera").AddComponent<Camera>(); kc.CopyFrom(Camera.main); kc.depth = 60; kc.fieldOfView = 30; kc.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; kc.transform.position = pl.WorldPos + Vector3.up * 1.7f + d * 1.6f + Vector3.Cross(Vector3.up, d) * .7f; kc.transform.LookAt(pl.WorldPos + Vector3.up * 1.6f); yield return B(1); Shot("go4"); yield return B(.4f); UnityEngine.Object.Destroy(kc.gameObject); NHSave.Sac = 0; NHBerber.Uygula(pl); Log("   berber " + o.name + " yazı '" + pr + "' boyanan " + bo); }
            isSurer = false;
        }
        private static System.Collections.IEnumerator IsOyna(NeonHorizonGame g, bool yaris)
        {
            isSurer = true; bool kapiCek = false; Physics.SyncTransforms();
            NHIs n = Get<NHIs>(g, "isler"); NHPlayer pl = Get<NHPlayer>(g, "player"); long para = NHSave.Money; float t0 = Time.realtimeSinceStartup; if (yaris) { NHVehicle v = NHVehicle.All.Where(x => x.kind == NHVehicle.Kind.Car && !x.polis).OrderBy(x => (x.transform.position - pl.WorldPos).sqrMagnitude).First(); typeof(NHPlayer).GetMethod("Enter", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pl, new object[] { v }); yield return null; }
            n.Basla(); while (n.Durum == NHIs.Tur.Hazir && Time.realtimeSinceStartup - t0 < 6) yield return null; Log("   metin: radyo " + NHMetin.Say("radyo") + " tezgah " + NHMetin.Say("tezgah") + " polis " + NHMetin.Say("polis") + " telefon " + NHMetin.Say("telefon")); Log("   metin: sohbet " + NHSocial.KonuSay + " paket " + NHIs.PaketSay + " rakip " + NHRakip.KadroAl().Count); Log("   iş durumu " + n.Durum + " kapı " + n.KapiSay + " yol hazır " + (Time.realtimeSinceStartup - t0).ToString("0.0") + " sn"); yield return new WaitForSecondsRealtime(yaris ? 2 : 3); if (yaris) { Shot("is3"); for (int sn = 0; sn < 5; sn++) { yield return new WaitForSecondsRealtime(sn == 0 ? 2 : 5); Log("   rakipler " + string.Join(" | ", n.rakip.hepsi.Select(x => x.ad + " " + x.ilerleme.ToString("0") + " m " + (x.v == null ? "sanal" : (x.v.Speed * 3.6f).ToString("0") + " km/s takılma " + x.s.Takilma) + " s" + x.sanalSay)) + " sıra " + n.rakip.Sira); if (sn == 1) Shot("is4"); } } NHIs.Tur eski = n.Durum; int kare = 0;
            while (n.Durum != NHIs.Tur.Yok && kare++ < 1500) { if (yaris ? n.KapiNo == 1 && !kapiCek && (n.Hedef - new Vector2(pl.WorldPos.x, pl.WorldPos.z)).magnitude < 60 : kare == 1) { if (yaris) { kapiCek = true; Transform kp = GameObject.Find("Yaris_Kapisi").transform; Camera kc = new GameObject("KapiKamera").AddComponent<Camera>(); kc.CopyFrom(Camera.main); kc.depth = 60; kc.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; kc.transform.SetPositionAndRotation(kp.position - kp.forward * 20 + Vector3.up * 3, Quaternion.LookRotation(kp.forward)); UnityEngine.Object.Destroy(kc.gameObject, 2.5f); yield return new WaitForSecondsRealtime(1.2f); } Shot(yaris ? "is2" : "is0"); yield return null; yield return null; } if (n.Durum == NHIs.Tur.Gotur && eski == NHIs.Tur.Al) { yield return new WaitForSecondsRealtime(1); Shot("is1"); yield return null; yield return null; }  Vector3 p = pl.WorldPos; Vector2 d = n.Hedef - new Vector2(p.x, p.z); d = Vector2.ClampMagnitude(d, 50); Vector3 y = NHWorld.Ground(p.x + d.x, p.z + d.y, .6f); if (pl.Vehicle != null) { Rigidbody rb = pl.Vehicle.GetComponent<Rigidbody>(); if (rb != null) rb.position = y; pl.Vehicle.transform.position = y; } else pl.Teleport(y); if (n.Durum != eski) { Log("   -> " + n.Durum + " kalan " + n.Kalan.ToString("0")); eski = n.Durum; } yield return null; }
            Log("   " + (yaris ? "yarış" : "kurye") + " bitti, durum " + n.Durum + " para " + (NHSave.Money - para) + " seri " + n.Seri + " kare " + kare); yield return new WaitForSecondsRealtime(5); if (yaris) { int ok = NHTelefon.Okunmamis; NHMetin.Hizlandir(); yield return new WaitForSecondsRealtime(1); Log("   radyo ve mesaj: araçta " + (NHPlayer.Surdugu != null) + " bildirim açık " + !NHHud.Bos + " okunmamış " + ok + " -> " + NHTelefon.Okunmamis); Shot("is5"); yield return new WaitForSecondsRealtime(1); } isSurer = false;
        }
        private static string fotoYol = "";
        private static void Shot(string n) => ScreenCapture.CaptureScreenshot(Path.Combine(Dir, n + ".png"));
        private static int lum; private static readonly float[,] Lum = { { 7.2f, 0, 0 }, { 12f, 0, 0 }, { 18.3f, 0, 0 }, { 22f, 1, 0 }, { 11f, 0, 1 }, { 17.6f, 0, 1 }, { 18.4f, 0, 2 }, { 22f, 0, 2 } };
        /// <summary>Araçlar yolda mı, yayalar bina içinde/asfaltta mı?</summary>
        private static string Denet(NeonHorizonGame g)
        {
            NHTraffic t = Get<NHTraffic>(g, "traffic"); int n = 0, off = 0, stop = 0, over = 0; string bad = ""; List<NHTraffic.Car> cs = t.pool.Where(c => c.active).ToList();
            foreach (NHTraffic.Car c in cs) { n++; Vector3 p = c.t.position; if (c.speed < .3f) stop++; NHWorld.Edge e = NHWorld.Nearest(p.x, p.z, 40, 0x3F, out float d, out _); if (e == null || d > e.w * .5f + .6f) { off++; bad += " (" + p.x.ToString("0") + "," + p.z.ToString("0") + " " + (e == null ? "yok" : e.cls + "/" + (d - e.w * .5f).ToString("0.0")) + ")"; } foreach (NHTraffic.Car k in cs) if (k != c && (k.t.position - p).sqrMagnitude < 3.2f) over++; }
            int pn = 0, pin = 0, pr = 0; foreach (object o in (System.Collections.IEnumerable)typeof(NHTraffic).GetField("peds", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(t)) { Type y = o.GetType(); if (!(bool)y.GetField("active").GetValue(o)) continue; Vector3 p = (Vector3)y.GetField("pos").GetValue(o); pn++; if (NHChunkData.InBld(p.x, p.z, 0)) pin++; NHWorld.Edge e = NHWorld.Nearest(p.x, p.z, 20, 0x1F, out float d, out _); if (e != null && d < e.w * .5f - .4f) pr++; }
            return "  araç " + n + " duran " + stop + " yol dışı " + off + " iç içe " + over / 2 + (off > 0 ? bad.Substring(0, Mathf.Min(160, bad.Length)) : "") + " | yaya " + pn + " binada " + pin + " asfaltta " + pr;
        }
        /// <summary>Kamerayı verilen noktaya en yakın dükkân cephesinin önüne koyar: uzaklık m, yan açı, eğim.</summary>
        private static void Vitrin(Transform t, Vector2 w, float uz, float aci, float egim)
        {
            float best = 1e9f; int ci = Mathf.Clamp(NHWorld.ChunkOf(w.x), 1, 38), cj = Mathf.Clamp(NHWorld.ChunkOf(w.y), 1, 38);
            for (int j = cj - 1; j <= cj + 1; j++) for (int i = ci - 1; i <= ci + 1; i++)
            {
                int c = j * 40 + i; for (int b = NHWorld.Bld0[c]; b < NHWorld.Bld0[c + 1]; b++)
                {
                    NHWorld.Bld q = NHWorld.Blds[b]; int n = NHWorld.BRing[q.r0]; if (q.type == 3 || q.type == 4 || q.type == 7) continue; Vector2 P(int k) => new Vector2(NHWorld.BV[k * 2] * .01f, NHWorld.BV[k * 2 + 1] * .01f);
                    for (int k = 0; k < n; k++) { if ((NHWorld.BWall[q.v0 + k] & 2) == 0) continue; Vector2 a = P(q.v0 + k), z = P(q.v0 + (k + 1) % n), m = (a + z) * .5f + new Vector2(q.p.x, q.p.z); float L = (z - a).magnitude; if (L < 9 || (m - w).magnitude >= best) continue; best = (m - w).magnitude; Vector3 d = Quaternion.Euler(0, NHCity.Yaw((z - a) / L), 0) * Vector3.forward; d = Quaternion.Euler(0, aci, 0) * d; Vector3 h = new Vector3(m.x, q.p.y + 1.7f, m.y); t.SetPositionAndRotation(h - d * uz, Quaternion.LookRotation(d) * Quaternion.Euler(egim, 0, 0)); }
                }
            }
        }
        private static string[][] gez; private static float F(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        private static void Go(int s, double wait) { step = s; mark = EditorApplication.timeSinceStartup + wait; }

        private static NHSurucu sur; private static double pt, ps; private static int pn, ilk; private static float pw; private static string pd = "";
        /// <summary>Polis: 1 yıldız ceza, 3 yıldız çatışma, 5 yıldız araçla kovalamaca ve barikat, kaçış.</summary>
        private static void Polis(NeonHorizonGame g, double now)
        {
            NHPlayer pl = Get<NHPlayer>(g, "player"); pn++; pw = Mathf.Max(pw, Time.unscaledDeltaTime); if (sur != null) { sur.Tick(Time.deltaTime, Get<NHTraffic>(g, "traffic")); NHVehicle.Auto = sur.cikti; if (sur.Vardi || sur.Takilma > 4) { Vector3 q = pl.WorldPos; float a = UnityEngine.Random.Range(0, 6.28f); sur = new NHSurucu { v = pl.Vehicle, yalnizHesap = true, hiz = 21 }; sur.Rota(new Vector2(q.x + Mathf.Cos(a) * 900, q.z + Mathf.Sin(a) * 900)); } } else NHVehicle.Auto = null;
            void Basla(string ad) { pt = now; pn = 0; pw = 0; ps = now + 2; pd = ""; ilk = 0; Log("-- " + ad); } void Bit(string e) => Log(e + " | süre " + (now - pt).ToString("0.0") + " FPS " + (pn / Math.Max(.1, now - pt)).ToString("0") + " en kötü " + (pw * 1000).ToString("0") + " ms can " + NHLootFight.Health.ToString("0") + "\n   " + pd);
            if (step > 600 && now > ps) { ps = now + 2; pd += " " + NHPolis.Yildiz + "y/" + NHPolis.EkipSayisi + "e/" + NHPolis.EnYakin.ToString("0") + "m" + (NHPolis.Inen > 0 ? "/inen" + NHPolis.Inen : "") + (NHPolis.Goruluyor ? "*" : ""); } if (now < mark) return;
            switch (step)
            {
                case 600: Basla("1 yıldız"); NHSave.Earn(50000); start = NHSave.Money; NHPolis.Suc(pl.WorldPos, 14, "Test"); Go(601, 0); break;
                case 601: if (ilk == 0 && NHPolis.EnYakin < 26) { ilk = 1; Shot("p1"); } if (NHSave.Money < start || now - pt > 70) { Bit("ceza " + (start - NHSave.Money)); Go(602, 6); } break;
                case 602: Shot("p2"); NHPolis.Temizle(false); Basla("3 yıldız yaya"); NHPolis.Suc(pl.WorldPos, 90, "Test"); Go(603, 0); break;
                case 603: if (ilk == 0 && NHPolis.Inen > 0) { ilk = 1; ps = now + .1; Go(604, 2.5); } else if (now - pt > 45) { Bit("inen yok"); Go(605, 0); } break;
                case 604: Shot("p3"); Bit("çatışan " + NHLootFight.Fighting); Go(605, 4); break;
                case 605: { NHPolis.Temizle(false); NHLootFight.ClearAll(); NHLootFight.Heal(100, 0, false); car = NHVehicle.Create(NHVehicle.Kind.Car, NHModels.Sport, NHCol.Red, pl.WorldPos + Vector3.up - pl.transform.right * 6f, pl.Yaw, g.transform); typeof(NHPlayer).GetMethod("Enter", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pl, new object[] { car }); sur = new NHSurucu { v = car, yalnizHesap = true, hiz = 21 }; sur.Rota(NHWorld.ToWorld(new Vector2(6.2f, 2.2f))); Basla("5 yıldız araçla"); NHPolis.Suc(pl.WorldPos, 205, "Test"); Go(606, 0); break; }
                case 606: if (now - pt > 12 + ilk * 9) { Shot("p" + (4 + ilk)); ilk++; } if (NHLootFight.Down || ilk > 4) { Bit("çarpışma " + NHCarpma.Sayi + " hız " + pl.SpeedKmh.ToString("0") + " barikat " + NHPolis.Barikatlar); sur = null; NHVehicle.Auto = null; Go(607, 4); } break;
                case 607: NHPolis.Temizle(false); if (pl.Vehicle != null) pl.ForceExit(); Basla("kaçış"); NHPolis.Suc(pl.WorldPos, 14, "Test"); Go(608, 9); break;
                case 608: { Vector3 q = pl.WorldPos; pl.Teleport(NHWorld.Ground(q.x + 260, q.z + 200, .5f)); Go(609, 0); break; }
                case 609: if (NHPolis.Yildiz == 0 || now - pt > 60) { Bit("kaçış yıldız " + NHPolis.Yildiz); EditorApplication.isPlaying = false; step = 640; } break;
            }
        }
        /// <summary>Her olayı kurar, dışarıdan kamerayla çeker, E ile etkileşir; sonunda Yeni oyun'u dener.</summary>
        private static void Olay(NeonHorizonGame g, double now)
        {
            pn++; pw = Mathf.Max(pw, Time.unscaledDeltaTime); if (now < mark) return; NHPlayer pl = Get<NHPlayer>(g, "player"); if (pl == null) return; NHOlayTur t = (NHOlayTur)Mathf.Min(lum, 8);
            switch (step)
            {
                case 650: if (vit != null) { UnityEngine.Object.Destroy(vit.gameObject); vit = null; } if (lum >= (int)NHOlayTur.Say) { Go(655, 1); break; } bool ok = false; for (int k = 0; k < 6 && !ok; k++) ok = NHOlaylar.Baslat(t); Log("olay " + t + (ok ? " " + (NHOlaylar.Yer - pl.WorldPos).magnitude.ToString("0") + " m" : " YER BULUNAMADI")); if (!ok) { lum++; break; } pt = now; pn = 0; pw = 0; Go(651, t == NHOlayTur.Dugun ? 7 : 3.4); break;
                case 651: { if (t != NHOlayTur.Kesinti) { Camera c = Camera.main; vit = new GameObject("OlayKamera").AddComponent<Camera>(); vit.CopyFrom(c); vit.depth = 50; vit.fieldOfView = 58; vit.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; Vector3 y = NHOlaylar.Yer, v = pl.WorldPos - y; v.y = 0; object o = typeof(NHOlaylar).GetField("o", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(UnityEngine.Object.FindAnyObjectByType<NHOlaylar>()); Vector3 yon = (Vector3)o.GetType().GetField("yon").GetValue(o), sag = (Vector3)o.GetType().GetField("sag").GetValue(o); vit.transform.position = y - yon * 9 - sag * 3.2f + Vector3.up * 3.4f; vit.transform.LookAt(y + sag * 2.4f + yon * 2 + Vector3.up * 1.2f); } Go(652, .5); break; }
                case 652: Shot("o" + (int)t); Go(653, .3); break;
                case 653: { Log("   FPS " + (pn / (now - pt)).ToString("0") + " en kötü " + (pw * 1000).ToString("0") + " ms"); object s = UnityEngine.Object.FindAnyObjectByType<NHOlaylar>(), o = typeof(NHOlaylar).GetField("o", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(s); long para = NHSave.Money; if (o != null) { string ip = (string)o.GetType().GetField("ipucu").GetValue(o); if (ip != "") { NHOlaylar.Kullan(); Log("   " + ip + " -> para " + (NHSave.Money - para)); } } Go(654, t == NHOlayTur.Kesinti || t == NHOlayTur.Yangin ? 2 : .8); break; }
                case 654: NHOlaylar.Kapat(); NHLootFight.ClearAll(); lum++; Go(650, .5); break;
                case 655: NHSave.Earn(777777); NHSave.AddGun(3); start = NHSave.Money; Log("yeni oyun öncesi " + NHSave.Money + " silah " + NHSave.Guns); g.YeniOyun(); Go(656, 4); break;
                case 656: { object run = typeof(NeonHorizonGame).GetField("running", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(g); if (!(bool)run) break; Go(657, 2.5); break; }
                case 657: Log("yeni oyun sonrası " + NHSave.Money + " silah " + NHSave.Guns + " araç " + NHSave.Cars.Count + " menü " + Get<NHMenu>(g, "menu").page + " tanışma " + NHSave.Met + " eski kayıt " + (PlayerPrefs.GetString("NH_save_eski", "").Length > 2)); Shot("o9"); Go(658, 1); break;
                case 658: EditorApplication.isPlaying = false; step = 670; break;
            }
        }
        private static void Test()
        {
            Application.runInBackground = true; double now = EditorApplication.timeSinceStartup; float total = (float)now - SessionState.GetFloat(T0, 0);
            if (total > 240) { Log("ZAMAN ASIMI, adım " + step); EditorApplication.isPlaying = false; return; }
            NeonHorizonGame g = UnityEngine.Object.FindAnyObjectByType<NeonHorizonGame>(); if (g == null) return;
            if (step == 0)
            {
                object run = typeof(NeonHorizonGame).GetField("running", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(g);
                if (run is bool b && b) { Log("Oyun açıldı, " + total.ToString("0.0") + " sn, Blender modeli " + NHBlend.Used + ", uymayan " + NHBlend.Missed); Go(1, 3); }
                return;
            }
            if (step >= 600 && step < 640) { Polis(g, now); return; } if (step >= 650 && step < 670) { Olay(g, now); return; }
            if (step == 700) return; NHVehicle.Auto = step > 111 && step < 115 || step > 131 && step < 200 ? drv : (Vector3?)null;
            if (step == 3) { if (Time.frameCount != frames) { frames = Time.frameCount; count++; worst = Mathf.Max(worst, Time.unscaledDeltaTime); } }
            if (now < mark) return; NHPlayer pl = Get<NHPlayer>(g, "player");
            switch (step)
            {
                case 1 when SessionState.GetBool("NHAuto_fps", false): NHSave.Met = true; g.Resume(); Go(700, 0); g.StartCoroutine(SessionState.GetString("NHAuto_kos", "") == "yon" ? NHOlcum.Yon(g) : SessionState.GetString("NHAuto_kos", "") == "tekne" ? NHOlcum.Tekne(g) : SessionState.GetString("NHAuto_kos", "") == "defne" ? NHOlcum.Defne(g) : SessionState.GetString("NHAuto_kos", "") == "yapi" ? NHOlcum.Yapi(g) : SessionState.GetString("NHAuto_kos", "") == "oda" ? NHOlcum.Oda(g) : SessionState.GetString("NHAuto_kos", "") == "anim" ? NHOlcum.Anim(g) : SessionState.GetString("NHAuto_kos", "") == "gemi" ? NHOlcum.Gemi(g) : SessionState.GetString("NHAuto_kos", "") == "ic" ? NHOlcum.Ic(g) : SessionState.GetBool("NHAuto_duzelt", false) ? NHOlcum.Duzelt(g) : SessionState.GetBool("NHAuto_yerler", false) ? NHOlcum.Yerler(g) : NHOlcum.Kos(g)); break;
                case 1 when SessionState.GetBool("NHAuto_surus", false): NHSave.Met = true; g.Resume(); Track(g); Go(110, 1); break;
                case 110: road = pl.WorldPos + Vector3.up - pl.transform.right * 7.5f; roadYaw = pl.Yaw; car = NHVehicle.Create(NHVehicle.Kind.Car, NHModels.Sport, NHCol.Red, pl.WorldPos + Vector3.up - pl.transform.right * 7.5f, pl.Yaw, g.transform); { NHAtmosphere la = Get<NHAtmosphere>(g, "atmo"); Day(g, true); la.hour = 17.2f; } typeof(NHPlayer).GetMethod("Enter", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(pl, new object[] { car }); Go(111, 1.5); break;
                case 111: Shot("surus0"); Log("bindi " + (pl.Vehicle == car) + " y " + car.transform.position.y.ToString("0.00")); drv = new Vector3(0, 1, 0); Go(112, 2.6); break;
                case 112: Shot("surus1"); Log("hız " + pl.SpeedKmh.ToString("0") + " vites " + car.Gear); drv = new Vector3(.8f, 1, 1); Go(113, .9); break;
                case 113: Shot("surus2"); Log("hız " + pl.SpeedKmh.ToString("0") + " kayma açısı " + (car.DriftAngle * Mathf.Rad2Deg).ToString("0") + " kayma " + car.Slip.ToString("0.0")); drv = Vector3.zero; Go(114, 1); break;
                case 114: typeof(NHPlayer).GetMethod("Leave", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(pl, new object[] { pl.WorldPos + Vector3.up * .5f }); car.gameObject.SetActive(false); Vitrin(g, pl); Go(115, .8); break;
                case 115: Shot("vitrin0"); Go(116, .4); break;
                case 116: vit.transform.position = vr + new Vector3(0, 1.1f, 28.4f); vit.transform.LookAt(vr + new Vector3(0, .95f, 30)); vit.fieldOfView = 46; Go(117, .5); break;
                case 117: Shot("vitrin1"); Go(118, .4); break;
                case 118: vit.transform.position = vr + new Vector3(17, 8.5f, 78); vit.transform.LookAt(vr + new Vector3(3, 1.5f, 59)); vit.fieldOfView = 50; Go(119, .5); break;
                case 119: Shot("vitrin2"); Go(120, .4); break;
                case 120: UnityEngine.Object.Destroy(vit.gameObject); { NHWeapons w = UnityEngine.Object.FindAnyObjectByType<NHWeapons>(); if (w != null) typeof(NHWeapons).GetMethod("Equip", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(w, new object[] { 3 }); Log("silah " + (w != null)); } Go(121, 1); break;
                case 121: Shot("vitrin3"); Go(122, .5); break;
                case 122: Ride(g, pl, NHVehicle.Kind.Bike, 0, road, roadYaw); Get<NHAtmosphere>(g, "atmo").hour = 15.5f; Go(131, 1.5); break;
                case 131: drv = new Vector3(0, 1, 2); Shot("fiz0"); Go(132, .75); break;
                case 132: Shot("fiz1"); Log("motor hız " + pl.SpeedKmh.ToString("0") + " tek teker " + car.WheelieAngle.ToString("0") + "°"); drv = new Vector3(0, 1, 0); Go(133, 1.6); break;
                case 133: drv = new Vector3(.8f, .3f, 0); Go(134, .75); break;
                case 134: Shot("fiz2"); Log("motor hız " + pl.SpeedKmh.ToString("0") + " yatış " + car.LeanAngle.ToString("0") + "°"); drv = Vector3.zero; Go(135, .4); break;
                case 135: if (lum == 0) sea = OpenSea(); if (lum > 2) { Moored(g, pl); EditorApplication.isPlaying = false; break; } Ride(g, pl, NHVehicle.Kind.Boat, lum, sea + new Vector3(lum * 60, 0, 0), 20); Go(136, lum == 0 ? 4 : 1); break;
                case 136: drv = new Vector3(0, 1, 0); Go(137, lum == 0 ? 5 : 8); break;
                case 137: Shot("fiz" + (3 + lum * 2)); Log("tekne " + lum + " hız " + pl.SpeedKmh.ToString("0") + " burun " + car.Trim.ToString("0.0") + "°"); drv = new Vector3(.9f, 1, 0); Go(138, 2.2); break;
                case 138: Shot("fiz" + (4 + lum * 2)); drv = Vector3.zero; lum++; Go(135, .5); break;
                // gez.txt satırları: ad kmX kmZ yükseklik(0=oyuncu gözü) yön eğim saat [ileri kaydırma]
                case 1 when SessionState.GetBool("NHAuto_olay", false): NHSave.Met = true; g.Resume(); Behave(true); Day(g, true); Get<NHAtmosphere>(g, "atmo").hour = 19.6f; Go(650, 1); break;
                case 1 when SessionState.GetBool("NHAuto_polis", false): NHSave.Met = true; g.Resume(); Day(g, true); Get<NHAtmosphere>(g, "atmo").hour = 19.2f; Go(600, 1); break;
                case 1 when SessionState.GetBool("NHAuto_gez", false): NHSave.Met = true; g.Resume(); Behave(true); Day(g, true); gez = File.ReadAllLines(Path.Combine(Dir, "gez.txt")).Where(x => x.Trim().Length > 0).Select(x => x.Split(' ')).ToArray(); Go(500, .5); break;
                case 500:
                {
                    if (vit != null) UnityEngine.Object.Destroy(vit.gameObject); if (lum >= gez.Length) { EditorApplication.isPlaying = false; break; } string[] q = gez[lum]; Vector2 w = NHWorld.ToWorld(new Vector2(F(q[1]), F(q[2]))); Get<NHAtmosphere>(g, "atmo").hour = F(q[6]);
                    typeof(NeonHorizonGame).GetMethod("Travel", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(g, new object[] { NHWorld.Ground(w.x, w.y, .3f) }); Go(501, 1); break;
                }
                case 501: if (!(bool)typeof(NeonHorizonGame).GetField("running", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(g)) break; Go(502, 4.5); break;
                case 502:
                {
                    string[] q = gez[lum]; float up = F(q[3]); if (up < 0) { NHMap hm = Get<NHMap>(g, "map"); hm.center = NHWorld.ToWorld(new Vector2(F(q[1]), F(q[2]))); hm.mpp = -up; Keys(UnityEngine.InputSystem.Key.M); } if (up > 0) { Camera c = Camera.main; Vector2 w = NHWorld.ToWorld(new Vector2(F(q[1]), F(q[2]))); vit = new GameObject("GezKamera").AddComponent<Camera>(); vit.CopyFrom(c); vit.depth = 50; vit.fieldOfView = 62; vit.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; vit.transform.SetPositionAndRotation(NHWorld.Ground(w.x, w.y, up), Quaternion.Euler(F(q[5]), F(q[4]), 0)); if (q[0].StartsWith("pan")) { int slot = int.Parse(q[0].Substring(3)); float en = 1e12f; Vector3 oy = pl.WorldPos; foreach (MeshRenderer mr in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude)) { Material[] ms = mr.sharedMaterials; MeshFilter mf = mr.GetComponent<MeshFilter>(); if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) continue; for (int k = 0; k < Mathf.Min(ms.Length, mf.sharedMesh.subMeshCount); k++) { if (ms[k] != NHMaterials.Get(NHMat.Ad)) continue; Vector3[] vs = mf.sharedMesh.vertices; Vector2[] us = mf.sharedMesh.uv; int[] ts = mf.sharedMesh.GetTriangles(k); for (int j = 0; j + 5 < ts.Length; j += 6) { Vector3 pa = Vector3.zero; Vector2 um = Vector2.zero; for (int e = 0; e < 6; e++) { pa += vs[ts[j + e]] / 6; um += us[ts[j + e]] / 6; } if ((um.x > .5f ? 28 + (7 - (int)(um.y * 8)) * 2 + (int)(um.x * 4 - 2) : um.y > .75f ? (15 - (int)(um.y * 16)) * 4 + (int)(um.x * 8) : 12 + (7 - (int)(um.y * 8)) * 2 + (int)(um.x * 4)) != slot) continue; pa = mr.transform.TransformPoint(pa); Vector3 no = mr.transform.TransformDirection(Vector3.Cross(vs[ts[j + 1]] - vs[ts[j]], vs[ts[j + 2]] - vs[ts[j]])).normalized; float uz = (pa - oy).sqrMagnitude; if (uz < en) { en = uz; vit.transform.position = pa + no * up; vit.transform.LookAt(pa); } } } } Log("   pano " + slot + " uzaklık " + Mathf.Sqrt(en).ToString("0")); }
                    if (q[0].StartsWith("poi")) { int en = 0; for (int k = 1; k < NHWorld.Pois.Length; k++) if (NHWorld.Pois[k].w > 0 && (NHWorld.Pois[k].s - w).sqrMagnitude < (NHWorld.Pois[en].s - w).sqrMagnitude) en = k; NHWorld.Poi o = NHWorld.Pois[en]; Quaternion dn = Quaternion.Euler(0, o.yaw + F(q[4]), 0); vit.transform.SetPositionAndRotation(NHWorld.Ground(o.s.x, o.s.y, 1.8f) - dn * Vector3.forward * up, dn * Quaternion.Euler(F(q[5]), 0, 0)); Log("   tabela " + o.name + " sayı " + UnityEngine.Object.FindAnyObjectByType<NHTabela>()?.Sayi); }
                    if (q[0].StartsWith("hasar")) { NHVehicle a = NHVehicle.Create(NHVehicle.Kind.Car, lum % 3, NHCol.Red, NHWorld.Ground(w.x, w.y, .3f), 0, pl.transform.parent); float gu = F(q[7]); a.Ezil(a.transform.position + new Vector3(.4f, 0, 2.1f), new Vector3(0, 0, -gu)); typeof(NHVehicle).GetField("sonEzik", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(a, -1f); a.Ezil(a.transform.position + new Vector3(.9f, 0, -.6f), new Vector3(-gu, 0, 0)); typeof(NHVehicle).GetMethod("MotorDumani", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(a, new object[] { .1f }); Log("   hasar " + a.Hasar.ToString("0")); Vector3 bk = a.transform.position + new Vector3(3.4f, 1.9f, 4.4f); vit.transform.SetPositionAndRotation(bk, Quaternion.LookRotation(a.transform.position + Vector3.up * .5f - bk)); }
                    if (q[0].StartsWith("poz")) { for (int k = 0; k < 4; k++) { NHHumanoid h = NHModels.MakeHuman(NHModels.Street(k * 3 + 1), pl.transform.parent); h.transform.SetPositionAndRotation(NHWorld.Ground(w.x + k * 1.1f - 1.6f, w.y, .02f), Quaternion.Euler(0, 180, 0)); h.Animate(0, true, .1f); h.Pose(6 + k, k); } Vector3 pb = NHWorld.Ground(w.x, w.y, 1.35f) + new Vector3(.6f, .1f, -3.6f); vit.transform.SetPositionAndRotation(pb, Quaternion.LookRotation(NHWorld.Ground(w.x, w.y, .95f) - pb)); }
                    if (q[0].StartsWith("tepki")) { NHTraffic tr = Get<NHTraffic>(g, "traffic"); tr.Scare(pl.WorldPos); Log("   tepki: " + tr.TepkiSay()); vit.transform.SetPositionAndRotation(pl.WorldPos + new Vector3(-9, 5, -9), Quaternion.Euler(18, 45, 0)); }
                    if (q[0].StartsWith("sok")) { NHSokak sk = UnityEngine.Object.FindAnyObjectByType<NHSokak>(); Log("   kedi " + NHSokak.KediSay + " tezgâh " + NHSokak.TezgahSay + " martı " + NHSokak.MartiSay); Transform hd = null; foreach (Transform x in sk.transform) if (x.name == q[7] && (hd == null || (x.position - pl.WorldPos).sqrMagnitude < (hd.position - pl.WorldPos).sqrMagnitude)) hd = x; if (hd != null) { Vector3 bk = hd.position + hd.rotation * new Vector3(up * .35f, up * .3f + .3f, up); if (q[7] == "Marti") bk = hd.position + new Vector3(-up, -1, -up); vit.transform.SetPositionAndRotation(bk, Quaternion.LookRotation(hd.position + Vector3.up * (q[7] == "Kedi" ? .2f : q[7] == "Marti" ? 0 : 1.1f) - bk)); } }
                    if (q[0].StartsWith("ogr")) { NHOgretici oo = UnityEngine.Object.FindAnyObjectByType<NHOgretici>(); long pr = NHSave.Money; int n0 = oo == null ? -1 : oo.Adim, tur = 0; while (oo != null && oo.Tick(1) && tur < 900) tur++; Log("   öğretici adım " + n0 + " -> " + (oo == null ? -1 : oo.Adim) + "/" + NHOgretici.Adet + " kendiliğinden geçiş " + tur + " sn, bitti " + NHSave.Egitim + ", harçlık " + (NHSave.Money - pr)); }
                    if (q[0].StartsWith("cay")) { NHSocial sos = Get<NHSocial>(g, "social"); long pr = NHSave.Money; typeof(NHSocial).GetMethod("CayIc", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(sos, new object[] { "Mahalleli", -1, 3 }); Log("   çay para " + (NHSave.Money - pr) + " konuşma " + sos.Open); foreach (string sn in new[] { "Vapur", "Kasik", "Hav", "Miyav" }) { float[] sd = (float[])typeof(NHSynth).GetMethod(sn).Invoke(null, null); Log("   ses " + sn + " " + (sd.Length / (float)NHSynth.SR).ToString("0.00") + " sn tepe " + sd.Max(x => Mathf.Abs(x)).ToString("0.00") + " ort " + Mathf.Sqrt(sd.Average(x => x * x)).ToString("0.000") + " bozuk " + sd.Count(float.IsNaN)); } UnityEngine.Object.Destroy(vit.gameObject); }
                    if (q[0].StartsWith("fot")) { NHFoto ft = Get<NHFoto>(g, "foto"); if (!ft.Acik) { UnityEngine.Object.Destroy(vit.gameObject); ft.Ac(); ft.Cek(); fotoYol = ft.SonDosya; } else { bool vr = File.Exists(fotoYol); Log("   foto dosyası " + vr + (vr ? " " + new FileInfo(fotoYol).Length / 1024 + " KB" : "")); if (vr) { File.Copy(fotoYol, Path.Combine(Dir, "foto.png"), true); File.Delete(fotoYol); } ft.Kapat(); Log("   kapandı " + !ft.Acik + " zaman " + Time.timeScale + " kamera " + Camera.main.enabled); UnityEngine.Object.Destroy(vit.gameObject); } }
                    if (q[0].StartsWith("kir")) { UnityEngine.Object.Destroy(vit.gameObject); isSurer = true; g.StartCoroutine(KiraatOyna(g)); } if (q[0].StartsWith("gor")) { UnityEngine.Object.Destroy(vit.gameObject); isSurer = true; g.StartCoroutine(GorevOyna(g)); } if (q[0].StartsWith("isk") || q[0].StartsWith("isy")) { UnityEngine.Object.Destroy(vit.gameObject); Get<NHIs>(g, "isler").StartCoroutine(IsOyna(g, q[0].StartsWith("isy"))); }
                    if (q[0].StartsWith("dip")) { Vector3 o = Get<NHPlayer>(g, "player").WorldPos; for (int k = 0; k < 14; k++) for (int m = 0; m < 2; m++) { Vector3 wq = o + (m == 0 ? Vector3.right : Vector3.back) * (k * 1.5f); Vector3 y = NHWorld.Ground(wq.x, wq.z, 0); Color rk = NHMaterials.World.GetPixelBilinear((wq.x + NHWorld.Half) / NHWorld.Size, (wq.z + NHWorld.Half) / NHWorld.Size); if (Physics.Raycast(y + Vector3.up * 30, Vector3.down, out RaycastHit h, 32, ~(1 << 2), QueryTriggerInteraction.Ignore)) Log("   " + (m == 0 ? "sağ " : "geri ") + (k * 1.5f).ToString("0.0") + " fark " + (h.point.y - y.y).ToString("0.000") + " " + h.collider.name + " yeşil " + (rk.g - (rk.r + rk.b) * .5f).ToString("0.000") + " örtü " + NHWorld.CoverAt(wq.x, wq.z)); } }
                    if (q[0].StartsWith("kyt")) { bool vardi = PlayerPrefs.HasKey("NH_save_1"); NHSave.Earn(1234); long a = NHSave.Money; NHSave.YuvaSec(1); NHSave.Load(); long b = NHSave.Money; if (!vardi) NHSave.Earn(5); long b2 = NHSave.Money; NHSave.YuvaSec(0); NHSave.Load(); Log("   yuva1 " + a + " yuva2 " + b + "/" + b2 + " dönüş " + NHSave.Money + (NHSave.Money == a ? " TAMAM" : " YANLIŞ") + " | " + NHSave.Ozet(0) + " | " + NHSave.Ozet(1) + " | " + NHSave.Ozet(2)); if (!vardi) PlayerPrefs.DeleteKey("NH_save_1"); typeof(NeonHorizonGame).GetMethod("ToMenu", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(g, new object[] { NHMenu.Page.Saves }); UnityEngine.Object.Destroy(vit.gameObject); }
                    if (q[0].StartsWith("har")) { g.Resume(); NHMap mp = Get<NHMap>(g, "map"); Vector3 o = Get<NHPlayer>(g, "player").WorldPos; Vector2 p1 = new Vector2(o.x + 200, o.z + 90), p2 = new Vector2(o.x - 150, o.z - 60); mp.IsaretDegis(p1); mp.IsaretDegis(p2); string is1 = NHSave.Isaret; mp.IsaretDegis(p1); string is2 = NHSave.Isaret; mp.IsaretDegis(p1); Log("   işaret '" + is1 + "' silince '" + is2 + "' yine '" + NHSave.Isaret + "'"); Get<NHHud>(g, "hud").OpenMap(); UnityEngine.Object.Destroy(vit.gameObject); }
                    if (q[0].StartsWith("gel")) { NHGelisim.Kazan(NHDal.Kavga, 130); NHGelisim.Kazan(NHDal.Surus, 420); NHGelisim.Kazan(NHDal.Teknik, 900); NHGelisim.Kazan(NHDal.Muhabbet, 2300); NHGelisim gl = UnityEngine.Object.FindAnyObjectByType<NHGelisim>(); typeof(NHGelisim).GetField("acik", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(gl, true); Log("   gelişim " + string.Join("/", Enumerable.Range(0, 4).Select(k => NHGelisim.Seviye((NHDal)k)))); UnityEngine.Object.Destroy(vit.gameObject); }
                    if (q[0].StartsWith("al")) { NHSokak sk = UnityEngine.Object.FindAnyObjectByType<NHSokak>(); foreach (string ad in new[] { "Tezgah", "Kedi" }) { Transform hd = null; foreach (Transform x in sk.transform) if (x.name == ad) hd = x; if (hd == null) { Log("   " + ad + " yok"); continue; } long pr = NHSave.Money; Vector3 yp = hd.position + hd.forward * 1.2f; bool y = NHSokak.Yakin(yp, out string ip); if (y) NHSokak.Kullan(); Log("   " + ad + " yakın " + y + " '" + ip + "' para " + (NHSave.Money - pr)); } UnityEngine.Object.Destroy(vit.gameObject); }
                    if (q[0].StartsWith("vit")) Vitrin(vit.transform, w, up, F(q[4]), F(q[5])); }
                    frames = Time.frameCount; start = now; Go(503, 2); break;
                }
                case 503: if (isSurer) break; { string[] q = gez[lum]; Log("gez " + q[0] + " FPS " + ((Time.frameCount - frames) / (now - start)).ToString("0") + " yer " + NHWorld.DistrictName(pl.WorldPos) + " / " + NHVenues.StreetAt(pl.WorldPos) + " y " + (pl.WorldPos.y - NHWorld.HeightAt(pl.WorldPos.x, pl.WorldPos.z)).ToString("0.00") + " uzak " + (new Vector2(pl.WorldPos.x, pl.WorldPos.z) - NHWorld.ToWorld(new Vector2(F(q[1]), F(q[2])))).magnitude.ToString("0")); Log(Denet(g)); Shot("gez_" + q[0]); lum++; Go(500, .5); break; }
                case 1 when SessionState.GetBool("NHAuto_yeni", false): NHSave.Met = true; Shot("y0_menu"); Go(400, .6); break;
                case 400: g.Resume(); Behave(true); Day(g, true); Go(401, 1); break;
                case 401: { List<string> e = NHDefne.Denetle(); Log("diyalog " + NHDefne.Graf.Sayim() + " sorun " + e.Count + " " + string.Join(" / ", e.Take(6))); Log("defne " + NHDefne.Basla("defne") + " konuşma açık " + Get<NHSocial>(g, "social").Open); } Go(402, 1); break;
                case 402: Shot("y1_defne"); Go(403, .3); break;
                case 403: Keys(UnityEngine.InputSystem.Key.Escape); Go(404, .3); break;
                case 404: Keys(); Go(405, .3); break;
                case 405: Log("konuşma kapandı " + !Get<NHSocial>(g, "social").Open + " telefon " + NHTelefon.Ac()); Go(406, 1); break;
                case 406: Shot("y2_telefon"); Go(407, .3); break;
                case 407: Keys(UnityEngine.InputSystem.Key.P); Go(408, .3); break;
                case 408: Keys(); Log("telefon kapandı " + !NHTelefon.Acik + " donuk " + pl.Frozen); NHLootWorld.Scatter(NHLootSource.Sandik, pl.WorldPos + pl.transform.forward * 2.5f, 6); Go(409, 1.2); break;
                case 409: Shot("y3_ganimet"); Keys(UnityEngine.InputSystem.Key.E); Go(410, .3); break;
                case 410: Keys(); Go(411, .3); break;
                case 411: Keys(UnityEngine.InputSystem.Key.I); Go(412, .3); break;
                case 412: Keys(); Go(413, .6); break;
                case 413: Log("çanta açık " + NHLootSystem.Open); Shot("y4_canta"); Go(414, .3); break;
                case 414: Keys(UnityEngine.InputSystem.Key.I); Go(415, .3); break;
                case 415: Keys(); Log("çanta kapandı " + !NHLootSystem.Open); NHSiberSistem.I.dukkan.Ac(NHCipci.Hepsi[0]); Go(416, 1.2); break;
                case 416: Shot("y5_cipci"); Go(417, .3); break;
                case 417: NHSiberSistem.I.dukkan.Kapat(); Keys(UnityEngine.InputSystem.Key.Tab); Go(418, .9); break;
                case 418: Log("tarama " + NHSiberSistem.Tarama + " donuk " + pl.Frozen); Shot("y6_tarama"); Go(419, .3); break;
                case 419: Keys(); { NHLootFight.Squad q = NHLootFight.Spawn(pl.WorldPos + pl.transform.forward * 13, 5, NHTaraf.Cete, 1, true, true); Log("çete " + (q != null)); } count = 0; Go(420, 2.5); break;
                case 420: Shot("y7_cete"); frames = Time.frameCount; start = now; Go(421, 4); break;
                case 421: Log("çatışma FPS " + ((Time.frameCount - frames) / (now - start)).ToString("0")); Shot("y8_cete"); Go(422, .3); break;
                case 422: NHLootFight.ClearAll(); Behave(false); EditorApplication.isPlaying = false; break;
                case 1 when SessionState.GetBool("NHAuto_egil", false): NHSave.Met = true; g.Resume(); Behave(true); Day(g, true); lum = 0; Go(320, 1); break;
                case 320: vit = new GameObject("EgilKamera").AddComponent<Camera>(); vit.CopyFrom(Camera.main); vit.depth = 50; vit.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; vit.fieldOfView = 38; Keys(UnityEngine.InputSystem.Key.X); Go(321, .8); break;
                case 321: Yan(pl); Log("eğik " + pl.Crouched + " boy " + pl.GetComponent<CharacterController>().height.ToString("0.00")); Keys(); Go(322, .1); break;
                case 322: Shot("egil0"); Keys(UnityEngine.InputSystem.Key.W); dest = pl.WorldPos; Go(323, .9); break;
                case 323: Yan(pl); Go(324, .02); break;
                case 324: Shot("egil1"); Log("eğik yürüme hızı " + (pl.SpeedKmh / 3.6f).ToString("0.0")); Go(325, .3); break;
                case 325: Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); Go(326, 1.1); break;
                case 326: Log("Shift ile kalktı " + !pl.Crouched + " hız " + (pl.SpeedKmh / 3.6f).ToString("0.0")); dest = pl.WorldPos; Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift, UnityEngine.InputSystem.Key.X); Go(327, .38); break;
                case 327: Yan(pl); Log("kayıyor " + pl.Sliding); Go(328, .02); break;
                case 328: Shot("egil2"); Keys(); Go(329, 1); break;
                case 329: Log("kayma yolu " + Vector3.Distance(dest, pl.WorldPos).ToString("0.0") + " m, eğik " + pl.Crouched); pl.Aiming = true; { object w = g.GetType().GetField("guns", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(g); w.GetType().GetMethod("Equip", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(w, new object[] { 3 }); } Go(330, .7); break;
                case 330: Yan(pl); Go(331, .02); break;
                case 331: Shot("egil3"); Keys(UnityEngine.InputSystem.Key.X); Go(332, .7); break;
                case 332: Log("X ile kalktı " + !pl.Crouched + " boy " + pl.GetComponent<CharacterController>().height.ToString("0.00")); Keys(); Behave(false); EditorApplication.isPlaying = false; break;
                case 1 when SessionState.GetBool("NHAuto_tus", false): NHSave.Met = true; g.Resume(); Behave(true); Track(g); lum = 0; Go(300, 1); break;
                case 300: { NHVehicle.Kind kd = lum == 0 ? NHVehicle.Kind.Car : NHVehicle.Kind.Bike; Vector3 q = pl.WorldPos + Vector3.up - pl.transform.right * (lum == 0 ? 7.5f : 3); car = NHVehicle.Create(kd, lum == 0 ? NHModels.Sport : 0, NHCol.Red, q, pl.Yaw, g.transform); typeof(NHPlayer).GetMethod("Enter", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(pl, new object[] { car }); dest = car.transform.position; Keys(UnityEngine.InputSystem.Key.W); Go(301, 2); break; }
                case 301: roadYaw = pl.Yaw; Log("tuş W " + car.kind + " hız " + pl.SpeedKmh.ToString("0") + " yol " + Vector3.Distance(dest, car.transform.position).ToString("0.0") + " m"); Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.D); roadYaw = car.transform.eulerAngles.y; Go(302, .8); break;
                case 302: Log("tuş W+D dönüş " + Mathf.DeltaAngle(roadYaw, car.transform.eulerAngles.y).ToString("0") + "° hız " + pl.SpeedKmh.ToString("0")); start = pl.SpeedKmh; Keys(UnityEngine.InputSystem.Key.S); Go(303, .7); break;
                case 303: Log("tuş S hız " + start.ToString("0") + " -> " + pl.SpeedKmh.ToString("0")); Keys(); typeof(NHPlayer).GetMethod("Leave", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(pl, new object[] { dest + Vector3.up * .5f }); car.gameObject.SetActive(false); if (++lum < 2) Go(300, .6); else { Behave(false); EditorApplication.isPlaying = false; } break;
                case 1 when SessionState.GetBool("NHAuto_sokak", false): NHSave.Met = true; g.Resume(); lum = 0; Go(200, 1); break;
                case 200: Day(g, true); Get<NHAtmosphere>(g, "atmo").hour = lum == 2 ? 20.5f : 14f; Go(201, lum == 1 ? 7 : 3.5); break;
                case 201: case 204: if (count != -7) { count = -7; frames = Time.frameCount; start = now; Go(step, 2.5); break; } count = 0; Log("sokak " + lum + (step == 201 ? " kalabalık" : " boş") + " FPS " + ((Time.frameCount - frames) / (now - start)).ToString("0") + " yaya " + UnityEngine.Object.FindObjectsByType<NHRig>(FindObjectsInactive.Exclude).Length); if (step == 201) { Go(202, 0); } else { Get<NHTraffic>(g, "traffic").SetCounts(54, 46); if (++lum < 2) { Vector2 u = NHWorld.ToWorld(new Vector2(9.0f, 7.75f)); g.GetType().GetMethod("Travel", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(g, new object[] { new Vector3(u.x, 0, u.y) }); Go(200, 4); } else { EditorApplication.isPlaying = false; } } break;
                case 202:
                    if (vit == null) { vit = new GameObject("SokakKamera").AddComponent<Camera>(); vit.CopyFrom(Camera.main); vit.depth = 50; vit.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>().renderPostProcessing = true; vit.nearClipPlane = .05f; count = 0; }
                    { NHRig[] rs = UnityEngine.Object.FindObjectsByType<NHRig>(FindObjectsInactive.Exclude).Where(x => x.npc).OrderBy(x => (x.transform.position - pl.WorldPos).sqrMagnitude).ToArray(); if (rs.Length > count) { Transform q = rs[count].transform; vit.fieldOfView = count == 2 ? 28 : 40; vit.transform.position = q.position + q.forward * (count == 2 ? 1.5f : 3f) + q.right * .5f + Vector3.up * 1.6f; vit.transform.LookAt(q.position + Vector3.up * (count == 2 ? 1.55f : 1f)); Log("çekim " + q.name); } } Go(203, .12); break;
                case 203: Shot("sokak" + lum + "_" + count); count++; if (count < 3) Go(202, .4); else Go(lum == 0 ? 208 : 205, .4); break;
                case 208:
                    { int[] pv = { 3, 6, 33, 20, 21, 25 }, pz = { 1, 1, 4, 2, 2, 4 }; GameObject kok = new GameObject("Pozlar"); Vector3 f0 = pl.transform.forward, r0 = pl.transform.right; for (int i = 0; i < pv.Length; i++) { Vector3 q = pl.WorldPos + f0 * 5 + r0 * ((i - 2.5f) * 1.15f); var h = NHModels.MakeHuman(pv[i], kok.transform); h.transform.position = new Vector3(q.x, pl.WorldPos.y - (pz[i] == 1 ? .42f : 0), q.z); h.transform.rotation = pl.transform.rotation * Quaternion.Euler(0, 150, 0); h.Pose(pz[i], i); } vit.transform.position = pl.WorldPos + f0 * .6f + Vector3.up * 1.5f; vit.transform.rotation = pl.transform.rotation * Quaternion.Euler(8, 0, 0); vit.fieldOfView = 50; Go(209, 1.6); break; }
                case 209: foreach (NHRig x in GameObject.Find("Pozlar").GetComponentsInChildren<NHRig>()) { Transform[] ts = x.GetComponentsInChildren<Transform>(); float Y(string n) => ts.First(k => k.name.EndsWith(":" + n)).position.y - pl.WorldPos.y; Log("poz " + x.name + " kalça " + Y("Hips").ToString("0.00") + " bilek " + Y("LeftFoot").ToString("0.00") + " / " + Y("RightFoot").ToString("0.00")); } Shot("poz"); Go(210, .4); break;
                case 210: UnityEngine.Object.Destroy(GameObject.Find("Pozlar")); Go(205, .2); break;
                case 205: NHRagdoll.Spawn(lum == 0 ? 3 : 33, pl.WorldPos + pl.transform.forward * 3f + Vector3.up * .3f, 0, pl.transform.forward * 4f + Vector3.up * 2f, g.transform); vit.transform.position = pl.WorldPos + Vector3.up * 1.7f + pl.transform.forward * .5f; vit.transform.rotation = pl.transform.rotation * Quaternion.Euler(12, 0, 0); vit.fieldOfView = 55; Go(206, 2.2); break;
                case 206: { Shot("sokak" + lum + "_3"); NHRagdoll rd = UnityEngine.Object.FindAnyObjectByType<NHRagdoll>(); Transform h = rd == null ? null : rd.GetComponentsInChildren<Transform>().FirstOrDefault(x => x.name.EndsWith(":Hips")); Log("düşen kalça yüksekliği " + (h == null ? "yok" : (h.position.y - NHWorld.HeightAt(h.position.x, h.position.z)).ToString("0.00"))); } Go(207, .4); break;
                case 207: UnityEngine.Object.Destroy(vit.gameObject); vit = null; Get<NHTraffic>(g, "traffic").SetCounts(54, 0); count = 0; Go(204, 1); break;
                case 1 when SessionState.GetBool("NHAuto_isik", false): NHSave.Met = true; g.Resume(); lum = 0; Go(100, 1); break;
                case 100: if (lum >= Lum.GetLength(0)) { EditorApplication.isPlaying = false; break; } if (Lum[lum, 2] > 0 && (lum == 0 || Lum[lum, 2] != Lum[lum - 1, 2])) { Vector3 lt = Lum[lum, 2] > 1 ? NHWorld.Ground(Get<NHSocial>(g, "social").PlacePos(2).x + 10, Get<NHSocial>(g, "social").PlacePos(2).z + 15, .3f) : new Vector3(NHWorld.ToWorld(new Vector2(9.0f, 7.75f)).x, 0, NHWorld.ToWorld(new Vector2(9.0f, 7.75f)).y); g.GetType().GetMethod("Travel", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(g, new object[] { lt }); Go(101, 5); } else Go(101, 0); break;
                case 101: { NHAtmosphere la = Get<NHAtmosphere>(g, "atmo"); Day(g, Lum[lum, 1] < 1); la.hour = Lum[lum, 0]; foreach (string n in new[] { "rain", "wet" }) typeof(NHAtmosphere).GetField(n, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(la, Lum[lum, 1]); Go(102, 3.8); break; }
                case 102: count = 0; start = now; frames = Time.frameCount; Go(103, 1.5); break;
                case 103: Log("isik " + lum + " saat " + Lum[lum, 0] + " FPS " + ((Time.frameCount - frames) / (now - start)).ToString("0")); Shot("isik" + lum); lum++; Go(100, .4); break;
                case 1: Shot("1_menu"); Go(2, 1.5); break;
                case 2: NHSave.Met = true; g.Resume(); count = 0; worst = 0; start = now; Go(3, 6); break;
                case 3: Log("FPS ort " + (count / (now - start)).ToString("0") + ", en kötü kare " + (worst * 1000).ToString("0") + " ms, konum " + pl.WorldPos); Shot("2_oyun"); Go(4, 1.5); break;
                case 4: NHRagdoll.Spawn(1, pl.WorldPos + pl.transform.forward * 3f + Vector3.up * .3f, 0, pl.transform.forward * 5f + Vector3.up * 3f, g.transform); Go(5, 1.2); break;
                case 5: Shot("3_ragdoll"); Go(6, 1.5); break;
                case 6:
                    if (spot >= Spots.Length) { Go(8, 0); break; } NHSocial so = Get<NHSocial>(g, "social");
                    if (Spots[spot] == "sohbet") { so.DebugTalk(); Go(7, .6); break; }
                    Vector3 to = Spots[spot] == "iskele" ? so.PlacePos(3) : Spots[spot] == "tekne" ? so.PlacePos(4) : Spots[spot] == "caddebostan" ? so.PlacePos(2) : Spots[spot] == "bayrak" ? NHWorld.Ground(so.PlacePos(2).x + 10, so.PlacePos(2).z + 15, .3f) : new Vector3(NHWorld.ToWorld(new Vector2(9.0f, 7.75f)).x, 0, NHWorld.ToWorld(new Vector2(9.0f, 7.75f)).y);
                    g.GetType().GetMethod("Travel", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(g, new object[] { to }); dest = to; Go(9, 5); break;
                case 9: NHSocial s2 = Get<NHSocial>(g, "social"); if (Spots[spot] != "umraniye") pl.Warp(dest + Vector3.up * .3f, Spots[spot] == "iskele" ? 82 : Spots[spot] == "tekne" ? 0 : Spots[spot] == "bayrak" ? 180 : 150); Go(15, .8); break;
                case 15: s2 = Get<NHSocial>(g, "social"); s2.Summon(true); s2.Summon(false); Day(g, Spots[spot] == "umraniye" || Spots[spot] == "bayrak"); if (Spots[spot] == "bayrak") for (int k = 0; k < 6; k++) NHVehicle.Create(NHVehicle.Kind.Car, k, k == 0 ? NHCol.Blue : k == 1 ? NHCol.White : k == 2 ? NHCol.DarkGrey : k == 3 ? NHCol.Red : NHCol.Orange, dest + new Vector3((k - 2.5f) * 3.1f, 1.2f, -8.5f), 35, g.transform); if (Spots[spot] == "umraniye") { object w = g.GetType().GetField("guns", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(g); w.GetType().GetMethod("Equip", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(w, new object[] { 3 }); } Go(7, 2.5); break;
                case 10: so1 = Get<NHSocial>(g, "social"); Key(UnityEngine.InputSystem.Key.F, false); Log("tekerlek: seçim " + sel0 + " -> " + Sel(so1) + " (" + Opts(so1) + " seçenek)"); txt0 = Get<string>(so1, "text"); Shot("5_secim"); Go(11, .6); break;
                case 11: Key(UnityEngine.InputSystem.Key.F, true); Go(12, .15); break;
                case 12: { var kb = UnityEngine.InputSystem.Keyboard.current; Log("tuş: klavye " + (kb != null) + ", açık " + kb?.enabled + ", F basılı " + kb?.fKey.isPressed + ", pencere önde " + Application.isFocused + ", ayar " + UnityEngine.InputSystem.InputSystem.settings.backgroundBehavior + "/" + UnityEngine.InputSystem.InputSystem.settings.editorInputBehaviorInPlayMode + ", süre " + typeof(NHSocial).GetField("openT", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Get<NHSocial>(g, "social"))); } Key(UnityEngine.InputSystem.Key.F, false); so1 = Get<NHSocial>(g, "social"); Log("F: " + (!so1.Open ? "sohbet kapandı" : Get<string>(so1, "text") != txt0 ? "cevap geldi" : "HATA, bir şey olmadı")); Go(13, .5); break;
                case 13: so1 = Get<NHSocial>(g, "social"); Shot("6_cevap"); if (so1.Open && ++guard < 6) { Go(11, .6); break; } Log(so1.Open ? "HATA: sohbet kapanmadı" : "sohbet F ile kapandı, fener " + typeof(NHPlayer).GetField("lamp", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(pl)); Behave(false); Go(6, .3); break;
                case 7: if (Spots[spot] == "sohbet") { so1 = Get<NHSocial>(g, "social"); sel0 = Sel(so1); guard = 0; Behave(true); Wheel(-1); Shot("4_sohbet"); spot++; Go(10, .5); break; } Shot("4_" + Spots[spot]); Log(Spots[spot] + " hedef " + dest + " konum " + pl.WorldPos + " ipucu: " + pl.Prompt); spot++; Go(6, .8); break;
                case 8: SelfTest(Get<NHSocial>(g, "social"), pl); EditorApplication.isPlaying = false; break;
            }
        }
        private static int count, sel0, guard; private static double start; private static Vector3 dest; private static NHSocial so1; private static string txt0;
        // Gerçek tuş yolunu dener: sahte klavye/fare olayı gönderir, oyun bunu oyuncudan gelmiş gibi okur.
        private static UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode eb; private static UnityEngine.InputSystem.InputSettings.BackgroundBehavior bb;
        private static void Behave(bool on) { var s = UnityEngine.InputSystem.InputSystem.settings; if (on) { eb = s.editorInputBehaviorInPlayMode; bb = s.backgroundBehavior; s.editorInputBehaviorInPlayMode = UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView; s.backgroundBehavior = UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus; } else { s.editorInputBehaviorInPlayMode = eb; s.backgroundBehavior = bb; } }
        // Pencere arkadayken kuyruk olayları düşer; durum, bir sonraki oyun güncellemesinden hemen önce doğrudan yazılır.
        private static void Push<T>(UnityEngine.InputSystem.InputDevice d, T s) where T : struct, UnityEngine.InputSystem.LowLevel.IInputStateTypeInfo { Action h = null; h = () => { if (UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType != UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic) return; UnityEngine.InputSystem.InputSystem.onAfterUpdate -= h; UnityEngine.InputSystem.LowLevel.InputState.Change(d, s); }; UnityEngine.InputSystem.InputSystem.onAfterUpdate += h; }
        private static void Wheel(float y) { if (UnityEngine.InputSystem.Mouse.current != null) Push(UnityEngine.InputSystem.Mouse.current, new UnityEngine.InputSystem.LowLevel.MouseState { scroll = new Vector2(0, y) }); }
        private static void Key(UnityEngine.InputSystem.Key k, bool down) { if (UnityEngine.InputSystem.Keyboard.current != null) Push(UnityEngine.InputSystem.Keyboard.current, down ? new UnityEngine.InputSystem.LowLevel.KeyboardState(k) : new UnityEngine.InputSystem.LowLevel.KeyboardState()); }
        private static void Yan(NHPlayer pl) { Transform t = pl.transform; vit.transform.position = t.position + t.right * 2.6f + t.forward * 1.9f + Vector3.up * 1.3f; vit.transform.LookAt(t.position + Vector3.up * .75f); }
        private static void Keys(params UnityEngine.InputSystem.Key[] k) { if (UnityEngine.InputSystem.Keyboard.current != null) Push(UnityEngine.InputSystem.Keyboard.current, new UnityEngine.InputSystem.LowLevel.KeyboardState(k)); }
        private static void Day(NeonHorizonGame g, bool on) { NHAtmosphere a = Get<NHAtmosphere>(g, "atmo"); a.autoWeather = false; a.raining = !on; a.hour = on ? 11f : 22f; if (on) foreach (string n in new[] { "rain", "wet" }) typeof(NHAtmosphere).GetField(n, BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(a, 0f); }
        private static NHVehicle car; private static Vector3 drv;
        /// <summary>Şehrin 400 m üstünde düz pistte ölçüm: hızlanma, fren, viraj, drift, toparlanma.</summary>
        private static void Track(NeonHorizonGame g)
        {
            GameObject f = GameObject.CreatePrimitive(PrimitiveType.Cube); f.transform.position = new Vector3(0, 400, 0); f.transform.localScale = new Vector3(6000, 2, 6000); f.GetComponent<Renderer>().enabled = false; Physics.SyncTransforms(); float wet = Shader.GetGlobalFloat("_NH_Wet"); Shader.SetGlobalFloat("_NH_Wet", 0); string[] nm = { "Sedan", "Hatch", "SUV", "Spor", "Taksi", "Dolmus" };
            for (int t = 0; t < 6; t++)
            {
                NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, t, NHCol.White, new Vector3(-2000, 401.05f, -2500), 0, g.transform); const float D = 1f / 60; for (int i = 0; i < 60; i++) v.Drive(Vector2.zero, false, false, D); float y = v.transform.position.y, tm = 0; while (v.Speed < 27.78f && tm < 40) { v.Drive(new Vector2(0, 1), false, false, D); tm += D; } string s = nm[t] + ": yükseklik " + y.ToString("0.00") + ", 0-100 " + tm.ToString("0.0") + " sn";
                Vector3 a = v.transform.position; float tb = 0; while (v.Speed > .5f && tb < 12) { v.Drive(new Vector2(0, -1), false, false, D); tb += D; } s += ", 100-0 " + (v.transform.position - a).magnitude.ToString("0") + " m"; for (int i = 0; i < 60 * 45 && v.transform.position.z < 2400; i++) v.Drive(new Vector2(0, 1), false, false, D); s += ", son hız " + (v.Speed * 3.6f).ToString("0");
                foreach (int fps in new[] { 30, 60, 144 }) { v.Park(new Vector3(-2000, 401.05f, -2500), 0); v.vel = Vector3.forward * 22; float d = 1f / fps, lat = 0, yp = 0; int n = fps * 4; for (int i = 0; i < n; i++) { Vector3 b = v.vel; float ya = v.transform.eulerAngles.y; v.Drive(new Vector2(1, .35f), false, false, d); if (i > n / 2) { lat += (v.vel - b).magnitude / d / 9.81f / (n / 2); yp = Mathf.Max(yp, Mathf.Abs(v.DriftAngle) * Mathf.Rad2Deg); } } s += ", viraj" + fps + " " + lat.ToString("0.00") + "g/" + yp.ToString("0") + "°"; }
                v.Park(new Vector3(-2000, 401.05f, -2500), 0); v.vel = Vector3.forward * 22; float mx = 0; for (int i = 0; i < 60; i++) { v.Drive(new Vector2(1, 1), i < 45, false, D); mx = Mathf.Max(mx, Mathf.Abs(v.DriftAngle) * Mathf.Rad2Deg); } int rec = 0; while (rec < 360 && (Mathf.Abs(v.DriftAngle) > .05f || rec < 5)) { v.Drive(new Vector2(0, .4f), false, false, D); rec++; } s += ", drift " + mx.ToString("0") + "°, toparlama " + (rec / 60f).ToString("0.0") + " sn"; Log(s); UnityEngine.Object.Destroy(v.gameObject);
            }
            Track2(g); Shader.SetGlobalFloat("_NH_Wet", wet); UnityEngine.Object.Destroy(f);
        }
        private static Vector3 road, sea; private static float roadYaw;
        private static void Ride(NeonHorizonGame g, NHPlayer pl, NHVehicle.Kind k, int type, Vector3 at, float yaw)
        {
            BindingFlags B = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; if (pl.Vehicle != null) { NHVehicle o = pl.Vehicle; typeof(NHPlayer).GetMethod("Leave", B).Invoke(pl, new object[] { at }); UnityEngine.Object.Destroy(o.gameObject); }
            pl.Warp(at + Vector3.up * .5f, yaw); car = NHVehicle.Create(k, type, NHCol.Red, at, yaw, g.transform); typeof(NHPlayer).GetMethod("Enter", B).Invoke(pl, new object[] { car }); drv = Vector3.zero;
        }
        /// <summary>Marinadaki bağlı teknelere binme, çıkış yolu ve inme noktası.</summary>
        private static void Moored(NeonHorizonGame g, NHPlayer pl)
        {
            NHTraffic tr = Get<NHTraffic>(g, "traffic"); int[] n = new int[3], go = new int[3], ex = new int[3]; BindingFlags B = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; List<NHLandmarks.Moor> ms = NHLandmarks.Moorings; int near = tr.NearBoat(NHLandmarks.BoatSpot, 5.2f);
            foreach (NHLandmarks.Moor m in ms) { if (n[m.type] >= 6) continue; int k = tr.NearBoat(m.p + Vector3.up, 5.2f); if (k < 0) continue; NHVehicle v = tr.TakeBoat(k, g.transform); n[m.type]++; float best = 0; foreach (int d in new[] { 1, -1 }) { v.Park(m.p, m.yaw); for (int i = 0; i < 60 * 8; i++) v.Drive(new Vector2(0, d), false, false, 1f / 60); best = Mathf.Max(best, (v.transform.position - m.p).magnitude); } if (best > 8) go[m.type]++; v.Park(m.p, m.yaw); typeof(NHPlayer).GetProperty("Vehicle").SetValue(pl, v); object[] a = { Vector3.zero }; if ((bool)typeof(NHPlayer).GetMethod("ExitSpot", B).Invoke(pl, a)) ex[m.type]++; typeof(NHPlayer).GetProperty("Vehicle").SetValue(pl, null); UnityEngine.Object.DestroyImmediate(v.gameObject); }
            Log("Marina: tekne noktasında yakın " + near + ", binilen " + string.Join("/", n) + ", açılabilen " + string.Join("/", go) + ", inilebilen " + string.Join("/", ex));
        }
        private static Vector3 OpenSea() { Vector3 b = NHLandmarks.BoatSpot; for (int k = 0; k < 4000; k++) { float a = k * 2.4f, r = 60 + k * 1.2f; Vector3 p = new Vector3(b.x + Mathf.Cos(a) * r, 0, b.z + Mathf.Sin(a) * r); if (Mathf.Abs(p.x) < 4300 && Mathf.Abs(p.z) < 4300 && NHWorld.Sample(NHWorld.Coast, p.x, p.z) < -420) return p; } Log("HATA: açık deniz yok"); return b; }
        /// <summary>Motor (havadaki pist) ve üç tekne (açık deniz) için ölçümler.</summary>
        private static void Track2(NeonHorizonGame g)
        {
            const float D = 1f / 60; NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Bike, 0, NHCol.Black, new Vector3(-2000, 401.05f, -2500), 0, g.transform); void Reset(float s) { v.Park(new Vector3(-2000, 401.05f, -2500), 0); v.vel = Vector3.forward * s; } for (int i = 0; i < 60; i++) v.Drive(Vector2.zero, false, false, D);
            string s1 = "Motor: yükseklik " + v.transform.position.y.ToString("0.00"); Reset(0); float t = 0; while (v.Speed < 27.8f && t < 20) { v.Drive(new Vector2(0, 1), false, false, D); t += D; } s1 += ", 0-100 " + t.ToString("0.0") + " sn"; for (int i = 0; i < 60 * 40; i++) v.Drive(new Vector2(0, 1), false, false, D); s1 += ", son hız " + (v.Speed * 3.6f).ToString("0"); Reset(27.8f); t = 0; float d0 = 0; while (v.Speed > .4f && t < 12) { v.Drive(new Vector2(0, -1), false, false, D); d0 += v.Speed * D; t += D; } s1 += ", 100-0 " + d0.ToString("0") + " m";
            foreach (int fps in new[] { 30, 60, 144 }) { Reset(20); float d = 1f / fps, y0 = 0, ln = 0; for (int i = 0; i < fps * 3; i++) { if (i == fps * 2) y0 = v.transform.eulerAngles.y; v.Drive(new Vector2(1, .25f), false, false, d); ln = Mathf.Max(ln, v.LeanAngle); } s1 += ", viraj" + fps + " yatış " + ln.ToString("0") + "° dönüş " + Mathf.DeltaAngle(y0, v.transform.eulerAngles.y).ToString("0") + "°/sn " + (v.Speed * 3.6f).ToString("0"); }
            Reset(3); float wh = 0; int down = 0; for (int i = 0; i < 90; i++) { v.Drive(new Vector2(0, 1), false, true, D); wh = Mathf.Max(wh, v.WheelieAngle); } while (v.WheelieAngle > 0 && down < 300) { v.Drive(Vector2.zero, false, false, D); down++; } s1 += ", tek teker " + wh.ToString("0") + "° iniş " + (down * D).ToString("0.0") + " sn"; Reset(18); float sl = 0; for (int i = 0; i < 50; i++) { v.Drive(new Vector2(1, 0), true, false, D); sl = Mathf.Max(sl, Mathf.Abs(v.DriftAngle) * Mathf.Rad2Deg); } int rec = 0; while (Mathf.Abs(v.DriftAngle) > .05f && rec < 400) { v.Drive(new Vector2(0, .3f), false, false, D); rec++; } s1 += ", arka kayma " + sl.ToString("0") + "° toparlama " + (rec * D).ToString("0.0"); Log(s1); UnityEngine.Object.Destroy(v.gameObject);
            sea = OpenSea(); string[] nm = { "Sürat teknesi", "Motor yat", "Yelkenli" };
            for (int k = 0; k < 3; k++) foreach (int fps in k == 0 ? new[] { 30, 60, 144 } : new[] { 60 })
            {
                float d = 1f / fps; NHVehicle b = NHVehicle.Create(NHVehicle.Kind.Boat, k, NHCol.White, sea, 0, g.transform); void At(float s) { b.Park(sea, 0); b.vel = Vector3.forward * s; } float lo = 9, hi = -9; for (int i = 0; i < fps * 8; i++) { b.Drive(Vector2.zero, false, false, d); if (i > fps * 3) { lo = Mathf.Min(lo, b.transform.position.y); hi = Mathf.Max(hi, b.transform.position.y); } } string q = nm[k] + " @" + fps + ": durgun y " + lo.ToString("0.00") + ".." + hi.ToString("0.00");
                At(0); float bow = 0, air = 0, tm = 0; for (int i = 0; i < fps * 12; i++) { b.Drive(new Vector2(0, 1), false, false, d); bow = Mathf.Max(bow, b.Trim); if (b.Speed < 10) tm += d; air = Mathf.Max(air, b.transform.position.y); } float vm = b.Speed; for (int i = 0; i < fps * 4; i++) b.Drive(new Vector2(0, 1), false, false, d); q += ", 36 km/s'e " + (tm > 11.9f ? "-" : tm.ToString("0.0") + " sn") + ", hız12 " + (vm * 3.6f).ToString("0") + ", hız16 " + (b.Speed * 3.6f).ToString("0") + ", burun " + bow.ToString("0") + "°, en yüksek " + air.ToString("0.00"); float v1 = b.Speed; Vector3 a = b.transform.position; tm = 0; while (b.Speed > 1 && tm < 60) { b.Drive(Vector2.zero, false, false, d); tm += d; } q += ", gaz kesince " + (b.transform.position - a).magnitude.ToString("0") + " m";
                At(v1); float turned = 0, py = 0, roll = 0, x0 = 0, x1 = 0; tm = 0; while (turned < 360 && tm < 90) { b.Drive(new Vector2(1, 1), false, false, d); float y = b.transform.eulerAngles.y; turned += Mathf.DeltaAngle(py, y); py = y; tm += d; x0 = Mathf.Min(x0, b.transform.position.x - sea.x); x1 = Mathf.Max(x1, b.transform.position.x - sea.x); float z = Mathf.DeltaAngle(0, b.transform.eulerAngles.z); if (Mathf.Abs(z) > Mathf.Abs(roll)) roll = z; } q += ", tam dönüş " + tm.ToString("0") + " sn çap " + (x1 - x0).ToString("0") + " m, yatış " + roll.ToString("0") + "°"; Log(q); UnityEngine.Object.Destroy(b.gameObject);
            }
        }
        private static Camera vit; private static Vector3 vr;
        /// <summary>Modelleri havadaki bir zemine dizip yakından çeker: araçlar, silahlar, tekneler.</summary>
        private static void Vitrin(NeonHorizonGame g, NHPlayer pl)
        {
            Get<NHAtmosphere>(g, "atmo").hour = 16.2f; vr = pl.WorldPos + Vector3.up * 90; Transform r = new GameObject("Vitrin").transform; r.position = vr; GameObject f = GameObject.CreatePrimitive(PrimitiveType.Cube); f.transform.SetParent(r, false); f.transform.localPosition = new Vector3(0, -.5f, 30); f.transform.localScale = new Vector3(60, 1, 110); f.GetComponent<Renderer>().sharedMaterial.color = Color.gray;
            void Put(GameObject o, float x, float z, float yaw) { o.transform.SetParent(r, false); o.transform.localPosition = new Vector3(x, 0, z); o.transform.localRotation = Quaternion.Euler(0, yaw, 0); }
            NHCol[] pc = { NHCol.Navy, NHCol.Teal, NHCol.White, NHCol.Red, NHCol.Yellow, NHCol.Cream }; for (int k = 0; k < 6; k++) Put(NHModels.MakeCar(k, pc[k], false, true, r), -6.4f + k * 2.7f, 9 + (k % 2) * .6f, k % 2 == 0 ? 150 : -28);
            Put(NHModels.MakeBike(NHCol.Red, true, r), -2.2f, 4.6f, 140); Put(NHModels.MakeBike(NHCol.Teal, false, r), 1.4f, 4.6f, -40);
            for (int k = 0; k < 9; k++) { GameObject o = ((NHMeshBuilder)typeof(NHWeapons).GetMethod("Model", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { k })).ToObject("s" + k, r, false); o.transform.localPosition = new Vector3(-.95f + (k % 3) * .85f, 1.4f - (k / 3) * .42f, 30); o.transform.localRotation = Quaternion.Euler(0, 90 + 14, 0); }
            Put(NHModels.MakeBoat(0, r), 9, 66, 40); Put(NHModels.MakeBoat(1, r), -1, 55, 50); foreach (Transform t in r) if (t.name.StartsWith("Boat")) t.localPosition += Vector3.up * 1;
            Camera m = Camera.main; vit = new GameObject("VitrinKamera").AddComponent<Camera>(); vit.CopyFrom(m); vit.depth = 50; var d = vit.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); d.renderPostProcessing = true; vit.fieldOfView = 48; vit.transform.position = vr + new Vector3(0, 2.6f, -2.5f); vit.transform.LookAt(vr + new Vector3(0, .8f, 7)); vit.nearClipPlane = .05f;
        }
        private static int Sel(NHSocial s) => (int)typeof(NHSocial).GetField("sel", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(s); private static int Opts(NHSocial s) => Get<System.Collections.IList>(s, "opts").Count;
    }
}
