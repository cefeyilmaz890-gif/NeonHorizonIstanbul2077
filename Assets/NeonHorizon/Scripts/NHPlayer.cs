using UnityEngine;

namespace NeonHorizon
{
    /// <summary>WASD yürüme/koşma/zıplama/yüzme, araçlara binme, 1. ve 3. şahıs kamera.</summary>
    public class NHPlayer : MonoBehaviour
    {
        /// <summary>Oyuncunun o an sürdüğü araç; yayaysa null.</summary>
        public static NHVehicle Surdugu { get; private set; } [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void SurduguSifir() => Surdugu = null;
        public Camera cam; public NHTraffic traffic; public NHVehicle Vehicle { get; private set; } public string Prompt { get; set; } = "";
        public Vector3 WorldPos => Vehicle != null ? Vehicle.transform.position : transform.position;
        public float SpeedKmh => (Vehicle != null ? Vehicle.Speed : planar.magnitude) * 3.6f; public float Yaw => yaw; public Transform Ride { get; private set; } public bool Dancing, Aiming, Sitting; public NHSocial social; public float AimFov; private float kick; public void Kick(float k) { pitch = Mathf.Clamp(pitch - k * .55f, -80, 78); yaw += Random.Range(-.25f, .25f) * k; kick = Mathf.Min(kick + k * .02f, .16f); atesT = Time.time + 1.6f; } private float atesT, nisT, onP = .13f; /// <summary>Uzun namlulu silah: dipçik omuza dayanır.</summary>
        public bool Uzun; public Transform Hand => body.armR; public NHLife life; public NHShop shop; public NHTransit transit; public bool Frozen; /// <summary>Bu karede oyuncu tuşları yok sayılır (sohbeti kapatan F feneri de açmasın).</summary>
        public int Hush = -1; private int hava; private float danceT, low, slide; private Vector3 slideDir; /// <summary>Eğik yürüyor (gizlilik).</summary>
        public bool Crouched { get; private set; } public bool Sliding => slide > 0; public bool Grounded { get; private set; } public bool Swimming { get; private set; }
        private CharacterController cc; private NHHumanoid body; private float yaw, pitch = 12f, vy, dist = 4.2f, curDist = 4.2f, idleLook; private Vector3 planar; private bool fps, lamp; private Light torch; private Vector3 lastSafe;

        public static NHPlayer Create(Vector3 p, float yaw, Camera cam, NHTraffic tr, Transform parent)
        {
            GameObject g = new GameObject("Oyuncu") { layer = 2 }; g.transform.SetParent(parent, false); g.transform.position = p; NHPlayer P = g.AddComponent<NHPlayer>(); P.cam = cam; P.traffic = tr; P.yaw = yaw; P.lastSafe = p;
            P.cc = g.AddComponent<CharacterController>(); P.cc.height = 1.78f; P.cc.radius = .3f; P.cc.center = new Vector3(0, .93f, 0); P.cc.stepOffset = .42f; P.cc.slopeLimit = 52f; P.cc.skinWidth = .03f; P.body = NHRig.Make("Ceyhun", g.transform); if (P.body == null) P.body = NHModels.MakeHuman(0, g.transform);
            GameObject l = new GameObject("Fener"); l.transform.SetParent(cam.transform, false); P.torch = l.AddComponent<Light>(); P.torch.type = LightType.Spot; P.torch.range = 38; P.torch.spotAngle = 58; P.torch.intensity = 130; P.torch.enabled = false; return P;
        }

        public void Teleport(Vector3 p)
        {
            Ride = null; if (Vehicle != null) Leave(p); body.gameObject.SetActive(true); cc.enabled = false; transform.position = p; cc.enabled = true; vy = 0; planar = Vector3.zero; lastSafe = p; traffic.Rewarm();
        }

        private void Update()
        {
            Surdugu = Vehicle; if (body is NHRig bg) bg.basGizli = fps && !NHCalma.Suruyor;
            if (Frozen || Hush == Time.frameCount || !NHWorld.Ready) return; float dt = Mathf.Min(Time.deltaTime, .05f); Vector2 look = NHInput.Look * NHSettings.Sens * (AimFov > 0 && Vehicle == null ? Mathf.Clamp(AimFov / 62f, .22f, 1f) : 1f); if (NHSettings.InvertY) look.y = -look.y; yaw += look.x; pitch = Mathf.Clamp(pitch - look.y, fps ? -80 : -25, 78); idleLook = look.sqrMagnitude > .0004f ? 1.6f : idleLook - dt;
            if (Ride != null) { Riding(dt); return; }
            if (NHInput.Down(NHKey.V)) fps = !fps; if (NHInput.Down(NHKey.F)) lamp = !lamp; dist = Mathf.Clamp(dist - NHInput.Scroll * .6f, 2.2f, 9f); if (Vehicle != null) Driving(dt); else { Walking(dt); Siyril(dt); } NHHis.NisanYardimi(this, dt); torch.enabled = lamp && Vehicle == null; Cam(dt);
        }

        public NHRig Rig => body as NHRig; private bool Dovuste => Rig != null && (Rig.Hareket == "Boks" || Rig.Hareket == "Tekme");
        private float yuzY, tirT, tirUst, tirIleri; private Vector3 tirYon;
        /// <summary>Önünde 0,9-3,2 m yüksekliğinde, üstü boş bir duvar ya da iskele varsa tırmanmaya başlar.</summary>
        private bool TirmanBasla()
        {
            Vector3 p = transform.position, f = Quaternion.Euler(0, yaw, 0) * Vector3.forward; if (!Physics.Raycast(p + Vector3.up * .85f, f, out RaycastHit d, 1.1f, ~(1 << 2), QueryTriggerInteraction.Ignore) || Mathf.Abs(d.normal.y) > .4f || d.rigidbody != null) return false;
            Vector3 u = new Vector3(d.point.x, p.y + 3.4f, d.point.z) + f * .4f; if (Physics.CheckSphere(u, .2f, ~(1 << 2), QueryTriggerInteraction.Ignore) || !Physics.Raycast(u, Vector3.down, out RaycastHit t, 2.5f, ~(1 << 2), QueryTriggerInteraction.Ignore) || t.normal.y < .7f || Physics.CheckCapsule(t.point + Vector3.up * .4f, t.point + Vector3.up * 1.5f, .25f, ~(1 << 2), QueryTriggerInteraction.Ignore)) return false;
            tirUst = t.point.y + .05f; tirIleri = d.distance + .45f; tirYon = f; tirT = 4; vy = 0; planar = Vector3.zero; transform.rotation = Quaternion.LookRotation(f); return true;
        }
        private bool Tirman(float dt)
        {
            if (tirT <= 0) return false; tirT -= dt; Vector3 p = transform.position; if (p.y < tirUst) cc.Move(Vector3.up * Mathf.Min(1.9f * dt, tirUst - p.y + .01f)); else { float a = Mathf.Min(tirIleri, 2.4f * dt); cc.Move(tirYon * a); tirIleri -= a; if (tirIleri <= .001f) tirT = 0; }
            if (body is NHRig r) { r.low = 0; r.slide = 0; r.aim = false; r.Animate(0, true, dt); r.Tut("Tirman", .1f, .15f, 0); } body.gameObject.SetActive(true); Prompt = ""; return true;
        }
        /// <summary>Bakışı en çok verilen derece kadar hedefe yaklaştırır.</summary>
        public void Cevir(float dy, float dp, float enCok) { yaw += Mathf.Clamp(dy, -enCok, enCok); pitch = Mathf.Clamp(pitch + Mathf.Clamp(dp, -enCok, enCok), fps ? -80 : -25, 78); }
        /// <summary>Sıyrılma: nişan alırken yön + zıplama tuşu. Yarım saniyelik takla; bu sırada gelen hasarın çoğu ıskalar.</summary>
        public float siyT, siyBek; private Vector3 siyYon; public bool Siyriliyor => siyT > 0; private const float SiySn = .58f;
        private bool SiyrilBasla(Vector3 want) { if (siyT > 0 || siyBek > 0 || Dovuste || want.sqrMagnitude < .04f) return false; siyT = SiySn; siyBek = 1.05f; siyYon = want.normalized; slide = 0; vy = -3; NHAudio.Play(NHAudio.Sfx.Step1, .55f, .7f); NHHis.Titre(.25f, .1f, .12f); return true; }
        private void Siyril(float dt)
        {
            siyBek -= dt; Transform t = body.transform; if (siyT <= 0) return; siyT -= dt; if (siyT <= 0 || Frozen || Dancing || Sitting || Swimming) { siyT = 0; if (body is NHRig rz) rz.top = 0; t.localRotation = Quaternion.identity; t.localPosition = Vector3.zero; return; }
            float k = 1 - siyT / SiySn; if (body is NHRig rt) { rt.top = Mathf.Clamp01(Mathf.Min(k * 6, (1 - k) * 4.5f)); } Vector3 e = transform.InverseTransformDirection(Vector3.Cross(Vector3.up, siyYon)); Quaternion q = Quaternion.AngleAxis(360 * (k * k * (3 - 2 * k)), e); Vector3 g = Vector3.up * .56f; t.localRotation = q; t.localPosition = g - q * g + Vector3.up * (.06f * Mathf.Sin(k * Mathf.PI));
        }
        private float zipT = -1, yerT = -1;   // zıplama, yere değmeden az önce ya da kenardan düştükten hemen sonra basılsa da sayılır
        private void Walking(float dt)
        {
            if (Tirman(dt)) return; Vector2 m = NHInput.Move; Vector3 want = Quaternion.Euler(0, yaw, 0) * new Vector3(m.x, 0, m.y); bool havuz = NHHavuz.Su(transform.position, out float suY), swim = havuz ? transform.position.y < suY - .55f : transform.position.y < -.55f && NHWorld.IsWater(transform.position.x, transform.position.z), run = NHInput.Held(NHKey.Shift); float sp = swim ? (run ? 3.4f : 2.2f) : AimFov > 0 ? 2.1f : run ? 7.6f : 2.9f;
            bool gr = cc.isGrounded; if (NHInput.Down(NHKey.X) && gr && !swim && !Dancing && !Sitting) { if (!Crouched && planar.magnitude > 5.5f) { slide = .95f; slideDir = planar.normalized * Mathf.Max(planar.magnitude, 7.6f); Crouched = true; } else if (Crouched && slide <= 0) { if (Headroom()) Crouched = false; else NHHud.Toast("Üstün kapalı"); } else Crouched = true; }
            if (Crouched && slide <= 0 && (run && m.sqrMagnitude > .1f || NHInput.Down(NHKey.Space) || Dancing || Sitting) && Headroom()) Crouched = false; if (swim) { Crouched = false; slide = 0; } if (Crouched) sp = AimFov > 0 ? 1.3f : 1.7f; sp *= NHSiber.Hiz(swim); if (Dovuste) sp *= .3f;
            low = Mathf.MoveTowards(low, Crouched || siyT > .1f ? 1 : 0, dt * (siyT > 0 ? 14 : 5.5f)); cc.height = Mathf.Lerp(1.78f, 1.12f, low); cc.center = new Vector3(0, cc.height * .5f + .04f, 0); Grounded = gr; Swimming = swim; if (slide > 0) { slide -= dt; planar = slideDir * Mathf.Lerp(.35f, 1.12f, Mathf.Clamp01(slide / .7f)); if (!gr && slide < .6f) slide = 0; } else if (siyT > 0) planar = siyYon * Mathf.Lerp(3.2f, 9f, siyT / SiySn); else planar = Vector3.MoveTowards(planar, want * sp, dt * (swim ? 26f : gr ? (want.sqrMagnitude < .01f || Vector3.Dot(planar, want) < 0 ? 48f : 36f) : 11f));   // çabuk kalkar, durur ve döner
            if (swim) { vy = Mathf.Lerp(vy, ((planar.magnitude > .5f ? -1.15f : -1.38f) + (havuz ? suY : NHTraffic.Wave(transform.position.x, transform.position.z, Time.time)) - transform.position.y) * 3f, dt * 6f); if (NHInput.Down(NHKey.Space) && TirmanBasla()) return; if (NHInput.Held(NHKey.Space)) vy = 2.6f; } else if (gr) { bool onc = Time.time - zipT < .13f; vy = -3f; yerT = Time.time; hava = Mathf.RoundToInt(NHSiber.Get(NHStat.HavaZipla)); if (AimFov > 0 && NHInput.Down(NHKey.Space) && SiyrilBasla(want)) { } else if (NHInput.Down(NHKey.Space) && m.y > .1f && TirmanBasla()) return; else if (NHInput.Down(NHKey.Space) || onc) { vy = 6.4f * Mathf.Sqrt(NHSiber.Zipla); zipT = yerT = -1; } } else { vy -= 18f * dt; if (NHInput.Down(NHKey.Space) && vy <= 0 && Time.time - yerT < .11f) { vy = 6.4f * Mathf.Sqrt(NHSiber.Zipla); yerT = -1; } else if (NHInput.Down(NHKey.Space) && hava <= 0) zipT = Time.time; else if (hava > 0 && NHInput.Down(NHKey.Space)) { hava--; vy = 6f; } }
            if (!cc.enabled) return; cc.Move((planar + Vector3.up * vy) * dt); Vector3 p = transform.position;
            if (p.y < NHWorld.HeightAt(p.x, p.z) - 2.4f || p.y < -30f || Mathf.Abs(p.x) > 4970 || Mathf.Abs(p.z) > 4970) { cc.enabled = false; p.x = Mathf.Clamp(p.x, -4950, 4950); p.z = Mathf.Clamp(p.z, -4950, 4950); p.y = Mathf.Max(NHWorld.SurfaceY(p.x, p.z), -1f) + .3f; transform.position = p; cc.enabled = true; vy = 0; }
            if (planar.sqrMagnitude > .1f && !fps) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(planar), 620f * dt); else if (fps) transform.rotation = Quaternion.Euler(0, yaw, 0);
            if (body is NHRig rg) { rg.aim = Aiming && !Dancing; rg.low = slide > .12f ? 0 : low; rg.slide = 0; if (Dovuste) transform.rotation = Quaternion.Euler(0, yaw, 0); } if (Sitting && planar.magnitude > .3f) Sitting = false; yuzY = Mathf.MoveTowards(yuzY, swim && planar.magnitude > .5f ? .28f : 0, dt * 1.2f); body.transform.localPosition = Sitting ? new Vector3(0, -.46f, 0) : Vector3.up * yuzY; if (Dancing || Sitting) { danceT += dt; body.Pose(Dancing ? 2 : 1, danceT); } else { body.head.localRotation = Quaternion.identity; body.Animate(slide > 0 ? 0 : planar.magnitude, gr || swim, dt); if (body is NHRig yr) { if ((Aiming && nisT > .3f || fps) && gr && !swim && slide <= 0 && low < .3f) yr.Yon(planar); else yr.YonBirak(); if (swim) yr.Tut(planar.magnitude > .5f ? "Yuzme" : "Suda", .25f, .35f); else if (slide > .12f) yr.Tut("Kayma", .1f, .1f, .25f); else if (planar.magnitude > 1.2f && (yr.Hareket == "Icme" || yr.Hareket == "Dugme")) yr.Birak(); } if (Aiming) { nisT = Mathf.MoveTowards(nisT, AimFov > 0 || fps || Time.time < atesT ? 1 : 0, dt * 5); body.armR.localRotation = Quaternion.Euler(Mathf.Lerp(-34, -90 + pitch, nisT * nisT * (3 - 2 * nisT)), 0, 0); if (body is NHRig ar) { ar.uzun = Uzun; ar.nisan = Mathf.MoveTowards(ar.nisan, AimFov > 0 ? 1 : fps ? .62f : 0, dt * 5); } if (!fps && (AimFov > 0 || Time.time < atesT)) transform.rotation = Quaternion.Euler(0, yaw, 0); } } body.gameObject.SetActive(true); Interact();
        }

