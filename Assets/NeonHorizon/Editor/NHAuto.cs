using System;
using System.Collections.Generic;
using System.IO;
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
            if (c != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(On, false)) return;
            // Oyuncunun kaydı testten önceki hâline döner.
            if (SessionState.GetBool(Had, false)) PlayerPrefs.SetString("NH_save", SessionState.GetString(Save, "")); else PlayerPrefs.DeleteKey("NH_save");
            PlayerPrefs.Save(); SessionState.SetBool(On, false); Log("BITTI");
        }

        private static void Tick()
        {
            if (EditorApplication.isPlaying) { if (SessionState.GetBool(On, false)) Test(); return; }
            if (EditorApplication.timeSinceStartup < next || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
            next = EditorApplication.timeSinceStartup + 1; string f = Path.Combine(Dir, "cmd.txt"); if (!File.Exists(f)) return;
            string cmd = File.ReadAllText(f).Trim(); File.Delete(f);
            try
            {
                if (cmd == "refresh") { Log("refresh"); AssetDatabase.Refresh(); }
                else if (cmd == "probe") { File.WriteAllText(Path.Combine(Dir, "probe.txt"), NHKarakter.Build()); Log("PROBE"); }
                else if (cmd == "doku") { Log(NHBlenderAktar.Import() + "\nDOKU HAZIR"); }
                else if (cmd == "blender") { Log(NHBlenderAktar.Run() + "AKTARILDI"); }
                else if (cmd == "gercek") { Log(NHBlenderAktar.Real() + "\nGERCEK HAZIR"); }
                else if (cmd == "urp") { NHSetup.Urp(); Log("URP HAZIR"); }
                else if (cmd == "portre") { Portrait(); Log("PORTRE"); }
                else if (cmd == "setup") { KeepOpenScene(); NHSetup.BuildScene(); Log("SAHNE KURULDU: " + SceneManager.GetActiveScene().path); }
                else if (cmd == "test" || cmd == "isik")
                {
                    KeepOpenScene(); SessionState.SetBool(Had, PlayerPrefs.HasKey("NH_save")); SessionState.SetString(Save, PlayerPrefs.GetString("NH_save", ""));
                    SessionState.SetFloat(T0, (float)EditorApplication.timeSinceStartup); SessionState.SetBool(On, true); SessionState.SetBool("NHAuto_isik", cmd == "isik"); step = lum = spot = 0; mark = 0; seen.Clear(); Log("TEST BASLADI"); EditorApplication.isPlaying = true;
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
        private static void Shot(string n) => ScreenCapture.CaptureScreenshot(Path.Combine(Dir, n + ".png"));
        private static int lum; private static readonly float[,] Lum = { { 7.2f, 0, 0 }, { 12f, 0, 0 }, { 18.3f, 0, 0 }, { 22f, 1, 0 }, { 11f, 0, 1 }, { 17.6f, 0, 1 }, { 18.4f, 0, 2 }, { 22f, 0, 2 } };
        private static void Go(int s, double wait) { step = s; mark = EditorApplication.timeSinceStartup + wait; }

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
            if (step == 3) { if (Time.frameCount != frames) { frames = Time.frameCount; count++; worst = Mathf.Max(worst, Time.unscaledDeltaTime); } }
            if (now < mark) return; NHPlayer pl = Get<NHPlayer>(g, "player");
            switch (step)
            {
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
        private static void Day(NeonHorizonGame g, bool on) { NHAtmosphere a = Get<NHAtmosphere>(g, "atmo"); a.autoWeather = false; a.raining = !on; a.hour = on ? 11f : 22f; if (on) foreach (string n in new[] { "rain", "wet" }) typeof(NHAtmosphere).GetField(n, BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(a, 0f); }
        private static int Sel(NHSocial s) => (int)typeof(NHSocial).GetField("sel", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(s); private static int Opts(NHSocial s) => Get<System.Collections.IList>(s, "opts").Count;
    }
}
