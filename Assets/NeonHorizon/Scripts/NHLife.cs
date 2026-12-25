using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Mekanların iç mekanını yakınken açar; barista, müşteri, dansçı, çocuk gibi NPC'leri havuzdan yerleştirir; etkileşim noktalarını bulur.</summary>
    public class NHLife : MonoBehaviour
    {
        /// <summary>Oyuncu döşenmiş bir iç mekânda: parlama ve pozlama kısılır.</summary>
        public static bool OdaIc; public static bool IcMekan { get; private set; }
        private class Place { public NHVenueBuild b; public GameObject inn; public bool dosendi; } private class Slot { public NHHumanoid h; public int variant, key = -1; public NHVenueBuild.Actor a; public float t; public Transform root; }
        public static readonly List<NHVenueBuild> Venues = new List<NHVenueBuild>(); private readonly List<Place> places = new List<Place>(); private readonly List<Slot> slots = new List<Slot>(); public NHPlayer player; private float scan; private readonly List<NHVenueBuild.Actor> want = new List<NHVenueBuild.Actor>(); private readonly List<Light> fx = new List<Light>(); private Transform lasers; public static float ClubNear { get; private set; }
        private static readonly Dictionary<int, List<NHVenueBuild.Actor>> blockCache = new Dictionary<int, List<NHVenueBuild.Actor>>(); private GameObject furn; private int furnMask = -1;

        public static void Plan() { Venues.Clear(); blockCache.Clear(); foreach (NHVenues.Venue v in NHVenues.All) Venues.Add(new NHVenueBuild(v).Build()); }
        public static void Preview(Transform root, bool col, List<KeyValuePair<NHVenueBuild, GameObject>> o)
        {
            foreach (NHVenueBuild b in Venues) { GameObject g = b.ext.ToObject("Mekan_" + b.v.name, root); if (col) b.col.AddTo(g); GameObject i = b.inn.ToObject("Ic", g.transform); foreach (NHMeshBuilder q in b.parca) q.ToObject("Dukkan", i.transform, false); if (o != null) o.Add(new KeyValuePair<NHVenueBuild, GameObject>(b, i)); }
        }
        private bool avmde; private Camera avmKam; private float avmEski;
        /// <summary>Alışveriş merkezinin içinden uzak şehir görünmez; yalnız yakın çevre çizilsin.</summary>
        private void AvmUzak(bool ic) { if (ic) { avmKam = Camera.main; if (avmKam == null) return; avmEski = avmKam.farClipPlane; avmKam.farClipPlane = Mathf.Min(avmEski, 420); } else if (avmKam != null) avmKam.farClipPlane = avmEski; avmde = ic; }
        public void Setup()
        {
            NHModels.LoadPeople();
            List<KeyValuePair<NHVenueBuild, GameObject>> l = new List<KeyValuePair<NHVenueBuild, GameObject>>(); Preview(transform, true, l); foreach (KeyValuePair<NHVenueBuild, GameObject> k in l) { k.Value.SetActive(false); NHKulup.Kur(k.Key, k.Value); places.Add(new Place { b = k.Key, inn = k.Value }); }
            for (int i = 0; i < 6; i++) { Light x = new GameObject("KulupIsik" + i).AddComponent<Light>(); x.transform.SetParent(transform, false); x.type = LightType.Spot; x.range = 16; x.spotAngle = 60; x.intensity = 150; x.enabled = false; fx.Add(x); }
            NHMeshBuilder b = new NHMeshBuilder(); for (int k = 0; k < 14; k++) { float a = k * Mathf.PI * 2 / 14; Vector3 d = new Vector3(Mathf.Cos(a), -.42f, Mathf.Sin(a)) * 13f, s = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)) * .05f; Color32 c = k % 2 == 0 ? new Color32(255, 20, 150, 255) : new Color32(20, 110, 255, 255); b.GlowQuad(-s, d - s, d + s, s, 2, c); b.GlowQuad(s, d + s, d - s, -s, 2, c); } lasers = b.ToObject("Lazer", transform, false).transform; lasers.gameObject.SetActive(false);
        }

        /// <summary>Park ve pazar bloklarındaki insanlar (blok türü NHChunkData.Decor ile aynı).</summary>
        private static List<NHVenueBuild.Actor> Block(int i)
        {
            int key = i; if (blockCache.TryGetValue(key, out List<NHVenueBuild.Actor> l)) return l; l = new List<NHVenueBuild.Actor>(); int k = NHWorld.Decors[i].kind; if (k < 6 || k >= 8)
            {
                Matrix4x4 m = NHChunkData.DecorMatrix(NHWorld.Decors[i]); NHRng r = NHRng.At(i, 0, 321); void A(float x, float z, float yaw, int pose, float sc = 1) { bool cocuk = sc < .9f; Vector3 p = m.MultiplyPoint3x4(new Vector3(x, 0, z)); if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < 1) return; p.y = NHWorld.HeightAt(p.x, p.z) + NHWorld.PadY; l.Add(new NHVenueBuild.Actor { p = p, yaw = yaw + Mathf.Atan2(m.MultiplyVector(Vector3.forward).x, m.MultiplyVector(Vector3.forward).z) * Mathf.Rad2Deg, pose = pose, variant = cocuk ? r.Int(40, 44) : r.Int(1, 17), scale = cocuk ? .92f + (sc - .58f) * .8f : sc }); }
                if (k >= 8) { float h = NHWorld.Decors[i].h.x; if (k == 8) for (int q = 0; q < (h > 20 ? 9 : 5); q++) { int s = q % 2 == 0 ? -1 : 1; float u = r.Range(h * .3f, h * .85f); if (q % 3 == 0) { A(s * 1.1f, u, 90 * -s, 4); A(s * 1.1f - s * 1.2f, u, 90 * s, 4); } else if (q % 3 == 1) A(u, s * .7f, r.Range(0, 360), 0); else A(r.Range(-3f, 3f) + s * 4, r.Range(-3f, 3f) + 5, r.Range(0, 360), 4); } else if (k == 9) for (int q = 0; q < 3; q++) A(r.Range(-1f, 1f) + (q - 1) * h * .3f, h * (.62f - q * .2f), r.Range(0, 360), 0); else if (k == 11) { A(1.2f, 22, 180, 4); A(-.4f, 22.4f, 90, 4); A(-9, 11, 0, 0); } } else if (k == 5) for (int q = 0; q < 10; q++) { int s = q % 2 == 0 ? -1 : 1; A(-20 + (q / 2) * 10 + r.Range(-2f, 2f), s * r.Range(13f, 22f), r.Range(0, 360), q % 3 == 0 ? 0 : 4); } else if (k == 0) for (int q = 0; q < 18; q++) { int row = q % 3; float x = -20 + (q / 3) * 8; A(x + r.Range(-1, 1), -14 + row * 13 + (q % 2 == 0 ? 2.1f : -2.1f), q % 2 == 0 ? 180 : 0, q % 4 == 0 ? 4 : 0); } else if (k == 1) { for (int q = 0; q < 9; q++) A(r.Range(-14, 14), r.Range(-12, 12), r.Range(0, 360), 3, r.Range(.58f, .74f)); for (int q = 0; q < 4; q++) A(-16.5f, -9 + q * 5.4f, 90, 1); } else if (k == 2) for (int q = 0; q < 6; q++) A(r.Range(-8, 8), r.Range(-12, 12), r.Range(0, 360), 3); else for (int q = 0; q < 5; q++) A(r.Range(-14, 14), r.Range(-14, 14), r.Range(0, 360), 0);
            }
            blockCache[key] = l; return l;
        }

        public bool Nearest(Vector3 p, bool car, out NHVenueBuild.Spot s, out NHVenueBuild b)
        {
            s = default; b = null; float bd = 1e9f; foreach (NHVenueBuild v in Venues) { float dx = v.v.c.x - p.x, dz = v.v.c.y - p.z; if (dx * dx + dz * dz > 170 * 170) continue; foreach (NHVenueBuild.Spot q in v.spots) { if (q.r <= 0 || q.car != car) continue; Vector3 d = q.p - p; if (Mathf.Abs(d.y) > 2.6f) continue; d.y = 0; float l = d.magnitude; if (l < q.r && l < bd) { bd = l; s = q; b = v; } } } if (b == null && !car && Venues.Count > 0) for (int i = 0; i < NHWorld.Decors.Length; i++) { NHWorld.Dec D = NHWorld.Decors[i]; if (D.kind != 0 || (D.c - new Vector2(p.x, p.z)).sqrMagnitude > 1600) continue; Vector3 q = NHChunkData.DecorMatrix(D).inverse.MultiplyPoint3x4(p); for (int row = 0; row < 3; row++) if (Mathf.Abs(q.x) < 24 && Mathf.Abs(Mathf.Abs(q.z + 14 - row * 13) - 1.6f) < 1.2f) { b = Venues[0]; s = new NHVenueBuild.Spot { prompt = "[E] Tezgaha bak", act = "menu", arg = "pazar" }; } }
            return b != null;
        }

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Slot");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (player == null) return; Vector3 me = player.WorldPos; if ((scan -= dt) <= 0) { scan = .35f; Scan(me); }
            foreach (Slot s in slots) { if (s.key < 0) continue; s.t += dt; if (s.a.pose == 3) { float R = 2.2f + s.variant % 3, a = s.t * (s.a.variant >= 40 ? 1.1f : .8f) * (s.variant % 2 == 0 ? 1 : -1); Vector3 p = s.a.p + new Vector3(Mathf.Cos(a) * R, 0, Mathf.Sin(a) * R); float y = Mathf.Atan2(-Mathf.Sin(a), Mathf.Cos(a)) * Mathf.Rad2Deg + (s.variant % 2 == 0 ? 0 : 180); s.root.position = p; s.root.rotation = Quaternion.Euler(0, y, 0); s.h.Animate(3.4f, true, dt); } else if ((s.a.p - me).sqrMagnitude < 45 * 45) s.h.Pose(s.a.pose, s.t * (s.a.pose == 2 ? 1f : 1.4f)); }
            ClubNear = 0; NHVenueBuild c = null; float cb = 1e12f; foreach (NHVenueBuild v in Venues) if (v.hasClub && (v.club - me).sqrMagnitude < cb) { cb = (v.club - me).sqrMagnitude; c = v; } bool pink = c != null && c.v.type == NHVenueType.Club; if (c != null) { Vector3 d = me - c.club; bool ins = Mathf.Abs(d.y) < 7 && new Vector2(d.x, d.z).sqrMagnitude < 34 * 34; ClubNear = Mathf.Clamp01(1.25f - new Vector2(d.x, d.z).magnitude / 60f) * (ins ? 1 : .35f); lasers.gameObject.SetActive(ins); float T = Time.time, beat = Mathf.Pow(1 - Mathf.Repeat(T * 1.87f, 1), 2); if (ins) { lasers.position = c.club + Vector3.up * 5.6f; lasers.rotation = Quaternion.Euler(Mathf.Sin(T * 1.3f) * 16, T * 46, 0); } for (int i = 0; i < fx.Count; i++) { fx[i].enabled = ins; if (!ins) continue; float a = i * Mathf.PI / 3 + T * .5f; fx[i].transform.position = c.club + new Vector3(Mathf.Cos(a) * 6, 5.6f, Mathf.Sin(a) * 6); fx[i].transform.rotation = Quaternion.LookRotation(new Vector3(Mathf.Sin(T * 1.7f + i) * .7f, -1, Mathf.Cos(T * 1.3f + i * 2) * .7f)); fx[i].color = i % 2 == 0 ? (pink ? new Color(1f, .08f, .6f) : new Color(1f, .55f, .1f)) : pink ? new Color(.1f, .4f, 1f) : new Color(.1f, .9f, 1f); fx[i].intensity = 140 + 420 * beat; } }
            if (furnMask != NHSave.Furn) BuildFurn();
        }
        private readonly HashSet<int> keys = new HashSet<int>();
        /// <summary>Kare başına tek ağır iş: bir mekân açılır ya da bir insan kurulur; kalanı sonraki karelere kalır. Kapıdaki mekân beklemez.</summary>
        private void Scan(Vector3 me)
        {
            want.Clear(); IcMekan = OdaIc; int acilan = 0; bool avm = false; foreach (Place p in places) if (p.b.AvmIcinde(me)) avm = true; if (avm != avmde) AvmUzak(avm); foreach (Place p in places) { Vector2 h = p.b.v.half; float d = Mathf.Max(Mathf.Abs(p.b.v.c.x - me.x) - h.x, Mathf.Abs(p.b.v.c.y - me.z) - h.y); bool on = d < 110 && !NHOda.Katta(p.b); if (p.inn.activeSelf != on && (d < 25 || acilan == 0)) { p.inn.SetActive(on); acilan++; } else if (p.inn.activeSelf != on) scan = .02f; if (on && p.inn.activeSelf && !p.dosendi) { p.dosendi = true; if (p.b.mobs.Count > 0) StartCoroutine(NHMob.Dose(p.b.mobs, p.inn.transform, p.b.yansi)); } if (d < 45) want.AddRange(p.b.actors); if (d < 1) foreach ((Vector3 p, Quaternion q, Vector3 b) y in p.b.yansi) { Vector3 e = Quaternion.Inverse(y.q) * (me - y.p); if (Mathf.Abs(e.x) < y.b.x * .5f && Mathf.Abs(e.z) < y.b.z * .5f && Mathf.Abs(e.y) < y.b.y) IcMekan = true; } }
            for (int i = 0; i < NHWorld.Decors.Length; i++) if ((NHWorld.Decors[i].c - new Vector2(me.x, me.z)).sqrMagnitude < 150 * 150) want.AddRange(Block(i)); foreach (NHLandmarks.Kid k in NHLandmarks.Extra) if ((k.a.p - me).sqrMagnitude < 90 * 90) want.Add(k.a);
            want.Sort((x, y) => (x.p - me).sqrMagnitude.CompareTo((y.p - me).sqrMagnitude)); if (want.Count > 54) want.RemoveRange(54, want.Count - 54); keys.Clear(); foreach (NHVenueBuild.Actor a in want) keys.Add(Key(a)); foreach (Slot s in slots) if (s.key >= 0 && !keys.Contains(s.key)) { s.key = -1; s.root.gameObject.SetActive(false); }
            int yeni = acilan, konan = 0; foreach (NHVenueBuild.Actor a in want) { int k = Key(a); bool has = false; Slot free = null; foreach (Slot s in slots) { if (s.key == k) { has = true; break; } if (s.key < 0 && s.variant == a.variant) free = s; } if (has) continue; if (konan >= 5) { scan = .02f; break; } konan++; if (free == null) { if (slots.Count > 150) continue; if (yeni++ > 0) { scan = .02f; continue; } free = new Slot { h = NHModels.MakeHuman(a.variant, transform), variant = a.variant }; free.root = free.h.transform; slots.Add(free); } free.key = k; free.a = a; free.t = (k & 255) * .13f; free.root.gameObject.SetActive(true); free.root.position = a.p - (a.pose == 1 ? Vector3.up * .42f * a.scale : Vector3.zero); free.root.rotation = Quaternion.Euler(0, a.yaw, 0); free.root.localScale = Vector3.one * a.scale; free.h.Pose(a.pose == 3 ? 0 : a.pose, free.t); }
        }
        private static int Key(NHVenueBuild.Actor a) => (Mathf.RoundToInt(a.p.x * 10) * 73856093 ^ Mathf.RoundToInt(a.p.z * 10) * 19349663 ^ Mathf.RoundToInt(a.p.y * 4) * 83492791) & 0x7FFFFFFF;

        public static readonly string[] FurnNames = { "Köşe koltuk", "Dev ekran TV", "Yemek masası", "Oyuncu masası", "Neon tablo", "Bitki köşesi", "Bar tezgahı", "Müzik seti" }; public static readonly int[] FurnPrice = { 38000, 52000, 24000, 64000, 12000, 6500, 33000, 41000 };
        private void BuildFurn()
        {
            furnMask = NHSave.Furn; if (furn != null) Destroy(furn); if (furnMask == 0) return; NHVenueBuild c = null; foreach (NHVenueBuild v in Venues) if (v.v.type == NHVenueType.CityLife) c = v; if (c == null) return; NHMeshBuilder b = new NHMeshBuilder(); b.Set(c.homePos, c.homeYaw); void B(NHMat m, float x, float y, float z, float w, float h, float d, NHCol k) => b.Box(m, new Vector3(x, y, z), new Vector3(w, h, d), k, true);
            if (NHSave.HasFurn(0)) { B(NHMat.Solid, 1, .3f, -1, 4.4f, .45f, 1, NHCol.Purple); B(NHMat.Solid, 1, .75f, -1.45f, 4.4f, .7f, .25f, NHCol.Purple); B(NHMat.Solid, 3.4f, .3f, .4f, 1, .45f, 2, NHCol.Purple); } if (NHSave.HasFurn(1)) { B(NHMat.Paint, 1, 1.6f, 6.3f, 3.8f, 2.1f, .12f, NHCol.Black); B(NHMat.Neon, 1, 1.6f, 6.22f, 3.6f, 1.9f, .02f, NHCol.Violet); } if (NHSave.HasFurn(2)) { B(NHMat.Solid, 6, .75f, 3, 2.4f, .08f, 1.2f, NHCol.Wood); foreach (int s in new[] { -1, 1 }) { B(NHMat.Solid, 6 + s * 1.1f, .37f, 3, .08f, .74f, 1, NHCol.Wood); B(NHMat.Solid, 6 + s * .6f, .45f, 1.9f, .45f, .08f, .45f, NHCol.Teal); B(NHMat.Solid, 6 + s * .6f, .45f, 4.1f, .45f, .08f, .45f, NHCol.Teal); } } if (NHSave.HasFurn(3)) { B(NHMat.Solid, -3, .74f, 5.8f, 2.2f, .07f, .9f, NHCol.Black); B(NHMat.Neon, -3, 1.25f, 6, 1.3f, .6f, .04f, NHCol.Cyan); B(NHMat.Neon, -3, .8f, 5.6f, .6f, .02f, .2f, NHCol.Magenta); B(NHMat.Solid, -3, .5f, 4.7f, .6f, .1f, .6f, NHCol.Red); B(NHMat.Solid, -3, 1, 4.4f, .6f, 1, .1f, NHCol.Red); }
            if (NHSave.HasFurn(4)) { B(NHMat.Neon, 6, 2.2f, 6.6f, 1.6f, .1f, .05f, NHCol.Magenta); B(NHMat.Neon, 6, 1.9f, 6.6f, 1.1f, .1f, .05f, NHCol.Cyan); B(NHMat.Neon, 6, 2.5f, 6.6f, .8f, .1f, .05f, NHCol.Amber); } if (NHSave.HasFurn(5)) for (int k = 0; k < 3; k++) { b.Cylinder(NHMat.Solid, new Vector3(8, 0, -5 + k), .24f, .3f, .5f, 8, NHCol.White); for (int q = 0; q < 6; q++) b.Beam(NHMat.Solid, new Vector3(8, .4f, -5 + k), new Vector3(8 + Mathf.Cos(q) * .5f, 1.5f + q * .1f, -5 + k + Mathf.Sin(q) * .5f), .13f, NHCol.Leaf2); } if (NHSave.HasFurn(6)) { B(NHMat.Paint, 7.5f, .55f, -1, .8f, 1.1f, 3, NHCol.Black); B(NHMat.Neon, 7.05f, .2f, -1, .03f, .08f, 3, NHCol.Cyan); for (int k = 0; k < 6; k++) b.Cylinder(NHMat.Neon, new Vector3(7.5f, 1.1f, -2.2f + k * .45f), .06f, .04f, .3f, 7, k % 2 == 0 ? NHCol.Magenta : NHCol.Lime); } if (NHSave.HasFurn(7)) foreach (int s in new[] { -1, 1 }) { B(NHMat.Solid, 1 + s * 2.6f, .8f, 6.2f, .5f, 1.6f, .5f, NHCol.Black); B(NHMat.Neon, 1 + s * 2.6f, 1.1f, 5.93f, .3f, .3f, .02f, NHCol.Magenta); }
            furn = b.ToObject("Ev_Esyalari", transform);
        }
    }
}
