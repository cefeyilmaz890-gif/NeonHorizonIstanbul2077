using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Sokak yarışındaki üç rakip. Yakındayken gerçek arabadır; oyuncudan 260 m uzaklaşınca ya da takılınca yalnız yoldaki ilerlemesi hesaplanır.</summary>
    public class NHRakip
    {
        public class Surucu { public string ad, soz, kayip; public int tip; public NHCol renk; public float hiz, ilerleme, bitis = -1, sanalT; public NHVehicle v; public NHSurucu s; public int parca, sanalSay; }
        private static readonly string[] Kadro = {
            "Tornavida Nuri|Arabayı ben topladım. Dağılırsa da ben toplarım.|Vites kolu elimde kaldı kardeş.", "Kontak Selin|Aynadan bak, birazdan beni göremeyeceksin.|Tamam, bu seferlik senin.", "Amortisör Rıza|Çukur varsa yol vardır.|Belim gitti belim.", "Gece Kuşu|Işık yeşilse geç, kırmızıysa daha hızlı geç.|Güneş mi doğdu, gözüm kamaştı.",
            "Egzoz Emre|Beni görmeden önce duyarsın.|Mahalle uyandı, ben hâlâ yoldayım.", "Baklava Hatice|Tepsi arkada, dökmeden kazanacağım.|Şerbeti döktüm, sayılmaz.", "Sessiz Kenan|...|...", "Köprü Aylin|Köprü trafiğinde büyüdüm ben. Bu bana boş yol.|Tıkandım kaldım, alıştığım şey." };
        public readonly List<Surucu> hepsi = new List<Surucu>(); private List<Vector2> yol; private float[] uz; private float boy; private int benParca; public float Ben { get; private set; } private Transform kok; private readonly List<KeyValuePair<NHVehicle, float>> eski = new List<KeyValuePair<NHVehicle, float>>();

        private static List<string[]> kadro;
        /// <summary>Koddaki rakipler + Metin/rakip.txt (lakap | araba | yarış sözü | kaybedince).</summary>
        public static List<string[]> KadroAl()
        {
            if (kadro != null) return kadro; kadro = new List<string[]>(); int say = 0; foreach (string s in Kadro) { string[] q = s.Split('|'); kadro.Add(new[] { q[0], (say++ % 3) switch { 0 => "spor", 1 => "hatchback", _ => "sedan" }, q[1], q[2] }); } TextAsset f = Resources.Load<TextAsset>("NeonHorizon/Metin/rakip"); if (f != null) foreach (string s in f.text.Split('\n')) { string[] q = s.Split('|'); if (q.Length != 4) continue; for (int i = 0; i < 4; i++) q[i] = q[i].Trim(); q[1] = q[1].ToLowerInvariant(); kadro.Add(q); } return kadro;
        }
        private static NHCol Renk(string a) => a.Contains("siyah") || a.Contains("karbon") ? NHCol.Black : a.Contains("mavi") ? NHCol.Blue : a.Contains("turuncu") ? NHCol.Orange : a.Contains("gri") ? NHCol.Grey : (NHCol)((int)NHCol.P0 + Random.Range(0, 14));
        public void Kur(List<Vector2> r, Transform k)
        {
            Bosalt(true); yol = r; kok = k; uz = new float[r.Count]; for (int i = 1; i < r.Count; i++) uz[i] = uz[i - 1] + Vector2.Distance(r[i - 1], r[i]); boy = uz[r.Count - 1]; benParca = 0; Ben = 0; List<string[]> torba = new List<string[]>(KadroAl());
            for (int i = 0; i < 3; i++) { int c = Random.Range(0, torba.Count); string[] q = torba[c]; torba.RemoveAt(c); Surucu s = new Surucu { ad = q[0], soz = q[2], kayip = q[3], tip = q[1].Contains("sedan") ? NHModels.Sedan : q[1].Contains("hatch") || q[1].Contains("ralli") ? NHModels.Hatch : NHModels.Sport, renk = Renk(q[1]), hiz = 25 - i * 2.5f + Random.Range(-1f, 1f), ilerleme = Mathf.Min(10 + i * 9, boy * .5f) }; hepsi.Add(s); Var(s, i % 2 == 0 ? 1.7f : -1.7f); s.s.dur = true; }
            Surucu b = hepsi[Random.Range(0, 3)]; NHHud.Toast(b.ad + ": \"" + b.soz + "\"");
        }
        private Vector2 Yer(float m, out Vector2 yon, out int p) { p = 0; while (p < yol.Count - 2 && uz[p + 1] < m) p++; yon = (yol[p + 1] - yol[p]).normalized; return Vector2.Lerp(yol[p], yol[p + 1], (m - uz[p]) / Mathf.Max(.01f, uz[p + 1] - uz[p])); }
        private void Var(Surucu s, float yan)
        {
            Vector2 q = Yer(s.ilerleme, out Vector2 d, out int p); s.parca = p; q += new Vector2(d.y, -d.x) * yan; s.v = NHVehicle.Create(NHVehicle.Kind.Car, s.tip, s.renk, new Vector3(q.x, NHWorld.SurfaceY(q.x, q.y) + .5f, q.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, kok); s.v.Driven = true; s.s = new NHSurucu { v = s.v, hiz = s.hiz, yarisci = true }; List<Vector2> r = yol.GetRange(p, yol.Count - p); r[0] = q; s.s.Rota(r); s.sanalT = 0;
        }
        private float Ilerle(Vector2 me, ref int p) { float en = 1e9f, u = uz[p]; int bi = p; for (int k = p; k < Mathf.Min(yol.Count - 1, p + 10); k++) { Vector2 d = yol[k + 1] - yol[k]; float t = Mathf.Clamp01(Vector2.Dot(me - yol[k], d) / Mathf.Max(.01f, d.sqrMagnitude)), q = (yol[k] + d * t - me).sqrMagnitude; if (q < en - .01f) { en = q; bi = k; u = uz[k] + d.magnitude * t; } } if (en < 45 * 45) p = bi; else u = uz[p]; return u; }
        public int Sira { get { int n = 1; foreach (Surucu s in hepsi) if (s.bitis >= 0 || s.ilerleme > Ben) n++; return n; } }

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Surucu");
        public void Tick(float dt, float gecen, bool basla, NHPlayer pl, NHTraffic tr)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            for (int i = eski.Count - 1; i >= 0; i--) { KeyValuePair<NHVehicle, float> e = eski[i]; if (e.Key == null || e.Key == pl.Vehicle) eski.RemoveAt(i); else if (e.Value < dt) { Object.Destroy(e.Key.gameObject); eski.RemoveAt(i); } else { e.Key.Drive(new Vector2(0, e.Key.vel.sqrMagnitude > 1 ? -1 : 0), false, false, dt); eski[i] = new KeyValuePair<NHVehicle, float>(e.Key, e.Value - dt); } }
            if (hepsi.Count == 0) return; Vector2 me = new Vector2(pl.WorldPos.x, pl.WorldPos.z); Ben = Ilerle(me, ref benParca);
            foreach (Surucu s in hepsi)
            {
                if (s.v != null)
                {
                    if (s.v == pl.Vehicle) { s.v = null; s.s = null; s.sanalT = 1e9f; continue; } Vector2 q = new Vector2(s.v.transform.position.x, s.v.transform.position.z); s.ilerleme = Mathf.Max(s.ilerleme, Ilerle(q, ref s.parca)); s.s.dur = !basla || s.bitis >= 0; s.s.Tick(dt, tr); if (s.bitis < 0 && s.ilerleme > boy - 22) s.bitis = gecen;
                    if (s.bitis < 0 && ((q - me).sqrMagnitude > 260 * 260 || s.s.Takilma >= 2)) { Object.Destroy(s.v.gameObject); s.v = null; s.s = null; s.sanalT = 4; s.sanalSay++; }
                }
                else if (basla && s.bitis < 0 && s.sanalT < 1e8f) { s.sanalT -= dt; s.ilerleme += s.hiz * .68f * dt; if (s.ilerleme > boy - 22) { s.bitis = gecen; continue; } float u = (Yer(s.ilerleme, out _, out _) - me).magnitude; if (s.sanalT <= 0 && u > 45 && u < 200) Var(s, 1.7f); }
            }
        }
        public string KaybedenSoz(int sira) { if (sira != 1 || hepsi.Count == 0) return ""; Surucu s = hepsi[Random.Range(0, hepsi.Count)]; return s.ad + ": \"" + s.kayip + "\""; }
        /// <summary>Yarış bitti: arabalar durur, 8 sn sonra kalkar.</summary>
        public void Bosalt(bool hemen) { foreach (Surucu s in hepsi) if (s.v != null) { if (hemen) Object.Destroy(s.v.gameObject); else eski.Add(new KeyValuePair<NHVehicle, float>(s.v, 8)); } hepsi.Clear(); }
    }
}
