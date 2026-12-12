using UnityEngine;
using NeonRush.Core;

namespace NeonRush.World
{
    public sealed class HomeProperty : MonoBehaviour
    {
        public string HomeId = "home_01";
        public string DisplayName = "Дом";
        public int Price = 85000;

        public bool IsOwned => SaveSystem.OwnsHome(HomeId);

        public bool TryPurchase()
        {
            if (IsOwned) return true;
            if (SaveSystem.Cash < Price) return false;
            SaveSystem.Cash -= Price;
            SaveSystem.AddOwnedHome(HomeId);
            SaveSystem.Save();
            return true;
        }

        public string GetPrompt()
        {
            return IsOwned ? "ВОЙТИ: " + DisplayName : "КУПИТЬ " + DisplayName + " — ₽" + Price.ToString("N0");
        }
    }
}