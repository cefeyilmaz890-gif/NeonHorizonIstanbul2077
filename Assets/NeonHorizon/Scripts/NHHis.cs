using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonHorizon
{
    /// <summary>Çatışma hissi: kol titreşimi, kolla nişan yardımı, son düşmanda kısa ağır çekim.</summary>
    public class NHHis : MonoBehaviour
    {
        private static NHHis me; private static float titreT, agirT; private static float kalin, ince; public static int AgirSay, YardimSay;
        private const float Yavas = .32f;
        private static NHHis Al() { if (me == null) { me = new GameObject("NHHis").AddComponent<NHHis>(); titreT = agirT = 0; } return me; }
        /// <summary>Yalnız son kullanılan giriş oyun koluysa titrer.</summary>
        public static void Titre(float agir, float hafif, float sn)
        {
#if ENABLE_INPUT_SYSTEM
            if (!NHLootKeys.Pad || Gamepad.current == null) return; Al(); if (titreT > 0 && agir + hafif < kalin + ince) return; kalin = agir; ince = hafif; titreT = sn; Gamepad.current.SetMotorSpeeds(agir, hafif);
#endif
        }
        /// <summary>Grup dağılınca, oyuncu yakındaysa ve yaya ise yarım saniyelik ağır çekim.</summary>
        public static void SonDusman(NHPlayer p) { if (p == null || p.Frozen || p.Vehicle != null || Time.timeScale != 1 || NHSiber.ZamanHizi < 1) return; Al(); agirT = .55f; Time.timeScale = Yavas; AgirSay++; }
        /// <summary>Kolla nişan alırken görüş, yakındaki düşmana doğru hafifçe kayar; fareyle hiç çalışmaz.</summary>
        public static void NisanYardimi(NHPlayer p, float dt)
        {
            if (!NHLootKeys.Pad || !NHInput.Aim || p.AimFov <= 0 || p.Vehicle != null) return; Transform c = p.cam.transform; if (!NHLootFight.NisanHedefi(c.position, c.forward, 5.5f, 60, out Vector3 h)) return; YardimSay++;
            Vector3 l = Quaternion.LookRotation(h - c.position).eulerAngles, s = c.eulerAngles; p.Cevir(Mathf.DeltaAngle(s.y, l.y), Mathf.DeltaAngle(s.x, l.x), 9f * dt);
        }
        private void Update()
        {
            float dt = Time.unscaledDeltaTime; if (agirT > 0 && (agirT -= dt) <= 0 && Mathf.Approximately(Time.timeScale, Yavas)) Time.timeScale = 1;
            if (titreT > 0 && ((titreT -= dt) <= 0 || Time.timeScale == 0)) Sus();
        }
        private static void Sus() { titreT = 0; kalin = ince = 0;
#if ENABLE_INPUT_SYSTEM
            if (Gamepad.current != null) Gamepad.current.SetMotorSpeeds(0, 0);
#endif
        }
        private void OnDestroy() { Sus(); if (agirT > 0 && Mathf.Approximately(Time.timeScale, Yavas)) Time.timeScale = 1; agirT = 0; if (me == this) me = null; }
        private void OnApplicationFocus(bool f) { if (!f) Sus(); }
    }
}
