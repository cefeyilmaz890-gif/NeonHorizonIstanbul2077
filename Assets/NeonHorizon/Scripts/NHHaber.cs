using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Şehir haberleri: oyuncunun karıştığı olaylar biriktirilir, ertesi sabah 06.00'dan sonra Neon FM bülteninde, kahvede ve telefonda duyulur.</summary>
    public static class NHHaber
    {
        private static float sonSaat = -1, sira; private static int enYildiz, okunan; private static bool yakalandi; private static readonly List<string> bulten = new List<string>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { sonSaat = -1; sira = 0; enYildiz = okunan = 0; yakalandi = false; bulten.Clear(); }
        public static int Bekleyen => NHSave.Haber.Count; public static IReadOnlyList<string> Bulten => bulten; private static readonly string[] Bos = { "Dün gece sakin geçti. Tek ihbar, dron pervanesine takılan çamaşır ipiydi.", "Olaysız bir gün geride kaldı. Martılar simit fiyatını protesto etti.", "Dünün en büyük olayı, vapurun üç dakika erken kalkması oldu." };
        /// <summary>Koddaki kalıplar; Metin/olay.txt varsa ona ek olarak kullanılır. {0} semt, {1} ayrıntı.</summary>
        private static readonly Dictionary<string, string[]> Kalip = new Dictionary<string, string[]>
        {
            ["yarış"] = new[] { "{0} dün gece kaçak yarışla inledi. Kazanan, plakası okunamayan bir sürücü.", "{0} sakinleri şikâyetçi: Egzoz sesinden çay bardakları titremiş. Birinci gelen aranıyor." }, ["yarış kaybı"] = new[] { "{0} dün kaçak yarışa sahne oldu. Görgü tanıkları, {1} sırada gelen sürücünün çok üzgün olduğunu söyledi." },
            ["kaçış"] = new[] { "{0} dün polis kovalamacasıyla karıştı. {1} yıldızlı şüpheli kayıplara karıştı.", "Polis, {0} çevresinde bir sürücüyü elinden kaçırdı. Ekipler, köşeyi çok iyi döndüğünü kabul ediyor." }, ["yakalandı"] = new[] { "{0} dün kısa süren bir kovalamacaya sahne oldu. Şüpheli cezasını ödeyip çıktı.", "Polis, {0} semtinde peşine düştüğü şüpheliyi yakaladı. Şüpheli, trafikten yakındı." },
            ["çatışma"] = new[] { "{0} dün silah sesleriyle uyandı. {1} kişilik çete dağıtıldı, dağıtan kişi ortada yok.", "{0} esnafı kepengi yeniden açtı. {1} kişilik çeteyi tek kişinin püskürttüğü söyleniyor." }, ["paket"] = new[] { "{0} semtinde gizemli kurye: \"{1}\" teslimatı herkesi şaşırttı." }, ["kedi"] = new[] { "Günün güzel haberi: {0} semtinde kaybolan kedi evine döndü. Kedi yorum yapmadı." }, ["araba"] = new[] { "{0} semtinde çalınan araba sahibine kavuştu. Hırsızlar hâlâ yürüyor." }, ["yolcu"] = new[] { "{0} semtinde bir sürücü yolda kalana kapısını açtı. Şehir hâlâ ölmemiş." }
        };
        public static void Olay(string tur, Vector3 p, string ek = "")
        {
            string s = NHMetin.Say("olay") > 0 && (Random.value < .75f || !Kalip.ContainsKey(tur)) ? NHMetin.Sec("olay", tur) : null; if (s == null) { if (!Kalip.TryGetValue(tur, out string[] l)) return; s = l[Random.Range(0, l.Length)]; } string yer = NHWorld.DistrictName(p); if (string.IsNullOrEmpty(yer)) yer = "Sahil"; else yer = Baslik(yer); s = s.Replace("{0}", yer).Replace("{1}", ek);
            List<string> h = NHSave.Haber; if (h.Contains(s)) return; h.Add(s); while (h.Count > 6) h.RemoveAt(0); NHSave.Write();
        }
        private static string Baslik(string s) => new System.Globalization.CultureInfo("tr-TR").TextInfo.ToTitleCase(s.ToLower(new System.Globalization.CultureInfo("tr-TR")));
        public static void Yakalandi() => yakalandi = true;
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHHaber");
        public static void Tick(float dt, float saat, NHPlayer pl)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (dt <= 0) return; int y = NHPolis.Yildiz; if (y > 0) enYildiz = Mathf.Max(enYildiz, y); else { if (enYildiz > 0) Olay(yakalandi ? "yakalandı" : "kaçış", pl.WorldPos, enYildiz.ToString()); enYildiz = 0; yakalandi = false; }
            if (sonSaat >= 0 && saat != sonSaat) { float ge = (saat - sonSaat + 24) % 24, al = (6 - sonSaat + 24) % 24; if (al > 0 && al <= ge && ge < 23.5f) Sabah(); } sonSaat = saat;
            if (okunan >= bulten.Count || (sira -= dt) > 0 || y > 0 || NHLootFight.Fighting > 0 || !NHHud.Bos) return; bool arac = pl.Vehicle != null && pl.Vehicle.kind == NHVehicle.Kind.Car; if (!arac && !NHKiraat.Icerde) return; NHHud.Toast((arac ? "Neon FM Haber: " : "TV Haber: ") + bulten[okunan++]); sira = 9;
        }
        /// <summary>Saat 06.00: dünün olayları bültene geçer, ilk haber telefona düşer.</summary>
        public static void Sabah() { bulten.Clear(); bulten.AddRange(NHSave.Haber); NHSave.Haber.Clear(); NHSave.Write(); if (bulten.Count == 0) bulten.Add(Bos[Random.Range(0, Bos.Length)]); okunan = 0; sira = 6; if (NHSave.Met) NHTelefon.Mesaj("Neon FM Haber", string.Join("\n", bulten)); }
    }
}
