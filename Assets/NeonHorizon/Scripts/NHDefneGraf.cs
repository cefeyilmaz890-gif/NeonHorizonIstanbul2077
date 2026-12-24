using System;
using System.Collections.Generic;
using System.Text;

namespace NeonHorizon
{
    /// <summary>Diyalog grafiğinin oyundan okuduğu ve oyuna yazdığı her şey. Unity'ye bağlı değildir; dışarıda da test edilir.</summary>
    public interface INHBaglam
    {
        int Al(string ad); string Semt { get; }
        /// <summary>islem: '+', '-', '=' sayısal; ':' metin argümanlı etki.</summary>
        void Etki(string ad, char islem, int v, string arg);
        bool Ode(int tl); int Rastgele(int n);
    }

    public sealed class NHSatir { public string kim, metin; }

    /// <summary>Koşul: virgül VE, dikey çizgi VEYA. Örnek: "gece,semt=MODA|semt=KALAMIS,defne>=40,!def_menemen".</summary>
    public sealed class NHKosul
    {
        public struct Atom { public string ad, metin; public int op, v; }   // op 0 !=0, 1 ==0, 2 >=, 3 <=, 4 >, 5 <, 6 =, 7 != , 8 semt=, 9 semt!=
        public readonly List<Atom[]> ve = new List<Atom[]>();
        public static NHKosul Oku(string s, Action<string> hata)
        {
            NHKosul k = new NHKosul();
            foreach (string g in s.Split(','))
            {
                string[] p = g.Split('|'); Atom[] a = new Atom[p.Length];
                for (int i = 0; i < p.Length; i++) a[i] = Bir(p[i].Trim(), hata);
                k.ve.Add(a);
            }
            return k;
        }
        private static Atom Bir(string s, Action<string> hata)
        {
            Atom a = new Atom(); string[] ops = { ">=", "<=", "!=", ">", "<", "=" }; int[] kod = { 2, 3, 7, 4, 5, 6 };
            for (int i = 0; i < ops.Length; i++)
            {
                int q = s.IndexOf(ops[i], StringComparison.Ordinal); if (q <= 0) continue;
                a.ad = s.Substring(0, q).Trim(); string v = s.Substring(q + ops[i].Length).Trim(); a.op = kod[i];
                if (a.ad == "semt") { a.metin = v; a.op = kod[i] == 7 ? 9 : 8; if (kod[i] != 6 && kod[i] != 7) hata("semt yalnız = ya da != ile sorulur: " + s); }
                else if (!int.TryParse(v, out a.v)) hata("koşulda sayı bekleniyor: " + s);
                return a;
            }
            a.op = s.StartsWith("!") ? 1 : 0; a.ad = a.op == 1 ? s.Substring(1).Trim() : s; if (a.ad.Length == 0) hata("boş koşul"); return a;
        }
        public bool Tut(INHBaglam b)
        {
            for (int i = 0; i < ve.Count; i++)
            {
                Atom[] g = ve[i]; bool ok = false;
                for (int j = 0; j < g.Length && !ok; j++)
                {
                    Atom a = g[j]; if (a.op >= 8) { ok = b.Semt == a.metin == (a.op == 8); continue; }
                    int v = b.Al(a.ad); switch (a.op) { case 0: ok = v != 0; break; case 1: ok = v == 0; break; case 2: ok = v >= a.v; break; case 3: ok = v <= a.v; break; case 4: ok = v > a.v; break; case 5: ok = v < a.v; break; case 6: ok = v == a.v; break; default: ok = v != a.v; break; }
                }
                if (!ok) return false;
            }
            return true;
        }
    }

    public struct NHEtki
    {
        public string ad, arg; public char islem; public int v;
        public static NHEtki[] Oku(string s, Action<string> hata)
        {
            List<NHEtki> l = new List<NHEtki>();
            foreach (string h in s.Split(','))
            {
                string t = h.Trim(); if (t.Length == 0) continue; int q = t.IndexOfAny(new[] { '+', '-', '=', ':' });
                if (q < 0) { l.Add(new NHEtki { ad = t, islem = '=', v = 1 }); continue; }
                NHEtki e = new NHEtki { ad = t.Substring(0, q).Trim(), islem = t[q] }; string a = t.Substring(q + 1).Trim();
                if (e.islem == ':') e.arg = a; else if (!int.TryParse(a, out e.v)) hata("etkide sayı bekleniyor: " + t); l.Add(e);
            }
            return l.ToArray();
        }
    }

