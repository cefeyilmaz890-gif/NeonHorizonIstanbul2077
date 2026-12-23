using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Trafik (ana yol + sokak + ışıklar), yayalar, tramvay, vapurlar, tekneler ve uçan araçlar. Oyuncunun çevresinde havuzdan üretilir.</summary>
    public class NHTraffic : MonoBehaviour
    {
        public int cars = 54, people = 46; public Transform focus; public NHPlayer player; public NHTransit transit; private float scare; private Vector3 scareP; public void Panic(Vector3 p) { scare = 5; scareP = p; } public void Scare(Vector3 p) { if (scare < 1) NHSocial.OnViolence(p); scare = 5; scareP = p; }

        public class Car
        {
            public Transform t; public int type; public NHCol paint; public bool bike, active;
            public int road = -1; public float s, off; public int sign;                         // ana yol
            public int i, j, di, dj, ni, nj; public bool curve; public float u; public Vector2 a, b, c; public float len;   // sokak
            public float speed, max, wait, ghost; public Vector3 fwd;
        }
        private class Ped { public NHHumanoid h; public int v; public bool active, idle, plaza; public Vector2[] q = new Vector2[4]; public int e, dir; public float t, speed, ang, rad; public Vector2 push; public Vector3 pos; public float yaw, hold; }
        private class Ferry { public Transform t; public List<Vector2> p; public float s, wait, v; public int dir = 1; }
        private class Boat { public Transform t; public Vector2 c; public float r, a, v; }
        private class Av { public Transform t; public Vector3 c; public float r, a, v, tilt; }

        public readonly List<Car> pool = new List<Car>(); private readonly List<Ped> peds = new List<Ped>(); private readonly List<Ferry> ferries = new List<Ferry>(); private readonly List<Boat> boats = new List<Boat>(); private readonly List<Av> avs = new List<Av>();
        private readonly List<Transform> moored = new List<Transform>(); private readonly List<Vector3> moorBase = new List<Vector3>(); private readonly List<int> moorType = new List<int>(); private readonly List<KeyValuePair<Transform, Vector2>> trams = new List<KeyValuePair<Transform, Vector2>>();
        private NHRng rng = new NHRng(4242); private float clock; private int phase = -1; private NHWorld.Road bagdat; private bool warm = true;
        private static readonly float[] LaneH = { 3.4f, 7.05f, 10.75f, 14.6f }, LaneA = { 3.8f, 7.4f, 11.05f };

        public void Setup()
        {
            SetCounts(cars, people);
            foreach (NHMapData.Route r in NHMapData.Routes)
            {
                List<Vector2> w = RoutePath(r); if (w.Count < 12) continue; Ferry f = new Ferry { t = NHModels.MakeBoat(3, transform).transform, p = w, s = rng.Range(0, w.Count * 10f - 10f), dir = rng.Chance(.5f) ? 1 : -1 }; ferries.Add(f);
            }
            for (int k = 0; k < 400 && boats.Count < 12; k++)
            {
                Vector2 c = new Vector2(rng.Range(-4300, 4300), rng.Range(-4700, 1500)); float r = rng.Range(70, 200); bool ok = true; for (int q = 0; q < 12; q++) { float a = q * Mathf.PI / 6; if (NHWorld.Sample(NHWorld.Coast, c.x + Mathf.Cos(a) * r, c.y + Mathf.Sin(a) * r) > -30f) ok = false; }
                if (ok) boats.Add(new Boat { t = NHModels.MakeBoat(boats.Count % 3, transform).transform, c = c, r = r, a = rng.Range(0, 6), v = rng.Range(5, 13) * (rng.Chance(.5f) ? 1 : -1) });
            }
            foreach (NHLandmarks.Moor m in NHLandmarks.Moorings) { Transform t = NHModels.MakeBoat(m.type, transform).transform; t.localPosition = m.p; t.localRotation = Quaternion.Euler(0, m.yaw, 0); moored.Add(t); moorBase.Add(m.p); moorType.Add(m.type); }
            for (int k = 0; k < 14; k++) avs.Add(new Av { t = NHModels.MakeAV(transform).transform, c = new Vector3(rng.Range(-1800, 2600), rng.Range(95, 230), rng.Range(-900, 2600)), r = rng.Range(300, 1100), a = rng.Range(0, 6), v = rng.Range(28, 55) * (k % 2 == 0 ? 1 : -1) });
            foreach (NHWorld.Road R in NHWorld.Roads) if (R.name == "BAGDAT_CADDESI") bagdat = R;
            if (bagdat != null) for (int k = 0; k < 4; k++) trams.Add(new KeyValuePair<Transform, Vector2>(NHModels.MakeTram(transform).transform, new Vector2(k * .5f, k)));
        }

        /// <summary>Trafik ve yaya sayısını oyun sırasında değiştirir.</summary>
        public void SetCounts(int nc, int np)
        {
            while (pool.Count > nc) { Car c = pool[pool.Count - 1]; pool.RemoveAt(pool.Count - 1); c.active = false; Destroy(c.t.gameObject); } while (peds.Count > np) { Ped p = peds[peds.Count - 1]; peds.RemoveAt(peds.Count - 1); Destroy(p.h.gameObject); }
            for (int k = pool.Count; k < nc; k++)
            {
                Car c = new Car { bike = k % 9 == 0, type = k % 7 == 1 ? NHModels.Taxi : k % 11 == 2 ? NHModels.Dolmus : rng.Int(0, 4), paint = NHModels.RandomPaint(ref rng) };
                c.t = (c.bike ? NHModels.MakeBike(c.paint, true, transform) : NHModels.MakeCar(c.type, c.type == NHModels.Taxi ? NHCol.Yellow : c.paint, true, true, transform)).transform; c.t.gameObject.SetActive(false); pool.Add(c);
            }
            for (int k = peds.Count; k < np; k++) { int v = NHModels.Street(k); Ped p = new Ped { v = v, h = NHModels.MakeHuman(v, transform) }; p.h.gameObject.SetActive(false); peds.Add(p); }
            cars = nc; people = np;
        }

        public static List<Vector2> RoutePath(NHMapData.Route r)
        {
            List<Vector2> o = new List<Vector2>(); int n = r.pts.Length;
            for (int i = 0; i < n - 1; i++)
            {
                Vector2 a = NHWorld.ToWorld(r.pts[Mathf.Max(0, i - 1)]), b = NHWorld.ToWorld(r.pts[i]), c = NHWorld.ToWorld(r.pts[i + 1]), d = NHWorld.ToWorld(r.pts[Mathf.Min(n - 1, i + 2)]); int m = Mathf.CeilToInt(Vector2.Distance(b, c) / 10f);
                for (int k = 0; k < m; k++) { float t = k / (float)m, t2 = t * t, t3 = t2 * t; Vector2 p = .5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t2 + (3 * b - a - 3 * c + d) * t3); if (NHWorld.Sample(NHWorld.Coast, p.x, p.y) < -24f) o.Add(p); else if (o.Count > 14) return o; else o.Clear(); }
            }
            return o;
        }

        // ------------------------------------------------------------ TRAFİK IŞIĞI
        private bool Green(bool xAxis) { if (NHSiberHack.Dalga >= 0) return NHSiberHack.Dalga == 0 == xAxis; float p = clock % 26f; return xAxis ? p < 11f : p >= 13f && p < 24f; }
        private void Signals()
        {
            float p = clock % 26f; int ph = p < 11 ? 0 : p < 13 ? 1 : p < 24 ? 2 : 3; if (ph == phase) return; phase = ph; Color g = new Color(.1f, 1f, .35f), y = new Color(1f, .6f, .05f), r = new Color(1f, .06f, .05f);
            NHMaterials.SetSignals(ph == 0 ? g : ph == 1 ? y : r, ph == 2 ? g : ph == 3 ? y : r);
        }

        public void Tick(float dt)
        {
            clock += dt; scare -= dt; Signals(); if (focus == null) return; Vector3 f = focus.position;
            int spawn = warm ? 60 : 3;
            foreach (Car c in pool)
            {
                if (!c.active) { if (spawn-- > 0) for (int k = 0; k < (warm ? 12 : 2) && !c.active; k++) Spawn(c, f, warm ? 22f : 130f); continue; }
                Step(c, dt); Vector3 d = c.t.position - f; if (d.x * d.x + d.z * d.z > 420f * 420f) Off(c);
            }
            int ps = warm ? 80 : 2;
            foreach (Ped p in peds)
            {
                if (!p.active) { if (ps-- > 0) for (int k = 0; k < (warm ? 14 : 3) && !p.active; k++) SpawnPed(p, f, warm ? 5f : 45f); continue; }
                StepPed(p, dt, f); Vector3 d = p.pos - f; if (d.x * d.x + d.z * d.z > 175f * 175f) { p.active = false; p.h.gameObject.SetActive(false); }
            }
            warm = false; Sea(dt); Sky(dt); Trams(dt);
        }
        public void Rewarm() { warm = true; foreach (Car c in pool) Off(c); foreach (Ped p in peds) { p.active = false; p.h.gameObject.SetActive(false); } }
        private static void Off(Car c) { c.active = false; c.t.gameObject.SetActive(false); }
        /// <summary>Işına en yakın yaya; vurulursa ragdoll olur.</summary>
        public bool HitPed(Vector3 o, Vector3 d, float max, float push, out Vector3 at)
        {
            Ped b = null; float bt = max; at = o; foreach (Ped p in peds) { if (!p.active) continue; Vector3 c = p.pos + Vector3.up * .95f - o; float t = Vector3.Dot(c, d); if (t < 0 || t > bt) continue; Vector3 e = c - d * t; if (e.x * e.x + e.z * e.z < .09f && Mathf.Abs(e.y) < .9f) { b = p; bt = t; } } if (b == null) return false; at = o + d * bt; Down(b, new Vector3(d.x, .25f, d.z) * push); return true;
        }
        private void Down(Ped p, Vector3 push) { NHLootSystem.PedLoot(p.pos, p.v); NHRagdoll.Spawn(p.v, p.pos + Vector3.up * .04f, p.yaw, push, transform); p.active = false; p.h.gameObject.SetActive(false); }
        public Car HitCar(Vector3 o, Vector3 d, float max, out Vector3 at) { Car b = null; float bt = max; foreach (Car c in pool) { if (!c.active) continue; Vector3 q = c.t.position + Vector3.up * .8f - o; float t = Vector3.Dot(q, d); if (t < 0 || t > bt) continue; if ((q - d * t).sqrMagnitude < 1.4f) { b = c; bt = t - 1; } } at = o + d * bt; return b; }
        public void Blast(Vector3 p, float r)
        {
            foreach (Ped q in peds) if (q.active) { Vector3 d = q.pos - p; if (d.magnitude < r) Down(q, d.normalized * 6 + Vector3.up * 5); } foreach (Car c in pool) if (c.active && (c.t.position - p).sqrMagnitude < r * r) { Vector3 d = c.t.position - p; NHVehicle v = NHVehicle.Create(c.bike ? NHVehicle.Kind.Bike : NHVehicle.Kind.Car, c.type, c.type == NHModels.Taxi ? NHCol.Yellow : c.paint, c.t.position, c.t.eulerAngles.y, transform.parent); v.Blast(d.normalized * 10 + Vector3.up * 8); Off(c); Destroy(v.gameObject, 45f); }
        }
        public Car Nearest(Vector3 p, float r) { Car b = null; foreach (Car c in pool) if (c.active) { float d = Vector3.Distance(c.t.position, p); if (d < r) { r = d; b = c; } } return b; }
        public void Take(Car c) => Off(c);
        /// <summary>Bağlı teknelerden en yakını; yoksa -1.</summary>
        public int NearBoat(Vector3 p, float r) { int b = -1; for (int k = 0; k < moored.Count; k++) { Transform t = moored[k]; if ((t.position - p).sqrMagnitude > 400f) continue; float d = NHVehicle.HullDistance(t.position, t.eulerAngles.y, moorType[k], p); if (d < r) { r = d; b = k; } } return b; }
        public NHVehicle TakeBoat(int k, Transform parent) { Transform t = moored[k]; NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Boat, moorType[k], NHCol.White, t.position, t.eulerAngles.y, parent); Destroy(t.gameObject); moored.RemoveAt(k); moorBase.RemoveAt(k); moorType.RemoveAt(k); return v; }

        // ------------------------------------------------------------ ARAÇLAR
        private void Spawn(Car c, Vector3 f, float min)
        {
            int cx = NHWorld.ChunkOf(f.x) + rng.Int(-1, 2), cz = NHWorld.ChunkOf(f.z) + rng.Int(-1, 2); if (cx < 0 || cz < 0 || cx >= NHWorld.Chunks || cz >= NHWorld.Chunks) return; List<int> segs = NHWorld.ChunkRoadSegs[cz * NHWorld.Chunks + cx]; Vector3 pos;
            if (segs != null && rng.Chance(.6f))
            {
                int id = segs[rng.Int(0, segs.Count)]; c.road = id >> 16; NHWorld.Road R = NHWorld.Roads[c.road]; c.s = (id & 0xFFFF) * 10f; c.sign = rng.Chance(.5f) ? 1 : -1; Lane(c, R); pos = Pose(c, out c.fwd);
            }
            else
            {
                c.road = -1; int i = cx * 2 + rng.Int(0, 2), j = cz * 2 + rng.Int(0, 2); bool x = rng.Chance(.5f); if (!(x ? NHWorld.EdgeX[i, j] : NHWorld.EdgeZ[i, j])) return; int s = rng.Chance(.5f) ? 1 : -1; c.di = x ? s : 0; c.dj = x ? 0 : s; c.i = i + (x && s < 0 ? 1 : 0); c.j = j + (!x && s < 0 ? 1 : 0); c.max = c.bike ? 11f : 8.5f; Line(c); c.u = rng.Range(0, c.len * .7f); pos = Pose(c, out c.fwd);
            }
            float d2 = (pos - f).sqrMagnitude; if (d2 < min * min || d2 > 380f * 380f) return; foreach (Car o in pool) if (o.active && (o.t.position - pos).sqrMagnitude < 170f) return;
            c.active = true; c.speed = c.max * .7f; c.wait = c.ghost = 0; Place(c, pos); c.t.gameObject.SetActive(true);
        }
        private void Lane(Car c, NHWorld.Road R)
        {
            if (R.cls == 'H') { int l = rng.Int(0, 4); c.off = LaneH[l] * R.width / 44f; c.max = 30f - l * 3f; } else { int l = rng.Int(0, R.cls == 'C' ? 2 : 3); c.off = LaneA[l] * R.width / 30f; c.max = R.cls == 'C' ? 12f : 14.5f - l; } if (c.bike) c.max *= 1.2f;
        }
        private static Vector2 N(int i, int j) => NHWorld.Nodes[i, j];
        private static void Ends(int i, int j, int di, int dj, out Vector2 a, out Vector2 b) { Vector2 p = N(i, j), q = N(i + di, j + dj), d = (q - p).normalized, r = new Vector2(d.y, -d.x) * 1.9f; a = p + d * 9.5f + r; b = q - d * 9.5f + r; }
        private static void Line(Car c) { Ends(c.i, c.j, c.di, c.dj, out c.a, out c.b); c.len = Vector2.Distance(c.a, c.b); c.curve = false; c.u = 0; }
        private static bool Edge(int i, int j, int di, int dj)
        {
            int M = NHWorld.Cells; if (i + di < 0 || j + dj < 0 || i + di > M || j + dj > M) return false; return di > 0 ? NHWorld.EdgeX[i, j] : di < 0 ? NHWorld.EdgeX[i - 1, j] : dj > 0 ? NHWorld.EdgeZ[i, j] : NHWorld.EdgeZ[i, j - 1];
        }
        private static int Degree(int i, int j) => (Edge(i, j, 1, 0) ? 1 : 0) + (Edge(i, j, -1, 0) ? 1 : 0) + (Edge(i, j, 0, 1) ? 1 : 0) + (Edge(i, j, 0, -1) ? 1 : 0);

        private static Vector3 Pose(Car c, out Vector3 fwd)
        {
            if (c.road >= 0)
            {
                NHWorld.Road R = NHWorld.Roads[c.road]; Vector3 p = R.At(c.s, out Vector3 d); Vector3 r = new Vector3(d.z, 0, -d.x).normalized; fwd = d * c.sign; p += r * (c.sign * c.off); p.y = R.bridge ? p.y + .3f : NHWorld.HeightAt(p.x, p.z) + NHWorld.MajorY; return p;
            }
            Vector2 q, dir; if (!c.curve) { dir = (c.b - c.a).normalized; q = c.a + dir * c.u; } else { float t = Mathf.Clamp01(c.u / c.len); q = (1 - t) * (1 - t) * c.a + 2 * (1 - t) * t * c.c + t * t * c.b; dir = (2 * (1 - t) * (c.c - c.a) + 2 * t * (c.b - c.c)).normalized; }
            fwd = new Vector3(dir.x, 0, dir.y); return NHWorld.Ground(q.x, q.y, NHWorld.StreetY + (NHWorld.Sample(NHWorld.MajorDist, q.x, q.y) < 0 ? .17f : 0));
        }
        private static void Place(Car c, Vector3 p)
        {
            Vector3 f = c.fwd; f.y = 0; f.Normalize(); if (c.road < 0 || !NHWorld.Roads[c.road].bridge) { float a = NHWorld.HeightAt(p.x + f.x * 2, p.z + f.z * 2), b = NHWorld.HeightAt(p.x - f.x * 2, p.z - f.z * 2); f.y = (a - b) / 4f; } else f = c.fwd;
            c.t.position = p; if (f.sqrMagnitude > .01f) c.t.rotation = Quaternion.LookRotation(f, Vector3.up);
        }

        private bool Blocked(Car c, Vector3 o, float half, float reach, Vector3 ofwd, bool vehicle)
        {
            Vector3 d = o - c.t.position; if (d.sqrMagnitude > 1600f || Mathf.Abs(d.y) > 5f) return false; float z = Vector3.Dot(d, c.fwd); if (z < 1f || z > reach + half) return false; Vector3 r = new Vector3(c.fwd.z, 0, -c.fwd.x); if (Mathf.Abs(Vector3.Dot(d, r)) > (vehicle ? 1.75f : 1.5f)) return false; return !vehicle || Vector3.Dot(ofwd, c.fwd) > -.4f;
        }

        private void Step(Car c, float dt)
        {
            float target = c.max, reach = 5.5f + c.speed * 1.05f;
            if (c.ghost > 0) c.ghost -= dt;
            else
            {
                bool bl = false; foreach (Car o in pool) if (o.active && o != c && Blocked(c, o.t.position, 2.4f, reach, o.fwd, true)) { bl = true; target = Mathf.Min(target, (o.t.position - c.t.position).magnitude < 8f ? 0 : o.speed * .8f); }
                if (player != null && Blocked(c, player.WorldPos, player.Vehicle != null ? 2.6f : .8f, reach, player.Vehicle != null ? player.Vehicle.transform.forward : c.fwd, player.Vehicle != null)) { bl = true; target = 0; }
                if (transit != null && transit.Blocks(c.t.position, c.fwd, reach)) { bl = true; target = Mathf.Min(target, 1.5f); }
                foreach (NHVehicle v in NHVehicle.All) if (v != null && (player == null || v != player.Vehicle) && Blocked(c, v.transform.position, 2.4f, reach, c.fwd, true)) { bl = true; target = 0; }
                if (bl && c.speed < .6f) { c.wait += dt; if (c.wait > 7f) { c.wait = 0; c.ghost = 2.5f; } } else c.wait = Mathf.Max(0, c.wait - dt);
            }
            if (c.road < 0 && !c.curve) { float left = c.len - c.u; if (left < 14f && left > 1f && Degree(c.i + c.di, c.j + c.dj) >= 3 && !Green(c.di != 0)) { Vector2 n = N(c.i + c.di, c.j + c.dj); if (NHWorld.Sample(NHWorld.MajorDist, n.x, n.y) >= 25f) target = Mathf.Min(target, Mathf.Max(0, (left - 2.2f) * .8f)); } if (left < 16f) target = Mathf.Min(target, 6.5f); }
            if (c.curve) target = Mathf.Min(target, 5.5f);
            c.speed = Mathf.MoveTowards(c.speed, target, (target < c.speed ? 13f : 4f) * dt); float adv = c.speed * dt;
            if (c.road >= 0)
            {
                NHWorld.Road R = NHWorld.Roads[c.road]; c.s += adv * c.sign; if (c.s <= 1f || c.s >= R.length - 1f) if (!Hop(c, R)) { Off(c); return; }
            }
            else
            {
                c.u += adv; if (c.u >= c.len)
                {
                    float rest = c.u - c.len; if (c.curve) { c.i += 0; c.di = c.ni; c.dj = c.nj; Line(c); }
                    else
                    {
                        int i = c.i + c.di, j = c.j + c.dj, st = rng.Int(0, 4), nd = -1; int[] X = { 1, -1, 0, 0 }, Z = { 0, 0, 1, -1 }; for (int k = 0; k < 4; k++) { int q = (st + k) % 4; if (X[q] == -c.di && Z[q] == -c.dj) continue; if (Edge(i, j, X[q], Z[q])) { nd = q; if (X[q] == c.di && Z[q] == c.dj || rng.Chance(.5f)) break; } }
                        if (nd < 0) { Off(c); return; } Vector2 d0 = (c.b - c.a).normalized, e = c.b; c.i = i; c.j = j; c.ni = X[nd]; c.nj = Z[nd]; Ends(i, j, c.ni, c.nj, out Vector2 a, out Vector2 _); c.c = e + d0 * Mathf.Max(1f, Vector2.Dot(a - e, d0) * (c.ni == c.di && c.nj == c.dj ? .5f : 1f)); c.a = e; c.b = a; c.curve = true; c.len = (Vector2.Distance(e, c.c) + Vector2.Distance(c.c, a)) * .85f + .5f;
                    }
                    c.u = rest;
                }
            }
            Vector3 p = Pose(c, out Vector3 f); c.fwd = Vector3.Slerp(c.fwd, f, Mathf.Clamp01(dt * 9f)); Place(c, p);
        }
        private bool Hop(Car c, NHWorld.Road R)
        {
            Vector3 e = c.s <= 1f ? R.p[0] : R.p[R.p.Length - 1]; if (R.cls != 'H') return false;
            for (int k = 0; k < NHWorld.Roads.Length; k++) { NHWorld.Road Q = NHWorld.Roads[k]; if (Q == R || Q.cls != 'H') continue; if ((Q.p[0] - e).sqrMagnitude < 900f) { c.road = k; c.s = 2f; c.sign = 1; Lane(c, Q); return true; } if ((Q.p[Q.p.Length - 1] - e).sqrMagnitude < 900f) { c.road = k; c.s = Q.length - 2f; c.sign = -1; Lane(c, Q); return true; } }
            return false;
        }

        // ------------------------------------------------------------ YAYALAR
        private void SpawnPed(Ped p, Vector3 f, float min)
        {
            NHWorld.Reserve sq = NHWorld.GetReserve("MEYDAN_KADIKOY"); p.push = Vector2.zero; p.hold = 0; p.dir = rng.Chance(.5f) ? 1 : -1; p.speed = rng.Range(1.05f, 1.6f) * (p.v == 7 || p.v == 12 || p.v == 27 || p.v == 30 || p.v == 36 ? .68f : 1f); p.plaza = false;
            if (Mathf.Abs(f.x - sq.c.x) < 130 && Mathf.Abs(f.z - sq.c.y) < 130 && rng.Chance(.6f)) { p.plaza = true; p.idle = rng.Chance(.35f); p.ang = rng.Range(0, 6.28f); p.rad = rng.Range(20, 60); }
            else
            {
                int i = Mathf.FloorToInt((f.x + NHWorld.Half) / NHWorld.CellSize) + rng.Int(-1, 2), j = Mathf.FloorToInt((f.z + NHWorld.Half) / NHWorld.CellSize) + rng.Int(-1, 2); if (i < 0 || j < 0 || i >= NHWorld.Cells || j >= NHWorld.Cells || NHWorld.Block[i, j] == 0) return; Vector2[] n = { N(i, j), N(i + 1, j), N(i + 1, j + 1), N(i, j + 1) }; float ins = NHWorld.StreetHalf + rng.Range(1.7f, 3.5f);
                for (int k = 0; k < 4; k++) { Vector2 a = n[(k + 3) % 4], b = n[k], c = n[(k + 1) % 4], e0 = (b - a).normalized, e1 = (c - b).normalized, n0 = new Vector2(-e0.y, e0.x), n1 = new Vector2(-e1.y, e1.x), m = (n0 + n1).normalized; p.q[k] = b + m * (ins / Mathf.Max(.4f, Vector2.Dot(m, n1))); }
                p.e = rng.Int(0, 4); p.t = rng.Value; p.idle = rng.Chance(.16f);
            }
            Vector2 w = PedPos(p, out Vector2 d); Vector3 g = NHWorld.Ground(w.x, w.y, .2f); float q2 = (g - f).sqrMagnitude; if (q2 < min * min || q2 > 150f * 150f || NHWorld.Sample(NHWorld.MajorDist, w.x, w.y) < 1.5f) return;
            int sinif = NHWorld.Wealth(g.x, g.z); if (sinif == 2 && p.v >= 32 && p.v < 40 || sinif == 0 && p.v >= 24 && p.v < 32) return;
            p.pos = g; p.yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg + (p.idle ? rng.Range(60, 120) : 0); p.active = true; p.h.gameObject.SetActive(true);
        }
        private Vector2 PedPos(Ped p, out Vector2 dir)
        {
            if (p.plaza) { NHWorld.Reserve sq = NHWorld.GetReserve("MEYDAN_KADIKOY"); dir = new Vector2(-Mathf.Sin(p.ang), Mathf.Cos(p.ang)) * p.dir; return sq.c + new Vector2(Mathf.Cos(p.ang), Mathf.Sin(p.ang)) * p.rad; }
            Vector2 a = p.q[p.e], b = p.q[(p.e + 1) % 4]; dir = (b - a).normalized * p.dir; return Vector2.Lerp(a, b, p.t);
        }
        public bool NearPed(Vector3 o, float r, out Transform t, out int id) { t = null; id = -1; float b = r * r; for (int i = 0; i < peds.Count; i++) { if (!peds[i].active) continue; float q = (peds[i].pos - o).sqrMagnitude; if (q < b) { b = q; id = i; t = peds[i].h.transform; } } return id >= 0; }
        public void HoldPed(int id, float sec) { if (id >= 0 && id < peds.Count) peds[id].hold = sec; }
        public bool PedPos(int id, out Vector3 p) { p = Vector3.zero; if (id < 0 || id >= peds.Count || !peds[id].active) return false; p = peds[id].pos; return true; }
        private void StepPed(Ped p, float dt, Vector3 f)
        {
            if (NHSiberKisi.Kilitli(p.h)) { int z = NHSiberKisi.Poz(p.h, -1); if (z >= 0) p.h.Pose(z, Time.time); else p.h.Animate(0, true, dt); return; } if (p.hold > 0 && scare <= 0) { p.hold -= dt; Vector3 h = f - p.pos; if (h.sqrMagnitude < 36) p.yaw = Mathf.MoveTowardsAngle(p.yaw, Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg, 300f * dt); p.h.transform.rotation = Quaternion.Euler(0, p.yaw, 0); p.h.Animate(0, true, dt); return; }
            bool run = scare > 0 && (p.pos - scareP).sqrMagnitude < 900; float v = run ? 5.2f : p.idle ? 0 : p.speed;
            if (!p.idle || run)
            {
                if (p.plaza) p.ang += p.dir * v * dt / p.rad;
                else { float l = Mathf.Max(1f, Vector2.Distance(p.q[p.e], p.q[(p.e + 1) % 4])); p.t += p.dir * v * dt / l; if (p.t > 1) { p.t = 0; p.e = (p.e + 1) % 4; } else if (p.t < 0) { p.t = 1; p.e = (p.e + 3) % 4; } }
            }
            Vector2 w = PedPos(p, out Vector2 d); if (!p.plaza && !p.idle && NHWorld.Sample(NHWorld.MajorDist, w.x, w.y) < 1f) { p.dir = -p.dir; p.t += p.dir * .04f; }
            if (player != null && player.Vehicle != null && player.Vehicle.Speed > 7f) { Vector3 q = p.pos - player.Vehicle.transform.position; Transform vt = player.Vehicle.transform; if (Mathf.Abs(q.y) < 2 && Mathf.Abs(Vector3.Dot(q, vt.right)) < 1.15f && Mathf.Abs(Vector3.Dot(q, vt.forward)) < 2.6f) { Down(p, player.Vehicle.vel * .55f + Vector3.up * 2.2f); NHAudio.Play(NHAudio.Sfx.Door, .8f, .7f); return; } }
            Vector2 away = new Vector2(p.pos.x - f.x, p.pos.z - f.z); float dist = away.magnitude; bool car = player != null && player.Vehicle != null; float R = car ? 4.5f : 1f; if (dist < R && dist > .01f) p.push += away / dist * ((R - dist) * dt * (car ? 9f : 4f)); p.push = Vector2.ClampMagnitude(Vector2.Lerp(p.push, Vector2.zero, dt * .7f), 3.5f); w += p.push;
            float y = NHWorld.HeightAt(w.x, w.y) + (p.plaza ? .2f : NHWorld.PadY); p.pos = new Vector3(w.x, y, w.y); if (!p.idle) p.yaw = Mathf.MoveTowardsAngle(p.yaw, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 260f * dt);
            p.h.transform.position = p.pos; p.h.transform.rotation = Quaternion.Euler(0, p.yaw, 0); if (dist < 90f) p.h.Animate(v, true, dt);
        }

        // ------------------------------------------------------------ DENİZ / HAVA / TRAMVAY
        public static float Wave(float x, float z, float t) => Mathf.Sin(x * .06f + t * .9f) * .16f + Mathf.Sin(z * .09f - t * 1.2f) * .11f;
        private void Bob(Transform t, Vector2 p, float yaw, float heel) { float T = Time.time; t.position = new Vector3(p.x, Wave(p.x, p.y, T), p.y); t.rotation = Quaternion.Euler(Mathf.Sin(T * .8f + p.x) * 1.1f, yaw, heel + Mathf.Sin(T * .65f + p.y) * 1.8f); }
        private void Sea(float dt)
        {
            foreach (Ferry f in ferries)
            {
                float L = (f.p.Count - 1) * 10f, left = f.dir > 0 ? L - f.s : f.s; if (f.wait > 0) { f.wait -= dt; f.v = 0; if (f.wait <= 0) f.dir = -f.dir; } else { f.v = Mathf.MoveTowards(f.v, Mathf.Clamp(left * .09f + .4f, .4f, 9.5f), dt * .9f); f.s += f.v * f.dir * dt; if (left < 1.5f) f.wait = 14f; }
                f.s = Mathf.Clamp(f.s, 0, L - .1f); int i = (int)(f.s / 10f); Vector2 a = f.p[i], b = f.p[Mathf.Min(f.p.Count - 1, i + 1)], d = (f.p[Mathf.Min(f.p.Count - 1, i + 3)] - f.p[Mathf.Max(0, i - 2)]) * f.dir; float yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; yaw = Mathf.MoveTowardsAngle(f.t.eulerAngles.y, yaw, dt * 14f + (Time.timeSinceLevelLoad < 1f ? 360 : 0)); Bob(f.t, Vector2.Lerp(a, b, f.s / 10f - i), yaw, 0);
            }
            foreach (Boat b in boats) { b.a += b.v * dt / b.r; Bob(b.t, b.c + new Vector2(Mathf.Cos(b.a), Mathf.Sin(b.a)) * b.r, -b.a * Mathf.Rad2Deg + (b.v > 0 ? 0 : 180), b.v > 0 ? 4 : -4); }
            float T = Time.time; for (int k = 0; k < moored.Count; k++) { Vector3 p = moorBase[k]; p.y = Wave(p.x, p.z, T) * .7f; moored[k].localPosition = p; }
        }
        private void Sky(float dt) { foreach (Av a in avs) { a.a += a.v * dt / a.r; float c = Mathf.Cos(a.a), s = Mathf.Sin(a.a); a.t.position = a.c + new Vector3(c * a.r, Mathf.Sin(a.a * 3f) * 12f, s * a.r * .7f); Vector3 d = new Vector3(-s, 0, c * .7f) * Mathf.Sign(a.v); a.t.rotation = Quaternion.LookRotation(d, Vector3.up) * Quaternion.Euler(0, 0, a.v > 0 ? 9 : -9); } }
        private void Trams(float dt)
        {
            if (bagdat == null) return;
            for (int k = 0; k < trams.Count; k++)
            {
                float L = bagdat.length - 60f, s = Mathf.PingPong(clock * 9f + trams[k].Value.x * L, L) + 30f; Vector3 p = bagdat.At(s, out Vector3 d); Vector3 r = new Vector3(d.z, 0, -d.x).normalized; p.y = NHWorld.HeightAt(p.x, p.z) + .3f; trams[k].Key.position = p; trams[k].Key.rotation = Quaternion.LookRotation(d, Vector3.up);
            }
        }
    }
}
