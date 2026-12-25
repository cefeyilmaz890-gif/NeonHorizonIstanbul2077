using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Sürülebilir araba / motosiklet / sürat teknesi. Araba: dört noktadan süspansiyon, kayma açılı lastik modeli. Motor: yatışla dönen tek izli model. Tekne: yüzdürme, kızak, dalga ve sürüklenme.</summary>
    public class NHVehicle : MonoBehaviour
    {
        public enum Kind { Car, Bike, Boat }
        public static readonly List<NHVehicle> All = new List<NHVehicle>();
        private float otur; public Kind kind; public int type; public NHCarSpec Spec; public NHCol basePaint; public bool Driven, polis; public Vector3 vel; public float Speed => vel.magnitude; public float Slip { get; private set; } public float Impact;
        private readonly List<Transform> wheels = new List<Transform>(); private Transform body; private Light head; private float steer, vy, lean, spin, yaw; private Vector3 up = Vector3.up, safe; private Vector3 half; private float unstick;
        /// <summary>Yalnızca test aracı kullanır: x direksiyon, y gaz, z el freni (2: turbo).</summary>
        public static Vector3? Auto;
        // Play'e basınca statikler sıfırlanmıyor (domain reload kapalı); testten kalan değer oyuncunun direksiyonunu kilitlemesin.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void ResetAuto() => Auto = null;
        private const int Mask = ~(1 << 2);

        public static NHVehicle Create(Kind k, int type, NHCol paint, Vector3 p, float yaw, Transform parent)
        {
            GameObject g = new GameObject(k.ToString()) { layer = 2 }; g.transform.SetParent(parent, false); NHVehicle v = g.AddComponent<NHVehicle>(); v.kind = k; v.type = type; v.basePaint = paint; v.yaw = yaw; g.transform.position = p; g.transform.rotation = Quaternion.Euler(0, yaw, 0); v.safe = p;
            v.body = (k == Kind.Car ? NHModels.MakeCar(type, paint, false, false, g.transform) : k == Kind.Bike ? NHModels.MakeBikePart(0, paint, g.transform) : NHModels.MakeBoat(type, g.transform)).transform; v.body.gameObject.layer = 2;
            if (k == Kind.Car) for (int i = 0; i < 4; i++) { Transform w = NHModels.MakeWheel(type, g.transform).transform; w.localPosition = NHModels.WheelPos(type, i); if (type >= NHModels.Hiper && i % 2 == 1) w.localScale = new Vector3(-1, 1, 1); w.gameObject.layer = 2; v.wheels.Add(w); }
            if (k == Kind.Bike) { v.fork = NHModels.MakeBikePart(1, paint, g.transform).transform; v.fork.gameObject.layer = 2; for (int i = 0; i < 2; i++) { Transform w = NHModels.MakeBikePart(2 + i, NHCol.Black, g.transform).transform; w.localPosition = new Vector3(0, .33f, i == 0 ? WF : WR); w.gameObject.layer = 2; v.wheels.Add(w); } }
            v.half = k == Kind.Car ? new Vector3(NHModels.Yari(type).x, .35f, NHModels.Yari(type).y) : k == Kind.Bike ? new Vector3(.3f, .35f, .95f) : HullHalf[type]; BoxCollider bc = g.AddComponent<BoxCollider>(); float by = k == Kind.Car && NHModels.Agir(type) && type != NHModels.Dolmus ? 2.2f : 1.3f; bc.size = new Vector3(v.half.x * 2, by, v.half.z * 2); bc.center = new Vector3(0, by * .5f + .1f, 0);
            GameObject l = new GameObject("Farlar"); l.transform.SetParent(g.transform, false); l.transform.localPosition = new Vector3(0, .9f, v.half.z + .1f); l.transform.localRotation = Quaternion.Euler(6, 0, 0); v.head = l.AddComponent<Light>(); v.head.type = LightType.Spot; v.head.range = 75; v.head.spotAngle = 68; v.head.innerSpotAngle = 30; v.head.color = new Color(.86f, .93f, 1f); v.head.intensity = 420; v.head.enabled = false; return v;
        }
        public static NHVehicle CreateSpec(NHCarSpec s, Vector3 p, float yaw, Transform parent) { NHVehicle v = Create(Kind.Car, s.type, NHCarSpec.Paints[s.paint], p, yaw, parent); v.SetSpec(s); return v; }
        /// <summary>Modifiyeyi uygular. keep false: garajda önizleme.</summary>
        public void SetSpec(NHCarSpec s, bool keep = true)
        {
            if (kind != Kind.Car || s == null) return; if (keep) Spec = s; if (own.Count > 0) foreach (Mesh m in own) Destroy(m); own.Clear(); ham.Clear(); Hasar = 0; if (buhar != null) Destroy(buhar.gameObject); if (body != null) Destroy(body.gameObject); foreach (Transform w in wheels) if (w != null) Destroy(w.gameObject); wheels.Clear(); GameObject G(string n, NHMeshBuilder b) { GameObject g = b.ToObject(n, transform); g.layer = 2; own.Add(g.GetComponent<MeshFilter>().sharedMesh); return g; }
            NHMeshBuilder q = new NHMeshBuilder(); NHModels.Car(q, type, NHCol.Black, false, false, s); body = G("Govde", q).transform; for (int i = 0; i < 4; i++) { NHMeshBuilder r = new NHMeshBuilder(); if (type >= NHModels.Hiper && s.rim == 0 && NHBlend.Has("Teker_A" + type)) { NHBlend.Stamp(r, "Teker_A" + type, NHCol.Black); } else NHModels.Rim(r, Matrix4x4.identity, Vector3.zero, NHModels.WheelR[type], s, i % 2 == 0); Transform w = G("Jant", r).transform; w.localPosition = NHModels.WheelPos(type, i); if (type >= NHModels.Hiper && s.rim == 0 && i % 2 == 1) w.localScale = new Vector3(-1, 1, 1); wheels.Add(w); } bodyY = -.035f * s.ride; body.localPosition = new Vector3(0, bodyY, 0); perf = s;
        }
        private readonly List<Mesh> own = new List<Mesh>(); private float bodyY; private NHCarSpec perf; private void OnDestroy() { foreach (Mesh m in own) if (m != null) Destroy(m); }
        public void Blast(Vector3 v) { vel += new Vector3(v.x, 0, v.z); vy = v.y; transform.position += Vector3.up * .5f; }
        public void Park(Vector3 p, float y) { vel = off = Vector3.zero; leanV = wheelie = wheelieV = slope = steerVis = rpm = vy = 0; yawV = pitch = roll = pitchV = rollV = ax = ay = 0; yaw = y; transform.position = p; transform.rotation = Quaternion.Euler(0, y, 0); steer = lean = 0; body.localRotation = Quaternion.identity; safe = p; }
        // ------------------------------------------------------------ HASAR
        /// <summary>0 sağlam, 100 külüstür. Motor 50'den sonra güç kaybeder, 45'ten sonra duman çıkar; garajda onarılır.</summary>
        public float Hasar { get; private set; } private readonly Dictionary<MeshFilter, Vector3[]> ham = new Dictionary<MeshFilter, Vector3[]>(); private ParticleSystem buhar; private float sonEzik;
        /// <summary>Kaportayı ilk hâline döndürür, dumanı keser.</summary>
        public void Onar()
        {
            Hasar = 0; if (buhar != null) Destroy(buhar.gameObject); buhar = null; foreach (KeyValuePair<MeshFilter, Vector3[]> k in ham) { if (k.Key == null || k.Key.sharedMesh == null || k.Key.sharedMesh.vertexCount != k.Value.Length) continue; Mesh m = k.Key.sharedMesh; m.vertices = k.Value; m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); }
        }
        /// <summary>Kaportayı temas noktasından içeri göçertir. dv: arabanın yediği hız değişimi (dünya).</summary>
        public void Ezil(Vector3 temas, Vector3 dv)
        {
            float g = dv.magnitude; if (kind != Kind.Car || body == null || g < 2.5f) return; Hasar = Mathf.Min(100, Hasar + (g - 2) * (Driven && !polis ? 1.5f * NHGelisim.Kaporta : 2.4f)); if (Driven && this == NHPlayer.Surdugu && g > 13) NHLootFight.DamagePlayer((g - 13) * 2.2f, temas); if (Time.time - sonEzik < .12f) return; sonEzik = Time.time;
            Vector3 c = transform.InverseTransformPoint(temas), d = transform.InverseTransformDirection(dv) / g; c.y = 0; d.y = 0; if (d.sqrMagnitude < .01f) return; float k = Mathf.Min(half.x / Mathf.Max(.01f, Mathf.Abs(d.x)), (half.z + .15f) / Mathf.Max(.01f, Mathf.Abs(d.z))); Vector3 yuz = -d * k; if (Mathf.Abs(yuz.x) > half.x * .95f) yuz.z = Mathf.Clamp(c.z, -half.z, half.z); else yuz.x = Mathf.Clamp(c.x, -half.x, half.x); yuz.y = .62f;
            float R = Mathf.Min(1.3f, .45f + g * .055f), derin = Mathf.Min(.42f, (g - 2) * .024f);
            foreach (MeshFilter f in body.GetComponentsInChildren<MeshFilter>())
            {
                Mesh m = f.sharedMesh; if (m == null) continue; if (!ham.TryGetValue(f, out Vector3[] o)) { if (!m.isReadable) continue; if (!own.Contains(m)) { m = Instantiate(m); own.Add(m); f.sharedMesh = m; } ham[f] = o = m.vertices; }
                Vector3[] v = m.vertices; bool deg = false; for (int i = 0; i < v.Length; i++) { Vector3 u = v[i] - yuz; u.y *= .75f; float q = u.magnitude / R; if (q >= 1) continue; Vector3 a = o[i]; float s = Mathf.Sin(a.x * 17.3f + a.y * 23.1f) * Mathf.Sin(a.z * 19.7f + a.y * 11.9f), w = (1 - q * q) * derin * (.8f + .45f * s); Vector3 n = v[i] + d * w + Vector3.up * (s * w * .35f), e = n - a; if (e.sqrMagnitude > .2f) n = a + e.normalized * .447f; v[i] = n; deg = true; }
                if (deg) { m.vertices = v; m.RecalculateNormals(); m.RecalculateBounds(); }   // teğetler ezikte neredeyse değişmez, yeniden hesabı 5-9 ms takılma yapıyordu
            }
        }
        private void MotorDumani(float dt) { if (buhar == null) { buhar = Fx("Motor_Dumani", new Vector3(.8f, .1f, .5f), new Vector2(.9f, 1.8f), new Vector2(.35f, .7f), 3.2f, Color.grey, 1.5f, 0, 90, false); buhar.transform.localPosition = new Vector3(0, .95f, half.z - .6f); } ParticleSystem.MainModule m = buhar.main; m.startColor = Color.Lerp(new Color(.5f, .5f, .52f), new Color(.10f, .10f, .11f), (Hasar - 55) / 40) * (1f - .7f * NHAtmosphere.Night); ParticleSystem.EmissionModule e = buhar.emission; e.rateOverTime = Mathf.Lerp(6, 34, (Hasar - 45) / 55); }
        /// <summary>Başka arabadan gelen darbe: hız değişimi ve temas noktasına göre savrulma.</summary>
        public void Darbe(Vector3 dv, Vector3 temas) { dv.y = 0; Vector3 rel = temas - transform.position; vel += dv; Impact = Mathf.Max(Impact, dv.magnitude); Ezil(temas, dv); yawV = Mathf.Clamp(yawV + (rel.z * dv.x - rel.x * dv.z) * 7f, -150, 150); pitchV -= Vector3.Dot(dv, transform.forward) * 5f; rollV += Vector3.Dot(dv, transform.right) * 5f; }
        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);
        public void Lights(bool on) { if (head != null) head.enabled = on; }

        private bool Ground(Vector3 p, out float y, out Vector3 n)
        {
            if (Physics.Raycast(p + Vector3.up * 1.6f, Vector3.down, out RaycastHit h, 60f, Mask, QueryTriggerInteraction.Ignore)) { y = h.point.y; n = h.normal; return true; }
            y = NHWorld.SurfaceY(p.x, p.z); n = Vector3.up; return false;
        }

        public void Drive(Vector2 input, bool hand, bool boost, float dt, bool surucu = false)   // surucu: NHSurucu sürüyor, test direksiyonu (Auto) karışmaz
        {
            if (Auto.HasValue && Driven && !surucu) { input = new Vector2(Auto.Value.x, Auto.Value.y); hand = Auto.Value.z > .5f && Auto.Value.z < 1.5f; boost |= Auto.Value.z > 1.5f; }
            if (dt <= 0) return; if (kind == Kind.Boat) { DriveBoat(input, boost, dt); return; } if (kind == Kind.Car) { DriveCar(input, hand, boost, dt); return; }
            DriveBike(input, hand, boost, dt);
        }

        // ------------------------------------------------------------ ARABA
        private float yawV, pitch, roll, pitchV, rollV, ax, ay; private ParticleSystem smoke; private readonly float[] gw = new float[4];
        public float Grip = 1.12f; public int Gear { get; private set; } = 1; public float DriftAngle { get; private set; }
        /// <summary>Vites hız sınırları (m/sn). Ses de aynı tabloyu kullanır.</summary>
        private static readonly float[] Gears = { 9, 17, 27, 39, 56, 90 };

        private void DriveCar(Vector2 input, bool hand, bool boost, float dt)
        {
            dt = Mathf.Min(dt, .1f); bool sport = NHModels.Hizli(type), bus = NHModels.Agir(type), dev = (type == NHModels.Otobus || type == NHModels.Kamyon); float top = (type == NHModels.Hiper ? 104f : sport ? 84f : dev ? 30f : type == NHModels.Ambulans ? 56f : bus ? 41f : type == NHModels.Getz ? 79f : 70f) * (boost ? 1.12f : 1f), pow = (type == NHModels.Hiper ? 12f : sport ? 9.6f : dev ? 2.9f : type == NHModels.Ambulans ? 5.4f : bus ? 4.2f : type == NHModels.Getz ? 5.15f : 6.2f) * (boost ? 1.4f : 1f), mu = Grip * 1.24f * (sport ? 1.12f : bus ? .86f : 1f), brk = sport ? 11.5f : 10f, cg = bus ? .85f : sport ? .42f : .55f;
            if (perf != null) { top *= 1 + .07f * perf.engine + .035f * perf.turbo + (boost ? .06f * perf.nitro : 0); pow *= 1 + .16f * perf.engine + .13f * perf.turbo + (boost ? .28f * perf.nitro : 0); mu *= 1 + perf.tires * .07f; brk += perf.brakes * 1.2f; }
            if (Hasar > 50) { float a = Mathf.InverseLerp(50, 100, Hasar); pow *= 1 - .6f * a; top *= 1 - .55f * a; }
            mu *= 1f - .14f * Shader.GetGlobalFloat("_NH_Wet"); brk = Mathf.Min(brk, mu * 9.81f);
            Vector3 p = transform.position; float L = NHModels.WheelZ[type], W = L * 2; Quaternion q = Quaternion.Euler(0, yaw, 0); float avg = 0; Vector3 nn = Vector3.zero; int touch = 0;
            for (int i = 0; i < 4; i++) { Vector3 w = p + q * Vector3.Scale(NHModels.WheelPos(type, i), new Vector3(1, 0, 1)); Ground(w, out gw[i], out Vector3 n); if (Mathf.Abs(gw[i] - p.y) > 1.1f && gw[i] > p.y) gw[i] = p.y; nn += n; avg += gw[i] * .25f; if (p.y < gw[i] + .16f) touch++; }
            nn.Normalize(); bool air = touch == 0; float hold = touch * .25f;
            Vector3 f = q * Vector3.forward, r = q * Vector3.right; float v0 = Vector3.Dot(vel, f), av = Mathf.Abs(v0);
            // Direksiyon: hızla azalan açı + kayarken kendiliğinden ters direksiyon desteği
            steer = Mathf.MoveTowards(steer, input.x, dt * (Mathf.Abs(input.x) > .1f ? Mathf.Lerp(4.2f, 2.4f, av / 45f) : 5.5f)); DriftAngle = av > 3f ? Mathf.Atan2(Vector3.Dot(vel, r), av) : 0;
            float max = Mathf.Lerp(.60f, .115f, Mathf.Clamp01(av / 42f)), delta = Mathf.Clamp(steer * max + (v0 > 0 ? DriftAngle * .55f : 0), -.68f, .68f), spinSlip = 0, latR = 0;
            for (Gear = 1; Gear < 6 && av > Gears[Gear - 1];) Gear++;
            float pull = Mathf.Lerp(1.22f, .62f, (Gear - 1) / 5f), thr = 0, br = 0; if (type == NHModels.Getz) pull *= av < 12 ? Mathf.Lerp(.62f, 1.32f, Mathf.InverseLerp(2.5f, 7f, av)) : Mathf.Lerp(1.32f, 1f, Mathf.InverseLerp(12f, 26f, av));   // dizel turbo: önce boşluk, sonra tekme
            if (Mathf.Abs(input.y) > .05f) { if (v0 * input.y < -.6f) br = Mathf.Abs(input.y); else thr = input.y; }
            int N = Mathf.Clamp(Mathf.CeilToInt(dt / .006f), 1, 16); float h = dt / N; float axs = 0, ays = 0;
            for (int s = 0; s < N && !air; s++)
            {
                f = new Vector3(Mathf.Sin(yaw * Mathf.Deg2Rad), 0, Mathf.Cos(yaw * Mathf.Deg2Rad)); r = new Vector3(f.z, 0, -f.x); float vf = Vector3.Dot(vel, f), vr = Vector3.Dot(vel, r), a = Mathf.Abs(vf), sg = vf >= 0 ? 1 : -1;
                float zf = Mathf.Clamp(4.9f - ax * cg / W, 1.2f, 8.6f), zr = 9.81f - zf, capF = mu * zf * hold, capR = mu * zr * hold;
                float want = thr > 0 ? thr * pow * pull * Mathf.Clamp01(1.03f - vf * vf / (top * top)) : vf > -9f ? thr * 4.5f : 0, xr = want, xf = 0; if (type == NHModels.Suv) { xf = want * .4f; xr = want * .6f; }
                if (br > 0) { xf -= sg * brk * br * .62f; xr -= sg * brk * br * .38f; } float roll0 = .12f + a * .012f + a * a * .00052f; if (thr == 0) roll0 += .9f; if (a > .05f) xf -= sg * Mathf.Min(roll0, a / h);
                if (!hand) xr = Mathf.Clamp(xr, -capR * .80f, capR * .80f);   // çekiş kontrolü: gaz arka lastiğin yanal tutuşunu bitirmez
                float locked = 0; if (hand) { xr = -sg * Mathf.Min(capR * .72f, a / h); locked = Mathf.Clamp01(a / 4f); }
                spinSlip = Mathf.Max(spinSlip, Mathf.Clamp01((Mathf.Abs(xr) - capR * .92f) / 3f)); xf = Mathf.Clamp(xf, -capF * .97f, capF * .97f); xr = Mathf.Clamp(xr, -capR * .97f, capR * .97f);
                float w = yawV * Mathf.Deg2Rad, lf = vr + w * L, lr = vr - w * L, den = Mathf.Max(a, 2.2f), af = Mathf.Atan2(lf, den) - delta * sg * Mathf.Clamp01(a / .6f), ar = Mathf.Atan2(lr, den); latR = Mathf.Max(latR, Mathf.Abs(lr));
                float Tire(float al, float cap, float x) => -Mathf.Sin(1.42f * Mathf.Atan(10.5f * al)) * cap * Mathf.Sqrt(Mathf.Max(.06f, 1f - x * x / (cap * cap + .01f)));
                float yf = Tire(af, capF, xf), yr = Tire(ar, capR, xr) * Mathf.Lerp(1.08f, .52f, locked); float cd = Mathf.Cos(delta), sd = Mathf.Sin(delta), X = xf * cd - yf * sd + xr, Y = yf * cd + xf * sd + yr;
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
                if (into < -2.5f) Ezil(hit.point, n * -into); if (into < 0) { Impact = Mathf.Max(Impact, -into); Vector3 J = n * (-into * 1.22f), rel = hit.point - p; vel += J; Vector3 tg = vel - n * Vector3.Dot(vel, n); vel -= tg * Mathf.Min(.45f, -into * .03f); yawV = Mathf.Clamp(yawV + (rel.z * J.x - rel.x * J.z) * 9f, -150, 150); pitchV += Vector3.Dot(J, f) * -5f; rollV += Vector3.Dot(J, r) * 5f; } move = move / dist * Mathf.Max(0, hit.distance - .06f);
            }
            p += move; p.x = Mathf.Clamp(p.x, -4960, 4960); p.z = Mathf.Clamp(p.z, -4960, 4960);
            // Gövde yüksekliği: yay + amortisör; havadayken serbest düşüş
            if (Hasar > 45) MotorDumani(dt);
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
            if (smoke == null) { if (k <= 0) return; bool bike = kind == Kind.Bike; smoke = Fx("Duman", new Vector3(bike ? .2f : 1.7f, .1f, .3f), new Vector2(.7f, 1.5f), new Vector2(.5f, .9f), 3f, new Color(.42f, .43f, .46f, 1), .9f, 0, 160, false); smoke.transform.localPosition = new Vector3(0, .12f, bike ? WR : -NHModels.WheelPos(type, 0).z); }
            ParticleSystem.MainModule sm = smoke.main; sm.startColor = new Color(.42f, .43f, .46f) * (1f - .75f * NHAtmosphere.Night);
            ParticleSystem.EmissionModule e = smoke.emission; e.rateOverTime = k * 85f;
        }

        // ------------------------------------------------------------ MOTOSİKLET
        private Transform fork; private Vector3 off; private float leanV, wheelie, wheelieV, slope; private readonly float[] gb = new float[2];
        private const float WF = .74f, WR = -.70f, BL = WF - WR; private static readonly Vector3 Head = new Vector3(0, 1f, .53f), Rake = new Vector3(0, .953f, -.304f);
        /// <summary>Sürücüsü düşen motor yan yatar; binilince kalkar.</summary>
        [System.NonSerialized] public bool Devrik; /// <summary>50 km/h üstünde duvara dik çarpınca hız (m/sn); sürücü düşer.</summary>
        [System.NonSerialized] public float Firlat; public float LeanAngle => lean * Mathf.Rad2Deg; public float WheelieAngle => wheelie * Mathf.Rad2Deg;
        /// <summary>Tek izli model: sürücü yatış açısını ister, viraj yatıştan doğar. Lastik sınırı fren ve gazla paylaşılır; gaz ön tekeri kaldırır, arka fren kaydırır.</summary>
        private void DriveBike(Vector2 input, bool hand, bool boost, float dt)
        {
            const float G = 9.81f, CH = .68f, CB = .60f; dt = Mathf.Min(dt, .1f); float wet = Shader.GetGlobalFloat("_NH_Wet"), top = boost ? 92f : 82f, pow = boost ? 14.5f : 9.6f, cap = Grip * G * (1f - .15f * wet);
            Vector3 p = transform.position - off, f = Quaternion.Euler(0, yaw, 0) * Vector3.forward, r = new Vector3(f.z, 0, -f.x), nn = Vector3.zero; int touch = 0;
            for (int i = 0; i < 2; i++) { Ground(p + f * (i == 0 ? WF : WR), out gb[i], out Vector3 n); if (gb[i] > p.y + 1f) gb[i] = p.y; nn += n; if (p.y < gb[i] + .16f) touch++; }
            nn.Normalize(); float avg = (gb[0] + gb[1]) * .5f; bool air = touch == 0; float v0 = Vector3.Dot(vel, f), av = Mathf.Abs(v0), axs = 0, latR = 0; DriftAngle = av > 3f ? Mathf.Atan2(Vector3.Dot(vel, r), av) : 0;
            steer = Mathf.MoveTowards(steer, input.x, dt * (Mathf.Abs(input.x) < .1f ? 10f : Mathf.Lerp(9f, 4.2f, av / 50f) * (input.x * steer < 0 ? 2.4f : 1f))); for (Gear = 1; Gear < 6 && av > Gears[Gear - 1];) Gear++;
            float pull = Mathf.Lerp(1.2f, .6f, (Gear - 1) / 5f), thr = 0, br = 0; if (Mathf.Abs(input.y) > .05f) { if (v0 * input.y < -.6f) br = Mathf.Abs(input.y); else thr = input.y; }
            int N = Mathf.Clamp(Mathf.CeilToInt(dt / .006f), 1, 16); float h = dt / N;
            for (int s = 0; s < N; s++)
            {
                if (air) { yaw += yawV * .4f * h; continue; }
                f = new Vector3(Mathf.Sin(yaw * Mathf.Deg2Rad), 0, Mathf.Cos(yaw * Mathf.Deg2Rad)); r = new Vector3(f.z, 0, -f.x); float vf = Vector3.Dot(vel, f), vr = Vector3.Dot(vel, r), a = Mathf.Abs(vf), sg = vf >= 0 ? 1 : -1;
                // Boyuna: çekiş, tek teker sınırı (g·b/h), ön ve arka fren
                float lift = G * CB / CH, X = thr > 0 ? thr * pow * pull * Mathf.Clamp01(1.03f - vf * vf / (top * top)) : vf > -2.2f ? thr * 2.5f : 0; if (thr > 0) X = Mathf.Min(X, boost ? cap : Mathf.Min(cap, lift * .97f)) * Mathf.Clamp01(1f - wheelie / 1.7f);
                if (br > 0) X -= sg * Mathf.Min(9.6f * br, cap * .93f); float drag = .15f + a * .014f + a * a * .0005f + (thr == 0 ? .8f : 0); if (a > .03f) X -= sg * Mathf.Min(drag, a / h); if (hand && a > .05f) X -= sg * Mathf.Min(cap * .42f, a / h);
                X = Mathf.Clamp(X, -cap * .96f, cap * .96f); if (X * sg > 0) X *= 1f - .25f * Mathf.Abs(steer); float K = Mathf.Lerp(1.75f, 1.3f, (a - 14f) / 40f), side = K * cap * Mathf.Sqrt(Mathf.Max(.55f, 1f - X * X / (cap * cap))) * (wheelie > .05f ? .6f : 1f);
                // Yatış: istenen dönüş hızı -> gereken açı; K şehirde daha çevik döndürür (aynı yatışla daha dar viraj)
                float want = steer * Mathf.Min(a * .95f / BL, side * .96f / Mathf.Max(a, .5f)), goal = Mathf.Atan(want * a / (G * K)), om = Mathf.Lerp(13f, 8.2f, a / 48f); leanV += ((goal - lean) * om * om - leanV * 2f * om) * h; lean += leanV * h;
                float w = a < 2.5f ? Mathf.Lerp(want, G * K * Mathf.Tan(lean) / 2.5f, a / 2.5f) : G * K * Mathf.Tan(lean) / a; w *= sg; w += DriftAngle * 2.4f; if (hand) w += steer * 1.5f * Mathf.Clamp01(a / 7f) * Mathf.Clamp01(1f - Mathf.Abs(DriftAngle) / .75f);
                yawV = Mathf.Lerp(yawV, w * Mathf.Rad2Deg, Mathf.Min(1, 13f * h)); yaw += yawV * h; float Y = Mathf.Clamp(-vr * 15f, -side, side) * (hand ? .5f : 1f); latR = Mathf.Max(latR, Mathf.Abs(vr));
                vel += (f * X + r * Y) * h; vel += new Vector3(nn.x, 0, nn.z) * (G * .7f * nn.y * h); axs += X / N;
                wheelieV += (X - lift * Mathf.Cos(wheelie)) * 2.4f * h; wheelieV -= wheelieV * 2.2f * h; wheelie += wheelieV * h; if (wheelie <= 0) { if (wheelieV < -1.2f) pitchV += -wheelieV * 14f; wheelie = wheelieV = 0; } else if (wheelie > .9f) { wheelie = .9f; wheelieV = Mathf.Min(0, wheelieV); }
            }
            if (!air && thr == 0 && new Vector2(vel.x, vel.z).magnitude < .3f) { vel = Vector3.zero; yawV = 0; } if (!Driven && Devrik) { leanV = 0; lean = Mathf.MoveTowards(lean, .95f, h * 2.6f); vel *= Mathf.Clamp01(1 - 1.6f * h); } else if (!Driven && vel == Vector3.zero) { lean = leanV = 0; } if (Driven) Devrik = false;
            ax = Mathf.Lerp(ax, axs, 1f - Mathf.Exp(-12f * dt)); vel.y = 0; float sp = vel.magnitude; Slip = air ? 0 : Mathf.Max(0, latR - 1.1f) * 1.6f + (hand ? sp * .3f : 0); Quaternion q = Quaternion.Euler(0, yaw, 0); f = q * Vector3.forward; r = q * Vector3.right;
            Vector3 move = vel * dt; float dist = move.magnitude;
            if (dist > 1e-4f && Physics.BoxCast(p + Vector3.up * .95f, half * .96f, move / dist, out RaycastHit hit, q, dist + .06f, Mask, QueryTriggerInteraction.Ignore) && hit.normal.y < .55f)
            {
                Vector3 n = hit.normal; n.y = 0; n.Normalize(); float into = Vector3.Dot(vel, n); if (into < 0) { Impact = Mathf.Max(Impact, -into); if (Driven && into < -3) NHHis.Titre(Mathf.Clamp01(-into * .06f), Mathf.Clamp01(-into * .04f), .25f); if (Driven && into < -14f) Firlat = -into; vel -= n * (into * 1.15f); vel *= Mathf.Clamp01(1f + into * .035f); leanV += Vector3.Dot(n, r) * Mathf.Min(-into, 12f) * .28f; pitchV += Mathf.Max(0, -Vector3.Dot(n, f)) * -into * 7f; } move = move / dist * Mathf.Max(0, hit.distance - .06f);
            }
            p += move; p.x = Mathf.Clamp(p.x, -4960, 4960); p.z = Mathf.Clamp(p.z, -4960, 4960); lean = Mathf.Clamp(lean, -.95f, .95f);
            for (int s = 0; s < N; s++) { if (p.y < avg + .16f) vy += ((avg - p.y) * 190f - vy * 19f) * h; else vy -= 12f * h; p.y += vy * h; if (p.y < avg - .14f) { p.y = avg - .14f; if (vy < -3f) { pitchV -= vy * 6f; Impact = Mathf.Max(Impact, -vy * .5f); } vy = Mathf.Max(vy, 0); } }
            slope = air ? Mathf.MoveTowards(slope, slope - input.y * 20f, 26f * dt) : Mathf.LerpAngle(slope, Mathf.Atan2(gb[0] - gb[1], BL) * Mathf.Rad2Deg, 1f - Mathf.Exp(-14f * dt)); slope = Mathf.Clamp(slope, -50, 50);
            if (p.y < -.9f && NHWorld.IsWater(p.x, p.z)) { p = safe + Vector3.up * .6f; vel = Vector3.zero; vy = yawV = lean = leanV = wheelie = wheelieV = 0; NHHud.Toast("Araç denizden çıkarıldı"); }
            else if ((unstick += dt) > .5f && !air && NHWorld.Sample(NHWorld.Coast, p.x, p.z) > 25f) { unstick = 0; safe = p; }
            float tp = Mathf.Clamp(-ax * .5f, -3.5f, 6f); for (int s = 0; s < N; s++) { pitchV += ((tp - pitch) * 120f - pitchV * 12f) * h; pitch += pitchV * h; } pitch = Mathf.Clamp(pitch, -7, 9);
            Quaternion face = q * Quaternion.Euler(-slope, 0, 0); Vector3 back = new Vector3(0, 0, WR); off = wheelie > .001f ? face * (back - Quaternion.Euler(-wheelie * Mathf.Rad2Deg, 0, 0) * back) : Vector3.zero;
            transform.position = p + off; transform.rotation = face * Quaternion.Euler(-wheelie * Mathf.Rad2Deg, 0, -lean * Mathf.Rad2Deg * (Devrik ? 1.42f : 1)); body.localRotation = Quaternion.Euler(pitch * .55f, 0, 0);
            float vNow = Vector3.Dot(vel, f), turn = Mathf.Clamp(Mathf.Atan(yawV * Mathf.Deg2Rad * BL / Mathf.Max(av, 1.5f)) * Mathf.Rad2Deg * (vNow < 0 ? -1 : 1) - DriftAngle * Mathf.Rad2Deg * (hand ? -.8f : 0), -32, 32); if (av < 1f) turn = steer * 28f; steerVis = Mathf.Lerp(steerVis, turn, 1f - Mathf.Exp(-12f * dt)); spin += vNow * dt / .33f * Mathf.Rad2Deg;
            Quaternion bar = body.localRotation * Quaternion.AngleAxis(steerVis, Rake); Vector3 hd = body.localRotation * Head; fork.localRotation = bar; fork.localPosition = hd - bar * Head;
            wheels[0].localRotation = bar * Quaternion.Euler(spin, 0, 0); wheels[0].localPosition = hd + bar * (new Vector3(0, .33f, WF) - Head); wheels[1].localRotation = Quaternion.Euler(hand && av > 1f ? 0 : spin, 0, 0); Smoke(Slip > 3.2f && sp > 2f ? Mathf.Clamp01((Slip - 3f) / 6f) : 0);
        }
        private float steerVis;

        // ------------------------------------------------------------ TEKNE: 0 sürat teknesi, 1 motor yat, 2 yelkenli (motorla)
        private static readonly Vector3[] HullHalf = { new Vector3(1.25f, .5f, 3.6f), new Vector3(2.6f, .5f, 9.3f), new Vector3(1.6f, .5f, 5.4f) }; private static readonly float[] BMax = { 25f, 13.5f, 5f }, BPow = { 5.2f, 1.35f, .75f }, BYaw = { 40f, 11f, 17f }, BLat = { 7.5f, 1.6f, .9f }, BTau = { 2.6f, .75f, .95f }, BK1 = { 1f, .5f, 1.2f }, BK2 = { .35f, .5f, .8f }, BFloat = { 34f, 11f, 17f }, BDraft = { .5f, .9f, .8f };
        private float rpm, seaT = -1; private ParticleSystem wake, spray; public Vector3 HullSize => HullHalf[type]; public float Trim => -pitch;
        /// <summary>Deniz yüzeyi: uzun ölü dalga + yağmurda büyüyen kısa çırpıntı.</summary>
        private static float Sea(float x, float z, float t, float chop) => NHTraffic.Wave(x, z, t) + (Mathf.Sin(x * .52f + z * .27f + t * 1.9f) * .075f + Mathf.Sin(z * .71f - x * .33f - t * 2.3f) * .055f) * chop;
        /// <summary>Oyuncunun gövdeye uzaklığı (tekne dışındakilerde merkeze uzaklık).</summary>
        public float Reach(Vector3 p) { if (kind != Kind.Boat) return Vector3.Distance(transform.position, p); return HullDistance(transform.position, yaw, type, p); }
        public static float HullDistance(Vector3 at, float yaw, int type, Vector3 p) { Vector3 l = Quaternion.Euler(0, -yaw, 0) * (p - at), k = HullHalf[type]; return new Vector2(Mathf.Max(0, Mathf.Abs(l.x) - k.x), Mathf.Max(0, Mathf.Abs(l.z) - k.z)).magnitude + Mathf.Max(0, Mathf.Abs(l.y) - 4f) + 2f; }

        private void DriveBoat(Vector2 input, bool boost, float dt)
        {
            const float G = 9.81f; dt = Mathf.Min(dt, .1f); int k = type; bool fast = k == 0; float top = BMax[k] * (boost ? 1.15f : 1f), A = BPow[k] * (boost ? 1.3f : 1f), chop = (.75f + .9f * Shader.GetGlobalFloat("_NH_Wet")) * (fast ? 1f : k == 1 ? .4f : .7f), kv = (.65f * A - .05f * top) / (top * top); if (seaT < 0) seaT = Time.time;
            steer = Mathf.MoveTowards(steer, input.x, dt * (fast ? 2.6f : 1.1f)); Vector3 p = transform.position, h3 = HullHalf[k]; Quaternion q = Quaternion.Euler(0, yaw, 0); int N = Mathf.Clamp(Mathf.CeilToInt(dt / .008f), 1, 13); float h = dt / N, slam = 0, vNow = 0, plane = 0, w = yawV * Mathf.Deg2Rad;
            Vector3 start = p; Vector3 lead = vel * dt; float[] s0 = surf, s1 = surfB; for (int i = 0; i < 4; i++) { Vector3 o = q * (i < 2 ? new Vector3(0, 0, h3.z * (i == 0 ? .8f : -.8f)) : new Vector3(h3.x * (i == 2 ? .9f : -.9f), 0, 0)); s0[i] = Sea(p.x + o.x, p.z + o.z, seaT, chop); s1[i] = Sea(p.x + o.x + lead.x, p.z + o.z + lead.z, seaT + dt, chop); } seaT += dt; Vector3 travel = Vector3.zero;
            for (int s = 0; s < N; s++)
            {
                Vector3 f = new Vector3(Mathf.Sin(yaw * Mathf.Deg2Rad), 0, Mathf.Cos(yaw * Mathf.Deg2Rad)), r = new Vector3(f.z, 0, -f.x); float vf = Vector3.Dot(vel, f), vr = Vector3.Dot(vel, r), a = Mathf.Abs(vf), sg = vf >= 0 ? 1 : -1, u = (s + 1f) / N, bow = Mathf.Lerp(s0[0], s1[0], u), stern = Mathf.Lerp(s0[1], s1[1], u), rt = Mathf.Lerp(s0[2], s1[2], u), lt = Mathf.Lerp(s0[3], s1[3], u), sea = (bow + stern + rt + lt) * .25f, seaV = ((s1[0] + s1[1] + s1[2] + s1[3]) - (s0[0] + s0[1] + s0[2] + s0[3])) * .25f / dt;
                plane = fast ? Mathf.SmoothStep(0, 1, (vf - 6f) / 6f) : 0; float ride = sea + plane * .1f - (fast ? .12f : 0), sub = ride - p.y; bool wetHull = sub > -.28f; rpm = Mathf.MoveTowards(rpm, input.y > 0 ? input.y : input.y * .55f, h * (fast ? 1.9f : .55f));
                // Pervane itişi, kalkış direnci (tekne kendi dalgasına tırmanır), hıza göre sürtünme
                float X = wetHull ? rpm * A * (1f - .35f * Mathf.Clamp01(vf / top)) : 0, hump = fast ? .26f * A * Mathf.Exp(-(vf - 6f) * (vf - 6f) / 4.8f) : 0; if (wetHull) X -= sg * Mathf.Min(kv * a * a + .05f * a + hump + (Mathf.Abs(rpm) < .1f ? a * (fast ? .16f : .035f) : 0), a / h);
                float Y = wetHull ? -(BK1[k] * vr + BK2[k] * vr * Mathf.Abs(vr)) : 0, turn = steer * sg * Mathf.Min(BYaw[k] * Mathf.Deg2Rad, BLat[k] / Mathf.Max(a, 1f)) * Mathf.Clamp01(a / (fast ? 5f : 3f) + Mathf.Abs(rpm) * .35f); if (a < .5f && rpm < -.05f) turn = -Mathf.Abs(turn) * Mathf.Sign(steer);
                if (wetHull) w += (turn - w) * BTau[k] * h; yaw += w * Mathf.Rad2Deg * h; vel += (f * X + r * Y) * h; vNow = vf; travel += vel * h; ax = Mathf.Lerp(ax, X, Mathf.Min(1, 5f * h));
                // Yüzdürme: su altında yay, sudan çıkınca serbest düşüş
                float acc = wetHull ? Mathf.Clamp(G + BFloat[k] * sub - (vy - seaV) * (fast ? 5.5f : 4f), 0, 46f) : 0; if (inAir && wetHull && vy < -1.3f) { slam = Mathf.Max(slam, -vy); pitchV += vy * 5f; } inAir = !wetHull; vy += (acc - G) * h; p.y += vy * h;
                float trim = fast ? 8f * Mathf.Exp(-(vf - 7f) * (vf - 7f) / 10f) * Mathf.Clamp01(rpm) + 2.8f * plane : k == 1 ? 2.6f * Mathf.Clamp01(vf / 13f) : .6f * Mathf.Clamp01(vf / 5f), tp = -(Mathf.Atan2(bow - stern, h3.z * 1.6f) * Mathf.Rad2Deg + trim + ax * (fast ? .5f : .7f)), lat = vf * w, tr = Mathf.Clamp(lat * (fast ? -2.3f : k == 1 ? 1.7f : 5f), -20f, 20f) + Mathf.Atan2(rt - lt, h3.x * 1.8f) * Mathf.Rad2Deg * (fast ? .8f : .6f), K = fast ? 42f : k == 1 ? 3.2f : 6f, D = fast ? 8f : k == 1 ? 2.4f : 2.2f;
                if (wetHull) { pitchV += ((tp - pitch) * K - pitchV * D) * h; rollV += ((tr - roll) * K - rollV * D) * h; } else pitchV += 9f * h; pitch = Mathf.Clamp(pitch + pitchV * h, -20, 14); roll = Mathf.Clamp(roll + rollV * h, -28, 28);
            }
            yawV = w * Mathf.Rad2Deg; vel.y = 0; float d = travel.magnitude, sp = vel.magnitude; q = Quaternion.Euler(0, yaw, 0); Vector3 m = travel;
            if (d > 1e-4f && Physics.BoxCast(start + Vector3.up * .9f, h3 * .92f, m / d, out RaycastHit c, q, d + .1f, Mask, QueryTriggerInteraction.Ignore)) { Vector3 n = new Vector3(c.normal.x, 0, c.normal.z).normalized; float into = Vector3.Dot(vel, n); if (into < 0) { Impact = Mathf.Max(Impact, -into); Vector3 rel = c.point - start; vel -= n * (into * 1.3f); vel *= .8f; yawV = Mathf.Clamp(yawV + (rel.z * n.x - rel.x * n.z) * -into * 28f / (h3.z * h3.z), -60, 60); } m = m / d * Mathf.Max(0, c.distance - .1f); }
            // Sığlık: karaya doğru gidemez, derine dönebilir
            for (int i = 0; i < 4; i++) { Vector3 o = q * (i < 2 ? new Vector3(0, 0, h3.z * (i == 0 ? 1f : -1f)) : new Vector3(h3.x * (i == 2 ? 1f : -1f), 0, 0)); Vector3 b = start + o + m; float hn = NHWorld.HeightAt(b.x, b.z); if (hn > -(BDraft[k] + .15f) && hn > NHWorld.HeightAt(start.x + o.x, start.z + o.z) + 1e-4f || Mathf.Abs(b.x) > 4960 || Mathf.Abs(b.z) > 4960) { if (sp > 2f) Impact = Mathf.Max(Impact, sp * .6f); m = Vector3.zero; vel *= -.2f; yawV *= .3f; break; } }
            transform.position = new Vector3(start.x + m.x, p.y, start.z + m.z); transform.rotation = Quaternion.Euler(pitch, yaw, roll); Slip = 0;
            if (slam > 1.6f && Driven) NHAudio.Play(NHAudio.Sfx.Splash, Mathf.Clamp01(slam * .12f), 1.1f); if (Driven || wake != null) Foam(vNow, plane, slam, q);
        }
        private readonly float[] surf = new float[4], surfB = new float[4]; private bool inAir;
        /// <summary>Kıçta köpük izi, başta su serpintisi.</summary>
        private void Foam(float v, float plane, float slam, Quaternion q)
        {
            Vector3 k = HullHalf[type]; if (wake == null)
            {
                wake = Fx("Kopuk", new Vector3(k.x * 1.5f, .02f, .8f), new Vector2(2.2f, 4.5f), new Vector2(1.1f, 2.2f), 3.2f, new Color(.62f, .70f, .78f, 1), 0, 0, 420, true); spray = Fx("Serpinti", new Vector3(k.x * 2.1f, .1f, k.z * .5f), new Vector2(.45f, .9f), new Vector2(.25f, .7f), 2.2f, new Color(.55f, .62f, .68f, 1), 2.4f, 1.1f, 260, false);
            }
            Vector3 p = transform.position; wake.transform.SetPositionAndRotation(new Vector3(p.x, .05f, p.z) - q * Vector3.forward * k.z * .95f, q); spray.transform.SetPositionAndRotation(new Vector3(p.x, p.y + .15f, p.z) + q * Vector3.forward * k.z * (type == 0 ? .1f : .6f), q);
            float lum = 1f - .75f * NHAtmosphere.Night; ParticleSystem.MainModule wm = wake.main; wm.startColor = new Color(.62f, .70f, .78f) * lum; wm = spray.main; wm.startColor = new Color(.55f, .62f, .68f) * lum;
            ParticleSystem.EmissionModule e = wake.emission; e.rateOverTime = Mathf.Clamp01((Mathf.Abs(v) - .8f) / 7f) * 85f; e = spray.emission; e.rateOverTime = Mathf.Clamp01((v - 5f) / 12f) * 110f; if (slam > 1.2f) spray.Emit((int)Mathf.Min(60, slam * 16));
        }
        private ParticleSystem Fx(string n, Vector3 box, Vector2 life, Vector2 size, float grow, Color c, float rise, float grav, int max, bool flat)
        {
            GameObject g = new GameObject(n) { layer = 2 }; g.transform.SetParent(transform, false); ParticleSystem ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); ParticleSystem.MainModule m = ps.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.startLifetime = new ParticleSystem.MinMaxCurve(life.x, life.y); m.startSpeed = flat ? .1f : .5f; m.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y); m.startColor = c; m.maxParticles = max; m.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f); m.gravityModifier = grav;
            ParticleSystem.ShapeModule sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = box; if (rise > 0) { ParticleSystem.VelocityOverLifetimeModule vl = ps.velocityOverLifetime; vl.enabled = true; vl.space = ParticleSystemSimulationSpace.World; vl.x = vl.z = new ParticleSystem.MinMaxCurve(0); vl.y = new ParticleSystem.MinMaxCurve(rise); }
            ParticleSystem.SizeOverLifetimeModule sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .5f, 1, grow)); ParticleSystem.ColorOverLifetimeModule cl = ps.colorOverLifetime; cl.enabled = true; Gradient gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.black, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) }); cl.color = gr;
            ParticleSystemRenderer pr = g.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = NHMaterials.Smoke; if (flat) pr.renderMode = ParticleSystemRenderMode.HorizontalBillboard; ps.Play(); return ps;
        }

        private void Update()
        {
            if (Driven || !NHWorld.Ready) return; if (kind == Kind.Car && otur < 1.2f) { otur += Time.deltaTime; Drive(Vector2.zero, true, false, Time.deltaTime); return; }   // yeni konan araba havada kalmasın, yere otursun
            if (kind == Kind.Boat || vel.sqrMagnitude > .05f || Devrik && lean < .93f || transform.position.y > NHWorld.SurfaceY(transform.position.x, transform.position.z) + .3f && !Physics.Raycast(transform.position + Vector3.up * .4f, Vector3.down, .7f, Mask, QueryTriggerInteraction.Ignore)) Drive(Vector2.zero, true, false, Time.deltaTime);
        }
    }
}
