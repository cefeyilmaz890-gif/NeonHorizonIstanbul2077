using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Çetelerin gizli depoları: dışarıdan kepengi inik sıradan bir dükkân, içinde paravan bir iş, arkasında gizli geçit, altta ganimet dolu bodrum. Nöbetçiyi uyandırırsan çete kapıda bekler.</summary>
    public static class NHDepo
    {
        public class Yer { public string ad, cete; public NHCol renk; public Color isik; public Vector2 hedef, p; public float yaw; public bool var; }
        public static readonly Yer[] Hepsi =
        {
            new Yer { ad = "Köpük Çamaşırhane", cete = "Kepenkçiler", renk = NHCol.Cyan, isik = new Color(.4f, .95f, 1), hedef = new Vector2(-2600, -1000) }, new Yer { ad = "Kapanmış Berber", cete = "Usturalar", renk = NHCol.Magenta, isik = new Color(1, .3f, .7f), hedef = new Vector2(-3100, 1500) },
            new Yer { ad = "Ağ ve Halat Deposu", cete = "Kara Poyraz", renk = NHCol.Amber, isik = new Color(1, .75f, .35f), hedef = new Vector2(-1900, -2300) }, new Yer { ad = "Televizyon Tamircisi", cete = "Parazitler", renk = NHCol.Violet, isik = new Color(.7f, .5f, 1), hedef = new Vector2(700, 1300) },
            new Yer { ad = "Solgun Çiçekçi", cete = "Dikenler", renk = NHCol.Lime, isik = new Color(.7f, 1, .4f), hedef = new Vector2(600, -1500) }
        };
        private static bool bulundu; public static int Alarm = -1; private static readonly Dictionary<int, float> bos = new Dictionary<int, float>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { bulundu = false; Alarm = -1; bos.Clear(); }
        /// <summary>Hedefe en yakın, yola bakan ve üstünde dükkân olmayan bina duvarı.</summary>
        public static void Bul()
        {
            if (bulundu || NHWorld.Pois == null || NHWorld.Blds == null) return; bulundu = true; int n = 0; foreach (Yer y in Hepsi)
            {
                float en = 420 * 420; for (int i = 0; i < NHWorld.Blds.Length; i++)
                {
                    NHWorld.Bld b = NHWorld.Blds[i]; float u = (new Vector2(b.p.x, b.p.z) - y.hedef).sqrMagnitude; if (u >= en || b.type == 4 || b.type == 6 || b.h < 5 || NHYapi.Gizli(b.p.x, b.p.z)) continue; int k = NHWorld.BRing[b.r0]; for (int e = 0; e < k; e++)
                    {
                        Vector2 c0 = new Vector2(b.p.x, b.p.z), p = c0 + NHCity.P(b.v0 + e), r = c0 + NHCity.P(b.v0 + (e + 1) % k), t = r - p; float L = t.magnitude; if (L < 5 || L > 40) continue; t /= L; Vector2 m = (p + r) * .5f, d = new Vector2(t.y, -t.x); if (NHChunkData.InBld((m + d * .6f).x, (m + d * .6f).y, .1f)) d = -d; Vector2 o = m + d * 1.2f, o2 = m + d * 3; if (NHChunkData.InBld(o.x, o.y, .3f) || NHChunkData.InBld(o2.x, o2.y, .3f)) continue; NHWorld.Edge yol = NHWorld.Nearest(o.x, o.y, 16, 0x7F, out float uz, out _); if (yol == null || uz < 4 || uz > 14) continue;
                        bool dolu = false; int ci = NHWorld.ChunkOf(m.x), cj = NHWorld.ChunkOf(m.y); for (int cy = Mathf.Max(0, cj - 1); cy <= Mathf.Min(39, cj + 1) && !dolu; cy++) for (int cx = Mathf.Max(0, ci - 1); cx <= Mathf.Min(39, ci + 1) && !dolu; cx++) { List<int> l = NHWorld.ChunkPois[cy * 40 + cx]; if (l != null) foreach (int q in l) if ((NHWorld.Pois[q].s - m).sqrMagnitude < 64) { dolu = true; break; } } if (dolu) continue; en = u; y.p = m; y.yaw = Mathf.Atan2(-d.x, -d.y) * Mathf.Rad2Deg; y.var = true; break;
                    }
                }
                if (y.var) n++;
            }
            if (n < Hepsi.Length) Debug.LogWarning("NEON HORIZON: gizli depo " + n + "/" + Hepsi.Length);
        }
        public static IEnumerable<NHOda.Kapi> Kapilar() { Bul(); for (int i = 0; i < Hepsi.Length; i++) if (Hepsi[i].var) yield return new NHOda.Kapi { tur = NHOda.Tur.Depo, no = i, esya = '0', ad = "Kepenkli dükkân", p = Hepsi[i].p, yaw = Hepsi[i].yaw + 180 }; }
        public static void Dis(NHLandmarks.Part p)
        {
            Bul(); foreach (Yer y in Hepsi)
            {
                if (!y.var) continue; p.m.Set(new Vector3(y.p.x, NHWorld.SurfaceY(y.p.x, y.p.y), y.p.y), y.yaw); void B(NHMat m, float a, float b, float c, float w, float h, float d, NHCol k) => p.m.Box(m, new Vector3(a, b, c), new Vector3(w, h, d), k, true); B(NHMat.PaintMatte, 0, 1.45f, -.1f, 3.3f, 2.9f, .16f, NHCol.DarkGrey);
                for (int i = 0; i < 22; i++) p.m.Beam(NHMat.Paint, new Vector3(-1.55f, .12f + i * .118f, -.2f), new Vector3(.45f, .12f + i * .118f, -.2f), .085f, i % 5 == 2 ? NHCol.Lead : NHCol.Grey); B(NHMat.Paint, 1.05f, 1.1f, -.2f, .9f, 2.16f, .07f, NHCol.Lead); for (int i = 0; i < 3; i++) B(NHMat.Paint, 1.05f, .45f + i * .65f, -.245f, .74f, .5f, .02f, NHCol.DarkGrey); B(NHMat.PaintChrome, 1.38f, 1.05f, -.27f, .05f, .16f, .05f, NHCol.LightGrey); B(NHMat.PaintMatte, 1.05f, 1.72f, -.26f, .3f, .08f, .02f, NHCol.Black); B(NHMat.Paint, 0, 2.86f, -.28f, 3.4f, .3f, .34f, NHCol.DarkGrey);
                // Çetenin işareti: bilmeyen için bir karalama
                Vector3[] u = { new Vector3(-.9f, 1.75f, -.262f), new Vector3(-.55f, 1.15f, -.262f), new Vector3(-.2f, 1.75f, -.262f), new Vector3(-.9f, 1.35f, -.262f), new Vector3(-.2f, 1.35f, -.262f) }; p.m.Beam(NHMat.Neon, u[0], u[1], .035f, y.renk); p.m.Beam(NHMat.Neon, u[1], u[2], .035f, y.renk); p.m.Beam(NHMat.Neon, u[3], u[4], .03f, y.renk); B(NHMat.Lamp, 1.05f, 2.42f, -.3f, .26f, .1f, .12f, NHCol.Orange); B(NHMat.IcKaraAhsap, -2.1f, .3f, -.5f, .7f, .6f, .6f, NHCol.White); B(NHMat.IcKaraAhsap, -2.05f, .82f, -.48f, .55f, .45f, .5f, NHCol.White);
            }
            p.m.Reset();
        }
        public static bool Bos(int no) => bos.TryGetValue(no, out float t) && Time.realtimeSinceStartup - t < 1500; public static void Al(int no) => bos[no] = Time.realtimeSinceStartup;
        /// <summary>Alarmla dışarı çıkıldıysa çete kapıda.</summary>
        public static void Cikti(Vector3 p, float yaw) { if (Alarm < 0) return; int a = Alarm; Alarm = -1; Vector3 d = Quaternion.Euler(0, yaw, 0) * Vector3.forward; Vector3 q = p + d * 13; q.y = NHWorld.SurfaceY(q.x, q.z); NHLootFight.Spawn(q, 4, NHTaraf.Cete, 2, true, true, 5); NHHud.Toast(Hepsi[a].cete + " kapıda. Buradan çıkış pahalı olacak."); }
    }

    public partial class NHOda
    {
        private void Depo(Kapi k)
        {
            NHDepo.Yer y = NHDepo.Hepsi[k.no]; dr = new NHRng(k.no * 57 + k.esya); if (k.esya == '0') DParavan(k.no, y); else DBodrum(k.no, y); EtiketTazele();
        }
        private void DGec(int no, char kat) { NHDepo.Yer y = NHDepo.Hepsi[no]; NHSes.Cal("door_open", .5f); Gir(new Kapi { tur = Tur.Depo, no = no, esya = kat, ad = kat == '0' ? y.ad : y.cete + " deposu", p = y.p, yaw = y.yaw + 180 }); }
        private void Hazne(int no, int i, float x, float z, string yazi, NHLootSource s, float sans, int para)
        {
            int id = no * 10 + i; Do(x, 1, z, 1.5f, yazi, () =>
            {
                if (NHDepo.Bos(id)) { NHHud.Toast("Boş. Burayı sen boşalttın."); return; } NHDepo.Al(id); NHRng q = new NHRng((int)(Time.realtimeSinceStartup * 100) + id); int n = 0; for (int e = 0; e < 2; e++) { NHLootItem it = NHLoot.Roll(ref q, s, sans, NHZorluk.Zor); if (it != null) n += NHLootSystem.Collect(it) > 0 ? 1 : 0; } if (para > 0) NHSave.Earn(para);
                if (NHDepo.Alarm < 0 && Random.value < .38f) { NHDepo.Alarm = no; NHSes.Cal("smoke_detector_chirp", .7f); NHHud.Toast("Nöbetçi gözünü açtı ve telefonuna sarıldı. Dışarıda bekleyecekler."); } else NHHud.Toast(para > 0 ? "Topladın: " + para.ToString("N0") + " TL ve ne bulduysan. Nöbetçi hâlâ horluyor." : "Topladın. Nöbetçi hâlâ horluyor.");
            });
        }
        private void DParavan(int no, NHDepo.Yer y)
        {
            const float w = 7, d = 6.4f, h = 2.9f; Oda3(w, d, h, no == 0 ? NHMat.IcMermerGri : no == 1 ? NHMat.IcDama : no == 2 ? NHMat.Concrete : no == 3 ? NHMat.IcEskiMese : NHMat.IcTerrazzo, 1.6f, no == 2 ? NHMat.IcEskiMese : NHMat.IcSiva, 2, true); GirisKapisi(-d * .5f, 1.1f, 2.2f, NHMat.IcKaraAhsap); foreach (int q in new[] { -1, 1 }) { B(NHMat.Paint, q * 1.7f, h - .05f, 0, .2f, .07f, 2.6f, NHCol.DarkGrey); B(NHMat.Lamp, q * 1.7f, h - .09f, 0, .12f, .02f, 2.5f, NHCol.WarmWhite); } Isik(0, 2.4f, -.6f, new Color(1, .86f, .66f), 6, .85f); Isik(2, 1.6f, 2.4f, y.isik, 3, .7f); DDolgu(no, y, w, d, h);
            // Gizli geçit: kayan dolabın arkasında çelik kapı
            const float gx = 1.9f, gz = 3.12f; B(NHMat.Paint, gx, 1.05f, gz, 1.1f, 2.1f, .08f, NHCol.Lead); for (int i = 0; i < 3; i++) B(NHMat.Paint, gx, .4f + i * .65f, gz - .05f, .9f, .5f, .02f, NHCol.DarkGrey); B(NHMat.Neon, gx, 2.18f, gz - .04f, 1.1f, .03f, .03f, y.renk); Transform pan = new GameObject("Dolap").transform; pan.SetParent(oda.transform, false); pan.localPosition = V(gx, 0, gz - .24f); NHMeshBuilder m = new NHMeshBuilder(); m.TexBox(NHMat.IcKaraAhsap, new Vector3(0, 1.12f, .14f), new Vector3(1.5f, 2.24f, .04f), 1); foreach (int q in new[] { -1, 1 }) m.TexBox(NHMat.IcKaraAhsap, new Vector3(q * .74f, 1.12f, 0), new Vector3(.05f, 2.24f, .32f), 1);
            for (int r = 0; r < 5; r++) { float yy = .06f + r * .52f; m.TexBox(NHMat.IcKaraAhsap, new Vector3(0, yy, 0), new Vector3(1.46f, .04f, .32f), 1); if (r < 4) for (int i = 0; i < 8; i++) { float u = -.6f + i * .172f; NHCol kk = (NHCol)((int)NHCol.P0 + dr.Int(0, 14)); if (no == 3) m.Box(NHMat.Paint, new Vector3(u, yy + .14f, -.02f), new Vector3(.14f, .24f, .2f), i % 2 == 0 ? NHCol.DarkGrey : NHCol.WoodDark, true); else if (no == 2) m.Lathe(NHMat.PaintMatte, new Vector3(u, yy + .02f, 0), new[] { new Vector2(.075f, 0), new Vector2(.08f, .09f), new Vector2(.075f, .18f), new Vector2(.03f, .18f) }, 14, i % 2 == 0 ? NHCol.Cream : NHCol.Orange); else m.Lathe(NHMat.Paint, new Vector3(u, yy + .02f, 0), new[] { new Vector2(.05f, 0), new Vector2(.055f, .03f), new Vector2(.055f, .2f), new Vector2(.022f, .26f), new Vector2(.022f, .32f), new Vector2(0, .32f) }, 14, kk); } } m.ToObject("Dolap", pan, false);
            bool acik = false; float ac = 0; canli = t => { if (pan == null) return; ac = Mathf.MoveTowards(ac, acik ? 1 : 0, Time.deltaTime * .7f); pan.localPosition = V(gx - 1.62f * Mathf.SmoothStep(0, 1, ac), 0, gz - .24f); }; void Ac() { if (acik) return; acik = true; NHSes.Cal("relay_click", .7f); NHHud.Toast("Dolap yana kaydı. Arkasından serin bir hava geliyor."); Do(gx, 1, gz - .9f, 1.2f, "[E] Bodruma in", () => DGec(no, 'a')); }
            // Paravan iş
            if (no == 0)
            {
                for (int i = 0; i < 5; i++) { float z = -1.9f + i * .95f; Yerel(-3.05f, 0, z, -90, () => { B(NHMat.Paint, 0, .5f, 0, .8f, 1, .7f, NHCol.White, true); B(NHMat.Paint, 0, .93f, -.36f, .76f, .12f, .02f, NHCol.LightGrey); b.Beam(NHMat.PaintChrome, V(0, .46f, -.35f), V(0, .46f, -.4f), .54f, NHCol.Chrome); b.Beam(NHMat.IcCam, V(0, .46f, -.39f), V(0, .46f, -.42f), .42f, i == 3 ? NHCol.Lime : NHCol.Navy); B(NHMat.Neon, .26f, .93f, -.375f, .1f, .03f, .01f, i == 3 ? NHCol.Red : NHCol.Lime); B(NHMat.PaintMatte, -.2f, .93f, -.38f, .07f, .07f, .03f, NHCol.DarkGrey); }); } Do(-2.4f, .8f, -1.9f, 1, "[E] Makineye bak", () => NHHud.Toast("İçinde tek bir çorap dönüyor.")); Do(-2.4f, .8f, .95f, .95f, "[E] Hiç durmayan makineyi kapat", Ac); K(NHMat.IcMese, 2.4f, .82f, -.6f, 1, .06f, 2, 1, true); foreach (float z in new[] { -1.4f, .2f }) B(NHMat.PaintChrome, 2.4f, .4f, z, .8f, .8f, .06f, NHCol.LightGrey); for (int i = 0; i < 5; i++) B(NHMat.IcKadife, 2.4f, .88f + i * .06f, -.9f, .5f, .055f, .36f, NHCol.White); Mob("wicker_basket_02", 2.4f, .85f, 0, 0, 1, false);
            }
            else if (no == 1)
            {
                for (int i = 0; i < 2; i++) { float z = -1.2f + i * 2; Mob("barbershopchair_01", -1.9f, 0, z, -90); Yerel(-3.42f, 0, z, -90, () => { B(NHMat.IcKaraAhsap, 0, 1.55f, 0, 1.1f, 1.3f, .05f, NHCol.White); B(NHMat.PaintChrome, 0, 1.55f, -.03f, .98f, 1.18f, .01f, NHCol.LightGrey); K(NHMat.IcMermerBeyaz, 0, .8f, -.16f, 1.3f, .05f, .34f, 1); for (int q = 0; q < 5; q++) b.Lathe(NHMat.IcCam, V(-.45f + q * .2f, .825f, -.12f), new[] { new Vector2(.03f, 0), new Vector2(.035f, .12f), new Vector2(.012f, .16f), new Vector2(.014f, .2f) }, 12, (NHCol)((int)NHCol.P0 + q * 2)); }); } Do(-2.6f, 1.2f, -1.2f, 1, "[E] Aynaya bak", () => NHHud.Toast("Ayna tozlu. Ama biri kenarındaki parmak izlerini silmiş.")); Do(-2.6f, 1.2f, .8f, 1, "[E] Usturayı üçüncü çengele as", Ac); Mob("vintage_grandfather_clock_01", 3.1f, 0, -.4f, -90); Mob("dining_chair_02", 3, 0, -1.8f, -90); Mob("standing_picture_frame_01", 3, 0, .9f, -110, 1, false);
            }
            else if (no == 2)
            {
                for (int i = 0; i < 6; i++) b.Lathe(NHMat.PaintMatte, V(-2.6f + i % 2 * .8f, i / 4 * .22f, -1.8f + i % 4 * 1), new[] { new Vector2(.2f, 0), new Vector2(.36f, .02f), new Vector2(.4f, .11f), new Vector2(.36f, .2f), new Vector2(.2f, .22f), new Vector2(.17f, .11f), new Vector2(.2f, 0) }, 26, i % 2 == 0 ? NHCol.Cream : NHCol.Orange); for (int i = 0; i < 15; i++) for (int j = 0; j < 2; j++) { float z = -2.6f + i * .34f; b.Beam(NHMat.PaintMatte, V(-3.44f, 2.6f, z), V(-3.4f, .9f, z + (j == 0 ? .8f : -.8f)), .012f, NHCol.Teal); } for (int i = 0; i < 5; i++) b.Ellipsoid(NHMat.Paint, V(-3.3f, 2.4f - i % 2 * .5f, -2 + i), V(.1f, .1f, .1f), 14, 10, i % 2 == 0 ? NHCol.Red : NHCol.White); Mob("lifebuoy", 3.4f, 1.7f, -1, -90, 1, false); Mob("ship_pinnace", 2.4f, .88f, -.4f, 70, .018f, false); K(NHMat.IcEskiMese, 2.4f, .84f, -.4f, 1.2f, .07f, 2, 1, true); foreach (float z in new[] { -1.2f, .4f }) K(NHMat.IcEskiMese, 2.4f, .4f, z, 1, .8f, .1f, 1); Do(-2, 1, -1, 1.1f, "[E] Halatı çek", () => NHHud.Toast("Sadece halat. Ellerin tuz koktu.")); Do(2, 1, -.4f, 1.3f, "[E] Maket teknenin dümenini çevir", Ac);
            }
            else if (no == 3)
            {
                for (int i = 0; i < 9; i++) { float z = -2.2f + i % 3 * 1.25f, yy = i / 3 * .72f; Yerel(-3, yy, z, -90, () => { B(NHMat.PaintMatte, 0, .34f, 0, .9f, .66f, .6f, i % 2 == 0 ? NHCol.WoodDark : NHCol.DarkGrey); B(NHMat.PaintMatte, -.1f, .36f, -.31f, .62f, .5f, .02f, NHCol.Black); b.Ellipsoid(NHMat.Neon, V(-.1f, .36f, -.315f), V(.27f, .21f, .02f), 20, 12, i == 4 ? NHCol.Lime : i % 3 == 0 ? NHCol.Cyan : NHCol.Navy); foreach (float q in new[] { .5f, .34f }) b.Beam(NHMat.PaintChrome, V(.33f, q, -.3f), V(.33f, q, -.34f), .07f, NHCol.LightGrey); }); } c.Box(Matrix4x4.identity, V(-3, 1.1f, -.95f), V(.7f, 2.2f, 3.6f)); Do(-2.3f, 1, -2.2f, 1, "[E] Kanalı değiştir", () => NHHud.Toast("Karıncalı ekran. Karıncalar sola doğru yürüyor.")); Do(-2.3f, 1, -.9f, .9f, "[E] Yeşil ekranın düğmesini çevir", Ac); K(NHMat.IcMese, 2.5f, .84f, -.8f, 1.1f, .06f, 2.4f, 1, true); foreach (float z in new[] { -1.8f, .2f }) B(NHMat.PaintMatte, 2.5f, .4f, z, .9f, .8f, .06f, NHCol.DarkGrey); Mob("cassette_player", 2.4f, .87f, -.3f, -80, 1, false); Mob("magnifying_glass_01", 2.3f, .87f, -1.1f, 20, 1, false); for (int i = 0; i < 6; i++) B(NHMat.Paint, 2.2f + i % 3 * .22f, .885f, -1.5f + i / 3 * .2f, .15f, .03f, .12f, i % 2 == 0 ? NHCol.Green : NHCol.DarkGrey);
            }
            else
            {
                for (int i = 0; i < 9; i++) { float x = -3 + i / 5 * .7f, z = -2 + i % 5 * .9f; b.Lathe(NHMat.Paint, V(x, 0, z), new[] { new Vector2(.13f, 0), new Vector2(.18f, .4f), new Vector2(.16f, .4f), new Vector2(.14f, .3f), new Vector2(.01f, .3f) }, 18, i % 2 == 0 ? NHCol.Lead : NHCol.Teal); for (int q = 0; q < 9; q++) { float a = q * 2.4f; Vector3 t = V(x + Mathf.Cos(a) * (.06f + q * .018f), .72f + q % 3 * .09f, z + Mathf.Sin(a) * (.06f + q * .018f)); b.Beam(NHMat.PaintMatte, V(x, .34f, z), t, .012f, NHCol.Leaf2); b.Ellipsoid(NHMat.PaintMatte, t, V(.05f, .04f, .05f), 10, 7, i == 7 ? NHCol.Violet : i % 3 == 0 ? NHCol.Brick : i % 3 == 1 ? NHCol.Cream : NHCol.Orange); } } Do(-2.2f, .8f, -1.6f, 1.1f, "[E] Çiçekleri kokla", () => NHHud.Toast("Kumaş. Hepsi kumaş. Toz kokuyor.")); Do(-1.8f, .8f, .7f, 1, "[E] Mor demeti vazoda çevir", Ac); K(NHMat.IcEskiMese, 2.5f, .86f, -.6f, 1.1f, .08f, 2, 1, true); foreach (float z in new[] { -1.4f, .2f }) K(NHMat.IcEskiMese, 2.5f, .4f, z, .9f, .8f, .1f, 1); Mob("cashregister_01", 2.6f, .9f, -.2f, -90, 1, false); Mob("brass_vase_01", 2.5f, .9f, -1.1f, 0, 1, false);
            }
            Mob("ceiling_fan", 0, h, -.4f, 0, .8f, false); if (NHDepo.Bos(no * 10)) Ac();
        }
        /// <summary>Dolu raf: kutu, şişe, deterjan, kitap; türe göre renk.</summary>
        private void DoluRaf(float x, float z, float yaw, float w, int kat, int tur) => Yerel(x, 0, z, yaw, () =>
        {
            foreach (int s in new[] { -1, 1 }) K(NHMat.IcKaraAhsap, s * w * .5f, kat * .26f, 0, .05f, kat * .52f + .1f, .36f, 1); B(NHMat.IcKaraAhsap, 0, kat * .26f, .17f, w, kat * .52f + .1f, .02f, NHCol.WoodDark); c.Box(b.M, V(0, kat * .26f, 0), V(w, kat * .52f, .4f));
            for (int k = 0; k <= kat; k++) { float y = .05f + k * .52f; K(NHMat.IcKaraAhsap, 0, y, 0, w, .035f, .34f, 1); if (k == kat) break; for (float u = -w * .5f + .12f; u < w * .5f - .1f;) { float e = dr.Range(.08f, .2f), q = dr.Range(.14f, .36f); NHCol r = tur == 0 ? new[] { NHCol.White, NHCol.Cyan, NHCol.Blue, NHCol.Orange, NHCol.Cream }[dr.Int(0, 5)] : tur == 2 ? new[] { NHCol.Orange, NHCol.WoodDark, NHCol.Teal, NHCol.Cream, NHCol.Lead }[dr.Int(0, 5)] : tur == 3 ? new[] { NHCol.DarkGrey, NHCol.Black, NHCol.Grey, NHCol.WoodDark, NHCol.Lead }[dr.Int(0, 5)] : (NHCol)((int)NHCol.P0 + dr.Int(0, 14)); if (dr.Chance(.35f)) b.Lathe(NHMat.Paint, V(u + e * .5f, y + .02f, -.02f), new[] { new Vector2(e * .42f, 0), new Vector2(e * .46f, q * .1f), new Vector2(e * .44f, q * .75f), new Vector2(e * .18f, q * .9f), new Vector2(e * .18f, q), new Vector2(0, q) }, 14, r); else { B(NHMat.PaintMatte, u + e * .5f, y + .02f + q * .5f, 0, e * .92f, q, .24f, r); B(NHMat.PaintMatte, u + e * .5f, y + .02f + q * .6f, -.122f, e * .6f, q * .25f, .004f, NHCol.Cream); } u += e + dr.Range(.01f, .05f); } }
        });
        /// <summary>Paravan dükkânın duvarları ve arkası: lambri, raflar, tablolar, eski eşya.</summary>
        private void DDolgu(int no, NHDepo.Yer y, float w, float d, float h)
        {
            NHMat l = no == 0 ? NHMat.IcFayans : NHMat.IcLambri; if (no != 2) { foreach (int s in new[] { -1, 1 }) { K(l, s * (w * .5f - .02f), .55f, 0, .05f, 1.1f, d, 1.2f); B(NHMat.IcKaraAhsap, s * (w * .5f - .04f), 1.12f, 0, .07f, .05f, d, NHCol.WoodDark); } K(l, -1.2f, .55f, d * .5f - .02f, 4.6f, 1.1f, .05f, 1.2f); B(NHMat.IcKaraAhsap, -1.2f, 1.12f, d * .5f - .04f, 4.6f, .05f, .07f, NHCol.WoodDark); }
            DoluRaf(-2.3f, 2.92f, 0, 1.9f, 4, no); DoluRaf(-.3f, 2.92f, 0, 1.7f, 4, no); DoluRaf(3.24f, 1.6f, 90, 1.6f, 4, no); K(no % 2 == 0 ? NHMat.IcHaliBej : NHMat.IcHaliLacivert, 0, .012f, -.6f, 2.4f, .012f, 3.2f, 1.5f); Mob("wall_clock", 3.42f, 2.1f, -1.6f, -90, 1, false); Mob("vintage_telephone_wall_clock", 3.4f, 1.5f, -2.5f, -90, 1, false); Mob("hanging_picture_frame_01", -1.6f, 1.8f, -3.12f, 180, 1, false); for (int i = 0; i < 4; i++) B(NHMat.PaintMatte, -2.9f + i % 2 * .5f, 1.5f + i / 2 * .55f, -3.17f, .38f, .48f, .008f, i % 3 == 0 ? y.renk : i % 3 == 1 ? NHCol.Cream : NHCol.Brick);
            Kasa3(1.2f, 0, -2.6f, 12, .7f, y.renk); Kasa3(1.25f, .5f, -2.6f, -8, .6f, y.renk); Mob("wooden_stool_02", 1.5f, 0, .4f, 20); Mob("geri_donusum", -.9f, 0, -2.8f, 180); b.Beam(NHMat.Neon, V(-3.4f, 2.62f, 3.12f), V(.9f, 2.62f, 3.12f), .025f, y.renk); Kim(new[] { 4, 3, 7, 13, 16 }[no], 1.3f, 0, 1.3f, 215, 4); Do(1.3f, 1, 1.3f, 1, "[E] Dükkâncıyla konuş", () => NHHud.Toast(new[] { "Kadın: Makineler dolu. Hep dolu. Başka yere git yavrum.", "Berber: Kapalıyız. On iki yıldır kapalıyız.", "Adam: Halat mı lazım? Yok. Bakma sen duvardakilere.", "Tamirci: Televizyon kalmadı, kanal kaldı. Dokunma yalnız.", "Çiçekçi: Mor demete dokunma evladım, o satılık değil." }[no]));
        }
        private void Kasa3(float x, float y, float z, float yaw, float s, NHCol k) => Yerel(x, y, z, yaw, () => { K(NHMat.IcEskiMese, 0, .35f * s, 0, 1.1f * s, .7f * s, .7f * s, 1); foreach (int q in new[] { -1, 1 }) { B(NHMat.PaintMatte, q * .5f * s, .35f * s, 0, .06f, .72f * s, .74f * s, NHCol.WoodDark); B(NHMat.PaintMatte, 0, (.35f + q * .3f) * s, 0, 1.14f * s, .07f, .74f * s, NHCol.WoodDark); } B(NHMat.PaintMatte, 0, .35f * s, -.36f * s, .3f * s, .16f * s, .01f, k); c.Box(b.M, V(0, .35f * s, 0), V(1.1f, .7f, .7f) * s); });
        private void Deste(float x, float y, float z, int n) { for (int i = 0; i < n; i++) { float a = x + i % 6 * .17f, e = z + i / 6 % 3 * .1f, t = y + i / 18 * .035f; B(NHMat.PaintMatte, a, t + .015f, e, .155f, .03f, .075f, i % 3 == 0 ? NHCol.Leaf3 : NHCol.Teal); B(NHMat.PaintMatte, a, t + .016f, e, .03f, .032f, .077f, NHCol.Cream); } }
        private void DBodrum(int no, NHDepo.Yer y)
        {
            const float w = 15, d = 11, h = 3.3f; Oda3(w, d, h, NHMat.Concrete, 2.5f, no % 2 == 0 ? NHMat.Concrete : NHMat.IcKafeTas, 2.2f, true); giris = V(0, -50, 0); girisNokta = V(-5.5f, .1f, -d * .5f + 1.5f);
            Yerel(-5.5f, 0, -d * .5f + .06f, 180, () => { B(NHMat.Paint, 0, 1.05f, 0, 1.1f, 2.1f, .1f, NHCol.Lead); for (int i = 0; i < 3; i++) B(NHMat.Paint, 0, .4f + i * .65f, -.06f, .9f, .5f, .02f, NHCol.DarkGrey); B(NHMat.Neon, 0, 2.2f, -.04f, 1.1f, .04f, .03f, y.renk); }); Do(-5.5f, 1, -d * .5f + .9f, 1.2f, "[E] Yukarı çık", () => DGec(no, '0'));
            foreach (float x in new[] { -2.5f, 2.5f }) foreach (float z in new[] { -2, 2.4f }) { K(NHMat.Concrete, x, h * .5f, z, .42f, h, .42f, 1.5f, true); B(NHMat.Neon, x, 1.5f, z - .22f, .03f, 1.6f, .02f, y.renk); } Boru(-7.4f, 7.4f, 3, -4.9f, .1f, NHCol.Lead); Boru(-7.4f, 7.4f, 2.8f, 5.1f, .08f, NHCol.Brick); for (int i = 0; i < 4; i++) { float x = -5.4f + i * 3.6f; b.Beam(NHMat.PaintMatte, V(x, h, .2f), V(x, h - .5f, .2f), .015f, NHCol.Black); b.Lathe(NHMat.Paint, V(x, h - .72f, .2f), new[] { new Vector2(.28f, 0), new Vector2(.08f, .18f), new Vector2(.04f, .24f) }, 20, NHCol.DarkGrey); b.Ellipsoid(NHMat.Lamp, V(x, h - .72f, .2f), V(.07f, .07f, .07f), 12, 8, NHCol.WarmWhite); } Isik(-4, 2.3f, .2f, new Color(1, .78f, .5f), 6.5f, 1.25f); Isik(3.4f, 2.3f, .2f, new Color(1, .78f, .5f), 6.5f, 1.25f); Isik(0, 2.2f, 4.4f, y.isik, 7, 1.8f); Isik(6.4f, 1.8f, -4, y.isik, 5, 1.1f); K(NHMat.Concrete, 0, h - .02f, 0, w, .04f, d, 2.5f); for (int i = 0; i < 5; i++) K(NHMat.IcEskiMese, -6 + i * 3, h - .14f, 0, .22f, .24f, d, 1); K(NHMat.IcHaliBej, -5.4f, .012f, 1.6f, 3, .012f, 3, 1.5f); for (int i = 0; i < 4; i++) { b.Beam(NHMat.PaintMatte, V(-7 + i * 4, .02f, -3 + i % 2 * 5), V(-4 + i * 3.6f, .02f, -2.4f + i % 3 * 2), .03f, NHCol.Black); } Etiket(y.cete.ToUpper(new System.Globalization.CultureInfo("tr-TR")), 0, 2.4f, d * .5f - .08f, .46f, 0, y.isik, 6);
            // Nöbetçi: koltukta uyuyor
            Mob("Sofa_01", -6.6f, 0, 1.4f, 90); Kim(8 + no, -6.5f, 0, 1.4f, 90, 1); Mob("television_02", -4.2f, .6f, 1.4f, -90, 1, false); K(NHMat.IcEskiMese, -4.2f, .3f, 1.4f, .6f, .6f, 1.1f, 1, true); for (int i = 0; i < 5; i++) b.Cylinder(NHMat.IcCam, V(-5.4f + i % 3 * .13f, 0, 2.3f + i / 3 * .16f), .035f, .033f, .24f, 12, NHCol.Green); Do(-5.7f, 1, 1.4f, 1.1f, "[E] Nöbetçiye bak", () => NHHud.Toast(NHDepo.Alarm == no ? "Artık uyumuyor. Göz göze geldiniz. İkiniz de bir şey demediniz." : "Ağzı açık uyuyor. Kucağında yarım tost."));
            for (int i = 0; i < 9; i++) Kasa3(5.4f + i % 3 * .8f, i / 6 * .7f, -4.7f + i / 3 % 2 * .8f + (i >= 6 ? .1f : 0), i * 7 % 12 - 6, 1, y.renk); DoluRaf(-6.2f, 5.2f, 0, 2, 4, no); for (int i = 0; i < (no == 4 ? 2 : 3); i++) DoluRaf(-3.9f + i * 2.15f, 5.2f, 0, 2, 4, (no + i) % 4); for (int i = 0; i < 3; i++) DoluRaf(-7.2f, -4.2f + i * 1.7f, -90, 1.6f, 4, 3 - i); for (int i = 0; i < 4; i++) DoluRaf(-3.4f + i * 2.1f, -5.2f, 180, 2, 3, i);
            if (no == 0)
            {
                foreach (float x in new[] { 0, 4.6f }) { K(NHMat.IcEskiMese, x, .78f, 0, 2.6f, .06f, 1.2f, 1, true); foreach (int q in new[] { -1, 1 }) B(NHMat.PaintMatte, x + q * 1.1f, .38f, 0, .08f, .76f, 1, NHCol.DarkGrey); Deste(x - 1.1f, .81f, -.35f, 60); Deste(x + .15f, .81f, -.35f, 44); B(NHMat.Paint, x + .1f, .95f, .35f, .36f, .28f, .3f, NHCol.LightGrey); B(NHMat.Neon, x + .1f, 1.02f, .195f, .2f, .06f, .01f, NHCol.Lime); } Mob("kasa_silah", 6.9f, 0, 2.6f, -90);
            }
            else if (no == 1)
            {
                Mob("barbershopchair_01", .8f, 0, .4f, 200); for (int i = 0; i < 7; i++) { float x = 3.4f + i * .55f; b.Beam(NHMat.PaintChrome, V(x, 2.4f, 4.9f), V(x, 2.05f, 4.9f), .02f, NHCol.LightGrey); b.Beam(NHMat.PaintChrome, V(x, 2.05f, 4.9f), V(x + .03f, 1.7f, 4.85f), .11f, i % 2 == 0 ? NHCol.DarkGrey : NHCol.Chrome); b.Ellipsoid(NHMat.Neon, V(x + .03f, 1.7f, 4.85f), V(.05f, .05f, .05f), 10, 8, y.renk); b.Beam(NHMat.PaintChrome, V(x + .03f, 1.7f, 4.85f), V(x, 1.35f, 4.78f), .085f, i % 2 == 0 ? NHCol.DarkGrey : NHCol.Chrome); for (int q = 0; q < 4; q++) b.Beam(NHMat.PaintChrome, V(x - .03f + q * .02f, 1.35f, 4.78f), V(x - .045f + q * .03f, 1.2f, 4.74f), .016f, NHCol.LightGrey); } B(NHMat.PaintChrome, 5, 2.4f, 4.9f, 4, .05f, .05f, NHCol.LightGrey); LabTezgah(3.8f, .6f, NHSirket.Hepsi[1]); Mob("tool_cart", -.6f, 0, 1.4f, 30); Mob("medical_box", 4, .95f, .3f, 0, 1, false);
            }
            else if (no == 2)
            {
                for (int i = 0; i < 7; i++) Kasa3(-.6f + i % 4 * 1.5f, i / 4 * .85f, .3f + i % 2 * .5f, i * 23 % 40 - 20, 1.2f, NHCol.Amber); for (int i = 0; i < 4; i++) { b.Lathe(NHMat.Paint, V(1.2f + i * .7f, 0, 3.9f), new[] { new Vector2(.28f, 0), new Vector2(.29f, .3f), new Vector2(.3f, .32f), new Vector2(.29f, .34f), new Vector2(.29f, .6f), new Vector2(.3f, .62f), new Vector2(.29f, .64f), new Vector2(.28f, .9f), new Vector2(.01f, .9f) }, 26, i % 2 == 0 ? NHCol.Blue : NHCol.Brick); c.Box(Matrix4x4.identity, V(1.2f + i * .7f, .45f, 3.9f), V(.6f, .9f, .6f)); } Mob("ocean_buoy", 6.4f, 0, 3.8f, 0, .5f);
            }
            else if (no == 3)
            {
                for (int i = 0; i < 6; i++) Kabin(2 + i * .82f, 3.8f, 0, i % 2 == 0 ? NHCol.Violet : NHCol.Cyan, i); K(NHMat.IcKaraAhsap, 1.6f, .74f, .2f, 4.4f, .06f, 1, 1, true); foreach (int q in new[] { -1, 1 }) B(NHMat.PaintMatte, 1.6f + q * 2, .37f, .2f, .06f, .74f, .9f, NHCol.DarkGrey); for (int i = 0; i < 5; i++) { Ekran3(-.2f + i * .9f, 1.12f, .4f, .82f, .48f, i % 2 == 0 ? NHCol.Violet : NHCol.Lime, 70 + i); if (i < 3) Ekran3(.7f + i * .9f, 1.64f, .42f, .82f, .48f, NHCol.Cyan, 80 + i); } Koltuk3(1.2f, -.8f, 10, NHCol.Black); Koltuk3(2.8f, -.8f, -20, NHCol.Black);
            }
            else
            {
                string[] s = { "silah_taarruz", "silah_pompali", "silah_suikast", "silah_vr80" }; B(NHMat.PaintMatte, 3.4f, 1.7f, 5.42f, 6, 1.8f, .04f, NHCol.DarkGrey); for (int i = 0; i < 8; i++) Mob(s[i % 4], 1.2f + i % 4 * 1.45f, 1.3f + i / 4 * .6f, 5.3f, 0, 1, false); for (int i = 0; i < 4; i++) Mob("sandik_mermi", .2f + i * 1.1f, 0, .2f, i * 12 - 10); K(NHMat.IcEskiMese, 4.8f, .8f, 0, 1.2f, .08f, 2.4f, 1, true); foreach (int q in new[] { -1, 1 }) K(NHMat.IcEskiMese, 4.8f, .38f, q, 1, .76f, .1f, 1); Mob("silah_tabanca_yatik", 4.7f, .85f, -.5f, 40, 1, false); Mob("mermi_kutu", 4.9f, .85f, .4f, 0, 1, false); Mob("hedef_kagit", 7.2f, 0, 2.6f, -90);
            }
            Hazne(no, 0, 5.6f, -3.3f, "[E] Sandıkları aç", NHLootSource.Depo, .35f, 0); Hazne(no, 1, no == 0 ? 4.6f : 4.6f, no == 3 ? 2.9f : -1.1f, no == 0 ? "[E] Desteleri çantaya doldur" : no == 1 ? "[E] Siber parçaları al" : no == 2 ? "[E] Kaçak malı al" : no == 3 ? "[E] Sunucuyu sök" : "[E] Silah tezgâhını boşalt", no == 4 ? NHLootSource.Cete : NHLootSource.Sirket, .5f, no == 0 ? 6500 : 1800); Hazne(no, 2, 0, 4, "[E] Rafları karıştır", NHLootSource.Depo, .2f, 400);
        }
    }
}
