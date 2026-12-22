using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Mixamo iskeletli karakter (Ceyhun, Kerem, Lara). NHHumanoid ile aynı komutları alır, Animator ile oynatır.</summary>
    public class NHRig : NHHumanoid
    {
        public Animator anim; public bool aim;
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
            Transform H(string n, float x, float y) { Transform t = new GameObject(n).transform; t.SetParent(transform, false); t.localPosition = new Vector3(x, y, 0); return t; }
            torso = H("k_govde", 0, NHModels.Hip); head = H("k_bas", 0, NHModels.HeadY); armL = H("k_solkol", -.2f, NHModels.Shoulder); armR = H("k_sagkol", .2f, NHModels.Shoulder); legL = H("k_solbacak", -.09f, NHModels.Hip); legR = H("k_sagbacak", .09f, NHModels.Hip);
        }
        /// <summary>Kafayı bir noktaya çevirir (sohbette).</summary>
        public void LookAt(Vector3 p) { look = p; lookW = 1; }
        public void Ride() => mode = 5;
        public override void Pose(int pose, float t)
        {
            mode = pose == 1 ? 1 : 0; sitT = t; if (anim == null) return; anim.SetFloat(Speed, 0); anim.SetFloat(Rate, 1); anim.SetBool(Air, false); anim.SetBool(Dance, pose == 2);
        }
        public override void Animate(float speed, bool grounded, float dt)
        {
            mode = 0; if (anim == null) return; anim.SetBool(Dance, false); anim.SetBool(Air, !grounded); anim.SetFloat(Speed, Mathf.Min(speed, 5.6f), .1f, dt); anim.SetFloat(Rate, Mathf.Max(1f, speed / 5.6f));
        }
        private static void Dir(Transform b, Transform c, Vector3 d) { if (b != null && c != null) b.rotation = Quaternion.FromToRotation(c.position - b.position, d) * b.rotation; }
        private void LateUpdate()
        {
            if (upR == null || haR == null) return; Vector3 f = transform.forward, u = transform.up, r = transform.right;
            if (mode == 1 || mode == 5)   // oturma / motor
            {
                float s = Mathf.Sin(sitT) * .04f; bool bike = mode == 5; if (bike && spine != null) spine.rotation = Quaternion.AngleAxis(22, r) * spine.rotation;
                Dir(thL, shL, f - r * .16f - u * (bike ? .35f : .08f)); Dir(thR, shR, f + r * .16f - u * (bike ? .35f : .08f)); Dir(shL, ftL, -u + f * (bike ? -.5f : .06f)); Dir(shR, ftR, -u + f * (bike ? -.5f : .06f));
                Vector3 a = bike ? f - u * .55f : f * .45f - u, b = bike ? f - u * .15f : f - u * (.25f + s); Dir(upL, foL, a - r * .2f); Dir(upR, foR, a + r * .2f); Dir(foL, haL, b + r * .1f); Dir(foR, haR, b - r * .1f);
            }
            if (aim) { armR.position = upR.position; Vector3 d = -armR.up; Dir(upR, foR, d - u * .12f); Dir(foR, haR, d); Vector3 g = haR.position + d * .04f; Dir(upL, foL, g - upL.position - u * .22f); Dir(foL, haL, g - foL.position); }
            else { Vector3 d = (haR.position - upR.position).normalized; armR.position = haR.position - d * .6f; Vector3 k = Vector3.Cross(r, d); if (k.sqrMagnitude > .001f) armR.rotation = Quaternion.LookRotation(-k, -d); }
            if (lookW > 0 && hd != null)
            {
                lookW -= Time.deltaTime * .8f; Vector3 to = look - hd.position; float an = Mathf.Clamp(Vector3.SignedAngle(f, new Vector3(to.x, 0, to.z), Vector3.up), -65, 65); hd.rotation = Quaternion.AngleAxis(an * Mathf.Clamp01(lookW * 2), Vector3.up) * hd.rotation;
            }
        }
    }
}
