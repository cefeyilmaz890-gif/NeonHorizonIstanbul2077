using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NeonHorizon
{
    /// <summary>Oynayarak deneme paketi. F9: para, yetenek, silah, mermi, araba, eşya, implant ve can tam. Shift+F9: ilk F9'dan önceki kayda dönüş. Hikâye ve ilişkilere dokunmaz.</summary>
    public static class NHHile
    {
        public static void Bak()
        {
            Keyboard b = Keyboard.current; if (b == null || !b.f9Key.wasPressedThisFrame) return;
            if (b.leftShiftKey.isPressed || b.rightShiftKey.isPressed) { NHHud.Toast(NHSave.DenemeGeri() ? "Eski kaydın geri geldi. Oyunu kapatıp yeniden aç" : "Geri dönülecek eski kayıt yok"); return; }
            Doldur(); NHHud.Toast("DENEME PAKETİ: para, silah, araba, yetenek, implant ve can tam. Eski kayda dönüş: Shift+F9");
        }
        public static void Doldur()
        {
            NHSave.DenemeYedek(); if (NHSave.Money < 50000000) NHSave.Earn(50000000 - NHSave.Money);
            for (int i = 0; i < NHSave.Xp.Length; i++) NHSave.Xp[i] = Mathf.Max(NHSave.Xp[i], NHGelisim.Gerek(NHGelisim.EnCok));
            for (int i = 0; i < NHWeapons.All.Length; i++) { if (!NHSave.HasGun(i)) NHSave.AddGun(i); if (NHSave.Ammo(i) < 999) NHSave.AddAmmo(i, 999 - NHSave.Ammo(i)); }
            for (int i = 0; i < NHLife.FurnNames.Length; i++) NHSave.AddFurn(i);
            for (int t = 0; t < NHModels.CarTypes; t++) if (t != NHModels.Polis && !NHSave.Cars.Exists(c => c.type == t)) NHSave.AddCar(new NHCarSpec { type = t, paint = t * 3 % NHCarSpec.Paints.Length });
            for (int i = 0; i < NHSiber.KapasiteEnCok; i++) NHSiber.KapasiteArtir();
            foreach (NHSiberId id in Enum.GetValues(typeof(NHSiberId))) if ((int)id >= 0 && (int)id < NHSiber.Hepsi.Length) NHSiber.Ver(id, 5);
            foreach (NHSiberId id in Enum.GetValues(typeof(NHSiberId))) if ((int)id >= 0 && (int)id < NHSiber.Hepsi.Length && !NHSiber.Takili(id) && NHSiber.Yuvada(NHSiber.Hepsi[(int)id].yuva) == NHSiberId.Yok) NHSiber.Tak(id);
            NHLootFight.Heal(100, 1000, false); NHSave.Write();
        }
    }
}