        private bool Headroom() => !Physics.SphereCast(transform.position + Vector3.up * .8f, .26f, Vector3.up, out _, .72f, ~(1 << 2), QueryTriggerInteraction.Ignore);

        private void Interact()
        {
            Prompt = ""; Vector3 p = transform.position; if (NHOda.Yakin(p, out string dq)) { Prompt = dq; if (dq.Length > 0 && NHInput.Down(NHKey.E)) NHOda.Kullan(); return; } if (NHKiraat.Yakin(p, out string rq)) { Prompt = rq; if (NHInput.Down(NHKey.E)) NHKiraat.Kullan(); return; } if (NHLootWorld.Near(p, out string lq)) { Prompt = lq; if (NHInput.Down(NHKey.E)) NHLootWorld.Take(); return; } if (NHSiberSistem.Yakin(p, out string cq)) { Prompt = cq; if (NHInput.Down(NHKey.E)) NHSiberSistem.Kullan(); return; } if (NHOlaylar.Yakin(p, out string oq)) { Prompt = oq; if (NHInput.Down(NHKey.E)) NHOlaylar.Kullan(); return; } if (NHSokak.Yakin(p, out string kq)) { Prompt = kq; if (NHInput.Down(NHKey.E)) NHSokak.Kullan(); return; } if (NHBerber.Yakin(p, out string bq)) { Prompt = bq; if (NHInput.Down(NHKey.E)) NHBerber.Kullan(this); return; } if (NHPazar.Yakin(p, out string pzq)) { Prompt = pzq; if (NHInput.Down(NHKey.E)) NHPazar.Kullan(); return; } if (social != null && social.Near(p, out string sq)) { Prompt = sq; if (NHInput.Down(NHKey.E)) social.Use(); return; } if (NHSanayi.Yakin(p, out string uq)) { Prompt = uq; if (NHInput.Down(NHKey.E)) NHSanayi.Kullan(); return; } if (NHVapur.Yakin(p, out string vpq)) { Prompt = vpq; if (NHInput.Down(NHKey.E)) NHVapur.Kullan(this); return; } if (NHOda.DukkanYakin(p, out string gq)) { Prompt = gq; if (NHInput.Down(NHKey.E)) NHOda.DukkanGir(); return; } NHVehicle best = null; float bd = 5.2f; foreach (NHVehicle v in NHVehicle.All) { float d = v.Reach(p); if (d < bd) { bd = d; best = v; } }
            NHVenueBuild.Spot sp = default; NHVenueBuild pl = null; if (life != null && life.Nearest(p, false, out sp, out pl)) { Prompt = sp.prompt; if (NHInput.Down(NHKey.E)) shop.Do(pl, sp); return; } NHTransit.Bus bus = best == null && transit != null ? transit.Near(p) : null; if (bus != null) { Prompt = bus.l.kind == 0 ? "[E] Tramvaya bin (20 TL)" : "[E] " + (bus.l.kind == 1 ? "Dolmuşa" : bus.l.kind == 3 ? "Otobüse" : "Minibüse") + " bin (20 TL)"; if (NHInput.Down(NHKey.E) && NHSave.Pay(20)) { Ride = bus.t; cc.enabled = false; body.gameObject.SetActive(false); NHHud.Toast(bus.l.name); } return; }
            if (NHTaksi.ElEt(p, out string tke) && (NHTaksi.Durakta || best == null && traffic.Nearest(p, 4.2f) == null)) { Prompt = tke; if (NHInput.Down(NHKey.E)) NHTaksi.ElEtKullan(shop); return; }
            if (NHTaksi.Yaninda(p, out string tks)) { Prompt = tks; if (NHInput.Down(NHKey.E)) NHTaksi.Bin(); return; }
            int dur = best == null ? NHSeyahat.Yakin(p) : -1; if (dur >= 0 && shop != null) { Prompt = "[E] Duraktan hızlı git"; if (NHInput.Down(NHKey.E)) NHSeyahat.Ac(dur, shop, shop.atmo, shop.hud.onTravel); return; }
            if (best == null && traffic.NearBoat(p, 5.2f) is int mb && mb >= 0) { Prompt = "[E] Tekneye bin"; if (NHInput.Down(NHKey.E)) Enter(traffic.TakeBoat(mb, transform.parent)); return; }
            // Yakındaki boş araç, dibindeki trafikteki arabanın önüne geçmesin: hangisinin kaportası yakınsa o.
            NHTraffic.Car c = traffic.Nearest(p, 4.2f); if (best != null && c != null) { Vector3 yq = c.t.InverseTransformPoint(p); Vector2 yh = c.bike ? new Vector2(.4f, 1) : NHModels.Yari(c.type); float yu = new Vector2(Mathf.Max(0, Mathf.Abs(yq.x) - yh.x), Mathf.Max(0, Mathf.Abs(yq.z) - yh.y)).magnitude; Vector3 bos = best.transform.InverseTransformPoint(p); Vector2 bh = best.kind == NHVehicle.Kind.Car ? NHModels.Yari(best.type) : new Vector2(best.kind == NHVehicle.Kind.Boat ? 1.5f : .4f, best.kind == NHVehicle.Kind.Boat ? 3.5f : 1); if (yu < new Vector2(Mathf.Max(0, Mathf.Abs(bos.x) - bh.x), Mathf.Max(0, Mathf.Abs(bos.z) - bh.y)).magnitude) best = null; else c = null; } if (best != null) Prompt = best.kind == NHVehicle.Kind.Boat ? "[E] Tekneye bin" : best.kind == NHVehicle.Kind.Bike ? "[E] Motora bin" : "[E] Arabaya bin"; else if (c != null) Prompt = c.bike ? "[E] Motoru al" : "[E] Arabayı al"; NHPark pk = best == null && c == null && streamer != null ? streamer.YakinPark(p, 1.6f) : null; if (pk != null) Prompt = "[E] Park hâlindeki arabayı al"; if (!NHInput.Down(NHKey.E)) return;
            if (pk != null) { NHPolis.Suc(p, 8, "Araç hırsızlığı"); NHCalma.Bin(this, streamer.ParkAl(pk, transform.parent), false, cam); return; }
            if (best != null) { if (best.kind != NHVehicle.Kind.Boat) NHCalma.Bin(this, best, false, cam); else Enter(best); } else if (c != null) { NHVehicle v = NHVehicle.Create(c.bike ? NHVehicle.Kind.Bike : NHVehicle.Kind.Car, c.type, c.type == NHModels.Taxi ? NHCol.Yellow : c.paint, c.t.position, c.t.eulerAngles.y, transform.parent); traffic.Take(c); NHPolis.Suc(p, 12, "Araç hırsızlığı"); NHCalma.Bin(this, v, true, cam); }
        }

