using UnityEngine;
using NeonRush.Player;
using NeonRush.Vehicles;

namespace NeonRush.Core
{
    public sealed class ProjectStatus : MonoBehaviour
    {
        private float autosaveTimer;
        private PlayerController player;

        private void Start()
        {
            player = FindObjectOfType<PlayerController>();
            SaveSystem.Load();
            if (player != null && !player.IsDriving)
                player.transform.position = SaveSystem.LoadPosition(player.transform.position);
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
            Vector3 position = player.IsDriving && player.CurrentVehicle != null
                ? player.CurrentVehicle.transform.position
                : player.transform.position;
            SaveSystem.Current.playerPosition = position;
            VehicleController vehicle = player.IsDriving && player.CurrentVehicle != null
                ? player.CurrentVehicle
                : (VehicleSpawner.Instance != null ? VehicleSpawner.Instance.Current : null);
            if (vehicle != null)
            {
                FuelSystem fuel = vehicle.GetComponent<FuelSystem>();
                if (fuel != null) SaveSystem.Current.vehicleFuel = fuel.FuelLitres;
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