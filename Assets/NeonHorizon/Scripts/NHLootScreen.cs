using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Çanta ekranı (IMGUI, NHHud biçiminde): solda gözler, sağda seçili eşya. Fare, klavye ve oyun koluyla kullanılır; açıkken zaman durur.</summary>
    public class NHLootScreen : MonoBehaviour
    {
        private const int Cols = 5; public NHLootSystem sys; public NHHud hud; public bool IsOpen { get; private set; } private int sel, top; private float navT, msgT; private Vector2Int navDir; private bool navFirst; private string msg = ""; private bool closeReq, pad; private GUIStyle wrap, cell, right; private NHLootItem shown; private int shownN; private bool shownEq; private string[] info = new string[8]; private int infoN; private string head = "", price = "", count = "", armor = ""; private Vector2 lastMouse;
        private static readonly string[] catName = { "SİLAH", "MERMİ", "SAĞLIK", "YİYECEK", "GİYİM", "PARÇA", "IVIR ZIVIR", "NAKİT" }, slotName = { "Gövde", "Baş", "Ayak", "Uğur" }, zorName = { "Kolay", "Normal", "Zor", "Efsane" };
        private static readonly Color dim = new Color(.75f, .8f, .92f);
        internal void Show() { IsOpen = true; msg = ""; msgT = 0; navT = .2f; closeReq = false; shown = null; sel = Mathf.Clamp(sel, 0, NHLootSystem.Bag.Capacity - 1); }
        internal void Hide() => IsOpen = false;
        private void Say(string s) { if (s.Length == 0) return; msg = s; msgT = 2.6f; NHAudio.Play(NHAudio.Sfx.Click); }

        internal void Step()
        {
            NHLootBag b = NHLootSystem.Bag; float ut = Time.unscaledDeltaTime; msgT -= ut; pad = NHLootKeys.Pad; if (closeReq || NHLootKeys.Close) { closeReq = false; sys.CloseScreen(); return; }
            Vector2 m = NHLootKeys.Nav; Vector2Int d = new Vector2Int(m.x > .5f ? 1 : m.x < -.5f ? -1 : 0, m.y > .5f ? -1 : m.y < -.5f ? 1 : 0); if (d != navDir) { navDir = d; navT = 0; navFirst = true; } navT -= ut; if (d != Vector2Int.zero && navT <= 0) { navT = navFirst ? .32f : .11f; navFirst = false; int x = Mathf.Clamp(sel % Cols + d.x, 0, Cols - 1), y = sel / Cols + d.y, k = y * Cols + x; if (y >= 0 && k < b.Capacity) sel = k; }
            float w = NHInput.Scroll; if (w > .01f && sel >= Cols) sel -= Cols; else if (w < -.01f && sel + Cols < b.Capacity) sel += Cols;
            if (NHLootKeys.Use) Say(sys.Use(sel)); else if (NHLootKeys.Drop) Say(sys.DropAt(sel)); else if (NHLootKeys.Sell) Say(sys.Sell(sel, false)); else if (NHLootKeys.SellAll) Say(sys.Sell(sel, true)); else if (NHLootKeys.Sort) { b.Sort(); Say("Çanta düzenlendi"); } else if (NHLootKeys.Hard) Cycle();
        }
        private void Cycle() { NHLootSystem.Zorluk = (NHZorluk)(((int)NHLootSystem.Zorluk + 1) % 4); Say("Zorluk: " + zorName[(int)NHLootSystem.Zorluk]); }

        private void Describe(NHLootBag b, NHLootItem i)
        {
            shown = i; shownN = i == null ? 0 : i.n; shownEq = i != null && i.eq; infoN = 0; if (i == null) return; void L(string s) { if (infoN < info.Length) info[infoN++] = s; }
            head = NHLoot.TierName[i.tier].ToUpper(TR) + "  ·  " + catName[(int)i.def.cat]; long p = NHLootSystem.Price(i); price = i.n > 1 ? NHSave.TL(p) + "  (hepsi " + NHSave.TL(p * i.n) + ")" : NHSave.TL(p);
            switch (i.def.cat)
            {
                case NHLootCat.Silah:
                    NHLootStats s = NHLoot.Stats(i); NHLootItem o = b.Equipped(NHLootCat.Silah, i.def.slot); NHLootStats c = o != null && o != i ? NHLoot.Stats(o) : new NHLootStats { dmg = 1, rate = 1, spread = 1, reload = 1, mag = 1, kick = 1 }; L(o != null && o != i ? "Kuşandığına göre:" : "Dükkândaki aynı silaha göre:");
                    L(Cmp("Hasar", s.dmg / c.dmg)); L(Cmp("Atış hızı", c.rate / s.rate)); L(Cmp("İsabet", c.spread / s.spread)); L(Cmp("Doldurma", c.reload / s.reload)); L(Cmp("Şarjör", s.mag / c.mag)); L(Cmp("Tepme kontrolü", c.kick / s.kick)); break;
                case NHLootCat.Mermi: L("Silah tuşu: " + (i.def.slot + 1)); L("Kullanınca yedeğe eklenir"); break;
                case NHLootCat.Saglik: L("Can +" + Mathf.RoundToInt(NHLoot.Heal(i)) + "  (hemen)"); if (i.def.armor > 0) L("Zırh +" + Mathf.RoundToInt(i.def.armor)); break;
                case NHLootCat.Yiyecek: L("Can +" + Mathf.RoundToInt(NHLoot.Heal(i)) + "  (yavaş yavaş)"); if (i.def.armor > 0) L("Zırh +" + Mathf.RoundToInt(i.def.armor)); break;
                case NHLootCat.Giyim: L("Yeri: " + slotName[i.def.slot]); L(i.def.slot == 3 ? "Şans +%" + Mathf.RoundToInt(NHLoot.Luck(i) * 100) : "Zırh +" + Mathf.RoundToInt(NHLoot.Armor(i))); break;
            }
        }
        private static readonly System.Globalization.CultureInfo TR = new System.Globalization.CultureInfo("tr-TR");
        private static string Cmp(string n, float k) { int p = Mathf.RoundToInt((k - 1) * 100); return n + (p == 0 ? "   aynı" : p > 0 ? "   <color=#4deb6b>+%" + p + "</color>" : "   <color=#ff5a5a>-%" + -p + "</color>"); }

        private void OnGUI()
        {
            if (!IsOpen || hud == null || !hud.done) return; hud.Styles(); if (wrap == null) { wrap = new GUIStyle(hud.Mid) { wordWrap = true, alignment = TextAnchor.UpperLeft, fontStyle = FontStyle.Italic }; cell = new GUIStyle(hud.Small) { wordWrap = true, alignment = TextAnchor.UpperLeft, clipping = TextClipping.Clip }; right = new GUIStyle(hud.Small) { alignment = TextAnchor.LowerRight }; }
            GUI.depth = -6; float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k; NHLootBag b = NHLootSystem.Bag; Event e = Event.current;
            hud.Box(new Rect(0, 0, W, 1080), new Color(.01f, .006f, .03f, .88f)); hud.Text(new Rect(80, 60, 500, 60), "ÇANTA", hud.Title, Color.white); hud.Box(new Rect(82, 124, 220, 3), NHHud.Mg);
            if (e.type == EventType.Repaint) { count = b.items.Count + " / " + b.Capacity + " göz"; armor = "Zırh " + Mathf.RoundToInt(b.Armor) + "    Şans +%" + Mathf.RoundToInt(NHLootSystem.Luck * 100); }
            hud.Text(new Rect(84, 134, 200, 30), count, hud.Mid, b.Full ? NHHud.Mg : NHHud.Cy); hud.Text(new Rect(300, 134, 400, 30), armor, hud.Mid, dim); hud.Text(new Rect(700, 134, 300, 30), NHSave.TL(NHSave.Money), hud.Mid, new Color(.5f, 1f, .6f));

            const int rows = 6; float cw = Mathf.Min(176, (W - 160 - 540 - 40) / Cols - 8), ch = 118; int row = sel / Cols, all = Mathf.CeilToInt(b.Capacity / (float)Cols); top = Mathf.Clamp(top, Mathf.Max(0, row - rows + 1), row); bool moved = e.type == EventType.Repaint && (e.mousePosition - lastMouse).sqrMagnitude > 1; if (e.type == EventType.Repaint) lastMouse = e.mousePosition;
            for (int y = top; y < Mathf.Min(all, top + rows); y++) for (int x = 0; x < Cols; x++)
            {
                int i = y * Cols + x; if (i >= b.Capacity) break; Rect r = new Rect(80 + x * (cw + 8), 184 + (y - top) * (ch + 8), cw, ch); bool s = i == sel; if (moved && !pad && r.Contains(e.mousePosition)) sel = i; NHLootItem it = i < b.items.Count ? b.items[i] : null; hud.Box(r, s ? new Color(1, 1, 1, .16f) : NHHud.Bg);
                if (it != null) { Color c = NHLoot.TierColor[it.tier]; hud.Box(r, new Color(c.r, c.g, c.b, s ? .22f : .1f)); hud.Box(new Rect(r.x, r.yMax - 4, r.width, 4), c); hud.Text(new Rect(r.x + 10, r.y + 7, cw - 16, 20), catName[(int)it.def.cat], cell, new Color(c.r, c.g, c.b, .8f)); hud.Text(new Rect(r.x + 10, r.y + 30, cw - 16, 62), it.Name, cell, Color.white); if (it.n > 1) hud.Text(new Rect(r.x, r.yMax - 32, cw - 10, 24), Num(it.n), right, Color.white); if (it.eq) hud.Box(new Rect(r.xMax - 18, r.y + 10, 9, 9), NHHud.Cy); }
                if (s) { hud.Box(new Rect(r.x, r.y, r.width, 2), NHHud.Cy); hud.Box(new Rect(r.x, r.y, 2, r.height), NHHud.Cy); hud.Box(new Rect(r.xMax - 2, r.y, 2, r.height), NHHud.Cy); }
                if (GUI.Button(r, "", GUIStyle.none)) { sel = i; if (e.clickCount == 2) Say(sys.Use(sel)); }
            }
            Panel(b, new Rect(W - 80 - 540, 184, 540, 748)); hud.Text(new Rect(80, 1000, W - 160, 30), pad ? "Yön: gez    A: kullan / kuşan    X: bırak    RB: sat    RT: hepsini sat    LB: sırala    B: kapat" : "WASD: gez    E: kullan / kuşan    X: bırak    F: sat    G: hepsini sat    R: sırala    I ya da Esc: kapat", hud.Small, dim); if (msgT > 0) hud.Text(new Rect(80, 956, W - 160, 34), msg, hud.Mid, new Color(1, .8f, .3f, Mathf.Clamp01(msgT))); GUI.matrix = m0;
        }
        private static readonly string[] num = new string[512];
        private static string Num(int n) => n < num.Length ? num[n] ?? (num[n] = "x" + n) : "x" + n;

        private void Panel(NHLootBag b, Rect r)
        {
            hud.Box(r, NHHud.Bg); NHLootItem i = sel < b.items.Count ? b.items[sel] : null; if (i != shown || i != null && (i.n != shownN || i.eq != shownEq)) Describe(b, i); if (hud.Button(new Rect(r.x, 60, 250, 42), "Zorluk: " + zorName[(int)b.zorluk])) Cycle(); if (hud.Button(new Rect(r.x + 262, 60, 132, 42), "Sırala")) { b.Sort(); Say("Çanta düzenlendi"); } if (hud.Button(new Rect(r.x + 406, 60, 134, 42), "Kapat")) closeReq = true;
            if (i == null) { hud.Text(new Rect(r.x + 28, r.y + 26, 480, 30), "Boş göz", hud.Mid, dim); return; } Color c = NHLoot.TierColor[i.tier]; hud.Box(new Rect(r.x, r.y, 5, r.height), c); hud.Text(new Rect(r.x + 28, r.y + 20, 490, 26), head, hud.Small, c); wrap.fontStyle = FontStyle.Bold; wrap.fontSize = 30; hud.Text(new Rect(r.x + 28, r.y + 50, 490, 84), i.Name, wrap, Color.white); wrap.fontStyle = FontStyle.Italic; wrap.fontSize = 20; hud.Text(new Rect(r.x + 28, r.y + 140, 490, 90), i.def.desc, wrap, dim);
            for (int k = 0; k < infoN; k++) hud.Text(new Rect(r.x + 28, r.y + 244 + k * 34, 490, 30), info[k], hud.Mid, Color.white); hud.Text(new Rect(r.x + 28, r.y + 506, 490, 30), "Satış: " + price, hud.Mid, new Color(.5f, 1f, .6f));
            string use = i.Unique ? i.eq ? "ÇIKAR" : i.def.cat == NHLootCat.Silah ? "KUŞAN" : "GİY" : i.def.cat == NHLootCat.Mermi ? "YEDEĞE EKLE" : i.def.cat == NHLootCat.Saglik ? "KULLAN" : i.def.cat == NHLootCat.Yiyecek ? "YE / İÇ" : null;
            if (use != null && hud.Button(new Rect(r.x + 28, r.y + 556, 484, 50), use)) Say(sys.Use(sel)); else if (hud.Button(new Rect(r.x + 28, r.y + 616, 236, 46), "SAT")) Say(sys.Sell(sel, false)); else if (hud.Button(new Rect(r.x + 276, r.y + 616, 236, 46), "HEPSİNİ SAT")) Say(sys.Sell(sel, true)); else if (hud.Button(new Rect(r.x + 28, r.y + 672, 484, 46), "YERE BIRAK")) Say(sys.DropAt(sel));
        }
    }
}
