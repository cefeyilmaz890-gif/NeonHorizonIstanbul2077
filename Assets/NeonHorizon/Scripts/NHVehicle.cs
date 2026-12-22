using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Sürülebilir araba / motosiklet / sürat teknesi. Araba: dört noktadan süspansiyon, kayma açılı lastik modeli, ağırlık aktarımı, arkadan itiş. Motor ve tekne: arcade.</summary>
    public class NHVehicle : MonoBehaviour
    {
        public enum Kind { Car, Bike, Boat }
        public static readonly List<NHVehicle> All = new List<NHVehicle>();
        public Kind kind; public int type; public NHCarSpec Spec; public NHCol basePaint; public bool Driven; public Vector3 vel; public float Speed => vel.magnitude; public float Slip { get; private set; } public float Impact;
        private readonly List<Transform> wheels = new List<Transform>(); private Transform body; private Light head; private float steer, vy, lean, spin, yaw; private Vector3 up = Vector3.up, safe; private Vector3 half; private float unstick;
        /// <summary>Yalnızca test aracı kullanır: x direksiyon, y gaz, z el freni.</summary>
        public static Vector3? Auto;
        private const int Mask = ~(1 << 2);

        public static NHVehicle Create(Kind k, int type, NHCol paint, Vector3 p, float yaw, Transform parent)
        {
            GameObject g = new GameObject(k.ToString()) { layer = 2 }; g.transform.SetParent(parent, false); NHVehicle v = g.AddComponent<NHVehicle>(); v.kind = k; v.type = type; v.basePaint = paint; v.yaw = yaw; g.transform.position = p; g.transform.rotation = Quaternion.Euler(0, yaw, 0); v.safe = p;
            v.body = (k == Kind.Car ? NHModels.MakeCar(type, paint, false, false, g.transform) : k == Kind.Bike ? NHModels.MakeBike(paint, false, g.transform) : NHModels.MakeBoat(0, g.transform)).transform; v.body.gameObject.layer = 2;
            if (k == Kind.Car) for (int i = 0; i < 4; i++) { Transform w = NHModels.MakeWheel(type, g.transform).transform; w.localPosition = NHModels.WheelPos(type, i); w.gameObject.layer = 2; v.wheels.Add(w); }
            v.half = k == Kind.Car ? new Vector3(.9f, .35f, type == NHModels.Dolmus ? 2.5f : 2.1f) : k == Kind.Bike ? new Vector3(.3f, .35f, .95f) : new Vector3(1.2f, .5f, 3.5f); BoxCollider bc = g.AddComponent<BoxCollider>(); bc.size = new Vector3(v.half.x * 2, 1.3f, v.half.z * 2); bc.center = new Vector3(0, .75f, 0);
            GameObject l = new GameObject("Farlar"); l.transform.SetParent(g.transform, false); l.transform.localPosition = new Vector3(0, .9f, v.half.z + .1f); l.transform.localRotation = Quaternion.Euler(6, 0, 0); v.head = l.AddComponent<Light>(); v.head.type = LightType.Spot; v.head.range = 75; v.head.spotAngle = 68; v.head.innerSpotAngle = 30; v.head.color = new Color(.86f, .93f, 1f); v.head.intensity = 420; v.head.enabled = false; return v;
        }
        public static NHVehicle CreateSpec(NHCarSpec s, Vector3 p, float yaw, Transform parent) { NHVehicle v = Create(Kind.Car, s.type, NHCarSpec.Paints[s.paint], p, yaw, parent); v.SetSpec(s); return v; }
        /// <summary>Modifiyeyi uygular. keep false: garajda önizleme.</summary>
        public void SetSpec(NHCarSpec s, bool keep = true)
        {
            if (kind != Kind.Car || s == null) return; if (keep) Spec = s; if (own.Count > 0) foreach (Mesh m in own) Destroy(m); own.Clear(); if (body != null) Destroy(body.gameObject); foreach (Transform w in wheels) if (w != null) Destroy(w.gameObject); wheels.Clear(); GameObject G(string n, NHMeshBuilder b) { GameObject g = b.ToObject(n, transform); g.layer = 2; own.Add(g.GetComponent<MeshFilter>().sharedMesh); return g; }
            NHMeshBuilder q = new NHMeshBuilder(); NHModels.Car(q, type, NHCol.Black, false, false, s); body = G("Govde", q).transform; for (int i = 0; i < 4; i++) { NHMeshBuilder r = new NHMeshBuilder(); NHModels.Rim(r, Matrix4x4.identity, Vector3.zero, NHModels.WheelR[type], s, i % 2 == 0); Transform w = G("Jant", r).transform; w.localPosition = NHModels.WheelPos(type, i); wheels.Add(w); } bodyY = -.035f * s.ride; body.localPosition = new Vector3(0, bodyY, 0); perf = s;
        }
        private readonly List<Mesh> own = new List<Mesh>(); private float bodyY; private NHCarSpec perf; private void OnDestroy() { foreach (Mesh m in own) if (m != null) Destroy(m); }
        public void Blast(Vector3 v) { vel += new Vector3(v.x, 0, v.z); vy = v.y; transform.position += Vector3.up * .5f; }
        public void Park(Vector3 p, float y) { vel = Vector3.zero; yawV = pitch = roll = pitchV = rollV = ax = ay = 0; yaw = y; transform.position = p; transform.rotation = Quaternion.Euler(0, y, 0); steer = lean = 0; body.localRotation = Quaternion.identity; safe = p; }
        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);
        public void Lights(bool on) { if (head != null) head.enabled = on; }

        private bool Ground(Vector3 p, out float y, out Vector3 n)
        {
            if (Physics.Raycast(p + Vector3.up * 1.6f, Vector3.down, out RaycastHit h, 60f, Mask, QueryTriggerInteraction.Ignore)) { y = h.point.y; n = h.normal; return true; }
            y = NHWorld.SurfaceY(p.x, p.z); n = Vector3.up; return false;
        }

        public void Drive(Vector2 input, bool hand, bool boost, float dt)
        {
            if (Auto.HasValue && Driven) { input = new Vector2(Auto.Value.x, Auto.Value.y); hand = Auto.Value.z > .5f; }
            if (dt <= 0) return; if (kind == Kind.Boat) { DriveBoat(input, boost, dt); return; } if (kind == Kind.Car) { DriveCar(input, hand, boost, dt); return; }
            bool bike = kind == Kind.Bike; float top = (bike ? 58f : type == NHModels.Sport ? 62f : type == NHModels.Dolmus ? 34f : 46f) * (boost ? 1.15f : 1f), acc = (bike ? 15f : type == NHModels.Sport ? 13.5f : 9f) * (boost ? 1.35f : 1f);
            float grip = 7.5f, brk = 26f; if (perf != null) { top *= 1 + .07f * perf.engine + .035f * perf.turbo + (boost ? .06f * perf.nitro : 0); acc *= 1 + .16f * perf.engine + .13f * perf.turbo + (boost ? .28f * perf.nitro : 0); grip += perf.tires * 2.2f; brk += perf.brakes * 7f; }
            Vector3 f = Quaternion.Euler(0, yaw, 0) * Vector3.forward, r = new Vector3(f.z, 0, -f.x); float vf = Vector3.Dot(vel, f), vr = Vector3.Dot(vel, r); Vector3 p = transform.position; Ground(p, out float gy, out Vector3 gn); bool air = p.y > gy + .35f;
            steer = Mathf.MoveTowards(steer, input.x, dt * (Mathf.Abs(input.x) > .1f ? 3.2f : 5f));
            if (!air)
            {
                if (Mathf.Abs(input.y) > .05f) { bool brake = vf * input.y < -.5f; vf += input.y * dt * (brake ? brk : input.y > 0 ? acc * Mathf.Clamp01(1.05f - Mathf.Max(0, vf) / top) : vf > -9f ? 7f : 0); } else vf = Mathf.MoveTowards(vf, 0, dt * (1.6f + Mathf.Abs(vf) * .04f));
                if (hand) vf = Mathf.MoveTowards(vf, 0, dt * 9f); vf -= f.x * -gn.x * 6f * dt + f.z * -gn.z * 6f * dt; vr = Mathf.Lerp(vr, 0, 1f - Mathf.Exp(-(hand ? 1.5f : grip) * dt));
                float turn = steer * Mathf.Clamp(vf / 6f, -1f, 1f) * Mathf.Lerp(105f, 34f, Mathf.Clamp01(Mathf.Abs(vf) / 42f)) * (hand ? 1.5f : 1f); yaw += turn * dt;
            }
            Slip = air ? 0 : Mathf.Abs(vr) + (hand ? Mathf.Abs(vf) * .25f : 0); vel = f * vf + r * vr; Vector3 move = vel * dt; Quaternion q = Quaternion.Euler(0, yaw, 0); float dist = move.magnitude;
            if (dist > 1e-4f)
            {
                if (Physics.BoxCast(p + Vector3.up * .95f, half * .96f, move / dist, out RaycastHit h, q, dist + .06f, Mask, QueryTriggerInteraction.Ignore) && h.normal.y < .55f)
                {
                    Vector3 n = h.normal; n.y = 0; n.Normalize(); float into = Vector3.Dot(vel, n); if (into < 0) { Impact = Mathf.Max(Impact, -into); vel -= n * (into * 1.25f); vel *= Mathf.Abs(into) > 6f ? .55f : .9f; } move = move / dist * Mathf.Max(0, h.distance - .06f);
                }
            }
            p += move; p.x = Mathf.Clamp(p.x, -4960, 4960); p.z = Mathf.Clamp(p.z, -4960, 4960); Ground(p, out gy, out gn);
            if (p.y > gy + .12f) { vy -= 20f * dt; p.y += vy * dt; if (p.y < gy) { p.y = gy; vy = 0; } } else { vy = Mathf.Clamp((gy - p.y) / dt, 0, 9f) * .35f; p.y = Mathf.Lerp(p.y, gy, 1f - Mathf.Exp(-22f * dt)); up = Vector3.Slerp(up, gn, 1f - Mathf.Exp(-9f * dt)); }
            if (p.y < -.9f && NHWorld.IsWater(p.x, p.z)) { p = safe + Vector3.up * .6f; vel = Vector3.zero; vy = 0; NHHud.Toast("Araç denizden çıkarıldı"); }
            else if ((unstick += dt) > .5f && !air && NHWorld.Sample(NHWorld.Coast, p.x, p.z) > 25f) { unstick = 0; safe = p; }
            transform.position = p; lean = Mathf.Lerp(lean, bike ? -steer * Mathf.Clamp01(Mathf.Abs(vf) / 16f) * 34f : steer * Mathf.Clamp01(Mathf.Abs(vf) / 25f) * 2.6f, 1f - Mathf.Exp(-7f * dt)); transform.rotation = Quaternion.FromToRotation(Vector3.up, up) * q; body.localRotation = Quaternion.Euler(bike ? 0 : -input.y * 1.2f, 0, lean);
            spin += vf * dt / .34f * Mathf.Rad2Deg; for (int i = 0; i < wheels.Count; i++) wheels[i].localRotation = Quaternion.Euler(0, i < 2 ? steer * 27f : 0, 0) * Quaternion.Euler(spin, 0, 0);
        }

        // ------------------------------------------------------------ ARABA
        private float yawV, pitch, roll, pitchV, rollV, ax, ay; private ParticleSystem smoke; private readonly float[] gw = new float[4];
        public float Grip = 1.12f; public int Gear { get; private set; } = 1; public float DriftAngle { get; private set; }
        /// <summary>Vites hız sınırları (m/sn). Ses de aynı tabloyu kullanır.</summary>
        private static readonly float[] Gears = { 9, 17, 27, 39, 56, 90 };

        private void DriveCar(Vector2 input, bool hand, bool boost, float dt)
        {
            dt = Mathf.Min(dt, .1f); bool sport = type == NHModels.Sport, bus = type == NHModels.Dolmus; float top = (sport ? 66f : bus ? 36f : 49f) * (boost ? 1.12f : 1f), pow = (sport ? 9.6f : bus ? 4.2f : 6.2f) * (boost ? 1.4f : 1f), mu = Grip * (sport ? 1.12f : bus ? .86f : 1f), brk = sport ? 11.5f : 10f, cg = bus ? .85f : sport ? .42f : .55f;
            if (perf != null) { top *= 1 + .07f * perf.engine + .035f * perf.turbo + (boost ? .06f * perf.nitro : 0); pow *= 1 + .16f * perf.engine + .13f * perf.turbo + (boost ? .28f * perf.nitro : 0); mu *= 1 + perf.tires * .07f; brk += perf.brakes * 1.2f; }
            mu *= 1f - .24f * Shader.GetGlobalFloat("_NH_Wet"); brk = Mathf.Min(brk, mu * 9.81f);
            Vector3 p = transform.position; float L = Mathf.Abs(NHModels.WheelPos(type, 0).z), W = L * 2; Quaternion q = Quaternion.Euler(0, yaw, 0); float avg = 0; Vector3 nn = Vector3.zero; int touch = 0;
            for (int i = 0; i < 4; i++) { Vector3 w = p + q * Vector3.Scale(NHModels.WheelPos(type, i), new Vector3(1, 0, 1)); Ground(w, out gw[i], out Vector3 n); if (Mathf.Abs(gw[i] - p.y) > 1.1f && gw[i] > p.y) gw[i] = p.y; nn += n; avg += gw[i] * .25f; if (p.y < gw[i] + .16f) touch++; }
            nn.Normalize(); bool air = touch == 0; float hold = touch * .25f;
            Vector3 f = q * Vector3.forward, r = q * Vector3.right; float v0 = Vector3.Dot(vel, f), av = Mathf.Abs(v0);
            // Direksiyon: hızla azalan açı + kayarken kendiliğinden ters direksiyon desteği
            steer = Mathf.MoveTowards(steer, input.x, dt * (Mathf.Abs(input.x) > .1f ? Mathf.Lerp(4.2f, 2.4f, av / 45f) : 5.5f)); DriftAngle = av > 3f ? Mathf.Atan2(Vector3.Dot(vel, r), av) : 0;
            float max = Mathf.Lerp(.60f, .115f, Mathf.Clamp01(av / 42f)), delta = Mathf.Clamp(steer * max + (v0 > 0 ? DriftAngle * .55f : 0), -.68f, .68f), spinSlip = 0, latR = 0;
            for (Gear = 1; Gear < 6 && av > Gears[Gear - 1];) Gear++;
            float pull = Mathf.Lerp(1.22f, .62f, (Gear - 1) / 5f), thr = 0, br = 0; if (Mathf.Abs(input.y) > .05f) { if (v0 * input.y < -.6f) br = Mathf.Abs(input.y); else thr = input.y; }
            int N = Mathf.Clamp(Mathf.CeilToInt(dt / .006f), 1, 16); float h = dt / N; float axs = 0, ays = 0;
            for (int s = 0; s < N && !air; s++)
            {
                f = new Vector3(Mathf.Sin(yaw * Mathf.Deg2Rad), 0, Mathf.Cos(yaw * Mathf.Deg2Rad)); r = new Vector3(f.z, 0, -f.x); float vf = Vector3.Dot(vel, f), vr = Vector3.Dot(vel, r), a = Mathf.Abs(vf), sg = vf >= 0 ? 1 : -1;
                float zf = Mathf.Clamp(4.9f - ax * cg / W, 1.2f, 8.6f), zr = 9.81f - zf, capF = mu * zf * hold, capR = mu * zr * hold;
                float want = thr > 0 ? thr * pow * pull * Mathf.Clamp01(1.03f - vf * vf / (top * top)) : vf > -9f ? thr * 4.5f : 0, xr = want, xf = 0; if (type == NHModels.Suv) { xf = want * .4f; xr = want * .6f; }
                if (br > 0) { xf -= sg * brk * br * .62f; xr -= sg * brk * br * .38f; } float roll0 = .12f + a * .012f + a * a * .00052f; if (thr == 0) roll0 += .9f; if (a > .05f) xf -= sg * Mathf.Min(roll0, a / h);
                float locked = 0; if (hand) { xr = -sg * Mathf.Min(capR * .72f, a / h); locked = Mathf.Clamp01(a / 4f); }
                spinSlip = Mathf.Max(spinSlip, Mathf.Clamp01((Mathf.Abs(xr) - capR * .92f) / 3f)); xf = Mathf.Clamp(xf, -capF * .97f, capF * .97f); xr = Mathf.Clamp(xr, -capR * .97f, capR * .97f);
                float w = yawV * Mathf.Deg2Rad, lf = vr + w * L, lr = vr - w * L, den = Mathf.Max(a, 2.2f), af = Mathf.Atan2(lf, den) - delta * sg * Mathf.Clamp01(a / .6f), ar = Mathf.Atan2(lr, den); latR = Mathf.Max(latR, Mathf.Abs(lr));
                float Tire(float al, float cap, float x) => -Mathf.Sin(1.42f * Mathf.Atan(10.5f * al)) * cap * Mathf.Sqrt(Mathf.Max(.06f, 1f - x * x / (cap * cap + .01f)));
                float yf = Tire(af, capF, xf), yr = Tire(ar, capR, xr) * Mathf.Lerp(1f, .52f, locked); float cd = Mathf.Cos(delta), sd = Mathf.Sin(delta), X = xf * cd - yf * sd + xr, Y = yf * cd + xf * sd + yr;
                vel += (f * X + r * Y) * h; vel += new Vector3(nn.x, 0, nn.z) * (9.81f * .7f * nn.y * h * hold); w += (yf * cd * L - yr * L) / (L * L * 1.22f) * h; w -= w * (a < 4f ? 2.4f : .55f) * h;
                // Park hızında lastik modeli yerine geometrik dönüş
                float slow = Mathf.Clamp01(1f - a / 3.2f); if (slow > 0) { w = Mathf.Lerp(w, vf * Mathf.Tan(delta) / W, slow * Mathf.Min(1, 14f * h)); vel -= r * (Vector3.Dot(vel, r) * slow * Mathf.Min(1, 12f * h)); }
                yawV = Mathf.Clamp(w * Mathf.Rad2Deg, -170, 170); yaw += yawV * h; axs += X / N; ays += Y / N;
            }
            if (air) yaw += yawV * dt; else if (thr == 0 && new Vector2(vel.x, vel.z).magnitude < .35f) { vel = Vector3.zero; yawV = 0; }
            ax = Mathf.Lerp(ax, axs, 1f - Mathf.Exp(-11f * dt)); ay = Mathf.Lerp(ay, ays, 1f - Mathf.Exp(-11f * dt)); vel.y = 0; float sp = vel.magnitude; Slip = air ? 0 : Mathf.Max(0, latR - .5f) + spinSlip * 5f + (hand ? sp * .25f : 0);
            Vector3 move = vel * dt; float dist = move.magnitude; q = Quaternion.Euler(0, yaw, 0);
            if (dist > 1e-4f && Physics.BoxCast(p + Vector3.up * .95f, half * .96f, move / dist, out RaycastHit hit, q, dist + .06f, Mask, QueryTriggerInteraction.Ignore) && hit.normal.y < .55f)
            {
                Vector3 n = hit.normal; n.y = 0; n.Normalize(); float into = Vector3.Dot(vel, n);
                if (into < 0) { Impact = Mathf.Max(Impact, -into); Vector3 J = n * (-into * 1.22f), rel = hit.point - p; vel += J; Vector3 tg = vel - n * Vector3.Dot(vel, n); vel -= tg * Mathf.Min(.45f, -into * .03f); yawV = Mathf.Clamp(yawV + (rel.z * J.x - rel.x * J.z) * 9f, -150, 150); pitchV += Vector3.Dot(J, f) * -5f; rollV += Vector3.Dot(J, r) * 5f; } move = move / dist * Mathf.Max(0, hit.distance - .06f);
            }
            p += move; p.x = Mathf.Clamp(p.x, -4960, 4960); p.z = Mathf.Clamp(p.z, -4960, 4960);
            // Gövde yüksekliği: yay + amortisör; havadayken serbest düşüş
            for (int s = 0; s < N; s++) { if (p.y < avg + .16f) vy += ((avg - p.y) * 210f - vy * 21f) * h; else vy -= 12f * h; p.y += vy * h; if (p.y < avg - .14f) { p.y = avg - .14f; if (vy < -3f) { pitchV += vy * 4f; Impact = Mathf.Max(Impact, -vy * .5f); } vy = Mathf.Max(vy, 0); } }
            if (!air) { Vector3 a0 = new Vector3(0, gw[0] + gw[1] - gw[2] - gw[3], W * 2), a1 = new Vector3(Mathf.Abs(NHModels.WheelPos(type, 0).x) * 4, gw[1] + gw[3] - gw[0] - gw[2], 0); Vector3 u = q * Vector3.Cross(a0, a1).normalized; if (u.y > .5f) up = Vector3.Slerp(up, u, 1f - Mathf.Exp(-13f * dt)); }
            if (p.y < -.9f && NHWorld.IsWater(p.x, p.z)) { p = safe + Vector3.up * .6f; vel = Vector3.zero; vy = yawV = 0; NHHud.Toast("Araç denizden çıkarıldı"); }
            else if ((unstick += dt) > .5f && !air && NHWorld.Sample(NHWorld.Coast, p.x, p.z) > 25f) { unstick = 0; safe = p; }
            float soft = perf != null ? 1f - .18f * perf.ride : 1f, tp = -ax * (bus ? .42f : sport ? .22f : .34f) * soft, tr = ay * (bus ? .62f : sport ? .26f : .44f) * soft;
            for (int s = 0; s < N; s++) { pitchV += ((tp - pitch) * 95f - pitchV * 10f) * h; pitch += pitchV * h; rollV += ((tr - roll) * 95f - rollV * 10f) * h; roll += rollV * h; } pitch = Mathf.Clamp(pitch, -7, 7); roll = Mathf.Clamp(roll, -8, 8);
            transform.position = p; Quaternion face = Quaternion.FromToRotation(Vector3.up, up) * q; transform.rotation = face; body.localRotation = Quaternion.Euler(pitch, 0, roll); body.localPosition = new Vector3(0, bodyY, 0);
            float vNow = Vector3.Dot(vel, f); spin += vNow * dt / NHModels.WheelR[type] * Mathf.Rad2Deg; Quaternion inv = Quaternion.Inverse(face);
            for (int i = 0; i < wheels.Count; i++) { Vector3 b = NHModels.WheelPos(type, i), wp = p + face * new Vector3(b.x, 0, b.z); float off = air ? -.09f : Mathf.Clamp(gw[i] - wp.y, -.10f, .11f); wheels[i].localPosition = b + Vector3.up * Mathf.Lerp(wheels[i].localPosition.y - b.y, off, 1f - Mathf.Exp(-30f * dt)); wheels[i].localRotation = Quaternion.Euler(0, i < 2 ? delta * Mathf.Rad2Deg : 0, 0) * Quaternion.Euler(hand && i > 1 ? spin * .02f : spin + (i > 1 ? spinSlip * Time.time * 2000f : 0), 0, 0); }
            Smoke(Slip > 3.2f && sp > 2f ? Mathf.Clamp01((Slip - 3f) / 6f) : 0);
        }

        /// <summary>Kayan arka tekerlerden çıkan lastik dumanı.</summary>
        private void Smoke(float k)
        {
            if (smoke == null)
            {
                if (k <= 0) return; GameObject g = new GameObject("Duman") { layer = 2 }; g.transform.SetParent(transform, false); g.transform.localPosition = new Vector3(0, .12f, -NHModels.WheelPos(type, 0).z); smoke = g.AddComponent<ParticleSystem>(); smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ParticleSystem.MainModule m = smoke.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.startLifetime = new ParticleSystem.MinMaxCurve(.7f, 1.5f); m.startSpeed = .5f; m.startSize = new ParticleSystem.MinMaxCurve(.5f, .9f); m.startColor = new Color(.15f, .155f, .17f, 1); m.maxParticles = 160; m.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f);
                ParticleSystem.ShapeModule sh = smoke.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(1.7f, .1f, .3f); ParticleSystem.VelocityOverLifetimeModule vl = smoke.velocityOverLifetime; vl.enabled = true; vl.space = ParticleSystemSimulationSpace.World; vl.x = vl.z = new ParticleSystem.MinMaxCurve(0); vl.y = new ParticleSystem.MinMaxCurve(.9f);
                ParticleSystem.SizeOverLifetimeModule sz = smoke.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .5f, 1, 3f)); ParticleSystem.ColorOverLifetimeModule cl = smoke.colorOverLifetime; cl.enabled = true; Gradient gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.black, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) }); cl.color = gr;
                g.GetComponent<ParticleSystemRenderer>().sharedMaterial = NHMaterials.Smoke; smoke.Play();
            }
            ParticleSystem.EmissionModule e = smoke.emission; e.rateOverTime = k * 85f;
        }

        private void DriveBoat(Vector2 input, bool boost, float dt)
        {
            Vector3 f = Quaternion.Euler(0, yaw, 0) * Vector3.forward, r = new Vector3(f.z, 0, -f.x); float vf = Vector3.Dot(vel, f), vr = Vector3.Dot(vel, r); steer = Mathf.MoveTowards(steer, input.x, dt * 2f);
            vf += input.y * (input.y > 0 ? (boost ? 11f : 7.5f) : 5f) * dt; vf -= vf * (boost ? .28f : .33f) * dt; vr = Mathf.Lerp(vr, 0, 1f - Mathf.Exp(-1.6f * dt)); yaw += steer * Mathf.Clamp(vf / 7f, -1f, 1f) * 46f * dt; vel = f * vf + r * vr; Vector3 p = transform.position, m = vel * dt; float d = m.magnitude;
            if (d > 1e-4f && Physics.BoxCast(p + Vector3.up * .9f, half * .9f, m / d, out RaycastHit h, Quaternion.Euler(0, yaw, 0), d + .1f, Mask, QueryTriggerInteraction.Ignore)) { Impact = Mathf.Max(Impact, vel.magnitude); m = Vector3.zero; vel = Vector3.Reflect(vel, new Vector3(h.normal.x, 0, h.normal.z).normalized) * .3f; }
            Vector3 n = p + m + (m.sqrMagnitude > 0 ? m.normalized * 3f : Vector3.zero); if (NHWorld.HeightAt(n.x, n.z) > -1f || Mathf.Abs(n.x) > 4960 || Mathf.Abs(n.z) > 4960) { m = Vector3.zero; vel *= -.25f; }
            p += m; p.y = NHTraffic.Wave(p.x, p.z, Time.time); transform.position = p; transform.rotation = Quaternion.Euler(0, yaw, 0); lean = Mathf.Lerp(lean, -steer * Mathf.Clamp01(Mathf.Abs(vf) / 14f) * 16f, dt * 4f); body.localRotation = Quaternion.Euler(-Mathf.Clamp(vf * .42f, 0, 8f) + Mathf.Sin(Time.time * 1.7f) * 1.2f, 0, lean);
        }

        private void Update()
        {
            if (Driven || !NHWorld.Ready) return; if (kind == Kind.Boat || vel.sqrMagnitude > .05f || transform.position.y > NHWorld.SurfaceY(transform.position.x, transform.position.z) + .3f && !Physics.Raycast(transform.position + Vector3.up * .4f, Vector3.down, .7f, Mask, QueryTriggerInteraction.Ignore)) Drive(Vector2.zero, true, false, Time.deltaTime);
        }
    }
}
