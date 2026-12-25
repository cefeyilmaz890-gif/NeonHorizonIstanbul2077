using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Haritanın sonu: karada neonlu Kuşak Duvarı, sınırı kesen yollarda kapalı tünel ağzı, denizde ışıklı şamandıra hattı, duvarın ardında uzak şehir silüeti.
    /// </summary>
    public class NHSinir : MonoBehaviour
    {
        private const float K = 4962, Boy = 11, Parca = 1240.5f; private NHPlayer pl; private float soz; private static readonly Vector3[] Yon = { Vector3.back, Vector3.right, Vector3.forward, Vector3.left };
        public static readonly List<(Vector3 p, Vector3 o)> Kapilar = new List<(Vector3, Vector3)>();

        public static void Kur(Transform kok, NHPlayer p)
        {
            NHSinir s = new GameObject("Kusak_Duvari").AddComponent<NHSinir>(); s.transform.SetParent(kok, false); s.pl = p; Kapilar.Clear(); for (int e = 0; e < 4; e++) s.Kenar(e);
        }

        private void Update()
        {
            if (pl == null) return; Vector3 c = pl.WorldPos; float u = K - Mathf.Max(Mathf.Abs(c.x), Mathf.Abs(c.z)); soz -= Time.deltaTime; if (u > 34 || soz > 0) return; soz = 25;
            NHHud.Toast(NHWorld.IsWater(c.x, c.z) ? "Sahil Güvenlik: Şamandıra hattı kapalı, rotanı şehre çevir." : "Kuşak Duvarı: Bundan ötesi şirket bölgesi, geçiş kapalı.");
        }

        private void Kenar(int e)
        {
            Vector3 o = Yon[e], a = Vector3.Cross(Vector3.up, o); Quaternion q = Quaternion.LookRotation(o); Vector3 N(float t, float uz = 0) { Vector3 p = o * (K + uz) + a * t; p.y = NHWorld.HeightAt(Mathf.Clamp(p.x, -4999, 4999), Mathf.Clamp(p.z, -4999, 4999)); return p; }
            List<(float t, float h, float y)> kapi = new List<(float, float, float)>();
            foreach (NHWorld.Edge g in NHWorld.Edges) for (int i = 0; i < g.p.Length - 1; i++)
            {
                float u = Vector3.Dot(g.p[i], o), v = Vector3.Dot(g.p[i + 1], o); if ((u - K) * (v - K) > 0 || u == v) continue; Vector3 p = Vector3.Lerp(g.p[i], g.p[i + 1], (K - u) / (v - u)), d = g.p[i + 1] - g.p[i]; d.y = 0; float cs = Mathf.Max(.45f, Mathf.Abs(Vector3.Dot(d.normalized, o))), t = Vector3.Dot(p, a); if (Mathf.Abs(t) > K - 12) continue; kapi.Add((t, (g.w * .5f + (g.cls > 5 ? .4f : 1.6f)) / cs, g.bridge ? p.y : N(t).y));
            }
            kapi.Sort((x, y) => x.t.CompareTo(y.t)); for (int i = kapi.Count - 1; i > 0; i--) { var x = kapi[i - 1]; var y = kapi[i]; if (y.t - y.h < x.t + x.h + 2.5f) { float l = Mathf.Min(x.t - x.h, y.t - y.h), r = Mathf.Max(x.t + x.h, y.t + y.h); kapi[i - 1] = ((l + r) * .5f, (r - l) * .5f, Mathf.Max(x.y, y.y)); kapi.RemoveAt(i); } }   // gidiş ve geliş tek ağızda birleşir
            for (float b = -K; b < K - 1; b += Parca)
            {
                NHMeshBuilder m = new NHMeshBuilder(); NHCollision c = new NHCollision(); float son = Mathf.Min(K, b + Parca); int k = 0;
                for (float t = b; t < son - .1f; k++)
                {
                    float z = Mathf.Min(son, b + (k + 1) * 12.405f), t0 = t; bool ac = false; foreach (var x in kapi) { if (t0 >= x.t - x.h - .05f && t0 < x.t + x.h - .05f) { z = Mathf.Min(son, x.t + x.h); ac = true; break; } if (x.t - x.h > t0 && x.t - x.h < z) z = x.t - x.h; }
                    if (z <= t0 + .05f) z = t0 + .1f; if (!ac) Duvar(m, c, N, o, t0, z, k); t = z; if (z < b + (k + 1) * 12.405f - .1f) k--;
                }
                Ufuk(m, e, o, a, q, b, son); if (m.Empty) continue; GameObject g = m.ToObject("Kusak_" + e, transform); c.AddTo(g);
            }
            foreach (var x in kapi) if (x.y > -1) Tunel(x.t, x.h, x.y, N, q);
        }

        private static void Duvar(NHMeshBuilder m, NHCollision c, System.Func<float, float, Vector3> N, Vector3 o, float t0, float t1, int k)
        {
            Vector3 a = N(t0, 0), b = N(t1, 0), u = Vector3.up; if (a.y < .3f && b.y < .3f)
            {
                c.Quad(a + u * -4, a + u * 14, b + u * 14, b + u * -4); if (k % 5 != 0) return; Vector3 s = a; s.y = 0;   // şamandıra
                m.Lathe(NHMat.Paint, s + u * -.4f, new[] { new Vector2(.4f, 0), new Vector2(1.3f, .25f), new Vector2(1.35f, .8f), new Vector2(.5f, 1.1f), new Vector2(.28f, 3.6f), new Vector2(.4f, 3.7f), new Vector2(.4f, 3.9f), new Vector2(.001f, 3.95f) }, 14, k % 10 == 0 ? NHCol.Red : NHCol.Yellow); m.Cylinder(NHMat.Neon, s + u * 1.1f, .46f, .42f, .14f, 14, NHCol.Cyan); m.Ellipsoid(NHMat.Lamp, s + u * 3.75f, new Vector3(.24f, .3f, .24f), 10, 7, k % 10 == 0 ? NHCol.SignalRed : NHCol.Amber); return;
            }
            a.y = Mathf.Max(a.y, 0); b.y = Mathf.Max(b.y, 0); Vector3 ta = a + u * Boy + o * .9f, tb = b + u * Boy + o * .9f, dip = u * -2.5f; float w = (t1 - t0) / 4, ut = t0 / 4 % 64; void Q(Vector3 p, Vector3 q, Vector3 r, Vector3 s, NHMat mt, NHCol col) => m.Quad(mt, p, q, r, s, col);
            // a: soldan; içeriden bakana göre sağ-sol sırası Cross ile bulunur
            Vector3 L = a, R = b, TL = ta, TR = tb; if (Vector3.Dot(Vector3.Cross(TL - L, TR - L), o) > 0) { L = b; R = a; TL = tb; TR = ta; }
            m.Quad(NHMat.Concrete, L + dip, TL, TR, R + dip, new Vector2(ut, -.6f), new Vector2(ut + w, Boy / 4)); m.Quad(NHMat.Concrete, TL, TL + o * 2, TR + o * 2, TR, new Vector2(ut, 0), new Vector2(ut + w, .5f)); m.Quad(NHMat.Concrete, R + dip + o * 3, TR + o * 2, TL + o * 2, L + dip + o * 3, new Vector2(ut, -.6f), new Vector2(ut + w, Boy / 4)); c.Quad(L + dip, TL + u * 6, TR + u * 6, R + dip);
            Vector3 En(Vector3 x, Vector3 tx, float y) => Vector3.Lerp(x, tx, y / Boy) - o * .04f; void Serit(float y0, float y1, NHMat mt, NHCol col) => Q(En(L, TL, y0), En(L, TL, y1), En(R, TR, y1), En(R, TR, y0), mt, col); Serit(8.9f, 9.05f, NHMat.Neon, NHCol.Cyan); Serit(.5f, .62f, NHMat.Neon, NHCol.Magenta); Serit(4.1f, 5.6f, NHMat.PaintMatte, k % 2 == 0 ? NHCol.DarkGrey : NHCol.Navy);
            if (t1 - t0 < 6) return; Quaternion q2 = Quaternion.LookRotation(o); m.Set(Matrix4x4.TRS(a, q2, Vector3.one)); m.TexBox(NHMat.Concrete, new Vector3(0, Boy * .5f - .8f, .3f), new Vector3(1.5f, Boy + 2.8f, 2), 4, true); m.Box(NHMat.Paint, new Vector3(0, Boy + .75f, .3f), new Vector3(1.7f, .25f, 2.2f), NHCol.Black, true); m.Box(NHMat.Neon, new Vector3(0, 5, -.73f), new Vector3(.12f, 7.4f, .05f), k % 4 == 0 ? NHCol.Magenta : NHCol.Cyan, true); if (k % 3 == 0) { m.Beam(NHMat.PaintChrome, new Vector3(0, Boy + .8f, .3f), new Vector3(0, Boy + 4.4f, .3f), .09f, NHCol.Chrome); m.Ellipsoid(NHMat.Lamp, new Vector3(0, Boy + 4.5f, .3f), new Vector3(.18f, .22f, .18f), 9, 6, NHCol.SignalRed); } m.Reset();
        }

        /// <summary>Yolun duvara girdiği yer: 46 m uzunluğunda ışıklı tünel. Trafik içeride kaybolur, oyuncu holo perdede durur.</summary>
        private void Tunel(float t, float h, float y, System.Func<float, float, Vector3> N, Quaternion q)
        {
            Vector3 p = N(t, 0); p.y = y; Kapilar.Add((p, q * Vector3.forward)); GameObject g = new GameObject("Tunel"); g.transform.SetParent(transform, false); g.transform.SetPositionAndRotation(p, q); NHMeshBuilder m = new NHMeshBuilder(); Vector3 V(float a, float b, float c) => new Vector3(a, b, c); const float H = 6.4f, Uz = 46; void B(NHMat k, float x, float yy, float z, float w, float hh, float d, NHCol c) => m.Box(k, V(x, yy, z), V(w, hh, d), c, true);
            foreach (int s in new[] { -1, 1 }) { m.TexBox(NHMat.Concrete, V(s * (h + 1), 4.4f, Uz * .5f - 1), V(2, 14.8f, Uz + 2), 4, true); B(NHMat.Neon, s * (h - .02f), 3.2f, -1.96f, .1f, 6.2f, .12f, NHCol.Cyan); B(NHMat.Neon, s * (h - .03f), 1, Uz * .5f, .05f, .12f, Uz, NHCol.Magenta); for (float z = 3; z < Uz; z += 6) B(NHMat.Lamp, s * (h - .12f), 4.7f, z, .14f, .22f, 1.6f, NHCol.Amber); BoxCollider c = g.AddComponent<BoxCollider>(); c.center = V(s * (h + 1), 4, 10); c.size = V(2, 16, 24); }
            m.TexBox(NHMat.Concrete, V(0, H + 2.7f, Uz * .5f - 1), V(h * 2 + 4, 5.4f, Uz + 2), 4, true); B(NHMat.PaintMatte, 0, 1.8f, Uz, h * 2 + 2, 14, .5f, NHCol.Black); B(NHMat.PaintMatte, 0, .03f - .3f, Uz * .5f, h * 2, .5f, Uz, NHCol.DarkGrey); B(NHMat.Neon, 0, H + .15f, -2.04f, h * 2, .12f, .12f, NHCol.Cyan);
            float ge = Mathf.Min(h * 2 - .6f, 13); B(NHMat.Paint, 0, H + 1.7f, -2.12f, ge, 1.9f, .25f, NHCol.Black); foreach (int s in new[] { -1, 1 }) B(NHMat.Neon, 0, H + 1.7f + s * .92f, -2.27f, ge, .05f, .04f, NHCol.Magenta); for (int i = 0; i < 6; i++) B(NHMat.Neon, 0, .5f + i * .85f, 3.2f, h * 2, .04f, .02f, i % 2 == 0 ? NHCol.SignalRed : NHCol.Magenta);
            GameObject o = m.ToObject("Govde", g.transform, false); o.transform.localPosition = Vector3.zero; o.transform.localRotation = Quaternion.identity; BoxCollider pe = g.AddComponent<BoxCollider>(); pe.center = V(0, 3, 3.4f); pe.size = V(h * 2, 9, .4f); Yazi("ŞEHİR ÇIKIŞI KAPALI", g.transform, V(0, H + 2, -2.28f), Mathf.Min(.85f, ge * .085f), new Color(1, .35f, .4f)); Yazi("KUŞAK DUVARI  2077", g.transform, V(0, H + 1.15f, -2.28f), Mathf.Min(.42f, ge * .05f), new Color(.5f, 1, 1)); NHModels.UzaktaKapat(g, .02f);
        }
        private static Font font; private static Material mat;
        private static void Yazi(string t, Transform k, Vector3 p, float boy, Color renk)
        {
            if (font == null) font = Font.CreateDynamicFontFromOSFont(new[] { "Bahnschrift", "Segoe UI Semibold", "Arial" }, 64); font.RequestCharactersInTexture(t, 64, FontStyle.Bold); TextMesh m = new GameObject("Yazi").AddComponent<TextMesh>(); m.transform.SetParent(k, false); m.transform.localPosition = p; m.font = font; m.fontSize = 64; m.fontStyle = FontStyle.Bold; m.anchor = TextAnchor.MiddleCenter; m.color = renk; m.characterSize = boy * 10 / 64; m.text = t; MeshRenderer r = m.GetComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (mat == null) { Shader s = Resources.Load<Shader>("NeonHorizon/Shaders/NHYazi"); mat = s != null ? new Material(s) { mainTexture = font.material.mainTexture } : new Material(font.material); } r.sharedMaterial = mat;
        }

        /// <summary>Duvarın ardındaki etekte sönük uzak binalar. Ufuk eteğinin yükseklik formülünün aynısını kullanır.</summary>
        private static void Ufuk(NHMeshBuilder m, int e, Vector3 o, Vector3 a, Quaternion q, float t0, float t1)
        {
            NHRng r = NHRng.At(e, Mathf.RoundToInt(t0), 2077); float[] ex = { 0, 260, 700, 1500 };
            for (int i = 0; i < 150; i++)
            {
                float t = r.Range(t0, t1), u = 60 + r.Value * r.Value * 1250; Vector3 b = o * 4999 + a * t; float h = NHWorld.HeightAt(b.x, b.z); if (h < 2) continue; float tt = t / 4999; float Et(int k) { if (k == 0) return h; Vector3 w0 = b + o * ex[k] + a * (tt * ex[k]); float n = NHNoise.Perlin(w0.x * .0011f + 70, w0.z * .0011f + 70); return h * (1 + .3f * k * (n - .3f)) + k * 26f * n; }
                int s = u < 260 ? 0 : u < 700 ? 1 : 2; float y = Mathf.Lerp(Et(s), Et(s + 1), (u - ex[s]) / (ex[s + 1] - ex[s])); Vector3 w = b + o * u + a * (tt * u); w.y = y; bool kule = r.Chance(.13f); float gen = r.Range(12f, 24f), boy = kule ? r.Range(55f, 130f) : r.Range(10f, 30f), de = r.Range(12f, 20f);
                m.Set(Matrix4x4.TRS(w, q * Quaternion.Euler(0, r.Range(-25f, 25f), 0), Vector3.one)); m.TexBox(kule ? (r.Chance(.5f) ? NHMat.FacadeGlass : NHMat.FacadeOffice) : NHMat.FacadeApt, new Vector3(0, boy * .5f - 6, 0), new Vector3(gen, boy + 12, de), 24); if (kule) { m.Box(NHMat.Neon, new Vector3(0, boy + .3f, 0), new Vector3(gen + .4f, .7f, de + .4f), r.Chance(.5f) ? NHCol.Cyan : NHCol.Magenta); m.Ellipsoid(NHMat.Lamp, new Vector3(0, boy + 3, 0), new Vector3(.8f, .8f, .8f), 6, 4, NHCol.SignalRed); } m.Reset();
            }
        }
    }
}
