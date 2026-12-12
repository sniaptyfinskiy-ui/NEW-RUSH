using UnityEngine;
using NeonRush.Vehicles;
using NeonRush.Core;

namespace NeonRush.Systems
{
    [RequireComponent(typeof(Collider))]
    public sealed class DragRaceEvent : MonoBehaviour
    {
        public static bool IsRacing { get; private set; }
        public static string Status { get; private set; } = "";
        public static float StatusUntil { get; private set; }
        public string EventName = "Городской дрэг";
        public int BaseReward = 3500;
        private float startTime;
        private VehicleController racer;

        private void Update()
        {
            if (racer == null || !IsRacing) return;
            if (Time.time - startTime <= 45f) return;
            Status = EventName + "  ЗАЕЗД НЕ ЗАВЕРШЁН";
            StatusUntil = Time.unscaledTime + 6f;
            racer = null;
            IsRacing = false;
        }

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle == null || !vehicle.IsPlayerControlled || IsRacing) return;
            racer = vehicle;
            startTime = Time.time;
            IsRacing = true;
            Status = EventName + "  СТАРТ";
            StatusUntil = Time.unscaledTime + 45f;
        }

        public static void Finish(VehicleController vehicle)
        {
            DragRaceEvent[] events = FindObjectsOfType<DragRaceEvent>();
            foreach (DragRaceEvent race in events)
            {
                if (race != null && race.racer == vehicle && IsRacing)
                {
                    float elapsed = Mathf.Max(0.1f, Time.time - race.startTime);
                    int reward = Mathf.Clamp(Mathf.RoundToInt(race.BaseReward * (18f / elapsed)), 1000, 12000);
                    SaveSystem.Cash += reward;
                    SaveSystem.Save();
                    Status = race.EventName + "  " + elapsed.ToString("0.00") + " сек.  +" + reward.ToString("N0") + " ₽";
                    StatusUntil = Time.unscaledTime + 6f;
                    race.racer = null;
                    IsRacing = false;
                    return;
                }
            }
        }
    }

}