    public sealed class NHSecenek
    {
        public string metin, etiket, hedef = NHGraf.Son; public NHKosul kosul; public NHEtki[] etki; public readonly List<NHSatir> cevap = new List<NHSatir>(); public bool bir; public int bedel;
        /// <summary>Bedel varsa fiyatı da yazan hâli.</summary>
        public string Etiket => etiket ?? metin;
    }

    public sealed class NHDugum
    {
        public string id, grup, kisi, git; public bool oncelik; public int satirNo; public NHKosul kosul; public NHEtki[] etki;
        public readonly List<NHSatir> satir = new List<NHSatir>(); public readonly List<NHSecenek> secenek = new List<NHSecenek>();
        /// <summary>Telefonda hangi sohbete düşeceği.</summary>
        public string Kisi { get { if (kisi != null) return kisi; foreach (NHSatir s in satir) if (s.kim != "" && s.kim != "Ceyhun") return s.kim; return ""; } }
    }

    /// <summary>
    /// Metinden okunan diyalog grafiği. Biçim:
    /// <code>
    /// # kimlik @grup! [koşul] {etki} kisi=Ad      düğüm (@grup: başlangıç, ! öncelikli ve tek seferlik)
    /// Kim: söz                                     konuşma satırı; "~ yazı" anlatım
    /// - seçenek [koşul] {etki} -> hedef            "*" ile başlarsa o sohbette bir kez seçilir; hedef yoksa sohbet biter
    ///   Kim: cevap                                 iki boşlukla girintili cevap satırları
    /// => hedef                                     seçeneksiz düğümün devamı
    /// </code>
    /// </summary>
    public sealed class NHGraf
    {
        public const string Son = "son";
        public readonly Dictionary<string, NHDugum> dugum = new Dictionary<string, NHDugum>(); public readonly List<NHDugum> sira = new List<NHDugum>(); public readonly Dictionary<string, List<NHDugum>> grup = new Dictionary<string, List<NHDugum>>(); public readonly List<string> hata = new List<string>();
        private readonly List<NHDugum> aday = new List<NHDugum>();

