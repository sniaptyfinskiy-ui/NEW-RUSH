using UnityEngine;
using NeonRush.Vehicles;
using NeonRush.Core;

namespace NeonRush.Systems
{
    [RequireComponent(typeof(Collider))]
    public sealed class DriftEventZone : MonoBehaviour
    {
        public static DriftEventZone NearbyZone { get; private set; }
        public static string Status { get; private set; } = "";
        public static float StatusUntil { get; private set; }
        public string EventName = "Портовый дрифт";
        public float Duration = 60f;
        public int RewardPerPoint = 2;

        private VehicleController nearbyVehicle;
        private VehicleController activeVehicle;
        private int startScore;
        private float timeRemaining;

        public bool IsActive => activeVehicle != null;
        public float TimeRemaining => timeRemaining;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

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
                if (activeVehicle == vehicle) FinishEvent();
                nearbyVehicle = null;
                if (NearbyZone == this) NearbyZone = null;
            }
        }

        private void Update()
        {
            if (activeVehicle == null)
            {
                Status = EventName + "  ЗАЕЗД ПРЕРВАН";
                StatusUntil = Time.unscaledTime + 5f;
                timeRemaining = 0f;
                return;
            }
            timeRemaining -= Time.deltaTime;
            Status = EventName + "  " + Mathf.CeilToInt(timeRemaining) + " сек.";
            if (timeRemaining <= 0f) FinishEvent();
        }

        public bool ToggleEvent(VehicleController vehicle)
        {
            if (vehicle == null || vehicle != nearbyVehicle || !vehicle.IsPlayerControlled) return false;
            if (activeVehicle == vehicle)
            {
                FinishEvent();
                return true;
            }

            DriftScoring scoring = vehicle.GetComponent<DriftScoring>();
            if (scoring == null) return false;
            activeVehicle = vehicle;
            startScore = scoring.TotalPoints;
            timeRemaining = Duration;
            Status = EventName + "  СТАРТ";
            StatusUntil = Time.unscaledTime + Duration + 5f;
            return true;
        }

        private void FinishEvent()
        {
            if (activeVehicle == null) return;
            DriftScoring scoring = activeVehicle.GetComponent<DriftScoring>();
            int score = scoring != null ? Mathf.Max(0, scoring.TotalPoints - startScore) : 0;
            int reward = Mathf.Clamp(score * RewardPerPoint, 0, 15000);
            SaveSystem.Cash += reward;
            SaveSystem.Save();
            Status = EventName + "  +" + reward.ToString("N0") + " ₽";
            StatusUntil = Time.unscaledTime + 6f;
            activeVehicle = null;
            timeRemaining = 0f;
        }
    }
}