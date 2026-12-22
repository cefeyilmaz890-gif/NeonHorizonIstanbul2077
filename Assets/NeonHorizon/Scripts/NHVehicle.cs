using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Sürülebilir araba / motosiklet / sürat teknesi. Arcade fizik: kayma, yokuş, duvar çarpışması.</summary>
    public class NHVehicle : MonoBehaviour
    {
        public enum Kind { Car, Bike, Boat }
        public static readonly List<NHVehicle> All = new List<NHVehicle>();
        public Kind kind; public int type; public NHCarSpec Spec; public NHCol basePaint; public bool Driven; public Vector3 vel; public float Speed => vel.magnitude; public float Slip { get; private set; } public float Impact;
        private readonly List<Transform> wheels = new List<Transform>(); private Transform body; private Light head; private float steer, vy, lean, spin, yaw; private Vector3 up = Vector3.up, safe; private Vector3 half; private float unstick;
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
        public void Park(Vector3 p, float y) { vel = Vector3.zero; yaw = y; transform.position = p; transform.rotation = Quaternion.Euler(0, y, 0); steer = lean = 0; body.localRotation = Quaternion.identity; safe = p; }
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
            if (dt <= 0) return; if (kind == Kind.Boat) { DriveBoat(input, boost, dt); return; }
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
            if (Driven || !NHWorld.Ready) return; if (kind == Kind.Boat || vel.sqrMagnitude > .05f || transform.position.y > NHWorld.SurfaceY(transform.position.x, transform.position.z) + .3f) Drive(Vector2.zero, true, false, Time.deltaTime);
        }
    }
}