        /// <summary>Yolcu olarak bin (otobüs, taksi).</summary>
        /// <summary>Vapur dönerken bakış da birlikte döner.</summary>
        public void Don(float d) { yaw += d; transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y + d, 0); }
        public void Yolcu(Transform t) { Ride = t; cc.enabled = false; body.gameObject.SetActive(false); }
        public void Indir() { if (Ride == null) return; Vector3 o = Ride.position + Ride.right * 3.2f; o.y = NHWorld.SurfaceY(o.x, o.z) + .3f; Ride = null; Place(o); body.gameObject.SetActive(true); }
        private void Riding(float dt)
        {
            NHTransit.Bus b = transit.Of(Ride); transform.position = Ride.position; bool slow = b == null || b.v < 3f; Prompt = slow ? "[E] İn" : "Durakta E ile inebilirsin"; if (NHTaksi.Yolda(Ride, out bool ty, out string tz)) { slow = ty; Prompt = tz; } if (slow && NHInput.Down(NHKey.E)) { Indir(); return; }
            Quaternion q = Quaternion.Euler(pitch, yaw, 0); Vector3 piv = Ride.position + Vector3.up * 2.6f, back = q * Vector3.back; float d = 9.5f; if (Physics.SphereCast(piv, .22f, back, out RaycastHit h, d, ~(1 << 2), QueryTriggerInteraction.Ignore)) d = Mathf.Max(.5f, h.distance); cam.transform.position = piv + back * d; cam.transform.rotation = q; cam.fieldOfView = NHSettings.Fov;
        }
        private void Place(Vector3 p) { cc.enabled = false; transform.position = p; cc.enabled = true; vy = 0; planar = Vector3.zero; lastSafe = p; }
        /// <summary>Kısa mesafe ışınlanma (asansör).</summary>
        public void Warp(Vector3 p, float y) { Place(p); yaw = y; }
        public void ForceExit() { if (Vehicle == null) return; Vector3 p = Vehicle.transform.position + Vehicle.transform.right * 3f; p.y = NHWorld.SurfaceY(p.x, p.z) + .5f; Leave(p); }

