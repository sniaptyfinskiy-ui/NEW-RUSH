using UnityEngine;
using NeonRush.Core;
using NeonRush.Player;
using NeonRush.CameraSystem;

namespace NeonRush.Vehicles
{
    public sealed class VehicleSpawner : MonoBehaviour
    {
        public static VehicleSpawner Instance { get; private set; }
        public PlayerController Player { get; private set; }
        public VehicleController Current { get; private set; }
        private CameraRig cameraRig;

        private void Awake() => Instance = this;

        public void Initialize(PlayerController player, VehicleController initialVehicle)
        {
            Player = player;
            Current = initialVehicle;
            cameraRig = Camera.main != null ? Camera.main.GetComponent<CameraRig>() : null;
            if (Current != null)
            {
                SaveSystem.Current.vehiclePosition = Current.transform.position;
                SaveSystem.Current.vehicleRotationY = Current.transform.eulerAngles.y;
                SaveSystem.Current.hasVehiclePosition = true;
            }
            if (Player != null && Current != null && Vector3.Distance(Player.transform.position, Current.transform.position) < 4.5f)
                Player.RegisterVehicle(Current);
        }

        public bool SpawnSelectedVehicle()
        {
            if (Player == null) return false;
            if (Player.IsDriving) Player.ForceExitVehicle();

            Vector3 spawnPosition = Player.transform.position + Player.transform.forward * 2.8f;
            spawnPosition.y = 0.08f;
            Quaternion spawnRotation = Quaternion.Euler(0f, Player.transform.eulerAngles.y, 0f);

            if (Current != null)
            {
                FuelSystem previousFuel = Current.GetComponent<FuelSystem>();
                if (previousFuel != null) SaveSystem.Current.vehicleFuel = previousFuel.FuelLitres;
                Destroy(Current.gameObject);
            }
            Current = VehicleFactory.CreateVehicle(SaveSystem.Current.selectedVehicle, spawnPosition);
            Current.transform.rotation = spawnRotation;
            NeonRush.Systems.VehicleUpgradeService.Apply(Current);
            SaveSystem.Current.vehiclePosition = Current.transform.position;
            SaveSystem.Current.vehicleRotationY = Current.transform.eulerAngles.y;
            SaveSystem.Current.hasVehiclePosition = true;
            FuelSystem fuel = Current.GetComponent<FuelSystem>();
            if (fuel != null) fuel.SetFuel(SaveSystem.Current.vehicleFuel);
            Player.RegisterVehicle(Current);
            if (cameraRig != null) cameraRig.Vehicle = Current;
            SaveSystem.Save();
            return true;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}