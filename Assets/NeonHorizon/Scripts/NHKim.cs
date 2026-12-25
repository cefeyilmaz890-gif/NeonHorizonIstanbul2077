using System.Collections.Generic;

namespace NeonHorizon
{
    /// <summary>Konuşan ile görünen kişi uyuşsun: hangi yaya modeli hangi sözü söyleyebilir. Model numaraları Npc/N1-N43.</summary>
    public static class NHKim
    {
        private static readonly int[] Genc = { 1, 8, 11, 12, 14, 15, 28, 31, 34, 37 }, Usta = { 13, 38 }, Esnaf = { 3, 7, 25, 33, 39 }, Amca = { 3, 7, 25, 27, 36 }, Teyze = { 4, 16, 30, 32, 35 }, Ofis = { 6, 9, 10, 24, 27, 29, 30 }, Deniz = { 3, 7, 36, 39 }, Cocuk = { 40, 41, 42, 43 };
        private static readonly Dictionary<string, int[]> kim = new Dictionary<string, int[]>
        {
            ["Teyze"] = Teyze, ["Tavlacı amca"] = Amca, ["Amca"] = Amca, ["Çocuk"] = Cocuk, ["Öğrenci"] = Genc, ["Mahalle genci"] = Genc, ["Dövmeli genç"] = Genc, ["Kurye"] = new[] { 1, 11, 14, 15, 31, 34, 37 }, ["Sokak kemancısı"] = new[] { 2, 5, 11, 14, 26, 37 }, ["Sokak müzisyeni"] = new[] { 2, 5, 11, 14, 26, 37 },
            ["Emekli öğretmen"] = new[] { 7, 27, 30 }, ["Eski semt sakini"] = new[] { 7, 27, 30, 36 }, ["Sahaf"] = new[] { 7, 11, 27, 36 }, ["Eski demiryolcu"] = new[] { 7, 36 }, ["Kestaneci"] = Esnaf, ["Şemsiyeci"] = Esnaf, ["Esnaf"] = Esnaf, ["Bakkal"] = Esnaf, ["Balık pazarı esnafı"] = Esnaf, ["Çaycı"] = Esnaf, ["Simitçi"] = new[] { 1, 3, 25, 33, 39 }, ["Taksici"] = new[] { 1, 3, 5, 25, 33, 39 },
            ["Gece bekçisi"] = new[] { 3, 5, 39 }, ["Şirket güvenliği"] = new[] { 5, 9, 29 }, ["Apartman görevlisi"] = new[] { 3, 13, 38, 39 }, ["Sanayi ustası"] = Usta, ["Tamirci"] = Usta, ["Tekstil işçisi"] = new[] { 1, 4, 12, 13, 14, 16, 38 }, ["Damat adayı"] = new[] { 1, 9, 11, 29, 31 }, ["Beyaz yaka"] = Ofis, ["Plaza çalışanı"] = Ofis, ["Butik sahibi"] = new[] { 6, 10, 24, 26 }, ["Yat sahibi"] = new[] { 24, 25, 27, 29, 30 },
            ["Sahil koşucusu"] = new[] { 8, 28 }, ["Çocuk bakıcısı"] = new[] { 2, 4, 12, 14, 26 }, ["Çay bahçesi garsonu"] = new[] { 1, 11, 14, 31, 33 }, ["Ressam"] = new[] { 2, 5, 11, 14, 26, 37 }, ["Kayıkçı"] = Deniz, ["Balıkçı"] = Deniz, ["Kaybolmuş turist"] = new[] { 8, 15, 26, 28, 31 }
        };
        // ---- Sokakta anlık bağırmalar: çocuk, genç, yaşlı ve yetişkin ayrı konuşur.
        private static bool In(int[] l, int m) => System.Array.IndexOf(l, m) >= 0;
        public static bool CocukMu(int m) => In(Cocuk, m);
        private static string Sec(int m, string[] cocuk, string[] genc, string[] yasli, string[] orta) { string[] l = In(Cocuk, m) ? cocuk : In(Teyze, m) || m == 7 || m == 27 || m == 36 ? yasli : In(Genc, m) ? genc : orta; return l[UnityEngine.Random.Range(0, l.Length)]; }
        public static string Bagir(int m) => Sec(m, new[] { "Anneee!", "Ben eve gidiyorum!", "Koş, koş, koş!" }, new[] { "Kaçın, silah var!", "Koş oğlum, koş!", "Yere yatın, yere!" }, new[] { "Allah'ım sen koru!", "Bu yaşta bunu da gördük!", "Polis! Polis yok mu burada?" }, new[] { "Allah'ım sen koru!", "Kaçın, silah var!", "Polis! Polis yok mu burada?", "Yere yatın, yere!" });
        public static string Yalvar(int m) => Sec(m, new[] { "Ben bir şey yapmadım!" }, new[] { "Tamam, tamam, sakin ol!", "Ben hiçbir şey görmedim, vallahi görmedim!" }, new[] { "Evladım, indir şunu, günahtır!", "Bende para ne gezer evladım!" }, new[] { "Yapma, çocuğum var!", "Ben hiçbir şey görmedim, vallahi görmedim!" });
        public static string Carp(int m) => Sec(m, new[] { "Aaa, bastın ayağıma!", "Pardon!" }, new[] { "Yavaş ya, yangın mı var?", "Kanka önüne bak!" }, new[] { "Evladım önüne baksana!", "Dizim zaten ağrıyor, yavaş!" }, new[] { "Önüne baksana birader!", "Yavaş ya, yangın mı var?", "Hop hop, kaldırım babanın mı?", "Çayımı döktün, helal et bari." });
        public static string Ceken(int m) => Sec(m, new[] { "Vay be, film gibi!" }, new[] { "Çekiyorum abi, bu yayınlanır!", "Canlı yayındayız, bakın olaya!" }, new[] { "Torun, bu alet nasıl çekiyordu?" }, new[] { "Çekiyorum, bu yayınlanır!", "Canlı yayındayız, bakın olaya!" });
        /// <summary>Şu an konuşulan yayanın modeli; -1 bilinmiyor (herkes uygun).</summary>
        public static int Su = -1;
        public static IEnumerable<string> Adlar => kim.Keys;
        /// <summary>Görev ve olay kişisinin adına uyan yaya modeli; -1 adı kısıtlamıyor (çağıran kendi seçer).</summary>
        public static int Model(string ad, int tohum)
        {
            string a = ad == "Bakkal amca" || ad == "Galeri dayısı" ? "Amca" : ad == "Tamirci çırağı" ? "Öğrenci" : ad == "Çekici şoförü" ? "Taksici" : ad == "Nargileci" || ad == "Kasap" || ad == "Börekçi" || ad == "Aktar" || ad == "Hurdacı" || ad == "Fırın ustası" || ad == "Çiğköfteci" ? "Esnaf" : ad;
            return a != null && kim.TryGetValue(a, out int[] m) ? m[System.Math.Abs(tohum) % m.Length] : -1;
        }
        /// <summary>Tabloda olmayan adlar (Mahalleli, Yoldan geçen, Adalı...) herkese uyar.</summary>
        public static bool Uygun(string ad, int model) => model < 0 || string.IsNullOrEmpty(ad) || !kim.TryGetValue(ad, out int[] m) || System.Array.IndexOf(m, model) >= 0;
    }
}
