using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Ses yöneticisi: müzik, ortam (şehir/deniz/yağmur), motor, lastik, adım, trafik ve arayüz sesleri.</summary>
    public class NHAudio : MonoBehaviour
    {
        public enum Sfx { Click, Arrive, Door, Crash, Splash, Horn, Step0, Step1, Step2, Step3, Shot, Telsiz, Count }
        private static NHAudio me; public NHPlayer player; public NHTraffic traffic; public NHAtmosphere atmo; public bool Quiet;
        private readonly AudioClip[] sfx = new AudioClip[(int)Sfx.Count], music = new AudioClip[3], engine = new AudioClip[3]; private AudioSource mus, one, city, sea, rain, eng, skid; private readonly List<AudioSource> cars = new List<AudioSource>(); private int track; private float trackT, stepD, rev, carT, hornT; private Vector3 last; private bool swim, ready; private readonly Task<float[]>[] mj = new Task<float[]>[3]; private Task<float[][]> sj; private NHVehicle lastV;

        private AudioSource Src(string n, bool loop, bool d3 = false) { GameObject g = new GameObject(n); g.transform.SetParent(transform, false); AudioSource a = g.AddComponent<AudioSource>(); a.loop = loop; a.playOnAwake = false; a.volume = 0; a.spatialBlend = d3 ? 1 : 0; if (d3) { a.minDistance = 5; a.maxDistance = 75; a.rolloffMode = AudioRolloffMode.Linear; a.dopplerLevel = .6f; } return a; }
        private static AudioClip Clip(string n, float[] d, int ch) { AudioClip c = AudioClip.Create(n, d.Length / ch, ch, NHSynth.SR, false); c.SetData(d, 0); return c; }
        public void Setup()
        {
            me = this; mus = Src("Muzik", false); one = Src("Efekt", false); one.volume = 1; city = Src("Sehir", true); sea = Src("Deniz", true); rain = Src("Yagmur", true); eng = Src("Motor", true); skid = Src("Lastik", true); for (int i = 0; i < 5; i++) cars.Add(Src("Trafik" + i, true, true));
            sj = Task.Run(() => new[] { NHSynth.Click(), NHSynth.Arrive(), NHSynth.Door(), NHSynth.Crash(), NHSynth.Splash(), NHSynth.Horn(), NHSynth.Step(0), NHSynth.Step(1), NHSynth.Step(2), NHSynth.Step(3), NHSynth.Shot(), NHSynth.Telsiz(), NHSynth.City(), NHSynth.Sea(), NHSynth.Rain(), NHSynth.Skid(), NHSynth.Engine(46, .10f, 1.05f), NHSynth.Engine(74, .07f, .85f), NHSynth.Engine(34, .22f, 1.2f) }); mj[0] = Task.Run(() => NHSynth.Music(0)); track = 0;
        }
        public static void Play(Sfx s, float v = 1f, float pitch = 1f) { if (me == null || !me.ready || me.sfx[(int)s] == null) return; if ((s == Sfx.Door && pitch > .65f && pitch < 1.05f && NHSes.Cal("car_door_slam", v * .8f, pitch)) || (s == Sfx.Horn && NHSes.Cal("car_horn", v, pitch))) return; me.one.pitch = pitch; me.one.PlayOneShot(me.sfx[(int)s], v * NHSettings.Sfx * NHSettings.Master); }
        // ---- Dinamik müzik: tehlike arttıkça normal şarkı çekilir, iki katlı gerilim müziği girer
        private AudioSource[] ger; private Task<float[]>[] gj; private float gerilim; public static float Gerilim => me == null ? 0 : me.gerilim;
        private void GerilimTick(float dt)
        {
            float h = 0; if (player != null && !Quiet) { int y = NHPolis.Yildiz; if (y > 0) h = .3f + .14f * y; if (NHLootFight.Fighting > 0) h = Mathf.Max(h, .85f); } gerilim = Mathf.MoveTowards(gerilim, h, dt * (h > gerilim ? .55f : .13f));
            if (gj == null && ready && gerilim > 0) gj = new[] { Task.Run(() => NHSynth.Gerilim(0)), Task.Run(() => NHSynth.Gerilim(1)) }; if (gj != null && ger == null && gj[0].IsCompleted && gj[1].IsCompleted) { ger = new AudioSource[2]; for (int i = 0; i < 2; i++) { ger[i] = Src("Gerilim" + i, true); if (gj[i].IsFaulted) { Debug.LogException(gj[i].Exception); continue; } ger[i].clip = Clip("gerilim" + i, gj[i].Result, 2); } double t = AudioSettings.dspTime + .1; foreach (AudioSource a in ger) if (a.clip != null) a.PlayScheduled(t); }
            if (ger == null) return; float M = NHSettings.Master * NHSettings.Music; To(ger[0], M * .8f * Mathf.Clamp01(gerilim * 2.2f), dt); To(ger[1], M * .85f * Mathf.Clamp01((gerilim - .42f) * 2.4f), dt);
        }
        public string NextTrack() { track = (track + 1) % 3; trackT = 0; mus.Stop(); Want(track); return NHSynth.Titles[track]; }
        private AudioClip dolan; private int dolanNo = -1, dolanYer;
        /// <summary>Şarkıyı karelere bölerek sese yazar (karede 4 saniyelik parça); hepsini birden yazmak 15 ms takılma yapıyordu.</summary>
        private bool Dolan(int t, float[] d)
        {
            if (dolanNo != t || dolan == null) { dolan = AudioClip.Create(NHSynth.Titles[t], d.Length / 2, 2, NHSynth.SR, false); dolanNo = t; dolanYer = 0; return false; }
            int n = Mathf.Min(NHSynth.SR * 8, d.Length - dolanYer); if (n > 0) { dolan.SetData(new System.ReadOnlySpan<float>(d, dolanYer, n), dolanYer / 2); dolanYer += n; } if (dolanYer < d.Length) return false; music[t] = dolan; dolan = null; dolanNo = -1; return true;
        }
        private void Want(int t) { if (music[t] == null && mj[t] == null) mj[t] = Task.Run(() => NHSynth.Music(t)); }
        private void OnDestroy() { if (me == this) me = null; foreach (AudioClip c in sfx) if (c != null) Destroy(c); foreach (AudioClip c in music) if (c != null) Destroy(c); foreach (AudioClip c in engine) if (c != null) Destroy(c); }

        private void Loops()
        {
            float[][] d = sj.Result; sj = null; for (int i = 0; i < (int)Sfx.Count; i++) sfx[i] = Clip("sfx" + i, d[i], 1); AudioSource[] a = { city, sea, rain, skid }; for (int i = 0; i < 4; i++) { a[i].clip = Clip(a[i].name, d[(int)Sfx.Count + i], 1); a[i].Play(); } for (int i = 0; i < 3; i++) engine[i] = Clip("motor" + i, d[(int)Sfx.Count + 4 + i], 1); eng.clip = engine[0]; eng.Play(); for (int i = 0; i < cars.Count; i++) { cars[i].clip = engine[0]; cars[i].time = i * .17f; cars[i].Play(); } ready = true;
        }
        private static void To(AudioSource s, float v, float dt) => s.volume = Mathf.MoveTowards(s.volume, v, dt * 1.6f);

        /// <summary>dt: ölçeksiz zaman (menüde de çalışır). Quiet: duraklatma, sadece müzik.</summary>
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHAudio");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (sj != null && sj.IsCompleted) { if (sj.IsFaulted) { Debug.LogException(sj.Exception); sj = null; } else Loops(); } for (int i = 0; i < 3; i++) if (mj[i] != null && mj[i].IsCompleted) { if (mj[i].IsFaulted) { Debug.LogException(mj[i].Exception); mj[i] = null; continue; } if (Dolan(i, mj[i].Result)) mj[i] = null; break; }
            GerilimTick(dt); float M = NHSettings.Master, S = M * NHSettings.Sfx; if (music[track] != null) { if (!mus.isPlaying) { mus.clip = music[track]; mus.time = 0; mus.Play(); trackT = 0; } trackT += dt; float len = music[track].length; if (trackT > len - 4f) { Want((track + 1) % 3); if (music[(track + 1) % 3] != null && trackT > len - .3f) { track = (track + 1) % 3; mus.Stop(); } } To(mus, M * NHSettings.Music * (ger == null ? 1 : 1 - .96f * Mathf.Clamp01(gerilim * 2.5f)) * (player != null && player.Vehicle == null && !Quiet ? Mathf.Lerp(.62f, 1.5f, NHLife.ClubNear) : .9f) * Mathf.Clamp01(Mathf.Min(trackT, len - trackT) * .5f + .02f), dt); }
            if (!ready) return; if (Quiet || player == null) { foreach (AudioSource a in new[] { city, sea, rain, eng, skid }) To(a, 0, dt * 2); foreach (AudioSource a in cars) To(a, 0, dt * 2); return; }
            Vector3 p = player.WorldPos; float coast = NHWorld.Sample(NHWorld.Coast, p.x, p.z), dens = NHWorld.Sample(NHWorld.Density, p.x, p.z), high = Mathf.Clamp01(1.2f - (p.y - NHWorld.HeightAt(p.x, p.z)) / 120f); To(city, S * (.10f + .38f * Mathf.Clamp01(dens)) * high, dt); To(sea, S * .55f * Mathf.Clamp01(1f - coast / 130f), dt); To(rain, S * .20f * atmo.RainAmount, dt);
            NHVehicle v = player.Vehicle; if (v != lastV) { Play(Sfx.Door, .8f, v != null ? 1f : .92f); lastV = v; if (v != null) { eng.clip = engine[(int)v.kind]; eng.Play(); rev = .3f; } }
            if (v != null)
            {
                float s = v.Speed, load = Mathf.Abs(NHInput.Move.y), want; if (v.kind == NHVehicle.Kind.Boat) want = .55f + s / 26f + load * .25f; else { float[] g = { 9, 17, 27, 39, 56, 90 }; int k = 0; while (k < 5 && s > g[k]) k++; float lo = k == 0 ? 0 : g[k - 1] * .62f; want = .55f + 1.05f * Mathf.InverseLerp(lo, g[k], s) + load * .18f; } rev = Mathf.Lerp(rev, want, 1 - Mathf.Exp(-9f * dt)); int eg = v.Spec != null ? v.Spec.exhaust : 0; eng.pitch = rev * (1 - .055f * eg); To(eng, S * (.24f + .30f * load) * (1 + .16f * eg), dt * 2); float slip = v.kind == NHVehicle.Kind.Boat ? 0 : Mathf.Clamp01((v.Slip - 2.2f) / 6f); To(skid, S * .5f * slip, dt * 4); if (v.Impact > 2f) { Play(Sfx.Crash, Mathf.Clamp01(v.Impact / 18f), Random.Range(.85f, 1.15f)); } v.Impact = 0; if (NHInput.Down(NHKey.G)) Play(Sfx.Horn, .8f, v.kind == NHVehicle.Kind.Boat ? .5f : 1f); stepD = 0;
            }
            else
            {
                To(eng, 0, dt * 2); To(skid, 0, dt * 4); bool w = player.Swimming; if (w != swim) { swim = w; if (w) Play(Sfx.Splash, .9f); } Vector3 d = p - last; d.y = 0; float m = d.magnitude; if (m < 3f && (player.Grounded || w)) stepD += m; float stride = w ? 2.4f : player.SpeedKmh > 16 ? 1.75f : .82f; if (stepD > stride) { stepD = 0; if (w) Play(Sfx.Splash, .22f, Random.Range(1.3f, 1.6f)); else Play((Sfx)((int)Sfx.Step0 + Random.Range(0, 4)), player.SpeedKmh > 16 ? .62f : .36f, Random.Range(.88f, 1.12f)); }
            }
            last = p; if ((carT -= dt) <= 0) { carT = .15f; Assign(p); } for (int i = 0; i < cars.Count; i++) { NHTraffic.Car c = own[i]; if (c == null || !c.active) { To(cars[i], 0, dt * 2); continue; } cars[i].transform.position = c.t.position; cars[i].pitch = (c.bike ? 1.15f : .62f) + c.speed * .035f; To(cars[i], S * (c.bike ? .6f : .45f), dt); }
            if ((hornT -= dt) < 0) { hornT = Random.Range(9f, 26f); if (dens > .3f && own[2] != null) Play(Sfx.Horn, .10f, Random.Range(.8f, 1.2f)); }
        }
        private readonly NHTraffic.Car[] own = new NHTraffic.Car[5];
        private void Assign(Vector3 p)
        {
            for (int i = 0; i < own.Length; i++) if (own[i] != null && (!own[i].active || (own[i].t.position - p).sqrMagnitude > 80 * 80)) own[i] = null; for (int i = 0; i < own.Length; i++) { if (own[i] != null || cars[i].volume > .02f) continue; float b = 70 * 70; foreach (NHTraffic.Car c in traffic.pool) { if (!c.active) continue; float d = (c.t.position - p).sqrMagnitude; if (d < b && System.Array.IndexOf(own, c) < 0) { b = d; own[i] = c; } } }
        }
    }
}
