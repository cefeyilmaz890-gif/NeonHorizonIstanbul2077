using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>GTA tarzı harita: detay karoları, simgeler, hedef + rota, dönen mini harita, kaydır/yakınlaştır tam ekran harita.</summary>
    public class NHMap : MonoBehaviour
    {
        public struct Poi { public string name; public Vector2 p; public int icon, cat; public bool gir; }
        public static readonly string[] Cats = { "Simge Yapılar", "Şirketler", "Marina ve İskeleler", "Camiler", "Araçların", "Yeme İçme ve Eğlence", "Alışveriş ve Oto", "Kamu Hizmetleri", "Toplu Taşıma", "İşaretlerin", "Çipçiler (Ripper Doktor)" };
        public readonly bool[] show = { true, true, true, true, true, true, true, true, true, true, true }; public readonly List<Poi> pois = new List<Poi>();
        public NHPlayer player; public bool HasTarget { get; private set; } public Vector2 Target { get; private set; } public float RouteLength { get; private set; }
        private const int TS = 512; private const float TM = 500f; private const int BS = 4096; private Texture2D baseTex, icons; private Material mat; public RenderTexture Mini { get; private set; } public RenderTexture Full { get; private set; }
        private class Tl { public Texture2D t; public int used; } private readonly Dictionary<int, Tl> tiles = new Dictionary<int, Tl>(); private readonly HashSet<int> pend = new HashSet<int>(); private readonly ConcurrentQueue<KeyValuePair<int, Color32[]>> done = new ConcurrentQueue<KeyValuePair<int, Color32[]>>();
        private List<Vector2> route = new List<Vector2>(); private int prog; private float reT; private Task<List<Vector2>> job; public Vector2 center; public float mpp = 6f; private float dragged; private bool sel; private Vector2 selP; private string selName = ""; private float miniM = 1.3f; private GUIStyle st;

        /// <summary>Arka plan: 4096 px genel harita (64 parça paralel).</summary>
        public static Color32[] RenderBase()
        {
            Color32[] o = new Color32[BS * BS]; const int Q = 8, S = BS / Q; float m = NHWorld.Size / BS; Parallel.For(0, Q * Q, i => { int tx = i % Q, tz = i / Q; Color32[] t = NHMapRender.Tile(tx * S * m - NHWorld.Half, tz * S * m - NHWorld.Half, m, S); for (int y = 0; y < S; y++) System.Array.Copy(t, y * S, o, (tz * S + y) * BS + tx * S, S); }); return o;
        }
        public void Setup(Color32[] b)
        {
            baseTex = new Texture2D(BS, BS, TextureFormat.RGBA32, true) { name = "NH_CityMap", wrapMode = TextureWrapMode.Clamp, anisoLevel = 1 }; baseTex.SetPixels32(b); baseTex.Apply(true, true); icons = Resources.Load<Texture2D>("NeonHorizon/NH_Icons"); Shader s = Resources.Load<Shader>("NeonHorizon/Shaders/NHMapGL"); if (s == null) s = Shader.Find("UI/Default"); mat = new Material(s); Mini = new RenderTexture(440, 440, 0, RenderTextureFormat.ARGB32) { name = "NH_MiniMap" };
            void P(string n, Vector2 w, int ic, int cat) => pois.Add(new Poi { name = n, p = w, icon = ic, cat = cat }); void R(string r, string n, int ic, int cat) => P(n, NHWorld.GetReserve(r).c, ic, cat);
            NHWorld.Edge br = null; foreach (NHWorld.Edge e in NHWorld.Edges) if (e.bridge && e.cls == 0 && NHWorld.HeightAt(e.Mid.x, e.Mid.z) < -3 && (br == null || e.len > br.len)) br = e; if (br != null) P("Boğaz Köprüsü", Flat(br.Mid), 11, 0); P("Kız Kulesi", NHWorld.ToWorld(NHMapData.LM_KIZ_KULESI), 15, 0); R("CAMLICA_KULESI", "Çamlıca Kulesi", 5, 0); R("CAMLICA_CAMII", "Çamlıca Camii", 4, 0); R("MEYDAN_KADIKOY", "Kadıköy Meydanı", 10, 0); R("HAYDARPASA_GAR", "Haydarpaşa Garı", 7, 0); R("STADYUM", "Stadyum", 8, 0); R("POLONEZ_LAB", "Polonez Araştırma Tesisi", 9, 0);
            foreach (NHMapData.Campus c in NHMapData.Campuses) P(NHNames.Pretty(c.name), NHWorld.ToWorld(c.c), 6, 1); foreach (NHWorld.Reserve q in NHWorld.Reserves) if (q.name == "SANAYI_0") P("Oto Sanayi", q.c, 29, 6); foreach (NHWorld.Edge z in NHPazar.Sokaklar()) P("Semt Pazarı" + (z.name.Length > 0 ? ", " + z.name : ""), new Vector2(z.Mid.x, z.Mid.z), 10, 6); P("Kalamış Marina", NHWorld.ToWorld(NHMapData.LM_KALAMIS_MARINA), 3, 2); P("Kadıköy Balıkçı İskelesi", new Vector2(NHLandmarks.FishSpot.x, NHLandmarks.FishSpot.z), 2, 2); P("Teknen", new Vector2(NHLandmarks.BoatSpot.x, NHLandmarks.BoatSpot.z), 3, 2); foreach (NHMapData.PierDef d in NHMapData.Piers) P(d.title + " İskelesi", NHWorld.ToWorld(d.p), 2, 2); foreach (NHVenues.Venue v in NHVenues.All) { P(v.name, v.c, v.icon, v.icon >= 23 && v.icon <= 25 ? 7 : v.icon == 21 || v.icon == 22 || v.icon >= 26 ? 6 : 5); Poi g = pois[pois.Count - 1]; g.gir = true; pois[pois.Count - 1] = g; } foreach (NHWorld.Dec d in NHWorld.Decors) if (d.kind == 0) { Vector3 c = NHChunkData.DecorMatrix(d).MultiplyPoint3x4(Vector3.zero); P("Semt Pazarı", Flat(c), 31, 6); } R("CAMI_USKUDAR", "Üsküdar Camii", 4, 3); R("CAMI_KADIKOY", "Kadıköy Camii", 4, 3); R("CAMI_UMRANIYE", "Ümraniye Camii", 4, 3);
            // İçine girilen odalar ve çay evleri: uzaktan da görünür
            foreach (NHOda.Kapi k in NHOda.Kapilar()) { if (k.tur == NHOda.Tur.Plak || k.tur == NHOda.Tur.Depo) continue; int ic = k.tur == NHOda.Tur.Cami ? 4 : k.tur == NHOda.Tur.Waffle || k.tur == NHOda.Tur.Seker ? 17 : k.tur == NHOda.Tur.Metro ? 7 : 10; int e = pois.FindIndex(q => q.icon == ic && (q.p - k.p).sqrMagnitude < 90 * 90); if (e >= 0) { Poi g = pois[e]; g.gir = true; pois[e] = g; } else pois.Add(new Poi { name = k.ad, p = k.p, icon = ic, cat = ic == 4 ? 3 : 5, gir = true }); }
            foreach (int i in NHKiraat.Yerler()) { NHWorld.Poi q = NHWorld.Pois[i]; pois.Add(new Poi { name = q.name, p = q.p, icon = 16, cat = 5, gir = true }); }
        }

        // ------------------------------------------------------------ ÇİPÇİLER (siber implant doktorları)
        private const int CipCat = 10, CipIkon = 32; private Texture2D cipTex;
        public void CipciEkle(string ad, Vector3 p) => pois.Add(new Poi { name = ad + " (çipçi)", p = Flat(p), icon = CipIkon, cat = CipCat, gir = true });
        /// <summary>İkon tablosu dolu olduğundan çip simgesi burada çizilir: pembe daire, beyaz çip.</summary>
        private static Texture2D CipCiz()
        {
            const int N = 128; Color32[] c = new Color32[N * N]; Color ic = new Color(.78f, .05f, .42f), be = Color.white;
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = Mathf.Abs(x + .5f - 64), v = Mathf.Abs(y + .5f - 64), r = Mathf.Sqrt(u * u + v * v), k = Mathf.Max(u, v), l = Mathf.Min(u, v); bool bacak = k >= 28 && k < 40 && (l < 3 || l > 11 && l < 17), cip = k < 28 && k >= 21 || k < 10 || bacak;
                Color q = r > 49 ? be : cip ? be : ic; q.a = Mathf.Clamp01(57 - r); c[y * N + x] = q;
            }
            Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "NH_CipIkon", wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(c); t.Apply(true, true); return t;
        }
        private void Cipciler(float s)
        {
            if (!show[CipCat]) return; if (cipTex == null) cipTex = CipCiz(); GL.End(); Tex(cipTex); GL.Begin(GL.QUADS); GL.Color(Color.white); float h = s * .56f;
            foreach (Poi p in pois) if (p.icon == CipIkon) { Vector2 q = S(p.p); if (!In(q, s)) continue; V(q + new Vector2(-h, h), 0, 0); V(q + new Vector2(-h, -h), 0, 1); V(q + new Vector2(h, -h), 1, 1); V(q + new Vector2(h, h), 1, 0); }
            GL.End(); Tex(icons); GL.Begin(GL.QUADS);
        }

        // ------------------------------------------------------------ OYUNCUNUN İŞARETLERİ (kayıt: x,z;x,z)
        private const int IsCat = 9; private bool isOku;
        private void IsaretOku() { isOku = true; int n = 0; foreach (string s in NHSave.Isaret.Split(';')) { string[] q = s.Split(','); if (q.Length == 2 && int.TryParse(q[0], out int x) && int.TryParse(q[1], out int z)) pois.Add(new Poi { name = "İşaret " + ++n, p = new Vector2(x, z), icon = 1, cat = IsCat }); } }
        private int IsaretBul(Vector2 p) { for (int i = 0; i < pois.Count; i++) if (pois[i].cat == IsCat && (pois[i].p - p).sqrMagnitude < 4) return i; return -1; }
        public void IsaretDegis(Vector2 p)
        {
            p = new Vector2(Mathf.Round(p.x), Mathf.Round(p.y)); int b = IsaretBul(p); if (b >= 0) pois.RemoveAt(b); else { int n = 1; while (pois.Exists(q => q.cat == IsCat && q.name == "İşaret " + n)) n++; if (n > 20) { NHHud.Toast("En çok 20 işaret koyabilirsin"); return; } pois.Add(new Poi { name = "İşaret " + n, p = p, icon = 1, cat = IsCat }); }
            System.Text.StringBuilder s = new System.Text.StringBuilder(); foreach (Poi q in pois) if (q.cat == IsCat) s.Append(s.Length > 0 ? ";" : "").Append((int)q.p.x).Append(',').Append((int)q.p.y); NHSave.Isaret = s.ToString();
        }

        // ------------------------------------------------------------ HEDEF / ROTA
        private static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);
        public void SetTarget(Vector2 p) { Target = p; HasTarget = true; reT = 0; job = null; route.Clear(); prog = 0; }
        public void ClearTarget() { HasTarget = false; route.Clear(); job = null; RouteLength = 0; }
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Tl");
        public void Tick(float dt, bool open)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (!isOku) IsaretOku(); int up = 2; while (up-- > 0 && done.TryDequeue(out KeyValuePair<int, Color32[]> d)) { pend.Remove(d.Key); if (tiles.ContainsKey(d.Key)) continue; Texture2D t = new Texture2D(TS, TS, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "MapTile" }; t.SetPixels32(d.Value); t.Apply(true, true); tiles[d.Key] = new Tl { t = t, used = Time.frameCount }; }
            if (tiles.Count > 110) { int old = -1, f = int.MaxValue; foreach (KeyValuePair<int, Tl> k in tiles) if (k.Value.used < f) { f = k.Value.used; old = k.Key; } if (f < Time.frameCount - 30) { Destroy(tiles[old].t); tiles.Remove(old); } }
            if (player == null) return; Vector2 me = Flat(player.WorldPos);
            if (HasTarget)
            {
                if (job != null && job.IsCompleted) { if (!job.IsFaulted) { route = job.Result; prog = 0; } job = null; } reT -= dt; float off = Progress(me); if (job == null && NHNav.Ready && (route.Count == 0 || off > 60f && reT <= 0)) { reT = 2f; Vector2 a = me, b = Target; job = Task.Run(() => NHNav.Route(a, b)); } if (!open && (me - Target).sqrMagnitude < 18f * 18f) { ClearTarget(); NHHud.Toast("Hedefe ulaştın"); NHAudio.Play(NHAudio.Sfx.Arrive); }
            }
            if (!open && Time.unscaledTime < miniT) return; miniT = Time.unscaledTime + 1 / 30f; Render(open);   // küçük harita saniyede 30 kez yeter
        }
        private float miniT;
        private float Progress(Vector2 me)
        {
            if (route.Count < 2) return 1e9f; float best = 1e9f; int bi = prog; for (int i = prog; i < Mathf.Min(route.Count - 1, prog + 14); i++) { Vector2 a = route[i], d = route[i + 1] - a; float t = Mathf.Clamp01(Vector2.Dot(me - a, d) / Mathf.Max(.01f, d.sqrMagnitude)), q = (a + d * t - me).magnitude; if (q < best) { best = q; bi = i; } } prog = bi; float l = Vector2.Distance(me, route[prog + 1]); for (int i = prog + 1; i < route.Count - 1; i++) l += Vector2.Distance(route[i], route[i + 1]); RouteLength = l; return best;
        }

        // ------------------------------------------------------------ GL ÇİZİM
        private Vector2 vc, vr, vh; private float vm; private int vw, vhgt;
        private Vector2 S(Vector2 w) { Vector2 p = (w - vc) / vm; return new Vector2(vw * .5f + Vector2.Dot(p, vr), vhgt * .5f - Vector2.Dot(p, vh)); }
        private static void V(Vector2 p, float u, float v) { GL.TexCoord2(u, v); GL.Vertex3(p.x, p.y, 0); }
        private void Tex(Texture t) { mat.mainTexture = t; mat.SetPass(0); }
        private static Color Lin(Color c) => QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;
        private void Quad(Texture t, float x, float z, float w, Color c) { Tex(t); GL.Begin(GL.QUADS); GL.Color(Lin(c)); V(S(new Vector2(x, z)), 0, 0); V(S(new Vector2(x, z + w)), 0, 1); V(S(new Vector2(x + w, z + w)), 1, 1); V(S(new Vector2(x + w, z)), 1, 0); GL.End(); }
        private void Path(float w, Color c)
        {
            GL.Begin(GL.QUADS); GL.Color(Lin(c)); Vector2 me = Flat(player.WorldPos); for (int i = prog; i < route.Count - 1; i++) { Vector2 a = S(i == prog ? me : route[i]), b = S(route[i + 1]); if (Mathf.Max(a.x, b.x) < -20 || Mathf.Min(a.x, b.x) > vw + 20 || Mathf.Max(a.y, b.y) < -20 || Mathf.Min(a.y, b.y) > vhgt + 20) continue; Vector2 d = (b - a).normalized, s = new Vector2(-d.y, d.x) * w; a -= d * w * .6f; b += d * w * .6f; V(a - s, 0, 0); V(a + s, 0, 1); V(b + s, 1, 1); V(b - s, 1, 0); } GL.End();
        }
        private void Strip(List<Vector2> r, float w, Color c) { GL.Begin(GL.QUADS); GL.Color(Lin(c)); for (int i = 0; i + 1 < r.Count; i++) { Vector2 a = S(r[i]), b = S(r[i + 1]); if (Mathf.Max(a.x, b.x) < -20 || Mathf.Min(a.x, b.x) > vw + 20 || Mathf.Max(a.y, b.y) < -20 || Mathf.Min(a.y, b.y) > vhgt + 20) continue; Vector2 d = (b - a).normalized, s = new Vector2(-d.y, d.x) * w; V(a - s, 0, 0); V(a + s, 0, 1); V(b + s, 1, 1); V(b - s, 1, 0); } GL.End(); }
        private void Icon(int ic, Vector2 p, float s, float rot, float a = 1f)
        {
            float c = Mathf.Cos(rot * Mathf.Deg2Rad) * s * .5f, q = Mathf.Sin(rot * Mathf.Deg2Rad) * s * .5f; Vector2 r = new Vector2(c, q), d = new Vector2(-q, c); float u = (ic % 8) * .125f, v = 1f - (ic / 8 + 1) * .25f; GL.Color(new Color(1, 1, 1, a)); V(p - r + d, u, v); V(p - r - d, u, v + .25f); V(p + r - d, u + .125f, v + .25f); V(p + r + d, u + .125f, v);
        }

        private void Render(bool open)
        {
            RenderTexture old = RenderTexture.active; float yaw = player.Vehicle != null ? player.Vehicle.transform.eulerAngles.y : player.Yaw;
            if (open)
            {
                if (Full == null || Full.width != Screen.width || Full.height != Screen.height) { if (Full != null) Full.Release(); Full = new RenderTexture(Mathf.Max(64, Screen.width), Mathf.Max(64, Screen.height), 0, RenderTextureFormat.ARGB32) { name = "NH_FullMap" }; } float k = Screen.height / 1080f; View(Full, center, mpp / k, 0, k, false, yaw);
            }
            else { float v = player.Vehicle != null ? 1.25f + Mathf.Clamp(player.SpeedKmh, 0, 200) * .010f : .8f; miniM = Mathf.Lerp(miniM, v, .08f); View(Mini, Flat(player.WorldPos), miniM * .5f, NHSettings.RotateMap ? yaw : 0, 2f, true, yaw); }
            RenderTexture.active = old;
        }

        private void View(RenderTexture rt, Vector2 c, float m, float rot, float ui, bool mini, float yaw)
        {
            vc = c; vm = m; vw = rt.width; vhgt = rt.height; float a = rot * Mathf.Deg2Rad; vr = new Vector2(Mathf.Cos(a), -Mathf.Sin(a)); vh = new Vector2(Mathf.Sin(a), Mathf.Cos(a)); if (mini) vc += vh * (vhgt * .12f * m); RenderTexture.active = rt; GL.PushMatrix(); GL.LoadPixelMatrix(0, vw, vhgt, 0); GL.Clear(true, true, Lin(new Color(.028f, .075f, .125f, 1))); Quad(baseTex, -NHWorld.Half, -NHWorld.Half, NHWorld.Size, Color.white);
            if (m < 1.9f)
            {
                float r = Mathf.Sqrt(vw * vw + vhgt * vhgt) * .5f * m, rx = mini ? r : vw * .5f * m, rz = mini ? r : vhgt * .5f * m; int i0 = Mathf.Max(0, Mathf.FloorToInt((vc.x - rx + NHWorld.Half) / TM)), i1 = Mathf.Min(19, Mathf.FloorToInt((vc.x + rx + NHWorld.Half) / TM)), j0 = Mathf.Max(0, Mathf.FloorToInt((vc.y - rz + NHWorld.Half) / TM)), j1 = Mathf.Min(19, Mathf.FloorToInt((vc.y + rz + NHWorld.Half) / TM));
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { int id = j * 20 + i; float x = i * TM - NHWorld.Half, z = j * TM - NHWorld.Half; if (tiles.TryGetValue(id, out Tl t)) { t.used = Time.frameCount; Quad(t.t, x, z, TM, Color.white); } else if (pend.Count < 4 && pend.Add(id)) Task.Run(() => done.Enqueue(new KeyValuePair<int, Color32[]>(id, NHMapRender.Tile(x, z, TM / TS, TS)))); }
            }
            if (show[8]) { Tex(Texture2D.whiteTexture); foreach (NHTransit.Line l in NHTransit.Lines) { Color k = l.c; k.a = mini ? .6f : .85f; Strip(l.p, (l.kind == 0 ? 2.4f : 1.7f) * ui, k); } GL.Begin(GL.QUADS); foreach (NHTransit.Line l in NHTransit.Lines) { GL.Color(Color.white); foreach (NHTransit.Bus b in l.bus) { Vector2 q = S(Flat(b.t.position)); if (In(q, 20)) { float e = 5 * ui; V(q + new Vector2(-e, e), 0, 0); V(q + new Vector2(-e, -e), 0, 1); V(q + new Vector2(e, -e), 1, 1); V(q + new Vector2(e, e), 1, 0); } } } GL.End(); }
            if (mini) Mask(NHHud.MapAlpha);
            if (HasTarget && route.Count > 1) { Tex(Texture2D.whiteTexture); Path(6.2f * ui, new Color(.05f, .02f, .08f, .9f)); Path(4f * ui, new Color(1f, .16f, .62f)); }
            Tex(icons); GL.Begin(GL.QUADS); float s = (mini ? 25f : Mathf.Lerp(40f, 28f, Mathf.InverseLerp(2f, 9f, mpp))) * ui;
            foreach (Poi p in pois) if (p.icon != CipIkon && show[p.cat] && (mini || mpp < 6.5f || p.cat < 5 || p.gir || p.icon == 21 || p.icon == 18)) { Vector2 q = S(p.p); if (In(q, s)) Icon(p.icon, q, s * (p.icon == 31 ? .7f : p.name == NHDefne.Dukkan ? 1.4f + .15f * Mathf.Sin(Time.unscaledTime * 3) : 1f), 0); } if (show[4]) foreach (NHVehicle v in NHVehicle.All) if (v != player.Vehicle) { Vector2 q = S(Flat(v.transform.position)); if (In(q, s)) Icon(v.kind == NHVehicle.Kind.Car ? 12 : v.kind == NHVehicle.Kind.Bike ? 13 : 14, q, s * .86f, 0); }
            Cipciler(s);
            if (NHOlaylar.Etkin != "" && NHOlaylar.Etkin != "Kesinti") { Vector2 q = S(Flat(NHOlaylar.Yer)); if (mini) { Vector2 o = new Vector2(vw, vhgt) * .5f; q = o + Vector2.ClampMagnitude(q - o, vw * .5f - s * .8f); } Icon(1, q - new Vector2(0, s * .45f), s * (1 + .15f * Mathf.Sin(Time.unscaledTime * 6)), 0); }
            if (mini && Time.unscaledTime % .6f < .42f) foreach (Vector3 w in NHPolis.Yerler()) { Vector2 q = S(Flat(w)), o = new Vector2(vw, vhgt) * .5f; Icon(23, o + Vector2.ClampMagnitude(q - o, vw * .5f - s * .8f), s, 0); }
            if (HasTarget) { Vector2 q = S(Target); if (mini) { Vector2 o = new Vector2(vw, vhgt) * .5f; q = o + Vector2.ClampMagnitude(q - o, vw * .5f - s * .8f); } Icon(1, q - new Vector2(0, s * .45f), s * 1.15f, 0); } if (sel && !mini) Icon(1, S(selP) - new Vector2(0, s * .45f), s * 1.15f, 0, .55f);
            Icon(0, S(Flat(player.WorldPos)), (mini ? 24f : 36f) * ui, yaw - rot); GL.End(); if (mini) { Mask(1); Ring(vw * .5f - 6, 2.2f, new Color(.1f, .9f, 1f, .75f)); } GL.PopMatrix();
        }
        /// <summary>Mini haritayı daireye keser ve saydamlaştırır; sonradan çizilen rota ve simgeler net kalır.</summary>
        private void Mask(float a)
        {
            if (mat.passCount < 2) return; mat.SetPass(1); GL.Begin(GL.QUADS); GL.Color(new Color(1, 1, 1, a)); V(Vector2.zero, 0, 0); V(new Vector2(0, vhgt), 0, 1); V(new Vector2(vw, vhgt), 1, 1); V(new Vector2(vw, 0), 1, 0); GL.End();
        }
        private void Ring(float r, float w, Color c)
        {
            Tex(Texture2D.whiteTexture); GL.Begin(GL.QUADS); GL.Color(Lin(c)); Vector2 o = new Vector2(vw, vhgt) * .5f; const int N = 96;
            for (int i = 0; i < N; i++) { float a = i * Mathf.PI * 2 / N, b = (i + 1) * Mathf.PI * 2 / N; Vector2 p = new Vector2(Mathf.Cos(a), Mathf.Sin(a)), q = new Vector2(Mathf.Cos(b), Mathf.Sin(b)); V(o + p * (r - w), 0, 0); V(o + p * (r + w), 0, 1); V(o + q * (r + w), 1, 1); V(o + q * (r - w), 1, 0); } GL.End();
        }
        private bool In(Vector2 q, float s) => q.x > -s && q.y > -s && q.x < vw + s && q.y < vhgt + s;

        // ------------------------------------------------------------ TAM EKRAN ARAYÜZ
        public void Open() { center = Flat(player.WorldPos); mpp = 2.6f; sel = false; }
        public void Draw(float W, float H, NHHud hud)
        {
            if (st == null) st = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = false }; if (Full != null) GUI.DrawTexture(new Rect(0, 0, W, H), Full); Event e = Event.current; Vector2 Sc(Vector2 w) => new Vector2(W * .5f + (w.x - center.x) / mpp, H * .5f - (w.y - center.y) / mpp); Vector2 Wo(Vector2 s) => new Vector2(center.x + (s.x - W * .5f) * mpp, center.y - (s.y - H * .5f) * mpp);
            Rect side = new Rect(0, 0, 330, H); void Lb(Vector2 p, string t, int size, Color c) { st.fontSize = size; Rect r = new Rect(p.x - 240, p.y - 20, 480, 40); GUI.color = new Color(0, 0, 0, c.a * .85f); GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), t, st); GUI.color = c; GUI.Label(r, t, st); GUI.color = Color.white; }
            // Bölge adları
            HashSet<string> used = new HashSet<string>(); if (mpp > 1.1f) foreach (NHMapData.District d in NHMapData.Districts) { string t = NHNames.Pretty(d.name); if (d.name.EndsWith("DOLGU") || !used.Add(t)) continue; float area = d.h.x * d.h.y; if (mpp > 6.5f && area < .3f && !d.name.StartsWith("ISL")) continue; Vector2 p = Sc(NHWorld.ToWorld(d.c)); if (p.x > 200 && p.x < W + 100 && p.y > 0 && p.y < H) { Lb(p, t, mpp > 6f ? 15 : 20, NHBolge.HaritaRenk(d.name, new Color(1, 1, 1, .92f))); string ca = mpp < 6 ? NHBolge.HaritaAlt(d.name) : ""; if (ca.Length > 0) Lb(p + Vector2.up * 20, ca, 12, NHBolge.HaritaRenk(d.name, Color.white)); } }
            Lb(Sc(new Vector2(-900, -3300)), "M A R M A R A   D E N İ Z İ", 24, new Color(.4f, .8f, 1f, .55f)); Lb(Sc(new Vector2(-3900, 2500)), "İSTANBUL BOĞAZI", 20, new Color(.4f, .8f, 1f, .55f));
            Names(Sc, W, H, e.type == EventType.Repaint);
            Poi? hov = null; float bd = 24f; foreach (Poi p in pois) if (show[p.cat]) { float d = Vector2.Distance(Sc(p.p), e.mousePosition); if (d < bd) { bd = d; hov = p; } } if (hov.HasValue && !side.Contains(e.mousePosition)) Lb(Sc(hov.Value.p) - new Vector2(0, 34), hov.Value.name, 19, new Color(.3f, .95f, 1f));
            // Yan panel
            hud.Box(side, new Color(.02f, .018f, .05f, .88f)); hud.Box(new Rect(327, 0, 3, H), NHHud.Mg); hud.Text(new Rect(24, 18, 300, 44), "HARİTA", hud.Big, Color.white); float y = 78;
            for (int c = 0; c < Cats.Length; c++)
            {
                Rect h = new Rect(16, y, 300, 30); bool ov = h.Contains(e.mousePosition); hud.Box(h, new Color(1, 1, 1, ov ? .16f : .07f)); hud.Box(new Rect(16, y, 4, 30), show[c] ? NHHud.Cy : Color.gray); hud.Text(new Rect(30, y, 240, 30), Cats[c], hud.Small, show[c] ? Color.white : Color.gray); hud.Text(new Rect(262, y, 50, 30), show[c] ? "AÇIK" : "KAPALI", hud.Small, show[c] ? NHHud.Cy : Color.gray); if (Press(new Rect(256, y, 60, 30))) show[c] = !show[c]; else if (Press(h)) openCat = openCat == c ? -1 : c; y += 34; if (!show[c]) continue;
                if (c != openCat) continue; foreach (Poi p in pois) if (p.cat == c && p.icon != 31 && y < H - 60) { Rect r = new Rect(34, y, 280, 23); bool o2 = r.Contains(e.mousePosition); hud.Text(r, p.name, hud.Small, o2 ? NHHud.Cy : new Color(.78f, .8f, .9f)); if (Press(r)) { center = p.p; mpp = Mathf.Min(mpp, 1.6f); Pick(p.p, p.name); } y += 23; } y += 8;
            }
            // Seçim kartı
            Rect card = new Rect(W * .5f - 60, H - 176, 630, 124); bool cardOn = sel; if (sel)
            {
                float km = Vector2.Distance(selP, Flat(player.WorldPos)) / 1000f; hud.Box(card, new Color(.02f, .018f, .05f, .92f)); hud.Box(new Rect(card.x, card.y, 4, card.height), NHHud.Mg); hud.Text(new Rect(card.x + 20, card.y + 8, 440, 34), selName, hud.Mid, Color.white); hud.Text(new Rect(card.x + 20, card.y + 38, 440, 26), "Kuş uçuşu " + km.ToString("0.0") + " km", hud.Small, NHHud.Cy);
                if (hud.Button(new Rect(card.x + 20, card.y + 72, 140, 38), "ROTA ÇİZ")) { SetTarget(selP); sel = false; } if (hud.Button(new Rect(card.x + 170, card.y + 72, 140, 38), IsaretBul(new Vector2(Mathf.Round(selP.x), Mathf.Round(selP.y))) >= 0 ? "SİL" : "İŞARETLE")) { IsaretDegis(selP); sel = false; } if (hud.Button(new Rect(card.x + 470, card.y + 72, 140, 38), "TAKSİ ÇAĞIR")) { Vector2 t = selP; string tn = selName; sel = false; hud.CloseMap(); NHTaksi.Cagir(t, tn); return; } if (hud.Button(new Rect(card.x + 320, card.y + 72, 140, 38), "IŞINLAN")) { Vector2 t = selP; sel = false; hud.CloseMap(); hud.onTravel?.Invoke(new Vector3(t.x, 0, t.y)); return; }
            }
            Rect clr = new Rect(W - 260, 24, 230, 40); if (HasTarget && hud.Button(clr, "HEDEFİ KALDIR")) ClearTarget(); hud.Box(new Rect(330, H - 40, W - 330, 40), new Color(.02f, .018f, .05f, .8f)); hud.Text(new Rect(350, H - 38, W - 360, 36), "Sürükle: gez    Tekerlek: yakınlaştır    Sol tık: seç    Sağ tık: rota çiz    M / Esc: kapat", hud.Small, new Color(.8f, .85f, 1f)); float bar = 200f / mpp > 60 ? 200f : 1000f; Rect sb = new Rect(W - 60 - bar / mpp, H - 70, bar / mpp, 4); hud.Box(sb, Color.white); hud.Text(new Rect(sb.x, sb.y - 28, 200, 26), bar < 999 ? bar + " m" : "1 km", hud.Small, Color.white);
            // Fare
            Vector2 mp = e.mousePosition; if (side.Contains(mp) || cardOn && card.Contains(mp) || HasTarget && clr.Contains(mp)) return;
            if (e.type == EventType.ScrollWheel) { Vector2 b = Wo(mp); mpp = Mathf.Clamp(mpp * (e.delta.y > 0 ? 1.18f : .847f), .35f, 11f); center += b - Wo(mp); Limit(); e.Use(); }
            else if (e.type == EventType.MouseDown) { dragged = 0; if (e.button == 1) { SetTarget(hov.HasValue ? hov.Value.p : Wo(mp)); NHAudio.Play(NHAudio.Sfx.Click); } e.Use(); }
            else if (e.type == EventType.MouseDrag) { dragged += e.delta.magnitude; center -= new Vector2(e.delta.x, -e.delta.y) * mpp; Limit(); e.Use(); }
            else if (e.type == EventType.MouseUp && e.button == 0) { if (dragged < 6f) { Vector2 w = Wo(mp); if (hov.HasValue) Pick(hov.Value.p, hov.Value.name); else Pick(w, NHWorld.DistrictName(new Vector3(w.x, 0, w.y))); NHAudio.Play(NHAudio.Sfx.Click); } e.Use(); }
        }
        private int openCat = 0; private List<NHWorld.Edge> big; private readonly List<KeyValuePair<Vector2, string>> drawn = new List<KeyValuePair<Vector2, string>>();
        /// <summary>Cadde, sokak, şirket, mekan ve hat adları (yakınlığa göre).</summary>
        private void Names(System.Func<Vector2, Vector2> Sc, float W, float H, bool rep)
        {
            if (!rep) return; void L(Vector2 p, float ang, string t, int size, Color c) { if (p.x < 330 || p.x > W + 60 || p.y < -30 || p.y > H + 30) return; if (ang > 90) ang -= 180; if (ang < -90) ang += 180; Matrix4x4 m = GUI.matrix; GUI.matrix = m * Matrix4x4.TRS(p, Quaternion.Euler(0, 0, ang), Vector3.one); st.fontSize = size; Rect r = new Rect(-160, -14, 320, 28); GUI.color = new Color(0, 0, 0, .9f); GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), t, st); GUI.color = c; GUI.Label(r, t, st); GUI.color = Color.white; GUI.matrix = m; } float A(Vector2 a, Vector2 b) => Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
            if (big == null) { big = new List<NHWorld.Edge>(); foreach (NHWorld.Edge e in NHWorld.Edges) if (e.cls < 4 && e.name.Length > 0 && e.len > 25) big.Add(e); big.Sort((x, y) => x.cls != y.cls ? x.cls - y.cls : y.len.CompareTo(x.len)); } drawn.Clear();
            void St(NHWorld.Edge e, int size, Color c) { Vector3 m = e.At(e.len * .5f, out Vector3 d); Vector2 a = Sc(Flat(m)); if (a.x < 330 || a.x > W || a.y < 0 || a.y > H || e.name.Length * size * .5f > e.len * 2.6f / mpp + 60) return; foreach (KeyValuePair<Vector2, string> q in drawn) { float f = (q.Key - a).sqrMagnitude; if (f < 42 * 42 || f < 420 * 420 && q.Value == e.name) return; } drawn.Add(new KeyValuePair<Vector2, string>(a, e.name)); L(a, A(a, Sc(Flat(m + d * 5))), e.name, size, c); }
            int cmax = mpp < 1.6f ? 3 : mpp < 4 ? 2 : mpp < 8 ? 1 : -1; foreach (NHWorld.Edge e in big) { if (e.cls > cmax || drawn.Count > 60) break; St(e, e.cls < 2 ? mpp < 2.5f ? 16 : 13 : 13, e.cls < 2 ? new Color(1f, .93f, .75f) : new Color(.93f, .92f, .88f)); }
            if (mpp < 1f) { int c0 = NHWorld.ChunkOf(center.x), r0 = NHWorld.ChunkOf(center.y); for (int cz = Mathf.Max(0, r0 - 2); cz <= Mathf.Min(39, r0 + 2); cz++) for (int cx = Mathf.Max(0, c0 - 4); cx <= Mathf.Min(39, c0 + 4); cx++) { List<int> l = NHWorld.ChunkEdges[cz * 40 + cx]; if (l != null) foreach (int id in l) { NHWorld.Edge e = NHWorld.Edges[id]; if (e.cls >= 4 && e.name.Length > 0 && drawn.Count < 90) St(e, 12, new Color(.86f, .9f, 1f)); } } }
            if (mpp < 5.5f) foreach (NHMapData.Campus c in NHMapData.Campuses) L(Sc(NHWorld.ToWorld(c.c)) + new Vector2(0, 30), 0, NHNames.Pretty(c.name), 18, NHHud.Cy); if (mpp < 2.4f) foreach (Poi p in pois) if (show[p.cat] && p.cat != 1 && p.icon != 31) L(Sc(p.p) + new Vector2(0, 27), 0, p.name, 14, new Color(1f, .75f, .92f)); if (show[8] && mpp < 6f) foreach (NHTransit.Line l in NHTransit.Lines) { int k = l.p.Count / 2; Vector2 a = Sc(l.p[k]), b = Sc(l.p[Mathf.Min(l.p.Count - 1, k + 1)]); L(a + new Vector2(0, -16), 0, l.name, 14, l.c); }
        }
        private void Pick(Vector2 p, string n) { sel = true; selP = new Vector2(Mathf.Clamp(p.x, -4940, 4940), Mathf.Clamp(p.y, -4940, 4940)); selName = n; }
        private void Limit() { center.x = Mathf.Clamp(center.x, -5200, 5200); center.y = Mathf.Clamp(center.y, -5200, 5200); }
        private static bool Press(Rect r) { Event e = Event.current; if (e.type != EventType.MouseDown || e.button != 0 || !r.Contains(e.mousePosition)) return false; NHAudio.Play(NHAudio.Sfx.Click); e.Use(); return true; }
        private void OnDestroy() { if (Mini != null) Mini.Release(); if (Full != null) Full.Release(); foreach (Tl t in tiles.Values) Destroy(t.t); if (baseTex != null) Destroy(baseTex); if (cipTex != null) Destroy(cipTex); }
    }
}
