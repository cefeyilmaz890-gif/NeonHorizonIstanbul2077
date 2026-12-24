using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Resources/NeonHorizon/Metin içindeki "tür | söz" dosyaları. Bir türün bütün sözleri bitmeden hiçbiri tekrar etmez. Arabada radyo, polis megafonu ve dolandırıcı mesajları da buradan yürür.</summary>
    public static class NHMetin
    {
        private static readonly Dictionary<string, List<string>> hepsi = new Dictionary<string, List<string>>(), torba = new Dictionary<string, List<string>>(); private static readonly HashSet<string> okunan = new HashSet<string>(); private static float radyoT, polisT, spamT;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { hepsi.Clear(); torba.Clear(); okunan.Clear(); radyoT = 25; polisT = 3; spamT = 240; }

        private static void Oku(string dosya)
        {
            if (!okunan.Add(dosya)) return; TextAsset f = Resources.Load<TextAsset>("NeonHorizon/Metin/" + dosya); if (f == null) return;
            foreach (string s in f.text.Split('\n')) { int p = s.IndexOf('|'); if (p < 1) continue; string a = s.Substring(0, p).Trim(), b = s.Substring(p + 1).Trim(); bool isim = dosya == "radyo" || dosya == "telefon" || dosya == "haber" || dosya == "ipucu" || dosya == "reklam" || dosya == "fal" || dosya == "eposta" || dosya == "mac" || dosya == "duvar" || dosya == "esya"; string k = isim ? dosya : dosya + "/" + a; if (!hepsi.TryGetValue(k, out List<string> l)) hepsi[k] = l = new List<string>(); l.Add(dosya == "mac" || dosya == "duvar" ? b : isim ? a + ": " + b : b); }
        }
        public static int Say(string dosya) { Oku(dosya); int n = 0; foreach (KeyValuePair<string, List<string>> k in hepsi) if (k.Key.StartsWith(dosya)) n += k.Value.Count; return n; }
        /// <summary>Sıradaki söz; dosya ya da tür yoksa null.</summary>
        public static string Sec(string dosya, string tur = "")
        {
            Oku(dosya); string k = tur == "" ? dosya : dosya + "/" + tur; if (!hepsi.TryGetValue(k, out List<string> l)) return null; if (!torba.TryGetValue(k, out List<string> t)) torba[k] = t = new List<string>(); if (t.Count == 0) t.AddRange(l); int i = Random.Range(0, t.Count); string s = t[i]; t.RemoveAt(i); return s;
        }

        /// <summary>Sırayla değil, kimliğe göre sabit satır: aynı duvarda hep aynı yazı.</summary>
        public static string Sabit(string dosya, int i) { Oku(dosya); return hepsi.TryGetValue(dosya, out List<string> l) && l.Count > 0 ? l[(i & 0x7fffffff) % l.Count] : null; }
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHMetin");
        public static void Tick(float dt, NHPlayer pl, bool yaris)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (dt <= 0) return; NHVehicle v = pl.Vehicle; bool arac = v != null && v.kind != NHVehicle.Kind.Boat;
            if (NHPolis.Yildiz > 0) { Kovalama(dt, pl, v, arac); return; } polisY = 0;
            polisT = 3; if (v != null && v.kind == NHVehicle.Kind.Car && !yaris && NHLootFight.Fighting == 0 && (radyoT -= dt) <= 0 && NHHud.Bos) { radyoT = Random.Range(50f, 90f); string s = Random.value < .3f ? Sec("reklam") : null; if (s != null) NHHud.Toast("Reklam  " + s); else if ((s = Sec("radyo")) != null) NHHud.Toast(s); }
            if (NHSave.Met && !yaris && (spamT -= dt) <= 0) { spamT = Random.Range(420f, 800f); string s = Random.value < .35f ? Sec("eposta") : null; if (s != null) NHTelefon.Mesaj("Yanlış gelen e-posta", s.Replace(" | ", "\n")); else if ((s = Sec("telefon")) != null) NHTelefon.Mesaj("İstenmeyen", s); }
        }
        private static float ceteT, yolT, sofT; private static bool vardi;
        private static int polisY; private static bool polisG; private static float polisKm;
        /// <summary>Kovalamada iki ses: megafon oyuncuya seslenir (sağa çek, in aşağı...), telsiz ekiplerin kendi aralarındaki konuşmasıdır. Söz o anki duruma göre seçilir.</summary>
        private static void Kovalama(float dt, NHPlayer pl, NHVehicle v, bool arac)
        {
            int y = NHPolis.Yildiz; bool g = NHPolis.Goruluyor; polisT -= dt; float km = arac ? v.Speed * 3.6f : 0; bool ilk = polisY == 0 && g, artti = y > polisY && polisY > 0, kayip = polisG && !g, carpti = polisKm - km > 38; polisKm = km; if (artti || kayip || carpti) polisT = Mathf.Min(polisT, .6f); if (polisY == 0) polisT = 1.6f;
            if (g || polisY > 0) polisY = y; polisG = g; if (polisY == 0 || polisT > 0 || !NHHud.Bos) return; string tur; bool telsiz = false;
            if (!g) { telsiz = true; tur = "telsiz_kayıp"; } else if (Random.value < .3f && y > 1) { telsiz = true; tur = y >= 4 ? "telsiz_destek" : "telsiz_takip"; } else if (!arac) tur = "yaya"; else if (y == 1) tur = "uyarı"; else if (km > 130) tur = "hız"; else if (km < 12) tur = "dur"; else if (y >= 4) tur = "son"; else tur = Random.value < .5f ? "sağaçek" : "kovalama";
            string s = Sec("polis", tur) ?? Sec("polis", y == 1 ? "uyarı" : "kovalama"); if (s == null) { polisT = 5; return; } polisT = telsiz && !g ? Random.Range(8f, 12f) : Random.Range(5.5f, 8.5f); s = Doldur(s, pl, km); NHAudio.Play(NHAudio.Sfx.Telsiz, telsiz ? .5f : .38f, telsiz ? 1 : .8f); NHHud.Toast((telsiz ? "Polis telsizi: " : "Polis megafonu: ") + s);
        }
        /// <summary>{cadde} {semt} {hız} yerlerini doldurur.</summary>
        public static string Doldur(string s, NHPlayer pl, float km) { if (s.IndexOf('{') < 0) return s; string c = NHVenues.StreetAt(pl.WorldPos), m = NHMapData.Districts[NHWorld.DistrictAt(pl.WorldPos.x, pl.WorldPos.z)].title; return s.Replace("{cadde}", c == "" ? m : c).Replace("{semt}", m).Replace("{hız}", Mathf.RoundToInt(km).ToString()); }
        /// <summary>Çatışan çetenin, arabadaki görev yolcusunun ve toplu taşıma şoförünün sözleri.</summary>
        public static void Soz(float dt, NHPlayer pl, NHGorev g)
        {
            if (dt <= 0) return; bool var = NHLootFight.Fighting > 0 && NHPolis.Yildiz == 0; ceteT -= dt; if (var && !vardi) { De("cete", "görünce", "Çete: "); ceteT = 6; } else if (var && ceteT <= 0) { De("cete", Random.value < .6f ? "siperde" : "vurulunca", "Çete: "); ceteT = Random.Range(6f, 11f); } else if (!var && vardi && ceteT < 5) De("cete", "kaçarken", "Çete: "); vardi = var;
            bool yolcu = g != null && g.YolcuBindi && pl.Vehicle != null; if (yolcu) { yolT -= dt; float h = Mathf.Abs(pl.Vehicle.Speed); bool c = eskiHiz - h > 6; eskiHiz = h; if (c && carpT <= 0) { De("yolcu", "çarpınca", "Yolcu: "); carpT = 6; yolT = 9; } carpT -= dt; if (yolT <= 0 && NHHud.Bos) { De("yolcu", h > 25 ? "hızlı gidince" : "sakin", "Yolcu: "); yolT = Random.Range(12f, 20f); } } else { yolT = 6; eskiHiz = 0; }
            if (pl.Ride != null) { if ((sofT -= dt) <= 0 && NHHud.Bos) { De("taksi", "Şoför", "Şoför: "); sofT = Random.Range(28f, 45f); } } else sofT = 5;
        }
        private static float eskiHiz, carpT; private static void De(string d, string t, string on) { string s = Sec(d, t); if (s != null) NHHud.Toast(on + s); }
        /// <summary>Otomatik test: üç sayacı da hemen doldurur.</summary>
        public static void Hizlandir() { radyoT = polisT = spamT = 0; }
    }
}