        public NHStreamer streamer;
        public NHHumanoid Beden => body;
        public void CalmaBasla() { siyT = 0; body.transform.localRotation = Quaternion.identity; Frozen = true; Prompt = ""; cc.enabled = false; Crouched = false; low = slide = 0; yuzY = 0; planar = Vector3.zero; vy = 0; body.transform.localPosition = Vector3.zero; body.gameObject.SetActive(true); }
        public void CalmaBitti(NHVehicle v) { Frozen = false; if (v != null) Enter(v); else { cc.enabled = true; body.gameObject.SetActive(true); } }
        /// <summary>Garajdan çıkışta doğrudan direksiyona geçirir.</summary>
        public void ArabayaBin(NHVehicle v) => Enter(v);
        private void Enter(NHVehicle v)
        {
            Crouched = false; low = slide = 0; yuzY = 0; if (body is NHRig r0) { r0.low = r0.slide = 0; r0.Birak(); } Vehicle = v; v.Driven = true; cc.enabled = false; yaw = v.transform.eulerAngles.y; pitch = 10; body.gameObject.SetActive(v.kind == NHVehicle.Kind.Bike || v.kind == NHVehicle.Kind.Boat);
            if (v.kind == NHVehicle.Kind.Bike)
            {
                body.legL.localRotation = body.legR.localRotation = Quaternion.Euler(-62, 0, 0); body.armL.localRotation = body.armR.localRotation = Quaternion.Euler(-62, 0, 0); body.torso.localRotation = Quaternion.Euler(16, 0, 0); if (body is NHRig rk) rk.Ride();
            }
            else if (v.kind == NHVehicle.Kind.Boat) { if (body is NHRig rd) rd.Dumen(v.type >= 2); else body.Animate(0, true, 1f); }
        }

