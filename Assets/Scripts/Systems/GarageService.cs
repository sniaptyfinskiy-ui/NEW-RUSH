using UnityEngine;
using NeonRush.Core;

namespace NeonRush.Systems
{
    public static class GarageService
    {
        public static string SelectedVehicle
        {
            get => SaveSystem.Current.selectedVehicle;
            set { SaveSystem.Current.selectedVehicle = value; SaveSystem.Save(); }
        }

        public static bool Owns(string vehicleId) => SaveSystem.OwnsVehicle(vehicleId);

        public static void AddVehicle(string vehicleId)
        {
            SaveSystem.AddOwnedVehicle(vehicleId);
        }

        public static bool Spend(int amount)
        {
            if (amount < 0 || SaveSystem.Cash < amount) return false;
            SaveSystem.Cash -= amount;
            SaveSystem.Save();
            return true;
        }

        public static bool RepairVehicle(VehicleDamage damage, int cost)
        {
            if (damage == null || damage.Health >= 100f) return false;
            if (!Spend(cost)) return false;
            damage.Repair();
            return true;
        }
    }
}