using UnityEngine;

namespace NeonHorizon
{
    /// <summary>İlk oyunda ekranın üstünde sırayla çıkan kısa görevler. Kerem eşlik eder. Yapınca geçer; yapılmazsa bir süre sonra kendisi geçer. Bitince bir daha çıkmaz.</summary>
    public class NHOgretici : MonoBehaviour
    {
        private NHPlayer pl; private NHHud hud; private NHMap map; private int adim; private float t, yol, tamam; private Vector3 son; private GUIStyle st;
        // Kerem evden alır, sahile indirir; tuşlar yol üstünde öğrenilir.
        private static readonly string[] Bas = { "Kerem'le yürü", "Koş", "Eğil", "Biriyle konuş", "Bir araca bin", "Sahile sür", "Kerem'le otur", "Telefonuna bak", "Gelişimine bak", "Bir iş al" };
        private static readonly string[] Ne = { "W A S D ile yürü, fareyle etrafa bak", "Yürürken Shift basılı tut", "X tuşuna bas. Koşarken basarsan kayarsın", "Birinin yanına git, C tuşuna bas", "Motorun ya da arabanın yanında E tuşuna bas", "Haritadaki işareti izle. Yol biterse in, yürü", "Araçtaysan E ile in, Kerem'in yanında C'ye bas", "P tuşuna bas", "K tuşuna bas. Yaptıkça gelişirsin", "J tuşuna bas. Yayayken kurye, arabada yarış" };
        private static readonly string[] Laf = { "Kerem: Yüzünde yastık izi var. Gel, yürüyelim de açıl", "Kerem: Bu hızla çay soğur. Köşeye kadar koş!", "Kerem: Drone geçerken eğil. Alışkanlık olsun", "Kerem: Şu geçenlerden birine selam ver, mahalle seni unutmasın", "Kerem: Al motorunu, sahile iniyoruz. Ben arkandayım", "Kerem: Haritana işaretledim. Acele etme, deniz bir yere kaçmıyor", "Kerem: Geldik işte. Gel, iki dakika denize bakalım", "Kerem: Telefonunda birinci sıradayım. Alfabetik değil, duygusal", "Kerem: Koştukça ciğerin, sürdükçe elin açılır. Bak bakalım ne durumdasın", "Kerem: Deniz bedava ama çay değil. Bir iş kap da cebin para görsün" };
        private const int SUR = 5, OTUR = 6; private bool geldi; private float otur; private Vector3 sahil;
        public static int Adet => Bas.Length; public int Adim => adim;
        public static NHOgretici Kur(Transform kok, NHPlayer p, NHHud h, NHMap m) { NHOgretici o = new GameObject("Ogretici").AddComponent<NHOgretici>(); o.transform.SetParent(kok, false); o.pl = p; o.hud = h; o.map = m; o.son = p.WorldPos; return o; }
        /// <summary>Kerem'i yanına getirir ve ilk sözünü söyletir. İlk telefon konuşması bitmeden başlamaz.</summary>
        private bool Hazir()
        {
            if (geldi) return true; NHSocial so = pl.social; if (so == null) { geldi = true; return true; } if (!NHSave.Met || so.Open) return false; geldi = true; sahil = Vector3.zero;
            for (int i = 0; i < so.PlaceCount; i++) if (so.PlaceName(i) == "Caddebostan Sahili") sahil = so.PlacePos(i); if (pl.Vehicle == null && pl.Ride == null) so.Summon(false); Soyle(); return true;
        }
        private void Soyle()
        {
            NHHud.Toast(Laf[adim]); otur = pl.social != null ? pl.social.KeremVakit : 0; if (adim == SUR && sahil != Vector3.zero && Uzak() > 60) map.SetTarget(new Vector2(sahil.x, sahil.z));
        }
        private float Uzak() { Vector3 d = pl.WorldPos - sahil; d.y = 0; return d.magnitude; }
        private bool Oldu(float dt)
        {
            switch (adim)
            {
                case 0: { Vector3 d = pl.WorldPos - son; d.y = 0; son = pl.WorldPos; if (d.magnitude < 3) yol += d.magnitude; return yol > 6; }
                case 1: if (pl.Vehicle == null && NHInput.Held(NHKey.Shift) && pl.SpeedKmh > 12) yol += dt; return yol > 1.2f;
                case 2: return NHInput.Down(NHKey.X); case 3: return pl.social != null && pl.social.Open; case 4: return pl.Vehicle != null; case SUR: return sahil == Vector3.zero || Uzak() < 45; case OTUR: return pl.social == null || pl.social.KeremVakit > otur; case 7: return NHTelefon.Acik; case 8: return NHInput.Down(NHKey.K); default: return NHInput.Down(NHKey.J);
            }
        }
        /// <summary>Eğitim bittiyse false döner.</summary>
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHOgretici");
        public bool Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (adim >= Bas.Length) return false; if (!Hazir()) return true; if (tamam > 0) { if ((tamam -= dt) <= 0) Gec(); return true; } if (Time.timeScale > 0 && !(pl.social != null && pl.social.Open)) t += dt;
            if (Oldu(dt)) { tamam = 1.1f; NHAudio.Play(NHAudio.Sfx.Click); } else if (t > (adim == SUR ? 300 : adim == OTUR ? 90 : 45)) Gec(); return true;
        }
        private void Gec() { tamam = 0; t = yol = 0; son = pl.WorldPos; if (++adim < Bas.Length) { Soyle(); return; } NHSave.Egitim = true; NHSave.Earn(2500); NHHud.Toast("Kerem: Tamam, yüzmeyi öğrendin. İstanbul senin, harçlığın benden: 2.500 TL"); }
        private void OnGUI()
        {
            if (!geldi || adim >= Bas.Length || hud == null || !hud.done || hud.hidden || hud.MapOpen || NHTelefon.Acik || NHLootSystem.Open || NHSiberSistem.Acik || pl.social != null && pl.social.Open || Event.current.type != EventType.Repaint) return;
            hud.Styles(); if (st == null) st = new GUIStyle(hud.Small) { wordWrap = false }; float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float a = tamam > 0 ? Mathf.Clamp01(tamam * 2) : Mathf.Clamp01(t * 3); Rect r = new Rect(28, 592, 520, 84); Color c = tamam > 0 ? new Color(.45f, 1f, .55f, a) : new Color(NHHud.Cy.r, NHHud.Cy.g, NHHud.Cy.b, a);
            hud.Box(r, new Color(.02f, .015f, .05f, .82f * a)); hud.Box(new Rect(r.x, r.y, 4, r.height), c); hud.Text(new Rect(r.x + 20, r.y + 8, 400, 34), Bas[adim], hud.Mid, new Color(1, 1, 1, a)); hud.Text(new Rect(r.xMax - 70, r.y + 10, 60, 28), adim + 1 + " / " + Bas.Length, st, c); hud.Text(new Rect(r.x + 20, r.y + 44, 490, 28), tamam > 0 ? "Tamam" : Ne[adim], st, tamam > 0 ? c : new Color(.82f, .85f, .95f, a)); hud.Box(new Rect(r.x, r.yMax - 3, r.width * (adim + (tamam > 0 ? 1 : 0)) / Bas.Length, 3), c); GUI.matrix = m0;
        }
    }

    /// <summary>Kadıköy Meydanı'nın üstünde yavaşça dönen dev hologram nazar boncuğu.</summary>
    public class NHNazar : MonoBehaviour
    {
        private Transform disk; private float y0; private readonly System.Collections.Generic.List<Material> kopya = new System.Collections.Generic.List<Material>(); private void OnDestroy() { foreach (Material m in kopya) Destroy(m); }
        public static NHNazar Kur(Transform kok)
        {
            NHWorld.Reserve r = NHWorld.GetReserve("MEYDAN_KADIKOY"); if (string.IsNullOrEmpty(r.name)) return null; NHNazar n = new GameObject("Nazar").AddComponent<NHNazar>(); n.transform.SetParent(kok, false); n.y0 = NHWorld.HeightAt(r.c.x, r.c.y) + 46; n.transform.position = new Vector3(r.c.x, n.y0, r.c.y);
            NHMeshBuilder m = new NHMeshBuilder(); void D(float rad, float kal, NHMat mt, NHCol c) => m.Cylinder(mt, new Vector3(0, -kal * .5f, 0), rad, rad, kal, 48, c); D(5f, .30f, NHMat.Neon, NHCol.Blue); D(3.3f, .44f, NHMat.Neon, NHCol.White); D(2.35f, .58f, NHMat.Neon, NHCol.Cyan); D(1.15f, .72f, NHMat.Solid, NHCol.Black);
            n.disk = m.ToObject("Disk", n.transform).transform; n.disk.localRotation = Quaternion.Euler(90, 0, 0); // ortak neon malzemesi bu kadar geniş yüzeyde beyaza patlar; kopyası kısılır
            foreach (MeshRenderer q in n.GetComponentsInChildren<MeshRenderer>()) { q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; Material[] l = q.sharedMaterials; for (int i = 0; i < l.Length; i++) { l[i] = new Material(l[i]); n.kopya.Add(l[i]); if (l[i].HasProperty("_EmissionColor")) l[i].SetColor("_EmissionColor", Color.white * .75f); } q.sharedMaterials = l; } return n;
        }
        private void Update() { transform.position = new Vector3(transform.position.x, y0 + Mathf.Sin(Time.time * .7f) * .5f, transform.position.z); transform.rotation = Quaternion.Euler(0, Time.time * 14 % 360, 0); }
    }
}