        /// <summary>Sert çarpmada motordan düşer: hasar alır, motor devrilir, oyuncu yuvarlanıp kalkar.</summary>
        private void MotordanDus()
        {
            NHVehicle m = Vehicle; float hiz = m.Firlat; m.Firlat = 0; if (!ExitSpot(out Vector3 at)) return; Vector3 yon = at - m.transform.position; yon.y = 0; Leave(at); m.Devrik = true; m.vel = Vector3.zero; NHLootFight.DamagePlayer(Mathf.Clamp((hiz - 10) * 2.2f, 8, 45), m.transform.position); siyBek = 0; SiyrilBasla(yon.normalized);
        }

        private void Leave(Vector3 at)
        {
            Vehicle.Driven = false; Vehicle.Lights(false); Vehicle = null; cc.enabled = false; transform.position = at; transform.rotation = Quaternion.Euler(0, yaw, 0); cc.enabled = true; body.transform.localPosition = Vector3.zero; body.gameObject.SetActive(true); vy = 0; planar = Vector3.zero;
        }

        private bool ExitSpot(out Vector3 at)
        {
            Transform t = Vehicle.transform; bool boat = Vehicle.kind == NHVehicle.Kind.Boat; int mask = ~(1 << 2);
            for (float r = boat ? 2.5f : 1.9f; r < (boat ? Vehicle.HullSize.z + 9f : 4f); r += 1f) for (int k = 0; k < 12; k++)
            {
                Vector3 d = Quaternion.Euler(0, 270 + k * 30, 0) * t.forward, p = t.position + new Vector3(d.x, 0, d.z).normalized * r; if (!Physics.Raycast(p + Vector3.up * 3f, Vector3.down, out RaycastHit h, 7f, mask, QueryTriggerInteraction.Ignore)) continue; if (h.point.y < .3f || h.normal.y < .7f || Physics.CheckCapsule(h.point + Vector3.up * .5f, h.point + Vector3.up * 1.5f, .28f, mask, QueryTriggerInteraction.Ignore)) continue; at = h.point + Vector3.up * .06f; return true;
            }
            at = t.position + Vector3.up * 2f; return !boat;
        }

