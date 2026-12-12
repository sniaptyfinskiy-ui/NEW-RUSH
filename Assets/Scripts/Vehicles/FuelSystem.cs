using UnityEngine;

namespace NeonRush.Vehicles
{
    [RequireComponent(typeof(VehicleController))]
    public sealed class FuelSystem : MonoBehaviour
    {
        public float CapacityLitres = 55f;
        public float ConsumptionPer100Km = 9.2f;
        public float FuelLitres { get; private set; }
        public float FuelPercent => CapacityLitres <= 0f ? 0f : FuelLitres / CapacityLitres;
        public bool IsEmpty => FuelLitres <= 0.01f;

        private VehicleController vehicle;

        private void Awake()
        {
            vehicle = GetComponent<VehicleController>();
            FuelLitres = CapacityLitres;
        }

        private void FixedUpdate()
        {
            if (vehicle == null || !vehicle.IsPlayerControlled || vehicle.ThrottleInput <= 0.01f) return;
            float distanceKm = vehicle.SpeedKmh / 3600f * Time.fixedDeltaTime;
            FuelLitres = Mathf.Max(0f, FuelLitres - distanceKm * ConsumptionPer100Km);
        }

        public float Refuel(float litres)
        {
            float added = Mathf.Clamp(litres, 0f, CapacityLitres - FuelLitres);
            FuelLitres += added;
            return added;
        }

        public void SetFuel(float litres)
        {
            FuelLitres = Mathf.Clamp(litres, 0f, CapacityLitres);
        }
    }
}