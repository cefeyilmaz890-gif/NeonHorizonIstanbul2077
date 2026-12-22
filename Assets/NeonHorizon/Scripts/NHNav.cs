using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Yol tarifi: sokak ızgarası + ana yollar üzerinde A*.</summary>
    public static class NHNav
    {
        private static readonly List<Vector2> P = new List<Vector2>(); private static readonly List<List<KeyValuePair<int, float>>> E = new List<List<KeyValuePair<int, float>>>(); private static readonly Dictionary<long, List<int>> grid = new Dictionary<long, List<int>>(); public static bool Ready;
        private static long Key(float x, float z) => ((long)Mathf.FloorToInt(x / 100f) << 32) ^ (uint)Mathf.FloorToInt(z / 100f);
        private static int Add(Vector2 p) { P.Add(p); E.Add(new List<KeyValuePair<int, float>>()); long k = Key(p.x, p.y); if (!grid.TryGetValue(k, out List<int> l)) grid[k] = l = new List<int>(); l.Add(P.Count - 1); return P.Count - 1; }
        private static void Link(int a, int b, float f) { float d = Vector2.Distance(P[a], P[b]) * f; E[a].Add(new KeyValuePair<int, float>(b, d)); E[b].Add(new KeyValuePair<int, float>(a, d)); }

        public static void Build()
        {
            Ready = false; P.Clear(); E.Clear(); grid.Clear(); int M = NHWorld.Cells + 1; int[,] id = new int[M, M]; for (int j = 0; j < M; j++) for (int i = 0; i < M; i++) id[i, j] = -1; int Get(int i, int j) => id[i, j] >= 0 ? id[i, j] : id[i, j] = Add(NHWorld.Nodes[i, j]);
            for (int j = 0; j < M; j++) for (int i = 0; i < M; i++) { if (NHWorld.EdgeX[i, j]) Link(Get(i, j), Get(i + 1, j), 1.25f); if (NHWorld.EdgeZ[i, j]) Link(Get(i, j), Get(i, j + 1), 1.25f); }
            int streets = P.Count; List<int> own = new List<int>(); for (int i = 0; i < streets; i++) own.Add(-1);
            for (int r = 0; r < NHWorld.Roads.Length; r++) { NHWorld.Road R = NHWorld.Roads[r]; int prev = -1; for (int i = 0; i < R.p.Length; i += 3) { int k = i + 3 >= R.p.Length ? R.p.Length - 1 : i; int c = Add(new Vector2(R.p[k].x, R.p[k].z)); own.Add(r); if (prev >= 0) Link(prev, c, R.cls == 'H' ? .62f : .85f); prev = c; } }
            for (int a = streets; a < P.Count; a++) { NHWorld.Road R = NHWorld.Roads[own[a]]; if (R.bridge && Vector2.Distance(P[a], new Vector2(R.p[R.p.Length - 1].x, R.p[R.p.Length - 1].z)) > 5f) continue; Near(P[a], 70f, b => { if (b == a || own[b] == own[a] || own[b] >= 0 && (b < a || (P[b] - P[a]).sqrMagnitude > 45f * 45f)) return; Link(a, b, 1.6f); }); }
            Ready = true;
        }
        private static void Near(Vector2 p, float r, System.Action<int> f) { int n = Mathf.CeilToInt(r / 100f); for (int z = -n; z <= n; z++) for (int x = -n; x <= n; x++) if (grid.TryGetValue(Key(p.x + x * 100f, p.y + z * 100f), out List<int> l)) foreach (int k in l) if ((P[k] - p).sqrMagnitude < r * r) f(k); }
        private static int Closest(Vector2 p) { int b = -1; float d = 1e12f; for (int i = 0; i < P.Count; i++) { if (E[i].Count == 0) continue; float q = (P[i] - p).sqrMagnitude; if (q < d) { d = q; b = i; } } return b; }

        public static List<Vector2> Route(Vector2 from, Vector2 to)
        {
            List<Vector2> o = new List<Vector2>(); if (!Ready) return o; int s = Closest(from), t = Closest(to); if (s < 0 || t < 0) return o; float[] g = new float[P.Count]; int[] prev = new int[P.Count]; for (int i = 0; i < g.Length; i++) { g[i] = 1e12f; prev[i] = -1; } List<KeyValuePair<float, int>> h = new List<KeyValuePair<float, int>>(); g[s] = 0; Push(h, 0, s);
            while (h.Count > 0) { KeyValuePair<float, int> c = Pop(h); int u = c.Value; if (u == t) break; if (c.Key > g[u] + Vector2.Distance(P[u], P[t]) * .6f + .01f) continue; foreach (KeyValuePair<int, float> e in E[u]) { float ng = g[u] + e.Value; if (ng < g[e.Key]) { g[e.Key] = ng; prev[e.Key] = u; Push(h, ng + Vector2.Distance(P[e.Key], P[t]) * .6f, e.Key); } } }
            if (s != t && prev[t] < 0) { o.Add(from); o.Add(to); return o; } o.Add(to); for (int u = t; u >= 0; u = prev[u]) o.Add(P[u]); o.Add(from); o.Reverse();
            if (o.Count > 3 && Vector2.Dot(o[1] - o[0], o[2] - o[1]) < 0) o.RemoveAt(1); int L = o.Count; if (L > 3 && Vector2.Dot(o[L - 1] - o[L - 2], o[L - 2] - o[L - 3]) < 0) o.RemoveAt(L - 2); return o;
        }
        private static void Push(List<KeyValuePair<float, int>> h, float k, int v) { h.Add(new KeyValuePair<float, int>(k, v)); int i = h.Count - 1; while (i > 0) { int p = (i - 1) / 2; if (h[p].Key <= h[i].Key) break; KeyValuePair<float, int> t = h[p]; h[p] = h[i]; h[i] = t; i = p; } }
        private static KeyValuePair<float, int> Pop(List<KeyValuePair<float, int>> h) { KeyValuePair<float, int> r = h[0]; h[0] = h[h.Count - 1]; h.RemoveAt(h.Count - 1); int i = 0; while (true) { int l = i * 2 + 1, m = i; if (l < h.Count && h[l].Key < h[m].Key) m = l; if (l + 1 < h.Count && h[l + 1].Key < h[m].Key) m = l + 1; if (m == i) break; KeyValuePair<float, int> t = h[m]; h[m] = h[i]; h[i] = t; i = m; } return r; }
        public static float Length(List<Vector2> r) { float l = 0; for (int i = 1; i < r.Count; i++) l += Vector2.Distance(r[i - 1], r[i]); return l; }
    }
}
