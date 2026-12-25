using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Donanım, hack, Çipçi ve kameraların oyundaki tek nesnesi. NeonHorizonGame kurar ve her kare Tick çağırır.</summary>
    public class NHSiberSistem : MonoBehaviour
    {
        public static NHSiberSistem I { get; private set; } /// <summary>Çipçi ekranı açık.</summary>
        public static bool Acik => I != null && I.dukkan.Acik; /// <summary>Tarama modu açık: silah ateş etmemeli, Esc menü açmamalı.</summary>
        public static bool Tarama => I != null && I.hack.Tarama;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => I = null;
        public NHPlayer player; public NHHud hud; public NHTraffic traffic; public Camera cam; public NHSiberHack hack; public NHSiberDukkan dukkan;
        private class Yer { public NHCipci c; public Vector3 p; public float yaw; public GameObject go; public NHHumanoid h; }
        private readonly List<Yer> yerler = new List<Yer>(); private Yer yakin; private float bakT, kolBekle, durT; private Light gece; private bool silik;

        public static NHSiberSistem Kur(Transform kok, NHPlayer p, NHHud h, NHTraffic t, Camera cam)
        {
            GameObject g = new GameObject("Siber"); g.transform.SetParent(kok, false); NHSiberSistem s = g.AddComponent<NHSiberSistem>(); I = s; s.player = p; s.hud = h; s.traffic = t; s.cam = cam; s.hack = g.AddComponent<NHSiberHack>(); s.hack.s = s; s.dukkan = g.AddComponent<NHSiberDukkan>(); s.dukkan.s = s; s.Yerlestir(); return s;
        }
        private void OnDestroy() { if (NHSiber.PoyrazAcik) NHSiber.GucBitir(); if (gece != null) Destroy(gece.gameObject); if (I == this) I = null; }

        // ------------------------------------------------------------ ÇİPÇİLER
        private void Yerlestir()
        {
            foreach (NHCipci c in NHCipci.Hepsi)
            {
                Vector2 ist = NHWorld.ToWorld(c.km); if (c.yol != null) { float en = 1500 * 1500; Vector2 ilk = ist; foreach (NHWorld.Edge e in NHWorld.Edges) { if (e.bridge || e.name == null || e.name.IndexOf(c.yol, System.StringComparison.OrdinalIgnoreCase) < 0) continue; Vector2 o = new Vector2(e.Mid.x, e.Mid.z); float u = (o - ilk).sqrMagnitude; if (u < en) { en = u; ist = o; } } }   // adı verilen caddenin en yakın parçası
                Vector3 p = NeonHorizonGame.SpawnPoint(ist, out float yaw); Quaternion q = Quaternion.Euler(0, yaw, 0); p += q * Vector3.right * 1.15f; p.y = NHWorld.HeightAt(p.x, p.z) + NHWorld.PadY;   // kaldırımın bina tarafı, yola bakar
                GameObject g = Tezgah(c).ToObject("Cipci_" + c.ad, transform); g.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw - 90, 0)); BoxCollider b = g.AddComponent<BoxCollider>(); b.center = new Vector3(0, .5f, .35f); b.size = new Vector3(2.4f, 1, .5f); g.SetActive(false); yerler.Add(new Yer { c = c, p = p, yaw = yaw - 90, go = g });
            }
            foreach (NHVenues.Venue v in NHVenues.All) if (v.type == NHVenueType.Police || v.type == NHVenueType.Gun || v.type == NHVenueType.Gallery || v.type == NHVenueType.Club || v.type == NHVenueType.HotelClub || v.type == NHVenueType.Mall || v.type == NHVenueType.Hospital) { Vector3 p = NeonHorizonGame.SpawnPoint(v.c, out float yaw); Quaternion q = Quaternion.Euler(0, yaw, 0); NHSiberKamera.Kur(p + q * new Vector3(1.3f, 0, 1.6f), yaw - 90, v.name + " kamerası", transform); }
        }
        /// <summary>Tezgâh, ameliyat koltuğu, ışıklı tente. +Z yola bakar.</summary>
        private static NHMeshBuilder Tezgah(NHCipci c)
        {
            NHMeshBuilder b = new NHMeshBuilder(); void K(NHMat m, float x, float y, float z, float w, float h, float d, NHCol r) => b.Box(m, new Vector3(x, y, z), new Vector3(w, h, d), r, true);
            K(NHMat.Solid, 0, .47f, .35f, 2.4f, .94f, .42f, c.zemin); K(NHMat.PaintChrome, 0, .96f, .35f, 2.5f, .04f, .5f, NHCol.Chrome); K(NHMat.Neon, 0, .78f, .565f, 2.2f, .03f, .02f, c.isik); foreach (int s in new[] { -1, 1 }) K(NHMat.Solid, s * 1.22f, 1.25f, -.35f, .07f, 2.5f, .07f, NHCol.DarkGrey);
            K(NHMat.Solid, 0, 2.52f, 0, 2.7f, .06f, 1.1f, c.zemin); K(NHMat.Neon, 0, 2.46f, .54f, 2.6f, .04f, .03f, c.isik); K(NHMat.Solid, .8f, .45f, -.25f, .5f, .12f, .45f, NHCol.Black); K(NHMat.Solid, .8f, .9f, -.44f, .5f, .8f, .1f, NHCol.Black); K(NHMat.PaintChrome, .8f, .2f, -.25f, .1f, .4f, .1f, NHCol.Chrome);
            // Çip simgesi: kare, bacaklar, göz
            K(NHMat.Solid, 0, 2.86f, .3f, .5f, .5f, .06f, NHCol.Black); foreach (int s in new[] { -1, 1 }) { K(NHMat.Neon, 0, 2.86f + s * .23f, .335f, .46f, .025f, .015f, c.isik); K(NHMat.Neon, s * .23f, 2.86f, .335f, .025f, .46f, .015f, c.isik); for (int i = -1; i <= 1; i++) { K(NHMat.Neon, i * .14f, 2.86f + s * .3f, .3f, .03f, .1f, .02f, c.isik); K(NHMat.Neon, s * .3f, 2.86f + i * .14f, .3f, .1f, .03f, .02f, c.isik); } } K(NHMat.Neon, 0, 2.86f, .335f, .14f, .14f, .015f, NHCol.White);
            for (int i = 0; i < 4; i++) K(i % 2 == 0 ? NHMat.PaintChrome : NHMat.PaintMatte, -.95f + i * .22f, 1.03f, .35f, .12f, .1f + i % 3 * .03f, .16f, i % 2 == 0 ? NHCol.Chrome : NHCol.Orange); if (c.tekne) { b.Set(Matrix4x4.TRS(new Vector3(-1.22f, 1.6f, -.28f), Quaternion.Euler(90, 0, 0), Vector3.one)); b.Lathe(NHMat.Solid, Vector3.zero, new[] { new Vector2(.2f, 0), new Vector2(.28f, .05f), new Vector2(.36f, 0), new Vector2(.28f, -.05f), new Vector2(.2f, 0) }, 14, NHCol.Orange); b.Reset(); } return b;
        }
        /// <summary>i. Çipçi'nin dünyadaki yeri (harita işareti, görev, hızlı test).</summary>
        public Vector3 CipciYeri(int i) => yerler[i].p + Quaternion.Euler(0, yerler[i].yaw, 0) * Vector3.forward * 1.3f;
        /// <summary>NHPlayer.Interact sorar: yakında tezgâh varsa ipucunu verir.</summary>
        public static bool Yakin(Vector3 p, out string ipucu)
        {
            ipucu = ""; if (I == null) return false; I.yakin = null; foreach (Yer y in I.yerler) { Vector3 d = y.p - p; if (Mathf.Abs(d.y) < 2.5f && d.x * d.x + d.z * d.z < 2.4f * 2.4f) { I.yakin = y; ipucu = y.c.ipucu; return true; } } return false;
        }
        public static void Kullan() { if (I != null && I.yakin != null) NHOda.KlinikGir(I.yakin.c.no, I.yakin.yaw); }

        // ------------------------------------------------------------ DÖNGÜ
        /// <summary>mesgul: harita, başka dükkân ya da sohbet açık.</summary>
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Yer");
        public void Tick(float dt, bool mesgul)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            float ut = Mathf.Min(Time.unscaledDeltaTime, .1f); if (dukkan.Acik) { dukkan.Tick(ut); mesgul = true; } Vector3 ben = player.WorldPos;
            if (Time.timeScale > 0) NHSiber.Tick(ut); hack.Tick(dt, !mesgul); NHSiberKamera.TickHepsi(ben, dt); Halkalar(); Olta(ut); if (kolBekle > 0) kolBekle -= dt;
            if ((bakT -= ut) <= 0) { bakT = .4f; foreach (Yer y in yerler) { bool on = (y.p - ben).sqrMagnitude < 80 * 80; if (y.go.activeSelf != on) y.go.SetActive(on); if (on && y.h == null) Usta(y); } } foreach (Yer y in yerler) if (y.h != null && y.go.activeSelf && (y.p - ben).sqrMagnitude < 30 * 30) y.h.Pose(4, Time.time * 1.2f);
            // Bukalemun: eğilip durunca bir saniyede silikleşir
            bool dur = player.Crouched && player.SpeedKmh < .8f && player.Vehicle == null; durT = dur ? durT + dt : 0; float g = durT > 1 ? 1 - NHSiber.Get(NHStat.Gizlenme) : 1; NHSiber.Gorunurluk = Mathf.MoveTowards(NHSiber.Gorunurluk, g, dt * (g < NHSiber.Gorunurluk ? .8f : 3)); bool sil = NHSiber.Gorunurluk < .7f; if (sil != silik) { silik = sil; NHHud.Toast(sil ? "Bukalemun: duvarla bir oldun" : "Bukalemun çözüldü"); }
            Gece(); if (mesgul || player.Frozen) return;
            if (NHSiberTus.Guc) { NHSiberId i = NHSiber.Isletim; if (i == NHSiberId.Yok) NHHud.Toast("İşletim sistemin yok: bir Çipçi'ye uğra"); else if (NHSiber.GucAc()) { NHAudio.Play(NHAudio.Sfx.Arrive, .8f, i == NHSiberId.DeliDumrul ? .5f : 1.6f); Halka(ben + Vector3.up, i == NHSiberId.DeliDumrul); if (i == NHSiberId.CirakCip) hack.Doldur(); NHHud.Toast(i == NHSiberId.Poyraz ? "Poyraz esti" : i == NHSiberId.DeliDumrul ? "Dumrul damarı tuttu" : "Usta Eli: bellek doldu"); } }
            if (NHSiberTus.Kol && player.Vehicle == null && player.Ride == null && !player.Swimming) Kol();
        }
        private void Usta(Yer y) { Quaternion q = Quaternion.Euler(0, y.yaw, 0); y.h = NHModels.MakeHuman(y.c.variant, y.go.transform); y.h.transform.localPosition = new Vector3(-.25f, 0, -.2f); y.h.transform.localRotation = Quaternion.identity; NHSiberKisi k = y.h.GetComponent<NHSiberKisi>(); if (k != null) k.dokunulmaz = true; }
        private void Gece()
        {
            float g = NHSiber.Get(NHStat.GeceGorus) * NHAtmosphere.Night; bool on = hack.Tarama && g > .1f; if (gece == null) { if (!on) return; gece = new GameObject("Baykus").AddComponent<Light>(); gece.transform.SetParent(cam.transform, false); gece.type = LightType.Spot; gece.spotAngle = 110; gece.range = 45; gece.color = new Color(.65f, 1f, .8f); gece.shadows = LightShadows.None; } gece.enabled = on; if (on) gece.intensity = 260 * g;
        }

        // ------------------------------------------------------------ KOL DONANIMI
        private void Kol()
        {
            NHSiberId i = NHSiber.Yuvada(NHYuva.Kol); if (i == NHSiberId.Yok || kolBekle > 0 || cekT > 0) return; int k = NHSiber.Kademe(i); float g = NHSiber.YakinHasar; Vector3 p = player.WorldPos;
            switch (i)
            {
                case NHSiberId.Pehlivan: kolBekle = 1.1f; Vur(2.1f, .35f, 3 + 2 * g, 1); break;
                case NHSiberId.Yatagan: kolBekle = .9f; Vur(2.7f, .1f, 1.5f + g, 2 + k / 3); break;
                case NHSiberId.Lodos: kolBekle = 7 - .6f * k; Vur(8 + k, .72f, 6 + g, 8); foreach (NHVehicle v in NHVehicle.All) { Vector3 d = v.transform.position - p; if (v.Driven || d.sqrMagnitude > Kare(7 + k) || Vector3.Dot(d.normalized, Ileri) < .7f) continue; v.Blast(d.normalized * (4 + k) + Vector3.up * 2.5f); } NHAudio.Play(NHAudio.Sfx.Crash, .8f, .6f); Halka(p + Vector3.up + Ileri * 2, true); player.Kick(3); break;
                case NHSiberId.Olta: kolBekle = OltaAt(16 + 5 * k) ? 3.5f - .4f * k : .4f; break;
            }
        }
        private static float Kare(float x) => x * x; private Vector3 Ileri { get { Vector3 f = cam.transform.forward; f.y = 0; return f.normalized; } }
        /// <summary>Önündeki koni içindeki yetişkinleri yere serer; çocuklara dokunmaz.</summary>
        private void Vur(float menzil, float koni, float itme, int enCok)
        {
            Vector3 p = player.WorldPos, f = Ileri; int n = 0; NHAudio.Play(NHAudio.Sfx.Door, .6f, 1.5f); for (int i = NHSiberKisi.Aktif.Count - 1; i >= 0 && n < enCok; i--) { if (i >= NHSiberKisi.Aktif.Count) continue; NHSiberKisi k = NHSiberKisi.Aktif[i]; if (!k.Hedef) continue; Vector3 d = k.transform.position - p; if (Mathf.Abs(d.y) > 1.6f) continue; d.y = 0; float m = d.magnitude; if (m > menzil || m > .6f && Vector3.Dot(d / m, f) < koni || Physics.Linecast(p + Vector3.up * 1.3f, k.Gogus, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue; Devir(k, m > .1f ? d / m : f, itme); n++; }
            if (n > 0) { traffic.Scare(p); player.Kick(1.5f); NHAudio.Play(NHAudio.Sfx.Crash, .5f, 1.3f); }
        }
        /// <summary>NPC'yi ragdoll olarak düşürür. Sokak yayasında NHTraffic'in kendi yolu, mekândaki kişide aynı ragdoll kullanılır.</summary>
        public void Devir(NHSiberKisi k, Vector3 yon, float itme)
        {
            if (k == null || !k.Hedef) return; yon.y = 0; yon = yon.sqrMagnitude < .01f ? Vector3.forward : yon.normalized; Vector3 p = k.transform.position;
            if (k.savasci) { int n = Mathf.Clamp(Mathf.CeilToInt(itme * .5f), 1, 5); if (itme < 1) n = 40; for (int i = 0; i < n && k.isActiveAndEnabled; i++) NHLootFight.Hit(p + Vector3.up * .95f - yon * .5f, yon, 1.2f, 0, itme, out _); return; }   // canı ve zırhı var: yumruk hasar verir, Çarpıntı ile Hararet bitirir
            if (traffic.NearPed(p, .6f, out Transform t, out _) && t == k.transform) { traffic.HitPed(p + Vector3.up * .95f - yon * .25f, yon, .6f, itme, out _); return; }
            NHRagdoll.Spawn(k.variant, p + Vector3.up * .04f, k.transform.eulerAngles.y, new Vector3(yon.x, .25f, yon.z) * itme, transform); k.Gizle();
        }

        // ------------------------------------------------------------ OLTA
        private float cekT; private Vector3 ara, son, kanca; private bool ikinci; private Transform ip;
        private bool OltaAt(float menzil)
        {
            Vector3 o = cam.transform.position, f = cam.transform.forward; float geri = Vector3.Distance(o, player.transform.position + Vector3.up * 1.6f); if (!Physics.Raycast(o + f * geri, f, out RaycastHit h, menzil, ~(1 << 2), QueryTriggerInteraction.Ignore) || h.distance < 3) { NHHud.Toast("Olta bir yere takılmadı"); return false; }
            kanca = h.point; ikinci = false; if (h.normal.y > .6f) ara = son = h.point + Vector3.up * .15f; else { ara = h.point + h.normal * .7f; son = ara; if (Physics.Raycast(h.point - h.normal * .6f + Vector3.up * 3.2f, Vector3.down, out RaycastHit u, 3.1f, ~(1 << 2), QueryTriggerInteraction.Ignore) && u.normal.y > .6f && u.distance > .05f) { son = u.point + Vector3.up * .15f; ara.y = son.y + .3f; } else ara.y -= 1; }
            cekT = 2.5f; NHAudio.Play(NHAudio.Sfx.Door, .7f, 2f); if (ip == null) { NHMeshBuilder b = new NHMeshBuilder(); b.Box(NHMat.Neon, new Vector3(0, 0, .5f), new Vector3(.02f, .02f, 1), NHCol.Cyan, true); ip = b.ToObject("Misina", transform, false).transform; } return true;
        }
        private void Olta(float ut)
        {
            if (cekT <= 0) return; cekT -= ut; Vector3 p = player.transform.position, hedef = ikinci ? son : ara; bool bit = cekT <= 0 || player.Vehicle != null || player.Ride != null || player.Frozen;
            if (!bit) { Vector3 q = Vector3.MoveTowards(p, hedef, 21 * ut * Mathf.Max(.5f, Time.timeScale)); if ((q - hedef).sqrMagnitude < .02f) { if (ikinci || son == ara) bit = true; else ikinci = true; } if (Time.timeScale > 0) player.Warp(q, player.Yaw); }
            ip.gameObject.SetActive(!bit); if (bit) { cekT = 0; return; } Vector3 el = p + Vector3.up * 1.4f, d = kanca - el; ip.position = el; if (d.sqrMagnitude > .01f) ip.rotation = Quaternion.LookRotation(d); ip.localScale = new Vector3(1, 1, d.magnitude);
        }

        // ------------------------------------------------------------ HALKA (havuzdan ışık halkası)
        private readonly Transform[] halka = new Transform[8]; private readonly float[] halkaT = new float[8]; private int halkaNo;
        public void Halka(Vector3 p, bool sicak)
        {
            int i = (halkaNo++ & 3) + (sicak ? 4 : 0); if (halka[i] == null) { NHMeshBuilder b = new NHMeshBuilder(); foreach (int y in new[] { 1, -1 }) for (int k = 0; k < 28; k++) { float a = k * Mathf.PI / 14 * y, c = (k + 1) * Mathf.PI / 14 * y; Vector3 u = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), v = new Vector3(Mathf.Cos(c), 0, Mathf.Sin(c)); b.Quad(NHMat.Neon, u * .96f, u, v, v * .96f, sicak ? NHCol.Orange : NHCol.Cyan); } halka[i] = b.ToObject("Halka", transform, false).transform; }
            halka[i].position = p; halka[i].localScale = Vector3.one * .1f; halka[i].gameObject.SetActive(true); halkaT[i] = Time.time;
        }
        private void Halkalar() { for (int i = 0; i < halka.Length; i++) { if (halka[i] == null || !halka[i].gameObject.activeSelf) continue; float t = (Time.time - halkaT[i]) / .45f; if (t >= 1) halka[i].gameObject.SetActive(false); else halka[i].localScale = Vector3.one * Mathf.Lerp(.1f, 1.8f, 1 - (1 - t) * (1 - t)); } }
    }

    /// <summary>Direk üstü güvenlik kamerası: ağır ağır döner, Perde ile körleşir, Hararet ile bozulur. Gördüğünü polis ve görev sistemi sorar.</summary>
    public class NHSiberKamera : MonoBehaviour, INHSiberHedef
    {
        public static readonly List<NHSiberKamera> Hepsi = new List<NHSiberKamera>(); private static Mesh direk, kafa; private static Material[] direkM, kafaM; private static int sira;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { Hepsi.Clear(); direk = kafa = null; sira = 0; }
        private Transform bas; private float korT, bakT, yon; private Vector3 bakis; public string Ad { get; private set; } public NHHedefTur Tur => NHHedefTur.Kamera; public Vector3 Konum => bas.position; public bool Hedeflenir => bas != null && gameObject.activeInHierarchy;
        public bool Kor => Time.time < korT;
        public static NHSiberKamera Kur(Vector3 p, float yaw, string ad, Transform kok)
        {
            if (direk == null || direkM[0] != NHMaterials.Get(NHMat.Solid))
            {
                NHMeshBuilder b = new NHMeshBuilder(); b.Cylinder(NHMat.Solid, Vector3.zero, .06f, .045f, 3.6f, 8, NHCol.DarkGrey); b.Box(NHMat.Solid, new Vector3(0, 3.6f, .12f), new Vector3(.06f, .06f, .3f), NHCol.DarkGrey, true); direk = b.ToMesh("KameraDirek", out direkM);
                b = new NHMeshBuilder(); b.Box(NHMat.PaintMatte, new Vector3(0, 0, .08f), new Vector3(.13f, .12f, .32f), NHCol.LightGrey, true); b.Box(NHMat.Paint, new Vector3(0, 0, .245f), new Vector3(.09f, .08f, .02f), NHCol.Black, true); b.Box(NHMat.Neon, new Vector3(.045f, .045f, .25f), new Vector3(.018f, .018f, .02f), NHCol.Red, true); kafa = b.ToMesh("KameraKafa", out kafaM);
            }
            GameObject g = new GameObject("Kamera_" + ad); g.transform.SetParent(kok, false); p.y = NHWorld.HeightAt(p.x, p.z) + NHWorld.PadY; g.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); g.AddComponent<MeshFilter>().sharedMesh = direk; g.AddComponent<MeshRenderer>().sharedMaterials = direkM;
            NHSiberKamera k = g.AddComponent<NHSiberKamera>(); k.Ad = ad; k.yon = sira++ * 1.7f; k.bas = new GameObject("Kafa").transform; k.bas.SetParent(g.transform, false); k.bas.localPosition = new Vector3(0, 3.5f, .3f); k.bas.gameObject.AddComponent<MeshFilter>().sharedMesh = kafa; k.bas.gameObject.AddComponent<MeshRenderer>().sharedMaterials = kafaM; Hepsi.Add(k); NHSiberHack.Kaydet(k); return k;
        }
        private void OnDestroy() { Hepsi.Remove(this); NHSiberHack.Sil(this); }
        internal static void TickHepsi(Vector3 ben, float dt)
        {
            foreach (NHSiberKamera k in Hepsi)
            {
                bool on = (k.transform.position - ben).sqrMagnitude < 110 * 110; if (k.gameObject.activeSelf != on) k.gameObject.SetActive(on); if (!on) continue; Quaternion q = k.Kor ? k.transform.rotation * Quaternion.Euler(62, 0, 0) : k.bakT > Time.time ? Quaternion.LookRotation(k.bakis - k.bas.position) : k.transform.rotation * Quaternion.Euler(24, Mathf.Sin(Time.time * .35f + k.yon) * 55, 0); k.bas.rotation = Quaternion.RotateTowards(k.bas.rotation, q, 90 * dt);
            }
        }
        public bool HackAl(NHHack h, float sure)
        {
            switch (h) { case NHHack.Yoklama: return true; case NHHack.Perde: korT = Time.time + sure * 1.5f; return true; case NHHack.Hararet: korT = Time.time + sure * 12; return true; case NHHack.Pisst: bakT = Time.time + sure; bakis = transform.position + transform.right * (Random.value < .5f ? 8 : -8) + Vector3.up; return true; default: return false; }
        }
        public bool Gorur(Vector3 p) { if (Kor || !gameObject.activeInHierarchy) return false; p += Vector3.up * 1.2f; Vector3 d = p - bas.position; return d.sqrMagnitude < 20 * 20 && Vector3.Angle(d, bas.forward) < 34 && !Physics.Linecast(bas.position + bas.forward * .3f, p, ~(1 << 2), QueryTriggerInteraction.Ignore); }
        /// <summary>Oyuncunun ayak noktasını gören, kör olmayan ilk kamera; yoksa null. Bukalemun açıkken görmez.</summary>
        public static NHSiberKamera Goren(Vector3 p) { if (NHSiber.Gorunurluk < .5f) return null; foreach (NHSiberKamera k in Hepsi) if (k.Gorur(p)) return k; return null; }
    }
}