        public NHGraf Ekle(string ad, string metin)
        {
            NHDugum d = null; NHSecenek o = null; int no = 0;
            foreach (string ham in metin.Split('\n'))
            {
                no++; string s = ham.TrimEnd('\r', ' ', '\t'), t = s.TrimStart(); int n0 = no; void H(string m) => hata.Add(ad + ":" + n0 + " " + m); if (t.Length == 0 || t.StartsWith("//")) continue;
                if (s[0] == '#')
                {
                    d = new NHDugum { satirNo = no }; o = null; t = t.Substring(1); t = Kopar(t, '[', ']', out string k); t = Kopar(t, '{', '}', out string e); if (k != null) d.kosul = NHKosul.Oku(k, H); if (e != null) d.etki = NHEtki.Oku(e, H);
                    int kq = t.IndexOf("kisi=", StringComparison.Ordinal); if (kq >= 0) { d.kisi = t.Substring(kq + 5).Trim(); t = t.Substring(0, kq); }
                    foreach (string p in t.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) if (p[0] == '@') { d.oncelik = p.EndsWith("!"); d.grup = p.Substring(1).TrimEnd('!'); } else if (d.id == null) d.id = p; else H("başlıkta fazladan sözcük: " + p);
                    if (d.id == null || d.id == Son) { H("düğümün kimliği yok"); d.id = "?" + ad + no; } if (dugum.ContainsKey(d.id)) { H("aynı kimlik iki kez: " + d.id); continue; }
                    dugum[d.id] = d; sira.Add(d); if (d.grup != null) { if (!grup.TryGetValue(d.grup, out List<NHDugum> l)) grup[d.grup] = l = new List<NHDugum>(); l.Add(d); } continue;
                }
                if (d == null) { H("düğümden önce metin"); continue; }
                if (s[0] == '-' || s[0] == '*')
                {
                    o = new NHSecenek { bir = s[0] == '*' }; t = t.Substring(1); int g = t.LastIndexOf("->", StringComparison.Ordinal); if (g >= 0) { o.hedef = t.Substring(g + 2).Trim(); t = t.Substring(0, g); }
                    t = Kopar(t, '[', ']', out string k); t = Kopar(t, '{', '}', out string e); if (k != null) o.kosul = NHKosul.Oku(k, H); if (e != null) o.etki = NHEtki.Oku(e, H); o.metin = t.Trim(); if (o.metin.Length == 0) H("boş seçenek");
                    if (o.etki != null) foreach (NHEtki x in o.etki) if (x.ad == "para" && x.islem == '-') { o.bedel += x.v; o.etiket = o.metin + "  (" + TL(o.bedel) + ")"; }
                    d.secenek.Add(o); continue;
                }
                if (s.StartsWith("=>")) { d.git = s.Substring(2).Trim(); continue; }
                bool ic = s[0] == ' '; if (ic && o == null) { H("girintili satırın seçeneği yok"); continue; } NHSatir r = Oku(t, ic ? d : null); if (r == null) { H("konuşan belli değil: " + t); continue; } if (ic) o.cevap.Add(r); else { if (o != null) H("seçenekten sonra girintisiz söz"); d.satir.Add(r); }
            }
            return this;
        }
        private static NHSatir Oku(string t, NHDugum d)
        {
            if (t[0] == '~') return new NHSatir { kim = "", metin = t.Substring(1).Trim() }; int q = t.IndexOf(": ", StringComparison.Ordinal);
            if (q > 0 && q <= 30) { string k = t.Substring(0, q); bool ok = d == null || k == "Kerem" || k == "Lara" || k == "Defne" || k == "Ceyhun"; if (!ok) foreach (NHSatir s in d.satir) ok |= s.kim == k; if (ok) return new NHSatir { kim = k, metin = t.Substring(q + 2).Trim() }; }
            if (d == null) return null; for (int i = d.satir.Count - 1; i >= 0; i--) if (d.satir[i].kim != "" && d.satir[i].kim != "Ceyhun") return new NHSatir { kim = d.satir[i].kim, metin = t }; return new NHSatir { kim = "", metin = t };
        }
        private static string Kopar(string s, char a, char b, out string ic) { ic = null; int i = s.IndexOf(a); if (i < 0) return s; int j = s.IndexOf(b, i); if (j < 0) return s; ic = s.Substring(i + 1, j - i - 1); return s.Substring(0, i) + s.Substring(j + 1); }
        public static string TL(long v) { string s = Math.Abs(v).ToString(); for (int i = s.Length - 3; i > 0; i -= 3) s = s.Insert(i, "."); return (v < 0 ? "-" : "") + s + " TL"; }

        public NHDugum Bul(string id) => id != null && dugum.TryGetValue(id, out NHDugum d) ? d : null;
        /// <summary>Gruptan uygun bir başlangıç: önce hiç görülmemiş öncelikli, sonra görülmemişlerden rastgele, sonra en eski görülen.</summary>
        public NHDugum Giris(string g, INHBaglam b, NHDurum s, bool yalnizYeni = false, string kisi = null)
        {
            if (!grup.TryGetValue(g, out List<NHDugum> l)) return null; aday.Clear(); NHDugum eski = null; int es = int.MaxValue;
            foreach (NHDugum d in l) { if (kisi != null && d.Kisi != kisi || g == "sokak" && !NHKim.Uygun(d.Kisi, NHKim.Su)) continue; int gor = s.Gorulme(d.id); if (gor > 0 && (d.oncelik || yalnizYeni) || d.kosul != null && !d.kosul.Tut(b)) continue; if (gor == 0) { if (d.oncelik) return d; aday.Add(d); } else if (gor < es) { es = gor; eski = d; } }
            return aday.Count > 0 ? aday[b.Rastgele(aday.Count)] : eski;
        }

