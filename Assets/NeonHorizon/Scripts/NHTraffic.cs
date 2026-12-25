using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Trafik (ana yol + sokak + ışıklar), yayalar, tramvay, vapurlar, tekneler ve uçan araçlar. Oyuncunun çevresinde havuzdan üretilir.</summary>
    public class NHTraffic : MonoBehaviour
    {
        public int cars = 54, people = 46; public Transform focus; public NHPlayer player; public NHTransit transit; private float scare; private Vector3 scareP; public void Panic(Vector3 p) { scare = 5; scareP = p; Tepki(p, false); } public void Scare(Vector3 p) { if (scare < 1) { NHSocial.OnViolence(p); NHPolis.Suc(p, 7, "Silah sesi ihbarı"); } scare = 5; scareP = p; Tepki(p, true); }

        public class Car
        {
            public Transform t; public int type; public NHCol paint; public bool bike, active; public Vector3 yer; public float ek;
            public NHWorld.Edge e, next; public int dir, ndir, node, lane; public float u, off, len; public bool curve, light, axis, lift, sharp; public Vector3 a, b, c;
            public float speed, max, wait, ghost; public Vector3 fwd;
        }
        private class Ped { public NHHumanoid h; public int v; public bool active, idle, plaza; public NHWorld.Edge e; public int side, dir; public float corner, wob, sik; public Vector2 from; public float t, speed, ang, rad, tepT; public int tep; public bool suclu; public Vector2 push; public Vector3 pos; public float yaw, hold; }
        private class Ferry { public Transform t; public List<Vector2> p; public float s, wait, v; public int dir = 1; }
        private class Boat { public Transform t; public Vector2 c; public float r, a, v; }
        private class Av { public Transform t; public Vector3 c; public float r, a, v, tilt; }

        public readonly List<Car> pool = new List<Car>(); private readonly List<Ped> peds = new List<Ped>(); private readonly List<Ferry> ferries = new List<Ferry>(); private readonly List<Boat> boats = new List<Boat>(); private readonly List<Av> avs = new List<Av>();
        private readonly List<Transform> moored = new List<Transform>(); private readonly List<Vector3> moorBase = new List<Vector3>(); private readonly List<int> moorType = new List<int>();
        private NHRng rng = new NHRng(4242); private float clock; private int phase = -1; private bool warm = true;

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
            for (int k = 0; k < 14; k++) avs.Add(new Av { t = NHModels.MakeAV(transform).transform, c = new Vector3(rng.Range(-1800, 2600), rng.Range(95, 230), rng.Range(-900, 2600)), r = rng.Range(300, 1100), a = rng.Range(0, 6), v = rng.Range(28, 55) * (k % 2 == 0 ? 1 : -1) }); foreach (Av a in avs) foreach (Renderer r in a.t.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// <summary>Trafik ve yaya sayısını oyun sırasında değiştirir.</summary>
        public void SetCounts(int nc, int np)
        {
            while (pool.Count > nc) { Car c = pool[pool.Count - 1]; pool.RemoveAt(pool.Count - 1); c.active = false; Destroy(c.t.gameObject); } while (peds.Count > np) { Ped p = peds[peds.Count - 1]; peds.RemoveAt(peds.Count - 1); Destroy(p.h.gameObject); }
            for (int k = pool.Count; k < nc; k++)
            {
                Car c = new Car { bike = k % 9 == 0, type = k % 7 == 1 ? NHModels.Taxi : k % 11 == 2 ? NHModels.Dolmus : k % 13 == 4 ? NHModels.Panelvan + k / 13 % 2 * (NHModels.Minibus - NHModels.Panelvan) : k % 23 == 6 ? NHModels.Kamyon : NHModels.Tur(rng.Int(0, 20)), paint = NHModels.RandomPaint(ref rng) };
                c.t = (c.bike ? NHModels.MakeBike(c.paint, true, transform) : NHModels.MakeCar(c.type, c.type == NHModels.Taxi ? NHCol.Yellow : c.paint, true, true, transform)).transform; c.t.gameObject.SetActive(false); pool.Add(c);
            }
            for (int k = peds.Count; k < np; k++) { int v = NHModels.Street(k); Ped p = new Ped { v = v, h = NHModels.MakeHuman(v, transform) }; if (k % 6 == 2) NHCanta.Tak(p.h, v, k / 6); p.h.gameObject.SetActive(false); peds.Add(p); }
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

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Av");
        private readonly List<Vector4> duran = new List<Vector4>();   // xyz konum, w uzunluk payı
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            clock += dt; scare -= dt; Signals(); if (focus == null) return; Vector3 f = focus.position;
            int spawn = warm ? 60 : 3;
            // Konumlar Tick başında bir kez okunur: 54 aracın birbirine bakması her karede binlerce Transform okuması demekti.
            foreach (Car c in pool) if (c.active) { c.yer = c.t.position; c.ek = Ek(c); }
            duran.Clear(); foreach (NHVehicle v in NHVehicle.All) if (v != null && (player == null || v != player.Vehicle)) { Vector4 q = v.transform.position; q.w = v.kind == NHVehicle.Kind.Car ? Mathf.Max(0, NHModels.Yari(v.type).y - 2.3f) : 0; duran.Add(q); }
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
            warm = false; Sea(dt); Sky(dt);
        }
        public void Rewarm() { warm = true; foreach (Car c in pool) Off(c); foreach (Ped p in peds) { p.active = false; p.h.gameObject.SetActive(false); } }
        private static void Off(Car c) { c.active = false; c.t.gameObject.SetActive(false); }
        /// <summary>Işına en yakın yaya; vurulursa ragdoll olur.</summary>
        public bool HitPed(Vector3 o, Vector3 d, float max, float push, out Vector3 at, bool kursun = false)
        {
            Ped b = null; float bt = max; at = o; foreach (Ped p in peds) { if (!p.active || p.v >= 40 && p.v < 44) continue; Vector3 c = p.pos + Vector3.up * .95f - o; float t = Vector3.Dot(c, d); if (t < 0 || t > bt) continue; Vector3 e = c - d * t; if (e.x * e.x + e.z * e.z < .09f && Mathf.Abs(e.y) < .9f) { b = p; bt = t; } } if (b == null) return false; at = o + d * bt; Vector3 it = new Vector3(d.x, .25f, d.z) * push; if (!kursun) { Down(b, it); return true; }
            NHPolis.Suc(b.pos, 18, "Silahla yaralanan var"); int kv = b.v; NHYara.Vur(kv, b.pos, b.yaw, it, transform, at.y - b.pos.y > 1.5f, push, q => NHLootSystem.PedLoot(q, kv)); b.active = false; b.h.gameObject.SetActive(false); return true;
        }
        /// <summary>Kurşun sürücüye geldiyse: araç sahipsiz kalıp yavaşlar, sürücü yaralı düşer. Motorda sürücü hemen savrulur.</summary>
        public bool SurucuVur(Car c, Vector3 o, Vector3 d, float guc)
        {
            Vector3 yer = c.t.TransformPoint(c.bike ? new Vector3(0, 1.3f, -.12f) : new Vector3(-.38f, 1.08f, -.05f)), e = yer - o; float k = Vector3.Dot(e, d); if (k < 0) return false; e -= d * k; if (e.sqrMagnitude > (c.bike ? .16f : .2f)) return false;
            NHVehicle v = NHVehicle.Create(c.bike ? NHVehicle.Kind.Bike : NHVehicle.Kind.Car, c.type, c.type == NHModels.Taxi ? NHCol.Yellow : c.paint, c.t.position, c.t.eulerAngles.y, transform.parent); v.vel = c.t.forward * c.speed; bool m = c.bike; v.Devrik = m; Off(c); NHPolis.Suc(yer, 22, "Sürücü vuruldu"); scare = Mathf.Max(scare, 4); scareP = yer; StartCoroutine(SurucuDus(v, m, d, guc)); return true;
        }
        private System.Collections.IEnumerator SurucuDus(NHVehicle v, bool motor, Vector3 d, float guc)
        {
            int kv = NHCalma.Kisiler[Random.Range(0, NHCalma.Kisiler.Length)]; if (!motor) { float t = 0; while (v != null && t < 4 && (t < .9f || v.Speed > 1.2f)) { t += Time.deltaTime; yield return null; } } if (v == null) yield break;
            Vector3 p = v.transform.position - v.transform.right * (motor ? .9f : 1.6f); p.y = NHWorld.SurfaceY(p.x, p.z); NHYara.Vur(kv, p, v.transform.eulerAngles.y - 90, -v.transform.right * 2 + d, transform, false, motor ? Mathf.Max(guc, v.Speed) : guc, q => NHLootSystem.PedLoot(q, kv));
        }
        private void Down(Ped p, Vector3 push) { NHPolis.Suc(p.pos, 24, "Yaralı sivil var"); NHLootSystem.PedLoot(p.pos, p.v); NHRagdoll.Spawn(p.v, p.pos + Vector3.up * .04f, p.yaw, push, transform); p.active = false; p.h.gameObject.SetActive(false); }
        public Car HitCar(Vector3 o, Vector3 d, float max, out Vector3 at) { Car b = null; float bt = max; foreach (Car c in pool) { if (!c.active) continue; Vector3 q = c.t.position + Vector3.up * .8f - o; float t = Vector3.Dot(q, d); if (t < 0 || t > bt) continue; if ((q - d * t).sqrMagnitude < 1.4f) { b = c; bt = t - 1; } } at = o + d * bt; return b; }
        public void Blast(Vector3 p, float r)
        {
            NHYara.Patla(p, r); foreach (Ped q in peds) if (q.active) { Vector3 d = q.pos - p; if (d.magnitude < r) Down(q, d.normalized * 6 + Vector3.up * 5); } foreach (Car c in pool) if (c.active && (c.t.position - p).sqrMagnitude < r * r) { Vector3 d = c.t.position - p; NHVehicle v = NHVehicle.Create(c.bike ? NHVehicle.Kind.Bike : NHVehicle.Kind.Car, c.type, c.type == NHModels.Taxi ? NHCol.Yellow : c.paint, c.t.position, c.t.eulerAngles.y, transform.parent); v.Blast(d.normalized * 10 + Vector3.up * 8); Off(c); Destroy(v.gameObject, 45f); }
        }
        public Car Nearest(Vector3 p, float r) { Car b = null; foreach (Car c in pool) if (c.active) { float d = Vector3.Distance(c.t.position, p); if (d < r) { r = d; b = c; } } return b; }
        public void Take(Car c) => Off(c);
        /// <summary>Bağlı teknelerden en yakını; yoksa -1.</summary>
        public int NearBoat(Vector3 p, float r) { int b = -1; for (int k = 0; k < moored.Count; k++) { Transform t = moored[k]; if ((t.position - p).sqrMagnitude > 400f) continue; float d = NHVehicle.HullDistance(t.position, t.eulerAngles.y, moorType[k], p); if (d < r) { r = d; b = k; } } return b; }
        public NHVehicle TakeBoat(int k, Transform parent) { Transform t = moored[k]; NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Boat, moorType[k], NHCol.White, t.position, t.eulerAngles.y, parent); Destroy(t.gameObject); moored.RemoveAt(k); moorBase.RemoveAt(k); moorType.RemoveAt(k); return v; }

        // ------------------------------------------------------------ ARAÇLAR (gerçek yol ağı)
        private static readonly float[] Limit = { 25f, 14.5f, 13f, 10.5f, 8f, 5f, 2f };
        private static int Lanes(NHWorld.Edge e) => e.one ? e.lanes : Mathf.Max(1, e.lanes / 2);
        /// <summary>Gidiş yönünün sağına göre şerit ortası.</summary>
        private static float LaneOff(NHWorld.Edge e, int l) { float mar = e.cls < 2 ? .75f : .4f; if (e.one) { NHYol.Pay(e, out float sol, out float sag); float lw = (e.w - sol - sag) / e.lanes; return e.w * .5f - sag - lw * (l + .5f); } int n = Lanes(e); float w = (e.w * .5f - mar) / n; return e.w * .5f - mar - w * (l + .5f); }
        private static float Start(NHWorld.Edge e, int dir) => dir > 0 ? e.ta : e.tb;
        private static float End(NHWorld.Edge e, int dir) => Mathf.Max(Start(e, dir) + .2f, e.len - (dir > 0 ? e.tb : e.ta));
        private static Vector3 EdgePos(NHWorld.Edge e, int dir, float u, float off, out Vector3 d) { Vector3 p = e.At(dir > 0 ? u : e.len - u, out d); d *= dir; Vector3 r = new Vector3(d.z, 0, -d.x).normalized; p += r * off; p.y = e.bridge ? p.y + NHWorld.StreetY : NHWorld.HeightAt(p.x, p.z) + NHWorld.StreetY; return p; }
        private void Enter(Car c, NHWorld.Edge e, int dir) { c.e = e; c.dir = dir; c.lane = Mathf.Min(c.lane, Lanes(e) - 1); c.off = LaneOff(e, c.lane); c.max = Limit[e.cls] * (e.link ? .7f : 1f) * (c.bike ? 1.15f : 1f) - (e.cls < 2 ? c.lane * 1.4f : 0) * -1f; c.node = dir > 0 ? e.b : e.a; c.light = NHWorld.Signal[c.node] != 0; c.axis = c.light && NHWorld.SignalAxis(e, c.node); c.curve = false; }
        private void Spawn(Car c, Vector3 f, float min)
        {
            int cx = NHWorld.ChunkOf(f.x) + rng.Int(-1, 2), cz = NHWorld.ChunkOf(f.z) + rng.Int(-1, 2); if (cx < 0 || cz < 0 || cx >= NHWorld.Chunks || cz >= NHWorld.Chunks) return; List<int> l = NHWorld.ChunkEdges[cz * NHWorld.Chunks + cx]; if (l == null) return;
            NHWorld.Edge e = NHWorld.Edges[l[rng.Int(0, l.Count)]]; if (e.cls > 4 || e.cls == 4 && rng.Chance(.55f) || e.len < 12f || NHPazar.Var(e)) return; int dir = e.one || rng.Chance(.5f) ? 1 : -1; c.lane = rng.Int(0, Lanes(e)); Enter(c, e, dir); c.u = Mathf.Lerp(Start(e, dir), End(e, dir), rng.Range(0, .8f)); Vector3 pos = EdgePos(e, dir, c.u, c.off, out c.fwd);
            float d2 = (pos - f).sqrMagnitude; if (d2 < min * min || d2 > 380f * 380f) return; foreach (Car o in pool) if (o.active && (o.t.position - pos).sqrMagnitude < 170f) return;
            c.active = true; c.ek = Ek(c); c.speed = c.max * .7f; c.wait = c.ghost = 0; Place(c, pos); c.t.gameObject.SetActive(true);
        }
        private static void Place(Car c, Vector3 p)
        {
            Vector3 f = c.fwd; bool br = c.e.bridge || c.curve && c.lift; if (!br) { f.y = 0; f.Normalize(); float a = NHWorld.HeightAt(p.x + f.x * 2, p.z + f.z * 2), b = NHWorld.HeightAt(p.x - f.x * 2, p.z - f.z * 2); f.y = (a - b) / 4f; }
            c.t.position = c.yer = p; if (f.sqrMagnitude > .01f) c.t.rotation = Quaternion.LookRotation(f, Vector3.up);
        }

        /// <summary>Uzun aracın takip mesafesine eklenen pay.</summary>
        private static float Ek(Car c) => c.bike ? 0 : Mathf.Max(0, NHModels.Yari(c.type).y - 2.3f);
        private bool Blocked(Car c, Vector3 o, float half, float reach, Vector3 ofwd, bool vehicle)
        {
            Vector3 d = o - c.yer; if (d.sqrMagnitude > 1600f || Mathf.Abs(d.y) > 4f) return false; float z = Vector3.Dot(d, c.fwd); if (z < 1f || z > reach + half) return false; Vector3 r = new Vector3(c.fwd.z, 0, -c.fwd.x); if (Mathf.Abs(Vector3.Dot(d, r)) > (vehicle ? 1.75f : 1.5f)) return false; return !vehicle || Vector3.Dot(ofwd, c.fwd) > -.4f;
        }

        private void Step(Car c, float dt)
        {
            float target = c.max, kEk = c.ek, reach = 5.5f + kEk + c.speed * 1.05f;
            if (c.ghost > 0) c.ghost -= dt;
            else
            {
                bool bl = false; foreach (Car o in pool) if (o.active && o != c && Blocked(c, o.yer, 2.4f, reach + o.ek, o.fwd, true)) { bl = true; target = Mathf.Min(target, (o.yer - c.yer).magnitude < 8f + kEk + o.ek ? 0 : o.speed * .8f); }
                if (player != null && Blocked(c, player.WorldPos, player.Vehicle != null ? 2.6f : .8f, reach, player.Vehicle != null ? player.Vehicle.transform.forward : c.fwd, player.Vehicle != null)) { bl = true; target = 0; }
                if (transit != null && transit.Blocks(c.t.position, c.fwd, reach)) { bl = true; target = Mathf.Min(target, 1.5f); }
                foreach (Vector4 v in duran) if (Blocked(c, v, 2.4f, reach + v.w, c.fwd, true)) { bl = true; target = 0; }
                if (bl && c.speed < .6f) { c.wait += dt; if (c.wait > 7f) { c.wait = 0; c.ghost = 2.5f; } } else c.wait = Mathf.Max(0, c.wait - dt);
            }
            if (!c.curve)
            {
                float left = End(c.e, c.dir) - c.u; if (c.light && left < 26f && left > 3.6f && !Green(c.axis)) target = Mathf.Min(target, Mathf.Max(0, (left - 5.6f) * .8f)); if (left < 14f && NHWorld.NodeEdges[c.node].Length > 2) target = Mathf.Min(target, c.e.cls < 2 ? 10f : 6.5f);
                if (c.speed > 6f) { float q = Mathf.Min(c.e.len, c.u + c.speed * .9f); c.e.At(c.dir > 0 ? q : c.e.len - q, out Vector3 fd); if (Vector3.Dot(fd * c.dir, c.fwd) < .93f) target = Mathf.Min(target, c.e.cls == 0 ? 13f : 6.5f); }
            }
            else target = Mathf.Min(target, c.len > 3f && c.sharp ? 5.5f : c.max);
            c.speed = Mathf.MoveTowards(c.speed, target, (target < c.speed ? 13f : 4f) * dt); c.u += c.speed * dt; Vector3 p, f;
            for (int g = 0; g < 4; g++)
            {
                if (c.curve) { if (c.u < c.len) break; float r = c.u - c.len; Enter(c, c.next, c.ndir); c.u = Start(c.e, c.dir) + r; }
                else { float end = End(c.e, c.dir); if (c.u < end) break; float r = c.u - end; if (!Turn(c)) { Off(c); return; } c.u = r; }
            }
            if (c.curve) { float t = Mathf.Clamp01(c.u / c.len); p = (1 - t) * (1 - t) * c.a + 2 * (1 - t) * t * c.c + t * t * c.b; f = (2 * (1 - t) * (c.c - c.a) + 2 * t * (c.b - c.c)).normalized; if (!c.lift) p.y = NHWorld.HeightAt(p.x, p.z) + NHWorld.StreetY; if (f.sqrMagnitude < .5f) f = c.fwd; } else p = EdgePos(c.e, c.dir, c.u, c.off, out f);
            c.fwd = Vector3.Slerp(c.fwd, f, Mathf.Clamp01(dt * 9f)); Place(c, p);
        }
        /// <summary>Kavşakta yeni yol seçer: tek yönlere uyar, düz gitmeyi yeğler.</summary>
        private bool Turn(Car c)
        {
            Vector3 A = EdgePos(c.e, c.dir, End(c.e, c.dir), c.off, out Vector3 da); NHWorld.Edge best = null; int bd = 0; float bs = -9;
            foreach (int i in NHWorld.NodeEdges[c.node])
            {
                NHWorld.Edge q = NHWorld.Edges[i]; if (q == c.e || q.cls == 6 || NHPazar.Var(q)) continue; int dir = q.a == c.node ? 1 : q.one ? 0 : -1; if (dir == 0) continue; q.At(dir > 0 ? Mathf.Min(6, q.len) : Mathf.Max(0, q.len - 6), out Vector3 dq); float dot = Vector3.Dot(dq * dir, da); if (dot < -.8f && NHWorld.NodeEdges[c.node].Length > 2) continue;
                float sc = dot * .6f + rng.Value * 1.3f - (q.cls == 5 ? 2f : 0) - Mathf.Max(0, q.cls - c.e.cls) * .25f; if (sc > bs) { bs = sc; best = q; bd = dir; }
            }
            if (best == null) { if (c.e.one || c.e.w < 5) return false; best = c.e; bd = -c.dir; }
            int lane = c.lane; float dt = 0; { best.At(bd > 0 ? Mathf.Min(6, best.len) : Mathf.Max(0, best.len - 6), out Vector3 dq); dq *= bd; dt = da.x * dq.z - da.z * dq.x; } c.sharp = Mathf.Abs(dt) > .35f || best == c.e; lane = dt > .35f ? Lanes(best) - 1 : dt < -.35f ? 0 : Mathf.Min(lane, Lanes(best) - 1); c.lane = lane;
            Vector3 B = EdgePos(best, bd, Start(best, bd), LaneOff(best, lane), out Vector3 db); c.a = A; c.b = B; float dd = (B - A).magnitude; c.c = c.sharp && best != c.e ? A + da * Mathf.Clamp(Vector3.Dot(B - A, da), .5f, 30f) : A + da * dd * .5f; if (best == c.e) c.c = NHWorld.Nodes[c.node] + da * 2; c.lift = c.e.bridge || best.bridge; c.next = best; c.ndir = bd; c.curve = true; c.len = Mathf.Max(.3f, ((c.c - A).magnitude + (B - c.c).magnitude) * .9f); return true;
        }

        // ------------------------------------------------------------ YAYALAR
        private static List<NHWorld.Edge> pazar; private static List<NHWorld.Edge> Pazarlar => pazar ??= NHPazar.Sokaklar();
        private static bool Walkable(NHWorld.Edge e) => !e.bridge && (e.cls == 6 || e.Walk > 0);
        private void SpawnPed(Ped p, Vector3 f, float min)
        {
            NHWorld.Reserve sq = NHWorld.GetReserve("MEYDAN_KADIKOY"); p.push = Vector2.zero; p.hold = p.corner = 0; p.dir = rng.Chance(.5f) ? 1 : -1; p.speed = rng.Range(1.05f, 1.6f) * (p.v == 7 || p.v == 12 || p.v == 27 || p.v == 30 || p.v == 36 ? .68f : 1f); p.plaza = false;
            if (Mathf.Abs(f.x - sq.c.x) < 130 && Mathf.Abs(f.z - sq.c.y) < 130 && rng.Chance(.4f)) { p.plaza = true; p.idle = rng.Chance(.35f); p.ang = rng.Range(0, 6.28f); p.rad = rng.Range(16, 44); }
            else
            {
                float a = rng.Range(0, 6.28f), r = rng.Range(min, 140f), x = f.x + Mathf.Cos(a) * r, z = f.z + Mathf.Sin(a) * r; NHWorld.Edge e = NHWorld.Nearest(x, z, 40f, 0x5E, out _, out float s); if (rng.Chance(.55f)) foreach (NHWorld.Edge pz in Pazarlar) { Vector3 zm = pz.Mid; if ((zm - f).sqrMagnitude < 130 * 130) { e = pz; s = rng.Range(6, pz.len - 6); break; } } if (e == null || !Walkable(e) || e.len < 6) return; p.e = e; p.side = rng.Chance(.5f) ? 1 : -1; if (NHYol.Bosluk(e, s) > -50) p.side = p.dir; p.t = p.dir > 0 ? s : e.len - s; p.sik = 0; p.wob = rng.Range(-.35f, .35f); p.idle = rng.Chance(.14f);
            }
            Vector2 w = PedPos(p, out Vector2 d); if (NHChunkData.InBld(w.x, w.y, .3f)) { p.sik = 1; w = PedPos(p, out d); if (NHChunkData.InBld(w.x, w.y, .2f)) return; } Vector3 g = NHWorld.Ground(w.x, w.y, .2f); float q2 = (g - f).sqrMagnitude; if (q2 < min * min || q2 > 150f * 150f || NHWorld.Sample(NHWorld.MajorDist, w.x, w.y) < (p.plaza ? 1f : -.6f) && p.e?.cls != 6) return;
            int sinif = NHWorld.Wealth(g.x, g.z); if (sinif == 2 && p.v >= 32 && p.v < 40 || sinif == 0 && p.v >= 24 && p.v < 32) return;
            p.pos = g; p.yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg + (p.idle ? rng.Range(60, 120) : 0); p.active = true; p.h.gameObject.SetActive(true);
        }
        private Vector2 PedPos(Ped p, out Vector2 dir)
        {
            if (p.plaza) { NHWorld.Reserve sq = NHWorld.GetReserve("MEYDAN_KADIKOY"); dir = new Vector2(-Mathf.Sin(p.ang), Mathf.Cos(p.ang)) * p.dir; return sq.c + new Vector2(Mathf.Cos(p.ang), Mathf.Sin(p.ang)) * p.rad; }
            Vector2 q = Side(p, p.t, out dir); if (p.corner <= 0) return q; Vector2 v = q - p.from; if (v.sqrMagnitude > .04f) dir = v.normalized; return Vector2.Lerp(q, p.from, p.corner);
        }
        private static Vector2 Side(Ped p, float t, out Vector2 dir) { NHWorld.Edge e = p.e; Vector3 c = e.At(Mathf.Clamp(p.dir > 0 ? t : e.len - t, 0, e.len), out Vector3 d); d *= p.dir; dir = new Vector2(d.x, d.z).normalized; float o = NHPazar.Var(e) ? Mathf.Clamp(e.w * .22f + p.wob * 1.5f, .35f, e.w * .5f - 1.35f) : e.cls == 6 ? e.w * .22f + p.wob * 2 : e.w * .5f + Mathf.Max(.45f, Mathf.Max(1.15f, e.Walk * .62f) + p.wob - p.sik); return new Vector2(c.x, c.z) + new Vector2(dir.y, -dir.x) * (o * p.side); }
        /// <summary>Köşede kaldırımı izler: aynı taraftaki ilk yola döner.</summary>
        private void Corner(Ped p, Vector2 at, Vector2 d)
        {
            int n = p.dir > 0 ? p.e.b : p.e.a; NHWorld.Edge best = null; int bd = 1; float ba = 99; foreach (int i in NHWorld.NodeEdges[n]) { NHWorld.Edge q = NHWorld.Edges[i]; if (q == p.e || !Walkable(q) || q.len < 5) continue; int dir = q.a == n ? 1 : -1; if (p.side * dir < 0 && NHYol.Bosluk(q, q.len * .5f) > -50) continue; q.At(dir > 0 ? Mathf.Min(5, q.len) : Mathf.Max(0, q.len - 5), out Vector3 v); v *= dir; float a = Mathf.Atan2(d.x * v.z - d.y * v.x, d.x * v.x + d.y * v.z) * p.side; if (a < ba) { ba = a; best = q; bd = dir; } }   // en çok kendi tarafına dönen yol
            p.from = at; p.corner = 1; if (best == null) { p.dir = -p.dir; p.side = -p.side; p.t = Start(p.e, p.dir); p.corner = 0; return; } p.e = best; p.dir = bd; p.t = Start(best, bd);
        }
        public bool NearPed(Vector3 o, float r, out Transform t, out int id) { t = null; id = -1; float b = r * r; for (int i = 0; i < peds.Count; i++) { if (!peds[i].active) continue; float q = (peds[i].pos - o).sqrMagnitude; if (q < b) { b = q; id = i; t = peds[i].h.transform; } } return id >= 0; }
        /// <summary>Yayanın model numarası (NHKim konuşanı buna göre seçer).</summary>
        public int PedModel(int id) => id >= 0 && id < peds.Count ? peds[id].v : -1;
        public void HoldPed(int id, float sec) { if (id >= 0 && id < peds.Count) peds[id].hold = sec; }
        public bool PedPos(int id, out Vector3 p) { p = Vector3.zero; if (id < 0 || id >= peds.Count || !peds[id].active) return false; p = peds[id].pos; return true; }
        private float sozT; private void Soz(string s) { if (Time.time < sozT) return; sozT = Time.time + 9; NHHud.Toast(s); }
        /// <summary>Silah sesi ya da kavga: kimi kaçar, kimi çömelir, kimi ellerini kaldırır, uzaktakiler polisi arar ya da videoya çeker.</summary>
        private void Tepki(Vector3 q, bool suclu)
        {
            foreach (Ped p in peds) if (p.active && p.tepT <= 0) { p.suclu = suclu; float u = (p.pos - q).magnitude, z = Random.value; if (u > 45) continue; p.tep = u < 8 ? (z < .4f ? 6 : z < .6f ? 7 : 0) : u < 18 ? (z < .25f ? 7 : 0) : z < .16f ? 8 : z < .32f ? 9 : z < .42f ? 7 : 0; p.tepT = p.tep == 0 ? 7 : Random.Range(6f, 11f); if (u < 26 && p.tep != 8 && z > .2f) Soz(p.tep == 9 ? NHKim.Ceken(p.v) : NHKim.Bagir(p.v)); }
        }
        /// <summary>Test: her tepkiden kaç yaya var (kaçan, eller yukarı, çömelen, arayan, çeken).</summary>
        public string TepkiSay() { int[] n = new int[10]; foreach (Ped p in peds) if (p.active && p.tepT > 0) n[p.tep]++; return "kaçan " + n[0] + " eller " + n[6] + " çömelen " + n[7] + " arayan " + n[8] + " çeken " + n[9]; }
        /// <summary>Nişan alınan yakın yaya ellerini kaldırır.</summary>
        public void Dogrult(Vector3 o, Vector3 d) { foreach (Ped p in peds) { if (!p.active) continue; Vector3 e = p.pos + Vector3.up - o; float l = e.magnitude; if (l < 9 && Vector3.Dot(e / Mathf.Max(l, .01f), d) > .985f) { if (p.tepT <= 0 || p.tep == 0) { NHPolis.Suc(p.pos, 5, "Silahla tehdit"); Soz(NHKim.Yalvar(p.v)); } p.tep = 6; p.tepT = 4; scareP = o; } } }
        private void StepPed(Ped p, float dt, Vector3 f)
        {
            if (NHSiberKisi.Kilitli(p.h)) { int z = NHSiberKisi.Poz(p.h, -1); if (z >= 0) p.h.Pose(z, Time.time); else p.h.Animate(0, true, dt); return; } if (p.hold > 0 && scare <= 0) { p.hold -= dt; Vector3 h = f - p.pos; if (h.sqrMagnitude < 36) p.yaw = Mathf.MoveTowardsAngle(p.yaw, Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg, 300f * dt); p.h.transform.rotation = Quaternion.Euler(0, p.yaw, 0); p.h.Animate(0, true, dt); return; }
            if (p.tepT > 0 && (p.tepT -= dt) <= 0) { if (p.tep == 8 && p.suclu) NHPolis.Suc(p.pos, 5, "Telefonla ihbar geldi"); p.tep = 0; } bool don = p.tepT > 0 && p.tep > 0, run = !don && (p.tepT > 0 || scare > 0 && (p.pos - scareP).sqrMagnitude < 900); float v = don ? 0 : run ? 5.2f : p.idle ? 0 : p.speed;
            if (!don && (!p.idle || run))
            {
                if (!p.plaza && (Time.frameCount + p.v * 7 & 7) == 0) p.sik = Mathf.MoveTowards(p.sik, NHChunkData.InBld(p.pos.x + Mathf.Sin(p.yaw * Mathf.Deg2Rad) * 1.2f, p.pos.z + Mathf.Cos(p.yaw * Mathf.Deg2Rad) * 1.2f, .45f) ? 1.6f : 0, dt * 14);
                if (p.plaza) p.ang += p.dir * v * dt / p.rad;
                else if (p.corner > 0) p.corner = Mathf.Max(0, p.corner - v * dt / Mathf.Max(.5f, Vector2.Distance(p.from, Side(p, p.t, out _))));
                else { p.t += v * dt; if (p.t > End(p.e, p.dir)) Corner(p, Side(p, p.t, out Vector2 cd), cd); }
            }
            Vector2 w = PedPos(p, out Vector2 d);
            if (player != null && player.Vehicle != null && player.Vehicle.Speed > 7f) { Vector3 q = p.pos - player.Vehicle.transform.position; Transform vt = player.Vehicle.transform; if (Mathf.Abs(q.y) < 2 && Mathf.Abs(Vector3.Dot(q, vt.right)) < 1.15f && Mathf.Abs(Vector3.Dot(q, vt.forward)) < 2.6f) { Down(p, player.Vehicle.vel * .55f + Vector3.up * 2.2f); NHAudio.Play(NHAudio.Sfx.Door, .8f, .7f); return; } }
            Vector2 away = new Vector2(p.pos.x - f.x, p.pos.z - f.z); float dist = away.magnitude; bool car = player != null && player.Vehicle != null; float R = car ? 4.5f : 1f; if (dist < R && dist > .01f) p.push += away / dist * ((R - dist) * dt * (car ? 9f : 4f)); p.push = Vector2.ClampMagnitude(Vector2.Lerp(p.push, Vector2.zero, dt * .7f), 3.5f); w += p.push;
            float y = NHWorld.HeightAt(w.x, w.y) + (p.plaza ? .2f : NHWorld.PadY); p.pos = new Vector3(w.x, y, w.y); if (don) { Vector3 g = scareP - p.pos; p.yaw = Mathf.MoveTowardsAngle(p.yaw, Mathf.Atan2(g.x, g.z) * Mathf.Rad2Deg + (p.tep == 7 ? 180 : 0), 420 * dt); } else if (!p.idle || run) p.yaw = Mathf.MoveTowardsAngle(p.yaw, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 260f * dt);
            p.h.transform.position = p.pos; p.h.transform.rotation = Quaternion.Euler(0, p.yaw, 0); if (dist < 90f) { if (don) p.h.Pose(p.tep, clock + p.v); else p.h.Animate(v, true, dt); } if (!car && dist < .75f && !don && !run && NHInput.Move.sqrMagnitude > .3f && Time.time > sozT) Soz(NHKim.Carp(p.v));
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
    }
}

