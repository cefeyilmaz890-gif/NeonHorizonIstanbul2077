using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Yol tarifi: gerçek yol ağında A*. Tek yönün tersi serbest ama pahalı (yaya da kullanabilsin).</summary>
    public static class NHNav
    {
        public static bool Ready; private static readonly float[] Cost = { .5f, .8f, .9f, 1f, 1.25f, 2f, 2.2f };
        public static void Build() => Ready = true;
        private static float W(NHWorld.Edge e, bool rev) => Cost[e.cls] * (rev && e.one ? 4f : 1f) * (NHPazar.Var(e) ? 12f : 1f);

        public static List<Vector2> Route(Vector2 from, Vector2 to)
        {
            List<Vector2> o = new List<Vector2>(); if (!Ready) return o; NHWorld.Edge A = Find(from, out float sa), B = Find(to, out float sb); if (A == null || B == null) return o; o.Add(from);
            if (A == B) { Trace(o, A, sa, sb); o.Add(to); return o; }
            int n = NHWorld.Nodes.Length; float[] g = new float[n]; int[] via = new int[n]; for (int i = 0; i < n; i++) { g[i] = 1e12f; via[i] = -1; } List<KeyValuePair<float, int>> h = new List<KeyValuePair<float, int>>(); float H(int k) => Vector2.Distance(new Vector2(NHWorld.Nodes[k].x, NHWorld.Nodes[k].z), to) * .5f;
            void Seed(int k, float c) { if (c < g[k]) { g[k] = c; via[k] = -2; Push(h, c + H(k), k); } } Seed(A.b, (A.len - sa) * W(A, false)); Seed(A.a, sa * W(A, true)); float best = 1e12f; int end = -1;
            while (h.Count > 0)
            {
                KeyValuePair<float, int> c = Pop(h); int u = c.Value; if (c.Key >= best) break; if (c.Key > g[u] + H(u) + .01f) continue;
                if (u == B.a && g[u] + sb * W(B, false) < best) { best = g[u] + sb * W(B, false); end = u; } if (u == B.b && g[u] + (B.len - sb) * W(B, true) < best) { best = g[u] + (B.len - sb) * W(B, true); end = u; }
                foreach (int i in NHWorld.NodeEdges[u]) { NHWorld.Edge e = NHWorld.Edges[i]; int v = e.Other(u); float ng = g[u] + e.len * W(e, e.a != u) + 3f; if (ng < g[v]) { g[v] = ng; via[v] = i; Push(h, ng + H(v), v); } }
            }
            if (end < 0) { o.Add(to); return o; }
            List<int> es = new List<int>(); int w = end; while (via[w] >= 0) { es.Add(via[w]); w = NHWorld.Edges[via[w]].Other(w); } es.Reverse(); Trace(o, A, sa, w == A.b ? A.len : 0); int at = w; foreach (int i in es) { NHWorld.Edge e = NHWorld.Edges[i]; Trace(o, e, e.a == at ? 0 : e.len, e.a == at ? e.len : 0); at = e.Other(at); } Trace(o, B, at == B.a ? 0 : B.len, sb); o.Add(to); return o;
        }
        private static NHWorld.Edge Find(Vector2 p, out float s) { NHWorld.Edge e = NHWorld.Nearest(p.x, p.y, 60, 0x7F, out _, out s); return e ?? NHWorld.Nearest(p.x, p.y, 1500, 0x7F, out _, out s); }
        private static void Trace(List<Vector2> o, NHWorld.Edge e, float s0, float s1)
        {
            void Add(Vector3 p) { Vector2 q = new Vector2(p.x, p.z); if (o.Count == 0 || (o[o.Count - 1] - q).sqrMagnitude > 1f) o.Add(q); } Add(e.At(s0, out _)); if (s1 > s0) { for (int k = 0; k < e.p.Length; k++) if (e.s[k] > s0 && e.s[k] < s1) Add(e.p[k]); } else for (int k = e.p.Length - 1; k >= 0; k--) if (e.s[k] < s0 && e.s[k] > s1) Add(e.p[k]); Add(e.At(s1, out _));
        }
        private static void Push(List<KeyValuePair<float, int>> h, float k, int v) { h.Add(new KeyValuePair<float, int>(k, v)); int i = h.Count - 1; while (i > 0) { int p = (i - 1) / 2; if (h[p].Key <= h[i].Key) break; KeyValuePair<float, int> t = h[p]; h[p] = h[i]; h[i] = t; i = p; } }
        private static KeyValuePair<float, int> Pop(List<KeyValuePair<float, int>> h) { KeyValuePair<float, int> r = h[0]; h[0] = h[h.Count - 1]; h.RemoveAt(h.Count - 1); int i = 0; while (true) { int l = i * 2 + 1, m = i; if (l < h.Count && h[l].Key < h[m].Key) m = l; if (l + 1 < h.Count && h[l + 1].Key < h[m].Key) m = l + 1; if (m == i) break; KeyValuePair<float, int> t = h[m]; h[m] = h[i]; h[i] = t; i = m; } return r; }
        public static float Length(List<Vector2> r) { float l = 0; for (int i = 1; i < r.Count; i++) l += Vector2.Distance(r[i - 1], r[i]); return l; }
    }
}
