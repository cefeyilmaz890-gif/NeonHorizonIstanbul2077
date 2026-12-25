using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// NEON HORIZON — İSTANBUL 2077. Tek giriş noktası: boş bir GameObject'e ekle, Play'e bas.
    /// Menü: Neon Horizon > 1 - Sahneyi Kur
    /// </summary>
    [DisallowMultipleComponent]
    public class NeonHorizonGame : MonoBehaviour
    {
        [Header("Dünya")] public int seed = 2077;
        [Tooltip("Tam detay chunk yarıçapı (250 m). 2 = 5x5 chunk. Güçlü ekran kartı: 3, zayıf: 1")][Range(1, 4)] public int nearRadius = 2;
        [Tooltip("Balkon, ağaç, lamba, tabela gibi küçük objelerin görünme mesafesi")][Range(100, 900)] public float propDistance = 420f;
        [Header("Canlılık")][Range(0, 120)] public int trafficCars = 54; [Range(0, 120)] public int pedestrians = 46;
        [Header("Atmosfer")][Range(0, 24)] public float startHour = 21.5f; [Tooltip("Bir oyun gününün gerçek dakikası")][Range(1, 120)] public float dayLengthMinutes = 24f; public bool startWithRain = true; public bool dynamicWeather = true;
        [Tooltip("Aynı anda yanan gerçek ışık sayısı (Forward+ gerekir)")][Range(0, 120)] public int neonLights = 36; [Tooltip("Islak zemin için gerçek zamanlı yansıma")] public bool realtimeReflections = true;

        private NHStreamer streamer; private NHTraffic traffic; private NHPlayer player; private NHAtmosphere atmo; private NHHud hud; private Camera cam; private bool running; private Transform root; private NHMap map; private NHAudio sound; private NHMenu menu; private float orbit; private NHLife life; private NHShop shop; private NHTransit transit; private NHWeapons guns; private NHSocial social; private NHSiberSistem siber; private NHPolis polis; private NHOlaylar olaylar; private NHTabela tabela; private NHSokak sokak; private NHGelisim gelisim; private NHOgretici ogretici; private NHFoto foto; private NHIs isler; private bool nazarDene; private NHCim cim; private bool cimDene; private static bool hemen; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => hemen = false;

        private void Start() => StartCoroutine(Boot());

        private T Make<T>(string n) where T : Component { GameObject g = new GameObject(n); g.transform.SetParent(root, false); return g.AddComponent<T>(); }

        private IEnumerator Boot()
        {
            Basladi = false; UnityEngine.Scripting.GarbageCollector.incrementalTimeSliceNanoseconds = 1000000;   /* çöp toplama karede en çok 1 ms */ root = transform; root.SetPositionAndRotation(Vector3.zero, Quaternion.identity); root.localScale = Vector3.one; cam = Camera.main; if (cam == null) { cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); }
            cam.nearClipPlane = .12f; cam.farClipPlane = 9000f; cam.transform.SetParent(null); Time.timeScale = 1; LoadSettings(); sound = Make<NHAudio>("Ses"); sound.Setup(); hud = Make<NHHud>("HUD"); hud.cam = cam; hud.loadingText = "Topoğrafya ve kıyı şeridi hesaplanıyor..."; yield return null; int sd = seed;
            NHBlend.Preload(); NHWorld.Raw = Resources.Load<TextAsset>("NeonHorizon/harita").bytes; TextAsset bo = Resources.Load<TextAsset>("NeonHorizon/bosluk"); NHBosluk.Ham = bo != null ? bo.bytes : null; Task init = Task.Run(() => { NHWorld.Init(sd); NHNav.Build(); NHTransit.Plan(); }); NHSave.Load(); while (!init.IsCompleted) { hud.loading = NHWorld.Progress * .45f; yield return null; } if (init.IsFaulted) { Debug.LogException(init.Exception); hud.loadingText = "HATA: Console penceresine bak"; yield break; }
            hud.loadingText = "Malzemeler..."; yield return null; NHModels.ClearCache(); NHMaterials.Create(); hud.loading = .4f; hud.loadingText = "Köprü, marina, kuleler..."; yield return null;
            BuildStatics(root, true); NHKiraat.OnleriHazirla(); hud.loading = .46f; yield return null; streamer = Make<NHStreamer>("Sehir_Streaming"); streamer.nearRadius = NHSettings.Near; streamer.propDistance = NHSettings.Prop; hud.loadingText = "100 km² şehir silüeti..."; int n = NHWorld.Chunks * NHWorld.Chunks; NHChunkData[] far = new NHChunkData[n];
            Task ft = Task.Run(() => Parallel.For(0, n, i => far[i] = NHChunkData.BuildFar(i % NHWorld.Chunks, i / NHWorld.Chunks))); while (!ft.IsCompleted) { hud.loading = Mathf.MoveTowards(hud.loading, .7f, Time.unscaledDeltaTime * .06f); yield return null; } if (ft.IsFaulted) { Debug.LogException(ft.Exception); hud.loadingText = "HATA: Console penceresine bak"; yield break; }
            for (int i = 0; i < n; i++) { streamer.AddFar(far[i]); far[i] = null; if (i % 40 == 39) { hud.loading = Mathf.Lerp(.7f, .85f, i / (float)n); yield return null; } }
            for (int i = 0; i < NHStreamer.Blok; i++) { streamer.BlokKur(i); if (i % 10 == 9) yield return null; }
            atmo = Make<NHAtmosphere>("Atmosfer"); atmo.hour = Test || NHSave.Saat < 0 ? startHour : NHSave.Saat % 24; atmo.dayMinutes = NHSettings.Day; atmo.raining = startWithRain; atmo.autoWeather = dynamicWeather; atmo.lightCount = NHSettings.Lights; atmo.reflections = NHSettings.Reflections; atmo.streamer = streamer; atmo.Setup(cam);
            hud.loadingText = "Trafik, NPC'ler, vapurlar..."; yield return null; traffic = Make<NHTraffic>("Canli_Dunya"); traffic.cars = NHSettings.Cars; traffic.people = NHSettings.Peds; traffic.Setup(); transit = Make<NHTransit>("Toplu_Tasima_Araclari"); transit.traffic = traffic; transit.Setup(); traffic.transit = transit; life = Make<NHLife>("Mekanlar"); NHPeyzajEsya.Kur(root); life.Setup(); yield return null;
            hud.loadingText = "Şehir haritası çiziliyor..."; map = Make<NHMap>("Harita"); Task<Color32[]> mt = Task.Run(() => NHMap.RenderBase()); while (!mt.IsCompleted) yield return null; if (mt.IsFaulted) { Debug.LogException(mt.Exception); hud.loadingText = "HATA: Console penceresine bak"; yield break; } map.Setup(mt.Result); yield return null;
            Vector3 sp = SpawnPoint(NHWorld.ToWorld(NHMapData.LM_SPAWN), out float yaw); if (!Test && NHSave.KonumVar(out Vector2 son)) { Vector3 s2 = SpawnPoint(son, out float y2); if ((new Vector2(s2.x, s2.z) - son).sqrMagnitude < 260f * 260f) { sp = s2; yaw = y2; } } hud.loadingText = "Başlangıç bölgesi yükleniyor..."; float tm = 0; while ((!streamer.ReadyAt(sp) || streamer.Loaded < 9) && tm < 40f) { streamer.Tick(sp, 2); tm += Time.unscaledDeltaTime; hud.loading = Mathf.Lerp(.86f, .99f, streamer.Loaded / 9f); yield return null; }
            player = NHPlayer.Create(sp + Vector3.up * .4f, yaw, cam, traffic, root); traffic.player = player; player.streamer = streamer; traffic.focus = player.transform; atmo.focus = cam.transform; atmo.Talking = () => social != null && social.Open; hud.player = player; hud.atmo = atmo; hud.onTravel = Travel; Vehicles(sp, yaw); shop = Make<NHShop>("Alisveris"); shop.player = player; shop.hud = hud; shop.atmo = atmo; shop.life = life; shop.game = this; shop.cam = cam; guns = Make<NHWeapons>("Silahlar"); guns.player = player; guns.hud = hud; guns.traffic = traffic; guns.life = life; guns.cam = cam; NHSiber.Bagla(() => NHSave.Siber, s => NHSave.Siber = s); NHLootSystem.Create(player, hud, traffic, guns, cam, root, NHSave.Loot, s => NHSave.Loot = s); NHLootFight.Panic = traffic.Panic; guns.Setup(); social = Make<NHSocial>("Sosyal_Hayat"); social.player = player; social.hud = hud; social.traffic = traffic; social.atmo = atmo; social.life = life; social.map = map; social.streamer = streamer; social.Setup(); siber = NHSiberSistem.Kur(root, player, hud, traffic, cam); for (int i = 0; i < NHCipci.Hepsi.Length; i++) map.CipciEkle(NHCipci.Hepsi[i].ad, siber.CipciYeri(i)); NHDefne.KayitOku = () => NHSave.Diyalog; NHDefne.KayitYaz = s => NHSave.Diyalog = s; NHDefne.Kur(root, player, hud, atmo, map, social); polis = NHPolis.Kur(root, player, hud, traffic, atmo); olaylar = NHOlaylar.Kur(root, player, hud, traffic, atmo); player.social = social; player.life = life; player.shop = shop; player.transit = transit; life.player = player; transit.player = player; shop.SpawnOwned(NHWorld.Ground(sp.x, sp.z, .3f) + Quaternion.Euler(0, yaw, 0) * new Vector3(-4.1f, .2f, -9f), yaw); map.player = player; hud.map = map; sound.player = player; sound.traffic = traffic; sound.atmo = atmo; menu = Make<NHMenu>("Menu"); menu.hud = hud; menu.game = this; ApplySettings(); foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (mb is NHHud || mb is NHSocial || mb is NHPolis || mb is NHLootFight || mb is NHHikaye || mb is NHIs || mb is NHGelisim || mb is NHFoto || mb is NHOgretici || mb is NHWeapons) mb.useGUILayout = false;   /* hiçbiri GUILayout kullanmıyor: ekran yazıları karede iki yerine bir kez işlenir */ hud.done = true; running = true; ToMenu(NHMenu.Page.Main); Basladi = true; if (hemen) { hemen = false; Resume(); }
        }

        /// <summary>Statik yapılar + deniz. Editör önizlemesi de bunu kullanır.</summary>
        public static void BuildStatics(Transform root, bool colliders)
        {
            Transform t = new GameObject("Ozel_Yapilar").transform; t.SetParent(root, false); foreach (NHLandmarks.Part p in NHLandmarks.Build()) { if (p.m.Empty) continue; foreach (NHLandmarks.Parked q in p.cars) NHPark.Dok(p.m, q.at, q.type, q.paint); GameObject g = p.m.ToObject(p.name, t, p.name != "Ufuk"); if (colliders) p.c.AddTo(g); }
            const int Q = 96; const float S = 28000f; Vector3[] v = new Vector3[(Q + 1) * (Q + 1)]; int[] ix = new int[Q * Q * 6]; int k = 0; for (int z = 0; z <= Q; z++) for (int x = 0; x <= Q; x++) v[z * (Q + 1) + x] = new Vector3((x / (float)Q - .5f) * S, 0, (z / (float)Q - .5f) * S); for (int z = 0; z < Q; z++) for (int x = 0; x < Q; x++) { int a = z * (Q + 1) + x; ix[k++] = a; ix[k++] = a + Q + 1; ix[k++] = a + 1; ix[k++] = a + 1; ix[k++] = a + Q + 1; ix[k++] = a + Q + 2; }
            Mesh m = new Mesh { name = "Marmara" }; m.vertices = v; m.triangles = ix; m.RecalculateNormals(); m.RecalculateBounds(); GameObject w = new GameObject("Marmara_Denizi"); w.transform.SetParent(root, false); w.AddComponent<MeshFilter>().sharedMesh = m; MeshRenderer r = w.AddComponent<MeshRenderer>(); r.sharedMaterial = NHMaterials.Water; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
        }

        /// <summary>İstenen noktaya en yakın, bina içinde/yolda olmayan kaldırım noktası.</summary>
        public static Vector3 SpawnPoint(Vector2 want, out float yaw)
        {
            Vector3 o = NHWorld.Ground(want.x, want.y, .3f); yaw = 0; float best = 1e9f;
            for (int ring = 0; ring < 4 && best > 1e8f; ring++) for (int k = 0; k < (ring == 0 ? 1 : 8); k++)
            {
                float a = k * Mathf.PI / 4; NHWorld.Edge e = NHWorld.Nearest(want.x + Mathf.Cos(a) * ring * 45, want.y + Mathf.Sin(a) * ring * 45, 420, 0x1E, out _, out float s0); if (e == null || e.bridge) continue;
                for (float t = Mathf.Max(e.ta + 2, s0 - 40); t < Mathf.Min(e.len - e.tb - 2, s0 + 40); t += 3) for (int sd = -1; sd <= 1; sd += 2) { Vector3 p = e.At(t, out Vector3 d); if (sd < 0 && e.one) continue; Vector3 r = new Vector3(d.z, 0, -d.x).normalized * sd; p += r * (e.w * .5f + Mathf.Max(1.1f, e.Walk * .6f)); if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < .2f || NHChunkData.InBld(p.x, p.z, .7f)) continue; float q = (new Vector2(p.x, p.z) - want).sqrMagnitude; if (q < best) { best = q; o = NHWorld.Ground(p.x, p.z, .25f); yaw = Mathf.Atan2(d.x * sd, d.z * sd) * Mathf.Rad2Deg; } }
            }
            return o;
        }

        private void Vehicles(Vector3 sp, float yaw)
        {
            Quaternion q = Quaternion.Euler(0, yaw, 0); Vector3 At(float x, float z) { Vector3 p = sp + q * new Vector3(x, 0, z); return NHWorld.Ground(p.x, p.z, .3f); }
            NHVehicle.Create(NHVehicle.Kind.Car, NHModels.Sport, NHCol.Magenta, At(-4.1f, 6f), yaw, root); NHVehicle.Create(NHVehicle.Kind.Bike, 0, NHCol.Black, At(-3.6f, -1.5f), yaw, root); NHVehicle.Create(NHVehicle.Kind.Car, NHModels.Suv, NHCol.Navy, At(-4.1f, 13.5f), yaw, root);
            // Kalamış ponton uçlarına ve iskelelere sürat tekneleri
            int made = 0; Vector2 mc = NHWorld.ToWorld(NHMapData.LM_KALAMIS_MARINA); List<Vector2> want = new List<Vector2> { mc }; foreach (NHMapData.PierDef d in NHMapData.Piers) want.Add(NHWorld.ToWorld(d.p));
            foreach (Vector2 w in want) for (int k = 0; k < 160; k++) { float a = k * 2.4f, r = 4f + k * 1.6f; Vector2 p = w + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; if (NHWorld.Sample(NHWorld.Coast, p.x, p.y) > -20f) continue; bool ok = true; foreach (NHLandmarks.Moor m in NHLandmarks.Moorings) if ((new Vector2(m.p.x, m.p.z) - p).sqrMagnitude < 260f) ok = false; if (!ok) continue; if (Physics.CheckBox(new Vector3(p.x, 1f, p.y), new Vector3(2f, 1f, 4.5f))) continue; NHVehicle.Create(NHVehicle.Kind.Boat, 0, NHCol.White, new Vector3(p.x, 0, p.y), 0, root); made++; break; }
        }

        private void Travel(Vector3 p) => StartCoroutine(TravelCo(p));
        private IEnumerator TravelCo(Vector3 p)
        {
            Vector3 t; if (NHWorld.IsWater(p.x, p.z)) t = new Vector3(p.x, .2f, p.z); else { t = SpawnPoint(new Vector2(p.x, p.z), out float _); if ((new Vector2(t.x, t.z) - new Vector2(p.x, p.z)).sqrMagnitude > 260f * 260f) t = new Vector3(p.x, NHWorld.SurfaceY(p.x, p.z) + .4f, p.z); }
            running = false; player.Frozen = true; hud.done = false; hud.loadingText = NHWorld.DistrictName(t) + " yükleniyor..."; float tm = 0; while (!streamer.ReadyAt(t) && tm < 25f) { streamer.Tick(t, 2); tm += Time.unscaledDeltaTime; hud.loading = Mathf.Clamp01(tm / 2.5f); yield return null; } if (Physics.Raycast(t + Vector3.up * 60f, Vector3.down, out RaycastHit h, 120f, ~(1 << 2))) t.y = Mathf.Max(t.y, h.point.y < t.y + 3f ? h.point.y + .1f : t.y);
            player.Teleport(t); NHOlaylar.Kapat(); player.Frozen = false; hud.done = true; running = true;
        }

        // ------------------------------------------------------------ AYAR / DURUM
        public void LoadSettings() => NHSettings.Load(nearRadius, propDistance, neonLights, trafficCars, pedestrians, dayLengthMinutes, realtimeReflections);
        public void ApplySettings()
        {
            QualitySettings.vSyncCount = NHSettings.VSync ? 1 : 0; Application.targetFrameRate = 144; streamer.nearRadius = NHSettings.Near; streamer.propDistance = NHSettings.Prop; atmo.dayMinutes = NHSettings.Day; atmo.Configure(NHSettings.Lights, NHSettings.Reflections); traffic.SetCounts(NHSettings.Cars, NHSettings.Peds);
        }
        private void ToMenu(NHMenu.Page p) { menu.Show(p); hud.hidden = true; player.Frozen = true; NHInput.Lock(false); Time.timeScale = p == NHMenu.Page.Pause ? 0 : 1; }
        /// <summary>Kaydı sıfırlar ve şehri baştan yükler; menüye uğramadan başlar.</summary>
        /// <summary>Açılınca menüde beklemeden oyuna girer.</summary>
        public static void HemenBasla() => hemen = true; public static bool Basladi { get; private set; }
        public void YeniOyun() { running = false; NHSave.YeniOyun(); hemen = true; Time.timeScale = 1; UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex); }
        public void YuvaAc(int i) { running = false; NHSave.YuvaSec(i); hemen = true; Time.timeScale = 1; UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex); }
        public void Resume() { menu.Show(NHMenu.Page.None); hud.hidden = false; player.Frozen = false; Time.timeScale = 1; NHInput.Lock(true); }
        public void Quit()
        {
            NHSettings.Save(); Time.timeScale = 1;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        private void OnDestroy() => Time.timeScale = 1;

        /// <summary>Otomatik testte oyun hep aynı yerden ve saatten başlar.</summary>
#if UNITY_EDITOR
        private static bool Test => UnityEditor.SessionState.GetBool("NHAuto_on", false) || NHSurum.Acik;
#else
        private static bool Test => NHSurum.Acik;
#endif
        private void OnApplicationQuit() { if (running && !Test && player != null) NHSave.Oto(player.transform.position, atmo.hour, 0, true); }
        private static readonly Unity.Profiling.ProfilerMarker olcA = new Unity.Profiling.ProfilerMarker("NH Sehir"), olcB = new Unity.Profiling.ProfilerMarker("NH Isler"), olcC = new Unity.Profiling.ProfilerMarker("NH Canli");
        private void Update()
        {
            if (sound != null) { sound.Quiet = !running || menu != null && menu.page != NHMenu.Page.None || hud.MapOpen; sound.Tick(Time.unscaledDeltaTime); } if (!running) return; float dt = Mathf.Min(Time.deltaTime, .1f), ut = Mathf.Min(Time.unscaledDeltaTime, .1f);
            if (!Test) NHSave.Oto(player.transform.position, atmo.hour, ut); NHHile.Bak();
            if (menu.page != NHMenu.Page.None)
            {
                if (menu.page == NHMenu.Page.Main) Time.timeScale = 1; else if (menu.page == NHMenu.Page.Pause && !menu.ClosedThisFrame && NHInput.Down(NHKey.Esc)) { Resume(); return; }
                if (Time.timeScale > 0) { orbit += ut * 5f; Vector3 c = player.WorldPos; float a = orbit * Mathf.Deg2Rad; Vector3 p = c + new Vector3(Mathf.Cos(a) * 170f, 72f, Mathf.Sin(a) * 170f); p.y = Mathf.Max(p.y, NHWorld.HeightAt(p.x, p.z) + 45f); cam.transform.position = p; cam.transform.rotation = Quaternion.LookRotation(c + Vector3.up * 26f - p, Vector3.up); cam.fieldOfView = 55; }
            }
            else
            {
                bool tel = NHTelefon.Mesgul, dolu = hud.MapOpen || shop.Open || social.Open || tel; if (foto == null) foto = NHFoto.Kur(root, player, hud, cam); if (foto.Tick(ut, !dolu && !NHSiberSistem.Acik && !NHLootSystem.Open)) { atmo.Tick(0); return; } if (!NHSiberSistem.Acik && NHLootSystem.Tick(dt, dolu)) { streamer.Tick(player.WorldPos, 1); atmo.Tick(dt); return; } bool cipci = NHSiberSistem.Acik; siber.Tick(dt, dolu); if (cipci || NHSiberSistem.Acik) { streamer.Tick(player.WorldPos, 1); atmo.Tick(dt); return; } bool wasMap = dolu || NHSiberSistem.Tarama; if (!hud.MapOpen && !shop.Open && !tel) social.Tick(dt); shop.Tick(dt); guns.Blocked = shop.Open || hud.MapOpen || wasMap; guns.Tick(dt); if (!shop.Open && !social.Open && !tel) hud.Tick(ut); if (!hud.MapOpen && !shop.Open && !social.Open && !tel) { if (NHInput.Down(NHKey.T)) atmo.Fast = !atmo.Fast; if (NHInput.Down(NHKey.N)) atmo.NextPreset(); if (NHInput.Down(NHKey.R) && !guns.Armed) atmo.ToggleRain(); if (NHInput.Down(NHKey.Q)) NHHud.Toast("♪ " + sound.NextTrack()); if (!wasMap && NHInput.Down(NHKey.Esc)) { ToMenu(NHMenu.Page.Pause); return; } if (NHInput.Click && !NHInput.Locked) NHInput.Lock(true); } map.Tick(ut, hud.MapOpen);
            }
            olcA.Begin(); streamer.Tick(player.WorldPos, 1); if (tabela == null) tabela = Make<NHTabela>("Mekan_Tabelalari"); tabela.Tick(player.WorldPos, dt); if (!cimDene) { cimDene = true; cim = NHCim.Kur(root, cam); } if (cim != null) cim.Tick(); if (!nazarDene) { nazarDene = true; NHNazar.Kur(root); if (!NHSave.Egitim) ogretici = NHOgretici.Kur(root, player, hud, map); } if (ogretici != null && menu.page == NHMenu.Page.None && !ogretici.Tick(Time.unscaledDeltaTime)) { Destroy(ogretici.gameObject); ogretici = null; } olcA.End(); olcB.Begin(); if (gelisim == null) gelisim = NHGelisim.Kur(root, player, hud); if (isler == null) { isler = NHIs.Kur(root, player, hud, map, traffic); NHHikaye.Kur(root, player, hud, map); NHBolge.Kur(root, player, map, atmo); NHMahalleli.Kur(root, player, atmo); NHSuAlti.Kur(root, player); new GameObject("Kol").AddComponent<NHKol>().menu = menu; } NHTaksi.Kur(root, player, traffic, hud, atmo); if (menu.page == NHMenu.Page.None && !social.Open && !shop.Open) { isler.Tick(dt); NHHaber.Tick(dt, atmo.hour, player); NHMetin.Soz(dt, player, isler.gorev); NHMetin.Tick(dt, player, isler.Durum == NHIs.Tur.Yaris); } if (menu.page == NHMenu.Page.None) gelisim.Tick(Time.timeScale > 0 ? dt : 0); olcB.End(); olcC.Begin(); if (sokak == null) sokak = NHSokak.Kur(root, player, atmo); if (Time.timeScale > 0) sokak.Tick(dt); if (Time.timeScale > 0) { traffic.Tick(dt); transit.Tick(dt); life.Tick(dt); if (menu.page == NHMenu.Page.None) { polis.Tick(dt); olaylar.Tick(dt); NHCarpma.Tick(dt, player, traffic, root); } } olcC.End(); atmo.Tick(dt);
        }
    }
}
