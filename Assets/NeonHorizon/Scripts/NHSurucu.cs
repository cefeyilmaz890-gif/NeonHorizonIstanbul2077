using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Gerçek yolları izleyerek araba süren sürücü. Polis ve düğün konvoyu kullanır; araba oyuncununkiyle aynı fiziktedir.</summary>
    public class NHSurucu
    {
        public NHVehicle v; public float hiz = 20; public bool dur, Vardi, yalnizHesap, yarisci; public Vector3 cikti; public Vector3? dogrudan; public float serit = 1.1f; private float tara, engel, engelU, engelT;
        private List<Vector2> yol = new List<Vector2>(); private int i; private float takili, geri, kay, yon = 1; private int takilma;
        public Vector2 Son => yol.Count > 0 ? yol[yol.Count - 1] : new Vector2(v.transform.position.x, v.transform.position.z);
        public int Takilma => takilma;
        public string Ozet() => "takılma " + takilma + " engel " + engel.ToString("0.0") + "/" + engelU.ToString("0") + " " + engelAd + " geri " + geri.ToString("0.0") + " yol " + yol.Count + (dogrudan != null ? " doğrudan" : "") + (Vardi ? " vardı" : ""); private string engelAd = "";
        public bool acele;   // polis: şerit gözetmez, engelde az yavaşlar
        public bool usul;   // dar sokakta U dönüşü yapmaz, sonraki kavşakta döner
        /// <summary>Yol arkada başlıyorsa önce önündeki kavşağa gider, oradan devam eder.</summary>
        private void Usul(Vector2 h)
        {
            Vector3 p = v.transform.position, f = v.transform.forward; Vector2 me = new Vector2(p.x, p.z), ff = new Vector2(f.x, f.z).normalized, uc = me; for (int k = 1; k < yol.Count; k++) if ((yol[k] - me).sqrMagnitude > 64) { uc = yol[k]; break; }
            if (yol.Count < 2 || Vector2.Dot((uc - me).normalized, ff) > -.2f) return; NHWorld.Edge e = NHWorld.Nearest(p.x, p.z, 25, 0x3F, out _, out float s); if (e == null) return; e.At(s, out Vector3 d); bool ileri = d.x * ff.x + d.z * ff.y > 0; if (e.one && !ileri) return; float son = ileri ? e.len : 0; if (Mathf.Abs(son - s) < 14) return;
            List<Vector2> n = new List<Vector2> { me }; for (int k = 1; k <= 8; k++) { Vector3 q = e.At(Mathf.Lerp(s, son, k / 8f), out _); n.Add(new Vector2(q.x, q.z)); } List<Vector2> r = NHNav.Route(n[n.Count - 1], h); if (r.Count < 2) return; n.AddRange(r); yol = n;
        }
        public void Rota(Vector2 h) { Vector3 p = v.transform.position; yol = NHNav.Route(new Vector2(p.x, p.z), h); if (usul) Usul(h); i = 0; Vardi = yol.Count < 2; }
        public void Rota(List<Vector2> r) { yol = r; i = 0; Vardi = r.Count < 2; }

        /// <summary>Yol üstünde, ilerideki nokta. Geçilen parçalar atlanır.</summary>
        private Vector3 Ileri(Vector2 me, float ls)
        {
            float best = 1e9f; int bi = i; float bt = 0; for (int k = i; k < Mathf.Min(yol.Count - 1, i + 8); k++) { Vector2 d = yol[k + 1] - yol[k]; float t = Mathf.Clamp01(Vector2.Dot(me - yol[k], d) / Mathf.Max(.01f, d.sqrMagnitude)), q = (yol[k] + d * t - me).sqrMagnitude; if (q < best - .01f) { best = q; bi = k; bt = t; } }
            i = bi; Vector2 at = Vector2.Lerp(yol[bi], yol[bi + 1], bt); int j = bi + 1; while (j < yol.Count) { float l = (yol[j] - at).magnitude; if (l >= ls) { at += (yol[j] - at) / l * ls; return new Vector3(at.x, 0, at.y); } ls -= l; at = yol[j]; j++; }
            Vardi = (at - me).sqrMagnitude < 81; return new Vector3(at.x, 0, at.y);
        }

        private void Sur(Vector2 g, bool el, float dt) { cikti = new Vector3(g.x, g.y, el ? 1 : 0); if (!yalnizHesap) v.Drive(g, el, false, dt, true); }
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHSurucu");
        public void Tick(float dt, NHTraffic tr)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (v == null || dt <= 0) return; Transform t = v.transform; Vector3 p = t.position, f = t.forward; f.y = 0; f.Normalize(); Vector3 r = new Vector3(f.z, 0, -f.x); float s = Vector3.Dot(v.vel, f); Vector2 me = new Vector2(p.x, p.z);
            if (dur || yol.Count < 2 && dogrudan == null) { Sur(new Vector2(0, s > .8f ? -1 : 0), s < 3f, dt); takili = 0; return; }
            Vector3 a = dogrudan ?? Ileri(me, 5f + Mathf.Max(0, s) * .55f); float want = hiz;
            if (dogrudan == null) { Vector3 far = Ileri(me, 12f + Mathf.Max(0, s) * 1.5f), d0 = a - p, d1 = far - a; d0.y = d1.y = 0; if (d1.sqrMagnitude > 1) want = Mathf.Lerp(hiz, yarisci ? 9.5f : 6.5f, Mathf.Clamp01((Vector3.Angle(d0, d1) - (yarisci ? 14 : 8)) / 60)); if (Vardi) want = 0; Vector3 yd = d1.sqrMagnitude > 1 ? d1 : d0; if (!yarisci && !acele && !Vardi && yd.sqrMagnitude > 1) { yd.Normalize(); a += new Vector3(yd.z, 0, -yd.x) * serit; } }   // yol orta çizgisinden değil, kendi şeridinden
            // Trafikteki arabaların yanından geçmeye çalışır, yer yoksa arkasında yavaşlar.
            float hedefKay = 0; if (tr != null) foreach (NHTraffic.Car c in tr.pool) { if (!c.active) continue; Vector3 q = c.t.position - p; if (q.sqrMagnitude > 900) continue; float z = Vector3.Dot(q, f), x = Vector3.Dot(q, r); if (z < 0 || z > 8 + Mathf.Max(0, s) * 1.1f || Mathf.Abs(x) > 2.3f) continue; hedefKay = x > 0 ? -3f : 3f; if (z < 9 && Mathf.Abs(x) < 1.5f) want = Mathf.Min(want, Mathf.Max(yarisci ? 9 : 5, c.speed + (yarisci ? 6 : 3))); }
            // Duran araçlar (park etmiş, oyuncunun bıraktığı): boş taraftan dolanır.
            foreach (NHVehicle o in NHVehicle.All) { if (o == null || o == v || o.kind != NHVehicle.Kind.Car && o.kind != NHVehicle.Kind.Bike) continue; Vector3 q = o.transform.position - p; if (q.sqrMagnitude > 900) continue; float z = Vector3.Dot(q, f), x = Vector3.Dot(q, r); if (z < 0 || z > 10 + Mathf.Max(0, s) * 1.1f || Mathf.Abs(x) > 2.4f || Mathf.Abs(q.y) > 3) continue; hedefKay = x > 0 ? x - 2.9f : x + 2.9f; if (z < 9) want = Mathf.Min(want, yarisci || acele ? 13 : 6); }
            // Kaldırım kenarındaki park arabası, duba, direk: önünü yoklar, boş yana kayar.
            if ((tara -= dt) < 0)
            {
                tara = .1f; engelU = 99; if ((engelT -= .1f) <= 0) engel = 0; Vector3 yy = a + r * kay - p; yy.y = 0; yy = Vector3.Slerp(f, yy.normalized, .5f);
                if (Physics.SphereCast(p + Vector3.up * .95f, .7f, yy, out RaycastHit h, 6 + Mathf.Max(0, s) * .9f, ~(1 << 2), QueryTriggerInteraction.Ignore) && !h.transform.IsChildOf(t) && h.normal.y < .5f) { float x = Vector3.Dot(h.point - p, r); float yeni = kay + (x > 0 ? Mathf.Min(-.6f, x - 2f) : Mathf.Max(.6f, x + 2f)); if (engel == 0 || engel * yeni > 0 || h.distance < 3) engel = Mathf.Clamp(yeni, -3.6f, 3.6f); engelT = 1.6f; engelU = h.distance; engelAd = h.transform.name; }
            }
            if (engel != 0) { if (hedefKay == 0 || hedefKay * engel > 0) hedefKay = Mathf.Abs(engel) > Mathf.Abs(hedefKay) ? engel : hedefKay; if (engelU < 6) want = Mathf.Min(want, yarisci || acele ? 13 : 7); }
            kay = Mathf.MoveTowards(kay, hedefKay, dt * 6); a += r * kay; Vector3 e = a - p; float ang = Mathf.Atan2(Vector3.Dot(e, r), Vector3.Dot(e, f)) * Mathf.Rad2Deg; if (Mathf.Abs(ang) > 45) want = Mathf.Min(want, 6);
            if (geri > 0) { geri -= dt; Sur(new Vector2(-yon, -1), false, dt); return; }
            if (Mathf.Abs(s) < .8f && want > 3) { if ((takili += dt) > 1.6f) { takili = 0; takilma++; geri = 1.1f + .4f * Mathf.Min(takilma, 3); yon = engel != 0 ? Mathf.Sign(engel) : ang >= 0 ? 1 : -1;
                // Burun buruna kaldıysa trafikteki araba yol verir.
                if (tr != null) foreach (NHTraffic.Car c in tr.pool) if (c.active && (c.t.position - p).sqrMagnitude < 81 && Vector3.Dot(c.t.position - p, f) > 0) c.ghost = Mathf.Max(c.ghost, 5); } } else { takili = Mathf.Max(0, takili - dt); if (s > 9) takilma = 0; }
            Sur(new Vector2(Mathf.Clamp(ang / 32f, -1, 1), Mathf.Clamp((want - s) * .45f, -1, 1)), false, dt);
        }
    }

    /// <summary>Araba araba çarpışması: oyuncu, polis, park hâlindekiler ve trafik. Trafikteki arabaya vurulunca o da gerçek fizikli arabaya dönüşür.</summary>
    public static class NHCarpma
    {
        private class Enkaz { public NHVehicle v; public float t; }
        private static readonly List<Enkaz> enkaz = new List<Enkaz>(); private static readonly List<NHVehicle> kopya = new List<NHVehicle>(); public static int Sayi;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { enkaz.Clear(); kopya.Clear(); Sayi = 0; }

        private static Vector2 Yari(NHVehicle v) => v.kind == NHVehicle.Kind.Bike ? new Vector2(.35f, 1f) : NHModels.Yari(v.type) + new Vector2(.02f, .05f);
        /// <summary>İki dönük dikdörtgen (ayıran eksen testi). n: b'den a'ya doğru itme yönü.</summary>
        private static bool Kesisir(Vector3 pa, Vector3 fa, Vector2 ha, Vector3 pb, Vector3 fb, Vector2 hb, out Vector3 n, out float derin)
        {
            n = Vector3.zero; derin = 1e9f; if (Mathf.Abs(pa.y - pb.y) > 2) return false; fa.y = fb.y = 0; fa.Normalize(); fb.Normalize(); Vector3 ra = new Vector3(fa.z, 0, -fa.x), rb = new Vector3(fb.z, 0, -fb.x), d = pa - pb; d.y = 0;
            for (int k = 0; k < 4; k++) { Vector3 x = k == 0 ? fa : k == 1 ? ra : k == 2 ? fb : rb; float R = ha.y * Mathf.Abs(Vector3.Dot(fa, x)) + ha.x * Mathf.Abs(Vector3.Dot(ra, x)) + hb.y * Mathf.Abs(Vector3.Dot(fb, x)) + hb.x * Mathf.Abs(Vector3.Dot(rb, x)), q = Vector3.Dot(d, x), o = R - Mathf.Abs(q); if (o <= 0) return false; if (o < derin) { derin = o; n = q < 0 ? -x : x; } }
            return true;
        }
        private static bool Boy(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return x * x + z * z < 40; }

        public static void Tick(float dt, NHPlayer pl, NHTraffic tr, Transform kok)
        {
            if (dt <= 0) return; kopya.Clear(); foreach (NHVehicle v in NHVehicle.All) if (v != null && v.kind != NHVehicle.Kind.Boat) kopya.Add(v);
            for (int i = 0; i < kopya.Count; i++)
            {
                NHVehicle a = kopya[i]; bool ha = a.vel.sqrMagnitude > .2f; Vector2 ya = Yari(a);
                for (int j = i + 1; j < kopya.Count; j++) { NHVehicle b = kopya[j]; if (!ha && b.vel.sqrMagnitude < .2f || !Boy(a.transform.position, b.transform.position)) continue; if (Kesisir(a.transform.position, a.transform.forward, ya, b.transform.position, b.transform.forward, Yari(b), out Vector3 n, out float d)) Coz(a, b, n, d, pl); }
                if (a.vel.sqrMagnitude < 4) continue;
                for (int k = 0; k < tr.pool.Count; k++)
                {
                    NHTraffic.Car c = tr.pool[k]; if (!c.active || c.ghost > 0 && a.vel.sqrMagnitude < 50 || !Boy(a.transform.position, c.t.position)) continue; Vector2 yb = c.bike ? new Vector2(.35f, 1f) : NHModels.Yari(c.type) + new Vector2(.02f, .05f); if (!Kesisir(a.transform.position, a.transform.forward, ya, c.t.position, c.t.forward, yb, out Vector3 n, out float d)) continue;
                    if (Vector3.Dot(a.vel - c.fwd * c.speed, n) > -1.2f) { a.transform.position += n * Mathf.Min(d, .25f); continue; }
                    NHVehicle b = Fizige(c, tr, kok); Coz(a, b, n, d, pl); break;
                }
            }
            for (int i = enkaz.Count - 1; i >= 0; i--) { Enkaz e = enkaz[i]; if (e.v == null) { enkaz.RemoveAt(i); continue; } if (e.v == pl.Vehicle) { enkaz.RemoveAt(i); continue; } e.t += dt; float u = (e.v.transform.position - pl.WorldPos).sqrMagnitude; if (e.t > 45 && u > 70 * 70 || u > 260 * 260 || enkaz.Count > 10 && i == 0 && u > 40 * 40) { Object.Destroy(e.v.gameObject); enkaz.RemoveAt(i); } }
        }
        /// <summary>Trafikteki arabayı aynı yerde, aynı hızda gerçek fizikli arabaya çevirir.</summary>
        public static NHVehicle Fizige(NHTraffic.Car c, NHTraffic tr, Transform kok)
        {
            NHVehicle b = NHVehicle.Create(c.bike ? NHVehicle.Kind.Bike : NHVehicle.Kind.Car, c.type, c.type == NHModels.Taxi ? NHCol.Yellow : c.paint, c.t.position, c.t.eulerAngles.y, kok); b.vel = new Vector3(c.fwd.x, 0, c.fwd.z).normalized * c.speed; tr.Take(c); enkaz.Add(new Enkaz { v = b }); return b;
        }
        private static void Coz(NHVehicle a, NHVehicle b, Vector3 n, float d, NHPlayer pl)
        {
            float ma = a.kind == NHVehicle.Kind.Bike ? .25f : a.type == NHModels.Dolmus ? 1.8f : 1, mb = b.kind == NHVehicle.Kind.Bike ? .25f : b.type == NHModels.Dolmus ? 1.8f : 1, w = mb / (ma + mb); d = Mathf.Min(d, .5f); a.transform.position += n * (d * w); b.transform.position -= n * (d * (1 - w));
            float hiz = Vector3.Dot(a.vel - b.vel, n); if (hiz >= 0) return; float J = -hiz * 1.25f / (1 / ma + 1 / mb); Vector3 temas = (a.transform.position + b.transform.position) * .5f; a.Darbe(n * (J / ma), temas); b.Darbe(-n * (J / mb), temas); Sayi++;
            if (hiz > -3) return; if (a == pl.Vehicle || b == pl.Vehicle) { pl.Kick(Mathf.Min(3, -hiz * .15f)); if (hiz < -13) NHLootFight.DamagePlayer((-hiz - 13) * 2.2f, temas); NHVehicle o = a == pl.Vehicle ? b : a; if (hiz < -5) NHPolis.Suc(temas, o.polis ? 26 : 5, o.polis ? "Polis arabasına çarptın" : "Trafikte çarpıp kaçma"); } else if ((temas - pl.WorldPos).sqrMagnitude < 3600) NHAudio.Play(NHAudio.Sfx.Crash, Mathf.Clamp01(-hiz * .04f), Random.Range(.9f, 1.1f));
        }
    }
}
