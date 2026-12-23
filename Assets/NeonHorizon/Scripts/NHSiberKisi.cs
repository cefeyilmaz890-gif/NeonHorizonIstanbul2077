using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>NPC üzerindeki donanım bilgisi ve üstündeki hack etkileri. Kendi Update'i yoktur; etki varken NHSiberHack yürütür.</summary>
    [DisallowMultipleComponent]
    public class NHSiberKisi : MonoBehaviour
    {
        public static readonly List<NHSiberKisi> Aktif = new List<NHSiberKisi>(128); internal static readonly List<NHSiberKisi> Etkili = new List<NHSiberKisi>(16); private static int sayac;
        /// <summary>NHTraffic.StepPed kancası bağlı mı (bağlı değilse HoldPed ile idare edilir).</summary>
        internal static bool KancaVar;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { Aktif.Clear(); Etkili.Clear(); sayac = 0; KancaVar = false; }

        public int variant; public bool donanimli, cocuk = true; /// <summary>Çipçi gibi hedef alınamayan kişiler.</summary>
        public bool dokunulmaz; /// <summary>NHLootFight'ın yönettiği silahlı kişi.</summary>
        public bool savasci; public NHHumanoid h; private int no; private readonly float[] bitis = new float[NHSiberHack.Adet]; internal Vector3 bak; internal bool dans, kaynadi; internal NHHack son = NHHack.Pisst; private string kimlik; private Renderer[] gizli;
        public void Kur(NHHumanoid insan, int v) { h = insan; variant = v; no = sayac++; savasci = GetComponentInParent<NHLootFight>() != null; cocuk = !NHSiberGorunum.Yetiskin(v); donanimli = NHSiberGorunum.Donanimli(v); }
        private void OnEnable() { Aktif.Add(this); if (gizli != null) { foreach (Renderer r in gizli) if (r != null) r.enabled = true; gizli = null; } }
        private void OnDisable() { Aktif.Remove(this); Etkili.Remove(this); dans = kaynadi = false; System.Array.Clear(bitis, 0, bitis.Length); }
        /// <summary>Çocuklar, dokunulmazlar, yere düşenler ve gizlenenler hedef olmaz.</summary>
        public bool Hedef => !cocuk && !dokunulmaz && gizli == null && h != null && h.enabled;
        public Vector3 Gogus => transform.position + Vector3.up * 1.25f;

        // ------------------------------------------------------------ ETKİ
        public bool Var(NHHack k) => bitis[(int)k] > Time.time; public bool EtkiVar { get { for (int i = 0; i < bitis.Length; i++) if (bitis[i] > Time.time) return true; return false; } }
        internal void Ekle(NHHack k, float sure) { bitis[(int)k] = Mathf.Max(bitis[(int)k], Time.time + sure); if (!Etkili.Contains(this)) Etkili.Add(this); }
        /// <summary>Tutukluk yürümeyi durdurmaz.</summary>
        internal bool YalnizTutukluk { get { for (int i = 0; i < bitis.Length; i++) if (i != (int)NHHack.Tutukluk && bitis[i] > Time.time) return false; return true; } }
        /// <summary>Sahneden kaldırır; havuz kişiyi yeniden açınca görünür olur.</summary>
        internal void Gizle() { gizli = GetComponentsInChildren<Renderer>(true); foreach (Renderer r in gizli) r.enabled = false; dans = kaynadi = false; System.Array.Clear(bitis, 0, bitis.Length); Etkili.Remove(this); }

        // ------------------------------------------------------------ DİĞER SİSTEMLERİN SORGULARI (etki yoksa bedava)
        private static NHSiberKisi Bul(NHHumanoid h) { for (int i = 0; i < Etkili.Count; i++) if (Etkili[i].h == h) return Etkili[i]; return null; }
        /// <summary>Yürüyemez: Beton Ayak, Oynak Havası, Perde, Balık Hafıza, Pişşt.</summary>
        public static bool Kilitli(NHHumanoid h) { KancaVar = true; if (Etkili.Count == 0) return false; NHSiberKisi k = Bul(h); return k != null && (k.Var(NHHack.BetonAyak) || k.Var(NHHack.OynakHavasi) || k.Var(NHHack.Perde) || k.Var(NHHack.BalikHafiza) || k.Var(NHHack.Pisst) || k.Var(NHHack.Hararet)); }
        /// <summary>Oturan ya da çalışan NPC'nin duruşu; Oynak Havası varsa dans.</summary>
        public static int Poz(NHHumanoid h, int poz) { if (Etkili.Count == 0) return poz; NHSiberKisi k = Bul(h); return k != null && k.Var(NHHack.OynakHavasi) ? 2 : poz; }
        /// <summary>Düşman zekâsı için: hedefi göremez.</summary>
        public static bool Kor(NHHumanoid h) { if (Etkili.Count == 0) return false; NHSiberKisi k = Bul(h); return k != null && k.Var(NHHack.Perde); }
        /// <summary>Düşman zekâsı için: az önce kimi kovaladığını unuttu.</summary>
        public static bool Unuttu(NHHumanoid h) { if (Etkili.Count == 0) return false; NHSiberKisi k = Bul(h); return k != null && k.Var(NHHack.BalikHafiza); }
        /// <summary>Düşman zekâsı için: silahı tutuk, ateş edemez.</summary>
        public static bool SilahTutuk(NHHumanoid h) { if (Etkili.Count == 0) return false; NHSiberKisi k = Bul(h); return k != null && k.Var(NHHack.Tutukluk); }

        // ------------------------------------------------------------ KİMLİK (tarama kartı)
        private static readonly string[] Ad = { "Deniz", "Umut", "Derya", "Evren", "Yüksel", "İlkay", "Güneş", "Özgür", "Olcay", "Suat", "Nur", "Toprak", "Ufuk", "Bilge", "Yaşar", "Aydın" }, Soy = { "Kayıkçı", "Tuzcu", "Demirkol", "Yalı", "Bostancı", "Çınar", "Akarsu", "Sönmez", "Fenerci", "Kalender", "Usta", "Seyrek", "Yelken", "Ocak", "Taşkın" };
        private static readonly string[] Not = { "Apartman yöneticisi. Aidat listesi kafasında yüklü.", "Üç aydır aynı şarkıyı dinliyor, kimseye söylemiyor.", "Vapuru kaçırdı. Umursamadı.", "Evde iki kedi, bir robot süpürge. Üçü de küs.", "Çay bardağı koleksiyonu var; hepsi kahvehaneden.", "Falında yol çıktı, bilet bakıyor.", "Eski sevgilisinin numarası hâlâ \"Açma\" diye kayıtlı.", "Kredi notu kötü, sarması meşhur.", "Rüyasında deniz görüyor, uyanınca ıslak ayakkabı.", "Taksitle neşe almış, garantisi bitmiş.", "Komşusunun ağına bağlı. Komşusu biliyor.", "Pazarda pazarlık rekoru: yarım saat, bir demet maydanoz.", "Annesinden on dört cevapsız çağrı.", "Halı saha kaptanı. Dizleri aynı fikirde değil." };
        public string Kimlik => kimlik ?? (kimlik = Sec(Ad, 11) + " " + Sec(Soy, 23)); public string Hal => Sec(Not, 37);
        private string Sec(string[] a, int tuz) => a[NHRng.At(no, variant, tuz).Int(0, a.Length)];
    }
}
