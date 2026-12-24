using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Hazır sesler (Resources/NeonHorizon/Ses; foleykit ile üretildi, CC0): tek vuruşlar ve mekâna bağlı döngüler. Yakındaki en çok 6 döngü çalar.</summary>
    public class NHSes : MonoBehaviour
    {
        private class Dongu { public string ad; public Vector3 p; public float g, r; public AudioSource s; public Transform bag; public bool bagli; }
        private static NHSes me; private static readonly Dictionary<string, AudioClip> klip = new Dictionary<string, AudioClip>(); private static readonly List<Dongu> dongu = new List<Dongu>(); private AudioSource tek; private float t; private int acik;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { me = null; klip.Clear(); dongu.Clear(); }
        public static float Guc => NHSettings.Sfx * NHSettings.Master;
        public static AudioClip Al(string ad) { if (!klip.TryGetValue(ad, out AudioClip c)) klip[ad] = c = Resources.Load<AudioClip>("NeonHorizon/Ses/" + ad); return c; }
        private static NHSes Ben { get { if (me == null) { me = new GameObject("Sesler").AddComponent<NHSes>(); me.tek = me.gameObject.AddComponent<AudioSource>(); me.tek.playOnAwake = false; } return me; } }
        public static bool Cal(string ad, float g = 1, float perde = 1) { AudioClip c = Al(ad); if (c == null) return false; Ben.tek.pitch = perde; Ben.tek.PlayOneShot(c, g * Guc); return true; }
        /// <summary>Mekâna ses bağlar. bag verilirse o nesne yok olunca ses de kalkar.</summary>
        public static void Yer(string ad, Vector3 p, float g, float menzil, Transform bag = null) { _ = Ben; dongu.Add(new Dongu { ad = ad, p = p, g = g, r = menzil, bag = bag, bagli = bag != null }); if (me != null) me.t = 0; }
        public static int Calan => me == null ? 0 : me.acik;
        private void Update()
        {
            foreach (Dongu d in dongu) if (d.s != null) d.s.volume = Mathf.MoveTowards(d.s.volume, d.g * Guc, Time.unscaledDeltaTime);
            if ((t -= Time.unscaledDeltaTime) > 0) return; t = .4f; AudioListener l = Kulak(); if (l == null) return; Vector3 o = l.transform.position;
            for (int i = dongu.Count - 1; i >= 0; i--) { Dongu d = dongu[i]; if (d.bagli && d.bag == null) { if (d.s != null) { Destroy(d.s.gameObject); acik--; } dongu.RemoveAt(i); continue; } if (d.s != null && (d.p - o).sqrMagnitude > d.r * d.r * 1.3f) { Destroy(d.s.gameObject); d.s = null; acik--; } }
            while (acik < 6)
            {
                Dongu y = null; float en = 1; foreach (Dongu d in dongu) { if (d.s != null) continue; float u = (d.p - o).sqrMagnitude / (d.r * d.r); if (u < en) { en = u; y = d; } }
                if (y == null) break; AudioClip c = Al(y.ad); if (c == null) { dongu.Remove(y); continue; } GameObject g = new GameObject("Ses_" + y.ad); g.transform.SetParent(transform, false); g.transform.position = y.p; AudioSource s = g.AddComponent<AudioSource>(); s.clip = c; s.loop = true; s.spatialBlend = 1; s.rolloffMode = AudioRolloffMode.Linear; s.minDistance = 1; s.maxDistance = y.r; s.volume = 0; s.time = Random.value * c.length * .9f; s.Play(); y.s = s; acik++;
            }
        }
        private AudioListener kulak; private AudioListener Kulak() { if (kulak == null || !kulak.isActiveAndEnabled) kulak = FindAnyObjectByType<AudioListener>(); return kulak; }
    }
}
