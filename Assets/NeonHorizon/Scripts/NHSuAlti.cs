using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kamera su yüzeyinin altına inince: mavi yeşil sis, kısık ses, yükselen kabarcıklar. Deniz ve havuzda çalışır; sudan çıkınca her şey eski hâline döner.</summary>
    [DefaultExecutionOrder(900)]
    public class NHSuAlti : MonoBehaviour
    {
        public static bool Altta { get; private set; } private NHPlayer pl; private float k; private AudioLowPassFilter alcak; private ParticleSystem kabarcik; private Light isik; private CameraClearFlags eskiF; private Color eskiB; private bool degisti; private Camera kam; private Mesh yuz; private GameObject yuzO; private Renderer ufuk; private readonly Vector3[] vs = new Vector3[25 * 25 + 4]; private readonly Color[] cs = new Color[25 * 25 + 4];
        public static void Kur(Transform t, NHPlayer p) { NHSuAlti s = new GameObject("Su_Alti").AddComponent<NHSuAlti>(); s.transform.SetParent(t, false); s.pl = p; Altta = false; }
        private void LateUpdate()
        {
            if (pl == null || pl.cam == null || !NHWorld.Ready) return; Camera c = pl.cam; Vector3 p = c.transform.position; bool alt = false; float hy = float.NaN; if (c.enabled && !NHOda.Icerde) { if (NHHavuz.Su(p, out float hs)) { alt = p.y < hs - .04f; hy = hs; } else if (p.y < 1.5f && NHWorld.IsWater(p.x, p.z)) alt = p.y < NHTraffic.Wave(p.x, p.z, Time.time) - .05f; }
            Altta = alt; k = Mathf.MoveTowards(k, alt ? 1 : 0, Time.deltaTime * 6); if (alcak == null) { AudioListener al = c.GetComponent<AudioListener>(); if (al == null) al = FindAnyObjectByType<AudioListener>(); if (al != null) { alcak = al.gameObject.AddComponent<AudioLowPassFilter>(); alcak.enabled = false; } } if (alcak != null) { if (alcak.enabled != k > 0) alcak.enabled = k > 0; alcak.cutoffFrequency = Mathf.Lerp(16000, 620, k); }
            if (kabarcik == null && alt) KabarcikKur(); if (kabarcik != null) { ParticleSystem.EmissionModule em = kabarcik.emission; em.rateOverTime = alt ? 16 : 0; if (alt) kabarcik.transform.position = p + c.transform.forward * 1.6f + Vector3.down * .9f; } if (isik != null) { isik.enabled = alt; isik.transform.position = p + Vector3.up * 2; }
            if (alt && !degisti) { degisti = true; kam = c; eskiF = c.clearFlags; eskiB = c.backgroundColor; c.clearFlags = CameraClearFlags.SolidColor; if (ufuk == null) { GameObject u = GameObject.Find("Ufuk"); if (u != null) ufuk = u.GetComponent<Renderer>(); } if (ufuk != null) ufuk.enabled = false; } else if (degisti && (!alt || kam != c)) Geri(); if (yuzO != null && yuzO.activeSelf != alt) yuzO.SetActive(alt); if (k <= 0) return; float gun = 1 - NHAtmosphere.Night; RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, Color.Lerp(new Color(.01f, .05f, .075f), new Color(.0f, .3f, .4f), gun), k); RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, .12f, k); if (degisti) c.backgroundColor = RenderSettings.fogColor; if (alt) Yuzey(p, hy);
        }
        private void Geri() { degisti = false; if (ufuk != null) ufuk.enabled = true; if (kam != null) { kam.clearFlags = eskiF; kam.backgroundColor = eskiB; } }
        /// <summary>Su yüzeyinin alttan görünüşü: dalgayla oynayan, tepeden ışık alan 36 m'lik örtü; uzağı sisin renginde erir.</summary>
        private void Yuzey(Vector3 p, float hy)
        {
            if (yuzO == null) { yuz = new Mesh { name = "SuYuzu" }; yuz.MarkDynamic(); int[] t = new int[24 * 24 * 6 + 6]; int q = 0; for (int z = 0; z < 24; z++) for (int x = 0; x < 24; x++) { int a = z * 25 + x; t[q++] = a; t[q++] = a + 1; t[q++] = a + 25; t[q++] = a + 1; t[q++] = a + 26; t[q++] = a + 25; } foreach (int e in new[] { 0, 1, 2, 1, 3, 2 }) t[q++] = 625 + e; yuz.vertices = vs; yuz.colors = cs; yuz.triangles = t; yuzO = new GameObject("Su_Yuzu"); yuzO.transform.SetParent(transform, false); yuzO.AddComponent<MeshFilter>().sharedMesh = yuz; MeshRenderer r = yuzO.AddComponent<MeshRenderer>(); r.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { renderQueue = 3990 }; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
            float gun = 1 - NHAtmosphere.Night, T = Time.time; Color derin = RenderSettings.fogColor, acik = Color.Lerp(new Color(.05f, .16f, .2f), new Color(.3f, .72f, .78f), gun); for (int z = 0; z < 25; z++) for (int x = 0; x < 25; x++) { float u = (x - 12) / 12f, w = (z - 12) / 12f, kx = x == 0 || x == 24 ? 260 : 18, kz = z == 0 || z == 24 ? 260 : 18, X = p.x + u * Mathf.Abs(u) * kx, Z = p.z + w * Mathf.Abs(w) * kz, y = float.IsNaN(hy) ? NHTraffic.Wave(X, Z, T) - .05f : hy - .04f, d = new Vector2(X - p.x, Z - p.z).magnitude; int i = z * 25 + x; vs[i] = new Vector3(X, y, Z); float pir = Mathf.Pow(Mathf.PerlinNoise(X * .9f + T * .35f, Z * .9f - T * .28f), 2.2f) * 1.7f, yak = Mathf.Clamp01(1 - d / 15); Color c = Color.Lerp(derin, acik, yak * (.3f + pir)); c = c.linear; c.a = 1; cs[i] = c; }
            for (int z = 0; z < 25; z++) for (int x = 0; x < 25; x++) if (x == 0 || z == 0 || x == 24 || z == 24) { vs[z * 25 + x].y = p.y - 60; } Color dip = derin.linear; dip.a = 1; for (int e = 0; e < 4; e++) { vs[625 + e] = new Vector3(p.x + (e % 2 * 2 - 1) * 270, p.y - 58, p.z + (e / 2 * 2 - 1) * 270); cs[625 + e] = dip; }
            yuz.vertices = vs; yuz.colors = cs; yuz.RecalculateBounds();
        }
        private void KabarcikKur()
        {
            GameObject g = new GameObject("Kabarcik"); g.transform.SetParent(transform, false); kabarcik = g.AddComponent<ParticleSystem>(); kabarcik.Stop(); ParticleSystem.MainModule m = kabarcik.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.startLifetime = 2.4f; m.startSpeed = 0; m.startSize = new ParticleSystem.MinMaxCurve(.02f, .07f); m.gravityModifier = -.05f; m.maxParticles = 90; m.startColor = new Color(.75f, .95f, 1, .4f); ParticleSystem.ShapeModule s = kabarcik.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(2.6f, .3f, 2.6f); ParticleSystemRenderer r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = NHMaterials.Get(NHMat.Glow); ParticleSystem.NoiseModule n = kabarcik.noise; n.enabled = true; n.strength = .12f; n.frequency = .9f; kabarcik.Play(); isik = new GameObject("Su_Isigi").AddComponent<Light>(); isik.transform.SetParent(transform, false); isik.type = LightType.Point; isik.color = new Color(.35f, .85f, .95f); isik.range = 9; isik.intensity = 1.1f;
        }
        private void OnDestroy() { Altta = false; if (degisti) Geri(); if (yuz != null) Destroy(yuz); if (alcak != null) Destroy(alcak); }
    }
}
