using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Sokaktaki gerçek dükkânlar: haritadaki yerlerinden girilir, oda türüne göre kurulur (market, tekel, manav, fırın, lokanta, giyim...). Türler dukkan.txt'de, her yer için bir harf (betik/dukkan.py).</summary>
    public partial class NHOda
    {
        private static string dukkanTur; private static Kapi dukkanYakin; private static Font etiketFont;
        private static readonly (float w, float d, float h) Magaza = (10.4f, 10.4f, 3.9f);

        public static char DukkanTuru(int i)
        {
            if (dukkanTur == null) { TextAsset t = Resources.Load<TextAsset>("NeonHorizon/dukkan"); dukkanTur = t == null ? "" : t.text.Trim(); if (dukkanTur.Length != NHWorld.Pois.Length) { Debug.LogWarning("NEON HORIZON: dükkân türleri haritayla uyuşmuyor " + dukkanTur.Length + "/" + NHWorld.Pois.Length); dukkanTur = ""; } else { char[] h = dukkanTur.ToCharArray(); for (int q = 0; q < h.Length; q++) if (h[q] != '.' && NHKilise.Onu(NHWorld.Pois[q].s)) h[q] = '.'; dukkanTur = new string(h); } }
            return i < dukkanTur.Length && NHWorld.Pois[i].w > 0 && !string.IsNullOrEmpty(NHWorld.Pois[i].name) ? dukkanTur[i] == 'U' ? '.' : dukkanTur[i] : '.';
        }
        public static Kapi DukkanKapisi(int i) { NHWorld.Poi o = NHWorld.Pois[i]; return new Kapi { tur = Tur.Dukkan, ad = o.name, p = o.s, yaw = o.yaw + 180, esya = DukkanTuru(i), no = i }; }
        /// <summary>Kapı önündeyken ipucu. Önemli etkileşimlerden sonra sorulur ki onların tuşunu kapmasın.</summary>
        public static bool DukkanYakin(Vector3 p, out string s)
        {
            s = ""; dukkanYakin = null; if (me == null || Icerde || p.y > 400) return false; Vector2 w = new Vector2(p.x, p.z); int ci = NHWorld.ChunkOf(p.x), cj = NHWorld.ChunkOf(p.z), en = -1; float eu = 2.3f * 2.3f;
            for (int j = Mathf.Max(0, cj - 1); j <= Mathf.Min(39, cj + 1); j++) for (int i = Mathf.Max(0, ci - 1); i <= Mathf.Min(39, ci + 1); i++) { List<int> l = NHWorld.ChunkPois[j * 40 + i]; if (l != null) foreach (int k in l) { float u = (NHWorld.Pois[k].s - w).sqrMagnitude; if (u < eu && DukkanTuru(k) != '.') { eu = u; en = k; } } }
            if (en < 0) return false; dukkanYakin = DukkanKapisi(en); s = "[E] " + dukkanYakin.ad + ": içeri gir"; return true;
        }
        public static void DukkanGir() { if (me != null && dukkanYakin != null) me.Gir(dukkanYakin); }
        /// <summary>Test için: verilen türden, addaki parçayı içeren ilk dükkâna girer.</summary>
        public static string DukkanGit(char tur, string parca) { for (int i = 0; i < NHWorld.Pois.Length; i++) if (DukkanTuru(i) == tur && (parca == "" || NHWorld.Pois[i].name.Contains(parca))) { me.Gir(DukkanKapisi(i)); return NHWorld.Pois[i].name; } return null; }

        // ------------------------------------------------------------ ORTAK PARÇALAR
        private NHRng dr;
        /// <summary>Duvara ya da rafa gerçek yazı; -Z'den bakana okunur, yaw ile döner.</summary>
        private void Etiket(string t, float x, float y, float z, float boy, float yaw, Color renk, float enCok = 0)
        {
            if (etiketFont == null) etiketFont = Font.CreateDynamicFontFromOSFont(new[] { "Bahnschrift", "Segoe UI Semibold", "Arial" }, 64); etiketFont.RequestCharactersInTexture(t, 64, FontStyle.Bold);
            TextMesh m = new GameObject("Etiket").AddComponent<TextMesh>(); m.transform.SetParent(oda.transform, false); m.transform.localPosition = V(x, y, z); m.transform.localRotation = Quaternion.Euler(0, yaw, 0); m.font = etiketFont; m.fontSize = 64; m.fontStyle = FontStyle.Bold; m.anchor = TextAnchor.MiddleCenter; m.alignment = TextAlignment.Center; m.color = renk; m.characterSize = boy * 10 / 64; m.text = t;
            MeshRenderer r = m.GetComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; Shader s = Resources.Load<Shader>("NeonHorizon/Shaders/NHYazi"); if (s != null) { Material mt = new Material(s) { mainTexture = etiketFont.material.mainTexture }; r.sharedMaterial = mt; etiketMat.Add(mt); }
            if (enCok > 0) { float en = 0; foreach (char ch in t) if (etiketFont.GetCharacterInfo(ch, out CharacterInfo q, 64, FontStyle.Bold)) en += q.advance; en *= m.characterSize * .1f; if (en > enCok) m.characterSize *= enCok / en; }
        }
        /// <summary>Dükkân adı: neon çerçeveli siyah levha. z duvarın önüdür.</summary>
        private void Levha(string t, float x, float y, float z, float boy, Color renk, float en) { en = Mathf.Min(en, Mathf.Max(1.6f, t.Length * boy * .62f + .5f)); B(NHMat.Paint, x, y, z + .02f, en, boy * 1.7f, .06f, NHCol.Black); foreach (int s in new[] { -1, 1 }) B(NHMat.Neon, x, y + s * boy * .85f, z - .005f, en, .02f, .02f, NHCol.Amber); Etiket(t, x, y, z - .02f, boy, 0, renk, en - .3f); }
        private readonly List<Material> etiketMat = new List<Material>();
        private void EtiketSil() { foreach (Material m in etiketMat) if (m != null) Destroy(m); etiketMat.Clear(); }
        /// <summary>Harf dokusu büyüyünce yeni doku eski yazılara da verilir.</summary>
        private void EtiketTazele() { foreach (Material m in etiketMat) m.mainTexture = etiketFont.material.mainTexture; }

        private void Yerel(float x, float y, float z, float yaw, System.Action cizim) { Matrix4x4 k = b.M; b.Set(k * Matrix4x4.TRS(V(x, y, z), Quaternion.Euler(0, yaw, 0), Vector3.one)); cizim(); b.Set(k); }
        /// <summary>Ahşap duvar rafı: arka, yanlar, ışıklı katlar. dol(kat, üst yüzey).</summary>
        private void Raflik(float x, float z, float yaw, float l, int kat, float derin, System.Action<int, float> dol) => Yerel(x, 0, z, yaw, () =>
        {
            c.Box(b.M, V(0, 1.1f, 0), V(l, 2.2f, derin)); K(NHMat.IcMese, 0, 1.15f, derin * .5f - .02f, l, 2.3f, .04f, 1.2f); foreach (int s in new[] { -1, 1 }) K(NHMat.IcGul, s * l * .5f, 1.15f, 0, .05f, 2.3f, derin, 1);
            for (int q = 0; q < kat; q++) { float y = .16f + q * 2.05f / kat; K(NHMat.IcMese, 0, y, 0, l, .035f, derin - .02f, 1); B(NHMat.Lamp, 0, y + 2.05f / kat - .03f, -derin * .5f + .05f, l - .12f, .012f, .02f, NHCol.WarmWhite); dol(q, y + .018f); }
        });
        private static readonly Vector2[] SiseBicim = { new Vector2(.034f, 0), new Vector2(.037f, .02f), new Vector2(.037f, .17f), new Vector2(.03f, .205f), new Vector2(.013f, .235f), new Vector2(.013f, .285f), new Vector2(.015f, .29f), new Vector2(.001f, .3f) };
        private void Sise(float x, float y, float z, NHCol cam, NHCol etiket, float s) { Vector2[] p = new Vector2[SiseBicim.Length]; for (int i = 0; i < p.Length; i++) p[i] = SiseBicim[i] * s; b.Lathe(NHMat.Paint, V(x, y, z), p, 9, cam); b.Cylinder(NHMat.PaintMatte, V(x, y + .06f * s, z), .0385f * s, .0385f * s, .085f * s, 9, etiket); }
        private void Tezgah2(float x, float z, float l, NHMat m, NHCol serit, bool kasa = true) { K(m, x, .52f, z, l, 1.04f, .7f, 1.4f, true); K(NHMat.IcMermerSiyah, x, 1.07f, z, l + .14f, .06f, .84f, 1.6f); B(NHMat.Neon, x, .1f, z - .36f, l, .035f, .02f, serit); if (kasa) Mob("cashregister_01", x + l * .5f - .55f, 1.1f, z, 180, .9f, false); }
        private void Kasa3(float x, float y, float z, float w, float d, NHCol renk, float ry, float r, int tane)   // eğik ahşap kasa, içinde meyve yığını
        {
            Yerel(x, y, z, 0, () => { Matrix4x4 k = b.M; b.Set(k * Matrix4x4.Rotate(Quaternion.Euler(-14, 0, 0))); K(NHMat.IcMese, 0, .02f, 0, w, .03f, d, 1); foreach (int s in new[] { -1, 1 }) { K(NHMat.IcMese, s * w * .5f, .09f, 0, .025f, .16f, d, 1); K(NHMat.IcMese, 0, .09f, s * d * .5f, w, .16f, .025f, 1); }
                int nx = Mathf.Max(2, Mathf.FloorToInt(w / (r * 2))), nz = Mathf.Max(2, Mathf.FloorToInt(d / (r * 2))); for (int kat = 0; kat < tane; kat++) for (int i = 0; i < nx - kat; i++) for (int j = 0; j < nz - kat; j++) b.Ellipsoid(NHMat.PaintMatte, V((i - (nx - 1 - kat) * .5f) * r * 2 + dr.Range(-.006f, .006f), .06f + ry + kat * r * 1.5f, (j - (nz - 1 - kat) * .5f) * r * 2 + dr.Range(-.006f, .006f)), new Vector3(r, ry, r) * dr.Range(.93f, 1.05f), 8, 6, renk); b.Set(k); });
        }
        private void Aydinlat(float w, float d, float h, Color renk, float g) { int nx = Mathf.Max(1, Mathf.RoundToInt(w / 5)), nz = Mathf.Max(1, Mathf.RoundToInt(d / 5)); for (int i = 0; i < nx; i++) { float x = (i - (nx - 1) * .5f) * w / nx; B(NHMat.Paint, x, h - .05f, 0, .2f, .08f, d - 1.2f, NHCol.Black); B(NHMat.Lamp, x, h - .1f, 0, .12f, .03f, d - 1.3f, NHCol.WarmWhite); for (int j = 0; j < nz; j++) Isik(x, h - .75f, (j - (nz - 1) * .5f) * d / nz, renk, Mathf.Max(7, d * .75f), g * .5f); } }
        private void Musteri(float x, float z, float yaw, int poz = 0) => Kim(dr.Int(1, 17), x, 0, z, yaw, poz);
        /// <summary>Fiyat levhası: siyah pano, satır satır ürün ve fiyat.</summary>
        private void Tarife(float x, float y, float z, float w, string baslik, (string n, long p, string s)[] l) { float h = .34f + l.Length * .19f; B(NHMat.Paint, x, y, z, w, h, .05f, NHCol.Black); B(NHMat.Neon, x, y + h * .5f - .3f, z - .03f, w - .2f, .015f, .01f, NHCol.Amber); Etiket(baslik, x, y + h * .5f - .16f, z - .035f, .15f, 0, new Color(1, .78f, .3f), w - .2f); for (int i = 0; i < l.Length; i++) Etiket(l[i].n + "   " + l[i].p + " TL", x, y + h * .5f - .43f - i * .19f, z - .035f, .1f, 0, Color.white, w - .2f); }

        // ------------------------------------------------------------ DÜKKÂN
        private void Dukkan(Kapi k)
        {
            dr = new NHRng(k.no * 7919 + 13); NHCol[] rk = { NHCol.Cyan, NHCol.Magenta, NHCol.Amber, NHCol.Lime, NHCol.Violet, NHCol.Orange }; NHCol n = rk[dr.Int(0, rk.Length)]; string ad = k.ad;
            switch (k.esya)
            {
                case 'M': MarketIc(ad, n); break; case 'B': MarketIc(ad, n); PetrolEk(ad); break; case 'T': TekelIc(ad, n); break; case 'N': ManavIc(ad, n); break; case 'D': BalikciIc(ad); break; case 'O': OltaIc(ad); break; case 'R': FirinIc(ad); break; case 'Y': LokantaIc(ad, n); break;
                case 'G': MagazaIc(ad, "giyim", NHMat.IcParke, n, G("Neon şeritli ceket", 2400, "Ceket dolabına gitti."), G("Kot pantolon", 1150, "Paçası tam boyunda."), G("Kapüşonlu", 950, "Yumuşacık."), G("Siber gözlük", 1250, "Dünya daha pembe.")); break;
                case 'A': MagazaIc(ad, "ayakkabi", NHMat.IcHaliBej, n, G("Spor ayakkabı", 1900, "Tabanı ışıklı!"), G("Bot", 2300, "Yağmur vız gelir."), G("Terlik", 260, "Ev rahatlığı.")); break;
                case 'K': MagazaIc(ad, "kitap", NHMat.IcMese, n, G("Roman", 240, "Kapağını kokladın. Yeni kitap kokusu."), G("Şiir kitabı", 160, "Vapurda okunur."), G("Defter ve kalem", 95, "Aklına geleni yaz.")); break;
                case 'E': MagazaIc(ad, "tekno", NHMat.IcMermerGri, n, G("Kulaklık", 1600, "Şehrin sesi kısıldı."), G("Telefon kılıfı", 180, "Köşeleri sağlam."), G("Hızlı şarj aleti", 420, "On dakikada dolu."), G("El feneri", 260, "Karanlık sokaklar için.")); break;
                case 'C': MagazaIc(ad, "eczane", NHMat.IcMermerGri, NHCol.SignalGreen, G("Ağrı kesici", 65, "Biraz hafifledi.", 15), G("Yara bandı ve pansuman", 120, "Eczacı sardı, geçmiş olsun.", 35), G("Vitamin", 210, "Bağışıklık yerinde.", 10), G("İlk yardım seti", 480, "Tertemiz oldun. Geçmiş olsun.", 100)); break;
                case 'P': MagazaIc(ad, "oyuncak", NHMat.IcHaliBej, n, G("Peluş ayı", 450, "Yumuşacık."), G("Yapboz", 190, "Bir parçası hep eksik çıkar."), G("Uçurtma", 140, "Rüzgâr beklersin artık.")); break;
                default: MagazaIc(ad, "kafe", NHMat.IcParke, n, G("Türk kahvesi", 85, "Köpüğü tam kıvamında.", 6), G("Filtre kahve", 95, "Kafein yüklendi.", 6), G("Çay", 30, "Tavşan kanı.", 5), G("Limonlu kek", 120, "Yanına çay da gider.", 10), G("Limonata", 90, "Naneli, buz gibi.", 6)); break;
            }
            EtiketTazele();
        }
        private static (string n, long p, string s, int can) G(string n, long p, string s, int can = 0) => (n, p, s, can);
        private void Sat(string ad, float x, float z, float r, string yazi, (string n, long p, string s, int can)[] l) => Do(x, 1, z, r, yazi, () =>
        {
            var o = new List<(string, string, long, System.Action)>(); foreach (var u in l) { var q = u; o.Add((q.n, q.can > 0 ? "+" + q.can + " can" : "", q.p, () => { if (q.can > 0) NHLootFight.Heal(q.can, 0, true); NHHud.Toast(q.s); if (pl.Rig != null && Icilir(q.n)) pl.Rig.Oyna("Icme", 3.4f, .25f, 2.6f); })); } pl.shop.Sec(ad, o);
        });
        private static bool Icilir(string s) { s = s.ToLowerInvariant(); foreach (string i in new[] { "kahve", "çay", "ayran", "limonata", "gazoz", "maden suyu", "enerji", "bira", "meyve suyu" }) if (s.Contains(i)) return true; return false; }
        private static (string n, long p, string s)[] Kisa((string n, long p, string s, int can)[] l) { var o = new (string, long, string)[l.Length]; for (int i = 0; i < l.Length; i++) o[i] = (l[i].n, l[i].p, l[i].s); return o; }

        /// <summary>AVM'deki hazır mağaza düzenlerini sokaktaki dükkâna kurar.</summary>
        private void MagazaIc(string ad, string tur, NHMat zemin, NHCol n, params (string n, long p, string s, int can)[] mal)
        {
            float w = Magaza.w, d = Magaza.d, h = Magaza.h; bool ahsap = tur == "kitap" || tur == "kafe"; Kutu(w, d, h, zemin, 2.2f, tur == "kitap" ? NHMat.IcLambri : NHMat.IcSiva, 2.4f, NHMat.IcTavan, 1.2f); GirisKapisi(-d * .5f, 1.7f, 2.4f, NHMat.IcGul); Aydinlat(w, d, h, tur == "eczane" ? Beyaz : ahsap ? Sicak : Beyaz, 2.6f);
            NHVenueBuild v = NHVenueBuild.Esyali(tur, w, d, n, dr.Int(1, 99999)); GameObject g = v.inn.ToObject("Esya", oda.transform, false); g.transform.localPosition = V(0, -.08f, 0); v.col.AddTo(g); foreach (NHMob o in v.mobs) { NHMob m = o; m.p += kok + V(0, -.08f, 0); mobs.Add(m); } foreach (NHVenueBuild.Actor a in v.actors) Kim(a.variant, a.p.x, Mathf.Max(0, a.p.y - .08f), a.p.z, a.yaw, a.pose);
            Levha(ad, 0, 3.55f, d * .5f - .2f, .3f, new Color(1, .85f, .5f), w - 2); foreach (int s in new[] { -1, 1 }) B(NHMat.Neon, s * (w * .5f - .06f), h - .3f, 0, .03f, .03f, d - .6f, n); K(tur == "tekno" ? NHMat.IcMermerSiyah : tur == "giyim" ? NHMat.IcGul : tur == "ayakkabi" ? NHMat.IcJakar : NHMat.IcMese, 0, h * .5f, d * .5f - .02f, w, h, .04f, 1.6f); foreach (int s in new[] { -1, 1 }) Mob(s > 0 ? "calathea_orbifolia_01" : "pachira_aquatica_01", s * 1.5f, 0, -d * .5f + .5f, 0, 1, false); Sat(ad, 0, d * .5f - 3, 2.3f, tur == "kafe" ? "[E] Sipariş ver" : "[E] Alışveriş yap", mal);
        }

        private void MarketIc(string ad, NHCol n)
        {
            NHCol m = ad.Contains("Migrom") ? NHCol.Orange : ad.Contains("İBM") ? NHCol.Red : ad.Contains("B202") ? NHCol.Cyan : ad.Contains("Çat") ? NHCol.Yellow : ad.Contains("Karfur") ? NHCol.Blue : n; bool zincir = ad.Contains("Migrom") || ad.Contains("İBM") || ad.Contains("B202") || ad.Contains("Çat Market") || ad.Contains("Karfur") || ad.Contains("Makro") || ad.Contains("Mopa") || ad.Contains("Hakman") || ad.Contains("Metra") || ad.Contains("Fileli"); float w = zincir ? 16 : 9, d = zincir ? 15 : 9, h = zincir ? 4 : 3.2f, a = w * .5f, e = d * .5f;
            Kutu(w, d, h, zincir ? NHMat.IcMermerGri : NHMat.IcDama, 2, NHMat.IcSiva, 2.4f, NHMat.IcTavan, 1.2f); GirisKapisi(-e, zincir ? 2.2f : 1.5f, 2.4f, NHMat.IcMermerSiyah); Aydinlat(w, d, h, Beyaz, zincir ? 2.8f : 2.4f); foreach (int s in new[] { -1, 1 }) { B(NHMat.PaintMatte, s * (a - .02f), h - .45f, 0, .03f, .5f, d, m); B(NHMat.Neon, s * (a - .04f), h - .73f, 0, .02f, .03f, d, m); } B(NHMat.PaintMatte, 0, h - .45f, e - .02f, w, .5f, .03f, m); Levha(ad, 0, h - .45f, e - .05f, .34f, Color.white, w - 1.5f);
            if (zincir)
            {
                for (int i = 0; i < 3; i++) { float x = -4.1f + i * 3; for (int k = 0; k < 3; k++) Mob("market_raf", x, 0, -1.6f + k * 2.6f, 90); Etiket(new[] { "KAHVALTILIK", "BAKLİYAT - MAKARNA", "TEMİZLİK" }[i], x, 2.62f, -2.98f, .15f, 0, new Color(1, .85f, .4f), 2.4f); B(NHMat.Paint, x, 2.62f, -2.94f, 2.5f, .26f, .04f, NHCol.Black); }
                for (int k = 0; k < 4; k++) Mob("buzdolabi_sira", -5.8f + k * 3.85f, 0, e - .6f, 180); for (int k = 0; k < 2; k++) Mob("manav_tezgah", -a + .75f, 0, -3.4f + k * 2.8f, 90); Mob("otomat_k", a - .5f, 0, 2.6f, -90); Mob("otomat_m", a - .5f, 0, 3.8f, -90); for (int k = 0; k < 2; k++) { float x = 3.1f + k * 3.1f; Mob("kasa_tezgah", x, 0, -4.7f, 180, .85f); Kim(k == 0 ? 5 : 9, x + .2f, 0, -3.6f, 180, 4); } Musteri(-2.6f, .4f, 90); Musteri(.5f, 2.6f, -90); Musteri(-6.2f, -2, -90); Musteri(3.2f, -6.1f, 0); for (int k = 0; k < 4; k++) Mob("wicker_basket_02", 1.7f, k * .07f, -6.6f, 0, 1.2f, false);
                foreach (Vector2 q in new[] { new Vector2(3.1f, -5.9f), new Vector2(6.2f, -5.9f) }) Sat(ad, q.x, q.y, 1.9f, "[E] Kasa: alışveriş yap", MarketMal(true));
            }
            else
            {
                foreach (float q in new[] { -.9f, 1.65f }) Mob("market_raf", -.7f, 0, q, 90); Mob("buzdolabi_sira", -2.4f, 0, e - .6f, 180, .95f); Mob("buzdolabi_sira", 1.3f, 0, e - .6f, 180, .95f); Mob("steel_frame_shelves_03", -a + .4f, 0, -2.6f, 90); Mob("steel_frame_shelves_03", -a + .4f, 0, 0, 90); Mob("manav_tezgah", -a + .8f, 0, 2.3f, 90, .85f); Raflik(a - .22f, .9f, 90, 5, 5, .36f, (q, y) => { for (float u = -2.4f; u < 2.4f; u += dr.Range(.13f, .2f)) { float bo = dr.Range(.14f, .27f); if (dr.Chance(.45f)) b.Cylinder(NHMat.Paint, V(u, y, -.03f), .05f, .05f, bo * .7f, 10, Mal()); else b.Box(NHMat.PaintMatte, V(u, y + bo * .5f, -.03f), V(.11f, bo, .16f), Mal(), true); } });
                Tezgah2(2.6f, -2.1f, 2.6f, NHMat.IcMese, m); Kim(dr.Chance(.5f) ? 7 : 30, 2.6f, 0, -1.3f, 180, 4); Mob("wall_clock", -a + .05f, 2.2f, 1.6f, 90, 1, false); Mob("wicker_basket_02", 1.7f, 1.1f, -2.1f, 0, 1, false); for (int i = 0; i < 9; i++) Mob("croissant", 1.62f + i % 3 * .08f, 1.14f + i / 3 * .03f, -2.16f + i / 3 * .05f, i * 40, .8f, false); Musteri(-2.2f, .4f, 90); Musteri(.9f, 2.4f, 0); Sat(ad, 2.6f, -3.1f, 2, "[E] Alışveriş yap", MarketMal(false));
            }
        }
        /// <summary>İstasyon marketi: kasa arkasında sigara dolabı, kapı yanında kahve otomatı.</summary>
        private void PetrolEk(string ad)
        {
            for (int i = 0; i < 4; i++) { B(NHMat.PaintMatte, 2.6f, 1.55f + i * .27f, -.72f, 2.2f, .02f, .2f, NHCol.DarkGrey); for (int k = 0; k < 15; k++) { B(NHMat.Paint, 1.6f + k * .143f, 1.65f + i * .27f, -.74f, .11f, .17f, .1f, new[] { NHCol.Red, NHCol.White, NHCol.Navy, NHCol.Amber, NHCol.Black, NHCol.Teal }[(k * 5 + i * 2) % 6]); B(NHMat.PaintMatte, 1.6f + k * .143f, 1.61f + i * .27f, -.793f, .11f, .07f, .004f, NHCol.Black); } } B(NHMat.PaintMatte, 2.6f, 2.05f, -.6f, 2.3f, 1.2f, .05f, NHCol.Black); B(NHMat.Neon, 2.6f, 2.67f, -.74f, 2.3f, .03f, .03f, NHCol.Amber);
            Mob("espresso", -1.6f, .92f, -3.9f, 180, 1, false); K(NHMat.IcMese, -1.6f, .45f, -3.95f, 1.5f, .9f, .6f, 1.2f, true); K(NHMat.IcMermerSiyah, -1.6f, .91f, -3.95f, 1.56f, .03f, .66f, 1.5f); for (int i = 0; i < 3; i++) b.Lathe(NHMat.Paint, V(-1.1f, .93f + i * .03f, -3.8f), new[] { new Vector2(.03f, 0), new Vector2(.042f, .11f), new Vector2(.045f, .115f) }, 16, NHCol.Cream);
            Sat(ad, -1.6f, -2.9f, 1.3f, "[E] Kahve köşesi", new[] { G("Yol kahvesi", 75, "Sıcak, sert, işini görür.", 8), G("Sütlü kahve", 90, "Köpüğü bardaktan taştı.", 8), G("Poğaça", 35, "Dünden kalma ama iyi.", 8) });
            Sat(ad, 4, -3, 1.2f, "[E] Sigara ve çakmak iste", new[] { G("Neon Duman (paket)", 140, "Kasiyer: Bırakırsan iyi edersin, ben bırakamadım."), G("Mavi Haliç (paket)", 125, "Paketin üstündeki resme bakmadın."), G("Çakmak", 25, "İlk çakışta yandı. Şanslısın."), G("Nane şekeri", 20, "Ferahladın.", 3) });
        }
        private NHCol Mal() { NHCol[] r = { NHCol.Red, NHCol.Amber, NHCol.Green, NHCol.Blue, NHCol.Cream, NHCol.Orange, NHCol.White, NHCol.Teal, NHCol.Navy, NHCol.Brick }; return r[dr.Int(0, r.Length)]; }
        private static (string, long, string, int)[] MarketMal(bool b) => b ? new[] { G("Hazır sandviç", 95, "Kasada yedin bile.", 15), G("Meyve suyu", 40, "Vişneli.", 6), G("Maden suyu", 20, "Ferahladın.", 4), G("Çikolata", 35, "Yarısı cebinde kaldı.", 5), G("Hafta sonu alışverişi", 850, "Poşetler eve gönderildi."), G("Kedi maması", 120, "Mahallenin kedileri sana borçlu.") } : new[] { G("Simit ve peynir", 45, "Peynir taze, simit çıtır.", 12), G("Ayran", 25, "Köpüklü.", 5), G("Gazoz", 30, "Cam şişede, buz gibi.", 5), G("Çekirdek", 40, "Akşama hazırsın."), G("Ekmek", 15, "Köşesini yolda yedin.", 5) };

        private void TekelIc(string ad, NHCol n)
        {
            const float w = 8, d = 8, h = 3.2f; Kutu(w, d, h, NHMat.IcDama, 1.6f, NHMat.IcLambri, 1.6f, NHMat.IcTavan, 1.2f); GirisKapisi(-4, 1.5f, 2.4f, NHMat.IcGul); Aydinlat(w, d, h, Sicak, 2.6f); NHCol[] cam = { NHCol.Leaf1, NHCol.Rust, NHCol.LightGrey, NHCol.WoodDark, NHCol.Leaf3, NHCol.Amber }, et = { NHCol.Cream, NHCol.White, NHCol.Red, NHCol.Navy, NHCol.Black, NHCol.Yellow };
            foreach (float x in new[] { -2, 2 }) Raflik(x, 3.78f, 0, 3.8f, 5, .4f, (q, y) => { int g = 0; NHCol k1 = cam[0], k2 = et[0]; float s = 1; for (float u = -1.8f; u < 1.8f; u += .095f, g++) { if (g % 4 == 0) { k1 = cam[dr.Int(0, 6)]; k2 = et[dr.Int(0, 6)]; s = dr.Range(.86f, 1.12f); } Sise(u, y, -.08f, k1, k2, s); if (q < 4) Sise(u + .04f, y, .05f, k1, k2, s); } });
            foreach (float z in new[] { -1.4f, 1.6f }) Mob("buzdolabi_sira", -3.45f, 0, z, 90, .8f); Raflik(3.8f, .2f, 90, 4.6f, 5, .34f, (q, y) => { for (float u = -2.2f; u < 2.2f; u += .24f) { NHCol k1 = Mal(); for (int i = 0; i < 2; i++) b.Ellipsoid(NHMat.Paint, V(u + dr.Range(-.01f, .01f), y + .13f, -.09f + i * .1f), V(.095f, .13f, .045f), 10, 6, k1); } });
            Tezgah2(.6f, 2, 4, NHMat.IcGul, n); Kim(dr.Chance(.5f) ? 7 : 36, .4f, 0, 2.85f, 180, 4); B(NHMat.Paint, -.9f, 1.42f, 2.05f, .9f, .62f, .2f, NHCol.Black); for (int i = 0; i < 27; i++) b.Box(NHMat.PaintMatte, V(-1.26f + i % 9 * .09f, 1.24f + i / 9 * .18f, 1.94f), V(.058f, .088f, .03f), et[(i / 3 + i % 9 / 3) % 6], true); Etiket("18 YAŞINDAN KÜÇÜKLERE SATIŞ YAPILMAZ", 0, 2.62f, 3.56f, .14f, 0, new Color(1, .3f, .25f), 6); B(NHMat.Paint, 0, 2.62f, 3.6f, 5, .24f, .04f, NHCol.Black); Levha(ad, 0, 2.95f, 3.9f, .2f, new Color(1, .8f, .4f), 6); Musteri(-1.9f, -.4f, -90); Mob("wall_clock", 3.95f, 2.5f, -2.8f, 270, 1, false);
            Sat(ad, .6f, 1, 2.1f, "[E] Alışveriş yap", new[] { G("Bira", 110, "Soğuk. Araba kullanacaksan sonraya sakla."), G("Şarap", 420, "Akşam yemeğine."), G("Sigara", 130, "Paketin üstünde yine o korkunç resim."), G("Karışık kuruyemiş", 160, "Fındığı seçtin, leblebisi kaldı.", 8), G("Cips", 55, "Sesi bütün sokaktan duyuldu.", 4), G("Enerji içeceği", 75, "Gözlerin açıldı.", 5), G("Maden suyu", 20, "Ferahladın.", 4) });
        }

        private void ManavIc(string ad, NHCol n)
        {
            const float w = 8.4f, d = 7.6f, h = 3.3f; Kutu(w, d, h, NHMat.IcTerrazzo, 1.8f, NHMat.IcSiva, 2.4f, NHMat.IcTavan, 1.2f); GirisKapisi(-3.8f, 1.7f, 2.4f, NHMat.IcMese); Aydinlat(w, d, h, Beyaz, 2.7f); foreach (int s in new[] { -1, 1 }) B(NHMat.PaintMatte, s * 4.18f, 1.1f, 0, .02f, 2.2f, d, NHCol.Leaf2);
            (string ad, long tl, NHCol c, float ry, float r)[] m = { ("Domates", 45, NHCol.Red, .036f, .042f), ("Portakal", 38, NHCol.Orange, .043f, .043f), ("Limon", 42, NHCol.Yellow, .032f, .036f), ("Patlıcan", 40, NHCol.Purple, .034f, .055f), ("Elma", 35, NHCol.Brick, .04f, .042f), ("Salatalık", 30, NHCol.Green, .022f, .05f), ("Erik", 60, NHCol.Lime, .022f, .024f), ("Şeftali", 65, NHCol.Pink, .038f, .04f), ("Patates", 20, NHCol.Sand, .034f, .045f), ("Soğan", 18, NHCol.Rust, .036f, .04f) };
            foreach (int s in new[] { -1, 1 }) for (int kat = 0; kat < 2; kat++) for (int i = 0; i < 5; i++) { var u = m[(i + (s > 0 ? 5 : 0) + kat * 3) % 10]; float z = -1.9f + i * 1.08f; Yerel(s * (3.72f - (1 - kat) * .55f), .5f + kat * .42f, z, s * 90, () => { Kasa3(0, 0, 0, .98f, .5f, u.c, u.ry, u.r, 2); b.Box(NHMat.PaintMatte, V(0, .13f, -.33f), V(.42f, .15f, .015f), NHCol.Black, true); }); Etiket(u.ad + "\n" + u.tl + " TL", s * (3.72f - (1 - kat) * .55f - .345f), .63f + kat * .42f, z, .055f, s * 90, new Color(1, .95f, .6f)); }
            foreach (int s in new[] { -1, 1 }) { K(NHMat.IcMese, s * 3.45f, .23f, .26f, 1.1f, .46f, 5.5f, 1.4f, true); K(NHMat.IcMese, s * 3.75f, .68f, .26f, .55f, .44f, 5.5f, 1.4f, true); } Mob("manav_tezgah", 0, 0, -.2f, 180, .85f);
            Tezgah2(0, 2.4f, 2.6f, NHMat.IcMese, NHCol.Lime); Kim(dr.Chance(.5f) ? 7 : 11, 0, 0, 3.15f, 180, 4); Mob("bananas", -.8f, 1.1f, 2.4f, 20, 1, false); b.Lathe(NHMat.PaintChrome, V(-.1f, 1.1f, 2.4f), new[] { new Vector2(.15f, 0), new Vector2(.15f, .06f), new Vector2(.03f, .08f), new Vector2(.03f, .12f), new Vector2(.19f, .14f), new Vector2(.2f, .16f), new Vector2(.001f, .15f) }, 18, NHCol.Chrome); Levha(ad, 0, 2.85f, 3.75f, .3f, new Color(.7f, 1, .4f), 7); Musteri(-1.7f, .8f, -90); Musteri(2, -1, 90);
            Sat(ad, 0, 1.4f, 2.1f, "[E] Alışveriş yap", new[] { G("Bir kilo domates", 45, "Manav: Bak bu salkım, kokusuna bak.", 8), G("Bir kilo elma", 35, "Birini üstüne silip ısırdın.", 10), G("Muz", 90, "Anamur'dan. Küçük ama tatlı.", 10), G("Karpuz", 140, "Manav tıklattı: Tamamdır, bu iyi.", 15), G("Sebze sepeti", 260, "Akşama güzel bir yemek çıkar.", 20) });
        }

        private void BalikciIc(string ad)
        {
            const float w = 8, d = 7.6f, h = 3.3f; Kutu(w, d, h, NHMat.IcDama, 1.6f, NHMat.IcFayans, 1.4f, NHMat.IcTavan, 1.2f); GirisKapisi(-3.8f, 1.7f, 2.4f, NHMat.IcMermerGri); Aydinlat(w, d, h, Soguk, 2.8f); string[] bl = { "Hamsi", "Levrek", "Çupra", "Palamut", "Lüfer", "İstavrit" }; long[] tl = { 120, 380, 360, 290, 640, 150 };
            foreach (int s in new[] { -1, 1 }) { K(NHMat.IcMermerBeyaz, s * 2.7f, .42f, .2f, 1.5f, .84f, 5, 1.6f, true); for (int i = 0; i < 3; i++) { int t = i + (s > 0 ? 3 : 0); float z = -1.4f + i * 1.65f, bo = tl[t] < 200 ? .075f : .17f; Yerel(s * 2.7f, .9f, z, s * 90, () => { Matrix4x4 k = b.M; b.Set(k * Matrix4x4.Rotate(Quaternion.Euler(-10, 0, 0))); b.Box(NHMat.PaintMatte, V(0, 0, 0), V(1.5f, .1f, 1.35f), NHCol.ColdWhite, true); for (int q = 0; q < 240; q++) b.Box(NHMat.Paint, V(dr.Range(-.72f, .72f), .055f, dr.Range(-.64f, .64f)), Vector3.one * dr.Range(.012f, .03f), NHCol.White, true); float ax = bo * .75f, az = bo * 2.4f; for (float x = -.66f; x < .66f; x += ax) for (float y = -.5f; y < .5f; y += az) Balik(x + dr.Range(-.01f, .01f), .075f, y + az * .5f, bo, t == 2 ? NHCol.LightGrey : t == 3 || t == 0 ? NHCol.Lead : NHCol.Chrome); b.Set(k); }); Etiket(bl[t] + "\n" + tl[t] + " TL", s * (2.7f - .79f), .72f, z, .085f, s * 90, new Color(.75f, .95f, 1)); B(NHMat.Paint, s * (2.7f - .765f), .72f, z, .02f, .24f, .6f, NHCol.Navy); } }
            Tezgah2(0, 2.5f, 2, NHMat.IcMermerGri, NHCol.Cyan); Kim(7, 0, 0, 3.2f, 180, 4); Mob("lifebuoy", 0, 1.9f, 3.72f, 180, 1.1f, false); Levha(ad, 0, 3, 3.75f, .26f, new Color(.6f, .9f, 1), 7); Musteri(-1.2f, -.6f, -90);
            Sat(ad, 0, 1.5f, 2.1f, "[E] Alışveriş yap", new[] { G("Balık ekmek", 150, "Balıkçı: Soğanı bol koydum.", 25), G("Yarım kilo hamsi", 60, "Tavaya hazır."), G("Midye dolma", 80, "Limonu sık, bir tane daha.", 12), G("Levrek", 380, "Temizlendi, paketlendi.") });
        }
        private void Balik(float x, float y, float z, float l, NHCol r) { b.Ellipsoid(NHMat.PaintChrome, V(x, y, z), V(l * .22f, l * .13f, l), 9, 7, r); b.Ellipsoid(NHMat.Paint, V(x, y + l * .05f, z), V(l * .13f, l * .1f, l * .92f), 8, 6, NHCol.Navy); b.Box(NHMat.PaintChrome, V(x, y, z + l * 1.1f), V(l * .5f, l * .04f, l * .28f), r, true); foreach (int s in new[] { -1, 1 }) b.Ellipsoid(NHMat.Paint, V(x + s * l * .13f, y + l * .07f, z - l * .72f), V(l * .045f, l * .045f, l * .045f), 6, 5, NHCol.Black); }

        private void OltaIc(string ad)
        {
            const float w = 8.4f, d = 8, h = 3.4f; Kutu(w, d, h, NHMat.IcMese, 1.6f, NHMat.IcLambri, 1.6f, NHMat.IcTavan, 1.2f); GirisKapisi(-4, 1.6f, 2.4f, NHMat.IcGul); Aydinlat(w, d, h, Sicak, 2.6f); NHCol[] rk = { NHCol.Black, NHCol.Red, NHCol.Navy, NHCol.Amber, NHCol.Teal };
            foreach (int s in new[] { -1, 1 }) { K(NHMat.IcGul, s * 4.1f, .7f, 0, .12f, .08f, 6, 1); K(NHMat.IcGul, s * 4.1f, 1.9f, 0, .12f, .08f, 6, 1); K(NHMat.IcGul, s * 3.98f, .06f, 0, .36f, .12f, 6, 1, true); for (int i = 0; i < 17; i++) { float z = -2.85f + i * .355f; NHCol c1 = rk[(i / 3 + (s > 0 ? 2 : 0)) % 5]; Vector3 p = V(s * 3.92f, .14f, z), q = V(s * 4.02f, 2.75f, z); b.Beam(NHMat.PaintMatte, p, Vector3.Lerp(p, q, .16f), .032f, NHCol.WoodDark); b.Beam(NHMat.Paint, Vector3.Lerp(p, q, .16f), Vector3.Lerp(p, q, .6f), .016f, c1); b.Beam(NHMat.Paint, Vector3.Lerp(p, q, .6f), q, .009f, c1); Vector3 o = Vector3.Lerp(p, q, .2f) + V(-s * .06f, 0, 0); b.Ellipsoid(NHMat.PaintChrome, o, V(.035f, .05f, .05f), 12, 7, NHCol.Chrome); b.Beam(NHMat.PaintChrome, o, o + V(-s * .03f, .04f, .07f), .01f, NHCol.Chrome); b.Ellipsoid(NHMat.PaintMatte, o + V(-s * .03f, .04f, .075f), V(.014f, .014f, .02f), 7, 5, NHCol.Black); } }
            Raflik(0, 3.78f, 0, 5.6f, 5, .4f, (q, y) => { for (float u = -2.65f; u < 2.65f; u += .3f) if (q % 2 == 0) { NHCol c1 = Mal(); b.Box(NHMat.PaintMatte, V(u, y + .08f, 0), V(.24f, .16f, .26f), c1, true); b.Box(NHMat.Paint, V(u, y + .17f, 0), V(.25f, .02f, .27f), NHCol.Black, true); } else for (int i = 0; i < 3; i++) Balik(u + i * .08f, y + .05f, -.02f, .05f, Mal()); });
            for (int i = 0; i < 4; i++) { b.Cylinder(NHMat.Paint, V(-2.3f + i * .42f, 0, -3.3f), .15f, .19f, .3f, 18, rk[i + 1]); b.Cylinder(NHMat.PaintMatte, V(-2.3f + i * .42f, .27f, -3.3f), .17f, .17f, .012f, 18, NHCol.Black); } Tezgah2(0, 2.1f, 3, NHMat.IcMese, NHCol.Teal); Kim(36, 0, 0, 2.9f, 180, 4); Mob("lifebuoy", 2.6f, 1.6f, -3.88f, 0, 1, false); Levha(ad, 0, 2.85f, 3.9f, .3f, new Color(.5f, 1, .95f), 7); Musteri(-2.4f, .2f, -90);
            Sat(ad, 0, 1.1f, 2.1f, "[E] Alışveriş yap", new[] { G("Başlangıç oltası", 650, "Usta: Galata'da yerini erken kap."), G("Karbon kamış", 2800, "Tüy gibi. Lüfere yeter."), G("Çapari takımı", 90, "Altı iğneli, istavrit için."), G("Canlı yem", 60, "Kutuyu sıkı kapat."), G("Balıkçı şapkası", 180, "Güneş artık dert değil.") });
        }

        private void FirinIc(string ad)
        {
            const float w = 8.4f, d = 8, h = 3.3f; Kutu(w, d, h, NHMat.IcDama, 1.6f, NHMat.IcFayans, 1.6f, NHMat.IcTavan, 1.2f); GirisKapisi(-4, 1.6f, 2.4f, NHMat.IcGul); Aydinlat(w, d, h, Sicak, 2.8f); NHCol[] kr = { NHCol.Sand, NHCol.Rust, NHCol.Wood };
            foreach (int s in new[] { -1, 1 }) Raflik(s * 3.95f, .4f, s * 90, 5.4f, 5, .44f, (q, y) => { for (float u = -2.5f; u < 2.5f; u += q % 2 == 0 ? .155f : .27f) if (q % 2 == 0) { b.Ellipsoid(NHMat.PaintMatte, V(u, y + .055f, 0), V(.062f, .056f, .17f), 10, 8, kr[dr.Int(0, 2)]); for (int i = -1; i < 2; i++) b.Ellipsoid(NHMat.PaintMatte, V(u, y + .1f, i * .075f), V(.034f, .013f, .022f), 7, 5, NHCol.Cream); } else b.Ellipsoid(NHMat.PaintMatte, V(u, y + .06f, 0), V(.125f, .062f, .125f), 14, 8, kr[dr.Int(0, 3)]); });
            Mob("pizza_firin", -1.2f, 0, 3, 180, .85f); Tezgah2(.4f, 1.3f, 4.2f, NHMat.IcMermerKrem, NHCol.Amber); Mob("pasta_dolap", -1.1f, 1.1f, 1.3f, 180, 1, false); Mob("pasta_dolap", -.1f, 1.1f, 1.3f, 180, 1, false); Kim(21, .6f, 0, 2.15f, 180, 4); Kim(5, -1.2f, 0, 1.95f, 0, 4);
            for (int kat = 0; kat < 5; kat++) for (int i = 0; i < 2; i++) { Vector3 o = V(1.02f + i * .26f, 1.115f + kat * .032f, 1.12f); for (int q = 0; q < 14; q++) { float a = q * Mathf.PI / 7 + kat, r = .092f; b.Ellipsoid(NHMat.PaintMatte, o + V(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r), V(.027f, .019f, .027f), 7, 5, q % 2 == 0 ? NHCol.Rust : NHCol.Wood); } }
            (string, long, string, int)[] m = { G("Simit", 15, "Susamı döküldü ama değdi.", 6), G("Sıcak ekmek", 15, "Köşesini kapıda yedin.", 8), G("Açma", 22, "Tereyağlı.", 7), G("Peynirli poğaça", 25, "Fırından yeni çıktı.", 9), G("Su böreği", 110, "Fırıncı: Annemin tarifi.", 18) }; Tarife(2.3f, 2.2f, 3.94f, 2.6f, "BUGÜN FIRINDAN", Kisa(m)); Levha(ad, 0, 3.08f, 3.92f, .22f, new Color(1, .8f, .4f), 7); Musteri(1.5f, -.2f, 0); Sat(ad, .4f, .3f, 2.2f, "[E] Alışveriş yap", m);
        }

        private void LokantaIc(string ad, NHCol n)
        {
            const float w = 11, d = 11, h = 3.5f; string s0 = ad.ToLower(new System.Globalization.CultureInfo("tr-TR")); bool balik = s0.Contains("balık"), pizza = s0.Contains("pizza"), burger = s0.Contains("burger") || s0.Contains("donat") || s0.Contains("popiz") || s0.Contains("kfç"), corba = s0.Contains("çorba") || s0.Contains("lokanta") || s0.Contains("ev yemek");
            Kutu(w, d, h, burger ? NHMat.IcDama : NHMat.IcMese, 1.8f, NHMat.IcSiva, 2.4f, NHMat.IcTavan, 1.2f); GirisKapisi(-5.5f, 1.8f, 2.4f, NHMat.IcGul); Aydinlat(w, d, h, Sicak, 2.4f); foreach (int s in new[] { -1, 1 }) { K(burger ? NHMat.IcCini : NHMat.IcLambri, s * 5.46f, .6f, 0, .08f, 1.2f, d, 1.2f); K(NHMat.IcGul, s * 5.44f, 1.22f, 0, .12f, .06f, d, 1); B(NHMat.Neon, s * 5.44f, h - .25f, 0, .03f, .03f, d - .6f, n); for (int k = 0; k < 2; k++) Mob("hanging_picture_frame_0" + (k + (s > 0 ? 2 : 1)), s * 5.44f, 1.75f, -2.6f + k * 2.8f, -s * 90, 1.1f, false); }
            for (int i = 0; i < 8; i++) { float x = new[] { -4.2f, -1.9f, 1.9f, 4.2f }[i % 4], z = -3.4f + i / 4 * 2.9f; Mob("modern_ceiling_lamp_01", x, h - .1f, z, 0, 1.5f, false); Mob("wooden_table_02", x, 0, z, 90, 1); foreach (int s in new[] { -1, 1 }) { bool dolu = dr.Chance(.5f); Mob("dining_chair_02", x, 0, z + s * .72f, s > 0 ? 180 : 0, 1, !dolu); if (dolu) Musteri(x, z + s * .68f, s > 0 ? 180 : 0, 1); } b.Lathe(NHMat.Paint, V(x, .8f, z - .18f), new[] { new Vector2(.05f, 0), new Vector2(.11f, .012f), new Vector2(.12f, .02f), new Vector2(.001f, .012f) }, 18, NHCol.White); b.Cylinder(NHMat.PaintChrome, V(x + .16f, .8f, z), .03f, .03f, .11f, 12, NHCol.Chrome); Sise(x - .15f, .8f, z, NHCol.Leaf1, NHCol.White, .8f); }
            Tezgah2(-1, 2.7f, 6, NHMat.IcMermerGri, n); K(burger ? NHMat.IcMermerSiyah : NHMat.IcCini, 0, h * .5f, 5.44f, w, h, .06f, 1.2f); Mob("electric_stove", -2, 0, 4.9f, 180, 1.05f); Mob("electric_stove", -1.4f, 0, 4.9f, 180, 1.05f); K(NHMat.IcMermerBeyaz, .6f, .46f, 4.95f, 2.8f, .92f, .7f, 1.4f, true); b.Box(NHMat.PaintChrome, V(-1.7f, 2.2f, 4.95f), V(1.7f, .5f, .8f), NHCol.Chrome, true); B(NHMat.PaintChrome, -1.7f, 2.95f, 5.1f, .4f, 1, .4f, NHCol.Chrome);
            if (pizza) Mob("pizza_firin", -4.1f, 0, 4.3f, 180, .9f); else if (!burger && !balik) { b.Cylinder(NHMat.PaintChrome, V(-3.3f, 1.1f, 2.8f), .26f, .26f, .04f, 24, NHCol.Chrome); b.Lathe(NHMat.PaintMatte, V(-3.3f, 1.18f, 2.8f), new[] { new Vector2(.09f, 0), new Vector2(.12f, .06f), new Vector2(.155f, .22f), new Vector2(.16f, .24f), new Vector2(.19f, .48f), new Vector2(.185f, .62f), new Vector2(.06f, .68f), new Vector2(.001f, .69f) }, 22, NHCol.Brick); b.Cylinder(NHMat.PaintChrome, V(-3.3f, 1.8f, 2.8f), .012f, .012f, .22f, 8, NHCol.Chrome); B(NHMat.PaintChrome, -3.3f, 1.55f, 3.12f, .5f, .86f, .1f, NHCol.Chrome); for (int i = 0; i < 4; i++) B(NHMat.Neon, -3.3f, 1.26f + i * .19f, 3.06f, .4f, .05f, .02f, NHCol.Orange); }
            Mob("pasta_dolap", -1.7f, 1.1f, 2.7f, 180, 1.1f, false); Kim(21, -.7f, 0, 4.05f, 0, 21); Kim(5, .9f, 0, 3.5f, 180, 4);
            (string, long, string, int)[] m = burger ? new[] { G("Burger menü", 240, "Patatesin yarısı yolda bitti.", 30), G("Tavuk kova", 310, "Parmaklarını yaladın.", 32), G("Patates kızartması", 90, "Tuzlu ve sıcak.", 10), G("Gazoz", 45, "Buzlu.", 5) } : pizza ? new[] { G("Karışık pizza", 280, "Peynir uzadıkça uzadı.", 30), G("Margarita", 230, "Sade ve güzel.", 26), G("Ayran", 35, "Köpüklü.", 5) } : balik ? new[] { G("Izgara levrek", 520, "Limonu sıktın, tamamdır.", 40), G("Hamsi tava", 260, "Çıtır çıtır.", 28), G("Mevsim salata", 110, "Yanına iyi gitti.", 8), G("Ayran", 35, "Köpüklü.", 5) } : corba ? new[] { G("Mercimek çorbası", 90, "Limonu sıktın, için ısındı.", 15), G("Kuru fasulye pilav", 190, "Turşusu yanında.", 30), G("Karnıyarık", 210, "Anne eli değmiş gibi.", 30), G("Sütlaç", 95, "Üstü nar gibi.", 10), G("Ayran", 35, "Köpüklü.", 5) } : new[] { G("Porsiyon döner", 320, "Usta ince ince kesti.", 35), G("Adana dürüm", 260, "Acısı yerinde.", 30), G("Lahmacun", 110, "Maydanozu bol koydun.", 16), G("Mercimek çorbası", 90, "Limonu sıktın.", 15), G("Künefe", 180, "Peyniri uzadı, sustun.", 15), G("Ayran", 35, "Köpüklü.", 5) };
            Tarife(2.9f, 2.45f, 5.38f, 3, "MENÜ", Kisa(m)); Levha(ad, -1, 2.95f, 2.45f, .26f, new Color(1, .8f, .45f), 5); Sat(ad, -.6f, 1.75f, 2.2f, "[E] Sipariş ver", m);
        }
    }

    public partial class NHVenueBuild
    {
        private NHVenueBuild(int tohum) { v = new NHVenues.Venue(); r = new NHRng(tohum); baseM = Matrix4x4.identity; At(Vector3.zero, 0); }
        /// <summary>Yalnız mağaza eşyası: AVM'deki düzenin aynısı, kendi ekseninde.</summary>
        public static NHVenueBuild Esyali(string tur, float w, float d, NHCol n, int tohum) { NHVenueBuild b = new NHVenueBuild(tohum); b.Esya(tur, w * .5f, d * .5f, w, d, n); return b; }
    }
}
