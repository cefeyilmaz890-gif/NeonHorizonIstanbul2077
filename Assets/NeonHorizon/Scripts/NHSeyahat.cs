using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Hızlı seyahat: durakta bilet alınır, aynı duraktan geçen hatların semtlerine gidilir; yol süresi saate eklenir.</summary>
    public static class NHSeyahat
    {
        private static readonly List<string> ad = new List<string>(); private static int adSayi = -1;
        /// <summary>Oyuncunun yanındaki durağın sırası; yoksa -1.</summary>
        public static int Yakin(Vector3 p)
        {
            int en = -1; float d = 3.4f * 3.4f; for (int i = 0; i < NHTransit.StopPos.Count; i++) { Vector2 q = NHTransit.StopPos[i]; float u = (q.x - p.x) * (q.x - p.x) + (q.y - p.z) * (q.y - p.z); if (u < d) { d = u; en = i; } } return en;
        }
        /// <summary>Durağın adı: semt ve sokak.</summary>
        public static string Ad(int i)
        {
            if (adSayi != NHTransit.StopPos.Count) { ad.Clear(); adSayi = NHTransit.StopPos.Count; for (int k = 0; k < adSayi; k++) ad.Add(null); }
            if (ad[i] != null) return ad[i]; Vector2 q = NHTransit.StopPos[i]; NHWorld.Edge e = NHWorld.Nearest(q.x, q.y, 30, 0x1F, out _, out _); return ad[i] = Semt(i) + (e != null && !string.IsNullOrEmpty(e.name) ? ", " + e.name : "");
        }
        private static string Semt(int i) { Vector2 q = NHTransit.StopPos[i]; string s = NHWorld.DistrictName(new Vector3(q.x, 0, q.y)); System.Globalization.CultureInfo tr = new System.Globalization.CultureInfo("tr-TR"); return tr.TextInfo.ToTitleCase(s.ToLower(tr)); }
        /// <summary>Bir duraktan gidilebilecek yerler: 70 m içinden geçen her hattın her semtinden bir durak, yakından uzağa.</summary>
        public static List<(int durak, string hat, float km)> Yerler(int bu)
        {
            List<(int, string, float)> l = new List<(int, string, float)>(); Vector2 o = NHTransit.StopPos[bu]; string burasi = Semt(bu); HashSet<string> var_ = new HashSet<string> { burasi }; int bas = 0;
            foreach (NHTransit.Line h in NHTransit.Lines)
            {
                int n = h.stops.Count; int bin = -1; float d = 70 * 70; for (int k = 0; k < n; k++) { float u = (NHTransit.StopPos[bas + k] - o).sqrMagnitude; if (u < d) { d = u; bin = k; } }
                if (bin >= 0) for (int f = 1; f < n; f++) foreach (int k in new[] { bin + f, bin - f }) if (k >= 0 && k < n && var_.Add(Semt(bas + k))) l.Add((bas + k, h.name, Mathf.Abs(h.stops[k] - h.stops[bin]) / 1000f));
                bas += n;
            }
            l.Sort((a, b) => a.Item3.CompareTo(b.Item3)); return l;
        }
        public static int Ucret(float km) => 20 + Mathf.RoundToInt(km * 1.2f) * 5;
        public static int Dakika(float km) => 5 + Mathf.RoundToInt(km * 3.5f);

        public static void Ac(int bu, NHShop shop, NHAtmosphere atmo, System.Action<Vector3> git)
        {
            if (NHPolis.Yildiz > 0) { NHHud.Toast("Peşinde polis varken durakta beklenmez!"); return; }
            List<(string, string, long, System.Action)> m = new List<(string, string, long, System.Action)>();
            foreach ((int durak, string hat, float km) y in Yerler(bu))
            {
                (int durak, string hat, float km) s = y; int dk = Dakika(y.km); m.Add((Ad(y.durak), y.hat + "  |  " + y.km.ToString("0.0") + " km, " + dk + " dk", Ucret(y.km), () =>
                {
                    shop.Close(); if (atmo != null) atmo.hour = (atmo.hour + dk / 60f) % 24; Vector2 q = NHTransit.StopPos[s.durak]; git?.Invoke(new Vector3(q.x, 0, q.y)); NHHud.Toast(Ad(s.durak) + " durağında indin. Saat " + (atmo != null ? atmo.Clock : ""));
                }));
            }
            if (m.Count == 0) { NHHud.Toast("Bu duraktan şu an sefer yok"); return; } shop.Sec("DURAK: " + Semt(bu).ToUpper(new System.Globalization.CultureInfo("tr-TR")), m);
        }
    }
}
