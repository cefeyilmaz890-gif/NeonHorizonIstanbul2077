using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Mixamo iskeletli karakter (Ceyhun, Kerem, Lara). NHHumanoid ile aynı komutları alır, Animator ile oynatır.</summary>
    public class NHRig : NHHumanoid
    {
        public Animator anim; public bool aim, npc; public float hipK = 1; private Vector3 hipLast; private float seed;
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
                switch (t.name.Substring(i + 1))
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
        public void Ride() => mode = 5;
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
        public override void Pose(int pose, float t)
        {
            mode = pose == 1 ? 1 : pose == 4 ? 4 : 0; sitT = t; if (anim == null) return; anim.SetFloat(Speed, 0); anim.SetFloat(Rate, 1); anim.SetBool(Air, false); anim.SetBool(Dance, pose == 2);
        }
        public override void Animate(float speed, bool grounded, float dt)
        {
            mode = 0; if (anim == null) return; if (npc) { bool yuru = speed > .1f && speed < 1.5f; anim.SetFloat(Speed, yuru ? 1.5f : Mathf.Min(speed, 5.6f), .15f, dt); anim.SetFloat(Rate, yuru ? speed / 1.5f : Mathf.Max(1f, speed / 5.6f)); return; } anim.SetBool(Dance, false); anim.SetBool(Air, !grounded); anim.SetFloat(Speed, Mathf.Min(speed, 5.6f), .1f, dt); anim.SetFloat(Rate, Mathf.Max(1f, speed / 5.6f));
        }
        private static void Dir(Transform b, Transform c, Vector3 d) { if (b != null && c != null) b.rotation = Quaternion.FromToRotation(c.position - b.position, d) * b.rotation; }
        /// <summary>Otururken baldırı, ayak zemine girmeyecek kadar öne uzatır (gövde koltuk için 42 cm aşağıdadır).</summary>
        private void Shin(Transform k, Transform a, Vector3 u, Vector3 f)
        {
            Dir(k, a, -u + f * .06f); Quaternion q = a.rotation; float s = transform.lossyScale.y, l = Vector3.Distance(k.position, a.position), c = Mathf.Clamp((Vector3.Dot(k.position - transform.position, u) - .51f * s) / Mathf.Max(l, .01f), .6f, .998f); Dir(k, a, f * Mathf.Sqrt(1 - c * c) - u * c); a.rotation = q;
        }
        private void LateUpdate()
        {
            if (upR == null || haR == null) return; if (hipK != 1 && hips.localPosition != hipLast) { hips.localPosition *= hipK; hipLast = hips.localPosition; } if (npc && mode == 0 && lookW <= 0) return; Vector3 f = transform.forward, u = transform.up, r = transform.right;
            if (mode == 1 || mode == 5)   // oturma / motor
            {
                float s = Mathf.Sin(sitT) * .04f; bool bike = mode == 5; if (bike && spine != null) spine.rotation = Quaternion.AngleAxis(22, r) * spine.rotation;
                Dir(thL, shL, f - r * .16f - u * (bike ? .35f : .08f)); Dir(thR, shR, f + r * .16f - u * (bike ? .35f : .08f)); if (bike) { Dir(shL, ftL, -u - f * .5f); Dir(shR, ftR, -u - f * .5f); } else { Shin(shL, ftL, u, f); Shin(shR, ftR, u, f); }
                Vector3 a = bike ? f - u * .55f : f * .45f - u, b = bike ? f - u * .15f : f - u * (.25f + s); Dir(upL, foL, a - r * .2f); Dir(upR, foR, a + r * .2f); Dir(foL, haL, b + r * .1f); Dir(foR, haR, b - r * .1f);
            }
            else if (mode == 4) { float s = Mathf.Sin(sitT), c = Mathf.Cos(sitT * 1.3f); Dir(upL, foL, f * (.35f + s * .08f) - u - r * .22f); Dir(upR, foR, f * (.35f - c * .08f) - u + r * .22f); Dir(foL, haL, f - u * (.12f + s * .14f) + r * .25f); Dir(foR, haR, f - u * (.12f - c * .14f) - r * .25f); }
            if (npc && lookW <= 0) return; if (aim) { armR.position = upR.position; Vector3 d = -armR.up; Dir(upR, foR, d - u * .12f); Dir(foR, haR, d); Vector3 g = haR.position + d * .04f; Dir(upL, foL, g - upL.position - u * .22f); Dir(foL, haL, g - foL.position); }
            else { Vector3 d = (haR.position - upR.position).normalized; armR.position = haR.position - d * .6f; Vector3 k = Vector3.Cross(r, d); if (k.sqrMagnitude > .001f) armR.rotation = Quaternion.LookRotation(-k, -d); }
            if (lookW > 0 && hd != null)
            {
                lookW -= Time.deltaTime * .8f; Vector3 to = look - hd.position; float an = Mathf.Clamp(Vector3.SignedAngle(f, new Vector3(to.x, 0, to.z), Vector3.up), -65, 65); hd.rotation = Quaternion.AngleAxis(an * Mathf.Clamp01(lookW * 2), Vector3.up) * hd.rotation;
            }
        }
    }
}
