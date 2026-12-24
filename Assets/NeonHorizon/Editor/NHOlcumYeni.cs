using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>24 Aralık'ta yazılanların denemesi: silahlar, durak, otopark, Ejutsu oyunları, kayıt (y24a); taksi (y24b).</summary>
    public static partial class NHOlcum
    {
        private static T Oku<T>(object o, string n) => (T)o.GetType().GetField(n, All).GetValue(o);
        private static void Kilit(bool k) => typeof(NHSave).GetField("kilit", All | System.Reflection.BindingFlags.Static).SetValue(null, k);
        private static IEnumerator Resim(string ad) { yield return new WaitForEndOfFrame(); Texture2D t = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes("Library/NHAuto/y24_" + ad + ".png", t.EncodeToPNG()); Object.Destroy(t); }
        private static IEnumerator Gor(string ad, Vector3 p, Vector3 b, float fov)
        {
            Camera c = new GameObject("y24kam").AddComponent<Camera>(); c.CopyFrom(Camera.main); c.depth = 60; c.nearClipPlane = .05f; c.fieldOfView = fov; UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(c).renderPostProcessing = true; c.transform.position = p; c.transform.LookAt(b); for (int i = 0; i < 12; i++) yield return null; yield return Resim(ad); Object.Destroy(c.gameObject);
        }
        private static IEnumerator Bas0(NeonHorizonGame g) { Kilit(true); NHAtmosphere at = Al<NHAtmosphere>(g, "atmo"); at.autoWeather = false; at.raining = false; at.hour = 12; NHSave.Earn(5000000); yield return new WaitForSecondsRealtime(3); }

        public static IEnumerator Yeni24a(NeonHorizonGame g)
        {
            yield return Bas0(g); NHPlayer pl = Al<NHPlayer>(g, "player"); NHHud hud = Al<NHHud>(g, "hud"); NHShop shop = Al<NHShop>(g, "shop"); NHStreamer st = Al<NHStreamer>(g, "streamer"); NHWeapons w = Al<NHWeapons>(g, "guns");
            // --- silahlar
            System.Reflection.MethodInfo eq = typeof(NHWeapons).GetMethod("Equip", All); System.Reflection.FieldInfo fps = typeof(NHPlayer).GetField("fps", All); float yw = pl.Yaw;
            for (int i = 0; i < 7; i++)
            {
                NHWeapons.Buy(i); fps.SetValue(pl, false); eq.Invoke(w, new object[] { i }); yield return new WaitForSecondsRealtime(.7f); GameObject go = Oku<GameObject>(w, "go"); Renderer[] rr = go == null ? new Renderer[0] : go.GetComponentsInChildren<Renderer>(); Bounds b = rr.Length > 0 ? rr[0].bounds : default; foreach (Renderer r in rr) b.Encapsulate(r.bounds);
                Yaz("silah " + i + " " + NHWeapons.All[i].n + ": parça " + rr.Length + " boy " + b.size.magnitude.ToString("0.00") + " ele uzaklık " + (b.center - pl.Hand.position).magnitude.ToString("0.00")); Vector3 o = pl.transform.position + Vector3.up * 1.15f, sag = Quaternion.Euler(0, pl.Yaw, 0) * Vector3.right, on = Quaternion.Euler(0, pl.Yaw, 0) * Vector3.forward; yield return Gor("s" + i, o + sag * 2.1f + on * .7f, o + on * .2f, 42);
                fps.SetValue(pl, true); yield return new WaitForSecondsRealtime(.5f); yield return Resim("f" + i); eq.Invoke(w, new object[] { i });
            }
            fps.SetValue(pl, false);
            // --- Ejutsu oyunları
            for (int t = 0; t < 3; t++) { NHOyun.Ac(hud, t); shop.Masa(); if (t > 0) typeof(NHOyun).GetField("ates", All).SetValue(Object.FindAnyObjectByType<NHOyun>(), true); yield return new WaitForSecondsRealtime(8); yield return Resim("o" + t); Yaz("oyun " + t + " açık " + NHOyun.Acik + " donuk " + pl.Frozen); shop.Close(); yield return null; yield return null; Yaz("  kapanınca açık " + NHOyun.Acik + " donuk " + pl.Frozen); }
            // --- otoparklar
            int gs = 0; foreach (List<NHPark> l in NHPark.Disari()) { gs++; if (l.Count == 0 || gs > 12) continue; NHPark a = l[l.Count / 2]; Yaz("otopark " + gs + ": " + l.Count + " araba, örnek " + a.p.ToString("0")); }
            int no = 0; foreach (List<NHPark> l in NHPark.Disari().OrderByDescending(x => x.Count).Take(2).ToList())
            {
                NHPark a = l[l.Count / 2]; yield return Git2(g, a.p + a.q * new Vector3(2.2f, 0, 0)); yield return new WaitForSecondsRealtime(2); Vector3 k = a.p + a.q * new Vector3(4.5f, 2.4f, 5); yield return Gor("p" + no + "a", k, a.p, 55); pl.Warp(a.p + a.q * new Vector3(1.6f, .3f, 0), 0); yield return new WaitForSecondsRealtime(.5f); NHPark y = st.YakinPark(pl.WorldPos, 1.6f);
                Yaz("yakındaki " + (y != null) + " aynı " + (y == a) + " yazı " + pl.Prompt); if (y != null) { NHVehicle v = st.ParkAl(y, pl.transform.parent); yield return new WaitForSecondsRealtime(1); v.transform.position += Vector3.up * 3.2f; yield return Gor("p" + no + "b", k, a.p, 55); Object.Destroy(v.gameObject); } no++;
            }
            // --- durak
            { Vector2 q = NHTransit.StopPos[0]; float en = 1e9f; foreach (Vector2 s in NHTransit.StopPos) { float d = (s - new Vector2(pl.WorldPos.x, pl.WorldPos.z)).sqrMagnitude; if (d < en) { en = d; q = s; } } yield return Git2(g, new Vector3(q.x, 0, q.y)); yield return new WaitForSecondsRealtime(1); pl.Warp(NHWorld.Ground(q.x, q.y, .3f), 0); yield return new WaitForSecondsRealtime(1); int bu = NHSeyahat.Yakin(pl.WorldPos); Yaz("durak " + bu + " yazı " + pl.Prompt); }
            { int bu = NHSeyahat.Yakin(pl.WorldPos); if (bu >= 0) { foreach ((int durak, string hat, float km) y in NHSeyahat.Yerler(bu).Take(6)) Yaz("  " + NHSeyahat.Ad(y.durak) + " | " + y.hat + " | " + y.km.ToString("0.0") + " km " + NHSeyahat.Ucret(y.km) + " TL"); NHSeyahat.Ac(bu, shop, shop.atmo, hud.onTravel); yield return new WaitForSecondsRealtime(.6f); yield return Resim("d0"); List<NHShop.Item> it = Oku<List<NHShop.Item>>(shop, "items"); if (it.Count > 0) { (int durak, string hat, float km) h = NHSeyahat.Yerler(bu)[0]; float s0 = shop.atmo.hour; it[0].buy(); yield return new WaitForSecondsRealtime(4); float t0 = Time.realtimeSinceStartup; while (pl.Frozen && Time.realtimeSinceStartup - t0 < 30) yield return null; Vector2 v = NHTransit.StopPos[h.durak]; Yaz("vardı, durağa uzaklık " + (v - new Vector2(pl.WorldPos.x, pl.WorldPos.z)).magnitude.ToString("0") + " m, saat " + s0.ToString("0.00") + " -> " + shop.atmo.hour.ToString("0.00") + " donuk " + pl.Frozen); yield return Resim("d1"); } } }
            // --- otobüs durağı ve otobüs
            NHTransit tr = Object.FindAnyObjectByType<NHTransit>(); foreach (System.Object b in (IEnumerable)typeof(NHTransit).GetFields(All).First(f => f.FieldType == typeof(List<NHTransit.Bus>)).GetValue(tr)) { NHTransit.Bus x = (NHTransit.Bus)b; if (x.l.kind != 3) continue; Vector3 p = x.t.position; yield return Git2(g, p); yield return new WaitForSecondsRealtime(1.5f); p = x.t.position; Yaz("otobüs " + x.l.name + " hız " + x.v.ToString("0.0") + " yerden " + (p.y - NHWorld.SurfaceY(p.x, p.z)).ToString("0.00")); yield return Gor("b", p + x.t.rotation * new Vector3(6, 3, 10), p + Vector3.up * 1.3f, 60); break; }
            // --- kayıt
            string kl = Path.Combine(Application.persistentDataPath, "Kayit"); HashSet<string> once = new HashSet<string>(Directory.Exists(kl) ? Directory.GetFiles(kl) : new string[0]); string an = "NH_save", ilk = PlayerPrefs.GetString(an, ""), boz = PlayerPrefs.GetString(an + "_bozuk", "");
            if (once.Count(f => f.Contains("yuva" + NHSave.Yuva + "_2")) < 4 && NHSave.Yuva == 0)
            {
                Kilit(false); NHSave.Write(); string iyi = PlayerPrefs.GetString(an, ""); long para = NHSave.Money; NHKayit.Yedekle(0, iyi); NHKayit.Yedekle(0, iyi); int n = Directory.GetFiles(kl).Count(f => !once.Contains(f)); PlayerPrefs.SetString(an, iyi.Substring(0, iyi.Length / 2)); NHSave.Load(); Kilit(true);
                Yaz("kayıt: yeni yedek " + n + " (1 olmalı), yarım kayıttan dönen para " + NHSave.Money + " beklenen " + para + ", bozuk saklandı " + PlayerPrefs.HasKey(an + "_bozuk")); foreach (string f in Directory.GetFiles(kl)) if (!once.Contains(f)) File.Delete(f); PlayerPrefs.SetString(an, ilk); if (boz == "") PlayerPrefs.DeleteKey(an + "_bozuk"); else PlayerPrefs.SetString(an + "_bozuk", boz); PlayerPrefs.Save();
            }
            else Yaz("kayıt denemesi atlandı: " + once.Count + " yedek var"); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }

        /// <summary>Biniş akıcılığı: dolu ve boş arabaya, iki taraftan; en uzun kare ve kare kare görüntü.</summary>
        public static IEnumerator Yeni24d(NeonHorizonGame g)
        {
            yield return Bas0(g); NHPlayer pl = Al<NHPlayer>(g, "player"); Vector3 o = pl.transform.position; float yw = pl.Yaw; Quaternion q = Quaternion.Euler(0, yw, 0);
            // Yakın seçim: dibindeki trafikteki araba, birkaç metre ötedeki boş araçtan önce gelmeli.
            NHTraffic tr = Al<NHTraffic>(g, "traffic"); int iyi = 0, bak = 0; foreach (NHTraffic.Car c in tr.pool) { if (bak >= 8) break; if (!c.active || c.bike || c.type >= NHModels.Minibus) continue; Vector3 y0 = c.t.position - c.t.right * 1.5f, y1 = c.t.position - c.t.right * 5.6f; pl.Warp(y0 + Vector3.up * .1f, c.t.eulerAngles.y); NHVehicle bs = NHVehicle.Create(NHVehicle.Kind.Car, NHModels.Sedan, NHCol.White, y1, c.t.eulerAngles.y, pl.transform.parent); yield return null; yield return null; bak++; if (pl.Prompt == "[E] Arabayı al") iyi++; else Yaz("  seçim: " + pl.Prompt); Object.Destroy(bs.gameObject); yield return null; } Yaz("dibindeki trafik arabası seçildi " + iyi + "/" + bak); pl.Warp(o, yw); yield return new WaitForSecondsRealtime(2);
            for (int k = 0; k < 4; k++)
            {
                bool dolu = k >= 2, sag = k % 2 == 1; Vector3 y = o + q * new Vector3(-3.4f, 0, 14); y.y = NHWorld.SurfaceY(y.x, y.z) + .3f; NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, NHModels.Sedan, NHCol.Teal, y, yw, pl.transform.parent); yield return new WaitForSecondsRealtime(1.2f); Vector3 b = v.transform.position + q * new Vector3(sag ? 2.4f : -2.4f, .2f, -1.5f); pl.Warp(b, yw); yield return new WaitForSecondsRealtime(.6f);
                float t0 = Time.realtimeSinceStartup, en = 0, son = t0, donMax = 0, hizMin = 99; int kare = 0, f33 = 0; Vector3 p0 = pl.transform.position; float r0 = pl.transform.eulerAngles.y; NHCalma.Bin(pl, v, dolu, pl.cam);
                while (NHCalma.Suruyor && Time.realtimeSinceStartup - t0 < 12) { yield return null; float n = Time.realtimeSinceStartup, d = n - son; son = n; en = Mathf.Max(en, d); if (d > .033f) f33++; kare++; donMax = Mathf.Max(donMax, Mathf.Abs(Mathf.DeltaAngle(r0, pl.transform.eulerAngles.y))); r0 = pl.transform.eulerAngles.y; if (kare % 24 == 1 && k == 3 && kare < 24 * 12) { yield return Resim("m" + (kare / 24).ToString("00")); son = Time.realtimeSinceStartup; } }
                Yaz((dolu ? "dolu " : "boş ") + (sag ? "sağdan" : "soldan") + ": " + (Time.realtimeSinceStartup - t0).ToString("0.0") + " sn, en uzun kare " + (en * 1000).ToString("0") + " ms, 33 ms üstü " + f33 + "/" + kare + ", bir karede en çok dönüş " + donMax.ToString("0") + "°, bindi " + (pl.Vehicle == v)); pl.ForceExit(); yield return null; Object.Destroy(v.gameObject); yield return new WaitForSecondsRealtime(1);
            }
            Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }

        /// <summary>Kerem'li giriş: Kerem geliyor mu, sözler, sahil işareti, varış, oturma, ödül.</summary>
        public static IEnumerator Yeni24e(NeonHorizonGame g)
        {
            yield return Bas0(g); NHPlayer pl = Al<NHPlayer>(g, "player"); NHMap map = Al<NHMap>(g, "map"); NHSocial so = Al<NHSocial>(g, "social"); NHSave.Met = true; map.ClearTarget(); System.Reflection.FieldInfo fo = typeof(NeonHorizonGame).GetField("ogretici", All), fa = typeof(NHOgretici).GetField("adim", All), fy = typeof(NHOgretici).GetField("yol", All), fk = typeof(NHSocial).GetField("kerem", All);
            NHOgretici eski = (NHOgretici)fo.GetValue(g); if (eski != null) Object.Destroy(eski.gameObject); NHOgretici o = NHOgretici.Kur(pl.transform.parent, pl, Al<NHHud>(g, "hud"), map); fo.SetValue(g, o); yield return new WaitForSecondsRealtime(1.2f);
            object kr = fk.GetValue(so); Vector3 Ker() => (Vector3)kr.GetType().GetField("pos").GetValue(kr); bool Var() => ((NHHumanoid)kr.GetType().GetField("h").GetValue(kr)).gameObject.activeSelf; Yaz("adım " + o.Adim + " Kerem görünüyor " + Var() + " uzaklık " + (Ker() - pl.WorldPos).magnitude.ToString("0.0")); yield return Gor("e0", pl.WorldPos + new Vector3(3, .6f, 3), Vector3.Lerp(pl.WorldPos, Ker(), .5f), 55); yield return Resim("e1");
            for (int k = 0; k < 4; k++) { fy.SetValue(o, 99f); if (k > 1) fa.SetValue(o, k + 1); yield return new WaitForSecondsRealtime(1.6f); Yaz("geçiş sonrası adım " + o.Adim); if (o.Adim >= 4) break; }
            fa.SetValue(o, 4); NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, 0, NHCol.Teal, pl.WorldPos + pl.transform.right * 3, pl.Yaw, pl.transform.parent); yield return new WaitForSecondsRealtime(1.5f); NHCalma.Bin(pl, v, false, pl.cam); float t0 = Time.time; while (NHCalma.Suruyor && Time.time - t0 < 9) yield return null; yield return new WaitForSecondsRealtime(2.5f);
            Yaz("bindi " + (pl.Vehicle == v) + " adım " + o.Adim + " hedef " + map.HasTarget + " " + map.Target.ToString("0") + " yol " + map.RouteLength.ToString("0") + " m"); yield return Resim("e2"); if (!map.HasTarget) { Yaz("HATA: hedef yok"); }
            Vector2 h = map.Target; pl.ForceExit(); yield return null; Object.Destroy(v.gameObject); yield return Git2(g, NHWorld.Ground(h.x + 8, h.y, .5f)); yield return new WaitForSecondsRealtime(4); Yaz("sahilde adım " + o.Adim + " Kerem " + Var() + " uzaklık " + (Ker() - pl.WorldPos).magnitude.ToString("0.0") + " yazı " + pl.Prompt); yield return Resim("e3");
            typeof(NHSocial).GetMethod("Hang", All).Invoke(so, new object[] { kr, 1 }); yield return new WaitForSecondsRealtime(1); yield return Resim("e4"); Yaz("oturunca adım " + o.Adim + " açık " + so.Open);
            long para = NHSave.Money; fa.SetValue(o, 9); typeof(NHSocial).GetProperty("Open").SetValue(so, false); pl.Frozen = false; typeof(NHOgretici).GetMethod("Gec", All).Invoke(o, null); yield return null; Yaz("bitti: adım " + o.Adim + "/" + NHOgretici.Adet + " harçlık " + (NHSave.Money - para)); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }

        /// <summary>Kendi giden sürücü: çevredeki sokaklarda aynı anda 8 araba 30 sn sürer; kim ne kadar gitti, kim takıldı.</summary>
        public static IEnumerator Yeni24f(NeonHorizonGame g)
        {
            yield return Bas0(g); NHPlayer pl = Al<NHPlayer>(g, "player"); NHTraffic tr = Al<NHTraffic>(g, "traffic"); Vector3 p = pl.WorldPos; List<NHSurucu> su = new List<NHSurucu>(); List<Vector3> son = new List<Vector3>(); List<float> yol = new List<float>(), dur = new List<float>(); List<int> tak = new List<int>();
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45 * Mathf.Deg2Rad; Vector2 d = new Vector2(Mathf.Sin(a), Mathf.Cos(a)); NHWorld.Edge e = NHWorld.Nearest(p.x + d.x * 130, p.z + d.y * 130, 120, 0x3F, out _, out float s), h = NHWorld.Nearest(p.x - d.x * 450, p.z - d.y * 450, 400, 0x3F, out _, out float s1); if (e == null || h == null) continue; Vector3 b = e.At(Mathf.Clamp(s, 6, Mathf.Max(6, e.len - 6)), out Vector3 y), c = h.At(s1, out _); bool yakin = false; foreach (Vector3 q in son) if ((q - b).sqrMagnitude < 144) yakin = true; if (yakin) continue;
                NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, i % 4 == 3 ? NHModels.Taxi : NHModels.Sedan, NHCol.Yellow, NHWorld.Ground(b.x + y.z * e.w * .22f, b.z - y.x * e.w * .22f, .3f), Mathf.Atan2(y.x, y.z) * Mathf.Rad2Deg, pl.transform.parent); v.Driven = true; NHSurucu r = new NHSurucu { v = v, hiz = 15, usul = true }; r.Rota(new Vector2(c.x, c.z)); su.Add(r); son.Add(v.transform.position); yol.Add(0); dur.Add(0); tak.Add(0);
            }
            float t0 = Time.time; int foto = 0; while (Time.time - t0 < 30)
            {
                float dt = Mathf.Min(Time.deltaTime, .05f); for (int i = 0; i < su.Count; i++) { int k0 = su[i].Takilma; su[i].Tick(dt, tr); if (su[i].Takilma > k0) { tak[i]++; if (tak[i] == 2 && foto < 4) { Transform t = su[i].v.transform; yield return Gor("f" + foto++, t.position - t.forward * 6 + Vector3.up * 5, t.position + t.forward * 4, 60); } } Vector3 q = su[i].v.transform.position; yol[i] += (q - son[i]).magnitude; son[i] = q; if (su[i].v.Speed < 1 && !su[i].Vardi) dur[i] += dt; } yield return null;
            }
            float top = 0; int kotu = 0, tt = 0; for (int i = 0; i < su.Count; i++) { top += yol[i]; tt += tak[i]; if (yol[i] < 120) kotu++; Yaz("  araba " + i + " yol " + yol[i].ToString("0") + " m, duran " + dur[i].ToString("0") + " sn, takılma " + tak[i] + ", vardı " + su[i].Vardi); } Yaz("SÜRÜCÜ: " + su.Count + " araba, ortalama " + (top / Mathf.Max(1, su.Count)).ToString("0") + " m / 30 sn, takılma " + tt + ", 120 m altı " + kotu); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }

        /// <summary>Altı aracı açık, düz bir yolda sürer; sürücü gözünden ve arkadan görüntü alır.</summary>
        public static IEnumerator Yeni24c(NeonHorizonGame g)
        {
            yield return Bas0(g); NHPlayer pl = Al<NHPlayer>(g, "player"); Vector3 p = pl.WorldPos; NHWorld.Edge e = null; float en = 1e9f; foreach (NHWorld.Edge q in NHWorld.Edges) { if (q.len < 190 || q.bridge || q.w < 8) continue; Vector3 a = q.At(15, out Vector3 d0), b = q.At(185, out _); if ((b - a).magnitude < 166) continue; float u = (a - p).magnitude; if (u < en) { en = u; e = q; } }
            if (e == null) { Yaz("HATA: düz yol yok"); yield break; } Vector3 o = e.At(15, out Vector3 yon); float yw = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg; Vector3 sag = new Vector3(yon.z, 0, -yon.x); o += sag * e.w * .22f; Yaz("yol " + e.name + " genişlik " + e.w.ToString("0") + " boy " + e.len.ToString("0")); yield return Git2(g, o); yield return new WaitForSecondsRealtime(3); System.Reflection.FieldInfo fps = typeof(NHPlayer).GetField("fps", All); NHCol[] rk = { NHCol.P1, NHCol.White, NHCol.Red, NHCol.White, NHCol.Teal, NHCol.Orange };
            for (int k = 0; k < 6; k++)
            {
                int t = NHModels.Minibus + k; fps.SetValue(pl, false); pl.Warp(NHWorld.Ground(o.x + sag.x * 5, o.z + sag.z * 5, .3f), yw); NHVehicle v = NHVehicle.Create(NHVehicle.Kind.Car, t, rk[k], NHWorld.Ground(o.x, o.z, .4f), yw, pl.transform.parent); yield return new WaitForSecondsRealtime(1); NHCalma.Bin(pl, v, false, pl.cam); float t0 = Time.time; while (NHCalma.Suruyor && Time.time - t0 < 9) yield return null;
                fps.SetValue(pl, true); yield return new WaitForSecondsRealtime(.6f); yield return Resim("i" + k); Vector2 kp = NHModels.Kapi(t); foreach (float z in new[] { .3f, .6f }) yield return Gor("j" + k + (z < .5f ? "a" : "b"), v.transform.TransformPoint(new Vector3(-.42f, kp.y, kp.x + .3f + z)), v.transform.TransformPoint(new Vector3(-.42f, kp.y - .1f, kp.x + 9)), 62); fps.SetValue(pl, false);
                Vector3 a = v.transform.position; float en2 = 0; int kare = 0; t0 = Time.time; NHVehicle.Auto = new Vector3(0, 1, 0); while (Time.time - t0 < 4.5f) { en2 = Mathf.Max(en2, v.Speed); kare++; yield return null; } yield return Resim("k" + k); Vector3 son = v.transform.position; Yaz(NHSave.CarNames[t] + ": bindi " + (pl.Vehicle == v) + " yol " + (son - a).magnitude.ToString("0") + " m, en hızlı " + (en2 * 3.6f).ToString("0") + " km/s, yana kayma " + Vector3.Dot(son - a, sag).ToString("0.0") + ", eğim " + Vector3.Angle(v.transform.up, Vector3.up).ToString("0") + ", FPS " + (kare / 4.5f).ToString("0")); NHVehicle.Auto = new Vector3(0, 0, 0); pl.ForceExit(); yield return null; NHVehicle.Auto = null; Object.Destroy(v.gameObject); yield return new WaitForSecondsRealtime(.4f);
            }
            Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }

        public static IEnumerator Yeni24b(NeonHorizonGame g)
        {
            yield return Bas0(g); NHPlayer pl = Al<NHPlayer>(g, "player"); Vector3 p = pl.WorldPos; List<Vector2> r = null; Vector2 h = default; NHWorld.Edge e = NHWorld.Nearest(p.x + 500, p.z + 350, 300, 0x3F, out _, out float s); if (e != null) { Vector3 q = e.At(s, out _); h = new Vector2(q.x, q.z); r = NHNav.Route(new Vector2(p.x, p.z), h); }
            float uz = 0; for (int i = 1; r != null && i < r.Count; i++) uz += (r[i] - r[i - 1]).magnitude; Yaz("taksi hedefi " + h.ToString("0") + " yol " + uz.ToString("0") + " m"); long para = NHSave.Money; NHTaksi.Cagir(h, "Deneme"); NHTaksi t = (NHTaksi)typeof(NHTaksi).GetField("me", All | System.Reflection.BindingFlags.Static).GetValue(null); Yaz("taksi nesnesi " + Object.FindObjectsByType<NHTaksi>(FindObjectsInactive.Include).Length + " hal " + Oku<int>(t, "hal")); float t0 = Time.time; int onc = -1; bool foto = false; float iz = 0;
            while (Time.time - t0 < 200)
            {
                int hal = Oku<int>(t, "hal"); NHVehicle v = Oku<NHVehicle>(t, "v"); if (hal != onc) { Yaz((Time.time - t0).ToString("0") + " sn: hal " + onc + " -> " + hal + (v != null ? " uzaklık " + (v.transform.position - pl.WorldPos).magnitude.ToString("0") : "")); onc = hal; if (hal == 0 || hal == 4) break; }
                if (hal == 2) { yield return Gor("t0", v.transform.position + v.transform.rotation * new Vector3(-4, 2, 6), v.transform.position + Vector3.up * .6f, 50); pl.Warp(v.transform.position + v.transform.right * 2 + Vector3.up * .3f, 0); yield return new WaitForSecondsRealtime(.4f); Yaz("yazı: " + pl.Prompt); NHTaksi.Bin(); }
                if (hal == 3 && Time.time > iz) { iz = Time.time + 2; NHSurucu sr = Oku<NHSurucu>(t, "s"); string ya = ""; float ey = 9; foreach (Collider c in Physics.OverlapSphere(v.transform.position + v.transform.forward * 2.5f + Vector3.up, 2.2f)) if (!c.transform.IsChildOf(v.transform)) { float u = (c.ClosestPointOnBounds(v.transform.position) - v.transform.position).magnitude; if (u < ey) { ey = u; ya = c.name; } } Yaz("  yol " + Oku<float>(t, "yol").ToString("0") + " hız " + v.Speed.ToString("0.0") + " takılma " + sr.Takilma + " girdi " + sr.cikti.ToString("0.0") + " yakın " + ya); if (sr.Takilma == 2) yield return Gor("t3", v.transform.position + v.transform.rotation * new Vector3(-5, 4, -7), v.transform.position + v.transform.forward * 3, 60); }
                if (hal == 3 && !foto && Oku<float>(t, "yol") > 150) { foto = true; Yaz("yolda: " + pl.Prompt); yield return Resim("t1"); } yield return new WaitForSecondsRealtime(.25f);
            }
            NHSurucu su = Oku<NHSurucu>(t, "s"); Yaz("bitti: hedefe uzaklık " + (new Vector2(pl.WorldPos.x, pl.WorldPos.z) - h).magnitude.ToString("0") + " m, ödenen " + (para - NHSave.Money) + " TL, takılma " + (su == null ? -1 : su.Takilma) + ", yolcu " + (pl.Ride != null)); yield return Resim("t2"); Yaz("OLCUM BITTI"); UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
