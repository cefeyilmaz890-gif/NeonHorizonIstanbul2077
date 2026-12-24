using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kadıköy-Moda tramvayı, dolmuş ve minibüs hatları: rota, durak, binme.</summary>
    public class NHTransit : MonoBehaviour
    {
        public class Line { public string name; public Color c; public int kind; public List<Vector2> p; public float[] len, off, lift; public float total; public readonly List<float> stops = new List<float>(); public readonly List<Bus> bus = new List<Bus>(); }
        public class Bus { public Transform t; public Line l; public float s, wait, v, block; public int dir = 1, next; }
        public static readonly List<Line> Lines = new List<Line>(); public static readonly List<Vector2> StopPos = new List<Vector2>(); public NHPlayer player; public NHTraffic traffic; private readonly List<Bus> all = new List<Bus>();
        private struct Def { public string n; public Color c; public int kind, count; public Vector2[] km; }
        private static Def D(string n, Color c, int kind, int count, params float[] q) { Vector2[] v = new Vector2[q.Length / 2]; for (int i = 0; i < v.Length; i++) v[i] = new Vector2(q[i * 2], q[i * 2 + 1]); return new Def { n = n, c = c, kind = kind, count = count, km = v }; }
        private static readonly Def[] Defs =
        {
            D("T3 Kadıköy - Moda Tramvayı", new Color(1f, .25f, .25f), 0, 2, 2.060f, 3.850f, 2.480f, 3.350f, 2.310f, 2.900f, 2.050f, 3.150f), D("Dolmuş: Kadıköy - Bostancı", new Color(1f, .85f, .2f), 1, 4, 2.150f, 3.800f, 3.700f, 2.650f, 5.504f, 1.170f, 6.848f, 0.447f, 7.900f, 0.150f), D("Dolmuş: Kadıköy - Üsküdar", new Color(1f, .7f, .15f), 1, 3, 2.150f, 3.850f, 2.000f, 5.500f, 1.440f, 7.700f), D("Minibüs: Üsküdar - Ümraniye", new Color(.3f, .6f, 1f), 2, 3, 1.520f, 7.700f, 3.068f, 7.332f, 4.000f, 7.270f, 8.400f, 7.600f), D("Minibüs: Kadıköy - Ataşehir", new Color(.35f, .8f, 1f), 2, 3, 2.200f, 3.850f, 3.300f, 4.100f, 7.300f, 3.500f, 9.200f, 3.900f),
            D("Otobüs 34: Kadıköy - Ümraniye", new Color(.2f, .9f, .8f), 3, 2, 2.200f, 3.850f, 3.300f, 4.100f, 4.000f, 7.270f, 8.400f, 7.600f), D("Otobüs 16: Kadıköy - Bostancı", new Color(.2f, .8f, .9f), 3, 2, 2.200f, 3.850f, 3.700f, 2.650f, 5.504f, 1.170f, 7.900f, 0.150f)
        };
        public static void Plan()
        {
            Lines.Clear(); StopPos.Clear(); foreach (Def d in Defs)
            {
                List<Vector2> p = new List<Vector2>(); for (int i = 0; i + 1 < d.km.Length; i++) { List<Vector2> r = NHNav.Route(NHWorld.ToWorld(d.km[i]), NHWorld.ToWorld(d.km[i + 1])); for (int k = 1; k < r.Count - 1; k++) { if (p.Count > 0 && (p[p.Count - 1] - r[k]).sqrMagnitude < 4) continue; if (p.Count > 1 && (p[p.Count - 2] - r[k]).sqrMagnitude < 4) { p.RemoveAt(p.Count - 1); continue; } p.Add(r[k]); } }
                if (p.Count < 6) continue; p = Smooth(p); Line l = new Line { name = d.n, c = d.c, kind = d.kind, p = p, len = new float[p.Count] }; for (int i = 1; i < p.Count; i++) l.len[i] = l.len[i - 1] + Vector2.Distance(p[i - 1], p[i]); l.total = l.len[p.Count - 1]; l.off = new float[p.Count]; l.lift = new float[p.Count]; for (int i = 0; i < p.Count; i++) { NHWorld.Edge e = NHWorld.Nearest(p[i].x, p[i].y, 12, 0x7F, out _, out float es); if (e == null) continue; l.off[i] = e.one || e.w < 5 ? 0 : e.w * .25f; if (e.bridge) l.lift[i] = Mathf.Max(0, e.At(es, out _).y - NHWorld.HeightAt(p[i].x, p[i].y)); } float gap = d.kind == 0 ? 330 : 520; int n = Mathf.Max(2, Mathf.RoundToInt(l.total / gap)); for (int k = 0; k <= n; k++) { l.stops.Add(Mathf.Clamp(l.total * k / n, 6, l.total - 6)); Vector2 q = At(l, l.stops[k], out Vector2 dr); StopPos.Add(q + new Vector2(dr.y, -dr.x) * Side(q, 1.6f)); } Lines.Add(l);
            }
        }
        /// <summary>Köşeleri yuvarla ki araç dönebilsin.</summary>
        private static List<Vector2> Smooth(List<Vector2> p) { List<Vector2> o = new List<Vector2> { p[0] }; for (int i = 1; i < p.Count - 1; i++) { Vector2 a = p[i - 1] - p[i], b = p[i + 1] - p[i]; float r = Mathf.Min(9f, Mathf.Min(a.magnitude, b.magnitude) * .45f); if (Vector2.Dot(a.normalized, b.normalized) < -.97f) { o.Add(p[i]); continue; } Vector2 s = p[i] + a.normalized * r, e = p[i] + b.normalized * r; for (int k = 0; k <= 5; k++) { float t = k / 5f; o.Add((1 - t) * (1 - t) * s + 2 * t * (1 - t) * p[i] + t * t * e); } } o.Add(p[p.Count - 1]); return o; }
        private static float Side(Vector2 q, float extra) { NHWorld.Edge e = NHWorld.Nearest(q.x, q.y, 20, 0x7F, out _, out _); return (e == null ? 3.5f : e.w * .5f) + extra; }
        private static float Val(Line l, float[] v, float s) { int a = 0, b = l.p.Count - 1; while (b - a > 1) { int m = (a + b) / 2; if (l.len[m] <= s) a = m; else b = m; } return Mathf.Lerp(v[a], v[b], Mathf.Clamp01((s - l.len[a]) / Mathf.Max(.01f, l.len[b] - l.len[a]))); }
        public static Vector2 At(Line l, float s, out Vector2 dir) { int a = 0, b = l.p.Count - 1; while (b - a > 1) { int m = (a + b) / 2; if (l.len[m] <= s) a = m; else b = m; } float t = Mathf.Clamp01((s - l.len[a]) / Mathf.Max(.01f, l.len[b] - l.len[a])); dir = (l.p[b] - l.p[a]).normalized; return Vector2.Lerp(l.p[a], l.p[b], t); }

        /// <summary>Raylar + durak levhaları.</summary>
        public static NHLandmarks.Part BuildStatic()
        {
            NHLandmarks.Part o = new NHLandmarks.Part { name = "Toplu_Tasima" }; NHMeshBuilder m = o.m; foreach (Line l in Lines)
            {
                if (l.kind == 0) for (float s = 0; s < l.total - 4; s += 4) { Vector2 a = At(l, s, out Vector2 d0), b = At(l, s + 4, out Vector2 d1); foreach (int q in new[] { -1, 1 }) { Vector2 e = new Vector2(d0.y, -d0.x) * q * .72f, f = new Vector2(d1.y, -d1.x) * q * .72f, w = new Vector2(d0.y, -d0.x) * .06f, w2 = new Vector2(d1.y, -d1.x) * .06f; Vector3 G(Vector2 p) => NHWorld.Ground(p.x, p.y, .1f); m.Quad(NHMat.PaintChrome, G(a + e - w), G(b + f - w2), G(b + f + w2), G(a + e + w), NHCol.Lead); } }
                string sg = l.kind == 0 ? "MODA TRAMVAYI" : l.kind == 1 ? "DOLMUŞ DURAĞI" : l.kind == 3 ? "OTOBÜS DURAĞI" : "MİNİBÜS DURAĞI"; int id = System.Array.IndexOf(NHSignData.Names, sg); Vector2 u = new Vector2((id % 2) * .5f + .001f, 1f - (id / 2 + 1) / 32f + .0006f), z = u + new Vector2(.498f, 1f / 32f - .0012f);
                foreach (float s in l.stops) { Vector2 p = At(l, s, out Vector2 d), r = new Vector2(d.y, -d.x); p += r * Side(p, 1.6f); if (NHWorld.Sample(NHWorld.Coast, p.x, p.y) < 8f) continue; m.Set(NHWorld.Ground(p.x, p.y, .1f), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); foreach (int e in new[] { -1, 1 }) m.Box(NHMat.Solid, new Vector3(.9f, 1.3f, e * 1.7f), new Vector3(.08f, 2.6f, .08f), NHCol.DarkGrey); m.Box(NHMat.Solid, new Vector3(.6f, 2.65f, 0), new Vector3(1.5f, .1f, 3.8f), NHCol.Black, true); m.Box(NHMat.Paint, new Vector3(1.2f, 1.4f, 0), new Vector3(.04f, 2f, 3.4f), NHCol.Glass); m.Box(NHMat.Solid, new Vector3(.95f, .5f, 0), new Vector3(.4f, .08f, 2.6f), NHCol.Wood, true); m.Box(NHMat.Lamp, new Vector3(.6f, 2.58f, 0), new Vector3(.2f, .04f, 3f), NHCol.ColdWhite, true); foreach (int e in new[] { -1, 1 }) m.Quad(NHMat.Sign2, new Vector3(e * -1.3f + .6f, 2.75f, e * -1.92f), new Vector3(e * -1.3f + .6f, 3.08f, e * -1.92f), new Vector3(e * 1.3f + .6f, 3.08f, e * -1.92f), new Vector3(e * 1.3f + .6f, 2.75f, e * -1.92f), u, z); m.Reset(); }
            }
            return o;
        }
        public void Setup()
        {
            for (int li = 0; li < Lines.Count; li++) { Line l = Lines[li]; int n = 0; foreach (Def d in Defs) if (d.n == l.name) n = d.count; for (int k = 0; k < n; k++) { Transform t = (l.kind == 0 ? NHModels.MakeOldTram(transform) : NHModels.MakeCar(l.kind == 1 ? NHModels.Dolmus : l.kind == 2 ? NHModels.Minibus : NHModels.Otobus, l.kind == 1 ? NHCol.Yellow : l.kind == 2 ? NHCol.Blue : k % 2 == 0 ? NHCol.Teal : NHCol.Red, true, true, transform)).transform; Bus b = new Bus { t = t, l = l, s = l.total * (k + .3f) / n, dir = k % 2 == 0 ? 1 : -1 }; b.next = NextStop(b); l.bus.Add(b); all.Add(b); Place(b, 1); } }
        }
        private static int NextStop(Bus b) { List<float> s = b.l.stops; if (b.dir > 0) { for (int i = 0; i < s.Count; i++) if (s[i] > b.s + 1) return i; } else for (int i = s.Count - 1; i >= 0; i--) if (s[i] < b.s - 1) return i; b.dir = -b.dir; return b.dir > 0 ? Mathf.Min(1, s.Count - 1) : Mathf.Max(0, s.Count - 2); }
        private void Place(Bus b, float k) { Vector2 p = At(b.l, b.s, out Vector2 d); d *= b.dir; if (b.l.kind > 0) p += new Vector2(d.y, -d.x) * Val(b.l, b.l.off, b.s); float y = NHWorld.HeightAt(p.x, p.y) + .08f + Val(b.l, b.l.lift, b.s); Vector3 f = new Vector3(d.x, 0, d.y); f.y = (NHWorld.HeightAt(p.x + d.x * 3, p.y + d.y * 3) - NHWorld.HeightAt(p.x - d.x * 3, p.y - d.y * 3)) / 6f; Vector3 w = new Vector3(p.x, y, p.y); b.t.position = k >= 1 ? w : Vector3.Lerp(b.t.position, w, k); Quaternion q = Quaternion.LookRotation(f.normalized, Vector3.up); b.t.rotation = k >= 1 ? q : Quaternion.Slerp(b.t.rotation, q, k); }
        public bool Blocks(Vector3 pos, Vector3 fwd, float reach) { foreach (Bus b in all) { Vector3 d = b.t.position - pos; if (d.sqrMagnitude > 1600) continue; float z = Vector3.Dot(d, fwd); if (z > 1 && z < reach + (b.l.kind == 3 ? 8 : 4) && Mathf.Abs(Vector3.Dot(d, new Vector3(fwd.z, 0, -fwd.x))) < 1.9f) return true; } return false; }
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Bus");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (player == null) return; Vector3 me = player.WorldPos; foreach (Bus b in all)
            {
                Vector3 to = b.t.position - me; bool near = to.sqrMagnitude < 650 * 650; if (b.t.gameObject.activeSelf != near) b.t.gameObject.SetActive(near); if (b.wait > 0) { b.wait -= dt; b.v = 0; continue; } float left = Mathf.Abs(b.l.stops[b.next] - b.s), max = b.l.kind == 0 ? 6.5f : 11f, want = Mathf.Min(max, .8f + left * .45f); if (near && b.block < 5f) { Vector3 f = b.t.forward; bool hit = false; if (player.Ride != b.t) { Vector3 d = me - b.t.position; float z = Vector3.Dot(d, f); if (z > 0 && z < 11 && Mathf.Abs(Vector3.Dot(d, b.t.right)) < 1.7f) hit = true; } foreach (NHTraffic.Car c in traffic.pool) if (c.active) { Vector3 d = c.t.position - b.t.position; if (d.sqrMagnitude > 200) continue; float z = Vector3.Dot(d, f); if (z > 1 && z < 9 && Mathf.Abs(Vector3.Dot(d, b.t.right)) < 1.8f) hit = true; } if (hit) { want = 0; b.block += dt; } else b.block = 0; } else b.block = Mathf.Max(0, b.block - dt * .5f) > 4.5f ? b.block - dt : 0;
                b.v = Mathf.MoveTowards(b.v, want, dt * (want < b.v ? 6f : 1.8f)); b.s += b.v * b.dir * dt; if (Mathf.Abs(b.l.stops[b.next] - b.s) < .9f || b.dir > 0 && b.s > b.l.stops[b.next] || b.dir < 0 && b.s < b.l.stops[b.next]) { b.wait = 6; if (player.Ride == b.t) NHHud.Toast("Durak " + (b.next + 1) + " / " + b.l.stops.Count + "   " + b.l.name); b.next = NextStop(b); } Place(b, Mathf.Clamp01(dt * 7f));
            }
        }
        public Bus Near(Vector3 p) { foreach (Bus b in all) if (b.v < 2.5f && (b.t.position - p).sqrMagnitude < (b.l.kind == 3 ? 62 : 28)) return b; return null; }
        public Bus Of(Transform t) { foreach (Bus b in all) if (b.t == t) return b; return null; }
    }
}
