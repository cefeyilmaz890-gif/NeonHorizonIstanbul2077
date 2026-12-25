using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonHorizon
{
    /// <summary>Oyun kolu. Tek başına: sol çubuk yürü, sağ çubuk bak, A zıpla/el freni, X etkileşim, B eğil, Y çanta, RT ateş/gaz, LT nişan/fren, LB tarama, Start menü, Select harita, yukarı telefon, aşağı sohbet.
    /// RB basılıyken: A korna, X şarjör, Y seçim/far, B iş menüsü, yukarı gelişim, aşağı ekip emri, sol şarkı, sağ fotoğraf, RT silah değiştir. Fareyle basılan pencerelerde sol çubuk imleci taşır, A tıklar.</summary>
    public class NHKol : MonoBehaviour
    {
#if ENABLE_INPUT_SYSTEM
        private static Gamepad G => Gamepad.current; private static bool Kat => G.rightShoulder.isPressed && !G.leftShoulder.isPressed;
        public static bool Down(NHKey k)
        {
            if (G == null) return false; bool r = Kat; bool a = G.buttonSouth.wasPressedThisFrame, x = G.buttonWest.wasPressedThisFrame, y = G.buttonNorth.wasPressedThisFrame, b = G.buttonEast.wasPressedThisFrame, up = G.dpad.up.wasPressedThisFrame, dn = G.dpad.down.wasPressedThisFrame, sol = G.dpad.left.wasPressedThisFrame, sag = G.dpad.right.wasPressedThisFrame;
            switch (k)
            {
                case NHKey.E: return x && !r; case NHKey.Space: return a && !r; case NHKey.X: return b && !r; case NHKey.V: return G.rightStickButton.wasPressedThisFrame; case NHKey.M: return G.selectButton.wasPressedThisFrame; case NHKey.Esc: return G.startButton.wasPressedThisFrame; case NHKey.P: return up && !r; case NHKey.C: return dn && !r;
                case NHKey.G: return a && r; case NHKey.R: return x && r; case NHKey.F: return y && r || a && !r && NHSocial.SozAcik; case NHKey.J: return b && r; case NHKey.K: return up && r; case NHKey.Y: return dn && r; case NHKey.Q: return sol && r; case NHKey.O: return sag && r; default: return false;
            }
        }
        public static bool Held(NHKey k) => G != null && (k == NHKey.Space ? G.buttonSouth.isPressed && !Kat : k == NHKey.Shift && (G.leftStickButton.isPressed || NHPlayer.Surdugu != null && G.leftShoulder.isPressed));
        private static bool Arabada => NHPlayer.Surdugu != null;
        /// <summary>Arabada tetikler gaz ve fren olur.</summary>
        public static Vector2 Move { get { if (G == null || Imlec) return Vector2.zero; Vector2 v = G.leftStick.ReadValue(); if (Arabada) v.y = Mathf.Abs(v.y) > .85f ? v.y : 0; if (Arabada) v.y += G.rightTrigger.ReadValue() - G.leftTrigger.ReadValue(); return v; } }
        public static bool Fire => G != null && NHInput.Locked && !Arabada && !Kat && G.rightTrigger.isPressed; public static bool Click => G != null && NHInput.Locked && !Arabada && !Kat && G.rightTrigger.wasPressedThisFrame; public static bool Aim => G != null && NHInput.Locked && !Arabada && G.leftTrigger.isPressed;
        public static float Scroll => G != null && Kat && NHInput.Locked && G.rightTrigger.wasPressedThisFrame ? 1 : 0;

        // ---- İmleç: yalnız fare isteyen pencerelerde (dükkân, harita, ayar kaydırıcıları)
        public static bool Imlec { get; private set; } public NHMenu menu; private Vector2 yer; private bool basili, vardi;
        private void Update()
        {
            if (G == null || Mouse.current == null || !Application.isFocused) { Birak(); return; } bool iste = !NHInput.Locked && (menu == null || menu.page == NHMenu.Page.None) && !NHSocial.SozAcik && NHLootKeys.Pad; if (!iste) { Birak(); Imlec = false; return; }
            if (!Imlec) { yer = Mouse.current.position.ReadValue(); Imlec = true; } Vector2 s = G.leftStick.ReadValue(); if (s.sqrMagnitude > .02f) { yer += s * (s.magnitude * Screen.height * 1.1f * Time.unscaledDeltaTime); yer.x = Mathf.Clamp(yer.x, 2, Screen.width - 2); yer.y = Mathf.Clamp(yer.y, 2, Screen.height - 2); Mouse.current.WarpCursorPosition(yer); }
            if (G.buttonSouth.wasPressedThisFrame) { basili = true; Tik(2); } else if (basili && !G.buttonSouth.isPressed) Birak();
        }
        private void Birak() { if (!basili) return; basili = false; Tik(4); } private void OnDisable() => Birak();
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern void mouse_event(uint f, uint x, uint y, uint d, System.UIntPtr e); private static void Tik(uint f) => mouse_event(f, 0, 0, 0, System.UIntPtr.Zero);
#else
        private static void Tik(uint f) { }
#endif
#else
        public static bool Down(NHKey k) => false; public static bool Held(NHKey k) => false; public static Vector2 Move => Vector2.zero; public static bool Fire => false; public static bool Click => false; public static bool Aim => false; public static float Scroll => 0; public static bool Imlec => false; public NHMenu menu;
#endif
    }
}
