using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonHorizon
{
    /// <summary>Donanım ve hack tuşları. NHInput'ta karşılığı olmayanlar burada; ortak olanlar NHInput'tan okunur.</summary>
    public static class NHSiberTus
    {
#if ENABLE_INPUT_SYSTEM
        /// <summary>Basılı tutulur: Tab ya da LB.</summary>
        public static bool Tara => Keyboard.current != null && Keyboard.current.tabKey.isPressed || Gamepad.current != null && Gamepad.current.leftShoulder.isPressed;
        /// <summary>İşletim sistemi gücü: Z ya da yön tuşu sol.</summary>
        public static bool Guc => Keyboard.current != null && Keyboard.current.zKey.wasPressedThisFrame || Gamepad.current != null && Gamepad.current.dpad.left.wasPressedThisFrame;
        /// <summary>Kol donanımı: B ya da yön tuşu sağ.</summary>
        public static bool Kol => Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame || Gamepad.current != null && Gamepad.current.dpad.right.wasPressedThisFrame;
        /// <summary>Taramada hack yükle: sol tık ya da RB.</summary>
        public static bool Yukle => NHInput.Click || Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame;
        private static int Yon => Gamepad.current == null ? 0 : Gamepad.current.dpad.up.wasPressedThisFrame ? -1 : Gamepad.current.dpad.down.wasPressedThisFrame ? 1 : 0;
        /// <summary>Menüde yön: klavye, sol çubuk ve kol yön tuşları (basılı).</summary>
        public static Vector2 Menu { get { Vector2 v = NHInput.Move; if (Gamepad.current != null) v += Gamepad.current.dpad.ReadValue(); return v; } }
        public static bool KolBagli => Gamepad.current != null;
#else
        public static bool Tara => Input.GetKey(KeyCode.Tab); public static bool Guc => Input.GetKeyDown(KeyCode.Z); public static bool Kol => Input.GetKeyDown(KeyCode.B); public static bool Yukle => NHInput.Click; private static int Yon => 0; public static Vector2 Menu => NHInput.Move; public static bool KolBagli => false;
#endif
        /// <summary>Listede bir satır: -1 yukarı, 1 aşağı (tekerlek ya da yön tuşu).</summary>
        public static int Satir { get { float s = NHInput.Scroll; return s > .01f ? -1 : s < -.01f ? 1 : Yon; } }
    }
}
