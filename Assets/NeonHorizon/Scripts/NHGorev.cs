using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Mahalle görevleri (yürürken J): Metin/gorev.txt içindeki kişiler gerçek dükkânların önünde bekler. Paket, yolcu, çalınan araba, çete ve kedi.</summary>
    public class NHGorev
    {
        public enum Is { Paket, Yolcu, Araba, Cete, Kedi } public enum Asama { Yok, Git, Yap, Don }
        public class Kayit { public string ad, veren, semt, ver, soz; public Is tur; }
        private static List<Kayit> hepsi; private static readonly string[] TurAd = { "paket götür", "birini arabayla bırak", "çalınan arabayı getir", "çeteyi dağıt", "kayıp kediyi bul" }; private static readonly long[] Para = { 9000, 12000, 22000, 28000, 8000 };
        public Asama Durum { get; private set; } public Kayit Su { get; private set; } public Vector3 Hedef { get; private set; } public float Kalan { get; private set; } public NHVehicle Calinan { get; private set; } public NHLootFight.Squad Cete { get; private set; } public bool YolcuBindi { get; private set; } public Vector3 KediYer { get; private set; }
        private NHPlayer pl; private NHMap map; private Transform isaret, kok; private NHHumanoid veren; private Vector3 verenYer; private float verenYaw, ses, bekle; private int no; private bool dogdu; private GameObject kedi; private string yer = "";
        public static NHGorev Kur(NHPlayer p, NHMap m, Transform kok, Transform isaret) => new NHGorev { pl = p, map = m, kok = kok, isaret = isaret };

        /// <summary>Satır: ad | veren | semt | tür | bitince   ya da   ad | veren | semt | tür | verirken | bitince</summary>
        public static List<Kayit> Hepsi()
        {
            if (hepsi != null) return hepsi; hepsi = new List<Kayit>(); foreach (string dosya in new[] { "gorev", "gorev2" }) { TextAsset f = Resources.Load<TextAsset>("NeonHorizon/Metin/" + dosya); if (f == null) continue; foreach (string s in f.text.Split('\n')) { string[] q = s.Split('|'); if (q.Length < 5) continue; for (int i = 0; i < q.Length; i++) q[i] = q[i].Trim(); int t = System.Array.IndexOf(TurAd, q[3]); if (t < 0) continue; hepsi.Add(new Kayit { ad = q[0], veren = q[1], semt = q[2], tur = (Is)t, ver = q.Length > 5 ? q[4] : null, soz = q[q.Length - 1] }); } } return hepsi;
        }
        private static string Buyuk(string s) => s.ToUpper(new CultureInfo("tr-TR")); private static Vector2 Duz(Vector3 v) => new Vector2(v.x, v.z);
        private static bool Onu(int i, out Vector3 p, out float yaw) { NHWorld.Poi o = NHWorld.Pois[i]; yaw = o.yaw + 180; p = Vector3.zero; if (o.w <= 0 || string.IsNullOrEmpty(o.name) || o.name.Length > 26) return false; Vector3 dis = Quaternion.Euler(0, yaw, 0) * Vector3.forward; Vector2 q = o.s + new Vector2(dis.x, dis.z) * 1.5f; if (NHWorld.IsWater(q.x, q.y)) return false; p = new Vector3(q.x, NHWorld.SurfaceY(q.x, q.y), q.y); return true; }
        /// <summary>Merkeze az-cok uzaklıkta, önünde durulabilen bir dükkân. semt verilirse orada, tohum verilirse hep aynısı.</summary>
        private static int DukkanBul(Vector2 m, float az, float cok, string semt, int tohum)
        {
            int n = 0, en = -1; NHRng r = new NHRng(tohum == 0 ? Random.Range(1, 1 << 30) : tohum); string S = semt == null ? null : Buyuk(semt); for (int i = 0; i < NHWorld.Pois.Length; i++) { Vector2 s = NHWorld.Pois[i].s; float u = (s - m).magnitude; if (u < az || u > cok || S != null && !NHMapData.Districts[NHWorld.DistrictAt(s.x, s.y)].title.StartsWith(S) || !Onu(i, out _, out _)) continue; if (r.Int(0, ++n) == 0) en = i; } return en;
        }

        /// <summary>Semtte, önünde durulabilen dükkân; aynı tohum hep aynı yeri verir.</summary>
        public static bool SemtYeri(string semt, int tohum, out Vector3 p, out float yaw) { p = default; yaw = 0; int k = DukkanBul(Vector2.zero, 0, 1e9f, semt, Mathf.Max(1, tohum)); return k >= 0 && Onu(k, out p, out yaw); }
        /// <summary>İş ilanları: kurye ve en yakın üç görev.</summary>
        public void Ilan(System.Action kurye)
        {
            List<Kayit> l = Hepsi(); Vector2 ben = Duz(pl.WorldPos); List<KeyValuePair<float, int>> s = new List<KeyValuePair<float, int>>(); bool kaldi = false; for (int i = 0; i < l.Count; i++) if (!NHSave.GorevBitti(l[i].ad)) kaldi = true;
            for (int i = 0; i < l.Count; i++) { if (kaldi && NHSave.GorevBitti(l[i].ad)) continue; int d = DukkanBul(ben, 0, 1e9f, l[i].semt, 77 + i * 13); if (d >= 0) s.Add(new KeyValuePair<float, int>((NHWorld.Pois[d].s - ben).magnitude, i)); } s.Sort((a, b) => a.Key.CompareTo(b.Key));
            List<(string, System.Action)> o = new List<(string, System.Action)> { ("Kurye işi (hemen)", kurye) }; for (int k = 0; k < Mathf.Min(3, s.Count); k++) { int i = s[k].Value; o.Add((l[i].ad + "  (" + l[i].semt + ", " + (s[k].Key / 1000).ToString("0.0") + " km, " + NHSave.TL(Para[(int)l[i].tur]) + ")", () => Al(i))); } NHHikaye.Ilan(o); o.Add(("Bölge mücadelesi", () => NHBolge.Ilan())); o.Add(("Boş ver", null)); NHSocial.Sor("İş ilanları", "Bugün ne yapıyoruz?", o.ToArray());
        }
        public bool Al(int i)
        {
            Temizle(); no = i; Su = Hepsi()[i]; int d = DukkanBul(Duz(pl.WorldPos), 0, 1e9f, Su.semt, 77 + i * 13); if (d < 0) { Su = null; NHHud.Toast("Bu iş kapanmış"); return false; } Onu(d, out verenYer, out verenYaw); Durum = Asama.Git; Isaretle(verenYer); NHHud.Toast(Su.ad + ": " + Su.veren + " seni " + NHWorld.Pois[d].name + " önünde bekliyor"); return true;
        }
        private void Isaretle(Vector3 p) { Hedef = p; isaret.gameObject.SetActive(true); isaret.position = p; map.SetTarget(Duz(p)); }
        private void Temizle() { if (veren != null) Object.Destroy(veren.gameObject); veren = null; if (kedi != null) Object.Destroy(kedi); kedi = null; if (Cete != null && !Cete.over) Cete.Dismiss(); Cete = null; if (Calinan != null && Calinan != pl.Vehicle) Object.Destroy(Calinan.gameObject); Calinan = null; dogdu = YolcuBindi = false; Durum = Asama.Yok; isaret.gameObject.SetActive(false); map.ClearTarget(); }
        public void Birak(string ne) { Temizle(); Su = null; if (ne != "") NHHud.Toast(ne); }
        private void Veren(Vector3 p, float yaw) { if (veren == null) { int m = NHKim.Model(Su.veren, no); veren = NHModels.MakeHuman(m < 0 ? NHModels.Street(3 + no * 5) : m, kok); } veren.gameObject.SetActive(true); veren.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); }

        private void Konus()
        {
            int d; string s = Su.ver; Vector2 v = Duz(verenYer); switch (Su.tur)
            {
                case Is.Paket: d = DukkanBul(v, 350, 1100, null, 0); if (d < 0) { Birak("Alıcı vazgeçti"); return; } yer = NHWorld.Pois[d].name; s ??= "Şunu " + yer + " adlı yere yetiştirir misin? Acelesi var."; break;
                case Is.Yolcu: d = DukkanBul(v, 700, 1900, null, 0); if (d < 0) { Birak("Yolcu vazgeçti"); return; } yer = NHWorld.Pois[d].name; s ??= "Beni " + yer + " önüne atar mısın? Araban varsa hemen çıkalım."; break;
                case Is.Araba: d = DukkanBul(v, 300, 900, null, 0); if (d < 0) { Birak("Arabanın izi kayboldu"); return; } yer = NHWorld.Pois[d].name; s ??= "Arabamı çaldılar! " + yer + " taraflarında görmüşler. Başında birileri varmış, dikkat et."; break;
                case Is.Cete: d = DukkanBul(v, 140, 420, null, 0); if (d < 0) { Birak("Çete dağılmış"); return; } yer = NHWorld.Pois[d].name; s ??= "Serseriler " + yer + " önüne çöktü. Dağıt şunları, mahalle nefes alsın."; break;
                default: d = DukkanBul(v, 50, 190, null, 0); if (d < 0) { Birak("Kedi kendi dönmüş"); return; } yer = ""; s ??= "Kedim kaçtı! Buralardadır, sesini takip et."; break;
            }
            int h = d; NHSocial.Sor(Su.veren, s, ("Hallederim", () => Basla(h)), ("Başka zaman", () => Birak("Görev bırakıldı")));
        }
        private void Basla(int d)
        {
            Durum = Asama.Yap; Onu(d, out Vector3 p, out _); switch (Su.tur)
            {
                case Is.Paket: Kalan = 50 + (p - verenYer).magnitude * 1.4f / 6f; Isaretle(p); break;
                case Is.Yolcu: hedefYolcu = p; Hedef = verenYer; NHHud.Toast("Arabanı yanına çek, yolcu binsin"); break;
                case Is.Araba: { Vector2 q = NHWorld.Pois[d].p; List<Vector2> r = NHNav.Route(Duz(verenYer), q); Vector2 u = r.Count > 2 ? r[r.Count - 2] : q, w = r.Count > 2 ? r[r.Count - 3] : q + Vector2.up; Vector2 y = (u - w).normalized; if (y == Vector2.zero) y = Vector2.up; arabaYaw = Mathf.Atan2(y.x, y.y) * Mathf.Rad2Deg; u += new Vector2(y.y, -y.x) * 2.2f; Isaretle(new Vector3(u.x, NHWorld.SurfaceY(u.x, u.y), u.y)); break; }
                case Is.Cete: Isaretle(p); break;
                default: KediYer = p; kedi = NHSokak.GorevKedi(p, Random.Range(0f, 360f), kok); { Vector2 k = Random.insideUnitCircle * 22; Isaretle(new Vector3(p.x + k.x, NHWorld.SurfaceY(p.x + k.x, p.z + k.y), p.z + k.y)); } NHHud.Toast("İşaretin çevresinde ara, miyavlamayı dinle"); break;
            }
        }
        private Vector3 hedefYolcu; private float arabaYaw;
        private void Bitir(bool yuzYuze)
        {
            Kayit s = Su; long para = Para[(int)s.tur]; NHSave.Earn(para); if (s.tur != Is.Cete) NHHaber.Olay(s.tur == Is.Paket ? "paket" : s.tur == Is.Kedi ? "kedi" : s.tur == Is.Araba ? "araba" : "yolcu", verenYer, s.ad); NHSave.GorevBit(s.ad); NHSave.Rep(NHWorld.DistrictAt(verenYer.x, verenYer.z), 4); NHGelisim.Kazan(s.tur == Is.Cete ? NHDal.Kavga : s.tur == Is.Araba || s.tur == Is.Yolcu ? NHDal.Surus : NHDal.Muhabbet, 12);
            if (s.tur == Is.Araba && Calinan != null) { NHVehicle v = Calinan; if (pl.Vehicle == v) pl.ForceExit(); Object.Destroy(v.gameObject, 12); Calinan = null; } NHHumanoid h = veren; veren = null; Temizle(); Su = null; if (h != null) Object.Destroy(h.gameObject, 25); NHHud.Toast(s.ad + " tamam: " + NHSave.TL(para)); if (yuzYuze) NHSocial.Sor(s.veren, s.soz, ("Eyvallah", null)); else NHTelefon.Mesaj(s.veren, s.soz);
        }

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Kayit");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (Durum == Asama.Yok || dt <= 0) return; if (NHInput.Down(NHKey.J)) { Birak("Görev bırakıldı"); return; } Vector3 p = pl.WorldPos; NHVehicle a = pl.Vehicle; bool yaya = a == null, yavas = pl.SpeedKmh < 6; float u = (Duz(p) - Duz(Hedef)).magnitude, uv = (Duz(p) - Duz(verenYer)).magnitude;
            if (!YolcuBindi) { if (uv < 90 && (veren == null || !veren.gameObject.activeSelf)) Veren(verenYer, verenYaw); else if (uv > 130 && veren != null) veren.gameObject.SetActive(false); }
            if (bekle > 0) { bekle -= dt; return; }
            if (Durum == Asama.Git) { if (uv < (yaya ? 3.4f : 12) && yavas) { bekle = 1; Konus(); } return; }
            if (Durum == Asama.Don) { if (uv < (Su.tur == Is.Araba ? 16 : 3.6f) && yavas && (Su.tur != Is.Araba || a == Calinan)) Bitir(true); else if (Su.tur == Is.Araba && Calinan == null) Birak("Araba hurda oldu, görev bitti"); return; }
            switch (Su.tur)
            {
                case Is.Paket: Kalan -= dt; if (Kalan <= 0) { Birak("Geç kaldın, paket soğudu"); return; } if (u < 4.5f && yavas) Bitir(false); break;
                case Is.Yolcu:
                    if (!YolcuBindi) { if (a != null && a.kind == NHVehicle.Kind.Car && uv < 13 && yavas) { YolcuBindi = true; if (veren != null) veren.gameObject.SetActive(false); Isaretle(hedefYolcu); NHHud.Toast(Su.veren + " bindi: " + yer); } }
                    else if (a == null && uv > 0) { NHHud.Toast("Yolcun arabada bekliyor"); bekle = 6; } else if (a != null && u < 16 && yavas) { YolcuBindi = false; Vector3 h = Hedef; verenYer = h; Veren(h, Quaternion.LookRotation(Flat(p - h)).eulerAngles.y); YolcuBindi = true; Bitir(true); } break;
                case Is.Araba:
                    if (!dogdu && u < 130) { dogdu = true; Calinan = NHVehicle.Create(NHVehicle.Kind.Car, no % 2 == 0 ? NHModels.Sport : NHModels.Sedan, (NHCol)((int)NHCol.P0 + no % 14), Hedef + Vector3.up * .4f, arabaYaw, kok); Cete = NHLootFight.Spawn(Hedef + Quaternion.Euler(0, arabaYaw, 0) * Vector3.right * 3.5f, 3, NHTaraf.Cete, 1, true, false, 4); }
                    if (dogdu && Calinan == null) { Birak("Araba hurda oldu, görev bitti"); return; } if (dogdu && a == Calinan) { Durum = Asama.Don; Isaretle(verenYer); NHHud.Toast("Arabayı sahibine götür"); } break;
                case Is.Cete:
                    if (!dogdu && u < 95) { dogdu = true; Cete = NHLootFight.Spawn(Hedef, 5, NHTaraf.Cete, 2, true, false, 6); if (Cete == null) dogdu = false; } if (dogdu && Cete != null && (Cete.over || Cete.Active == 0)) Bitir(false); break;
                default:
                    if (kedi == null) { Birak("Kedi kayboldu"); return; } float k = (p - KediYer).magnitude; if ((ses -= dt) <= 0) { ses = Random.Range(2.5f, 4.5f); if (k < 60) NHSokak.Miyavla(KediYer); } if (k < 2.4f && yaya) { Object.Destroy(kedi); kedi = null; Durum = Asama.Don; Isaretle(verenYer); NHHud.Toast("Kediyi buldun, sahibine götür"); } break;
            }
        }
        private static Vector3 Flat(Vector3 v) { v.y = 0; return v.sqrMagnitude < .01f ? Vector3.forward : v; }
        /// <summary>İş kutusunun iki satırı.</summary>
        public void Yazi(out string a, out string b)
        {
            string m = (Duz(Hedef) - Duz(pl.WorldPos)).magnitude.ToString("0") + " m"; a = Su.ad; b = Durum == Asama.Git ? Su.veren + " ile konuş    " + m : Durum == Asama.Don ? (Su.tur == Is.Araba ? "Arabayı götür: " : "Geri dön: ") + Su.veren + "    " + m : Su.tur == Is.Paket ? yer + "    " + Kalan.ToString("0") + " sn    " + m : Su.tur == Is.Yolcu ? (YolcuBindi ? "Bırak: " + yer + "    " + m : "Arabayla yanaş") : Su.tur == Is.Araba ? "Çalınan arabayı al    " + m : Su.tur == Is.Cete ? (dogdu && Cete != null ? "Kalan " + Cete.Active : "Çeteyi bul") + "    " + m : "Kediyi ara    " + m;
        }
    }

    /// <summary>Haritadaki gerçek berber ve kuaförler: tıraş ve saç rengi.</summary>
    public static class NHBerber
    {
        private static List<int> yer; private static int su = -1; private static readonly string[] RenkAd = { "Doğal", "Simsiyah", "Kumral", "Platin", "Neon pembe", "Neon mavi" }; private static readonly Color[] Renk = { Color.white, new Color(.35f, .35f, .4f), new Color(5f, 3.2f, 1.7f), new Color(13f, 12.2f, 11f), new Color(16f, 1.2f, 8.5f), new Color(1f, 6.5f, 16f) };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { yer = null; su = -1; }
        public static List<int> Yerler() { if (yer != null) return yer; yer = new List<int>(); for (int i = 0; i < NHWorld.Pois.Length; i++) { string s = (NHWorld.Pois[i].name ?? "").ToLower(new CultureInfo("tr-TR")); if (NHWorld.Pois[i].w > 0 && (s.Contains("berber") || s.Contains("kuaför"))) yer.Add(i); } return yer; }
        public static bool Yakin(Vector3 p, out string s) { s = ""; su = -1; Vector2 q = new Vector2(p.x, p.z); foreach (int i in Yerler()) if ((NHWorld.Pois[i].s - q).sqrMagnitude < 3.2f * 3.2f) { su = i; s = "[E] " + NHWorld.Pois[i].name; return true; } return false; }
        public static void Kullan(NHPlayer pl) { if (su < 0) return; string ad = NHWorld.Pois[su].name; NHSocial.Sor(ad, Laf(), ("Tıraş ol (150 TL)", () => { if (NHSave.Pay(150)) { NHLootFight.Heal(10, 0, true); NHSocial.Sor(ad, Laf(), ("Eline sağlık usta", null)); } }), ("Saçımı boya (400 TL)", () => Boya(pl, ad)), ("Bakıp çıkacağım", null)); }
        private static string Laf() => NHMetin.Sec("berber", "Usta") ?? "Hoş geldin, buyur otur.";
        private static void Boya(NHPlayer pl, string ad) { List<(string, System.Action)> o = new List<(string, System.Action)>(); for (int i = 0; i < Renk.Length; i++) { int k = i; o.Add((RenkAd[i], () => { if (!NHSave.Pay(400)) return; NHSave.Sac = k; Uygula(pl); NHSocial.Sor(ad, Laf(), ("Eline sağlık usta", null)); })); } NHSocial.Sor(ad, "Hangi renk olsun?", o.ToArray()); }
        /// <summary>Kayıtlı saç rengini oyuncuya giydirir; boyanan malzeme sayısını döndürür.</summary>
        public static int Uygula(NHPlayer pl) { int n = 0, k = Mathf.Clamp(NHSave.Sac, 0, Renk.Length - 1); foreach (Renderer r in pl.GetComponentsInChildren<Renderer>(true)) { Material[] l = r.sharedMaterials; bool d = false; for (int i = 0; i < l.Length; i++) { if (l[i] == null || !l[i].HasProperty("_DetailAlbedoMapScale") || Mathf.RoundToInt(l[i].GetFloat("_DetailAlbedoMapScale")) != 2 || !l[i].HasProperty("_BaseColor") || l[i].shader.name.IndexOf("Insan", System.StringComparison.OrdinalIgnoreCase) < 0) continue; if (!l[i].name.EndsWith("_boya")) l[i] = new Material(l[i]) { name = l[i].name + "_boya" }; l[i].SetColor("_BaseColor", Renk[k]); d = true; n++; } if (d) r.sharedMaterials = l; } return n; }
    }
}
