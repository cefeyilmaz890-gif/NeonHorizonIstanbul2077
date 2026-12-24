using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonHorizon
{
    public enum NHKey { E, V, M, H, T, R, F, N, Esc, Space, Shift, Q, G, C, P, X, K, O, J, Z }

    /// <summary>Yeni Input System ve eski Input Manager ile çalışır (hangisi açıksa).</summary>
    public static class NHInput
    {
        public static bool Locked;
#if ENABLE_INPUT_SYSTEM
        private static UnityEngine.InputSystem.Controls.KeyControl K(NHKey k)
        {
            Keyboard b = Keyboard.current; if (b == null) return null;
            switch (k)
            {
                case NHKey.E: return b.eKey; case NHKey.V: return b.vKey; case NHKey.M: return b.mKey; case NHKey.H: return b.hKey; case NHKey.T: return b.tKey; case NHKey.R: return b.rKey;
                case NHKey.F: return b.fKey; case NHKey.N: return b.nKey; case NHKey.Q: return b.qKey; case NHKey.G: return b.gKey; case NHKey.Esc: return b.escapeKey; case NHKey.Space: return b.spaceKey; case NHKey.C: return b.cKey; case NHKey.P: return b.pKey; case NHKey.X: return b.xKey; case NHKey.K: return b.kKey; case NHKey.O: return b.oKey; case NHKey.J: return b.jKey; case NHKey.Z: return b.zKey; default: return b.leftShiftKey;
            }
        }
        public static bool Down(NHKey k) { var c = K(k); if (c != null && c.wasPressedThisFrame) return true; Gamepad g = Gamepad.current; if (g == null) return false; return k == NHKey.E ? g.buttonWest.wasPressedThisFrame : k == NHKey.Space ? g.buttonSouth.wasPressedThisFrame : k == NHKey.X ? g.buttonEast.wasPressedThisFrame : k == NHKey.V ? g.rightStickButton.wasPressedThisFrame : k == NHKey.M && g.selectButton.wasPressedThisFrame; }
        public static bool Held(NHKey k) { var c = K(k); if (c != null && c.isPressed) return true; Gamepad g = Gamepad.current; if (g == null) return false; return k == NHKey.Space ? g.buttonSouth.isPressed : k == NHKey.Shift && g.leftStickButton.isPressed; }
        public static Vector2 Move
        {
            get
            {
                Vector2 v = Vector2.zero; Keyboard b = Keyboard.current;
                if (b != null) { if (b.wKey.isPressed || b.upArrowKey.isPressed) v.y += 1; if (b.sKey.isPressed || b.downArrowKey.isPressed) v.y -= 1; if (b.dKey.isPressed || b.rightArrowKey.isPressed) v.x += 1; if (b.aKey.isPressed || b.leftArrowKey.isPressed) v.x -= 1; }
                if (Gamepad.current != null) v += Gamepad.current.leftStick.ReadValue(); return Vector2.ClampMagnitude(v, 1f);
            }
        }
        public static Vector2 Look { get { Vector2 v = Mouse.current != null && Locked ? Mouse.current.delta.ReadValue() * .09f : Vector2.zero; if (Gamepad.current != null) v += Gamepad.current.rightStick.ReadValue() * (150f * Time.unscaledDeltaTime); return v; } }
        public static bool Click => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        public static bool Fire => Mouse.current != null && Mouse.current.leftButton.isPressed;
        public static bool Aim => Mouse.current != null && Mouse.current.rightButton.isPressed;
        public static int Digit { get { Keyboard b = Keyboard.current; if (b == null) return 0; return b.digit1Key.wasPressedThisFrame ? 1 : b.digit2Key.wasPressedThisFrame ? 2 : b.digit3Key.wasPressedThisFrame ? 3 : b.digit4Key.wasPressedThisFrame ? 4 : b.digit5Key.wasPressedThisFrame ? 5 : b.digit6Key.wasPressedThisFrame ? 6 : b.digit7Key.wasPressedThisFrame ? 7 : b.digit8Key.wasPressedThisFrame ? 8 : b.digit9Key.wasPressedThisFrame ? 9 : 0; } }
        public static float Scroll => Mouse.current != null ? Mathf.Clamp(Mouse.current.scroll.ReadValue().y, -1f, 1f) : 0f;
#else
        private static KeyCode C(NHKey k)
        {
            switch (k)
            {
                case NHKey.E: return KeyCode.E; case NHKey.V: return KeyCode.V; case NHKey.M: return KeyCode.M; case NHKey.H: return KeyCode.H; case NHKey.T: return KeyCode.T; case NHKey.R: return KeyCode.R;
                case NHKey.F: return KeyCode.F; case NHKey.N: return KeyCode.N; case NHKey.Q: return KeyCode.Q; case NHKey.G: return KeyCode.G; case NHKey.Esc: return KeyCode.Escape; case NHKey.Space: return KeyCode.Space; case NHKey.C: return KeyCode.C; case NHKey.P: return KeyCode.P; case NHKey.X: return KeyCode.X; case NHKey.K: return KeyCode.K; case NHKey.O: return KeyCode.O; case NHKey.J: return KeyCode.J; case NHKey.Z: return KeyCode.Z; default: return KeyCode.LeftShift;
            }
        }
        public static bool Down(NHKey k) => Input.GetKeyDown(C(k));
        public static bool Held(NHKey k) => Input.GetKey(C(k));
        public static Vector2 Move => Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
        public static Vector2 Look => Locked ? new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 2f : Vector2.zero;
        public static bool Click => Input.GetMouseButtonDown(0);
        public static bool Fire => Input.GetMouseButton(0);
        public static int Digit { get { for (int i = 0; i < 9; i++) if (Input.GetKeyDown(KeyCode.Alpha1 + i)) return i + 1; return 0; } }
        public static bool Aim => Input.GetMouseButton(1);
        public static float Scroll => Mathf.Clamp(Input.mouseScrollDelta.y, -1f, 1f);
#endif
        public static void Lock(bool on) { Locked = on; Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on; }
    }
}
