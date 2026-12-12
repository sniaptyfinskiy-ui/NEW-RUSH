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
            SaveSystem.PlayerName = "нона";

            CityGenerator city = gameObject.AddComponent<CityGenerator>();
            city.Generate();
            gameObject.AddComponent<WeatherController>();
            gameObject.AddComponent<ProjectStatus>();

            VehicleController car = VehicleFactory.CreateStarterCar(new Vector3(0f, 0.05f, -8f));

            GameObject playerObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerObject.name = "Player_нона";
            playerObject.tag = "Player";
            playerObject.transform.position = new Vector3(2f, 1f, -8f);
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

            GameObject traffic = new GameObject("Traffic_Car_01");
            traffic.transform.position = new Vector3(-18f, 0.7f, -8f);
            traffic.AddComponent<TrafficVehicle>();

            GameObject police = new GameObject("Police_AI");
            police.transform.position = new Vector3(18f, 0.7f, 12f);
            police.AddComponent<PoliceController>().Target = car.transform;

            GameHUD hud = gameObject.AddComponent<GameHUD>();
            hud.Initialize(car);
        }
    }
}