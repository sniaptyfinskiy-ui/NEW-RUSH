using System.Collections.Generic;
using UnityEngine;
using NeonRush.Vehicles;
using NeonRush.Core;

namespace NeonRush.Systems
{
    [RequireComponent(typeof(Collider))]
    public sealed class CarMeetZone : MonoBehaviour
    {
        public static CarMeetZone NearbyZone { get; private set; }
        public static string Status { get; private set; } = "";
        public static float StatusUntil { get; private set; }
        private static readonly HashSet<string> RegisteredVehicles = new HashSet<string>();
        private VehicleController nearbyVehicle;

        private void OnTriggerEnter(Collider other)
        {
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null && vehicle.IsPlayerControlled)
            {
                nearbyVehicle = vehicle;
                NearbyZone = this;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null && vehicle == nearbyVehicle)
            {
                nearbyVehicle = null;
                if (NearbyZone == this) NearbyZone = null;
            }
        }

        public bool Register(VehicleController vehicle)
        {
            if (vehicle == null || vehicle != nearbyVehicle || !vehicle.IsPlayerControlled)
                return false;
            if (vehicle.SpeedKmh > 12f)
            {
                Status = "ОСТАНОВИТЕСЬ ДЛЯ УЧАСТИЯ В АВТОСЛЁТЕ";
                StatusUntil = Time.unscaledTime + 5f;
                return false;
            }
            if (RegisteredVehicles.Contains(vehicle.VehicleId))
            {
                Status = "ЭТОТ АВТОМОБИЛЬ УЖЕ УЧАСТВОВАЛ ВО ВСТРЕЧЕ";
                StatusUntil = Time.unscaledTime + 5f;
                return false;
            }

            RegisteredVehicles.Add(vehicle.VehicleId);
            int reward = 1800 + NeonRush.Systems.VehicleUpgradeService.EngineLevel * 450 +
                         NeonRush.Systems.VehicleUpgradeService.TireLevel * 250;
            SaveSystem.Cash += reward;
            SaveSystem.Save();
            Status = "АВТОСЛЁТ  +" + reward.ToString("N0") + " ₽";
            StatusUntil = Time.unscaledTime + 5f;
            return true;
        }
    }
}