        private void Driving(float dt)
        {
            Vehicle.Drive(NHInput.Move, NHInput.Held(NHKey.Space), NHInput.Held(NHKey.Shift), dt); Vehicle.Lights(lamp || NHAtmosphere.Night > .35f); Transform t = Vehicle.transform; transform.position = t.position;
            if (Vehicle.kind == NHVehicle.Kind.Bike) { transform.rotation = t.rotation; body.transform.localPosition = new Vector3(0, -.06f, -.34f); if (body is NHRig yr) yr.yatis = Vehicle.LeanAngle; if (Vehicle.Firlat > 0) { MotordanDus(); return; } } else if (Vehicle.kind == NHVehicle.Kind.Boat) { transform.rotation = t.rotation; body.transform.localPosition = Vehicle.type == 0 ? new Vector3(.45f, .36f, -.46f) : Vehicle.type == 1 ? new Vector3(.5f, 3.91f, -1.16f) : new Vector3(0, 1.06f, -4.62f); }
            if (Vehicle.Speed < 5f && life != null && life.Nearest(t.position, true, out NHVenueBuild.Spot sp, out NHVenueBuild pl)) { Prompt = sp.prompt + "    (uzaklaşıp E: in)"; if (NHInput.Down(NHKey.E)) shop.Do(pl, sp); return; }
            if (NHPetrol.Yakin(this, out string ptq)) { Prompt = ptq.Length > 0 ? ptq + "    (uzaklaşıp E: in)" : ""; if (NHInput.Down(NHKey.E)) NHPetrol.Kullan(); return; }
            Prompt = Vehicle.Speed < 6f ? "[E] İn" : ""; if (NHInput.Down(NHKey.E) && Vehicle.Speed < 6f) { NHVehicle iv = Vehicle; if (NHCalma.Inebilir(iv)) { Leave(iv.transform.TransformPoint(new Vector3(-1.2f, .1f, 0))); NHCalma.In(this, iv, cam); } else if (ExitSpot(out Vector3 at)) Leave(at); else NHHud.Toast("İnmek için iskeleye ya da kıyıya yanaş"); }
        }

