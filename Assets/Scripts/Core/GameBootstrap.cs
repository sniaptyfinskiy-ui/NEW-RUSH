using UnityEngine;
using NeonRush.Player;
using NeonRush.CameraSystem;
using NeonRush.Vehicles;
using NeonRush.World;
using NeonRush.Systems;
using NeonRush.UI;
using NeonRush.AI;

namespace NeonRush.Core
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        private void Start()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            SaveSystem.Load();
            SaveSystem.PlayerName = "нона";
            GraphicsOptions.ApplySavedSettings();
            AudioOptions.Apply(null);

            CityGenerator city = gameObject.AddComponent<CityGenerator>();
            city.Generate();

            gameObject.AddComponent<WeatherController>();
            gameObject.AddComponent<WantedSystem>();
            gameObject.AddComponent<ProjectStatus>();

            Vector3 playerSpawn = SaveSystem.LoadPosition(new Vector3(2.5f, 0f, -2f));
            Vector3 vehicleSpawn = SaveSystem.Current.hasVehiclePosition
                ? SaveSystem.Current.vehiclePosition
                : playerSpawn + Vector3.right * 3.2f;
            VehicleController car = VehicleFactory.CreateVehicle(SaveSystem.Current.selectedVehicle, vehicleSpawn);
            car.transform.rotation = Quaternion.Euler(0f, SaveSystem.Current.vehicleRotationY, 0f);
            VehicleUpgradeService.Apply(car);
            FuelSystem startingFuel = car.GetComponent<FuelSystem>();
            if (startingFuel != null) startingFuel.SetFuel(SaveSystem.Current.vehicleFuel);

            GameObject playerObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObject.name = "Player_нона";
            playerObject.tag = "Player";
            playerObject.transform.position = playerSpawn;
            Object.Destroy(playerObject.GetComponent<CapsuleCollider>());
            playerObject.AddComponent<CharacterController>();
            PlayerController player = playerObject.AddComponent<PlayerController>();

            Camera camera = Camera.main;
            if (camera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                camera = cameraObject.AddComponent<Camera>();
                camera.tag = "MainCamera";
                cameraObject.AddComponent<AudioListener>();
            }

            CameraRig rig = camera.GetComponent<CameraRig>();
            if (rig == null) rig = camera.gameObject.AddComponent<CameraRig>();
            rig.Player = player;
            rig.Vehicle = car;

            VehicleSpawner vehicleSpawner = gameObject.AddComponent<VehicleSpawner>();
            vehicleSpawner.Initialize(player, car);

            TrafficSpawner traffic = gameObject.AddComponent<TrafficSpawner>();
            traffic.VehicleCount = 12;
            traffic.Spawn();

            PedestrianSpawner pedestrians = gameObject.AddComponent<PedestrianSpawner>();
            pedestrians.Count = 12;
            pedestrians.Spawn();

            GameObject police = GameObject.CreatePrimitive(PrimitiveType.Cube);
            police.name = "Police_AI_Blockout";
            police.transform.position = new Vector3(-18f, 0.7f, 28f);
            police.transform.localScale = new Vector3(1.8f, 1.1f, 3.8f);
            Rigidbody policeBody = police.AddComponent<Rigidbody>();
            policeBody.isKinematic = true;
            policeBody.useGravity = false;
            PoliceController policeController = police.AddComponent<PoliceController>();
            policeController.Target = car.transform;
            policeController.Player = player;
            policeController.PatrolPoints = new[]
            {
                new Vector3(-18f, 0.7f, 28f), new Vector3(42f, 0.7f, 28f),
                new Vector3(42f, 0.7f, -42f), new Vector3(-42f, 0.7f, -42f)
            };

            GameHUD hud = gameObject.AddComponent<GameHUD>();
            hud.Initialize(car);
        }
    }
}