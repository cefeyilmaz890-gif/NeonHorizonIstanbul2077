using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Prosedürel yürüme/koşma animasyonu. Oyuncu ve NPC ortak kullanır.</summary>
    public class NHHumanoid : MonoBehaviour
    {
        public Transform torso, head, armL, armR, legL, legR;
        private float phase, amp;
        /// <summary>0 ayakta 1 oturan 2 dans 4 çalışan (3: koşu Animate ile).</summary>
        public virtual void Pose(int pose, float t)
        {
            float s = Mathf.Sin(t), c = Mathf.Cos(t); Vector3 tp = new Vector3(0, NHModels.Hip, 0), hp = new Vector3(0, NHModels.HeadY, 0); Quaternion tr = Quaternion.identity;
            switch (pose)
            {
                case 1: legL.localRotation = Quaternion.Euler(-82, 6, 0); legR.localRotation = Quaternion.Euler(-82, -6, 0); armL.localRotation = Quaternion.Euler(-52 + s * 4, 12, 0); armR.localRotation = Quaternion.Euler(-52 - s * 4, -12, 0); torso.localPosition = tp; torso.localRotation = Quaternion.Euler(s * 1.5f, 0, 0); head.localRotation = Quaternion.Euler(0, Mathf.Sin(t * .31f) * 24f, 0); return;
                case 2: float b = Mathf.Sin(t * 5.8f), h = Mathf.Sin(t * 2.9f); tp += new Vector3(h * .06f, Mathf.Abs(b) * .035f, 0); hp += new Vector3(h * .09f, Mathf.Abs(b) * .035f, 0); tr = Quaternion.Euler(3, h * 16f, -h * 7f); legL.localRotation = Quaternion.Euler(-b * 13f, 0, -5 + h * 5f); legR.localRotation = Quaternion.Euler(b * 13f, 0, 5 + h * 5f); float up = Mathf.Sin(t * .7f) > 0 ? -150f : -70f; armL.localRotation = Quaternion.Euler(up + b * 22f, 0, -18 - h * 14f); armR.localRotation = Quaternion.Euler(up - b * 22f, 0, 18 - h * 14f); break;
                case 4: legL.localRotation = legR.localRotation = Quaternion.identity; armL.localRotation = Quaternion.Euler(-58 + s * 13f, 8, 0); armR.localRotation = Quaternion.Euler(-58 - c * 13f, -8, 0); tr = Quaternion.Euler(6, s * 6f, 0); break;
                default: legL.localRotation = legR.localRotation = Quaternion.identity; armL.localRotation = Quaternion.Euler(s * 3f, 0, -5); armR.localRotation = Quaternion.Euler(-s * 3f, 0, 5); break;
            }
            torso.localPosition = tp; torso.localRotation = tr; head.localPosition = hp; head.localRotation = Quaternion.Euler(0, Mathf.Sin(t * .37f) * 26f, 0);
        }
        public virtual void Animate(float speed, bool grounded, float dt)
        {
            phase += speed * dt * 2.35f / Mathf.Max(1f, Mathf.Sqrt(Mathf.Max(speed, .1f)) * .75f);
            amp = Mathf.MoveTowards(amp, Mathf.Clamp01(speed / 1.4f) * (speed > 4f ? 48f : 27f), dt * 160f);
            float s = Mathf.Sin(phase) * amp, bob = Mathf.Abs(Mathf.Cos(phase)) * amp * .0011f, lean = speed > 4f ? 9f : 2f * Mathf.Clamp01(speed);
            if (!grounded) s = 32f;
            legL.localRotation = Quaternion.Euler(-s, 0, 0); legR.localRotation = Quaternion.Euler(s, 0, 0);
            armL.localRotation = Quaternion.Euler(s * .85f, 0, -5f); armR.localRotation = Quaternion.Euler(-s * .85f, 0, 5f);
            torso.localRotation = Quaternion.Euler(lean, s * .12f, 0); torso.localPosition = new Vector3(0, NHModels.Hip + bob, 0);
            head.localPosition = new Vector3(0, NHModels.HeadY + bob, Mathf.Sin(lean * Mathf.Deg2Rad) * .6f);
        }
    }
}
