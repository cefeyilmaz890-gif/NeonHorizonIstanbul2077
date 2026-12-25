using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace UnityEditor.Rendering.Toon
{
    // Unity 6.7: UxmlFactory kaldırıldı, yerine UxmlElement kullanılır (yerel düzeltme)
    [UxmlElement]
    internal partial class PopupVE : PopupField<string>
    {
    }
}
