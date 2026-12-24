using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Hacklerin görünen ve duyulan yüzü: bilekten hedefe akan veri bağı, isabet patlaması, hedefin başında dönen simge, gövdeyi tarayan halka, kısa tepki sözü ve her hacke özel ses.</summary>
    public class NHSiberEfekt : MonoBehaviour
    {
        // 7x7 simgeler, NHHack sırasıyla; menü ve dünyadaki işaret aynı deseni kullanır
        private static readonly string[] Desen =
        {
            "..###.. .#...#. #..#..# #.###.# #..#..# .#...#. ..###..", "...#... .###..# .###.#. .###.#. .###.#. #####.# ..#....", "....... .###..# #.####. ####### #.####. .###..# .......", "....... #.....# .#...#. ..###.. #.###.# .#...#. .......", "....... ######. #####.# ###..#. ##.#... ##..... .......", ".###... .###... .###... .###... .#####. .###### #######", ".##.##. ####### ##.#### #.#.#.# .###.#. ..###.. ...#...", "...#... ..##... .###.#. .#####. ####### ###.### .##.##.", "#...... ##..... ######. ####### ######. ##...#. #....#.", "..##### ..#...# ..#...# ..#...# ###.### ###.### .#...#.", ".###... #...#.. #...### #...#.. .###### ....#.# .......", ".#####. .#.#.#. .#####. .#...#. .#####. .#.#.#. .#####."
        };
        private static readonly NHCol[] Renk = { NHCol.Cyan, NHCol.Amber, NHCol.Violet, NHCol.Magenta, NHCol.Orange, NHCol.LightGrey, NHCol.Red, NHCol.Orange, NHCol.Magenta, NHCol.Lime, NHCol.Amber, NHCol.Green };
        private static readonly Color[] Boya = { new Color(.1f, .9f, 1), new Color(1, .8f, .25f), new Color(.68f, .45f, 1), new Color(1, .25f, .75f), new Color(1, .6f, .2f), new Color(.8f, .85f, .92f), new Color(1, .22f, .25f), new Color(1, .45f, .12f), new Color(1, .35f, .8f), new Color(.65f, 1, .3f), new Color(1, .82f, .35f), new Color(.25f, 1, .5f) };
        public static Color Ton(NHHack h) => Boya[(int)h];
        // Kısa melodi (Hz); her hack kulaktan da tanınsın
        private static readonly float[][] Ezgi = { new[] { 880f, 1320 }, new[] { 1400f, 1050, 1400 }, new[] { 660f, 590, 520, 440 }, new[] { 520f, 390, 260 }, new[] { 300f, 300, 220 }, new[] { 180f, 140, 95 }, new[] { 95f, 0, 95, 0, 70 }, new[] { 400f, 600, 900, 1350 }, new[] { 700f, 880, 700, 1040 }, new[] { 587f, 659, 698, 880, 698 }, new[] { 240f, 320, 480 }, new[] { 523f, 659, 784, 1046 } };
        private static readonly string[][] Soz =
        {
            null, new[] { "Kim o?", "Buyur abi?", "Bana mı dedin?" }, new[] { "Ne diyordum ben?", "Ocağı kapattım mı?", "Burası neresi?" }, new[] { "Elektrik mi gitti?", "Gözüm! Gözüme perde indi!", "Kim kapattı ışığı?" }, new[] { "Tetik sıkıştı!", "Garantisi bitmişti zaten!", "Çalışsana be!" }, new[] { "Ayaklarım kalkmıyor!", "Yapıştım kaldım!", "Biri çeksin beni!" }, new[] { "Kalbim..." }, new[] { "Yanıyorum!", "Fan durdu, fan!", "Su yok mu su?" }, new[] { "Duydun mu?" }, new[] { "Bacaklarım kendi oynuyor!", "Müzik nereden geliyor?", "Durduramıyorum!" }, null, null
        };

        private static Texture2D[] ikon; private static AudioClip[] ses; private static AudioClip yukSes; private AudioSource tek, dongu;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { ikon = null; ses = null; yukSes = null; }
        public static Texture2D Ikon(NHHack h)
        {
            if (ikon == null) { ikon = new Texture2D[Desen.Length]; for (int k = 0; k < ikon.Length; k++) { Texture2D t = new Texture2D(7, 7, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < 7; y++) for (int x = 0; x < 7; x++) t.SetPixel(x, 6 - y, Desen[k][y * 8 + x] == '#' ? Color.white : Color.clear); t.Apply(false, true); ikon[k] = t; } } return ikon[(int)h];
        }
        private static AudioClip Uret(string ad, float[] f, float adim, bool tirtik)
        {
            const int Hz = 22050; int n = Mathf.RoundToInt(Hz * adim), N = n * f.Length + Hz / 4; float[] d = new float[N]; for (int k = 0; k < f.Length; k++) { if (f[k] <= 0) continue; for (int i = 0; i < n * 3 && k * n + i < N; i++) { float t = i / (float)Hz, g = Mathf.Min(1, i / 60f) * Mathf.Exp(-t * 11), p = t * f[k]; float w = Mathf.Sin(p * 6.2832f) * .6f + (tirtik ? (Mathf.Repeat(p, 1) < .5f ? .22f : -.22f) : Mathf.Sin(p * 12.566f) * .25f); d[k * n + i] += w * g * .5f; } } for (int i = 0; i < 400; i++) d[N - 1 - i] *= i / 400f; AudioClip c = AudioClip.Create(ad, N, 1, Hz, false); c.SetData(d, 0); return c;
        }
        private void Awake()
        {
            tek = gameObject.AddComponent<AudioSource>(); tek.playOnAwake = false; dongu = gameObject.AddComponent<AudioSource>(); dongu.playOnAwake = false; dongu.loop = true;
            if (ses == null) { ses = new AudioClip[Ezgi.Length]; for (int i = 0; i < ses.Length; i++) ses[i] = Uret("Hack" + i, Ezgi[i], .085f, NHSiberHack.Hepsi[i].zarar || i == 4 || i == 10); const int Hz = 22050; float[] d = new float[Hz]; for (int i = 0; i < Hz; i++) { float t = i / (float)Hz; int a = (int)(t * 16) * 7 % 5; d[i] = Mathf.Sin(t * (520 + a * 130) * 6.2832f) * .16f * Mathf.Clamp01(1 - Mathf.Repeat(t * 16, 1) * 1.4f) * Mathf.Min(1, Mathf.Repeat(t * 16, 1) * 20); } yukSes = AudioClip.Create("HackYuk", Hz, 1, Hz, false); yukSes.SetData(d, 0); }
        }

        // ------------------------------------------------------------ VERİ BAĞI
        private Transform bag; private readonly Transform[] paket = new Transform[16]; private readonly Transform[] tel = new Transform[14]; private readonly Transform[] tozlar = new Transform[36]; private readonly Vector3[] tozHiz = new Vector3[36]; private readonly float[] tozT = new float[36]; private int tozNo; private readonly Dictionary<NHCol, Mesh> kup = new Dictionary<NHCol, Mesh>(); private NHCol bagRenk = NHCol.Count;
        private Transform Kup(NHCol c, string ad) { NHMeshBuilder b = new NHMeshBuilder(); b.Box(NHMat.Neon, Vector3.zero, Vector3.one, c); Transform t = b.ToObject(ad, transform, false).transform; if (!kup.ContainsKey(c)) kup[c] = t.GetComponentInChildren<MeshFilter>().sharedMesh; return t; }
        private void Boyala(Transform t, NHCol c) { if (!kup.TryGetValue(c, out Mesh m)) { Transform y = Kup(c, "Renk"); y.gameObject.SetActive(false); m = kup[c]; } t.GetComponentInChildren<MeshFilter>().sharedMesh = m; }
        /// <summary>Yükleme sürerken her kare: a bilek, z hedef, t 0-1.</summary>
        public void Bag(Vector3 a, Vector3 z, float t, NHHack h)
        {
            if (bag == null) { bag = new GameObject("Bag").transform; bag.SetParent(transform, false); for (int i = 0; i < paket.Length; i++) { paket[i] = Kup(NHCol.Cyan, "Paket"); paket[i].SetParent(bag, false); } for (int i = 0; i < tel.Length; i++) { tel[i] = Kup(NHCol.Cyan, "Tel"); tel[i].SetParent(bag, false); } }
            if (!bag.gameObject.activeSelf) { bag.gameObject.SetActive(true); dongu.clip = yukSes; dongu.volume = .35f * NHSes.Guc; dongu.Play(); } dongu.pitch = .8f + t * .9f; NHCol c = Renk[(int)h]; if (c != bagRenk) { bagRenk = c; foreach (Transform p in paket) Boyala(p, c); foreach (Transform p in tel) Boyala(p, c); }
            float L = (z - a).magnitude; Vector3 yan = Vector3.Cross(Vector3.up, z - a).normalized; Vector3 P(float u) => Vector3.Lerp(a, z, u) + Vector3.up * (Mathf.Sin(u * Mathf.PI) * Mathf.Min(1.6f, L * .12f)) + yan * (Mathf.Sin(u * 9 + Time.time * 5) * .06f * Mathf.Sin(u * Mathf.PI));
            for (int i = 0; i < tel.Length; i++) { float u = i / (float)tel.Length, v = (i + 1f) / tel.Length; bool ac = u < Mathf.Min(1, t * 5); if (tel[i].gameObject.activeSelf != ac) tel[i].gameObject.SetActive(ac); if (!ac) continue; Vector3 p = P(u), q = P(v); tel[i].position = (p + q) * .5f; if (q != p) tel[i].rotation = Quaternion.LookRotation(q - p); tel[i].localScale = new Vector3(.008f, .008f, (q - p).magnitude); }
            for (int i = 0; i < paket.Length; i++) { float u = Mathf.Repeat(i / (float)paket.Length + Time.time * (.7f + t), 1); bool ac = u < t * 5; if (paket[i].gameObject.activeSelf != ac) paket[i].gameObject.SetActive(ac); if (!ac) continue; paket[i].position = P(u); paket[i].rotation = Quaternion.Euler(Time.time * 200 + i * 40, i * 70, 0); paket[i].localScale = Vector3.one * (.035f + .025f * Mathf.Sin(u * Mathf.PI)); }
        }
        public void BagKes(bool koptu) { if (bag == null || !bag.gameObject.activeSelf) return; bag.gameObject.SetActive(false); dongu.Stop(); if (koptu) Hata(); }
        public void Hata() { tek.pitch = .5f; tek.PlayOneShot(ses[4], .5f * NHSes.Guc); }

        // ------------------------------------------------------------ İSABET
        public void Isabet(Vector3 p, NHHack h)
        {
            BagKes(false); tek.pitch = 1; tek.PlayOneShot(ses[(int)h], .8f * NHSes.Guc); NHCol c = Renk[(int)h];
            for (int i = 0; i < 18; i++) { int n = tozNo++ % tozlar.Length; if (tozlar[n] == null) tozlar[n] = Kup(c, "Toz"); else Boyala(tozlar[n], c); tozlar[n].gameObject.SetActive(true); tozlar[n].position = p; tozHiz[n] = Random.onUnitSphere * Random.Range(1.2f, 3.6f) + Vector3.up; tozT[n] = Random.Range(.35f, .75f); }
        }
        /// <summary>Kişinin başında kısa söz.</summary>
        public void Tepki(NHSiberKisi k, NHHack h) { string[] s = Soz[(int)h]; if (s == null || k == null) return; Yazi y = yazilar[yaziNo++ % yazilar.Length] ??= new Yazi(); if (y.m == null) { GameObject g = new GameObject("Tepki"); g.transform.SetParent(transform, false); y.m = g.AddComponent<TextMesh>(); y.m.anchor = TextAnchor.LowerCenter; y.m.alignment = TextAlignment.Center; y.m.fontSize = 56; y.m.characterSize = .024f; y.m.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); g.GetComponent<MeshRenderer>().sharedMaterial = y.m.font.material; } y.k = k; y.t = 0; y.m.text = s[Random.Range(0, s.Length)]; y.m.color = Color.Lerp(Boya[(int)h], Color.white, .55f); y.m.gameObject.SetActive(true); }
        private class Yazi { public TextMesh m; public NHSiberKisi k; public float t; } private readonly Yazi[] yazilar = new Yazi[4]; private int yaziNo;

        // ------------------------------------------------------------ SÜREN ETKİ
        private class Isaret { public Transform kok, simge, halka; public NHSiberKisi k; public NHHack h = (NHHack)(-1); public Mesh[] mesh; } private readonly List<Isaret> isaretler = new List<Isaret>(); private static readonly Dictionary<int, GameObject> bos = new Dictionary<int, GameObject>();
        private readonly Transform[] simgeKalip = new Transform[12], halkaKalip = new Transform[12];
        private Transform Kopya(Transform[] kalip, NHHack h, bool halka, Transform ust)
        {
            int i = (int)h; if (kalip[i] == null) { NHMeshBuilder b = new NHMeshBuilder(); if (halka) for (int k = 0; k < 24; k++) foreach (int s in new[] { 1, -1 }) { float a = k * Mathf.PI / 12 * s, e = (k + .7f) * Mathf.PI / 12 * s; Vector3 u = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), v = new Vector3(Mathf.Cos(e), 0, Mathf.Sin(e)); b.Quad(NHMat.Neon, u * .44f, u * .48f, v * .48f, v * .44f, Renk[i]); } else for (int y = 0; y < 7; y++) for (int x = 0; x < 7; x++) if (Desen[i][y * 8 + x] == '#') b.Box(NHMat.Neon, new Vector3((x - 3) * .034f, (3 - y) * .034f, 0), new Vector3(.029f, .029f, .02f), Renk[i]); kalip[i] = b.ToObject(halka ? "HalkaK" : "SimgeK", transform, false).transform; kalip[i].gameObject.SetActive(false); }
            Transform t = Instantiate(kalip[i], ust); t.gameObject.SetActive(true); return t;
        }
        public void Guncelle(Camera cam, float dt)
        {
            for (int i = 0; i < tozlar.Length; i++) { if (tozT[i] <= 0 || tozlar[i] == null) continue; tozT[i] -= dt; if (tozT[i] <= 0) { tozlar[i].gameObject.SetActive(false); continue; } tozHiz[i] *= Mathf.Exp(-4 * dt); tozlar[i].position += tozHiz[i] * dt; tozlar[i].Rotate(300 * dt, 200 * dt, 0); tozlar[i].localScale = Vector3.one * (.05f * Mathf.Min(1, tozT[i] * 3)); }
            Transform ct = cam.transform; foreach (Yazi y in yazilar) { if (y == null || y.m == null || !y.m.gameObject.activeSelf) continue; y.t += dt; if (y.t > 2.4f || y.k == null || !y.k.isActiveAndEnabled) { y.m.gameObject.SetActive(false); continue; } y.m.transform.position = y.k.Gogus + Vector3.up * (.98f + .12f * Mathf.Min(1, y.t * 4)); y.m.transform.rotation = Quaternion.LookRotation(y.m.transform.position - ct.position); y.m.transform.localScale = Vector3.one * Mathf.Min(1, y.t * 7) * Mathf.Clamp(Vector3.Distance(ct.position, y.m.transform.position) / 7, .8f, 2.4f); Color c = y.m.color; c.a = Mathf.Clamp01((2.4f - y.t) * 3); y.m.color = c; }
            int n = 0; foreach (NHSiberKisi k in NHSiberKisi.Etkili)
            {
                if (k == null || n >= 8) continue; NHHack h = (NHHack)(-1); for (int q = 11; q > 0; q--) if (k.Var((NHHack)q)) { h = (NHHack)q; if (h == k.son) break; } if ((int)h < 0) continue; if (n >= isaretler.Count) { Isaret y = new Isaret { kok = new GameObject("Isaret").transform }; y.kok.SetParent(transform, false); isaretler.Add(y); }
                Isaret o = isaretler[n++]; if (!o.kok.gameObject.activeSelf) o.kok.gameObject.SetActive(true); if (o.h != h) { if (o.simge != null) { Destroy(o.simge.gameObject); Destroy(o.halka.gameObject); } o.h = h; o.simge = Kopya(simgeKalip, h, false, o.kok); o.halka = Kopya(halkaKalip, h, true, o.kok); } if (o.k != k) { o.k = k; }
                Vector3 g = k.Gogus; float T = Time.time; bool tit = Mathf.PerlinNoise(T * 14, n * 7) > .72f; o.simge.position = g + Vector3.up * (.72f + Mathf.Sin(T * 2.4f) * .03f) + (tit ? ct.right * Random.Range(-.03f, .03f) : Vector3.zero); Vector3 bk = o.simge.position - ct.position; bk.y = 0; if (bk.sqrMagnitude > .01f) o.simge.rotation = Quaternion.LookRotation(bk) * Quaternion.Euler(0, Mathf.Sin(T * 1.7f) * 28, 0); o.simge.localScale = Vector3.one * (tit ? 1.12f : 1); float ha = h == NHHack.BetonAyak ? -1.15f : Mathf.Lerp(.55f, -1.1f, Mathf.PingPong(T * .8f, 1)); o.halka.position = g + Vector3.up * ha; o.halka.rotation = Quaternion.Euler(0, T * 140, 0); o.halka.localScale = Vector3.one * (h == NHHack.BetonAyak ? 1.15f : 1);
            }
            for (int i = n; i < isaretler.Count; i++) if (isaretler[i].kok.gameObject.activeSelf) isaretler[i].kok.gameObject.SetActive(false);
        }
    }
}