        // ------------------------------------------------------------ DENETÇİ
        /// <summary>Kodun sağladığı değişkenler; bunların dışındaki her ad bir bayraktır ve bir yerde yazılmış olmalıdır.</summary>
        public static readonly HashSet<string> Hazir = new HashSet<string> { "saat", "gece", "yagmur", "para", "itibar", "zengin", "kerem", "lara", "defne", "ask", "semt", "yaninda_kerem", "yaninda_lara", "telefonda", "araba", "silah" };
        private static readonly HashSet<string> Komut = new HashSet<string> { "sms", "haber", "olay", "hedef" };
        /// <summary>Kopuk hedef, çıkmaz, ulaşılamayan düğüm, sonu olmayan döngü, yazılmamış bayrak, bilinmeyen semt ve tekrar eden sözleri bulur. Boş liste = temiz.</summary>
        public List<string> Denetle(ICollection<string> semtler = null, ICollection<string> gerekliGrup = null, ICollection<string> disHedef = null)
        {
            List<string> r = new List<string>(hata); HashSet<string> yaz = new HashSet<string>(), ulas = new HashSet<string>(); Queue<string> q = new Queue<string>(); Dictionary<string, List<string>> geri = new Dictionary<string, List<string>>(); Dictionary<string, string> soz = new Dictionary<string, string>(); List<KeyValuePair<string, string>> oku = new List<KeyValuePair<string, string>>();
            void Ko(string id, NHKosul k) { if (k == null) return; foreach (NHKosul.Atom[] g in k.ve) foreach (NHKosul.Atom a in g) { if (a.op >= 8) { if (semtler != null && !semtler.Contains(a.metin)) r.Add("BİLİNMEYEN SEMT  " + id + ": " + a.metin); } else oku.Add(new KeyValuePair<string, string>(id, a.ad)); } }
            void Et(string id, NHEtki[] e) { if (e == null) return; foreach (NHEtki x in e) { if (x.islem == ':') { if (!Komut.Contains(x.ad)) r.Add("BİLİNMEYEN KOMUT  " + id + ": " + x.ad); else if (x.ad == "sms") { if (Bul(x.arg) == null) r.Add("KOPUK HEDEF  " + id + " -> sms:" + x.arg); else q.Enqueue(x.arg); } else if (disHedef != null && !disHedef.Contains(x.ad + ":" + x.arg)) r.Add("KOPUK HEDEF  " + id + " -> " + x.ad + ":" + x.arg); } else if (!Hazir.Contains(x.ad)) yaz.Add(x.ad); else if (x.ad != "para" && x.ad != "itibar" && x.ad != "kerem" && x.ad != "lara" && x.ad != "defne" && x.ad != "ask" && x.ad != "saat") r.Add("YAZILAMAZ DEĞİŞKEN  " + id + ": " + x.ad); } }
            void Hd(string id, string h) { if (h != Son && !dugum.ContainsKey(h)) r.Add("KOPUK HEDEF  " + id + " -> " + h); if (!geri.TryGetValue(h, out List<string> l)) geri[h] = l = new List<string>(); l.Add(id); }
            void Sz(string id, NHSatir s) { if (s.metin.Length == 0) r.Add("BOŞ SÖZ  " + id); if (s.metin.Length > 260) r.Add("ÇOK UZUN SÖZ (" + s.metin.Length + ")  " + id); if (s.kim != "Ceyhun" && soz.TryGetValue(s.metin, out string e)) r.Add("AYNI SÖZ  " + id + " ve " + e + ": " + s.metin); else soz[s.metin] = id; }
            foreach (NHDugum d in sira)
            {
                Ko(d.id, d.kosul); if (d.satir.Count == 0) r.Add("SÖZSÜZ DÜĞÜM  " + d.id); foreach (NHSatir s in d.satir) Sz(d.id, s); if (d.grup != null) q.Enqueue(d.id);
                if (d.secenek.Count == 0) { if (d.git == null) r.Add("ÇIKMAZ  " + d.id + ": seçenek de devam da yok"); else Hd(d.id, d.git); }
                else
                {
                    if (d.git != null) r.Add("GEREKSİZ DEVAM  " + d.id); bool acik = false;
                    foreach (NHSecenek o in d.secenek) { Ko(d.id, o.kosul); Hd(d.id, o.hedef); foreach (NHSatir s in o.cevap) Sz(d.id, s); if (o.kosul == null && !o.bir && o.bedel == 0) acik = true; if (o.hedef == d.id && o.cevap.Count == 0) r.Add("CEVAPSIZ KENDİNE DÖNÜŞ  " + d.id + ": " + o.metin); }
                    if (!acik) r.Add("ÇIKMAZ OLABİLİR  " + d.id + ": her seçenek koşullu, tek seferlik ya da ücretli");
                }
            }
            HashSet<string> etkiBakildi = new HashSet<string>();
            while (q.Count > 0) { string id = q.Dequeue(); if (id == Son || !ulas.Add(id)) continue; NHDugum d = Bul(id); if (d == null) continue; if (etkiBakildi.Add(id)) { Et(id, d.etki); foreach (NHSecenek o in d.secenek) Et(id, o.etki); } if (d.secenek.Count == 0) { if (d.git != null) q.Enqueue(d.git); } else foreach (NHSecenek o in d.secenek) q.Enqueue(o.hedef); }
            foreach (NHDugum d in sira) if (!ulas.Contains(d.id)) r.Add("ULAŞILAMIYOR  " + d.id);
            HashSet<string> biter = new HashSet<string>(); q.Enqueue(Son); while (q.Count > 0) { string h = q.Dequeue(); if (geri.TryGetValue(h, out List<string> l)) foreach (string id in l) if (biter.Add(id)) q.Enqueue(id); } foreach (NHDugum d in sira) if (!biter.Contains(d.id)) r.Add("SONU YOK  " + d.id);
            foreach (KeyValuePair<string, string> k in oku) if (!Hazir.Contains(k.Value) && !yaz.Contains(k.Value) && !k.Value.StartsWith("olay_")) r.Add("HİÇ YAZILMAYAN BAYRAK  " + k.Key + ": " + k.Value);
            if (gerekliGrup != null) foreach (string g in gerekliGrup) if (!grup.ContainsKey(g)) r.Add("BOŞ GRUP  " + g);
            return r;
        }
        public string Sayim()
        {
            int soz = 0, sec = 0, cev = 0; HashSet<string> fark = new HashSet<string>(), fs = new HashSet<string>();
            foreach (NHDugum d in sira) { foreach (NHSatir s in d.satir) { soz++; fark.Add(s.metin); } foreach (NHSecenek o in d.secenek) { sec++; fs.Add(o.metin); foreach (NHSatir s in o.cevap) { cev++; fark.Add(s.metin); } } }
            return sira.Count + " düğüm, " + soz + " söz + " + cev + " cevap (" + fark.Count + " farklı), " + sec + " seçenek (" + fs.Count + " farklı)";
        }
    }

