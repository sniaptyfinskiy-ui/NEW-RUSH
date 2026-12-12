using UnityEngine;
using NeonRush.Vehicles;

namespace NeonRush.Systems
{
    [RequireComponent(typeof(Collider))]
    public sealed class GarageServicePoint : MonoBehaviour
    {
        public static VehicleController NearbyVehicle { get; private set; }
        public static GarageServicePoint Instance { get; private set; }
        public int RepairCost = 2500;

        private void Awake() => Instance = this;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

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

        public static bool IsVehicleInServiceZone(VehicleController vehicle)
        {
            return vehicle != null && NearbyVehicle == vehicle;
        }

        public bool Repair(VehicleController vehicle)
        {
            if (vehicle == null || vehicle != NearbyVehicle) return false;
            VehicleDamage damage = vehicle.GetComponent<VehicleDamage>();
            return GarageService.RepairVehicle(damage, RepairCost);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (NearbyVehicle != null) NearbyVehicle = null;
        }
    }
}