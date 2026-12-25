using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Oto sanayi atölyelerinin canlı yanı: liftin altında ve tezgâhta çalışan ustalar, takım arabası, kaynak ışığı, araba tamiri. Binanın kendisi NHChunkData.Industry'de.</summary>
    public class NHSanayi : MonoBehaviour
    {
        public struct Birim { public Matrix4x4 M; public bool lift, araba, bos; public int is_; public int no; }   // is_: Trade sırası
        private class Acik { public Birim b; public GameObject g; public readonly List<(NHHumanoid h, int poz, float faz)> kisi = new List<(NHHumanoid, int, float)>(); public Light kaynak; }
        private static readonly Dictionary<int, List<Birim>> hepsi = new Dictionary<int, List<Birim>>(); private static NHSanayi me;
        private readonly List<Acik> acik = new List<Acik>(); private readonly List<Birim> aday = new List<Birim>(); private NHPlayer pl; private float tara; private Acik yakin; private NHVehicle is1, mod; private int laf; private const float Gor = 62; private const int EnCok = 5;
        private static readonly string[] Laf = {
            "Usta: Sesinden anladım, bujiler. Sen yine de kaputu aç.", "Usta: Bu parça artık çıkmıyor. Ama ben çıkarırım.", "Usta: Çay iç, on dakikaya hazır. Sanayi dakikası tabii.", "Usta: Elektriklisi, hidrojenlisi, hepsi aynı. Vidası gevşer, bana gelir.", "Usta: Bilgisayar sağlam diyor, araba yürümüyor. Kime inanayım?", "Usta: Kaportada iz kalmaz. Kalırsa da hatıra kalır." };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { me = null; lock (hepsi) hepsi.Clear(); }
        public static NHSanayi Kur(Transform k, NHPlayer p) { me = new GameObject("Sanayi").AddComponent<NHSanayi>(); me.transform.SetParent(k, false); me.pl = p; return me; }
        private void OnDestroy() { if (me == this) me = null; }
        /// <summary>Parça kurulurken (arka planda) atölye yerlerini bildirir.</summary>
        public static void Bildir(int blok, List<Birim> l) { lock (hepsi) hepsi[blok] = l; }
        public static int AcikSay => me == null ? 0 : me.acik.Count;
        /// <summary>Test için: ilk atölyenin yeri.</summary>
        public static bool Ilk(out Matrix4x4 m) { m = Matrix4x4.identity; lock (hepsi) foreach (List<Birim> l in hepsi.Values) foreach (Birim b in l) if (b.lift) { m = b.M; return true; } return false; }

        private void Update()
        {
            float dt = Time.deltaTime; if (dt <= 0 || pl == null) return; Vector3 c = pl.WorldPos;
            foreach (Acik a in acik) { foreach ((NHHumanoid h, int poz, float faz) k in a.kisi) if (k.h != null) k.h.Pose(k.poz, Time.time + k.faz); if (a.kaynak != null) { float t = Time.time + a.b.no; bool yan = Mathf.PerlinNoise(t * .35f, 3) > .48f; a.kaynak.intensity = yan ? 1.5f + 5 * Mathf.PerlinNoise(t * 31, 7) : 0; } }
            if ((tara -= dt) > 0) return; tara = .5f; for (int i = acik.Count - 1; i >= 0; i--) if ((Yer(acik[i].b) - c).sqrMagnitude > (Gor + 14) * (Gor + 14)) { Destroy(acik[i].g); acik.RemoveAt(i); } if (acik.Count >= EnCok) return;
            Birim en = default; float eu = Gor * Gor; bool var = false; lock (hepsi) foreach (List<Birim> l in hepsi.Values) foreach (Birim b in l) { float u = (Yer(b) - c).sqrMagnitude; if (u < eu && !acik.Exists(q => q.b.no == b.no)) { eu = u; en = b; var = true; } } if (var) acik.Add(Ac(en));
        }
        private static Vector3 Yer(Birim b) => b.M.MultiplyPoint3x4(Vector3.zero);
        private Acik Ac(Birim b)
        {
            Acik a = new Acik { b = b, g = new GameObject("Atolye_" + b.no) }; a.g.transform.SetParent(transform, false); a.g.transform.SetPositionAndRotation(Yer(b), b.M.rotation); NHRng r = new NHRng(b.no * 131 + 5);
            void Kisi(int v, float x, float z, float yaw, int poz) { NHHumanoid h = NHModels.MakeHuman(v, a.g.transform); h.transform.localPosition = new Vector3(x, 0, z); h.transform.localRotation = Quaternion.Euler(0, yaw, 0); h.gameObject.SetActive(true); a.kisi.Add((h, poz, r.Range(0, 9))); }
            void Mob(string ad, float x, float y, float z, float yaw, float s = 1) => NHMob.Koy(new NHMob { ad = ad, p = b.M.MultiplyPoint3x4(new Vector3(x, y, z)), yaw = b.M.rotation.eulerAngles.y + yaw, s = s, carp = true }, a.g.transform);
            Mob("tool_cart", .75f, 0, 2.6f, 90); Mob("korean_fire_extinguisher_01", 4.55f, 0, -4.6f, 0); if (r.Chance(.5f)) Mob("wooden_stool_02", 1.9f, 0, 3.7f, r.Range(0, 360));
            NHMeshBuilder e = new NHMeshBuilder(); Donat(e, ref r); GameObject eg = e.ToObject("Esya", a.g.transform, false); eg.transform.localPosition = Vector3.zero; eg.transform.localRotation = Quaternion.identity;
            Kisi(b.no % 2 == 0 ? 38 : 13, 3.1f, 4.55f, 0, NHRig.Asci); if (b.lift) Kisi(b.no % 2 == 0 ? 13 : 38, -1.6f, .2f, r.Chance(.5f) ? 90 : -90, NHRig.Asci); else if (b.araba) Kisi(13, -1.6f, -1.75f, 0, NHRig.Asci);
            if (b.is_ % 3 == 0) { a.kaynak = new GameObject("Kaynak").AddComponent<Light>(); a.kaynak.transform.SetParent(a.g.transform, false); a.kaynak.transform.localPosition = new Vector3(-.4f, 1.7f, 2.3f); a.kaynak.type = LightType.Point; a.kaynak.color = new Color(.6f, .8f, 1); a.kaynak.range = 9; a.kaynak.shadows = LightShadows.None; a.kaynak.intensity = 0; }
            return a;
        }

        /// <summary>Takım dolabı, mengene, duvarda alet panosu, dolu raf, hortum makarası. Atölye ekseninde.</summary>
        private static void Donat(NHMeshBuilder m, ref NHRng r)
        {
            Vector3 V(float x, float y, float z) => new Vector3(x, y, z); void B(NHMat k, float x, float y, float z, float w, float h, float d, NHCol c) => m.Box(k, V(x, y, z), V(w, h, d), c, true);
            // Tezgâh: çekmeceler, ahşap üst, mengene
            for (int i = 0; i < 3; i++) for (int q = 0; q < 4; q++) { float x = 2.35f + i * .85f, y = .2f + q * .235f; B(NHMat.Paint, x, y, 4.935f, .79f, .205f, .025f, NHCol.Red); B(NHMat.PaintChrome, x, y + .06f, 4.91f, .5f, .022f, .025f, NHCol.Chrome); } m.TexBox(NHMat.IcMese, V(3.2f, 1.03f, 5.38f), V(2.72f, .07f, 1.02f), 1.1f, true);
            B(NHMat.Paint, 4.15f, 1.12f, 5.1f, .16f, .12f, .2f, NHCol.Navy); B(NHMat.Paint, 4.15f, 1.21f, 5.14f, .2f, .09f, .07f, NHCol.Navy); B(NHMat.Paint, 4.15f, 1.21f, 4.98f, .2f, .09f, .06f, NHCol.Navy); m.Beam(NHMat.PaintChrome, V(4.15f, 1.18f, 4.95f), V(4.15f, 1.18f, 4.8f), .03f, NHCol.Chrome); m.Beam(NHMat.PaintChrome, V(4.05f, 1.18f, 4.8f), V(4.25f, 1.18f, 4.8f), .018f, NHCol.Chrome);
            B(NHMat.Paint, 2.25f, 1.17f, 5.45f, .5f, .2f, .24f, NHCol.Yellow); B(NHMat.Paint, 2.25f, 1.28f, 5.45f, .52f, .03f, .26f, NHCol.Black); m.Beam(NHMat.PaintChrome, V(2.1f, 1.33f, 5.45f), V(2.4f, 1.33f, 5.45f), .025f, NHCol.Chrome); for (int i = 0; i < 5; i++) m.Beam(NHMat.PaintChrome, V(3 + i * .1f, 1.075f, 5.15f), V(3.03f + i * .1f, 1.075f, 5.33f + i * .025f), .018f, NHCol.Chrome);
            // Alet panosu: anahtarlar, tornavidalar, çekiçler
            m.TexBox(NHMat.IcMese, V(3.2f, 2.05f, 6.84f), V(2.9f, 1.5f, .05f), 1.3f, true); foreach (float y in new[] { 1.28f, 2.82f }) B(NHMat.Paint, 3.2f, y, 6.83f, 2.96f, .05f, .08f, NHCol.DarkGrey);
            for (int i = 0; i < 11; i++) { float x = 1.98f + i * .125f, u = .2f + i * .022f; m.Beam(NHMat.PaintChrome, V(x, 2.65f, 6.79f), V(x, 2.65f - u, 6.79f), .022f, NHCol.Chrome); foreach (float y in new[] { 2.65f, 2.65f - u }) m.Ellipsoid(NHMat.PaintChrome, V(x, y, 6.79f), V(.026f + i * .0015f, .03f, .012f), 9, 6, NHCol.Chrome); }
            for (int i = 0; i < 9; i++) { float x = 2 + i * .15f; NHCol c = i % 3 == 0 ? NHCol.Red : i % 3 == 1 ? NHCol.Amber : NHCol.Blue; m.Cylinder(NHMat.Paint, V(x, 1.92f, 6.78f), .019f, .022f, .12f, 9, c); m.Beam(NHMat.PaintChrome, V(x, 1.92f, 6.78f), V(x, 1.72f, 6.78f), .01f, NHCol.Chrome); }
            for (int i = 0; i < 4; i++) { float x = 3.6f + i * .3f; m.Beam(NHMat.PaintMatte, V(x, 2.6f, 6.78f), V(x, 2.2f, 6.78f), .03f, i % 2 == 0 ? NHCol.Wood : NHCol.Red); B(NHMat.PaintChrome, x, 2.62f, 6.77f, .17f, .06f, .055f, NHCol.Lead); } for (int i = 0; i < 3; i++) m.Lathe(NHMat.Paint, V(3.75f + i * .33f, 1.5f, 6.7f), new[] { new Vector2(.1f, 0), new Vector2(.125f, .02f), new Vector2(.125f, .05f), new Vector2(.1f, .07f) }, 16, i == 1 ? NHCol.Amber : NHCol.Black);
            // Dolu raf: yağ kutuları, koliler, filtreler
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) B(NHMat.Paint, -2.6f + s * 1.35f, 1.1f, 6.45f + e * .24f, .05f, 2.2f, .05f, NHCol.DarkGrey);
            NHCol[] k2 = { NHCol.Red, NHCol.Amber, NHCol.Navy, NHCol.Black, NHCol.Green, NHCol.Teal }; for (int q = 0; q < 4; q++)
            {
                float y = .3f + q * .58f; B(NHMat.Paint, -2.6f, y, 6.45f, 2.76f, .035f, .55f, NHCol.Grey); for (float x = -3.85f; x < -1.35f;)
                {
                    if (r.Chance(.45f)) { NHCol c = k2[r.Int(0, 6)]; int n = r.Int(2, 5); for (int i = 0; i < n && x < -1.35f; i++, x += .17f) { B(NHMat.Paint, x, y + .13f, 6.4f, .14f, .22f, .2f, c); B(NHMat.PaintMatte, x, y + .13f, 6.297f, .11f, .1f, .006f, NHCol.White); m.Cylinder(NHMat.Paint, V(x + .035f, y + .24f, 6.4f), .025f, .025f, .04f, 8, NHCol.Black); } }
                    else if (r.Chance(.5f)) { float w = r.Range(.3f, .45f), h = r.Range(.22f, .4f); B(NHMat.PaintMatte, x + w * .5f - .07f, y + h * .5f + .02f, 6.44f, w, h, .38f, NHCol.Sand); B(NHMat.PaintMatte, x + w * .5f - .07f, y + h + .022f, 6.44f, .06f, .004f, .385f, NHCol.Cream); x += w + .06f; }
                    else { for (int i = 0; i < 3 && x < -1.35f; i++, x += .16f) m.Cylinder(NHMat.Paint, V(x, y + .02f, 6.4f), .065f, .065f, .19f, 14, i % 2 == 0 ? NHCol.Orange : NHCol.White); }
                    x += .05f;
                }
            }
            // Hava hortumu makarası ve yağ lekeleri
            m.Lathe(NHMat.Paint, V(-4.7f, 2.4f, 3.6f), new[] { new Vector2(.1f, 0), new Vector2(.26f, .01f), new Vector2(.27f, .16f), new Vector2(.1f, .17f) }, 18, NHCol.Red); m.Beam(NHMat.PaintMatte, V(-4.5f, 2.4f, 3.7f), V(-4.45f, .5f, 3.5f), .03f, NHCol.Yellow);
        }

        public static bool BosLift(Vector3 p, out Matrix4x4 m) { m = Matrix4x4.identity; float en = 1e9f; lock (hepsi) foreach (List<Birim> l in hepsi.Values) foreach (Birim b in l) if (b.bos) { float u = ((Vector3)b.M.GetColumn(3) - p).sqrMagnitude; if (u < en) { en = u; m = b.M; } } return en < 1e9f; }
        private static long Ucret(NHVehicle v) => 150 + Mathf.RoundToInt(v.Hasar) * 22 / 10 * 10;
        public static bool Yakin(Vector3 p, out string s)
        {
            s = ""; if (me == null) return false; me.yakin = null; me.is1 = null; foreach (Acik a in me.acik) { Vector3 q = a.b.M.inverse.MultiplyPoint3x4(p); if (Mathf.Abs(q.x) < 4.6f && q.z > -8.5f && q.z < 6 && Mathf.Abs(q.y) < 2.5f) { me.yakin = a; break; } } if (me.yakin == null) return false;
            float en = 14 * 14; foreach (NHVehicle v in NHVehicle.All) if (v != null && v.kind == NHVehicle.Kind.Car && !v.polis && v.Hasar > 2) { float u = (v.transform.position - p).sqrMagnitude; if (u < en) { en = u; me.is1 = v; } }
            me.mod = null; if (me.yakin.b.bos) { en = 16 * 16; foreach (NHVehicle v in NHVehicle.All) if (v != null && v.kind == NHVehicle.Kind.Car && !v.polis) { float u = (v.transform.position - p).sqrMagnitude; if (u < en) { en = u; me.mod = v; } } } if (me.mod != null) { s = "[E] Arabayı lifte al: tamir ve modifiye"; return true; }
            s = me.is1 != null ? "[E] Arabayı tamir ettir (" + Ucret(me.is1) + " TL)" : "[E] Ustayla konuş"; return true;
        }
        public static void Kullan() { if (me == null || me.yakin == null) return; if (me.mod != null) { me.pl.shop.Modifiye(me.mod, me.yakin.b.M); return; } if (me.is1 == null) { NHHud.Toast(Laf[me.laf++ % Laf.Length]); return; } NHVehicle v = me.is1; if (!NHSave.Pay(Ucret(v))) return; v.Onar(); NHSes.Cal("door_close", .5f); NHHud.Toast("Usta: Al bakalım, fabrikadan çıktığı gibi. Bir daha bu kadar yorma."); }
    }
}
