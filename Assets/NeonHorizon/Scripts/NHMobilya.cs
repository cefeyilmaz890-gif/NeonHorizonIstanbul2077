using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Hazır mobilya (Resources/NeonHorizon/Ic/Pre). Prefabın önü +Z'dir; dünya konumuyla saklanır, iç mekân ilk açıldığında kare kare yerleştirilir.</summary>
    public struct NHMob
    {
        public string ad; public Vector3 p; public float yaw, s; public bool carp;
        private static readonly Dictionary<string, GameObject> hazir = new Dictionary<string, GameObject>();
        public static GameObject Koy(NHMob m, Transform kok)
        {
            if (!hazir.TryGetValue(m.ad, out GameObject o) || o == null) hazir[m.ad] = o = Resources.Load<GameObject>("NeonHorizon/Ic/Pre/" + m.ad); if (o == null) { Debug.LogWarning("NEON HORIZON: mobilya yok " + m.ad); return null; }
            GameObject g = Object.Instantiate(o, m.p, Quaternion.Euler(0, m.yaw, 0), kok); g.transform.localScale = Vector3.one * m.s; if (!m.carp) g.GetComponent<BoxCollider>().enabled = false; return g;
        }
        /// <summary>Parlak mermer ve metalin gökyüzünü değil odayı yansıtması için tek seferlik yansıma.</summary>
        public static ReflectionProbe Yansima(Transform kok, Vector3 merkez, Quaternion yon, Vector3 boy)
        {
            ReflectionProbe r = new GameObject("Yansima").AddComponent<ReflectionProbe>(); r.transform.SetParent(kok, false); r.transform.SetPositionAndRotation(merkez, Quaternion.identity); r.mode = UnityEngine.Rendering.ReflectionProbeMode.Realtime; r.refreshMode = UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting; r.timeSlicingMode = UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.IndividualFaces; r.resolution = 128; r.hdr = true; r.importance = 5; r.nearClipPlane = .2f; r.farClipPlane = 60; r.clearFlags = UnityEngine.Rendering.ReflectionProbeClearFlags.SolidColor; r.backgroundColor = new Color(.05f, .05f, .06f);
            Vector3 e = yon * boy; r.size = new Vector3(Mathf.Abs((yon * new Vector3(boy.x, 0, 0)).x) + Mathf.Abs((yon * new Vector3(0, 0, boy.z)).x), boy.y, Mathf.Abs((yon * new Vector3(boy.x, 0, 0)).z) + Mathf.Abs((yon * new Vector3(0, 0, boy.z)).z)); r.boxProjection = false; r.intensity = .8f; return r;
        }
        public static IEnumerator Dose(List<NHMob> l, Transform kok, List<(Vector3 p, Quaternion q, Vector3 b)> yansi, int adim = 5)
        {
            for (int i = 0; i < l.Count; i++) { if (kok == null) yield break; Koy(l[i], kok); if (i % adim == adim - 1) yield return null; }
            foreach ((Vector3 p, Quaternion q, Vector3 b) y in yansi) { if (kok == null) yield break; ReflectionProbe r = Yansima(kok, y.p, y.q, y.b); yield return new WaitForSecondsRealtime(.4f); if (r != null) r.RenderProbe(); }
        }
    }
}
