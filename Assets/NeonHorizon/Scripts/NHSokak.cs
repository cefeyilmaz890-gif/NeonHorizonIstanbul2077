using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Sokağın canı: kediler, sahilde martılar, simitçi, midyeci, kestaneci ve mısırcı tezgâhları. Yerler tohumludur; aynı köşede hep aynı tezgâh durur.</summary>
    public class NHSokak : MonoBehaviour
    {
        private class Ev { public GameObject g; public Vector3 p; public long key; }
        private readonly List<Ev> evler = new List<Ev>(); public static int EvSay => me == null ? 0 : me.evler.Count; public static Vector3 EvYer => me == null || me.evler.Count == 0 ? Vector3.zero : me.evler[0].p;
        private class Kedi { public Transform t, kuyruk, kafa; public Transform[] bacak = new Transform[4]; public long key; public Vector3 p, ev, hedef; public float yaw, hiz, faz, sure, ses; public int hal, renk, sevgi; }   // 0 oturur 1 gezer 2 kaçar 3 peşinden gelir
        private class Tezgah { public GameObject g; public NHHumanoid s; public long key; public Vector3 p; public int tur; public Light l; public float t; }
        private class Marti { public Transform t, kl, kr; public float a, r, y, v, faz; }
        private static NHSokak me; private NHPlayer pl; private NHAtmosphere atmo; private readonly List<Kedi> kedi = new List<Kedi>(); private readonly List<Tezgah> tez = new List<Tezgah>(); private readonly List<Marti> marti = new List<Marti>(); private float tara, martiSes, martiVar; private Vector3 suYer; private Kedi yk; private Tezgah yt;
        private AudioClip miyav, mir, ciglik; private AudioSource[] ses; private int sesI; private static readonly string[] Ad = { "Simit al (60 TL)", "Midye dolma ye (150 TL)", "Kestane al (120 TL)", "Közde mısır al (90 TL)" }; private static readonly long[] Fiyat = { 60, 150, 120, 90 }; private static readonly float[] Can = { 12, 22, 16, 18 };
        private static readonly string[] Satici = { "simitçi", "midyeci", "kestaneci", "mısırcı" };
        private static readonly string[][] Laf = {
            new[] { "Simitçi: Tazecik, fırından yarım saat önce çıktı.", "Simitçi: Susamı bol, derdi az. Afiyet olsun.", "Simitçi: 2077 oldu, simidin deliği hâlâ aynı abi." },
            new[] { "Midyeci: Limonu bol sıktım, dur deme bana.", "Midyeci: Saymıyorum, sen söyle kaç tane yedin. Güven işi.", "Midyeci: Bunlar gerçek Boğaz midyesi, sentetik değil ha!" },
            new[] { "Kestaneci: Dikkat et, elini yakar.", "Kestaneci: Kışın bir bu, bir de battaniye.", "Kestaneci: Çatlat, üfle, ye. Usul budur." },
            new[] { "Mısırcı: Tuzu az mı koydum? Buyur, sen at.", "Mısırcı: Közde bu, tüpte değil. Kokusundan belli.", "Mısırcı: Ye ye, saha soğuk, enerji lazım." } };
        private static readonly string[] KediLaf = { "Mırıldanıyor. Sokağın sahibi seni onayladı.", "Sana göz kırptı. Bu, kedicede \"idare eder\" demek.", "Peşine takıldı. Artık bir mesainiz var.", "Karnını açtı ama sakın dokunma, tuzak o." };
        private AudioClip vapur, kasik, hav; private float vapurT = 25, havT = 15; /// <summary>Çay ısmarlanınca bardak sesi.</summary>
        /// <summary>Görev için kayıp kedi.</summary>
        public static GameObject GorevKedi(Vector3 p, float yaw, Transform kok) { if (me == null) return null; Kedi k = me.KediYap(p, Random.Range(0, 6), -1, yaw); k.t.SetParent(kok, false); k.t.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); return k.t.gameObject; }
        /// <summary>Sahiplenilmiş kediler: kayıtta "KEDI:renk:ad".</summary>
        public static List<(int renk, string ad)> Sahipli { get { List<(int, string)> l = new List<(int, string)>(); foreach (string s in NHSave.Gorevler) if (s.StartsWith("KEDI:")) { string[] q = s.Split(':'); if (q.Length > 2 && int.TryParse(q[1], out int r)) l.Add((r, q[2])); } return l; } }
        private static readonly string[] kediAd = { "Duman", "Zeytin", "Lodos", "Simit", "Pankek", "Sigorta", "Poyraz", "Kaptan", "Fişek", "Mırnav", "Tarçın", "Bulut" };
        private static void Sahiplen(Kedi k)
        {
            List<string> a = new List<string>(kediAd); foreach ((int, string ad) q in Sahipli) a.Remove(q.ad); List<(string, System.Action)> o = new List<(string, System.Action)>(); for (int i = 0; i < 3; i++) { string ad = a[Random.Range(0, a.Count)]; a.Remove(ad); o.Add(("Adı " + ad + " olsun, eve gelsin", () => { NHSave.GorevBit("KEDI:" + k.renk + ":" + ad); me.Cal(me.mir, k.p, .9f, 1); me.kedi.Remove(k); if (k.t != null) Destroy(k.t.gameObject, .2f); NHHud.Toast(ad + " eve yerleşti. Anahtarı ondan alacaksın artık."); })); } o.Add(("Sokağında mutlu, kalsın", null)); NHSocial.Sor("Kedi", "Bacağına dolanıyor ve bırakmıyor. Galiba seni seçti. Sahiplenmek ister misin?", o.ToArray());
        }
        public static GameObject EvKedi(Vector3 p, float yaw, Transform kok, int renk) { if (me == null) return null; Kedi k = me.KediYap(p, renk, -1, yaw); k.t.SetParent(kok, true); k.t.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); return k.t.gameObject; }
        public static void Mirla(Vector3 p) { if (me != null) me.Cal(me.mir, p, .9f, 1); }
        public static void Miyavla(Vector3 p) { if (me != null && me.miyav != null) me.Cal(me.miyav, p, 1, Random.Range(1.05f, 1.2f)); }
        public static void Cay(Vector3 p) { if (me != null) me.Cal(me.kasik, p, .8f, Random.Range(.96f, 1.05f)); }
        public static int KediSay => me == null ? 0 : me.kedi.Count; public static int TezgahSay => me == null ? 0 : me.tez.Count; public static int MartiSay => me == null || me.martiVar <= 0 ? 0 : me.marti.Count;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;
        public static NHSokak Kur(Transform kok, NHPlayer p, NHAtmosphere a)
        {
            GameObject g = new GameObject("Sokak_Hayati"); g.transform.SetParent(kok, false); NHSokak s = g.AddComponent<NHSokak>(); me = s; s.pl = p; s.atmo = a; AudioClip C(string n, float[] d) { AudioClip c = AudioClip.Create(n, d.Length, 1, NHSynth.SR, false); c.SetData(d, 0); return c; } s.miyav = C("Miyav", NHSynth.Miyav()); s.mir = C("Mir", NHSynth.Mir()); s.ciglik = C("Marti", NHSynth.Marti()); s.vapur = C("Vapur", NHSynth.Vapur()); s.kasik = C("Kasik", NHSynth.Kasik()); s.hav = C("Kopek", NHSynth.Hav()); s.ses = new AudioSource[4];
            for (int k = 0; k < 4; k++) { AudioSource q = new GameObject("Ses" + k).AddComponent<AudioSource>(); q.transform.SetParent(g.transform, false); q.spatialBlend = 1; q.minDistance = 3; q.maxDistance = 70; q.rolloffMode = AudioRolloffMode.Linear; q.playOnAwake = false; s.ses[k] = q; } return s;
        }
        private void OnDestroy() { if (me == this) me = null; foreach (AudioClip c in new[] { miyav, mir, ciglik }) if (c != null) Destroy(c); }
        private void Cal(AudioClip c, Vector3 p, float v, float ton) { AudioSource q = ses[sesI++ % 4]; q.transform.position = p; q.pitch = ton; q.PlayOneShot(c, v * NHSettings.Sfx * NHSettings.Master); }

        // ------------------------------------------------------------ YERLEŞİM
        private static bool Kaldirim(float x, float z, int tohum, float dis, out Vector3 p, out Vector3 d)
        {
            p = d = Vector3.zero; NHWorld.Edge e = NHWorld.Nearest(x, z, 45, 0x1C, out _, out float s); if (e == null || e.bridge || e.link || e.Walk < 1.5f || e.len - e.ta - e.tb < 16) return false; s = Mathf.Clamp(s, e.ta + 7, e.len - e.tb - 7); Vector3 c = e.At(s, out d); d.y = 0; d.Normalize(); float yan = (tohum & 1) == 0 ? 1 : -1; Vector3 n = new Vector3(d.z, 0, -d.x) * yan; p = c + n * (e.w * .5f + e.Walk * dis); d = -n;
            if (NHChunkData.InBld(p.x, p.z, .5f)) return false; p.y = NHWorld.HeightAt(p.x, p.z) + NHWorld.PadY; return p.y > .3f;
        }
        private void Tara()
        {
            Vector3 c = pl.WorldPos; for (int k = kedi.Count - 1; k >= 0; k--) if ((kedi[k].p - c).sqrMagnitude > 85 * 85) { Destroy(kedi[k].t.gameObject); kedi.RemoveAt(k); } for (int k = evler.Count - 1; k >= 0; k--) if ((evler[k].p - c).sqrMagnitude > 125 * 125) { Destroy(evler[k].g); evler.RemoveAt(k); } for (int k = tez.Count - 1; k >= 0; k--) if ((tez[k].p - c).sqrMagnitude > 150 * 150) { Destroy(tez[k].g); tez.RemoveAt(k); }
            if (pl.Vehicle == null || pl.Vehicle.Speed < 14)
            {
                if (evler.Count < 5) { const float H = 85; int cx = Mathf.FloorToInt(c.x / H), cz = Mathf.FloorToInt(c.z / H); for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { NHRng r = NHRng.At(cx + i, cz + j, 1907); if (!r.Chance(.72f)) continue; long key = (long)(cx + i) << 32 ^ (uint)(cz + j); if (evler.Exists(q => q.key == key)) continue; int tur = r.Int(0, 12); Vector3 p = Vector3.zero, d = p; bool ok = false; for (int n = 0; n < 4 && !ok; n++) ok = Kaldirim((cx + i + r.Value) * H, (cz + j + r.Value) * H, tur + n, .82f, out p, out d); if (!ok) continue; float u = (p - c).magnitude; if (u > 95 || u < 11 || tez.Exists(q => (q.p - p).sqrMagnitude < 16) || evler.Exists(q => (q.p - p).sqrMagnitude < 900)) continue; evler.Add(EvYap(p, d, tur, key)); Vector3 yan = new Vector3(d.z, 0, -d.x); int ks = r.Int(2, 4); for (int n = 0; n < ks && kedi.Count < 18; n++) kedi.Add(KediYap(p + yan * ((n - (ks - 1) * .5f) * .75f) + d * r.Range(.55f, .8f), r.Int(0, 6), key * 8 + n + 5000000000000000L, r.Range(0, 360))); return; } }
                if (kedi.Count < 18) { int yeniKedi = 0; const float H = 26; int cx = Mathf.FloorToInt(c.x / H), cz = Mathf.FloorToInt(c.z / H); for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) { NHRng r = NHRng.At(cx + i, cz + j, 811); if (!r.Chance(.5f)) continue; long key = (long)(cx + i) << 32 ^ (uint)(cz + j); if (kedi.Exists(q => q.key == key)) continue; float x = (cx + i + r.Value) * H, z = (cz + j + r.Value) * H; int renk = r.Int(0, 6); if (!Kaldirim(x, z, renk, .86f, out Vector3 p, out _) && !Kaldirim(x, z, renk + 1, .8f, out p, out _)) continue; float u = (p - c).magnitude; if (u > 70 || u < 9 || kedi.Exists(q => (q.p - p).sqrMagnitude < 16)) continue; kedi.Add(KediYap(p, renk, key, r.Range(0, 360))); if (++yeniKedi >= 2) return; } }
                if (tez.Count < 3) { const float H = 130; int cx = Mathf.FloorToInt(c.x / H), cz = Mathf.FloorToInt(c.z / H); for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { NHRng r = NHRng.At(cx + i, cz + j, 577); if (!r.Chance(.8f)) continue; long key = (long)(cx + i) << 32 ^ (uint)(cz + j); if (tez.Exists(q => q.key == key)) continue; int tur = r.Int(0, 4), yan = r.Int(0, 2), adam = r.Int(0, 40); Vector3 p = Vector3.zero, d = p; bool ok = false; for (int n = 0; n < 6 && !ok; n++) ok = Kaldirim((cx + i + r.Value) * H, (cz + j + r.Value) * H, yan + n, .42f, out p, out d); if (!ok) continue; float u = (p - c).magnitude; if (u > 110 || u < 16 || tez.Exists(q => (q.p - p).sqrMagnitude < 35 * 35)) continue; tez.Add(TezgahYap(p, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, tur, adam, key)); return; } }
            }
            martiVar = 0; for (int k = 0; k < 12 && martiVar == 0; k++) { float a = k * .5236f; foreach (float u in new[] { 45f, 100f }) { float x = c.x + Mathf.Cos(a) * u, z = c.z + Mathf.Sin(a) * u; if (NHWorld.IsWater(x, z)) { martiVar = 1; if (suYer == Vector3.zero || (suYer - c).sqrMagnitude > 140 * 140) suYer = new Vector3(x, 0, z); break; } } } if (martiVar > 0 && marti.Count == 0) for (int k = 0; k < 11; k++) marti.Add(MartiYap(k));
        }

        // ------------------------------------------------------------ MODELLER
        /// <summary>Mahallelinin yaptığı ahşap kedi evi: bir, iki ya da üç gözlü, eğik çatılı, önünde mama ve su kabı.</summary>
        private Ev EvYap(Vector3 p, Vector3 d, int tur, long key)
        {
            NHMeshBuilder m = new NHMeshBuilder(); int goz = 1 + tur % 3; float w = .5f, W = goz * w + .06f, h = .42f, D = .5f; NHCol[] boya = { NHCol.Teal, NHCol.Yellow, NHCol.Red, NHCol.Wood, NHCol.Blue, NHCol.Orange }; NHCol a = boya[tur / 2 % 6], cati = tur % 2 == 0 ? NHCol.Brick : NHCol.WoodDark; Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            foreach (float x in new[] { -W * .5f + .06f, W * .5f - .06f }) foreach (float z in new[] { -D * .4f, D * .4f }) m.Box(NHMat.Solid, V(x, .05f, z), V(.06f, .1f, .06f), NHCol.WoodDark, true); m.Box(NHMat.Solid, V(0, .12f, .04f), V(W + .06f, .04f, D + .2f), NHCol.WoodDark, true); m.Box(NHMat.Solid, V(0, .14f + h * .5f, 0), V(W, h, D), a, true);
            for (int k = 0; k < goz; k++) { float x = (k - (goz - 1) * .5f) * w; m.Ellipsoid(NHMat.Solid, V(x, .14f + .19f, D * .5f), V(.135f, .15f, .012f), 16, 6, NHCol.White); m.Ellipsoid(NHMat.Solid, V(x, .14f + .19f, D * .5f + .004f), V(.112f, .127f, .012f), 16, 6, NHCol.Black); m.Box(NHMat.Solid, V(x, .155f, D * .5f + .05f), V(.24f, .025f, .1f), NHCol.Cream, true); }
            for (int k = 1; k < goz; k++) m.Box(NHMat.Solid, V((k - goz * .5f) * w, .14f + h * .5f, D * .5f + .006f), V(.035f, h, .02f), NHCol.WoodDark, true);
            m.Set(Matrix4x4.TRS(V(0, .14f + h + .05f, .02f), Quaternion.Euler(11, 0, 0), Vector3.one)); m.Box(NHMat.Solid, Vector3.zero, V(W + .16f, .035f, D + .2f), cati, true); for (int k = 0; k < 4; k++) m.Box(NHMat.Solid, V(0, .022f, -.27f + k * .18f), V(W + .165f, .014f, .02f), NHCol.WoodDark, true); m.Reset();
            for (int k = 0; k < 2; k++) { float x = W * .5f + .16f + k * .19f, z = D * .5f - .02f; m.Cylinder(NHMat.Paint, V(x, 0, z), .085f, .07f, .05f, 14, k == 0 ? NHCol.Chrome : a); m.Ellipsoid(k == 0 ? NHMat.Paint : NHMat.Solid, V(x, .048f, z), V(.066f, k == 0 ? .003f : .016f, .066f), 12, 5, k == 0 ? NHCol.Cyan : NHCol.Rust); }
            GameObject g = m.ToObject("KediEvi", transform); g.transform.SetPositionAndRotation(p, Quaternion.LookRotation(d)); BoxCollider c = g.AddComponent<BoxCollider>(); c.center = V(0, .35f, 0); c.size = V(W, .7f, D); return new Ev { g = g, p = p, key = key };
        }
        private readonly Dictionary<int, GameObject> kediKalip = new Dictionary<int, GameObject>();
        /// <summary>Her rengin kedisi bir kez kurulur, sonrakiler kopyadır (yedi ağ yeniden üretilmez).</summary>
        private Kedi KediYap(Vector3 p, int renk, long key, float yaw)
        {
            if (kediKalip.TryGetValue(renk, out GameObject kal) && kal != null)
            {
                Kedi y = new Kedi { renk = renk, key = key, p = p, ev = p, yaw = yaw, sure = Random.Range(2f, 9f) }; GameObject yg = Instantiate(kal, transform, false); yg.name = "Kedi"; y.t = yg.transform; int n = 0;
                foreach (Transform c in y.t) if (c.name == "Bacak") y.bacak[n++] = c; else if (c.name == "Kafa") y.kafa = c; else if (c.name == "Kuyruk") y.kuyruk = c; yg.SetActive(true); return y;
            }
            Kedi ilk = KediKur(p, renk, key, yaw); GameObject sablon = Instantiate(ilk.t.gameObject, transform, false); sablon.name = "KediKalip"; sablon.SetActive(false); kediKalip[renk] = sablon; return ilk;
        }
        private Kedi KediKur(Vector3 p, int renk, long key, float yaw)
        {
            NHCol a = renk == 0 ? NHCol.Orange : renk == 1 ? NHCol.Grey : renk == 2 ? NHCol.Black : renk == 3 ? NHCol.Cream : renk == 4 ? NHCol.Rust : NHCol.LightGrey, b = renk == 2 ? NHCol.Black : NHCol.White; Kedi k = new Kedi { renk = renk, key = key, p = p, ev = p, yaw = yaw, sure = Random.Range(2f, 9f) }; NHMeshBuilder m = new NHMeshBuilder();
            m.Ellipsoid(NHMat.Solid, new Vector3(0, .20f, -.03f), new Vector3(.072f, .078f, .17f), 10, 7, a); m.Ellipsoid(NHMat.Solid, new Vector3(0, .205f, .11f), new Vector3(.062f, .078f, .08f), 10, 6, b); m.Ellipsoid(NHMat.Solid, new Vector3(0, .255f, .165f), new Vector3(.04f, .055f, .055f), 8, 5, a); GameObject g = m.ToObject("Kedi", transform); k.t = g.transform;
            m = new NHMeshBuilder(); m.Ellipsoid(NHMat.Solid, Vector3.zero, new Vector3(.056f, .050f, .055f), 10, 7, a); m.Ellipsoid(NHMat.Solid, new Vector3(0, -.014f, .042f), new Vector3(.030f, .022f, .026f), 8, 5, b); m.Ellipsoid(NHMat.Solid, new Vector3(0, -.004f, .066f), new Vector3(.008f, .006f, .006f), 6, 4, NHCol.Pink); foreach (float s in new[] { -1f, 1f }) { m.Cylinder(NHMat.Solid, new Vector3(s * .032f, .034f, -.002f), .021f, .002f, .05f, 5, a); m.Ellipsoid(NHMat.Solid, new Vector3(s * .024f, .010f, .046f), new Vector3(.011f, .012f, .007f), 6, 4, NHCol.Lime); m.Ellipsoid(NHMat.Solid, new Vector3(s * .024f, .010f, .052f), new Vector3(.003f, .009f, .003f), 5, 4, NHCol.Black); } k.kafa = m.ToObject("Kafa", k.t).transform; k.kafa.localPosition = new Vector3(0, .31f, .20f);
            for (int i = 0; i < 4; i++) { m = new NHMeshBuilder(); m.Cylinder(NHMat.Solid, new Vector3(0, -.17f, 0), .013f, .021f, .17f, 6, a); m.Ellipsoid(NHMat.Solid, new Vector3(0, -.165f, .012f), new Vector3(.017f, .013f, .025f), 6, 4, b); k.bacak[i] = m.ToObject("Bacak", k.t).transform; k.bacak[i].localPosition = new Vector3(i % 2 == 0 ? -.04f : .04f, .175f, i < 2 ? .11f : -.13f); }
            m = new NHMeshBuilder(); Vector3 q = Vector3.zero; for (int i = 0; i < 6; i++) { Vector3 w = q + new Vector3(0, .012f + i * .009f, -.045f + i * .004f); m.Beam(NHMat.Solid, q, w, .024f - i * .0018f, i == 5 ? b : a); q = w; } k.kuyruk = m.ToObject("Kuyruk", k.t).transform; k.kuyruk.localPosition = new Vector3(0, .235f, -.18f); NHModels.UzaktaKapat(k.t.gameObject, .008f); return k;
        }
        private Marti MartiYap(int i)
        {
            NHMeshBuilder m = new NHMeshBuilder(); m.Ellipsoid(NHMat.Solid, Vector3.zero, new Vector3(.075f, .075f, .22f), 8, 6, NHCol.White); m.Ellipsoid(NHMat.Solid, new Vector3(0, .045f, .20f), new Vector3(.05f, .05f, .06f), 8, 5, NHCol.White); m.Cylinder(NHMat.Solid, new Vector3(0, .03f, .27f), .012f, .012f, .03f, 5, NHCol.Yellow); m.Box(NHMat.Solid, new Vector3(0, .01f, -.26f), new Vector3(.13f, .012f, .14f), NHCol.White, true); Marti k = new Marti { t = m.ToObject("Marti", transform).transform, a = i * .57f, r = Random.Range(9f, 30f), y = Random.Range(7f, 17f), v = Random.Range(6f, 9f), faz = i * 1.7f };
            foreach (int s in new[] { -1, 1 }) { m = new NHMeshBuilder(); m.Box(NHMat.Solid, new Vector3(s * .17f, 0, 0), new Vector3(.34f, .014f, .16f), NHCol.LightGrey, true); m.Box(NHMat.Solid, new Vector3(s * .43f, .01f, -.02f), new Vector3(.2f, .012f, .12f), NHCol.LightGrey, true); m.Box(NHMat.Solid, new Vector3(s * .57f, .012f, -.03f), new Vector3(.1f, .012f, .08f), NHCol.Black, true); Transform t = m.ToObject("Kanat", k.t).transform; t.localPosition = new Vector3(s * .05f, .03f, .02f); if (s < 0) k.kl = t; else k.kr = t; } return k;
        }
        private Tezgah TezgahYap(Vector3 p, float yaw, int tur, int adam, long key)
        {
            NHMeshBuilder m = new NHMeshBuilder(); void B(float x, float y, float z, float w, float h, float d, NHCol c, NHMat t = NHMat.Solid) => m.Box(t, new Vector3(x, y, z), new Vector3(w, h, d), c, true); NHRng r = new NHRng((int)key ^ 77); NHCol govde = tur == 0 ? NHCol.Red : tur == 1 ? NHCol.Navy : tur == 2 ? NHCol.DarkGrey : NHCol.Green;
            if (tur != 1) { B(0, .62f, 0, 1.4f, .62f, .66f, govde); B(0, .60f, .335f, 1.3f, .16f, .012f, NHCol.Yellow); B(0, .95f, 0, 1.5f, .05f, .76f, NHCol.Chrome, NHMat.PaintChrome); foreach (float s in new[] { -1f, 1f }) { m.Set(Matrix4x4.TRS(new Vector3(s * .74f, .30f, 0), Quaternion.Euler(0, 0, 90), Vector3.one)); m.Cylinder(NHMat.Solid, new Vector3(0, -.03f, 0), .30f, .30f, .06f, 18, NHCol.Rubber); m.Cylinder(NHMat.Solid, new Vector3(0, -.036f, 0), .22f, .22f, .072f, 14, NHCol.Cream); m.Reset(); } for (int k = 0; k < 4; k++) B(k % 2 == 0 ? -.68f : .68f, 1.5f, k < 2 ? -.33f : .33f, .035f, 1.1f, .035f, NHCol.Chrome, NHMat.PaintChrome); for (int k = 0; k < 8; k++) { m.Set(Matrix4x4.TRS(new Vector3(-.735f + k * .21f, 2.1f, 0), Quaternion.identity, Vector3.one)); B(0, 0, 0, .21f, .05f, 1.15f, k % 2 == 0 ? govde : NHCol.White); B(0, -.09f, .57f, .21f, .15f, .02f, k % 2 == 0 ? govde : NHCol.White); m.Reset(); } }
            if (tur == 0) { B(0, 1.32f, 0, 1.32f, .02f, .6f, NHCol.WoodDark); B(0, 1.66f, 0, 1.32f, .02f, .6f, NHCol.WoodDark); for (int kat = 0; kat < 3; kat++) for (int k = 0; k < 14; k++) { Vector3 c = new Vector3(-.55f + k % 7 * .185f, .99f + kat * .34f + k / 7 * .0f, k < 7 ? .14f : -.12f); for (int n = 0; n < 3; n++) { Vector3 o = c + new Vector3(r.Range(-.012f, .012f), n * .042f, 0); Vector3 on = o + Vector3.right * .066f; for (int e = 1; e <= 9; e++) { float a = e * .698f; Vector3 y = o + new Vector3(Mathf.Cos(a) * .066f, 0, Mathf.Sin(a) * .066f); m.Beam(NHMat.Solid, on, y, .034f, e % 3 == 0 ? NHCol.Wood : NHCol.Rust); on = y; } } } }
            if (tur == 1) { B(0, .42f, 0, .5f, .84f, .5f, NHCol.WoodDark); m.Cylinder(NHMat.PaintChrome, new Vector3(0, .85f, 0), .62f, .66f, .07f, 22, NHCol.Chrome); for (int k = 0; k < 90; k++) { float q = Mathf.Sqrt(r.Value) * .56f, a = r.Range(0, 6.28f); m.Set(new Vector3(Mathf.Cos(a) * q, .94f + (.56f - q) * .16f, Mathf.Sin(a) * q), r.Range(0, 360)); m.Ellipsoid(NHMat.PaintMatte, Vector3.zero, new Vector3(.028f, .017f, .05f), 6, 4, k % 5 == 0 ? NHCol.Orange : NHCol.Black); m.Reset(); } for (int k = 0; k < 7; k++) m.Ellipsoid(NHMat.Solid, new Vector3(.42f + r.Range(-.08f, .08f), .98f, r.Range(-.2f, .2f)), new Vector3(.034f, .03f, .042f), 7, 5, NHCol.Yellow); }
            if (tur == 2) { m.Cylinder(NHMat.Solid, new Vector3(0, .97f, 0), .42f, .46f, .16f, 18, NHCol.Black); m.Cylinder(NHMat.Neon, new Vector3(0, 1.10f, 0), .40f, .40f, .012f, 18, NHCol.Orange); for (int k = 0; k < 46; k++) { float q = Mathf.Sqrt(r.Value) * .38f, a = r.Range(0, 6.28f); m.Ellipsoid(NHMat.Solid, new Vector3(Mathf.Cos(a) * q, 1.135f, Mathf.Sin(a) * q), new Vector3(.030f, .022f, .026f), 6, 4, k % 4 == 0 ? NHCol.Cream : NHCol.WoodDark); } }
            if (tur == 3) { B(0, 1.0f, 0, 1.1f, .06f, .5f, NHCol.Black); B(0, 1.04f, 0, 1.0f, .012f, .42f, NHCol.Orange, NHMat.Neon); for (int k = 0; k < 9; k++) { m.Set(Matrix4x4.TRS(new Vector3(-.46f + k * .115f, 1.075f, -.13f), Quaternion.Euler(90, 0, 0), Vector3.one)); m.Cylinder(NHMat.Solid, Vector3.zero, .030f, .018f, .25f, 8, k % 3 == 0 ? NHCol.Amber : NHCol.Yellow); m.Reset(); } }
            Tezgah t = new Tezgah { g = m.ToObject("Tezgah", transform), key = key, p = p, tur = tur }; t.g.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); BoxCollider bc = t.g.AddComponent<BoxCollider>(); bc.center = new Vector3(0, .6f, 0); bc.size = new Vector3(1.4f, 1.2f, .7f);
            t.s = NHModels.MakeHuman(NHModels.Street(adam), t.g.transform); t.s.transform.localPosition = new Vector3(0, 0, -.75f); t.s.transform.localRotation = Quaternion.identity; GameObject l = new GameObject("Lamba"); l.transform.SetParent(t.g.transform, false); l.transform.localPosition = new Vector3(0, tur == 1 ? 2.1f : 1.95f, .25f); t.l = l.AddComponent<Light>(); t.l.type = LightType.Point; t.l.range = 7; t.l.color = new Color(1, .72f, .4f); t.l.shadows = LightShadows.None; return t;
        }

        // ------------------------------------------------------------ E TUŞU
        public static bool Yakin(Vector3 p, out string s)
        {
            s = ""; if (me == null) return false; me.yt = null; me.yk = null; foreach (Tezgah t in me.tez) if ((t.p - p).sqrMagnitude < 2.2f * 2.2f) { me.yt = t; s = "[E] " + Ad[t.tur]; return true; } foreach (Kedi k in me.kedi) if (k.hal != 2 && k.hal != 3 && (k.p - p).sqrMagnitude < 1.7f * 1.7f) { me.yk = k; s = "[E] Kediyi sev"; return true; } return false;
        }
        public static void Kullan()
        {
            if (me == null) return; if (me.yt != null) { int t = me.yt.tur; if (!NHSave.Pay(Fiyat[t])) return; NHLootFight.Heal(Can[t], 0, true); NHSave.Rep(NHWorld.DistrictAt(me.yt.p.x, me.yt.p.z), 1); { string ms = Random.value < .75f ? NHMetin.Sec("tezgah", Satici[t]) : null; NHHud.Toast(ms != null ? char.ToUpper(Satici[t][0]) + Satici[t].Substring(1) + ": " + ms : Laf[t][Random.Range(0, Laf[t].Length)]); } }
            else if (me.yk != null) { Kedi k = me.yk; k.hal = 3; k.sure = 25; if (++k.sevgi >= 2 && Sahipli.Count < 3 && k.key >= 0) { Sahiplen(k); return; } me.Cal(me.mir, k.p, .9f, 1); NHHud.Toast(KediLaf[Random.Range(0, KediLaf.Length)]); NHSave.Rep(NHWorld.DistrictAt(k.p.x, k.p.z), 1); }
        }

        // ------------------------------------------------------------ HAREKET
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Marti");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (pl == null || dt <= 0) return; if ((tara -= dt) <= 0) { tara = .45f; Tara(); } Vector3 c = pl.WorldPos; float gece = NHAtmosphere.Night, T = Time.time;
            foreach (Tezgah t in tez) { t.t += dt; t.s.Pose(4, t.t); t.l.intensity = 2.6f * gece; }
            foreach (Kedi k in kedi)
            {
                k.sure -= dt; Vector3 u = k.p - c; u.y = 0; float d = u.magnitude, tehdit = pl.Vehicle != null ? 9 : pl.SpeedKmh > 15 ? 5 : 0; if (k.hal != 2 && k.hal != 3 && d < tehdit) { k.hal = 2; k.sure = 2.6f; k.hedef = k.p + u.normalized * 14; if (Random.value < .5f) Cal(miyav, k.p, .7f, Random.Range(1.1f, 1.3f)); }
                if (k.sure <= 0) { if (k.hal == 0) { k.hal = 1; k.sure = Random.Range(3f, 7f); float a = Random.Range(0, 6.28f); k.hedef = k.ev + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Random.Range(1f, 5f); } else { k.hal = 0; k.ev = k.p; k.sure = Random.Range(5f, 16f); if (d < 18 && Random.value < .5f) Cal(miyav, k.p, .55f, Random.Range(.9f, 1.15f)); } }
                float hv = k.hal == 1 ? .8f : k.hal == 2 ? 6.5f : k.hal == 3 && d > 1.6f ? Mathf.Min(5, d * .9f) : 0; if (k.hal == 3) k.hedef = c; Vector3 g = k.hedef - k.p; g.y = 0; if (g.magnitude < .3f) hv = 0; k.hiz = Mathf.MoveTowards(k.hiz, hv, dt * 14);
                if (k.hiz > .05f) { Vector3 n = k.p + g.normalized * (k.hiz * dt); if (NHChunkData.InBld(n.x, n.z, .25f)) { k.hiz = 0; if (k.hal != 3) k.sure = Mathf.Min(k.sure, .1f); } else { k.p = n; k.p.y = NHWorld.SurfaceY(n.x, n.z); } k.yaw = Mathf.MoveTowardsAngle(k.yaw, Mathf.Atan2(g.x, g.z) * Mathf.Rad2Deg, 540 * dt); }
                bool otur = k.hiz < .05f && k.hal != 1; float eg = Mathf.MoveTowardsAngle(k.t.localEulerAngles.x, otur ? -24 : 0, 90 * dt); k.t.SetPositionAndRotation(k.p + Vector3.down * (Mathf.Abs(Mathf.DeltaAngle(0, eg)) / 24 * .045f), Quaternion.Euler(eg, k.yaw, 0)); k.faz += k.hiz * dt * (k.hiz > 3 ? 7 : 13); float gen = Mathf.Clamp01(k.hiz) * (k.hiz > 3 ? 48 : 26);
                for (int i = 0; i < 4; i++) k.bacak[i].localRotation = Quaternion.Euler(otur ? (i < 2 ? 24 : -62) : Mathf.Sin(k.faz + (k.hiz > 3 ? (i < 2 ? 0 : 2.4f) : i == 0 || i == 3 ? 0 : Mathf.PI)) * gen, 0, 0); k.kuyruk.localRotation = Quaternion.Euler(otur ? 35 : -28, Mathf.Sin(T * 1.8f + k.ev.x) * 22, 0); float bak = d < 9 && k.hal != 2 ? Mathf.Clamp(Mathf.DeltaAngle(k.yaw, Mathf.Atan2(-u.x, -u.z) * Mathf.Rad2Deg), -70, 70) : Mathf.Sin(T * .5f + k.ev.z) * 25; k.kafa.localRotation = Quaternion.Slerp(k.kafa.localRotation, Quaternion.Euler(otur ? 18 : 0, bak, 0), dt * 5);
            }
            if ((vapurT -= dt) <= 0) { vapurT = Random.Range(60f, 150f); if (martiVar > 0) { float q = Random.Range(0, 6.28f); Cal(vapur, pl.WorldPos + new Vector3(Mathf.Cos(q), 0, Mathf.Sin(q)) * 30, .55f, Random.Range(.92f, 1.05f)); } }
            if ((havT -= dt) <= 0) { havT = Random.Range(25f, 80f); if (gece > .7f) { float q = Random.Range(0, 6.28f); Cal(hav, pl.WorldPos + new Vector3(Mathf.Cos(q), 0, Mathf.Sin(q)) * 34, .5f, Random.Range(.8f, 1.15f)); } }
            bool gor = martiVar > 0 && gece < .8f; foreach (Marti m in marti)
            {
                if (m.t.gameObject.activeSelf != gor) m.t.gameObject.SetActive(gor); if (!gor) continue; m.a += m.v / m.r * dt; float suz = Mathf.PerlinNoise(T * .25f, m.faz), cir = suz > .5f ? Mathf.Sin(T * 9 + m.faz) * 32 : 7 + Mathf.Sin(T * 1.3f + m.faz) * 3; Vector3 p = suYer + new Vector3(Mathf.Cos(m.a) * m.r, m.y + Mathf.Sin(T * .4f + m.faz) * 2.5f, Mathf.Sin(m.a) * m.r); m.t.SetPositionAndRotation(p, Quaternion.Euler(0, -m.a * Mathf.Rad2Deg, 14 + 160f / m.r)); m.kl.localRotation = Quaternion.Euler(0, 0, -cir); m.kr.localRotation = Quaternion.Euler(0, 0, cir);
            }
            if (gor && marti.Count > 0 && (martiSes -= dt) <= 0) { martiSes = Random.Range(3f, 11f); Marti m = marti[Random.Range(0, marti.Count)]; Cal(ciglik, m.t.position, .8f, Random.Range(.9f, 1.12f)); }
        }
    }
}
