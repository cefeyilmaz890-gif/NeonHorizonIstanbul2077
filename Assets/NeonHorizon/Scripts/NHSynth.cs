using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Bütün sesler ve müzik kodla sentezlenir; dosya ve telif yok. Arka plan thread'inde çalışır.</summary>
    public static class NHSynth
    {
        public const int SR = 44100; private const float Tau = 6.2831853f;
        private static float Mid(int n) => 440f * Mathf.Pow(2f, (n - 69) / 12f);
        private static void Norm(float[] a, float peak) { float m = 1e-6f; foreach (float v in a) m = Mathf.Max(m, Mathf.Abs(v)); m = peak / m; for (int i = 0; i < a.Length; i++) a[i] *= m; }
        /// <summary>Gürültü döngüsü: iki kutuplu alçak + yüksek geçiren, uçları çapraz geçişli (dikiş duyulmaz).</summary>
        private static float[] Noise(float sec, float lp, float hp, int seed, System.Func<float, float> env = null)
        {
            int n = (int)(sec * SR), x = SR / 2; float[] t = new float[n + x]; NHRng r = new NHRng(seed); float a = 0, b = 0, h = 0, kl = 1 - Mathf.Exp(-Tau * lp / SR), kh = 1 - Mathf.Exp(-Tau * hp / SR); for (int i = 0; i < t.Length; i++) { float w = r.Value * 2 - 1; a += (w - a) * kl; b += (a - b) * kl; h += (b - h) * kh; t[i] = b - h; }
            float[] o = new float[n]; for (int i = 0; i < n; i++) { float v = t[i]; if (i < x) { float k = i / (float)x; v = v * Mathf.Sqrt(k) + t[n + i] * Mathf.Sqrt(1 - k); } o[i] = v * (env != null ? env(i / (float)n) : 1f); } Norm(o, .8f); return o;
        }
        public static float[] Rain() { float[] a = Noise(6, 5200, 500, 1), b = Noise(6, 900, 90, 2); NHRng r = new NHRng(3); for (int i = 0; i < a.Length; i++) a[i] = a[i] * .55f + b[i] * .35f; for (int k = 0; k < 420; k++) { int s = r.Int(0, a.Length); float f = r.Range(900, 3400), g = r.Range(.04f, .22f); for (int i = 0; i < 700; i++) a[(s + i) % a.Length] += Mathf.Sin(i * Tau * f / SR) * g * Mathf.Exp(-i / 110f); } Norm(a, .7f); return a; }
        public static float[] Sea() => Noise(12, 700, 60, 4, t => .45f + .55f * Mathf.Pow(.5f + .5f * Mathf.Sin(t * Tau * 2f), 1.6f));
        public static float[] City()
        {
            float[] a = Noise(16, 210, 35, 5), b = Noise(16, 1500, 400, 6); NHRng r = new NHRng(8); for (int i = 0; i < a.Length; i++) a[i] = a[i] * .9f + b[i] * .05f; for (int k = 0; k < 7; k++) { int s = r.Int(0, a.Length); float f = r.Range(300, 460), g = r.Range(.012f, .035f); int L = (int)(r.Range(.15f, .6f) * SR); for (int i = 0; i < L; i++) { float e = Mathf.Min(1, Mathf.Min(i, L - i) / 900f), p = i * Tau / SR; a[(s + i) % a.Length] += (Mathf.Sin(p * f) + Mathf.Sin(p * f * 1.26f) + .4f * Mathf.Sin(p * f * 2)) * g * e; } } Norm(a, .7f); return a;
        }
        /// <summary>1 saniyelik motor döngüsü; tam sayı frekanslar sayesinde kusursuz döner.</summary>
        public static float[] Engine(int baseHz, float rough, float bright)
        {
            float[] a = new float[SR]; float[] nz = Noise(1, 1800, 120, baseHz); for (int h = 1; h <= 26; h++) { float g = Mathf.Pow(h, -bright) * (h % 2 == 0 ? 1f : .72f), ph = h * h * .7f; for (int i = 0; i < SR; i++) a[i] += g * Mathf.Sin(Tau * baseHz * h * i / SR + ph + .35f * Mathf.Sin(Tau * (baseHz / 2) * i / SR)); } for (int i = 0; i < SR; i++) { float am = .78f + .22f * Mathf.Sin(Tau * (baseHz / 2) * i / SR); a[i] = (float)System.Math.Tanh(a[i] * .55f) * am + nz[i] * rough; } Norm(a, .75f); return a;
        }
        public static float[] Skid() { float[] a = Noise(1, 3800, 900, 12); for (int i = 0; i < a.Length; i++) { float p = i * Tau / SR; a[i] = a[i] * .5f + (Mathf.Sin(p * 1150 + 2.5f * Mathf.Sin(p * 37)) + .6f * Mathf.Sin(p * 1720 + 2f * Mathf.Sin(p * 53))) * .18f; } Norm(a, .6f); return a; }
        private static float[] Burst(float sec, System.Func<float, NHRng, float> f, float peak, int seed) { int n = (int)(sec * SR); float[] a = new float[n]; NHRng r = new NHRng(seed); for (int i = 0; i < n; i++) { r.Value.GetHashCode(); a[i] = f(i / (float)SR, new NHRng(seed + i)) * Mathf.Min(1f, (n - i) / 400f); } Norm(a, peak); return a; }
        public static float[] Step(int v) { float[] a = Noise(.6f, 1100 + v * 260, 160, 30 + v); int n = (int)(.13f * SR); float[] o = new float[n]; for (int i = 0; i < n; i++) { float t = i / (float)SR; o[i] = a[i] * Mathf.Exp(-t * 48) * Mathf.Min(1, i / 60f) + a[i + 5000] * .45f * Mathf.Exp(-Mathf.Abs(t - .055f) * 90); } Norm(o, .55f); return o; }
        /// <summary>4 saniyelik inip çıkan siren; başı ve sonu birleşir.</summary>
        public static float[] Siren() { int n = SR * 4; float[] a = new float[n]; float p = 0, lp = 0; for (int i = 0; i < n; i++) { float t = i / (float)SR, f = 820 - 330 * Mathf.Cos(Tau * t / 2f); p += f / SR; float v = Mathf.Sin(Tau * p) + .45f * Mathf.Sin(Tau * p * 2) + .3f * Mathf.Sin(Tau * p * 3); lp += (v - lp) * .5f; a[i] = lp; } Norm(a, .6f); return a; }
        /// <summary>Kedi: tizleşip pesleşen, genizden gelen kısa ses.</summary>
        public static float[] Miyav() { int n = (int)(SR * .62f); float[] a = new float[n]; float p = 0; for (int i = 0; i < n; i++) { float t = i / (float)n, f = t < .3f ? Mathf.Lerp(520, 860, t / .3f) : Mathf.Lerp(860, 470, (t - .3f) / .7f), ag = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.15f)); p += (f + 9 * Mathf.Sin(t * 60)) / SR; float v = 0; for (int h = 1; h < 8; h++) { float k = f * h; v += Mathf.Sin(Tau * p * h) * (Mathf.Exp(-Mathf.Abs(k - Mathf.Lerp(900, 1500, ag)) / 650) + .12f / h); } a[i] = v * Mathf.Min(1, t * 14) * Mathf.Pow(1 - t, .7f); } Norm(a, .6f); return a; }
        /// <summary>Vapur düdüğü: iki kalın boru, yavaş açılıp kapanır.</summary>
        public static float[] Vapur() { int n = (int)(SR * 2.6f); float[] a = new float[n]; for (int i = 0; i < n; i++) { float t = i / (float)SR, z = Mathf.Min(1, Mathf.Min(t * 4, (2.6f - t) * 2.2f)), f = 1 + .012f * Mathf.Sin(Tau * 5 * t) - .03f * Mathf.Exp(-t * 6), v = 0; for (int h = 1; h < 7; h++) v += (Mathf.Sin(Tau * 98 * f * h * t) + .8f * Mathf.Sin(Tau * 147 * h * t + h)) / (h * 1.3f); a[i] = v * z; } Norm(a, .7f); return a; }
        /// <summary>İnce belli bardakta çay kaşığı.</summary>
        public static float[] Kasik() { int n = (int)(SR * 1.5f); float[] a = new float[n]; for (int k = 0; k < 6; k++) { float b = .05f + k * .19f + (k % 2) * .03f, f = 2900 + (k * 7 % 5) * 130; for (int i = (int)(b * SR); i < n; i++) { float t = i / (float)SR - b; if (t > .5f) break; a[i] += (Mathf.Sin(Tau * f * t) + .55f * Mathf.Sin(Tau * f * 2.31f * t) + .3f * Mathf.Sin(Tau * f * 3.7f * t)) * Mathf.Exp(-t * 16); } } Norm(a, .5f); return a; }
        /// <summary>Uzaktan köpek: iki kısa havlama.</summary>
        public static float[] Hav() { int n = (int)(SR * .8f); float[] a = new float[n], g = Noise(.8f, 1800, 300, 37); foreach (float b in new[] { 0f, .36f }) { float p = 0; for (int i = (int)(b * SR); i < n; i++) { float t = Mathf.Max(0, (i / (float)SR - b) / .19f); if (t > 1) break; float f = Mathf.Lerp(330, 190, t), z = Mathf.Sin(Mathf.PI * Mathf.Pow(t, .55f)), v = 0; p += f / SR; for (int h = 1; h < 9; h++) v += Mathf.Sin(Tau * p * h) * (Mathf.Exp(-Mathf.Abs(f * h - 850) / 500) + .1f / h); a[i] += (v + g[Mathf.Min(i, g.Length - 1)] * .9f) * z; } } Norm(a, .6f); return a; }
        public static float[] Mir() { float[] a = Noise(2.4f, 420, 60, 71); for (int i = 0; i < a.Length; i++) { float t = i / (float)SR, s = .5f + .5f * Mathf.Sin(Tau * 25 * t); a[i] *= s * s * (.6f + .4f * Mathf.Sin(Tau * .8f * t)) * Mathf.Min(1, Mathf.Min(t, 2.4f - t) * 5); } Norm(a, .7f); return a; }
        /// <summary>Martı: arka arkaya üç dört çığlık.</summary>
        public static float[] Marti() { int n = (int)(SR * 1.9f); float[] a = new float[n]; float p = 0; for (int i = 0; i < n; i++) { float t = i / (float)SR, q = t / .44f; int k = (int)q; float u = q - k; if (k > 3) break; float f = (u < .25f ? Mathf.Lerp(1050, 1950, u / .25f) : Mathf.Lerp(1950, 1150, (u - .25f) / .75f)) * (1 - k * .04f); p += f / SR; float v = Mathf.Sin(Tau * p) + .5f * Mathf.Sin(Tau * p * 2) + .28f * Mathf.Sin(Tau * p * 3); a[i] = v * Mathf.Clamp01(u * 14) * Mathf.Clamp01((.8f - u) * 5) * (1 - k * .17f); } Norm(a, .55f); return a; }
        public static float[] Click() => Burst(.09f, (t, r) => Mathf.Sin(Tau * (1500 - t * 4000) * t) * Mathf.Exp(-t * 60), .4f, 1);
        public static float[] Arrive() => Burst(.9f, (t, r) => { float o = 0; int[] n = { 76, 81, 88 }; for (int k = 0; k < 3; k++) { float u = t - k * .1f; if (u > 0) o += Mathf.Sin(Tau * Mid(n[k]) * u) * Mathf.Exp(-u * 6) * Mathf.Min(1, u * 300); } return o; }, .5f, 1);
        public static float[] Door() => Burst(.3f, (t, r) => Mathf.Sin(Tau * (95 - 90 * t) * t) * Mathf.Exp(-t * 22) + (r.Value - .5f) * Mathf.Exp(-t * 60) + (t > .09f ? (r.Value - .5f) * .7f * Mathf.Exp(-(t - .09f) * 80) : 0), .7f, 5);
        public static float[] Crash() => Burst(.8f, (t, r) => (r.Value - .5f) * 1.6f * Mathf.Exp(-t * 11) + Mathf.Sin(Tau * (70 - 40 * t) * t) * Mathf.Exp(-t * 14) * 1.2f + (Mathf.Sin(Tau * 1130 * t) + Mathf.Sin(Tau * 1789 * t)) * .16f * Mathf.Exp(-t * 7), .85f, 9);
        public static float[] Splash() { float[] a = Noise(1.2f, 2400, 200, 44); for (int i = 0; i < a.Length; i++) { float t = i / (float)SR; a[i] *= Mathf.Min(1, t * 30) * Mathf.Exp(-t * 4.5f); } Norm(a, .7f); return a; }
        public static float[] Shot() => Burst(.32f, (t, r) => (r.Value - .5f) * 2f * Mathf.Exp(-t * 26) + Mathf.Sin(Tau * (150 - 260 * t) * t) * Mathf.Exp(-t * 18), .8f, 21);
        /// <summary>Telsiz mandalı: bip, bant geçiren cızırtı, kapanış tıkı.</summary>
        public static float[] Telsiz() { float a = 0, b = 0; return Burst(.42f, (t, r) => { float n = r.Value * 2 - 1; a += (n - a) * .45f; b += (a - b) * .12f; float bip = t < .07f ? Mathf.Sin(Tau * 1320 * t) * .5f : 0, hs = (a - b) * (t < .07f ? .25f : Mathf.Lerp(.9f, .3f, (t - .07f) / .3f)), son = t > .385f ? Mathf.Sin(Tau * 880 * t) * .35f : 0; return (bip + hs + son) * Mathf.Min(1, (.42f - t) * 60); }, .5f, 1); }
        public static float[] Horn() => Burst(.55f, (t, r) => { float e = Mathf.Min(1, Mathf.Min(t, .55f - t) * 60), o = 0; for (int h = 1; h < 7; h++) o += (Mathf.Sin(Tau * 392 * h * t) + Mathf.Sin(Tau * 494 * h * t)) / h; return o * e; }, .55f, 1);

        // ------------------------------------------------------------ MÜZİK (stereo, döngüsel)
        public static readonly string[] Titles = { "Boğaz Gecesi", "Kalamış 2077", "Çamlıca Sinyali" };
        public static float[] Music(int track)
        {
            float bpm = track == 0 ? 92 : track == 1 ? 112 : 78; int[][] prog = track == 0 ? new[] { new[] { 45, 0, 3, 7 }, new[] { 41, 0, 4, 7 }, new[] { 48, 0, 4, 7 }, new[] { 43, 0, 4, 7 } } : track == 1 ? new[] { new[] { 42, 0, 3, 7 }, new[] { 38, 0, 4, 7 }, new[] { 45, 0, 4, 7 }, new[] { 40, 0, 4, 7 } } : new[] { new[] { 38, 0, 3, 7 }, new[] { 46, 0, 4, 7 }, new[] { 43, 0, 3, 7 }, new[] { 45, 0, 4, 7 } };
            const int Bars = 32; float beat = 60f / bpm; int bar = (int)(beat * 4 * SR), n = bar * Bars; float[] L = new float[n], R = new float[n], sL = new float[n], sR = new float[n]; NHRng r = new NHRng(track * 17 + 5); int six = bar / 16;
            for (int b = 0; b < Bars; b++)
            {
                int[] c = prog[b / 2 % 4]; int root = c[0], t0 = b * bar, sec = b / 8; bool drums = track == 2 ? sec > 0 : sec != 0 || b >= 4, lead = sec == 1 || sec == 3, brk = sec == 2 && b % 8 < 4;
                if (b % 2 == 0) for (int k = 1; k < 4; k++) Pad(sL, sR, t0, bar * 2, Mid(root + 12 + c[k]), .075f, k); for (int s = 0; s < 16; s++)
                {
                    int t = t0 + s * six; if (!brk && (track == 2 ? s % 4 == 0 : s % 2 == 0)) Bass(L, R, t, (int)(six * (track == 2 ? 3.4f : 1.75f)), Mid(root - 12 + (s % 8 == 6 && track == 1 ? 12 : 0)), .20f); int a = c[1 + (s * (track == 1 ? 5 : 3) + b) % 3] + (s / 4 % 2) * 12; if (track != 2 || s % 2 == 0) Pluck(sL, sR, t, Mid(root + 24 + a), brk ? .16f : .11f, s % 2 == 0 ? .25f : .75f); if (!drums || brk) continue;
                    if (s % 4 == 0 && (track == 1 || s % 8 == 0) || track == 0 && s == 10) Kick(L, R, t, .46f); if (s == 4 || s == 12) Snare(sL, sR, L, R, t, .36f, ref r); if (s % 2 == 0 || track == 1 && r.Chance(.4f)) Hat(L, R, t, s % 4 == 2 ? .17f : .10f, s % 4 == 2 ? 900 : 380, ref r);
                }
                if (lead) { int[] sc = c[2] == 3 ? new[] { 0, 3, 5, 7, 10, 12 } : new[] { 0, 2, 4, 7, 9, 12 }; NHRng q = new NHRng(track * 100 + b % 4 * 7 + 3); int s = 0; while (s < 16) { int len = q.Chance(.35f) ? 6 : q.Chance(.5f) ? 4 : 2; if (s + len > 16) len = 16 - s; if (!q.Chance(.2f)) Lead(sL, sR, t0 + s * six, len * six, Mid(root + 24 + sc[q.Int(0, 6)]), .17f); s += len; } }
            }
            // Yankı + reverb (döngüsel) ve kick'e bağlı kısma
            int d1 = six * 3, d2 = six * 4; float[] eL = new float[n], eR = new float[n]; for (int pass = 0; pass < 2; pass++) for (int i = 0; i < n; i++) { eL[i] = sR[(i - d1 + n) % n] * .4f + eR[(i - d1 + n) % n] * .42f; eR[i] = sL[(i - d2 + n) % n] * .4f + eL[(i - d2 + n) % n] * .42f; }
            float[] vL = Verb(sL, eL, new[] { 1557, 1617, 1931, 2273 }), vR = Verb(sR, eR, new[] { 1601, 1789, 2003, 2411 }); float[] o = new float[n * 2]; for (int i = 0; i < n; i++) { float ph = (i % (six * 4)) / (float)(six * 4), duck = track == 1 ? Mathf.Lerp(.45f, 1f, Mathf.Clamp01(ph * 2.2f)) : Mathf.Lerp(.8f, 1f, ph); o[i * 2] = (float)System.Math.Tanh((L[i] + (sL[i] + eL[i] + vL[i] * .5f) * duck) * 1.25f); o[i * 2 + 1] = (float)System.Math.Tanh((R[i] + (sR[i] + eR[i] + vR[i] * .5f) * duck) * 1.25f); } float hl = 0, hr = 0; for (int i = 0; i < n; i++) { hl += (o[i * 2] - hl) * .004f; hr += (o[i * 2 + 1] - hr) * .004f; o[i * 2] -= hl; o[i * 2 + 1] -= hr; } Norm(o, .82f); return o;
        }
        /// <summary>Kovalamaca ve çatışma müziği. Aynı uzunlukta iki kat: 0 nabız (bas, zil, dip ses), 1 davul ve keskin ezgi. İkisi aynı anda döner, ses düzeyleri ayrı ayarlanır.</summary>
        public static float[] Gerilim(int kat)
        {
            const float bpm = 124; const int Bars = 16; int bar = (int)(240f / bpm * SR), n = bar * Bars, six = bar / 16; float[] L = new float[n], R = new float[n], sL = new float[n], sR = new float[n]; NHRng r = new NHRng(91 + kat * 7); int[] kok = { 38, 38, 41, 36 };
            for (int b = 0; b < Bars; b++)
            {
                int k0 = kok[b / 2 % 4], t0 = b * bar; bool dolgu = b % 8 == 7; if (kat == 0 && b % 2 == 0) { Pad(sL, sR, t0, bar * 2, Mid(k0 + 12), .06f, 1); Pad(sL, sR, t0, bar * 2, Mid(k0 + 19), .05f, 2); Pad(sL, sR, t0, bar * 2, Mid(k0 + 13 + b / 2 % 2), .03f, 3); }
                for (int s = 0; s < 16; s++)
                {
                    int t = t0 + s * six; if (kat == 0) { bool vur = s % 4 != 1; if (vur) Bass(L, R, t, (int)(six * .9f), Mid(k0 - 12 + (s == 6 || s == 14 ? 12 : s == 11 ? 1 : 0)), s % 4 == 0 ? .24f : .16f); Hat(L, R, t, s % 4 == 2 ? .13f : .06f, s % 4 == 2 ? 700 : 260, ref r); }
                    else { if (s % 4 == 0 || dolgu && s > 11 || s == 10 && b % 2 == 1) Kick(L, R, t, .5f); if (s == 4 || s == 12 || dolgu && s > 12) Snare(sL, sR, L, R, t, .34f, ref r); if (s % 8 == 0 || s == 3 || s == 6) Pluck(sL, sR, t, Mid(k0 + 24 + (s == 6 ? 3 : s == 3 ? 1 : 0)), .16f, .35f); if (b % 4 == 3 && s % 2 == 0) Pluck(sL, sR, t, Mid(k0 + 24 + s / 2), .1f, .65f); }
                }
            }
            int d1 = six * 3; float[] eL = new float[n], eR = new float[n]; for (int pass = 0; pass < 2; pass++) for (int i = 0; i < n; i++) { eL[i] = sR[(i - d1 + n) % n] * .32f + eR[(i - d1 + n) % n] * .35f; eR[i] = sL[(i - d1 + n) % n] * .32f + eL[(i - d1 + n) % n] * .35f; }
            float[] o = new float[n * 2]; for (int i = 0; i < n; i++) { float ph = i % (six * 4) / (six * 4f), duck = kat == 0 ? Mathf.Lerp(.55f, 1, Mathf.Clamp01(ph * 2)) : 1; o[i * 2] = (float)System.Math.Tanh((L[i] + (sL[i] + eL[i]) * duck) * 1.25f); o[i * 2 + 1] = (float)System.Math.Tanh((R[i] + (sR[i] + eR[i]) * duck) * 1.25f); } return o;
        }
        private static float[] Verb(float[] a, float[] b, int[] ds) { int n = a.Length; float[] o = new float[n]; foreach (int d in ds) { float[] q = new float[n]; float lp = 0; for (int pass = 0; pass < 2; pass++) for (int i = 0; i < n; i++) { lp += (q[(i - d + n) % n] - lp) * .45f; q[i] = (a[i] + b[i]) * .25f + lp * .84f; } for (int i = 0; i < n; i++) o[i] += q[i]; } return o; }
        private static float Saw(float p) { p -= Mathf.Floor(p); return p * 2 - 1; }
        private static void Pad(float[] L, float[] R, int t, int len, float f, float g, int k)
        {
            int n = L.Length, tail = SR / 2; float a = 0, b = 0, p1 = k * .3f, p2 = k * .7f, p3 = 0; float d1 = f * .994f / SR, d2 = f * 1.006f / SR, d3 = f * .5f / SR; for (int i = 0; i < len + tail; i++) { float e = Mathf.Min(1, i / (SR * .5f)) * (i > len ? 1 - (i - len) / (float)tail : 1), cut = .06f + .09f * Mathf.Sin(i * 3.14159f / len); p1 += d1; p2 += d2; p3 += d3; a += (Saw(p1) + .5f * Saw(p3) - a) * cut; b += (Saw(p2) + .5f * Saw(p3) - b) * cut; int j = (t + i) % n; L[j] += a * e * g; R[j] += b * e * g; }
        }
        private static void Bass(float[] L, float[] R, int t, int len, float f, float g) { int n = L.Length; float a = 0, b = 0, p = 0; for (int i = 0; i < len; i++) { float e = Mathf.Min(1, i / 90f) * Mathf.Min(1, (len - i) / 500f), c = .02f + .16f * Mathf.Exp(-i / 3500f); p += f / SR; a += (Saw(p) * .7f + Saw(p * 1.005f) * .4f - a) * c; b += (a - b) * c; float v = (b + .5f * Mathf.Sin(Tau * p)) * e * g; int j = (t + i) % n; L[j] += v; R[j] += v; } }
        private static void Pluck(float[] L, float[] R, int t, float f, float g, float pan) { int n = L.Length, len = SR / 3; float a = 0, p = 0; for (int i = 0; i < len; i++) { float e = Mathf.Min(1, i / 40f) * Mathf.Exp(-i / 4200f) * Mathf.Min(1, (len - i) / 400f), c = .09f + .4f * Mathf.Exp(-i / 1600f); p += f / SR; float w = p - Mathf.Floor(p) < .3f ? 1.4f : -.6f; a += (w - a) * c; int j = (t + i) % n; L[j] += a * e * g * (1 - pan) * 1.5f; R[j] += a * e * g * pan * 1.5f; } }
        private static void Lead(float[] L, float[] R, int t, int len, float f, float g) { int n = L.Length, tail = 5000; float a = 0, p = 0; for (int i = 0; i < len + tail; i++) { float e = Mathf.Min(1, i / 1100f) * (i > len ? 1 - (i - len) / (float)tail : 1), vib = 1 + .004f * Mathf.Sin(i * Tau * 5.2f / SR) * Mathf.Min(1, i / 12000f); p += f * vib / SR; a += (Saw(p) * .6f + Saw(p * 1.007f) * .6f - a) * .24f; int j = (t + i) % n; L[j] += a * e * g; R[j] += a * e * g; } }
        private static void Kick(float[] L, float[] R, int t, float g) { int n = L.Length; float p = 0; for (int i = 0; i < 13000; i++) { p += (46 + 120 * Mathf.Exp(-i / 900f)) / SR; float v = Mathf.Sin(Tau * p) * Mathf.Exp(-i / 4200f) * g * Mathf.Min(1, (13000 - i) / 500f); int j = (t + i) % n; L[j] += v; R[j] += v; } }
        private static void Snare(float[] sL, float[] sR, float[] L, float[] R, int t, float g, ref NHRng r) { int n = L.Length; float a = 0; for (int i = 0; i < 11000; i++) { float w = r.Value * 2 - 1; a += (w - a) * .55f; float v = (a * Mathf.Exp(-i / 2600f) + .5f * Mathf.Sin(Tau * 185 * i / SR) * Mathf.Exp(-i / 1500f)) * g * Mathf.Min(1, (11000 - i) / 500f); int j = (t + i) % n; L[j] += v * .7f; R[j] += v * .7f; sL[j] += v * .4f; sR[j] += v * .4f; } }
        private static void Hat(float[] L, float[] R, int t, float g, float dec, ref NHRng r) { int n = L.Length; float a = 0; int len = (int)(dec * 6); for (int i = 0; i < len; i++) { float w = r.Value * 2 - 1; a += (w - a) * .4f; float v = (w - a) * Mathf.Exp(-i / dec) * g; int j = (t + i) % n; L[j] += v; R[j] += v * .8f; } }
    }
}
