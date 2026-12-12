using UnityEngine;
using NeonRush.Player;
using NeonRush.Vehicles;
using NeonRush.Systems;

namespace NeonRush.Core
{
    public sealed class ProjectStatus : MonoBehaviour
    {
        private float autosaveTimer;
        private PlayerController player;

        private void Start()
        {
            player = FindObjectOfType<PlayerController>();
        }

        private void Update()
        {
            autosaveTimer += Time.unscaledDeltaTime;
            if (autosaveTimer < 25f) return;
            autosaveTimer = 0f;
            SaveCurrentState();
        }

        public void SaveCurrentState()
        {
            if (player == null) player = FindObjectOfType<PlayerController>();
            if (player == null) return;
            VehicleController vehicle = player.IsDriving && player.CurrentVehicle != null
                ? player.CurrentVehicle
                : (VehicleSpawner.Instance != null ? VehicleSpawner.Instance.Current : null);

            if (vehicle != null)
            {
                SaveSystem.Current.vehiclePosition = vehicle.transform.position;
                SaveSystem.Current.vehicleRotationY = vehicle.transform.eulerAngles.y;
                SaveSystem.Current.hasVehiclePosition = true;
                FuelSystem fuel = vehicle.GetComponent<FuelSystem>();
                if (fuel != null) SaveSystem.Current.vehicleFuel = fuel.FuelLitres;
            }

            SaveSystem.Current.playerPosition = player.IsDriving && vehicle != null
                ? vehicle.transform.position + vehicle.transform.right * 2.4f + Vector3.up * 0.1f
                : player.transform.position;

            if (WeatherController.Instance != null)
            {
                SaveSystem.Current.timeOfDay = WeatherController.Instance.TimeOfDay;
                SaveSystem.Current.rain = WeatherController.Instance.Rain;
            }
            SaveSystem.Save();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveCurrentState();
        }

        private void OnApplicationQuit() => SaveCurrentState();
    }
}