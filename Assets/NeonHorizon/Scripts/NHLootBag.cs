using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Çanta: sınırlı göz, yığınlama, kuşanma, satış ve yazıya çevirme. Unity sahnesine ihtiyaç duymaz.</summary>
    public class NHLootBag
    {
        public const int MaxSlots = 60; public readonly List<NHLootItem> items = new List<NHLootItem>(); public int Capacity = 30; public NHZorluk zorluk = NHZorluk.Normal; public event System.Action Changed;
        public bool Full => items.Count >= Capacity;
        public void Touch() => Changed?.Invoke();

        /// <summary>Eşyanın kaç tanesi sığar.</summary>
        public int Room(NHLootItem i)
        {
            long r = (long)Mathf.Max(0, Capacity - items.Count) * i.def.stack; if (!i.Unique) foreach (NHLootItem x in items) if (x.Same(i)) r += i.def.stack - x.n; return (int)System.Math.Min(r, i.n);
        }
        /// <summary>Sığanı alır (önce yarım yığınlar), sığmayan adedi döndürür. Verilen nesneye dokunmaz.</summary>
        public int Add(NHLootItem i)
        {
            int left = i.n; if (left <= 0) return 0; if (!i.Unique) foreach (NHLootItem x in items) { if (left <= 0) break; if (!x.Same(i)) continue; int k = Mathf.Min(left, i.def.stack - x.n); x.n += k; left -= k; }
            while (left > 0 && !Full) { int k = Mathf.Min(left, i.def.stack); items.Add(i.Copy(k)); left -= k; } if (left != i.n) Touch(); return left;
        }
        /// <summary>n taneyi çantadan çıkarıp ayrı bir yığın olarak verir; yoksa null.</summary>
        public NHLootItem Take(int index, int n = int.MaxValue)
        {
            if (index < 0 || index >= items.Count || n <= 0) return null; NHLootItem i = items[index]; n = Mathf.Min(n, i.n); NHLootItem o = i.Copy(n); i.n -= n; if (i.n <= 0) { i.eq = false; items.RemoveAt(index); } Touch(); return o;
        }
        /// <summary>Silah ve giyimi kuşanır ya da çıkarır; aynı yere kuşanılmış olan kendiliğinden çıkar.</summary>
        public bool ToggleEquip(int index)
        {
            if (index < 0 || index >= items.Count || !items[index].Unique) return false; NHLootItem i = items[index]; bool on = !i.eq; if (on) foreach (NHLootItem x in items) if (x.eq && x.def.cat == i.def.cat && x.def.slot == i.def.slot) x.eq = false; i.eq = on; Touch(); return true;
        }
        public NHLootItem Equipped(NHLootCat c, int slot) { foreach (NHLootItem x in items) if (x.eq && x.def.cat == c && x.def.slot == slot) return x; return null; }
        public float Armor { get { float a = 0; foreach (NHLootItem x in items) if (x.eq) a += NHLoot.Armor(x); return a; } }
        public float Luck { get { float a = 0; foreach (NHLootItem x in items) if (x.eq) a += NHLoot.Luck(x); return Mathf.Clamp01(a); } }
        public void Sort() { items.Sort((a, b) => a.eq != b.eq ? (a.eq ? -1 : 1) : a.def.cat != b.def.cat ? a.def.cat.CompareTo(b.def.cat) : a.tier != b.tier ? b.tier.CompareTo(a.tier) : a.def.slot != b.def.slot ? a.def.slot.CompareTo(b.def.slot) : a.def.id != b.def.id ? string.CompareOrdinal(a.def.id, b.def.id) : b.n != a.n ? b.n.CompareTo(a.n) : a.seed.CompareTo(b.seed)); Touch(); }

        // ------------------------------------------------------------ KAYIT: 1|göz|zorluk|id,kademe,adet,tohum,kuşanık;...
        public string ToText()
        {
            StringBuilder s = new StringBuilder(64 + items.Count * 28); s.Append("1|").Append(Capacity).Append('|').Append((int)zorluk).Append('|'); for (int k = 0; k < items.Count; k++) { NHLootItem i = items[k]; if (k > 0) s.Append(';'); s.Append(i.def.id).Append(',').Append(i.tier).Append(',').Append(i.n).Append(',').Append(i.seed).Append(',').Append(i.eq ? 1 : 0); } return s.ToString();
        }
        /// <summary>Bozuk ya da tanınmayan satırları atlar, kalanı yükler. Başlık okunamazsa false döner ve çantaya dokunmaz.</summary>
        public bool FromText(string t)
        {
            if (string.IsNullOrEmpty(t)) return false; string[] h = t.Split('|'); if (h.Length != 4 || h[0] != "1" || !Int(h[1], out int cap) || !Int(h[2], out int z)) return false;
            items.Clear(); Capacity = Mathf.Clamp(cap, 1, MaxSlots); zorluk = (NHZorluk)Mathf.Clamp(z, 0, 3);
            foreach (string row in h[3].Split(';'))
            {
                string[] f = row.Split(','); if (f.Length != 5 || Full) continue; NHLootDef d = NHLoot.Find(f[0]); if (d == null || d.cat == NHLootCat.Nakit || !Int(f[1], out int tier) || !Int(f[2], out int n) || !Int(f[3], out int seed) || n < 1) continue;
                NHLootItem i = new NHLootItem { def = d, tier = Mathf.Clamp(tier, d.lo, d.hi), n = Mathf.Min(n, d.stack), seed = Mathf.Clamp(seed, 0, 1 << 24) }; i.eq = f[4] == "1" && i.Unique && Equipped(d.cat, d.slot) == null; items.Add(i);
            }
            Touch(); return true;
        }
        private static bool Int(string s, out int v) => int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out v);
    }
}
