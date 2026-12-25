using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Silah sistemi: 9 silah, şarjör, nişan, geri tepme, bomba, roket, ragdoll tetikleme.</summary>
    public class NHWeapons : MonoBehaviour
    {
        public class Gun { public string n; public long price, ammoPrice; public int mag, pellets = 1; public float rate, spread, kick, range, reload, pitch, zoom, push; public bool auto; public int kind; }   // kind 0 mermi 1 bomba 2 roket
        public static readonly Gun[] All =
        {
            new Gun { n = "Neon-9 Tabanca", price = 18000, ammoPrice = 900, mag = 15, rate = .2f, spread = .9f, kick = .9f, range = 90, reload = 1.2f, pitch = 1.15f, zoom = 48, push = 3.5f },
            new Gun { n = "Poyraz SMG", price = 46000, ammoPrice = 1800, mag = 32, rate = .075f, spread = 1.7f, kick = .45f, range = 80, reload = 1.6f, pitch = 1.3f, zoom = 46, push = 2.4f, auto = true },
            new Gun { n = "Lodos Pompalı", price = 62000, ammoPrice = 1600, mag = 7, pellets = 8, rate = .75f, spread = 4.2f, kick = 3.4f, range = 38, reload = 2.4f, pitch = .7f, zoom = 48, push = 6.5f },
            new Gun { n = "Boğaz-77 Tüfek", price = 95000, ammoPrice = 2600, mag = 30, rate = .11f, spread = 1f, kick = .7f, range = 170, reload = 2f, pitch = .95f, zoom = 38, push = 4, auto = true },
            new Gun { n = "Kartal Ağır Tabanca", price = 54000, ammoPrice = 1900, mag = 7, rate = .42f, spread = .7f, kick = 2.6f, range = 110, reload = 1.5f, pitch = .82f, zoom = 44, push = 6 },
            new Gun { n = "Ayaz Keskin Nişancı", price = 180000, ammoPrice = 4200, mag = 5, rate = 1.25f, spread = .05f, kick = 4.2f, range = 600, reload = 2.8f, pitch = .6f, zoom = 12, push = 8 },
            new Gun { n = "Fırtına Makineli", price = 240000, ammoPrice = 6500, mag = 100, rate = .085f, spread = 2f, kick = .6f, range = 150, reload = 4.2f, pitch = .85f, zoom = 44, push = 4, auto = true },
            new Gun { n = "El Bombası", price = 9000, ammoPrice = 3500, mag = 1, rate = .9f, range = 0, reload = .7f, kind = 1, pitch = 1, zoom = 52 },
            new Gun { n = "Kasırga Roketatar", price = 420000, ammoPrice = 12000, mag = 1, rate = 1f, kick = 4, spread = .3f, range = 400, reload = 2.6f, kind = 2, pitch = .5f, zoom = 40 }
        };
        private class Shell { public Transform t; public Vector3 v; public float life; public bool rocket; } private class Fx { public GameObject g; public float t0, t1, grow; }
        public NHPlayer player; public NHHud hud; public NHTraffic traffic; public NHLife life; public Camera cam; public bool Armed => cur >= 0; public bool Aim { get; private set; } public bool Blocked;
        private int cur = -1; private readonly int[] mag = new int[9]; private float cool, reload, bloomS, hitT; private GameObject go; private readonly List<Shell> shells = new List<Shell>(); private readonly List<Fx> fx = new List<Fx>();

        public void Setup() { for (int i = 0; i < mag.Length; i++) mag[i] = NHSave.HasGun(i) ? Mathf.Min(All[i].mag, NHSave.Ammo(i) + 0) : 0; }
        public static void Buy(int i) { NHSave.AddGun(i); NHSave.AddAmmo(i, All[i].mag * 3); }
        private void Equip(int i)
        {
            if (go != null) Destroy(go); go = null; reload = 0; cur = cur == i ? -1 : i; if (cur < 0) { NHHud.Toast("Silah kılıfta"); return; } NHHud.Toast(All[cur].n); player.Uzun = cur == 2 || cur == 3 || cur == 5 || cur == 6 || cur == 8; go = Gercek(cur, player.Hand) ?? Model(cur).ToObject("Silah", player.Hand, false); go.transform.localPosition = new Vector3(0, -.66f, .05f); go.transform.localRotation = Quaternion.Euler(90, 0, 0); if (mag[cur] == 0) StartReload();
        }
        /// <summary>Hazır silah modeli; kabzası elin içine, namlusu ileri gelecek şekilde. Modeli olmayan (bomba, roketatar) için null.</summary>
        private static GameObject Gercek(int i, Transform el)
        {
            Quaternion sag = Quaternion.Euler(0, 90, 0), sol = Quaternion.Euler(0, -90, 0); (string ad, Vector3 kabza, Quaternion yon, float s) m = i switch
            {
                0 => ("silah_tabanca", new Vector3(-.062f, .058f, 0), sol, 1f), 4 => ("silah_tabanca", new Vector3(-.062f, .058f, 0), sol, 1.24f),
                1 => ("silah_taarruz", new Vector3(.165f, .101f, 0), sag, .74f), 3 => ("silah_taarruz", new Vector3(.165f, .101f, 0), sag, 1f),
                2 => ("silah_pompali", new Vector3(.194f, .114f, 0), Quaternion.Euler(15, 0, 0) * sag, 1f), 6 => ("silah_vr80", new Vector3(.209f, .192f, 0), sag, 1.06f),
                5 => ("silah_suikast", new Vector3(.28f, .165f, -.049f), Quaternion.LookRotation(Vector3.up, Vector3.left), 1f), 7 => ("silah_bomba", new Vector3(0, .045f, .045f), Quaternion.Euler(-90, 0, 0), 1f), 8 => ("silah_roket", new Vector3(-.045f, .10f, 0), sag, 1f), _ => (null, Vector3.zero, sag, 1f)
            };
            if (m.ad == null) return null; GameObject k = new GameObject("Silah"); k.transform.SetParent(el, false); GameObject g = NHMob.Koy(new NHMob { ad = m.ad, s = m.s, carp = false }, k.transform); if (g == null) { Destroy(k); return null; }
            g.transform.localRotation = m.yon; g.transform.localPosition = new Vector3(0, -.07f, -.01f) - m.yon * (m.kabza * m.s); foreach (Transform t in k.GetComponentsInChildren<Transform>()) t.gameObject.layer = 2; return k;
        }
        private static NHMeshBuilder Model(int i)
        {
            NHMeshBuilder b = new NHMeshBuilder(); NHCol n = i % 2 == 0 ? NHCol.Cyan : NHCol.Magenta; void B(float x, float y, float z, float w, float h, float d, NHCol c, NHMat m = NHMat.Paint) => b.Box(m, new Vector3(x, y, z), new Vector3(w, h, d), c, true); void Grip(float z) => B(0, -.09f, z, .035f, .14f, .055f, NHCol.DarkGrey, NHMat.Solid); void Barrel(float z, float l, float r) { Matrix4x4 k = b.M; b.Set(Matrix4x4.TRS(new Vector3(0, .015f, z), Quaternion.Euler(90, 0, 0), Vector3.one)); b.Cylinder(NHMat.Paint, Vector3.zero, r, r, l, 10, NHCol.Lead); b.Set(k); }
            switch (i)
            {
                case 0: case 4: { float s = i == 4 ? 1.3f : 1; B(0, .01f, .07f, .036f * s, .055f * s, .21f * s, i == 4 ? NHCol.Chrome : NHCol.Black); Grip(-.01f); Barrel(.16f * s, .04f, .012f * s); break; }
                case 1: B(0, .01f, .12f, .05f, .09f, .32f, NHCol.Black); Grip(-.01f); B(0, -.13f, .14f, .03f, .2f, .045f, NHCol.DarkGrey); Barrel(.28f, .1f, .014f); B(0, .01f, -.13f, .03f, .06f, .16f, NHCol.DarkGrey, NHMat.Solid); break;
                case 2: B(0, 0, .1f, .05f, .08f, .34f, NHCol.Black); Barrel(.25f, .5f, .02f); B(0, -.035f, .45f, .05f, .045f, .2f, NHCol.Wood, NHMat.Solid); Grip(-.02f); B(0, -.03f, -.2f, .045f, .11f, .28f, NHCol.Wood, NHMat.Solid); break;
                case 3: B(0, .01f, .18f, .05f, .1f, .5f, NHCol.DarkGrey); Barrel(.42f, .3f, .013f); Grip(0); B(0, -.13f, .17f, .035f, .2f, .07f, NHCol.Black); B(0, -.01f, -.2f, .045f, .11f, .24f, NHCol.Black, NHMat.Solid); B(0, .09f, .15f, .03f, .045f, .11f, NHCol.Black); break;
                case 5: B(0, 0, .12f, .05f, .09f, .5f, NHCol.P14); Barrel(.36f, .75f, .014f); Grip(-.04f); B(0, -.02f, -.27f, .05f, .12f, .32f, NHCol.P14, NHMat.Solid); { Matrix4x4 k = b.M; b.Set(Matrix4x4.TRS(new Vector3(0, .1f, 0), Quaternion.Euler(90, 0, 0), Vector3.one)); b.Cylinder(NHMat.Paint, Vector3.zero, .026f, .03f, .28f, 12, NHCol.Black); b.Set(k); } B(-.05f, -.1f, .7f, .012f, .2f, .012f, NHCol.Black); B(.05f, -.1f, .7f, .012f, .2f, .012f, NHCol.Black); break;
                case 6: B(0, 0, .15f, .08f, .13f, .5f, NHCol.DarkGrey); Barrel(.38f, .48f, .02f); Grip(-.05f); B(-.1f, -.09f, .15f, .14f, .16f, .18f, NHCol.P14, NHMat.Solid); B(0, -.01f, -.24f, .05f, .12f, .28f, NHCol.Black, NHMat.Solid); B(0, .12f, .12f, .02f, .05f, .16f, NHCol.Black); break;
                case 7: b.Ellipsoid(NHMat.Solid, Vector3.zero, new Vector3(.05f, .065f, .05f), 10, 7, NHCol.P14); B(0, .07f, 0, .025f, .04f, .025f, NHCol.Chrome); n = NHCol.Red; break;
                default: Barrel(-.35f, 1.1f, .06f); Grip(0); Grip(.25f); B(0, .11f, .1f, .03f, .07f, .12f, NHCol.Black); { Matrix4x4 k = b.M; b.Set(Matrix4x4.TRS(new Vector3(0, .015f, .75f), Quaternion.Euler(90, 0, 0), Vector3.one)); b.Cylinder(NHMat.Paint, Vector3.zero, .075f, .01f, .2f, 10, NHCol.Red); b.Set(k); } break;
            }
            B(i == 0 ? .0185f : i == 4 ? .024f : i == 6 ? .0375f : .03f, .02f, .1f, .005f, .012f, i == 7 ? .02f : .14f, n, NHMat.Neon); return NHBlend.Apply(b, "Silah_" + i);
        }
        private void StartReload() { if (cur < 0 || reload > 0 || mag[cur] >= All[cur].mag) return; if (NHSave.Ammo(cur) <= 0) { NHHud.Toast("Mermi bitti: Silah Dünyası'ndan al"); return; } reload = All[cur].reload; NHAudio.Play(NHAudio.Sfx.Door, .35f, 1.7f); }

        private float vurT, vurSon = -9; private int kombo;
        /// <summary>Silahsız sol tık: iki yumruk, bir tekme.</summary>
        private void Yumruk(float dt)
        {
            if (vurT > 0 && (vurT -= dt) <= 0) Carp(); if (NHInput.Locked && NHInput.Click) Vur();
        }
        public bool Vur()
        {
            NHRig r = player.Rig; if (cool > 0 || r == null || !player.Grounded || player.Crouched || player.Dancing || player.Sitting) return false;
            kombo = Time.time - vurSon < 1.6f ? (kombo + 1) % 3 : 0; vurSon = Time.time; bool t = kombo == 2; cool = t ? 1.15f : .5f; vurT = t ? .55f : .22f; r.Oyna(t ? "Tekme" : "Boks", t ? 1.2f : .6f, .08f, kombo == 1 ? .85f : .1f); return true;
        }
        private void Carp()
        {
            bool t = kombo == 2; Vector3 d = Quaternion.Euler(0, player.Yaw, 0) * Vector3.forward, o = player.WorldPos + Vector3.up * 1.05f; bool v = false; float g = t ? 5 : 2.5f;
            foreach (float a in new[] { 0f, -22f, 22f }) { Vector3 e = Quaternion.Euler(0, a, 0) * d; if (NHLootFight.Yumruk(o, e, t ? 1.9f : 1.6f, t ? 30 : 14, g) || traffic.HitPed(o, e, t ? 1.9f : 1.6f, g, out _)) { v = true; break; } }
            if (v) { hitT = .18f; player.Kick(t ? 1.2f : .5f); NHAudio.Play(NHAudio.Sfx.Crash, t ? .35f : .2f, t ? 1.3f : 1.9f); }
        }

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Fx");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            Effects(dt); Shells(dt); cool -= dt; hitT -= dt; bloomS = Mathf.MoveTowards(bloomS, 0, dt * 5f); bool can = !Blocked && !NHOda.Icerde && player.Vehicle == null && player.Ride == null && !player.Swimming; if (go != null) go.SetActive(can); Aim = can && cur >= 0 && NHInput.Aim && !player.Siyriliyor; player.AimFov = Aim ? All[cur].zoom : 0; player.Aiming = can && cur >= 0; if (Aim) traffic.Dogrult(cam.transform.position + cam.transform.forward * 1.5f, cam.transform.forward); if (!can) return;
            int k = NHInput.Digit; if (k >= 1 && k <= All.Length) { if (NHSave.HasGun(k - 1)) Equip(k - 1); else NHHud.Toast(All[k - 1].n + " sende yok: Silah Dünyası'na uğra"); } if (cur >= 0 && !NHSave.HasGun(cur)) Equip(cur); if (cur < 0) { Yumruk(dt); return; } Gun g = All[cur];
            if (reload > 0) { reload -= dt; if (reload <= 0) { int need = Mathf.Min(g.mag - mag[cur], NHSave.Ammo(cur)); mag[cur] += need; NHSave.AddAmmo(cur, -need); } return; } if (NHInput.Down(NHKey.R)) { StartReload(); return; }
            if (!NHInput.Locked || cool > 0 || player.Siyriliyor || !(g.auto ? NHInput.Fire : NHInput.Click)) return; if (mag[cur] <= 0) { NHAudio.Play(NHAudio.Sfx.Click); cool = .3f; StartReload(); return; } Fire(g);
        }
        private void Fire(Gun g)
        {
            mag[cur]--; cool = g.rate; NHHis.Titre(Mathf.Clamp(g.kick * .16f, .12f, .8f), Mathf.Clamp(g.kick * .22f, .2f, 1), .07f + Mathf.Min(.12f, g.kick * .02f)); Vector3 o = cam.transform.position, f = cam.transform.forward, muzzle = player.WorldPos + Vector3.up * 1.4f + f * .8f + cam.transform.right * .22f; player.Kick(g.kick * (Aim ? .6f : 1f)); float sp = (g.spread * (Aim ? .28f : 1f) + bloomS) * .0105f; bloomS = Mathf.Min(bloomS + g.kick * .35f, 4); traffic.Scare(player.WorldPos);
            if (g.kind > 0) { NHMeshBuilder b = new NHMeshBuilder(); if (g.kind == 1) b.Ellipsoid(NHMat.Solid, Vector3.zero, Vector3.one * .07f, 8, 6, NHCol.P14); else { b.Box(NHMat.Paint, Vector3.zero, new Vector3(.12f, .12f, .6f), NHCol.Red, true); b.Box(NHMat.Neon, new Vector3(0, 0, -.35f), new Vector3(.16f, .16f, .2f), NHCol.Orange, true); } Transform t = b.ToObject("Mermi", transform, false).transform; t.position = muzzle; t.rotation = Quaternion.LookRotation(f); Vector3 aim = Hit(o, f, 400, out Vector3 p, out Vector3 _) ? (p - muzzle).normalized : f; shells.Add(new Shell { t = t, v = g.kind == 1 ? f * 17 + Vector3.up * 4.5f : aim * 62, life = g.kind == 1 ? 2.6f : 6, rocket = g.kind == 2 }); NHAudio.Play(g.kind == 1 ? NHAudio.Sfx.Door : NHAudio.Sfx.Shot, .6f, g.kind == 1 ? 1.5f : .5f); if (mag[cur] <= 0) StartReload(); return; }
            NHAudio.Play(NHAudio.Sfx.Shot, .6f, g.pitch * Random.Range(.95f, 1.05f)); Flash(muzzle, .16f, NHCol.Amber, .05f, 0);
            for (int i = 0; i < g.pellets; i++)
            {
                Vector3 d = (f + cam.transform.right * Random.Range(-sp, sp) + cam.transform.up * Random.Range(-sp, sp)).normalized, e = o + d * g.range; float max = g.range; if (Hit(o, d, g.range, out Vector3 p, out Vector3 n)) { e = p; max = (p - o).magnitude; }
                if (NHLootFight.Hit(o, d, max, cur, g.push, out Vector3 hp) || NHYara.Isabet(o, d, max, g.push, out hp) || traffic.HitPed(o, d, max, g.push, out hp, true)) { hitT = .18f; e = hp; } else { NHTraffic.Car c = traffic.HitCar(o, d, max, out Vector3 cp); if (c != null) { e = cp; hitT = .1f; c.speed *= .8f; if (traffic.SurucuVur(c, o, d, g.push)) hitT = .18f; } if ((e - o).magnitude < g.range - .1f) Flash(e, .07f, NHCol.Amber, .3f, 0); } if (g.pellets < 3 || i % 2 == 0) Trace(muzzle, e);
            }
            if (mag[cur] <= 0) StartReload();
        }
        private static bool Hit(Vector3 o, Vector3 d, float max, out Vector3 p, out Vector3 n) { if (Physics.Raycast(o + d * 1.2f, d, out RaycastHit h, max, ~(1 << 2), QueryTriggerInteraction.Ignore)) { p = h.point; n = h.normal; return true; } p = o + d * max; n = Vector3.up; return false; }
        private void Trace(Vector3 a, Vector3 b) { NHMeshBuilder t = new NHMeshBuilder(); t.Beam(NHMat.Neon, a, b, .016f, cur % 2 == 0 ? NHCol.Cyan : NHCol.Magenta); Add(t.ToObject("Iz", transform, false), .045f, 0); }
        private void Flash(Vector3 p, float s, NHCol c, float t, float grow) { NHMeshBuilder b = new NHMeshBuilder(); b.Ellipsoid(NHMat.Neon, Vector3.zero, Vector3.one * s, 8, 6, c); GameObject g = b.ToObject("Parlama", transform, false); g.transform.position = p; Add(g, t, grow); }
        private void Add(GameObject g, float t, float grow) => fx.Add(new Fx { g = g, t0 = Time.time, t1 = Time.time + t, grow = grow });
        private void Effects(float dt) { for (int i = fx.Count - 1; i >= 0; i--) { Fx f = fx[i]; if (Time.time >= f.t1) { Destroy(f.g.GetComponent<MeshFilter>().sharedMesh); Destroy(f.g); fx.RemoveAt(i); } else if (f.grow > 0) f.g.transform.localScale = Vector3.one * (1 + f.grow * Mathf.Sin((Time.time - f.t0) / (f.t1 - f.t0) * Mathf.PI)); } }
        private void Shells(float dt)
        {
            if (dt <= 0) return; for (int i = shells.Count - 1; i >= 0; i--)
            {
                Shell s = shells[i]; s.life -= dt; if (!s.rocket) s.v.y -= 14f * dt; Vector3 p = s.t.position, m = s.v * dt; float l = m.magnitude; bool boom = s.life <= 0; if (l > 1e-4f && Physics.Raycast(p, m / l, out RaycastHit h, l + .1f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { if (s.rocket) { boom = true; p = h.point; } else { s.v = Vector3.Reflect(s.v, h.normal) * .42f; p = h.point + h.normal * .12f; } } else p += m; if (s.rocket) { if (NHLootFight.Hit(s.t.position, m / Mathf.Max(l, 1e-4f), l + .3f, 8, 1, out Vector3 _) || traffic.HitPed(s.t.position, m / Mathf.Max(l, 1e-4f), l, 1, out Vector3 _)) boom = true; s.t.rotation = Quaternion.LookRotation(s.v); } s.t.position = p; if (!boom) continue; Destroy(s.t.gameObject); shells.RemoveAt(i); Explode(p);
            }
        }
        private void Explode(Vector3 p)
        {
            NHAudio.Play(NHAudio.Sfx.Crash, 1f, .45f); NHAudio.Play(NHAudio.Sfx.Shot, .9f, .4f); Flash(p, .6f, NHCol.Amber, .45f, 6); Flash(p + Vector3.up * .8f, .4f, NHCol.Orange, .6f, 7); for (int k = 0; k < 7; k++) Flash(p + new Vector3(Random.Range(-2f, 2f), Random.Range(.2f, 2.4f), Random.Range(-2f, 2f)), .18f, k % 2 == 0 ? NHCol.Red : NHCol.Yellow, Random.Range(.3f, .8f), 2.5f); traffic.Blast(p, 7.5f); NHLootFight.Blast(p, 7.5f); foreach (NHVehicle v in NHVehicle.All) { Vector3 d = v.transform.position - p; if (d.magnitude < 8) v.Blast(d.normalized * 9 + Vector3.up * 7); } float m = (player.WorldPos - p).magnitude; if (m < 30) player.Kick(6 * (1 - m / 30)); traffic.Scare(p);
        }

        private void OnGUI()
        {
            if (cur < 0 || hud == null || hud.hidden || hud.MapOpen || !hud.done || Blocked || player.Vehicle != null || player.Ride != null) return; hud.Styles(); float k = Screen.height / 1080f; Matrix4x4 m = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k, cx = W * .5f, cy = 540; Gun g = All[cur]; Color c = hitT > 0 ? NHHud.Mg : Color.white;
            if (cur == 5 && Aim) { hud.Box(new Rect(0, 0, cx - 480, 1080), Color.black); hud.Box(new Rect(cx + 480, 0, W - cx - 480, 1080), Color.black); hud.Box(new Rect(cx - 480, cy - .75f, 960, 1.5f), Color.black); hud.Box(new Rect(cx - .75f, 0, 1.5f, 1080), Color.black); hud.Box(new Rect(cx - 2, cy - 2, 4, 4), NHHud.Mg); }
            else { float s = 5 + (g.spread * (Aim ? .28f : 1) + bloomS) * 6; hud.Box(new Rect(cx - s - 10, cy - 1, 10, 2), c); hud.Box(new Rect(cx + s, cy - 1, 10, 2), c); hud.Box(new Rect(cx - 1, cy - s - 10, 2, 10), c); hud.Box(new Rect(cx - 1, cy + s, 2, 10), c); hud.Box(new Rect(cx - 1, cy - 1, 2, 2), c); }
            Rect r = new Rect(W - 330, 940, 302, 92); hud.Box(r, NHHud.Bg); hud.Box(new Rect(r.x, r.y, 4, r.height), NHHud.Mg); hud.Text(new Rect(r.x + 18, r.y + 6, 270, 28), g.n, hud.Small, NHHud.Cy); hud.Text(new Rect(r.x + 18, r.y + 32, 270, 50), reload > 0 ? "Dolduruluyor..." : mag[cur] + " / " + NHSave.Ammo(cur), reload > 0 ? hud.Mid : hud.Big, Color.white); GUI.matrix = m;
        }
    }

    /// <summary>Fizik tabanlı düşme: parçalar rigidbody + eklem olur, birkaç saniye sonra silinir.</summary>
    public class NHRagdoll : MonoBehaviour
    {
        private float t; private const float Life = 9f;
        public static void Spawn(int variant, Vector3 p, float yaw, Vector3 push, Transform parent)
        {
            NHHumanoid h = NHModels.MakeHuman(variant, parent); h.transform.position = p; h.transform.rotation = Quaternion.Euler(0, yaw, 0); NHRagdoll r = h.gameObject.AddComponent<NHRagdoll>(); if (h is NHRig rg) { rg.Limp(push); r.t = Life; return; } Rigidbody torso = Body(h.torso, 32, new Vector3(0, .27f, 0), .17f, .66f); Joint(h.head, torso, Body(h.head, 5, new Vector3(0, .13f, 0), .11f, .26f), 35); foreach (Transform a in new[] { h.armL, h.armR }) Joint(a, torso, Body(a, 3.5f, new Vector3(0, -.3f, 0), .055f, .68f), 80); foreach (Transform l in new[] { h.legL, h.legR }) Joint(l, torso, Body(l, 9, new Vector3(0, -.44f, 0), .08f, .92f), 60); torso.AddForce(push * 32, ForceMode.Impulse); torso.AddTorque(new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * 9, ForceMode.Impulse); r.t = Life;
        }
        private static Rigidbody Body(Transform q, float mass, Vector3 c, float rad, float len) { q.gameObject.layer = 2; CapsuleCollider k = q.gameObject.AddComponent<CapsuleCollider>(); k.center = c; k.radius = rad; k.height = len; k.direction = 1; Rigidbody b = q.gameObject.AddComponent<Rigidbody>(); b.mass = mass; b.interpolation = RigidbodyInterpolation.Interpolate; b.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative; b.maxDepenetrationVelocity = 3; return b; }
        private static void Joint(Transform q, Rigidbody to, Rigidbody self, float lim) { CharacterJoint j = q.gameObject.AddComponent<CharacterJoint>(); j.connectedBody = to; j.anchor = Vector3.zero; j.axis = Vector3.right; j.swingAxis = Vector3.forward; j.lowTwistLimit = new SoftJointLimit { limit = -lim }; j.highTwistLimit = new SoftJointLimit { limit = lim }; j.swing1Limit = new SoftJointLimit { limit = lim * .6f }; j.swing2Limit = new SoftJointLimit { limit = lim * .4f }; j.enableProjection = true; j.enableCollision = false; }
        private void Update() { t -= Time.deltaTime; if (t <= 0) Destroy(gameObject); }
    }
}
