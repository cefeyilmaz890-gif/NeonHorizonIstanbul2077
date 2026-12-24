using UnityEngine;

namespace NeonHorizon
{
    /// <summary>İlk oyunda ekranın üstünde sırayla çıkan kısa görevler. Yapınca geçer; yapılmazsa 45 saniye sonra kendisi geçer. Bitince bir daha çıkmaz.</summary>
    public class NHOgretici : MonoBehaviour
    {
        private NHPlayer pl; private NHHud hud; private NHMap map; private int adim; private float t, yol, tamam; private Vector3 son; private GUIStyle st;
        private static readonly string[] Bas = { "Biraz yürü", "Koş", "Eğil", "Biriyle konuş", "Bir araca bin", "Haritada hedef seç", "Telefonuna bak", "Gelişimine bak", "Bir iş al" };
        private static readonly string[] Ne = { "W A S D ile yürü, fareyle etrafa bak", "Yürürken Shift basılı tut", "X tuşuna bas. Koşarken basarsan kayarsın", "Birinin yanına git, C tuşuna bas", "Motorun ya da arabanın yanında E tuşuna bas", "M ile haritayı aç, bir yere sağ tıkla", "P tuşuna bas", "K tuşuna bas. Yaptıkça gelişirsin", "J tuşuna bas. Yayayken kurye, arabada yarış" };
        public static int Adet => Bas.Length; public int Adim => adim;
        public static NHOgretici Kur(Transform kok, NHPlayer p, NHHud h, NHMap m) { NHOgretici o = new GameObject("Ogretici").AddComponent<NHOgretici>(); o.transform.SetParent(kok, false); o.pl = p; o.hud = h; o.map = m; o.son = p.WorldPos; return o; }
        private bool Oldu(float dt)
        {
            switch (adim)
            {
                case 0: { Vector3 d = pl.WorldPos - son; d.y = 0; son = pl.WorldPos; if (d.magnitude < 3) yol += d.magnitude; return yol > 6; }
                case 1: if (pl.Vehicle == null && NHInput.Held(NHKey.Shift) && pl.SpeedKmh > 12) yol += dt; return yol > 1.2f;
                case 2: return NHInput.Down(NHKey.X); case 3: return pl.social != null && pl.social.Open; case 4: return pl.Vehicle != null; case 5: return map.HasTarget; case 6: return NHTelefon.Acik; case 7: return NHInput.Down(NHKey.K); default: return NHInput.Down(NHKey.J);
            }
        }
        /// <summary>Eğitim bittiyse false döner.</summary>
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHOgretici");
        public bool Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (adim >= Bas.Length) return false; if (tamam > 0) { if ((tamam -= dt) <= 0) Gec(); return true; } if (Time.timeScale > 0 && !(pl.social != null && pl.social.Open)) t += dt;
            if (Oldu(dt)) { tamam = 1.1f; NHAudio.Play(NHAudio.Sfx.Click); } else if (t > 45) Gec(); return true;
        }
        private void Gec() { tamam = 0; t = yol = 0; son = pl.WorldPos; if (++adim < Bas.Length) return; NHSave.Egitim = true; NHSave.Earn(2500); NHHud.Toast("Artık İstanbul senin. Harçlık: 2.500 TL"); }
        private void OnGUI()
        {
            if (adim >= Bas.Length || hud == null || !hud.done || hud.hidden || hud.MapOpen || NHTelefon.Acik || NHLootSystem.Open || NHSiberSistem.Acik || pl.social != null && pl.social.Open || Event.current.type != EventType.Repaint) return;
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
