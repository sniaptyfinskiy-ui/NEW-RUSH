using UnityEngine;
using NeonRush.Vehicles;
using NeonRush.Core;

namespace NeonRush.Systems
{
    [RequireComponent(typeof(Collider))]
    public sealed class FuelStation : MonoBehaviour
    {
        public static FuelStation Instance { get; private set; }
        public static VehicleController NearbyVehicle { get; private set; }
        public int PricePerLitre = 75;

        private void Awake() => Instance = this;

        private void OnTriggerEnter(Collider other)
        {
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null) NearbyVehicle = vehicle;
        }

        private void OnTriggerExit(Collider other)
        {
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null && vehicle == NearbyVehicle) NearbyVehicle = null;
        }

        public static bool IsVehicleAtStation(VehicleController vehicle)
        {
            return vehicle != null && NearbyVehicle == vehicle;
        }

        public bool Refuel(VehicleController vehicle)
        {
            if (vehicle == null || vehicle != NearbyVehicle) return false;
            FuelSystem fuel = vehicle.GetComponent<FuelSystem>();
            if (fuel == null) return false;
            int litres = Mathf.CeilToInt(fuel.CapacityLitres - fuel.FuelLitres);
            if (litres <= 0) return true;
            int cost = litres * PricePerLitre;
            if (SaveSystem.Cash < cost) return false;
            SaveSystem.Cash -= cost;
            fuel.Refuel(litres);
            SaveSystem.Save();
            return true;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (NearbyVehicle != null) NearbyVehicle = null;
        }
    }
}