using UnityEngine;

namespace NeonHorizon
{
    /// <summary>BeforeLife'ın canlı ışıkları: sahne ekranı, renk değiştiren pist, sahneden taranan lazer yelpazeleri. Yalnız mekân açıkken çalışır.</summary>
    public class NHKulup : MonoBehaviour
    {
        private const int W = 128, H = 44, P = 8, KP = 8; private const float Tempo = 1.87f;
        /// <summary>0..1: oyuncu penceresiz kulübün içinde; neonlar gündüz de gece gibi yanar.</summary>
        public static float Gece { get; private set; }
        private Texture2D ekran, pist; private readonly Color32[] ep = new Color32[W * H], pp = new Color32[P * KP * P * KP]; private readonly Transform[] yelpaze = new Transform[2]; private NHVenueBuild b; private Transform oyuncu; private float sayac; private int vurus = -1; private Material em, pm;
        private static readonly Color[] Renk = { new Color(1f, .16f, .62f), new Color(.45f, .16f, 1f), new Color(.1f, .45f, 1f), new Color(.1f, .95f, 1f), new Color(1f, .5f, .12f) };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => Gece = 0;

        public static void Kur(NHVenueBuild v, GameObject ic) { if (v.kulupEkranBoy.x <= 0) return; NHKulup k = ic.AddComponent<NHKulup>(); k.b = v; k.Yap(); }
        private void Yap()
        {
            ekran = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; pist = new Texture2D(P * KP, P * KP, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point }; Quaternion q = Quaternion.Euler(0, b.kulupYaw, 0);
            em = Yuzey("Ekran", ekran, b.kulupEkran, q, b.kulupEkranBoy, 1.7f); pm = Yuzey("Pist", pist, b.kulupPist, q * Quaternion.Euler(90, 0, 0), new Vector2(12, 12), 1.5f);
            for (int s = 0; s < 2; s++) { NHMeshBuilder m = new NHMeshBuilder(); for (int k = 0; k < 7; k++) { float a = (k - 3) * 9 * Mathf.Deg2Rad; Vector3 d = new Vector3(Mathf.Sin(a), 0, -Mathf.Cos(a)) * 20, y = Vector3.up * .022f, n = Vector3.Cross(d.normalized, Vector3.up) * .022f; Color32 c = s == 0 ? new Color32(0, 190, 255, 255) : new Color32(30, 120, 255, 255); foreach (Vector3 e in new[] { y, n, -y, -n }) m.GlowQuad(-e, d - e, d + e, e, 2, c); } yelpaze[s] = m.ToObject("Yelpaze" + s, transform, false).transform; yelpaze[s].position = b.kulupEkran + q * new Vector3((s == 0 ? -1 : 1) * 5.6f, 1.2f, -.5f); }
            Boya(0); Zemin(0);
        }
        private Material Yuzey(string ad, Texture2D t, Vector3 p, Quaternion q, Vector2 boy, float guc)
        {
            GameObject g = GameObject.CreatePrimitive(PrimitiveType.Quad); g.name = ad; Destroy(g.GetComponent<Collider>()); g.transform.SetParent(transform, false); g.transform.SetPositionAndRotation(p, q); g.transform.localScale = new Vector3(boy.x, boy.y, 1); Material tpl = Resources.Load<Material>("NeonHorizon/NH_LitEmissive"), m = tpl != null ? new Material(tpl) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.SetTexture("_BaseMap", Texture2D.blackTexture); m.SetColor("_BaseColor", Color.black); m.SetFloat("_Smoothness", .75f); m.SetTexture("_EmissionMap", t); m.SetColor("_EmissionColor", Color.white * guc); m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; MeshRenderer r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return m;
        }
        /// <summary>Akan ışık kurdeleleri: birbirini büken iki sinüs alanı.</summary>
        private void Boya(float t)
        {
            float vur = Mathf.Pow(1 - Mathf.Repeat(t * Tempo, 1), 2), sah = Mathf.Repeat(t / 14, Renk.Length);
            for (int y = 0; y < H; y++)
            {
                float v = y / (float)H, v1 = Mathf.Sin(v * 5.2f - t * .7f) * 2.1f, v2 = v * 7.5f - t * .9f;
                for (int x = 0; x < W; x++)
                {
                    float u = x / (float)W, a = Mathf.Sin(u * 9 + t * .6f + v1), c = Mathf.Sin(v2 + 2.6f * Mathf.Sin(u * 6.5f + t * .45f)), e = Mathf.Sin(u * 21 - v * 9 + a * 2.2f + t * 1.3f); float k1 = 1 - Mathf.Abs(a + c * .8f), k2 = 1 - Mathf.Abs(c - e * .7f); k1 = k1 > 0 ? k1 * k1 * k1 : 0; k2 = k2 > 0 ? k2 * k2 * k2 * k2 : 0;
                    float z = Mathf.Repeat(sah + u * 1.8f + c * .6f, Renk.Length); int i = (int)z % Renk.Length; Color r = Color.LerpUnclamped(Renk[i], Renk[(i + 1) % Renk.Length], z - (int)z) * (.1f + k1 * (.75f + .5f * vur)) + Renk[(i + 3) % Renk.Length] * (k2 * .9f); ep[y * W + x] = new Color32((byte)(Mathf.Min(1, r.r) * 255), (byte)(Mathf.Min(1, r.g) * 255), (byte)(Mathf.Min(1, r.b) * 255), 255);
                }
            }
            ekran.SetPixels32(ep); ekran.Apply(false);
        }
        /// <summary>Pist: kırmızı ve pembe karolar, her vuruşta başka desen. Karoların arası koyu derz.</summary>
        private void Zemin(int n)
        {
            for (int y = 0; y < P; y++) for (int x = 0; x < P; x++)
            {
                int d = n / 16 % 4; bool yan = d == 0 ? (x + y + n) % 2 == 0 : d == 1 ? (Mathf.Max(Mathf.Abs(x * 2 - 7), Mathf.Abs(y * 2 - 7)) / 2 + 40 - n % 4) % 4 < 2 : d == 2 ? (x + n) % 4 < 2 : (x * 7 + y * 13 + n * 5) % 7 < 4; Color c = Color.Lerp(new Color(1f, .1f, .16f), new Color(1f, .16f, .55f), ((x * 3 + y * 5 + n) % 5) / 4f); if ((x + y * 3 + n) % 11 == 0) c = new Color(1f, .42f, .1f); c *= yan ? .8f : .16f; Color32 k = c, z = new Color32(4, 6, 16, 255); for (int j = 0; j < KP; j++) for (int i = 0; i < KP; i++) pp[(y * KP + j) * P * KP + x * KP + i] = i == 0 || j == 0 ? z : k;
            }
            pist.SetPixels32(pp); pist.Apply(false);
        }
        private void Update()
        {
            float t = Time.time, dt = Time.deltaTime; if (oyuncu == null) { NHPlayer p = FindAnyObjectByType<NHPlayer>(); if (p == null) return; oyuncu = p.transform; }
            Vector3 e = Quaternion.Euler(0, -b.kulupYaw, 0) * (oyuncu.position - b.kulupPist); bool ic = Mathf.Abs(e.x) < b.kulupYari.x && Mathf.Abs(e.z) < b.kulupYari.y + 1 && Mathf.Abs(e.y) < 9; Gece = Mathf.MoveTowards(Gece, ic ? 1 : 0, dt * 2); if (ic != iceride) { iceride = ic; Uzak(ic); }
            for (int s = 0; s < 2; s++) { yelpaze[s].gameObject.SetActive(ic); yelpaze[s].rotation = Quaternion.Euler(-9 + 13 * Mathf.Sin(t * .9f + s * 2), b.kulupYaw + (s == 0 ? -1 : 1) * 24 * Mathf.Sin(t * .55f), 25 * Mathf.Sin(t * .4f + s)); }
            if ((oyuncu.position - b.kulupPist).sqrMagnitude > 55 * 55) return; if ((sayac -= dt) <= 0) { sayac = .045f; Boya(t); } int n = (int)(t * Tempo); if (n != vurus) { vurus = n; Zemin(n); }
        }
        private bool iceride; private Camera kam; private float eskiUzak;
        /// <summary>Kulübün penceresi yok: içerideyken arkadaki şehir çizilmesin.</summary>
        private void Uzak(bool ic)
        {
            if (ic) { kam = Camera.main; if (kam == null) { iceride = false; return; } eskiUzak = kam.farClipPlane; kam.farClipPlane = Mathf.Min(eskiUzak, 110); }
            else if (kam != null) kam.farClipPlane = eskiUzak;
        }
        private void OnDisable() { Gece = 0; if (iceride) { iceride = false; Uzak(false); } }
        private void OnDestroy() { Destroy(ekran); Destroy(pist); Destroy(em); Destroy(pm); }
    }
}