        private float motRoll;   // kamera motorla birlikte hafif yatar
        private void Cam(float dt)
        {
            if (fps && body is NHRig kr) { bool yaya = Vehicle == null; float on = yaya && !Aiming ? Vector3.Dot(kr.Bas - transform.position, Quaternion.Euler(0, yaw, 0) * Vector3.forward) : 0; onP = Mathf.Lerp(onP, Mathf.Clamp(on + .15f, .13f, .42f), 1 - Mathf.Exp(-9 * dt)); kr.kosGoz = new Vector3(0, 1.68f - .62f * low, onP); kr.kosKol = Mathf.MoveTowards(kr.kosKol, yaya && !Aiming && slide <= 0 && !Swimming && planar.magnitude > 3.6f && Vector3.Dot(planar, transform.forward) > 1 ? 1 : 0, dt * 4); } else if (body is NHRig kt) kt.kosKol = 0;
            bool drv = Vehicle != null; if (drv && idleLook < 0 && Vehicle.Speed > 3f) { bool mot = Vehicle.kind == NHVehicle.Kind.Bike; yaw = Mathf.LerpAngle(yaw, Vehicle.transform.eulerAngles.y + (mot ? Vehicle.LeanAngle * .16f : 0), 1f - Mathf.Exp((mot ? -5f : -3f) * dt)); pitch = Mathf.Lerp(pitch, 9f, 1f - Mathf.Exp(-2f * dt)); }
            kick = Mathf.MoveTowards(kick, 0, dt * .7f); motRoll = Mathf.Lerp(motRoll, drv && Vehicle.kind == NHVehicle.Kind.Bike ? -Vehicle.LeanAngle * (fps ? .45f : .16f) : 0, 1f - Mathf.Exp(-7f * dt)); Quaternion q = Quaternion.Euler(pitch, yaw, motRoll); float fov = NHSettings.Fov; Vector3 pos;
            if (fps)
            {
                pos = drv ? Vehicle.transform.TransformPoint(Vehicle.kind == NHVehicle.Kind.Car && NHModels.Buyuk(Vehicle.type) ? new Vector3(-.42f, NHModels.Kapi(Vehicle.type).y, NHModels.Kapi(Vehicle.type).x + (Vehicle.type == NHModels.Kamyonet ? .72f : .6f)) : Vehicle.kind == NHVehicle.Kind.Car && Vehicle.type >= NHModels.Elektro ? new Vector3(-.36f, NHModels.GozY(Vehicle.type), .12f) : Vehicle.kind == NHVehicle.Kind.Car ? new Vector3(Vehicle.type == NHModels.Hiper ? 0 : -.36f, Vehicle.type == NHModels.Sport || Vehicle.type == NHModels.Lodos ? 1.02f : Vehicle.type == NHModels.Hiper ? 1.0f : Vehicle.type == NHModels.Dolmus ? 1.9f : 1.22f, Vehicle.type == NHModels.Dolmus ? 1.5f : Vehicle.type == NHModels.Hiper ? .12f : Vehicle.type == NHModels.Getz ? -.04f : .35f) : Vehicle.kind == NHVehicle.Kind.Boat ? Vehicle.type == 0 ? new Vector3(.45f, 2.08f, -.26f) : Vehicle.type == 1 ? new Vector3(.5f, 5.62f, -.9f) : new Vector3(0, 2.75f, -4.4f) : new Vector3(0, 1.62f, .1f)) : transform.position + Vector3.up * (1.68f - .62f * low) + Quaternion.Euler(0, yaw, 0) * Vector3.forward * onP; fov = NHSettings.Fov + 10f;
            }
            else
            {
                float want = drv ? (Vehicle.kind == NHVehicle.Kind.Boat ? Vehicle.type == 1 ? 27f : Vehicle.type == 2 ? 18f : 11f : Vehicle.kind == NHVehicle.Kind.Bike ? 5f : 6.8f + Mathf.Max(0, NHModels.Yari(Vehicle.type).y - 2.5f) * 1.7f) + Vehicle.Speed * .035f : AimFov > 0 ? 1.7f : dist; Vector3 piv = drv ? Vehicle.transform.position + Vector3.up * (Vehicle.kind == NHVehicle.Kind.Car ? 1.6f + Mathf.Max(0, NHModels.Yari(Vehicle.type).y - 2.5f) * .45f : 1.6f) : transform.position + Vector3.up * (1.58f - .45f * low) + q * Vector3.right * (Aiming ? .55f : .38f); Vector3 back = q * Vector3.back;
                float lim = want; if (Physics.SphereCast(piv, .22f, back, out RaycastHit h, want, ~(1 << 2), QueryTriggerInteraction.Ignore)) lim = Mathf.Max(.4f, h.distance - .05f); curDist = lim < curDist ? lim : Mathf.MoveTowards(curDist, lim, dt * 9f); pos = piv + back * curDist; pos.y = Mathf.Max(pos.y, .35f, NHWorld.HeightAt(pos.x, pos.z) + .25f); if (drv) fov = NHSettings.Fov + Mathf.Clamp(Vehicle.Speed * .35f, 0, 18f);
            }
            if (!drv && AimFov > 0) { fov = AimFov; if (AimFov < 20) pos = transform.position + Vector3.up * (1.66f - .62f * low); } cam.transform.position = pos + q * Vector3.back * kick; cam.transform.rotation = q; cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, 1f - Mathf.Exp(-6f * dt));
        }
    }
}
