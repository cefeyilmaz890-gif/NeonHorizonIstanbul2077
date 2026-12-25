using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Bölge mücadelesi. Semtlerin bir kısmı beş çeteden birinin elinde başlar. Çetenin nöbetçilerini yendikçe gücü düşer, sıfırlanınca reisle son çatışma açılır; kazanılırsa semt mahalleye geçer ve her gün fon öder. Kurtarılan semte bazen geri saldırırlar.</summary>
    public class NHBolge : MonoBehaviour
    {
        public static readonly string[] Cete = { "Kepenkçiler", "Usturalar", "Kara Poyraz", "Parazitler", "Dikenler" }; public static readonly Color[] Renk = { new Color(.35f, .9f, 1), new Color(1, .35f, .75f), new Color(1, .62f, .25f), new Color(.75f, .5f, 1), new Color(.75f, 1, .4f) };
        private class Semt { public int no, sahip, guc; public string ad; } private static readonly string[] Reis = { "Kepenk Rıfkı", "Jilet Nermin", "Reis Poyraz", "Cızırtı Bekir", "Diken Zehra" };
        private static NHBolge me; private NHPlayer pl; private NHMap map; private readonly Dictionary<int, Semt> semt = new Dictionary<int, Semt>(); private float ara = 40, saldiriT = 700, sayac; private NHLootFight.Squad grup; private Semt gs; private bool sonCatisma, savunma; private float sureT; private Vector3 savYer; private int gun = -1; private NHAtmosphere atmo;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;
        public static void Kur(Transform k, NHPlayer p, NHMap m, NHAtmosphere a) { me = new GameObject("Bolge").AddComponent<NHBolge>(); me.transform.SetParent(k, false); me.pl = p; me.map = m; me.atmo = a; me.Yukle(); }
        private void Yukle()
        {
            Dictionary<string, (int, int)> kay = new Dictionary<string, (int, int)>(); foreach (string s in (NHSave.Bolge ?? "").Split(';')) { string[] q = s.Split(':'); if (q.Length == 3 && int.TryParse(q[1], out int o) && int.TryParse(q[2], out int g)) kay[q[0]] = (o, g); }
            // Başlangıç: hali vakti yerinde semtler serbest, gerisi çetelere dağıtılır (hep aynı)
            string[] serbest = { "MODA", "KADIKOY_MERKEZ", "KUZGUNCUK", "BEYLERBEYI", "CADDEBOSTAN", "SALACAK", "FENERBAHCE" }; HashSet<string> ad = new HashSet<string>(); for (int i = 0; i < NHMapData.Districts.Length; i++) { NHMapData.District d = NHMapData.Districts[i]; if (d.name.EndsWith("DOLGU") || d.name.StartsWith("ISL") || d.name == "BESIKTAS" || !ad.Add(d.name)) continue; Semt s = new Semt { no = i, ad = NHNames.Pretty(d.name) }; if (kay.TryGetValue(d.name, out (int, int) v)) { s.sahip = v.Item1; s.guc = v.Item2; } else { bool bos = System.Array.IndexOf(serbest, d.name) >= 0; s.sahip = bos ? -1 : i * 3 % 5; s.guc = bos ? 0 : 60; } semt[i] = s; }
        }
        private void Kaydet() { StringBuilder b = new StringBuilder(); foreach (Semt s in semt.Values) b.Append(NHMapData.Districts[s.no].name).Append(':').Append(s.sahip).Append(':').Append(s.guc).Append(';'); NHSave.Bolge = b.ToString(); NHSave.Write(); }
        /// <summary>Haritada semt adının rengi: serbestse beyaz, değilse çetenin rengi.</summary>
        public static Color HaritaRenk(string ad, Color c) { if (me == null) return c; foreach (Semt s in me.semt.Values) if (NHMapData.Districts[s.no].name == ad) return s.sahip < 0 ? c : Color.Lerp(Renk[s.sahip], Color.white, .15f); return c; }
        public static string HaritaAlt(string ad) { if (me == null) return ""; foreach (Semt s in me.semt.Values) if (NHMapData.Districts[s.no].name == ad) return s.sahip < 0 ? "" : Cete[s.sahip]; return ""; }
        public static int Serbest { get { int n = 0; if (me != null) foreach (Semt s in me.semt.Values) if (s.sahip < 0) n++; return n; } } public static int Toplam => me == null ? 0 : me.semt.Count; public static string Durum => me == null ? "" : (me.gs == null ? "boş" : me.gs.ad + " güç " + me.gs.guc + " sahip " + me.gs.sahip) + (me.sonCatisma ? " son çatışma" : "") + (me.savunma ? " savunma" : ""); public static string Son = ""; public static NHLootFight.Squad Grup => me == null ? null : me.grup;
        /// <summary>İş menüsü: en yakın çete semtine git ya da bulunduğun semtte çatışmayı başlat.</summary>
        public static void Ilan()
        {
            if (me == null) return; List<(string, System.Action)> o = new List<(string, System.Action)>(); Vector2 p = new Vector2(me.pl.WorldPos.x, me.pl.WorldPos.z); int su = NHWorld.DistrictAt(p.x, p.y); if (me.semt.TryGetValue(su, out Semt b) && b.sahip >= 0) o.Add((b.ad + ": " + Cete[b.sahip] + " nöbetçilerini bul (güç %" + b.guc + ")", () => me.Nobet(b)));
            List<Semt> l = new List<Semt>(); foreach (Semt s in me.semt.Values) if (s.sahip >= 0 && s != b) l.Add(s); l.Sort((x, y) => (NHWorld.ToWorld(NHMapData.Districts[x.no].c) - p).sqrMagnitude.CompareTo((NHWorld.ToWorld(NHMapData.Districts[y.no].c) - p).sqrMagnitude)); for (int i = 0; i < Mathf.Min(3, l.Count); i++) { Semt s = l[i]; o.Add(("Haritada göster: " + s.ad + " (" + Cete[s.sahip] + ")", () => { if (NHGorev.SemtYeri(NHMapData.Districts[s.no].title, 5, out Vector3 q, out _)) me.map.SetTarget(new Vector2(q.x, q.z)); })); } o.Add(("Kapat", null)); NHSocial.Sor("Bölgeler", "Serbest semt: " + Serbest + " / " + Toplam + ". Her serbest semt günde 1.500 TL mahalle fonu öder.", o.ToArray());
        }
        private void Nobet(Semt s) { if (grup != null && !grup.over) { NHHud.Toast("Zaten bir çatışmanın içindesin"); return; } Vector3 p = pl.WorldPos; if (!Kose(p, 32, 60, out Vector3 q)) { NHHud.Toast("Bu sokakta kimse yok, birkaç sokak ötede dene"); return; } gs = s; sonCatisma = s.guc <= 0; savunma = false; int n = sonCatisma ? 6 : 3; grup = NHLootFight.Spawn(q, n, NHTaraf.Cete, sonCatisma ? 2 : 1, true, sonCatisma, 5); if (grup == null) { gs = null; return; } map.SetTarget(new Vector2(q.x, q.z)); NHHud.Toast(sonCatisma ? Reis[s.sahip] + " adamlarını topladı. Son çatışma!" : Cete[s.sahip] + " nöbetçileri işaretli köşede"); }
        /// <summary>Oyuncuya az-cok uzaklıkta, yol kenarında bir köşe.</summary>
        private static bool Kose(Vector3 p, float az, float cok, out Vector3 q)
        {
            q = p; float a0 = Random.Range(0, 360f); for (int i = 0; i < 24; i++) { Vector3 d = Quaternion.Euler(0, a0 + i * 45 + i / 8 * 15, 0) * Vector3.forward * Mathf.Lerp(az, cok, i / 8 * .5f); NHWorld.Edge e = NHWorld.Nearest(p.x + d.x, p.z + d.z, 20, 0x3F, out _, out float s); if (e == null || e.bridge) continue; Vector3 y = e.At(s, out Vector3 t); y += new Vector3(t.z, 0, -t.x) * (e.w * .5f - .6f); float u = (y - p).magnitude; if (u < az * .8f || u > cok * 1.3f || NHWorld.IsWater(y.x, y.z)) continue; y.y = NHWorld.SurfaceY(y.x, y.z); q = y; return true; } return false;
        }
        private void Update()
        {
            if (Time.timeScale == 0 || pl == null || !NHWorld.Ready || (sayac += Time.deltaTime) < .5f) return; float dt = sayac; sayac = 0; if (NHOda.Icerde || NHHikaye.Var || NHKucuk.Acik) return; Vector3 p = pl.WorldPos; int su = NHWorld.DistrictAt(p.x, p.z);
            int g = Mathf.FloorToInt(atmo.hour); if (gun >= 0 && g == 8 && gun != 8 && Serbest > 7) { long f = (Serbest - 7) * 1500L; NHSave.Earn(f); NHTelefon.Mesaj("Mahalle Fonu", "Günaydın. Serbest semtlerden bugün " + NHSave.TL(f) + " toplandı, hesabında."); } gun = g;
            if (grup != null) { if (savunma) { sureT -= dt; } if (grup.over) { Sonuc(); return; } if ((grup.center - p).magnitude > 190) { grup.Dismiss(); grup = null; if (savunma) Dustu(); gs = null; } return; }
            if (savunma) { sureT -= dt; if ((savYer - p).magnitude < 75) { grup = NHLootFight.Spawn(savYer, 4, NHTaraf.Cete, 2, true, false, 6); if (grup == null) savunma = false; } else if (sureT < 0) Dustu(); return; }
            if (NHPolis.Yildiz > 0 || NHLootFight.Fighting > 0) return; if ((saldiriT -= dt) < 0) { saldiriT = Random.Range(800, 1300); List<Semt> l = new List<Semt>(); foreach (Semt s in semt.Values) if (s.sahip < 0 && s.guc < 0) l.Add(s); if (l.Count > 0) { Semt s = l[Random.Range(0, l.Count)]; if (NHGorev.SemtYeri(NHMapData.Districts[s.no].title, Random.Range(1, 99), out savYer, out _)) { gs = s; savunma = true; sureT = 420; int c = -s.guc - 1; NHTelefon.Mesaj("Mahalle", Cete[c] + " " + s.ad + " semtine geri geldi. Yedi dakikan var, yer haritanda."); map.SetTarget(new Vector2(savYer.x, savYer.z)); return; } } }
            if (!semt.TryGetValue(su, out Semt b) || b.sahip < 0 || (ara -= dt) > 0) return; ara = Random.Range(100, 170); if (!Kose(p, 45, 70, out Vector3 q)) return; gs = b; sonCatisma = false; grup = NHLootFight.Spawn(q, Random.Range(2, 4), NHTaraf.Cete, 1, b.guc < 60, false, 4); if (grup == null) gs = null;
        }
        private void Sonuc()
        {
            NHLootFight.Squad s = grup; grup = null; if (gs == null) return; Son = "vurulan " + s.killed + " kaçan " + s.fled + " teslim " + s.surrendered + " uyarıldı " + s.alerted; bool yendik = s.killed + s.surrendered > 0 || s.fled > 0 && s.alerted; map.ClearTarget(); if (savunma) { savunma = false; if (yendik) { NHSave.Earn(18000); NHSave.Rep(gs.no, 6); NHHud.Toast(gs.ad + " savunuldu: 18.000 TL"); } else Dustu(); gs = null; return; }
            if (!yendik) { gs = null; return; } if (sonCatisma) { sonCatisma = false; int c = gs.sahip; gs.sahip = -1; gs.guc = -c - 1; NHSave.Earn(60000); NHSave.Rep(gs.no, 15); NHGelisim.Kazan(NHDal.Kavga, 60); NHHud.Toast(gs.ad + " artık serbest! Mahalle 60.000 TL topladı."); NHTelefon.Mesaj("Mahalle", gs.ad + " bugün kepenkleri korkmadan açtı. " + Reis[c] + " için hayır duası edemeyiz ama sana ederiz."); }
            else { gs.guc = Mathf.Max(0, gs.guc - 20); NHSave.Rep(gs.no, 2); NHHud.Toast(gs.guc > 0 ? gs.ad + ": " + Cete[gs.sahip] + " gücü %" + gs.guc : gs.ad + ": " + Cete[gs.sahip] + " dağılıyor. Son çatışma için J, Bölge mücadelesi."); } Kaydet(); gs = null;
        }
        private void Dustu() { savunma = false; if (gs == null) return; int c = gs.guc < 0 ? -gs.guc - 1 : 0; gs.sahip = c; gs.guc = 40; NHTelefon.Mesaj("Mahalle", gs.ad + " yeniden " + Cete[c] + " elinde. Canın sağ olsun, bir daha alırız."); Kaydet(); gs = null; }
        /// <summary>Ölçüm: 1 reisle son çatışma, 2 semti geri isteyen çeteye karşı savunma.</summary>
        public static bool TestKip(int kip) { if (kip == 0) return TestNobet(); if (me == null || !me.semt.TryGetValue(NHWorld.DistrictAt(me.pl.WorldPos.x, me.pl.WorldPos.z), out Semt b)) return false; if (kip == 1) { if (b.sahip < 0) return false; b.guc = 0; me.Nobet(b); return me.grup != null; } if (b.sahip >= 0 || !Kose(me.pl.WorldPos, 32, 60, out me.savYer)) return false; me.gs = b; me.savunma = true; me.sureT = 60; me.Update(); return me.grup != null; }
        public static string TestSemt { get { return me != null && me.semt.TryGetValue(NHWorld.DistrictAt(me.pl.WorldPos.x, me.pl.WorldPos.z), out Semt b) ? b.ad + " sahip " + b.sahip + " güç " + b.guc : "-"; } }
        public static bool TestNobet() { if (me == null || !me.semt.TryGetValue(NHWorld.DistrictAt(me.pl.WorldPos.x, me.pl.WorldPos.z), out Semt b) || b.sahip < 0) return false; me.Nobet(b); return me.grup != null; }
        private void OnDestroy() { if (me == this) me = null; }
    }
}
