using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    public enum NHOlayTur { Kaza, Cete, Kapkac, Soygun, Yangin, Kesinti, YoldaKalan, Dugun, Arizali, Say }

    /// <summary>Sokakta kendiliğinden çıkan olaylar. Aynı anda en çok bir tane; oyuncu uzaklaşınca ya da süresi dolunca toplanır.</summary>
    public class NHOlaylar : MonoBehaviour
    {
        private class Kisi { public NHHumanoid h; public Vector3 p; public float yaw, hiz, t; public int poz; public NHSurucu yok; public List<Vector2> yol; public int i; }
        private class Olay
        {
            public NHOlayTur tur; public Vector3 yer, yon, sag; public float t, sure = 150, menzil = 260; public string ipucu = ""; public System.Action kullan; public System.Action<float> adim; public Vector3 nokta; public float yaricap = 2.6f; public bool bitti;
            public readonly List<GameObject> esya = new List<GameObject>(); public readonly List<Kisi> kisi = new List<Kisi>(); public readonly List<NHVehicle> arac = new List<NHVehicle>(); public readonly List<NHPolis.Tepe> tepe = new List<NHPolis.Tepe>(); public readonly List<NHLootFight.Squad> grup = new List<NHLootFight.Squad>(); public readonly List<NHSurucu> surucu = new List<NHSurucu>();
        }
        private static NHOlaylar me; private NHPlayer pl; private NHHud hud; private NHTraffic tr; private NHAtmosphere atmo; private Transform kok; private Olay o; private float bekle = 75; private int son = -1; private float kesinti; private Material alev;
        public static string Etkin => me == null || me.o == null ? "" : me.o.tur.ToString(); public static Vector3 Yer => me == null || me.o == null ? Vector3.zero : me.o.yer;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { me = null; NHMaterials.Kesinti = 0; }
        public static NHOlaylar Kur(Transform kok, NHPlayer p, NHHud h, NHTraffic t, NHAtmosphere a) { GameObject g = new GameObject("Olaylar"); g.transform.SetParent(kok, false); NHOlaylar x = g.AddComponent<NHOlaylar>(); me = x; x.pl = p; x.hud = h; x.tr = t; x.atmo = a; x.kok = kok; return x; }
        private void OnDestroy() { if (me == this) me = null; if (alev != null) Destroy(alev); }

        // ------------------------------------------------------------ SAHNE KURMA
        /// <summary>Oyuncunun 60-150 m çevresinde, düz bir cadde parçası. sag: oyuncunun yürüyebileceği kaldırım tarafı.</summary>
        private bool YolBul(out NHWorld.Edge e, out float s, out Vector3 p, out Vector3 d, float en = 60, float cok = 150)
        {
            Vector3 c = pl.WorldPos, f = pl.Vehicle != null && pl.Vehicle.Speed > 5 ? pl.Vehicle.vel.normalized * 90 : Vector3.zero; for (int k = 0; k < 24; k++)
            {
                float a = Random.Range(0, 6.283f), r = Random.Range(en, cok); Vector3 w = c + f + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); e = NHWorld.Nearest(w.x, w.z, 40, 0x1C, out _, out s); if (e == null || e.bridge || e.link || e.w < 6 || e.len - e.ta - e.tb < 26) continue; s = Mathf.Clamp(s, e.ta + 11, e.len - e.tb - 11); p = e.At(s, out d); float u = (p - c).magnitude; if (u < en * .75f || u > cok * 1.5f) continue; d.y = 0; d.Normalize(); p.y = NHWorld.HeightAt(p.x, p.z) + NHWorld.StreetY; return true;
            }
            e = null; s = 0; p = d = Vector3.zero; return false;
        }
        private static Vector3 Zemin(Vector3 p) { float y = NHWorld.SurfaceY(p.x, p.z); if (Physics.Raycast(new Vector3(p.x, y + 3, p.z), Vector3.down, out RaycastHit h, 6, ~(1 << 2), QueryTriggerInteraction.Ignore)) y = h.point.y; p.y = y; return p; }
        private NHVehicle Arac(Vector3 p, float yaw, int tip, NHCol renk) { NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, tip, renk, new Vector3(p.x, NHWorld.HeightAt(p.x, p.z) + NHWorld.StreetY + .06f, p.z), yaw, kok); o.arac.Add(v); return v; }
        private Kisi Insan(Vector3 p, float yaw, int v, int poz = 0) { Kisi k = new Kisi { h = NHModels.MakeHuman(v, transform), p = Zemin(p), yaw = yaw, poz = poz, t = Random.value * 9 }; k.h.transform.SetPositionAndRotation(k.p, Quaternion.Euler(0, yaw, 0)); o.kisi.Add(k); return k; }
        private static float Yon(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        private ParticleSystem Duman(Vector3 p, Color c, float boy, float hiz, float adet, float omur, Vector3 kutu)
        {
            GameObject g = new GameObject("Duman"); g.transform.SetParent(transform, false); g.transform.position = p; ParticleSystem ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); ParticleSystem.MainModule m = ps.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.startLifetime = new ParticleSystem.MinMaxCurve(omur * .6f, omur); m.startSpeed = .3f; m.startSize = new ParticleSystem.MinMaxCurve(boy * .6f, boy); m.startColor = c; m.maxParticles = 140; m.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f);
            ParticleSystem.ShapeModule sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = kutu; ParticleSystem.EmissionModule em = ps.emission; em.rateOverTime = adet; ParticleSystem.VelocityOverLifetimeModule vl = ps.velocityOverLifetime; vl.enabled = true; vl.space = ParticleSystemSimulationSpace.World; vl.x = new ParticleSystem.MinMaxCurve(.35f); vl.z = new ParticleSystem.MinMaxCurve(.15f); vl.y = new ParticleSystem.MinMaxCurve(hiz);
            ParticleSystem.SizeOverLifetimeModule sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .5f, 1, 2.4f)); ParticleSystem.ColorOverLifetimeModule cl = ps.colorOverLifetime; cl.enabled = true; Gradient gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.black, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }); cl.color = gr; g.GetComponent<ParticleSystemRenderer>().sharedMaterial = NHMaterials.Smoke; ps.Play(); o.esya.Add(g); return ps;
        }
        private Light Isik(Vector3 p, Color c, float r, float g) { GameObject x = new GameObject("Isik"); x.transform.SetParent(transform, false); x.transform.position = p; Light l = x.AddComponent<Light>(); l.type = LightType.Point; l.color = c; l.range = r; l.intensity = g; l.shadows = LightShadows.None; o.esya.Add(x); return l; }
        private void Rep(int v) => NHSave.Rep(NHWorld.DistrictAt(pl.WorldPos.x, pl.WorldPos.z), v);

        // ------------------------------------------------------------ OLAYLAR
        /// <summary>Olayı başlatır; uygun yer yoksa false.</summary>
        public static bool Baslat(NHOlayTur t) => me != null && me.Ac(t);
        private bool Ac(NHOlayTur tur)
        {
            if (o != null) Topla(); NHWorld.Edge e; float s; Vector3 p, d; if (tur == NHOlayTur.Kesinti) { o = new Olay { tur = tur, yer = pl.WorldPos, sure = 45, menzil = 1e6f }; NHHud.Toast("Elektrikler kesildi. " + NHWorld.DistrictName(pl.WorldPos) + " karanlıkta."); NHAudio.Play(NHAudio.Sfx.Door, .8f, .5f); return true; }
            if (!YolBul(out e, out s, out p, out d, tur == NHOlayTur.Dugun ? 130 : tur == NHOlayTur.Kapkac ? 28 : 55, tur == NHOlayTur.Dugun ? 240 : tur == NHOlayTur.Kapkac ? 85 : 140)) return false; Vector3 r = new Vector3(d.z, 0, -d.x); float yaw = Yon(d), kal = e.w * .5f + e.Walk * .5f; o = new Olay { tur = tur, yer = p, nokta = p, yon = d, sag = r }; string semt = NHWorld.DistrictName(p);
            switch (tur)
            {
                case NHOlayTur.Kaza: Kaza(p, d, r, yaw, e.w, kal); break;
                case NHOlayTur.Cete:
                    { NHLootFight.Squad a = NHLootFight.Spawn(Zemin(p - d * 13), 4, NHTaraf.Cete, 1, false, true, 4), b = NHLootFight.Spawn(Zemin(p + d * 13), 4, NHTaraf.Cete, 1, false, true, 4); if (a == null || b == null) { a?.Dismiss(); b?.Dismiss(); o = null; return false; } NHLootFight.Clash(a, b); o.grup.Add(a); o.grup.Add(b); o.adim = _ => { if (a.over || b.over) { (a.over ? b : a).Retreat(); o.bitti = true; } }; NHHud.Toast("Silah sesleri: " + semt + " sokaklarında çete çatışması"); break; }
                case NHOlayTur.Kapkac: Kapkac(p, d, r, kal); break;
                case NHOlayTur.Soygun:
                    { Kisi q = Insan(p + r * kal, yaw + 90, NHKim.Model("Esnaf", Random.Range(0, 1000)), 0); bool odul = false; NHLootFight.Squad a = NHLootFight.Spawn(q.p - r * 2.2f, 2, NHTaraf.Soyguncu, 1, false, false, 1.6f, _ => { odul = true; }); if (a == null) { Topla(); return false; } o.grup.Add(a); o.nokta = q.p; o.adim = dt => { if (!odul && (pl.WorldPos - q.p).magnitude < 13 && !a.hostile) { a.hostile = true; NHLootFight.Alert(a, pl.WorldPos); NHHud.Toast("Soyguncu: Yürü git abi, belanı arama!"); } if (odul && o.ipucu == "") { o.ipucu = "[E] İyi misin diye sor"; o.kullan = () => { long v = Random.Range(8, 25) * 400; NHSave.Earn(v); Rep(8); NHHud.Toast("Esnaf: Allah senden razı olsun. Al, itiraz istemem. +" + NHSave.TL(v)); q.poz = 0; o.bitti = true; o.ipucu = ""; }; } }; NHHud.Toast(semt + ": Birini köşeye sıkıştırmışlar, soygun var"); break; }
                case NHOlayTur.Yangin: Yangin(p, d, r, yaw, e.w, kal); break;
                case NHOlayTur.YoldaKalan:
                    { NHVehicle v = Arac(p + r * (e.w * .5f - 1.15f), yaw, NHModels.Hatch, NHCol.P5); Duman(v.transform.position + d * 1.5f + Vector3.up, new Color(.7f, .72f, .75f, .5f), .8f, 1.1f, 14, 2.2f, new Vector3(.8f, .1f, .5f)); Kisi q = Insan(v.transform.position + d * 2.9f + r * .5f, yaw + 180, NHModels.Street(Random.Range(0, 30)), 4); o.nokta = q.p; o.ipucu = "[E] Arabaya bak"; o.kullan = () => { Vector3 u = o.esya[0].transform.position; Destroy(o.esya[0]); o.esya.Clear(); NHAudio.Play(NHAudio.Sfx.Door, .8f, 1.3f); q.poz = 0; o.ipucu = ""; Rep(6); if (Random.value < .75f) { long c = Random.Range(4, 14) * 400; NHSave.Earn(c); NHHud.Toast("Şoför: Hortum atmış ya! Eline sağlık. +" + NHSave.TL(c)); } else NHHud.Toast("Şoför: Üstümde nakit yok ama duam hazır, sağ ol!"); o.bitti = true; }; NHHud.Toast(semt + ": Yolda kalmış biri yardım bekliyor"); break; }
                case NHOlayTur.Dugun: if (!Dugun(p, d, yaw)) { Topla(); return false; } break;
                case NHOlayTur.Arizali:
                    { Kisi q = Insan(p + r * kal, yaw, 24 + Random.Range(0, 8), 2); Light l = Isik(q.p + Vector3.up * 1.5f, new Color(.3f, .8f, 1), 6, 0); o.adim = dt => { l.intensity = Random.value < .12f ? 30 : 0; q.t += dt * (Random.value < .3f ? 6 : 0); }; o.nokta = q.p; o.ipucu = "[E] Donanımını sıfırla"; o.kullan = () => { o.ipucu = ""; o.adim = null; l.intensity = 0; if (Random.value < .6f) { q.poz = 0; long c = Random.Range(10, 30) * 400; NHSave.Earn(c); Rep(6); NHHud.Toast("Gözleri düzeldi: \"Başımın içinde reklam dönüyordu, sağ ol.\" +" + NHSave.TL(c)); } else { Destroy(q.h.gameObject); o.kisi.Remove(q); NHLootFight.Squad a = NHLootFight.Spawn(q.p, 1, NHTaraf.Sirket, 1, true, true, 1.5f); if (a != null) o.grup.Add(a); NHHud.Toast("Donanım kontrolü ele aldı, sana dönüyor!"); } o.bitti = true; }; NHHud.Toast(semt + ": Donanımı arızalanan biri kendini kontrol edemiyor"); break; }
            }
            son = (int)tur; return true;
        }

        private void Kaza(Vector3 p, Vector3 d, Vector3 r, float yaw, float w, float kal)
        {
            NHVehicle a = Arac(p + r * (w * .25f), yaw + 24, NHModels.Sedan, NHCol.P7), b = Arac(p + r * (w * .25f) + d * 4.15f + r * .5f, yaw + 105, NHModels.Hatch, NHCol.Yellow), c = Arac(p - d * 10 + r * (w * .5f - 1.2f), yaw, NHModels.Polis, NHCol.White), amb = Arac(p + d * 13 + r * (w * .5f - 1.3f), yaw, NHModels.Ambulans, NHCol.White); c.polis = true; o.tepe.Add(NHPolis.Donat(c)); o.tepe.Add(NHPolis.Donat(amb, true));
            Duman(a.transform.position + a.transform.forward * 1.6f + Vector3.up * .9f, new Color(.5f, .52f, .55f, .55f), 1, 1.3f, 16, 2.6f, new Vector3(1, .1f, .5f)); Vector3 k = p + r * (kal + .1f); Kisi x = Insan(k, yaw, 3, 4), y = Insan(k + d * 1.3f, yaw + 180, 34, 4), m = Insan(k + d * .6f + r * .9f, yaw - 90, 21); o.nokta = m.p; int soz = 0; float ara = 1.5f; string[] L = { "Şoför: Sinyal verdim abi, sinyal!", "Öbürü: Sinyali çarptıktan sonra verdin!", "Şoför: Sigortan var mı, onu söyle.", "Öbürü: Kaskom var da senin vicdanın var mı?", "Polis: Beyler, tutanağı imzalayın da trafik açılsın." };
            o.adim = dt => { if ((pl.WorldPos - x.p).sqrMagnitude < 100 && soz < L.Length && (ara -= dt) < 0) { ara = 3.4f; NHHud.Toast(L[soz++]); } }; o.ipucu = "[E] Şahitlik et"; o.kullan = () => { o.ipucu = ""; Rep(4); NHSave.Earn(1500); NHHud.Toast("Polis: Tanık yazdım, yol paranız da burada. Sağ olun."); o.bitti = true; }; NHHud.Toast(NHWorld.DistrictName(p) + ": Trafik kazası, yol tek şeritten akıyor");
        }

        private void Kapkac(Vector3 p, Vector3 d, Vector3 r, float kal)
        {
            Kisi kurban = Insan(p + r * kal, Yon(d), 9, 4), h = Insan(p + r * kal + d * 5, Yon(d), 36); Vector3 q = h.p, to = q + (q - pl.WorldPos).normalized * 420; h.yol = NHNav.Route(new Vector2(q.x, q.z), new Vector2(to.x, to.z)); h.hiz = 6.1f; float nefes = 0; bool yakalandi = false;
            o.adim = dt => { if (yakalandi) return; o.yer = h.p; nefes += dt; h.hiz = nefes % 14 < 10 ? 6.1f : 4; float u = (pl.WorldPos - h.p).magnitude; if (u < (pl.Vehicle != null ? 2.6f : 1.7f)) { yakalandi = true; h.hiz = 0; h.poz = 4; h.yol = null; long v = Random.Range(12, 30) * 400; NHSave.Earn(v); Rep(8); NHHud.Toast("Çantayı geri aldın. Sahibi teşekkür için gönderdi: +" + NHSave.TL(v)); o.bitti = true; } else if (u > 170 || h.yol == null) { NHHud.Toast("Kapkaççı izini kaybettirdi"); o.bitti = true; yakalandi = true; } }; o.sure = 100; NHHud.Toast("\"Çantam! Tutun şunu!\" Kapkaççı kaçıyor, yetiş!");
        }

        private void Yangin(Vector3 p, Vector3 d, Vector3 r, float yaw, float w, float kal)
        {
            Vector3 at = p + r * (kal + 1.5f); for (float x = kal; x < kal + 14; x += .6f) { Vector3 q = p + r * x; if (NHChunkData.InBld(q.x, q.z, 0)) { at = p + r * (x - .4f); break; } } at = Zemin(at); Duman(at + Vector3.up * 3.6f, new Color(.09f, .085f, .08f, .75f), 2.6f, 3.2f, 24, 5, new Vector3(1.6f, .4f, 1.6f)); ParticleSystem al = Duman(at + Vector3.up * 2.9f, new Color(1, .42f, .08f, .95f), 1.2f, 2.3f, 48, .9f, new Vector3(1.9f, 1.2f, 1.9f)); if (alev == null) { alev = new Material(NHMaterials.Smoke) { name = "NH_Alev" }; alev.SetColor("_Tint", new Color(5.5f, 3.2f, 1.6f, 1)); } al.GetComponent<ParticleSystemRenderer>().sharedMaterial = alev; Light l = Isik(at + Vector3.up * 3 - r * 1.4f, new Color(1, .45f, .12f), 24, 60);
            NHVehicle a = Arac(p + d * 6 + r * (w * .5f - 1.35f), yaw, NHModels.Dolmus, NHCol.Red); o.tepe.Add(NHPolis.Donat(a, true)); Vector3 su = p + r * (kal - .4f); ParticleSystem js = Duman(su + Vector3.up * 1.3f, new Color(.6f, .72f, .85f, .6f), .35f, 0, 0, .55f, Vector3.one * .1f); ParticleSystem.VelocityOverLifetimeModule vl = js.velocityOverLifetime; Vector3 hz = (at + Vector3.up * 3.4f - su - Vector3.up * 1.3f) / .5f; vl.x = hz.x; vl.y = hz.y; vl.z = hz.z; Insan(su - r * .4f, Yon(r), 21, 4); for (int i = 0; i < 4; i++) Insan(p + r * (kal - .5f) - d * (4 + i * 1.1f), Yon(r + d * .4f), NHModels.Street(i * 5 + 2)); o.nokta = su + d * 1.2f; o.sure = 170; float guc = 1; bool yardim = false;
            o.adim = dt => { ParticleSystem.EmissionModule je = js.emission; je.rateOverTime = guc > .02f ? 60 : 0; guc = Mathf.Max(0, guc - dt * (yardim ? .09f : .009f)); ParticleSystem.EmissionModule e = al.emission; e.rateOverTime = 48 * guc; l.intensity = guc * (45 + 25 * Mathf.PerlinNoise(Time.time * 7, 0)); if ((pl.WorldPos - at).sqrMagnitude < 4 && guc > .3f) NHLootFight.DamagePlayer(9 * dt, at); if (guc <= 0 && !o.bitti) { if (yardim) { NHSave.Earn(10000); NHHud.Toast("Yangın söndü. İtfaiye amiri: Kahve bizden! +" + NHSave.TL(10000)); } o.bitti = true; } }; o.ipucu = "[E] Hortuma yardım et"; o.kullan = () => { yardim = true; o.ipucu = ""; Rep(10); NHHud.Toast("Hortumu omuzladın, alevler geriliyor"); }; NHHud.Toast(NHWorld.DistrictName(p) + ": Yangın var, itfaiye yolda");
        }

        private bool Dugun(Vector3 p, Vector3 d, float yaw)
        {
            Vector3 c = pl.WorldPos, to = c + (c - p).normalized * 380; List<Vector2> y1 = NHNav.Route(new Vector2(p.x, p.z), new Vector2(c.x, c.z)); if (y1.Count < 3 || NHNav.Length(y1) > 900) return false; List<Vector2> y2 = NHNav.Route(new Vector2(c.x, c.z), new Vector2(to.x, to.z)); y1.RemoveAt(y1.Count - 1); if (y2.Count > 1) y2.RemoveAt(0); y1.AddRange(y2); Vector2 b0 = (y1[1] - y1[0]).normalized; int[] tip = { NHModels.Sport, NHModels.Sedan, NHModels.Suv, NHModels.Hatch };
            for (int i = 0; i < 4; i++) { Vector3 q = p - new Vector3(b0.x, 0, b0.y) * (i * 7.5f); NHVehicle v = Arac(q, Mathf.Atan2(b0.x, b0.y) * Mathf.Rad2Deg, tip[i], i == 0 ? NHCol.White : (NHCol)((int)NHCol.P0 + i * 3)); v.Driven = true; NHMeshBuilder m = new NHMeshBuilder(); for (int s = -1; s < 2; s += 2) m.Beam(NHMat.PaintMatte, new Vector3(s * .75f, .92f, 1.9f), new Vector3(0, 1.02f, .9f), .05f, i == 0 ? NHCol.Red : NHCol.White); m.Ellipsoid(NHMat.PaintMatte, new Vector3(0, 1.05f, 1.25f), new Vector3(.24f, .15f, .24f), 10, 6, i == 0 ? NHCol.Red : NHCol.Pink); GameObject g = m.ToObject("Kurdele", v.transform, false); g.layer = 2; NHSurucu su = new NHSurucu { v = v, hiz = 9 }; su.Rota(new List<Vector2>(y1)); o.surucu.Add(su); }
            float korna = 2; o.sure = 120; o.menzil = 420; o.adim = dt => { for (int i = 1; i < o.surucu.Count; i++) { if (o.surucu[i].v == null || o.surucu[i - 1].v == null) continue; float g = (o.surucu[i].v.transform.position - o.surucu[i - 1].v.transform.position).magnitude; o.surucu[i].hiz = Mathf.Clamp(9 + (g - 9) * .8f, 0, 14); } if (o.surucu[0].v == null) { o.bitti = true; return; } o.yer = o.surucu[0].v.transform.position; float u = (pl.WorldPos - o.yer).magnitude; if ((korna -= dt) < 0) { korna = Random.Range(.35f, 1.4f); if (u < 140) NHAudio.Play(NHAudio.Sfx.Horn, .5f * (1 - u / 140), Random.Range(.85f, 1.25f)); } if (o.surucu[0].Vardi) o.bitti = true; }; NHHud.Toast("Düğün konvoyu geliyor, kornaya kuvvet!"); return true;
        }

        // ------------------------------------------------------------ DÖNGÜ
        public static bool Yakin(Vector3 p, out string s) { s = ""; if (me == null || me.o == null || me.o.ipucu == "") return false; Vector3 d = me.o.nokta - p; if (d.sqrMagnitude > me.o.yaricap * me.o.yaricap) return false; s = me.o.ipucu; return true; }
        public static void Kullan() => me?.o?.kullan?.Invoke();
        public static void Kapat() { if (me != null) { me.Topla(); me.bekle = 90; NHMaterials.Kesinti = me.kesinti = 0; } }
        private void Topla()
        {
            if (o == null) return; foreach (GameObject g in o.esya) if (g != null) Destroy(g); foreach (Kisi k in o.kisi) if (k.h != null) Destroy(k.h.gameObject); foreach (NHVehicle v in o.arac) if (v != null && v != pl.Vehicle) Destroy(v.gameObject); foreach (NHLootFight.Squad q in o.grup) if (!q.over) q.Dismiss(); o = null;
        }
        private bool Gorunur(Vector3 p) { Vector3 v = hud.cam.WorldToViewportPoint(p + Vector3.up); return v.z > 0 && v.z < 120 && v.x > -.1f && v.x < 1.1f && v.y > -.2f && v.y < 1.2f; }
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Olay");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (dt <= 0) return; float hk = o != null && o.tur == NHOlayTur.Kesinti && o.t < o.sure ? (o.t < 1.2f && Random.value < .4f ? .2f : 1) : 0; if (hk != kesinti) { kesinti = hk; NHMaterials.Kesinti = hk; }
            if (o == null) { if (NHPolis.Yildiz > 0 || NHLootFight.Fighting > 0) { bekle = Mathf.Max(bekle, 25); return; } if ((bekle -= dt) > 0) return; bekle = 6; List<int> aday = new List<int>(); for (int i = 0; i < (int)NHOlayTur.Say; i++) { if (i == son || i == (int)NHOlayTur.Kesinti && NHAtmosphere.Night < .5f || pl.Vehicle != null && (i == (int)NHOlayTur.Arizali || i == (int)NHOlayTur.Kapkac)) continue; aday.Add(i); } if (Ac((NHOlayTur)aday[Random.Range(0, aday.Count)])) bekle = Random.Range(100f, 190f); return; }
            o.t += dt; o.adim?.Invoke(dt); if (o == null) return; foreach (NHPolis.Tepe t in o.tepe) if (t.a != null) t.Tick(dt); foreach (NHSurucu s in o.surucu) if (s.v != null && s.v != pl.Vehicle) s.Tick(dt, tr); foreach (Kisi k in o.kisi) Yuru(k, dt);
            float u = (o.yer - pl.WorldPos).magnitude; bool gor = Gorunur(o.yer); if (o.tur == NHOlayTur.Kesinti) { if (o.t > o.sure) { NHHud.Toast("Elektrikler geldi"); o = null; } } else if (u > o.menzil || (o.bitti || o.t > o.sure) && u > 55 && !gor || o.t > o.sure * 2.5f && !gor) Topla();
        }
        private static void Yuru(Kisi k, float dt)
        {
            if (k.h == null) return; k.t += dt; if (k.yol != null && k.hiz > 0)
            {
                Vector2 m = new Vector2(k.p.x, k.p.z); while (k.i < k.yol.Count && (k.yol[k.i] - m).sqrMagnitude < 9) k.i++; if (k.i >= k.yol.Count) { k.yol = null; return; }
                Vector2 d = (k.yol[k.i] - m).normalized; float w = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; k.yaw = Mathf.MoveTowardsAngle(k.yaw, w, 300 * dt); k.p = Zemin(k.p + new Vector3(d.x, 0, d.y) * (k.hiz * dt)); k.h.Animate(k.hiz, true, dt);
            }
            else { k.h.Animate(0, true, dt); k.h.Pose(k.poz, k.t * (k.poz == 4 ? 3.2f : 1)); }
            k.h.transform.SetPositionAndRotation(k.p, Quaternion.Euler(0, k.yaw, 0));
        }
    }
}
