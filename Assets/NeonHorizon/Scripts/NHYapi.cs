using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kadıköy'ün adı konmuş yapıları: Haldun Taner Sahnesi, Şehremaneti (TESAK), Kuleli, Tombili.</summary>
    public static class NHYapi
    {
        public class Kapi { public bool tiyatro; public string ad; public Vector2 p; public float yaw; }
        public static readonly Vector2 Haldun = new Vector2(-2903.4f, -1066.1f), Tesak = new Vector2(-3006, -1201), Tombili = new Vector2(-1359, -1390);
        public static List<Kapi> Kapilar() => new List<Kapi> { new Kapi { tiyatro = true, ad = "Haldun Taner Sahnesi", p = Haldun, yaw = 0 }, new Kapi { ad = "Tarih Edebiyat Sanat Kütüphanesi", p = Tesak, yaw = 0 } };
    }
}