    /// <summary>Kalıcı hafıza: bayraklar, Defne ile yakınlık, hangi sohbetin ne zaman görüldüğü.</summary>
    public sealed class NHDurum
    {
        private readonly Dictionary<string, int> v = new Dictionary<string, int>(), gor = new Dictionary<string, int>(); private int sayac; public bool Kirli;
        public int Al(string k) => v.TryGetValue(k, out int x) ? x : 0;
        public void Yaz(string k, int x) { if (Al(k) == x) return; v[k] = x; Kirli = true; }
        public int Gorulme(string id) => gor.TryGetValue(id, out int x) ? x : 0;
        public void Gor(string id) { gor[id] = ++sayac; Kirli = true; }
        public string Kaydet()
        {
            StringBuilder b = new StringBuilder(); foreach (KeyValuePair<string, int> k in v) if (k.Value != 0) b.Append(k.Key).Append('=').Append(k.Value).Append(';'); foreach (KeyValuePair<string, int> k in gor) b.Append('@').Append(k.Key).Append('=').Append(k.Value).Append(';'); return b.ToString();
        }
        public void Yukle(string s)
        {
            v.Clear(); gor.Clear(); sayac = 0; Kirli = false; if (string.IsNullOrEmpty(s)) return;
            foreach (string p in s.Split(';')) { int q = p.LastIndexOf('='); if (q < 1 || !int.TryParse(p.Substring(q + 1), out int x)) continue; if (p[0] == '@') { gor[p.Substring(1, q - 1)] = x; if (x > sayac) sayac = x; } else v[p.Substring(0, q)] = x; }
        }
    }

