using UnityEngine;

namespace NeonRush.Systems
{
    public static class GarageService
    {
        private const string OwnedKey = "nr.garage.owned";
        private const string SelectedKey = "nr.garage.selected";
        public static string SelectedVehicle
        {
            get => PlayerPrefs.GetString(SelectedKey, "starter_sedan");
            set { PlayerPrefs.SetString(SelectedKey, value); PlayerPrefs.Save(); }
        }

        public static bool Owns(string vehicleId)
        {
            string owned = PlayerPrefs.GetString(OwnedKey, "starter_sedan");
            return System.Array.IndexOf(owned.Split('|'), vehicleId) >= 0;
        }

        public static void AddVehicle(string vehicleId)
        {
            if (Owns(vehicleId)) return;
            string owned = PlayerPrefs.GetString(OwnedKey, "starter_sedan");
            PlayerPrefs.SetString(OwnedKey, owned + "|" + vehicleId);
            PlayerPrefs.Save();
        }

        public static bool Spend(int amount)
        {
            if (amount < 0 || SaveSystem.Cash < amount) return false;
            SaveSystem.Cash -= amount;
            return true;
        }

        public static void RepairVehicle()
        {
            PlayerPrefs.SetFloat("nr.vehicle.health", 100f);
            PlayerPrefs.Save();
        }
    }
}