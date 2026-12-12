using UnityEngine;
using NeonRush.Player;
using NeonRush.Vehicles;
using NeonRush.Systems;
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

            VehicleController activeVehicle = player.IsDriving && player.CurrentVehicle != null
                ? player.CurrentVehicle
                : (VehicleSpawner.Instance != null ? VehicleSpawner.Instance.Current : null);

            if (activeVehicle != null)
            {
                SaveSystem.Current.vehiclePosition = activeVehicle.transform.position;
                SaveSystem.Current.vehicleRotationY = activeVehicle.transform.eulerAngles.y;
                SaveSystem.Current.hasVehiclePosition = true;

                FuelSystem fuel = activeVehicle.GetComponent<FuelSystem>();
                if (fuel != null) SaveSystem.Current.vehicleFuel = fuel.FuelLitres;
            }

            // If the app closes while driving, restore the player beside the saved car,
            // not inside its chassis on the next launch.
            if (player.IsDriving && activeVehicle != null)
                SaveSystem.Current.playerPosition = activeVehicle.transform.position + activeVehicle.transform.right * 2.1f;
            else
                SaveSystem.Current.playerPosition = player.transform.position;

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