    /// <summary>Tek bir sohbetin yürüyüşü. Yüz yüze konuşma da telefon mesajı da bunu kullanır.</summary>
    public sealed class NHAkis
    {
        private readonly NHGraf g; private readonly INHBaglam b; private readonly NHDurum s; private NHDugum d; private NHSecenek o; private int i; private string uyari; private readonly HashSet<NHSecenek> secildi = new HashSet<NHSecenek>();
        /// <summary>Şu an seçilebilen cevaplar (yalnız SecimVar iken doludur).</summary>
        public readonly List<NHSecenek> Secenekler = new List<NHSecenek>();
        public bool Bitti => d == null; public string Kimlik => d?.id; public bool SecimVar { get; private set; }
        public NHAkis(NHGraf g, INHBaglam b, NHDurum s) { this.g = g; this.b = b; this.s = s; }
        private List<NHSatir> L => o != null ? o.cevap : d.satir;
        public string Kim => uyari != null ? "Ceyhun" : d == null ? "" : L[i].kim; public string Metin => uyari ?? (d == null ? "" : L[i].metin);
        /// <summary>Sıradaki "devam" sohbeti kapatacak mı?</summary>
        public bool SonSoz => d != null && !SecimVar && i == L.Count - 1 && (o != null ? o.hedef : d.git) == NHGraf.Son;
        public NHAkis Basla(NHDugum n) { secildi.Clear(); Git(n); return this; }
        private void Git(NHDugum n) { d = n; o = null; i = 0; uyari = null; if (d != null) { s.Gor(d.id); Uygula(d.etki); if (d != null && d.satir.Count == 0) { d = null; } } Bak(); }
        private void Bak()
        {
            Secenekler.Clear(); SecimVar = false; if (d == null || o != null || i < d.satir.Count - 1 || d.secenek.Count == 0) return;
            foreach (NHSecenek x in d.secenek) if (!(x.bir && secildi.Contains(x)) && (x.kosul == null || x.kosul.Tut(b))) Secenekler.Add(x); SecimVar = Secenekler.Count > 0;
        }
        public void Ilerle()
        {
            if (d == null || SecimVar) return; if (i < L.Count - 1) { i++; Bak(); return; } Git(g.Bul(o != null ? o.hedef : d.git));
        }
        /// <summary>false: para yetmedi, sohbet yerinde duruyor.</summary>
        public bool Sec(int k)
        {
            if (!SecimVar || k < 0 || k >= Secenekler.Count) return false; NHSecenek x = Secenekler[k]; if (x.bedel > 0 && !b.Ode(x.bedel)) { uyari = "Cebim bunu kaldırmaz şimdi."; return false; }
            uyari = null; secildi.Add(x); Uygula(x.etki); if (x.cevap.Count == 0) { Git(g.Bul(x.hedef)); return true; } o = x; i = 0; Bak(); return true;
        }
        private void Uygula(NHEtki[] e) { if (e != null) foreach (NHEtki x in e) if (x.ad != "para" || x.islem != '-') b.Etki(x.ad, x.islem, x.v, x.arg); }
        /// <summary>Kaldığı yeri "düğüm|seçenek|satır" olarak verir; Surdur etkileri tekrar uygulamaz.</summary>
        public string Kaydet() => d == null ? "" : d.id + "|" + (o == null ? -1 : d.secenek.IndexOf(o)) + "|" + i;
        public bool Surdur(string k) { d = null; string[] p = (k ?? "").Split('|'); NHDugum n = p.Length == 3 ? g.Bul(p[0]) : null; if (n == null || !int.TryParse(p[1], out int a) || !int.TryParse(p[2], out int c)) return false; NHSecenek y = a >= 0 && a < n.secenek.Count ? n.secenek[a] : null; if (a >= 0 && y == null || c < 0 || c >= (y != null ? y.cevap.Count : n.satir.Count)) return false; d = n; o = y; i = c; uyari = null; Bak(); return true; }
    }
}
