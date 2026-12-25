using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Mixamo iskeletli karakter (Ceyhun, Kerem, Lara). NHHumanoid ile aynı komutları alır, Animator ile oynatır.</summary>
    public class NHRig : NHHumanoid
    {
        public Animator anim; public bool aim, npc; public float hipK = 1; /// <summary>0 ayakta, 1 eğik.</summary>
        [System.NonSerialized] public float low, slide; private Vector3 lowLast; private Vector3 hipLast; private float seed;
        private Transform hips, spine, upL, upR, foL, foR, haL, haR, thL, thR, shL, shR, ftL, ftR, hd; private int mode; private float sitT; private Vector3 look; private float lookW;
        private static readonly int Speed = Animator.StringToHash("Speed"), Rate = Animator.StringToHash("Rate"), Air = Animator.StringToHash("Air"), Dance = Animator.StringToHash("Dance");

        public static NHRig Make(string who, Transform parent)
        {
            GameObject p = Resources.Load<GameObject>("NeonHorizon/Chr_" + who); if (p == null) return null;
            GameObject g = Instantiate(p, parent, false); g.name = who; return g.GetComponent<NHRig>();
        }
        private void Awake()
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
            {
                int i = t.name.LastIndexOf(':'); if (i < 0) continue;
                string kn = t.name.Substring(i + 1); for (int e = 0; e < 2; e++) for (int p = 0; p < 5; p++) if (kn.StartsWith(ElAd[e] + Parmak[p]) && kn.Length == ElAd[e].Length + Parmak[p].Length + 1 && kn[kn.Length - 1] is char no && no >= '1' && no <= '3') { parmak[e, p, no - '1'] = t; parmak0[e, p, no - '1'] = t.localRotation; }
                switch (kn)
                {
                    case "Hips": hips = t; break; case "Spine1": spine = t; break; case "Head": hd = t; break;
                    case "LeftArm": upL = t; break; case "RightArm": upR = t; break; case "LeftForeArm": foL = t; break; case "RightForeArm": foR = t; break; case "LeftHand": haL = t; break; case "RightHand": haR = t; break;
                    case "LeftUpLeg": thL = t; break; case "RightUpLeg": thR = t; break; case "LeftLeg": shL = t; break; case "RightLeg": shR = t; break; case "LeftFoot": ftL = t; break; case "RightFoot": ftR = t; break;
                }
            }
            seed = Random.value; if (npc && anim != null) anim.Update(seed * 3f);
            Transform H(string n, float x, float y) { Transform t = new GameObject(n).transform; t.SetParent(transform, false); t.localPosition = new Vector3(x, y, 0); return t; }
            torso = H("k_govde", 0, NHModels.Hip); head = H("k_bas", 0, NHModels.HeadY); armL = H("k_solkol", -.2f, NHModels.Shoulder); armR = H("k_sagkol", .2f, NHModels.Shoulder); legL = H("k_solbacak", -.09f, NHModels.Hip); legR = H("k_sagbacak", .09f, NHModels.Hip);
        }
        /// <summary>Kafayı bir noktaya çevirir (sohbette).</summary>
        public void LookAt(Vector3 p) { look = p; lookW = 1; }
        public void Ride() { mode = 5; yatis = 0; } [System.NonSerialized] public float yatis;
        /// <summary>Koltukta oturup direksiyon ya da dümen tutar.</summary>
        public void Dumen(bool ayakta = false) { mode = ayakta ? 14 : 13; sitT = 0; if (anim != null) { anim.SetFloat(Speed, 0); anim.SetBool(Air, false); anim.SetBool(Dance, false); } }
        private static readonly string[] Danslar = { "Swing", "DansMutlu", "Hiphop", "DansParti", "DansHafif", "Parti1", "DansIcki", "Parti2" }; private static int sonDansNo; private string ek; private float ekBit, sonDans = -9; private int dansNo = -1;
        /// <summary>Şu an oynayan ek hareket (yüzme, tekme, içme...); yoksa null.</summary>
        public string Hareket => ek != null && Time.time < ekBit ? ek : null;
        /// <summary>Ek hareketi sn saniye oynatır; her karede çağrılırsa sürer.</summary>
        public void Tut(string ad, float sn = .25f, float gecis = .2f, float bas = 0) { if (anim == null || !anim.isActiveAndEnabled) return; if (ek != ad) { anim.CrossFadeInFixedTime(ad, gecis, 0, bas); ek = ad; } ekBit = Time.time + sn; mode = 0; }
        /// <summary>Tek seferlik hareket; aynı hareket üst üste verilirse baştan başlar.</summary>
        public void Oyna(string ad, float sn, float gecis = .12f, float bas = 0) { ek = null; Tut(ad, sn, gecis, bas); }
        public void Birak() => ekBit = 0;
        /// <summary>Kalçanın dünyadaki yeri (yerde yatan kişinin nerede olduğu).</summary>
        public Vector3 Kalca => hips != null ? hips.position : transform.position;
        private bool EkSurer() { if (ek == null) return false; if (Time.time < ekBit) return true; ek = null; anim.CrossFadeInFixedTime("Yurume", .22f); return false; }
        /// <summary>Animasyonu bırakıp kemikleri fiziğe verir (çarpılma, vurulma, patlama).</summary>
        public void Limp(Vector3 push)
        {
            if (anim != null) { anim.Update(.01f); anim.enabled = false; } if (hipK != 1) hips.localPosition *= hipK; enabled = false; foreach (SkinnedMeshRenderer s in GetComponentsInChildren<SkinnedMeshRenderer>()) s.updateWhenOffscreen = true;
            Rigidbody B(Transform b, Transform c, float m, float r, Rigidbody to, float lim)
            {
                Rigidbody k = b.gameObject.AddComponent<Rigidbody>(); k.mass = m; k.interpolation = RigidbodyInterpolation.Interpolate; k.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative; k.maxDepenetrationVelocity = 3; k.angularDamping = .6f;
                Vector3 e = c == hd ? c.position - transform.up * .12f : c == b ? b.position + transform.up * .2f : c.position, d = e - b.position; GameObject g = new GameObject("kapsul") { layer = 2 }; CapsuleCollider q = g.AddComponent<CapsuleCollider>(); q.radius = r; q.height = d.magnitude + r; g.transform.SetPositionAndRotation(b.position + d * .5f, Quaternion.FromToRotation(Vector3.up, d)); g.transform.SetParent(b, true);
                if (to != null) { CharacterJoint j = b.gameObject.AddComponent<CharacterJoint>(); j.connectedBody = to; j.axis = b.InverseTransformDirection(transform.right); j.swingAxis = b.InverseTransformDirection(transform.forward); j.lowTwistLimit = new SoftJointLimit { limit = -lim }; j.highTwistLimit = new SoftJointLimit { limit = lim }; j.swing1Limit = new SoftJointLimit { limit = lim * .6f }; j.swing2Limit = new SoftJointLimit { limit = lim * .4f }; j.enableProjection = true; } return k;
            }
            Rigidbody g0 = B(hips, spine, 18, .13f, null, 0), g1 = B(spine, hd, 20, .14f, g0, 25); B(hd, hd, 5, .1f, g1, 35); Rigidbody x = B(upL, foL, 2.4f, .05f, g1, 80); B(foL, haL, 1.6f, .04f, x, 60); x = B(upR, foR, 2.4f, .05f, g1, 80); B(foR, haR, 1.6f, .04f, x, 60); x = B(thL, shL, 8, .075f, g0, 55); B(shL, ftL, 4, .055f, x, 50); x = B(thR, shR, 8, .075f, g0, 55); B(shR, ftR, 4, .055f, x, 50);
            g1.AddForce(push * 34, ForceMode.Impulse); g0.AddForce(push * 30, ForceMode.Impulse); g1.AddTorque(new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * 6, ForceMode.Impulse);
        }
        private static readonly string[] Ayakta = { null, "Bakin", "Mesaj", "Telefon", "Sohbet", "Bakin" }, Oturan = { null, "Otur1", "Otur2", "OturSohbet" }, Kulup = { "DansIcki", "DansHafif", "DansMutlu", "DansParti", "Parti1", "Parti2", "Parti3" };
        /// <summary>20 ve sonrası: belli bir iş yapan kişi.</summary>
        public const int Sarkici = 20, Asci = 21, Alkis = 22, Taraftar = 23, Gulme = 24; private static readonly string[] Isler = { "Sarkici", "Asci", "Alkis", "Taraftar", "Gulme" };
        private float bekle; private bool VarMi(string ad) => ad != null && anim != null && anim.isActiveAndEnabled && anim.HasState(0, Animator.StringToHash(ad));
        private bool Canli(string ad) { if (!VarMi(ad)) return false; Tut(ad, .5f, .35f, seed * 8); return true; }
        public override void Pose(int pose, float t)
        {
            mode = pose == 1 ? 1 : pose == 4 ? 4 : pose >= 6 && pose <= 9 ? pose : 0; sitT = t; if (anim == null) return;
            if (pose >= 20) { mode = 0; if (Canli(Isler[Mathf.Clamp(pose - 20, 0, Isler.Length - 1)])) return; }
            if (npc)
            {
                int k = (int)(seed * 97); if (pose == 0 && Canli(Ayakta[k % Ayakta.Length])) return; if (pose == 1 && Canli(Oturan[k % Oturan.Length])) { mode = 12; return; } if (pose == 4 && k % 5 < 2 && Canli("Kasa")) return; if (pose == 6 && Canli("Teslim")) return;
                if (pose == 2 && k % 10 < 7 && Canli(Kulup[k % Kulup.Length])) return;
            }
            if (pose == 2) { if (Time.time - sonDans > 1) { sonDansNo = (sonDansNo + (npc ? 1 : 3)) % Danslar.Length; dansNo = sonDansNo; } sonDans = Time.time; if (VarMi(Danslar[dansNo])) { Tut(Danslar[dansNo], .4f, .3f, npc ? seed * 3 : 0); return; } } else if (pose == 10) { Tut("Mekik", .4f, .3f, seed * 3); return; } else if (pose == 11) { Tut("Boks", .4f, .3f, seed * 2); return; } else if (pose == 13) { anim.SetFloat(Speed, 4.6f); anim.SetFloat(Rate, 1); anim.SetBool(Air, false); anim.SetBool(Dance, false); return; }
            if (EkSurer()) return; anim.SetFloat(Speed, 0); anim.SetFloat(Rate, 1); anim.SetBool(Air, false); anim.SetBool(Dance, pose == 2);
        }
        public override void Animate(float speed, bool grounded, float dt)
        {
            mode = 0; if (anim == null) return; if (npc) { if (speed > .05f) { if (bekle > 1.5f) Birak(); bekle = 0; } else if ((bekle += dt) > 1.5f && lookW <= 0) { if (!(ek != null && Time.time < ekBit && System.Array.IndexOf(Ayakta, ek) < 0) && Canli(Ayakta[(int)(seed * 97) % Ayakta.Length])) return; } }
            if (EkSurer()) return; if (npc) { bool yuru = speed > .1f && speed < 1.5f; anim.SetFloat(Speed, yuru ? 1.5f : Mathf.Min(speed, 5.6f), .15f, dt); anim.SetFloat(Rate, yuru ? speed / 1.5f : Mathf.Max(1f, speed / 5.6f)); return; } anim.SetBool(Dance, false); anim.SetBool(Air, !grounded); anim.SetFloat(Speed, Mathf.Min(speed, 5.6f), .1f, dt); anim.SetFloat(Rate, Mathf.Max(1f, speed / 5.6f));
        }
        private static void Dir(Transform b, Transform c, Vector3 d) { if (b != null && c != null) b.rotation = Quaternion.FromToRotation(c.position - b.position, d) * b.rotation; }
        /// <summary>Otururken baldırı, ayak zemine girmeyecek kadar öne uzatır (gövde koltuk için 42 cm aşağıdadır).</summary>
        private void Shin(Transform k, Transform a, Vector3 u, Vector3 f)
        {
            Dir(k, a, -u + f * .06f); Quaternion q = a.rotation; float s = transform.lossyScale.y, l = Vector3.Distance(k.position, a.position), c = Mathf.Clamp((Vector3.Dot(k.position - transform.position, u) - .51f * s) / Mathf.Max(l, .01f), .6f, .998f); Dir(k, a, f * Mathf.Sqrt(1 - c * c) - u * c); a.rotation = q;
        }
        /// <summary>Kalçayı indirir, ayakları yerinde tutup dizleri büker; oynayan yürüyüşün üstüne eklenir. Kaymada geriye yaslanıp bacağı uzatır.</summary>
        private void Crouch(Vector3 f, Vector3 u, Vector3 r)
        {
            if (hips.localPosition == lowLast) return; float k = low * low * (3 - 2 * low), s = slide, H = transform.lossyScale.y; Vector3 fl = ftL.position, fr = ftR.position; Quaternion ql = ftL.rotation, qr = ftR.rotation;
            hips.position += -u * (Mathf.Lerp(.34f, .62f, s) * k * H) - f * (Mathf.Lerp(.07f, .12f, s) * k * H); hips.rotation = Quaternion.AngleAxis(Mathf.Lerp(16, -22, s) * k, r) * hips.rotation;
            spine.rotation = Quaternion.AngleAxis(Mathf.Lerp(20, -8, s) * k, r) * spine.rotation; hd.rotation = Quaternion.AngleAxis(Mathf.Lerp(-30, 24, s) * k, r) * hd.rotation;
            Vector3 yer = transform.position; if (s > 0) { fl = Vector3.Lerp(fl, yer + (f * .72f + u * .12f - r * .08f) * H, s); fr = Vector3.Lerp(fr, yer + (f * .3f + u * .1f + r * .16f) * H, s); ql = Quaternion.Slerp(ql, Quaternion.AngleAxis(-38, r) * ql, s); }
            Leg(thL, shL, ftL, fl, f - r * .22f); Leg(thR, shR, ftR, fr, f + r * .22f); ftL.rotation = ql; ftR.rotation = qr;
            if (s > .01f) { Dir(upR, foR, Vector3.Slerp(foR.position - upR.position, -f * .55f - u + r * .5f, s)); Dir(foR, haR, Vector3.Slerp(haR.position - foR.position, -f * .5f - u * .6f + r * .2f, s)); Dir(upL, foL, Vector3.Slerp(foL.position - upL.position, f * .5f - u * .7f - r * .5f, s)); Dir(foL, haL, Vector3.Slerp(haL.position - foL.position, f + u * .2f, s)); } lowLast = hips.localPosition;
        }
        private static void Leg(Transform a, Transform b, Transform c, Vector3 t, Vector3 pole)
        {
            float l1 = Vector3.Distance(a.position, b.position), l2 = Vector3.Distance(b.position, c.position); Vector3 d = t - a.position; float n = Mathf.Clamp(d.magnitude, Mathf.Abs(l1 - l2) + .02f, l1 + l2 - .002f); d.Normalize(); t = a.position + d * n;
            float x = (l1 * l1 - l2 * l2 + n * n) / (2 * n), y = Mathf.Sqrt(Mathf.Max(0, l1 * l1 - x * x)); Vector3 p = Vector3.ProjectOnPlane(pole, d).normalized; Dir(a, b, d * x + p * y); Dir(b, c, t - b.position);
        }
        /// <summary>Binme ve inme: kalça, ayak ve eller dünya konumuna taşınır (NHCalma her kare verir). ikW 0 ise kapalı.</summary>
        /// <summary>Tavan sınırı: araç, iç tavan yüksekliği, tavan kenarının x'i, kalçanın inebileceği en alçak yer (hepsi araca göre). Null ise yok.</summary>
        [System.NonSerialized] public Transform ikArac; [System.NonSerialized] public float ikTavan, ikKenar, ikTaban; public float BasUstu => .2f * transform.lossyScale.y;
        public float ikW, ikEgil, ikElL, ikElR; public Vector3 ikKalca, ikAyakL, ikAyakR, ikL, ikR;
        /// <summary>Koltukta oturan ya da dışarı çekilen sürücü: kafası tavanı geçiyorsa bütün gövde iner (ayaklar tabanın altında görünmez).</summary>
        private void KoltukIndir()
        {
            Vector3 b = ikArac.InverseTransformPoint(hd.position); float w = Mathf.SmoothStep(0, 1, (ikKenar + .2f - Mathf.Abs(b.x)) / .2f), k = (b.y + BasUstu - ikTavan) * w; if (k > 0) hips.position -= ikArac.up * Mathf.Min(k, .95f);
        }
        /// <summary>Kafa tavanı geçmesin: önce kalça iner, yetmezse gövde öne eğilir.</summary>
        private void TavanSigdir(Vector3 r)
        {
            float Fark() { Vector3 b = ikArac.InverseTransformPoint(hd.position); float w = Mathf.SmoothStep(0, 1, (ikKenar + .2f - Mathf.Abs(b.x)) / .2f); return w <= 0 ? 0 : (b.y + BasUstu - ikTavan) * w; }
            float k = Fark(); if (k <= 0) return; float yer = ikArac.InverseTransformPoint(hips.position).y - ikTaban, in_ = Mathf.Clamp(k, 0, Mathf.Max(0, yer)); hips.position -= ikArac.up * in_; for (int i = 0; i < 24 && Fark() > .004f; i++) { spine.rotation = Quaternion.AngleAxis(3, r) * spine.rotation; hd.rotation = Quaternion.AngleAxis(-1.6f, r) * hd.rotation; }
        }
        private void Ik()
        {
            Vector3 f = transform.forward, u = transform.up, r = transform.right; Quaternion ql = ftL.rotation, qr = ftR.rotation; Vector3 al = Vector3.Lerp(ftL.position, ikAyakL, ikW), ar = Vector3.Lerp(ftR.position, ikAyakR, ikW); hips.position = Vector3.Lerp(hips.position, ikKalca, ikW);
            spine.rotation = Quaternion.AngleAxis(ikEgil * ikW, r) * spine.rotation; hd.rotation = Quaternion.AngleAxis(-ikEgil * .6f * ikW, r) * hd.rotation; if (ikArac != null) TavanSigdir(r); Leg(thL, shL, ftL, al, f + u * .35f - r * .2f); Leg(thR, shR, ftR, ar, f + u * .35f + r * .2f); ftL.rotation = ql; ftR.rotation = qr;
            if (ikElL > 0) Leg(upL, foL, haL, Vector3.Lerp(haL.position, ikL, ikElL * ikW), -u - r * .6f - f * .3f); if (ikElR > 0) Leg(upR, foR, haR, Vector3.Lerp(haR.position, ikR, ikElR * ikW), -u + r * .6f - f * .3f);
        }
        /// <summary>Birinci şahısta kafa çizilmez, gövde ve kollar görünür.</summary>
        [System.NonSerialized] public bool basGizli, uzun; [System.NonSerialized] public float nisan;
        private static readonly string[] Yonler = { null, "OnSag", "Sag", "GeriSag", "Geri", "GeriSol", "Sol", "OnSol" }; private string yonAd;
        /// <summary>Gövde nişan yönüne bakarken yana ve geriye adım: hıza göre yürüyüş ya da koşu.</summary>
        public void Yon(Vector3 v)
        {
            v.y = 0; float h = v.magnitude; if (h < .5f || Hareket != null && Hareket != yonAd) { YonBirak(); return; } Vector3 l = transform.InverseTransformDirection(v); int k = Mathf.RoundToInt(Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg / 45); k = (k + 8) % 8; if (k == 0) { YonBirak(); return; }
            bool kos = yonAd != null && yonAd[0] == 'K' ? h > 3f : h > 3.6f; string ad = (kos ? "Kos" : "Yuru") + Yonler[k]; if (!VarMi(ad)) return; float bas = 0; if (yonAd != null && yonAd != ad) bas = Mathf.Repeat(anim.GetCurrentAnimatorStateInfo(0).normalizedTime, 1) * (kos ? .5f : .7f); Tut(ad, .15f, .16f, bas); yonAd = ad; anim.SetFloat(Rate, Mathf.Clamp(h / (kos ? 4.6f : 2.25f), .5f, 1.7f));
        }
        public void Hiz(float k) { if (anim != null) anim.speed = k; }
        public void YonBirak() { if (yonAd == null) return; if (Hareket == yonAd) Birak(); yonAd = null; }
        private static readonly string[] ElAd = { "LeftHand", "RightHand" }, Parmak = { "Thumb", "Index", "Middle", "Ring", "Pinky" }; private readonly Transform[,,] parmak = new Transform[2, 5, 3]; private readonly Quaternion[,,] parmak0 = new Quaternion[2, 5, 3];
        /// <summary>Koşu hareketi parmaklara dokunmaz; sıfırlanmazsa bükme her karede üst üste biner.</summary>
        private void ParmakSifirla() { for (int e = 0; e < 2; e++) for (int q = 0; q < 5; q++) for (int k = 0; k < 3; k++) { Transform t = parmak[e, q, k]; if (t != null) t.localRotation = parmak0[e, q, k]; } }
        /// <summary>Eli verilen yöne ve avuç yönüne çevirir, parmakları kapatır (0 açık, 1 sıkı).</summary>
        private void El(int e, Vector3 yon, Vector3 avuc, float sik)
        {
            Transform h = e == 0 ? haL : haR, a = parmak[e, 1, 0], b = parmak[e, 4, 0]; if (h == null || a == null || b == null) return; Vector3 f0 = (a.position + b.position) * .5f - h.position, n0 = Vector3.Cross(a.position - h.position, b.position - h.position) * (e == 0 ? 1 : -1); if (f0.sqrMagnitude < 1e-8f || n0.sqrMagnitude < 1e-12f) return;
            avuc = Vector3.ProjectOnPlane(avuc, yon); h.rotation = Quaternion.LookRotation(yon, avuc) * Quaternion.Inverse(Quaternion.LookRotation(f0, n0)) * h.rotation; Vector3 av = avuc.normalized, eks = Vector3.Cross(yon, av).normalized;
            for (int p = 1; p < 5; p++) for (int k = 0; k < 3; k++) if (parmak[e, p, k] != null) parmak[e, p, k].rotation = Quaternion.AngleAxis((k == 0 ? 52 : k == 1 ? 72 : 42) * sik, eks) * parmak[e, p, k].rotation; Vector3 ust = Vector3.ProjectOnPlane(a.position - b.position, yon).normalized, y1 = yon.normalized; for (int k = 0; k < 2; k++) if (parmak[e, 0, k] != null && parmak[e, 0, k + 1] != null) { Vector3 bd = parmak[e, 0, k + 1].position - parmak[e, 0, k].position, hd2 = k == 0 ? y1 * .75f + av * .6f + ust * .1f : y1 * .45f + av * .55f - ust * .7f; parmak[e, 0, k].rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(bd, hd2), .85f * Mathf.Clamp01(sik)) * parmak[e, 0, k].rotation; }
        }
        /// <summary>Birinci şahısta koşarken kollar görüş alanına kalkar (0-1).</summary>
        [System.NonSerialized] public float kosKol; [System.NonSerialized] public Vector3 kosGoz; private float kosSal; public static float Yumruk = .5f; public Vector3 Bas => hd != null ? hd.position : transform.position + Vector3.up * 1.6f;
        /// <summary>Takla: 1 tam toplanmış (dizler göğüste, sırt yuvarlak, kollar dizlere sarılı).</summary>
        [System.NonSerialized] public float top;
        private void Topla(float k)
        {
            Vector3 r = transform.right; void D(Transform t, float a) { if (t != null) t.rotation = Quaternion.AngleAxis(a * k, r) * t.rotation; }
            D(spine, 48); D(hd, 34); D(thL, -72); D(thR, -78); D(shL, 88); D(shR, 82); D(upL, -46); D(upR, -46); D(foL, -52); D(foR, -52);
        }
        private void LateUpdate() { PozKur(); if (ikArac != null && ikW <= 0 && hd != null && hips != null) KoltukIndir(); }
        private void PozKur()
        {
            if (top > 0) { Topla(top); return; }
            if (hd != null && !npc) { Vector3 olc = basGizli ? Vector3.one * .001f : Vector3.one; if (hd.localScale != olc) hd.localScale = olc; }
            if (ikW > 0 && upR != null && haR != null && spine != null && hd != null) { Ik(); return; }
            if (upR == null || haR == null) return; if (hipK != 1 && hips.localPosition != hipLast) { hips.localPosition *= hipK; hipLast = hips.localPosition; } if (npc && mode == 0 && lookW <= 0 && low <= .01f) return; Vector3 f = transform.forward, u = transform.up, r = transform.right;
            if (mode == 12) { Dir(thL, shL, f - r * .16f - u * .08f); Dir(thR, shR, f + r * .16f - u * .08f); Shin(shL, ftL, u, f); Shin(shR, ftR, u, f); }   // oturma: gövde ve kollar hareketten, bacaklar koltuğa göre
            else if (mode == 14) { Dir(upL, foL, f * .5f - u - r * .22f); Dir(upR, foR, f * .5f - u + r * .22f); Dir(foL, haL, f + u * .1f - r * .05f); Dir(foR, haR, f + u * .1f + r * .05f); }   // ayakta dümende
            else if (mode == 13) { Dir(thL, shL, f - r * .16f - u * .08f); Dir(thR, shR, f + r * .16f - u * .08f); Shin(shL, ftL, u, f); Shin(shR, ftR, u, f); Dir(upL, foL, f * .8f - u * .7f - r * .18f); Dir(upR, foR, f * .8f - u * .7f + r * .18f); Dir(foL, haL, f + u * .05f + r * .12f); Dir(foR, haR, f + u * .05f - r * .12f); }   // dümende
            else if (mode == 1 || mode == 5)   // oturma / motor
            {
                float s = Mathf.Sin(sitT) * .04f; bool bike = mode == 5; if (bike && spine != null) { spine.rotation = Quaternion.AngleAxis(-yatis * .14f, f) * Quaternion.AngleAxis(22, r) * spine.rotation; if (hd != null) hd.rotation = Quaternion.AngleAxis(yatis * .5f, f) * hd.rotation; }   // gövde viraja, baş ufka
                Dir(thL, shL, f - r * .16f - u * (bike ? .35f : .08f)); Dir(thR, shR, f + r * .16f - u * (bike ? .35f : .08f)); if (bike) { Dir(shL, ftL, -u - f * .5f); Dir(shR, ftR, -u - f * .5f); } else { Shin(shL, ftL, u, f); Shin(shR, ftR, u, f); }
                Vector3 a = bike ? f - u * .55f : f * .45f - u, b = bike ? f - u * .15f : f - u * (.25f + s); Dir(upL, foL, a - r * .2f); Dir(upR, foR, a + r * .2f); Dir(foL, haL, b + r * .1f); Dir(foR, haR, b - r * .1f);
            }
            else if (mode == 4) { float s = Mathf.Sin(sitT), c = Mathf.Cos(sitT * 1.3f); Dir(upL, foL, f * (.35f + s * .08f) - u - r * .22f); Dir(upR, foR, f * (.35f - c * .08f) - u + r * .22f); Dir(foL, haL, f - u * (.12f + s * .14f) + r * .25f); Dir(foR, haR, f - u * (.12f - c * .14f) - r * .25f); }
            else if (mode == 6) { float s = Mathf.Sin(sitT * 7) * .05f; Dir(upL, foL, -r + u * (.35f + s)); Dir(upR, foR, r + u * (.35f - s)); Dir(foL, haL, u + f * .12f + r * .12f); Dir(foR, haR, u + f * .12f - r * .12f); }   // eller yukarı
            else if (mode == 7) { float e = low; low = 1.25f; Crouch(f, u, r); low = e; spine.rotation = Quaternion.AngleAxis(22 + Mathf.Sin(sitT * 9) * 1.5f, r) * spine.rotation; Dir(upL, foL, f * .7f + u * .75f - r * .45f); Dir(upR, foR, f * .7f + u * .75f + r * .45f); Dir(foL, haL, u * .35f - f * .55f + r * .5f); Dir(foR, haR, u * .35f - f * .55f - r * .5f); }   // çömelip başını korur
            else if (mode == 8) { Dir(upR, foR, f * .35f - u * .75f + r * .35f); Dir(foR, haR, hd.position + u * .07f + r * .09f - foR.position); hd.rotation = Quaternion.AngleAxis(8 + Mathf.Sin(sitT * .9f) * 6, u) * hd.rotation; }   // telefonla ihbar
            else if (mode == 9) { float s = Mathf.Sin(sitT * 1.7f) * .03f; Dir(upR, foR, f - u * (.25f + s) + r * .1f); Dir(foR, haR, f + u * (.45f + s) - r * .25f); Dir(upL, foL, f - u * (.3f + s) - r * .1f); Dir(foL, haL, f + u * (.4f + s) + r * .3f); }   // video çeker
            if (mode == 0 && low > .01f) Crouch(f, u, r); if (npc && lookW <= 0) return; if (aim)
            {
                Vector3 d = -armR.up, y = Vector3.Cross(d, r).normalized; if (y.y < 0) y = -y; float H = transform.lossyScale.y; Vector3 om = (upL.position + upR.position) * .5f, sag, sol;
                if (uzun) { sag = om + (r * .13f + d * .27f + y * Mathf.Lerp(-.07f, .1f, nisan)) * H; sol = sag + (d * .27f - y * .03f - r * .04f) * H; } else { sag = om + (r * .05f + d * .47f + y * Mathf.Lerp(-.07f, .13f, nisan)) * H; sol = sag + (d * .012f - y * .03f - r * .062f) * H; }
                armR.position = sag - d * .585f; Leg(upR, foR, haR, sag, -u + r * .55f); Leg(upL, foL, haL, sol, -u - r * .55f); El(1, d - r * .1f, -r, 1.12f); if (uzun) El(0, d * .55f + r * .75f, y, .75f); else El(0, d + r * .45f - y * .25f, r, .92f);
            }
            else if (kosKol > .01f && Hareket == null)
            {
                // yumruklar kameraya göre yerleşir, salınımı hareketin kendi kollarından alır: adımla uyumlu, sıçramasız
                float H = transform.lossyScale.y, sl = Mathf.Clamp(Vector3.Dot(haR.position - haL.position, f) / (.42f * H), -1, 1); kosSal = Mathf.Lerp(kosSal, sl, 1 - Mathf.Exp(-22 * Time.deltaTime)); Vector3 goz = transform.position + u * kosGoz.y + f * kosGoz.z;
                Vector3 Yer(float yan, float t) => goz + r * (yan * Mathf.Lerp(.25f, .19f, t)) + f * Mathf.Lerp(.16f, .43f, t) + u * Mathf.Lerp(-.6f, -.27f, t); float w = Mathf.SmoothStep(0, 1, kosKol);
                Leg(upR, foR, haR, Vector3.Lerp(haR.position, Yer(1, .5f + kosSal * .5f), w), -u + r * .45f); Leg(upL, foL, haL, Vector3.Lerp(haL.position, Yer(-1, .5f - kosSal * .5f), w), -u - r * .45f); Vector3 kr = (haR.position - foR.position).normalized, kl = (haL.position - foL.position).normalized;
                ParmakSifirla(); Quaternion eR = haR.rotation, eL = haL.rotation; El(1, kr, -r - u * .25f, Yumruk * w); El(0, kl, r - u * .25f, Yumruk * w); if (w < 1) { haR.rotation = Quaternion.Slerp(eR, haR.rotation, w); haL.rotation = Quaternion.Slerp(eL, haL.rotation, w); }
            }
            else { Vector3 d = (haR.position - upR.position).normalized; armR.position = haR.position - d * .6f; Vector3 k = Vector3.Cross(r, d); if (k.sqrMagnitude > .001f) armR.rotation = Quaternion.LookRotation(-k, -d); }
            if (lookW > 0 && hd != null)
            {
                lookW -= Time.deltaTime * .8f; Vector3 to = look - hd.position; float an = Mathf.Clamp(Vector3.SignedAngle(f, new Vector3(to.x, 0, to.z), Vector3.up), -65, 65); hd.rotation = Quaternion.AngleAxis(an * Mathf.Clamp01(lookW * 2), Vector3.up) * hd.rotation;
            }
        }
    }
}
