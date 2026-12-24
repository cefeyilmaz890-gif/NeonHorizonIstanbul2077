using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Polis yıldızları (0-5). Suçu gören ya da duyan olursa ihbar gelir; ekipler gerçek yollardan gelir, iner, arar, barikat kurar.</summary>
    public class NHPolis : MonoBehaviour
    {
        private class Ekip { public NHVehicle v; public NHSurucu s; public NHLootFight.Squad sq; public Tepe tepe; public bool indi, barikat, goruyor; public float rota, bak, omur, yavas, enAz = 999, gec; public AudioSource ses; }
        /// <summary>Kırmızı mavi tepe lambası.</summary>
        public class Tepe { public GameObject a, b; public Light l; private float t = Random.value; public void Tick(float dt) { t += dt * 2.6f; bool k = t % 1 < .5f; if (a.activeSelf != k) { a.SetActive(k); b.SetActive(!k); l.color = k ? new Color(1, .08f, .06f) : new Color(.1f, .25f, 1); } l.intensity = t * 4 % 1 < .7f ? 26 : 6; } }

        private static readonly float[] Esik = { 10, 35, 75, 130, 200 }; private static NHPolis me; private readonly List<Ekip> ekip = new List<Ekip>(); private NHPlayer pl; private NHHud hud; private NHTraffic tr; private NHAtmosphere atmo; private Transform kok;
        private float isi, gizli, rotaSira, yeni, tut, barikatT, drone, ihbarT, ihbar; private string ihbarNe = ""; private Vector3 sonYer; private AudioClip siren; private Task<float[]> sirenIs; private GUIStyle yildizS;
        public static int Yildiz { get; private set; } public static bool Goruluyor { get; private set; } public static int Barikatlar { get; private set; } public static int EkipSayisi => me == null ? 0 : me.ekip.Count; public static float Isi => me == null ? 0 : me.isi;
        /// <summary>Sahne testleri için: en yakın ekibin uzaklığı.</summary>
        public static float EnYakin { get { float b = 9999; if (me != null) foreach (Ekip e in me.ekip) if (e.v != null) b = Mathf.Min(b, (e.v.transform.position - me.pl.WorldPos).magnitude); return b; } }
        public static int Inen { get { int n = 0; if (me != null) foreach (Ekip e in me.ekip) if (e.indi) n++; return n; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { me = null; Yildiz = 0; Goruluyor = false; }

        public static NHPolis Kur(Transform kok, NHPlayer p, NHHud h, NHTraffic t, NHAtmosphere a) { GameObject g = new GameObject("Polis"); g.transform.SetParent(kok, false); NHPolis o = g.AddComponent<NHPolis>(); me = o; o.pl = p; o.hud = h; o.tr = t; o.atmo = a; o.kok = kok; o.sirenIs = Task.Run(() => NHSynth.Siren()); NHLootFight.PlayerDown += o.Bitti; return o; }
        private void OnDestroy() { NHLootFight.PlayerDown -= Bitti; if (me == this) me = null; if (siren != null) Destroy(siren); }
        private void Bitti() => Temizle(false);

        // ------------------------------------------------------------ SUÇ
        /// <summary>Görev için doğrudan aranma.</summary>
        public static void Ara(int yildiz, string ne) { if (me == null || yildiz < 1) return; me.isi = Mathf.Max(me.isi, Esik[Mathf.Min(5, yildiz) - 1] + 4); me.ihbarNe = ne; me.sonYer = me.pl.WorldPos; me.gizli = 0; }
        /// <summary>Suç bildirimi. Yakında gören yaya ya da polis yoksa kimsenin haberi olmaz; varsa birkaç saniye sonra ihbar düşer.</summary>
        public static void Suc(Vector3 p, float agir, string ne)
        {
            if (me == null || agir <= 0 || (p - me.pl.WorldPos).sqrMagnitude > 200 * 200) return; bool polis = Goruluyor; if (!polis && !me.tr.NearPed(p, 65, out _, out _)) return;
            if (Yildiz > 0 || polis) { me.isi += agir; me.ihbarNe = ne; me.sonYer = me.pl.WorldPos; me.gizli = 0; return; } me.ihbar += agir; if (me.ihbarT <= 0) me.ihbarT = Random.Range(2.5f, 5f); me.ihbarNe = ne;
        }
        public static void Temizle(bool haber) { if (me == null) return; me.isi = me.ihbar = me.ihbarT = me.gizli = me.tut = 0; Yildiz = 0; Goruluyor = false; for (int i = me.ekip.Count - 1; i >= 0; i--) me.Birak(me.ekip[i], true); me.ekip.Clear(); if (haber) NHHud.Toast("Polis peşini bıraktı"); }
        /// <summary>Test için: her ekibin yeri, hızı ve takılması.</summary>
        public static string Durum() { if (me == null) return ""; string o = ""; foreach (Ekip e in me.ekip) if (e.v != null) { Vector3 q = e.v.transform.position; o += "\n      " + (q - me.pl.WorldPos).magnitude.ToString("0") + " m " + q.ToString("0") + (e.barikat ? " barikat" : e.indi ? " indi" : "") + (e.goruyor ? " görüyor" : "") + " hız " + e.v.Speed.ToString("0") + " " + e.s.Ozet(); } return o; }
        private void Birak(Ekip e, bool sil) { if (e.sq != null) { if (sil) e.sq.Dismiss(); else e.sq.Retreat(); } if (e.v != null && e.v != pl.Vehicle && sil) Destroy(e.v.gameObject); else if (e.v != null && e.ses != null) e.ses.Stop(); }

        // ------------------------------------------------------------ ARABA
        /// <summary>Beyaz arabaya lacivert şerit ve tepe lambası takar.</summary>
        public static Tepe Donat(NHVehicle v, bool ambulans = false)
        {
            bool hz = v.type == NHModels.Polis; float y = 0; foreach (MeshFilter mf in v.GetComponentsInChildren<MeshFilter>()) if (mf.sharedMesh != null) y = Mathf.Max(y, v.transform.InverseTransformPoint(mf.transform.TransformPoint(new Vector3(0, mf.sharedMesh.bounds.max.y, 0))).y); y = hz ? 1.45f : Mathf.Clamp(y, 1.2f, 3.2f) + .03f; float tz = hz ? -.31f : -.1f;
            GameObject P(string n, System.Action<NHMeshBuilder> f) { NHMeshBuilder b = new NHMeshBuilder(); f(b); GameObject g = b.ToObject(n, v.transform, false); g.layer = 2; return g; } NHCol serit = ambulans ? NHCol.Red : NHCol.Navy;
            if (!hz) P("Donanim", b => { b.Box(NHMat.Paint, new Vector3(0, y, -.1f), new Vector3(1.16f, .07f, .3f), NHCol.Black, true); foreach (float s in new[] { -1f, 1f }) b.Box(NHMat.PaintMatte, new Vector3(s * .945f, .72f, -.05f), new Vector3(.012f, .16f, 2.3f), serit, true); });
            Tepe t = new Tepe { a = P("Kirmizi", b => b.Box(NHMat.Neon, new Vector3(-.3f, y + .09f, tz), hz ? new Vector3(.57f, .13f, .31f) : new Vector3(.52f, .12f, .24f), NHCol.Red, true)), b = P("Mavi", b => b.Box(NHMat.Neon, new Vector3(.3f, y + .09f, tz), hz ? new Vector3(.57f, .13f, .31f) : new Vector3(.52f, .12f, .24f), ambulans ? NHCol.Red : NHCol.Blue, true)) }; t.b.SetActive(false);
            GameObject l = new GameObject("Isik"); l.transform.SetParent(v.transform, false); l.transform.localPosition = new Vector3(0, y + .7f, -.1f); t.l = l.AddComponent<Light>(); t.l.type = LightType.Point; t.l.range = 17; t.l.color = Color.red; t.l.shadows = LightShadows.None; return t;
        }
        private Ekip Yeni(Vector3 p, float yaw) { NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, Yildiz >= 4 && ekip.Count % 2 == 1 ? NHModels.Suv : NHModels.Polis, NHCol.White, p, yaw, kok); v.Driven = true; v.polis = true; Ekip e = new Ekip { v = v, s = new NHSurucu { v = v, acele = true }, tepe = Donat(v) }; if (siren != null) { e.ses = v.gameObject.AddComponent<AudioSource>(); e.ses.clip = siren; e.ses.loop = true; e.ses.spatialBlend = 1; e.ses.minDistance = 9; e.ses.maxDistance = 190; e.ses.rolloffMode = AudioRolloffMode.Linear; e.ses.dopplerLevel = .8f; e.ses.time = Random.value * siren.length; e.ses.Play(); } ekip.Add(e); return e; }

        private bool Gorunur(Vector3 p) { Camera c = hud.cam; Vector3 v = c.WorldToViewportPoint(p + Vector3.up); return v.z > 0 && v.z < 260 && v.x > -.05f && v.x < 1.05f && v.y > -.1f && v.y < 1.1f && !Physics.Linecast(c.transform.position, p + Vector3.up * 1.4f, ~(1 << 2), QueryTriggerInteraction.Ignore); }
        /// <summary>Oyuncunun görmediği bir yol noktasında doğar, yüzü oyuncuya giden yöne bakar.</summary>
        private bool Dogur()
        {
            int dene = 0; Vector3 c = gizli < 12 ? pl.WorldPos : sonYer; if (pl.Vehicle != null && gizli < 12) c += Vector3.ClampMagnitude(pl.Vehicle.vel * 5, 130); for (int k = 0; k < 14 && dene < 3; k++)
            {
                float a = Random.Range(0, 6.283f), r = Random.Range(110f, 210f); Vector3 w = c + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); NHWorld.Edge e = NHWorld.Nearest(w.x, w.z, 45, 0x1E, out _, out float s); if (e == null || e.len < 14 || e.bridge) continue; s = Mathf.Clamp(s, 4, e.len - 4); Vector3 p = e.At(s, out Vector3 d); p.y = NHWorld.HeightAt(p.x, p.z) + NHWorld.StreetY + .1f;
                float u = (p - pl.WorldPos).magnitude; if (u < 85 || Gorunur(p)) continue; bool dolu = false; foreach (Ekip q in ekip) if (q.v != null && (q.v.transform.position - p).sqrMagnitude < 144) dolu = true; if (dolu) continue;
                dene++; List<Vector2> yol = NHNav.Route(new Vector2(p.x, p.z), new Vector2(pl.WorldPos.x, pl.WorldPos.z)); if (yol.Count < 2 || NHNav.Length(yol) > (k < 9 ? u * 1.7f + 40 : 650)) continue; Vector2 y = yol[Mathf.Min(yol.Count - 1, 2)] - yol[0]; if (y.sqrMagnitude < .5f) y = new Vector2(d.x, d.z); Ekip n = Yeni(p, Mathf.Atan2(y.x, y.y) * Mathf.Rad2Deg); n.s.Rota(yol); return true;
            }
            return false;
        }

        // ------------------------------------------------------------ BARİKAT
        private void Barikat()
        {
            Vector3 h = pl.Vehicle.vel; h.y = 0; Vector3 w = pl.WorldPos + h.normalized * 190; NHWorld.Edge e = NHWorld.Nearest(w.x, w.z, 70, 0x0E, out _, out float s); if (e == null || e.bridge || e.len < 30) return; s = Mathf.Clamp(s, 10, e.len - 10); Vector3 p = e.At(s, out Vector3 d); if ((p - pl.WorldPos).magnitude < 110 || Gorunur(p)) return; Vector3 r = new Vector3(d.z, 0, -d.x).normalized; float yaw = Mathf.Atan2(r.x, r.z) * Mathf.Rad2Deg; int n = Mathf.Clamp(Mathf.RoundToInt(e.w / 5.2f), 1, 3);
            NHLootFight.Squad sq = null; for (int k = 0; k < n; k++) { Vector3 q = p + r * ((k - (n - 1) * .5f) * 5f) + d * (k % 2 * 1.2f); q.y = NHWorld.HeightAt(q.x, q.z) + NHWorld.StreetY + .1f; Ekip b = Yeni(q, yaw + (k % 2 == 0 ? 12 : 168)); b.barikat = b.indi = true; b.s.dur = true; b.v.Driven = false; if (k == 0) { Vector3 geri = Vector3.Dot(d, h) > 0 ? d : -d; sq = NHLootFight.Spawn(q + geri * 6, 3, NHTaraf.Polis, Yildiz >= 5 ? 3 : 2, true, true, 4); b.sq = sq; } } Barikatlar++; barikatT = 26; NHHud.Toast("Telsiz: Önüne barikat kuruluyor");
        }

        // ------------------------------------------------------------ DÖNGÜ
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Tepe");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (sirenIs != null && sirenIs.IsCompleted) { if (!sirenIs.IsFaulted) { float[] d = sirenIs.Result; siren = AudioClip.Create("siren", d.Length, 1, NHSynth.SR, false); siren.SetData(d, 0); } sirenIs = null; }
            if (dt <= 0) return; if (ihbarT > 0 && (ihbarT -= dt) <= 0) { isi += ihbar; ihbar = 0; sonYer = pl.WorldPos; gizli = 0; }
            int y = 0; while (y < 5 && isi >= Esik[y]) y++; if (y > Yildiz) { NHHud.Toast(Yildiz == 0 ? "İhbar: " + ihbarNe : ihbarNe); if (Yildiz == 0) { yeni = 1.5f; NHTelefon.Olay("polis"); } Yildiz = y; gizli = 0; } if (Yildiz == 0) { isi = Mathf.Max(0, isi - dt * .25f); Uzaklas(dt); return; }
            Vector3 p = pl.WorldPos; Goruluyor = false; rotaSira -= dt; yeni -= dt; barikatT -= dt; float ses = NHSettings.Sfx * NHSettings.Master; bool arac = pl.Vehicle != null; float ph = arac ? pl.Vehicle.Speed : 0; int hazir = 0, kacSes = 0;
            for (int i = ekip.Count - 1; i >= 0; i--)
            {
                Ekip e = ekip[i]; if (e.v == null) { ekip.RemoveAt(i); continue; } if (e.v == pl.Vehicle) { if (e.ses != null) e.ses.Stop(); if (e.sq != null) e.sq.hostile = true; e.v.polis = false; ekip.RemoveAt(i); Suc(p, 30, "Polis arabasını çaldın"); continue; }
                Vector3 q = e.v.transform.position; float u = (q - p).magnitude; e.omur += dt; e.tepe.Tick(dt); if (e.ses != null) e.ses.volume = kacSes++ < 3 ? ses * (e.indi ? 0f : .55f) : 0; if (!e.barikat) hazir++;
                if ((e.bak -= dt) <= 0) { e.bak = .25f; e.goruyor = u < 95 && !Physics.Linecast(q + Vector3.up * 1.7f, p + Vector3.up * (pl.Crouched ? .7f : 1.3f), ~(1 << 2), QueryTriggerInteraction.Ignore); if (pl.Crouched && u > 28) e.goruyor = false; } if (e.goruyor) Goruluyor = true;
                if (u > 330 && !Gorunur(q) || !e.indi && e.s.Takilma > 3 && !Gorunur(q) || e.barikat && u > 280) { Birak(e, true); ekip.RemoveAt(i); continue; } // Oyuncu barikata gelmiyorsa barikat dağılır, arabalar kovalamacaya katılır; yolun ortasında kalıp ekipleri de kesmez.
                if (e.barikat) { Vector3 bu = (q - p) / Mathf.Max(1, u); if (e.omur > 9 && u > 45 && (!arac || Vector3.Dot(pl.Vehicle.vel, bu) < 4)) e.barikat = false; else continue; }
                // Görünmeden geride kalan ekip bırakılır, yerine daha yakın yoldan yenisi gelir.
                if (u < e.enAz - 8) { e.enAz = u; e.gec = 0; } else e.gec += dt; if (!e.indi && e.gec > 7 && u > 110 && !Gorunur(q)) { Birak(e, true); ekip.RemoveAt(i); yeni = Mathf.Min(yeni, .4f); continue; }
                e.yavas = !e.indi && !e.s.dur && e.v.Speed < 1.5f ? e.yavas + dt : 0; if (e.yavas > 5 && u > 40 && !Gorunur(q)) { Birak(e, true); ekip.RemoveAt(i); yeni = Mathf.Min(yeni, .5f); continue; }
                if (e.indi) { if (e.sq != null && e.sq.over) e.sq = null; bool kac = u > 55 && (arac && ph > 7 || u > 80); if (kac && !Gorunur(q) || kac && e.sq == null) { if (e.sq != null) e.sq.Dismiss(); e.sq = null; e.indi = false; e.s.dur = false; e.v.Driven = true; e.rota = 0; } else continue; }
                Vector3 hedef = Goruluyor || gizli < 4 ? p + (arac ? Vector3.ClampMagnitude(pl.Vehicle.vel * Mathf.Clamp(u / 24f, 0, 4), 90) : Vector3.zero) : sonYer; bool yakin = u < (arac ? 13 : e.yavas > 2 ? 60 : 27) && e.goruyor; e.s.hiz = 18 + Yildiz * 2.4f + (arac && u > 60 ? Mathf.Min(9, ph * .25f) : 0); e.s.dur = false;
                if (yakin && ph < 4) { e.s.dur = true; if (e.v.Speed < 1.2f) { e.indi = true; e.v.Driven = false; e.sq = NHLootFight.Spawn(q + (p - q).normalized * 2.6f, Yildiz >= 4 ? 3 : 2, NHTaraf.Polis, Yildiz < 3 ? 1 : Yildiz < 5 ? 2 : 3, Yildiz > 1, Yildiz > 1, 2.6f); if (e.sq != null) e.sq.arac = e.v; } }
                // Yakındaysa ve arada bina yoksa doğrudan üstüne sürer; değilse yoldan gider.
                if (arac && e.goruyor && u < 42) e.s.dogrudan = p + pl.Vehicle.vel * Mathf.Clamp(u / 32f, 0, .9f); else { e.s.dogrudan = null; e.rota -= dt; Vector2 h2 = new Vector2(hedef.x, hedef.z); if (rotaSira <= 0 && e.rota <= 0 && ((e.s.Son - h2).sqrMagnitude > 324 || e.s.Vardi)) { rotaSira = .4f; e.rota = 1.4f; if (e.s.Vardi && gizli > 4) { float a = Random.Range(0, 6.283f); h2 += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(40f, 90f); } e.s.Rota(h2); } }
                e.s.Tick(dt, tr);
            }
            if (Goruluyor || NHLootFight.Fighting > 0) { gizli = 0; sonYer = p; Goruluyor = true; } else gizli += dt * ((p - sonYer).magnitude > 50 + 25 * Yildiz ? 1 : .3f);
            // 4 yıldızdan sonra drone havada: araçla kaçanın yeri arada bir telsize düşer.
            if (Yildiz >= 4 && !Goruluyor && ph > 6 && gizli < 14 && (drone -= dt) < 0) { drone = 5; sonYer = p; }
            if (gizli > 11 + 7 * Yildiz) { Kacti(); return; } if (hazir < Mathf.Min(1 + Yildiz, 5) && yeni <= 0) yeni = Dogur() ? Mathf.Lerp(6, 2.2f, Yildiz / 5f) : .5f;
            if (Yildiz >= 4 && arac && pl.Vehicle.kind != NHVehicle.Kind.Boat && ph > 11 && barikatT <= 0) { barikatT = 1.5f; Barikat(); }
            // Tek yıldızda silah yok: yanında durursan ceza yazar.
            if (Yildiz == 1 && ph < 1 && pl.SpeedKmh < 3 && Yakin(15)) { if ((tut += dt) > 3) Yakala(); } else tut = Mathf.Max(0, tut - dt * 2);
        }
        /// <summary>Barikat dışında, verilen uzaklığın içindeki ekip sayısı.</summary>
        public static int Kovalayan(float r) { int n = 0; if (me != null) foreach (Ekip e in me.ekip) if (e.v != null && !e.barikat && (e.v.transform.position - me.pl.WorldPos).sqrMagnitude < r * r) n++; return n; }
        private bool Yakin(float r) { foreach (Ekip e in ekip) if (e.v != null && e.goruyor && (e.v.transform.position - pl.WorldPos).sqrMagnitude < r * r) return true; return false; }
        /// <summary>Ekipler iz sürmeyi bırakır: yakındakiler gözden kaybolana kadar yoluna gider.</summary>
        private void Kacti() { isi = 0; Yildiz = 0; Goruluyor = false; tut = 0; foreach (Ekip e in ekip) { if (e.sq != null) e.sq.Dismiss(); e.sq = null; if (e.ses != null) e.ses.Stop(); if (e.v == null || e.barikat) continue; e.indi = false; e.v.Driven = true; e.s.dur = false; e.s.dogrudan = null; e.s.hiz = 11; e.omur = 0; Vector3 q = e.v.transform.position, d = (q - pl.WorldPos).normalized * 260; e.s.Rota(new Vector2(q.x + d.x, q.z + d.z)); } { string ms = NHMetin.Sec("polis", "kaybetti"); NHHud.Toast("İzini kaybettirdin" + (ms != null ? ".  Telsiz: " + ms : "")); }; NHAudio.Play(NHAudio.Sfx.Arrive, .5f); }
        private void Uzaklas(float dt) { for (int i = ekip.Count - 1; i >= 0; i--) { Ekip e = ekip[i]; if (e.v == null || e.v == pl.Vehicle) { ekip.RemoveAt(i); continue; } e.omur += dt; Vector3 q = e.v.transform.position; float u = (q - pl.WorldPos).magnitude; if ((u > 70 || e.omur > 20) && !Gorunur(q) || u > 300) { Birak(e, true); ekip.RemoveAt(i); continue; } if (e.barikat) e.tepe.Tick(dt); else e.s.Tick(dt, tr); } }
        private void Yakala()
        {
            long ceza = System.Math.Min(NHSave.Money, 1500 + (long)(isi * 80)); if (ceza > 0) NHSave.Pay(ceza); NHHaber.Yakalandi(); Vector3 p = pl.WorldPos, to = p; string ad = ""; float b = 1e12f; foreach (NHVenues.Venue v in NHVenues.All) if (v.type == NHVenueType.Police) { float q = (v.c - new Vector2(p.x, p.z)).sqrMagnitude; if (q < b) { b = q; to = new Vector3(v.c.x, 0, v.c.y); ad = v.name; } }
            Temizle(false); NHTelefon.Olay("karakol"); if (b < 1e11f) hud.onTravel?.Invoke(to); NHHud.Toast((ad == "" ? "Karakol" : ad) + ": " + (NHMetin.Sec("polis", "yakaladı") ?? "İfaden alındı.") + " Ceza " + NHSave.TL(ceza));
        }

        /// <summary>Mini harita için ekiplerin yeri.</summary>
        public static IEnumerable<Vector3> Yerler() { if (me != null && Yildiz > 0) foreach (Ekip e in me.ekip) if (e.v != null) yield return e.v.transform.position; }
        private void OnGUI()
        {
            if (Yildiz == 0 || hud == null || hud.hidden || hud.MapOpen || !hud.done || Event.current.type != EventType.Repaint) return; hud.Styles(); float k = Screen.height / 1080f; Matrix4x4 m = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k; if (yildizS == null) yildizS = new GUIStyle(hud.Big) { fontSize = 40, alignment = TextAnchor.MiddleCenter };
            bool ara = !Goruluyor; float sol = ara ? .35f + .65f * Mathf.Abs(Mathf.Sin(Time.time * 3)) : 1; for (int i = 0; i < 5; i++) hud.Text(new Rect(W - 330 + i * 46, 192, 44, 44), "★", yildizS, i < Yildiz ? new Color(1, .86f, .25f, sol) : new Color(1, 1, 1, .16f));
            if (ara) hud.Text(new Rect(W - 326, 236, 300, 26), "Polis seni arıyor", hud.Small, new Color(.85f, .9f, 1)); if (tut > .2f) { float w = 320, x = W * .5f - w * .5f; hud.Text(new Rect(x - 100, 800, w + 200, 30), "Dur, polis! Beklersen ceza ödersin, kaçarsan peşine düşerler.", hud.Center, Color.white); hud.Box(new Rect(x, 836, w, 6), new Color(1, 1, 1, .2f)); hud.Box(new Rect(x, 836, w * Mathf.Clamp01(tut / 3), 6), NHHud.Cy); }
            GUI.matrix = m;
        }
    }
}
