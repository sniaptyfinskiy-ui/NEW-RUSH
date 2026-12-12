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

            VehicleController policeVehicle = VehicleFactory.CreateVehicle("starter_sedan", new Vector3(-18f, 0.05f, 28f));
            policeVehicle.name = "NEON_RUSH_POLICE";
            policeVehicle.enabled = false;
            policeVehicle.Body.isKinematic = true;
            policeVehicle.Body.useGravity = false;
            foreach (WheelCollider wheel in policeVehicle.Wheels)
                if (wheel != null) wheel.enabled = false;
            SphereCollider policeEntryTrigger = policeVehicle.GetComponent<SphereCollider>();
            if (policeEntryTrigger != null) policeEntryTrigger.enabled = false;
            FuelSystem policeFuel = policeVehicle.GetComponent<FuelSystem>();
            if (policeFuel != null) policeFuel.enabled = false;
            VehicleDamage policeDamage = policeVehicle.GetComponent<VehicleDamage>();
            if (policeDamage != null) policeDamage.enabled = false;
            DriftScoring policeDrift = policeVehicle.GetComponent<DriftScoring>();
            if (policeDrift != null) policeDrift.enabled = false;
            EngineAudioController policeAudio = policeVehicle.GetComponent<EngineAudioController>();
            if (policeAudio != null)
            {
                policeAudio.enabled = false;
                AudioSource source = policeVehicle.GetComponent<AudioSource>();
                if (source != null) { source.Stop(); source.volume = 0f; }
            }

            Shader policeShader = Shader.Find("Universal Render Pipeline/Lit");
            if (policeShader == null) policeShader = Shader.Find("Standard");
            Material policePaint = new Material(policeShader) { color = new Color(0.88f, 0.9f, 0.92f) };
            foreach (Renderer renderer in policeVehicle.GetComponentsInChildren<Renderer>())
            {
                string part = renderer.gameObject.name;
                if (part.Contains("Body") || part.Contains("Hood") || part.Contains("Deck") ||
                    part.Contains("Roof") || part.Contains("Pillar"))
                    renderer.sharedMaterial = policePaint;
            }

            CreatePoliceMarking(policeVehicle.transform, -1);
            CreatePoliceMarking(policeVehicle.transform, 1);
            PoliceController policeController = policeVehicle.gameObject.AddComponent<PoliceController>();
            policeController.Target = car.transform;
            policeController.Player = player;
            policeController.PatrolPoints = new[]
            {
                new Vector3(-18f, 0.05f, 28f), new Vector3(42f, 0.05f, 28f),
                new Vector3(42f, 0.05f, -42f), new Vector3(-42f, 0.05f, -42f)
            };

            GameHUD hud = gameObject.AddComponent<GameHUD>();
            hud.Initialize(car);
        }

        private static void CreatePoliceMarking(Transform parent, int side)
        {
            GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stripe.name = "Police_Blue_Door_Stripe";
            stripe.transform.SetParent(parent, false);
            stripe.transform.localPosition = new Vector3(side * 0.94f, 0.82f, -0.05f);
            stripe.transform.localScale = new Vector3(0.045f, 0.22f, 1.45f);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material blue = new Material(shader) { color = new Color(0.015f, 0.12f, 0.42f) };
            stripe.GetComponent<Renderer>().sharedMaterial = blue;
            Object.Destroy(stripe.GetComponent<Collider>());

            GameObject label = new GameObject("Police_Label");
            label.transform.SetParent(parent, false);
            label.transform.localPosition = new Vector3(side * 0.965f, 0.84f, -0.05f);
            label.transform.localRotation = Quaternion.Euler(0f, side > 0 ? 90f : -90f, 0f);
            TextMesh text = label.AddComponent<TextMesh>();
            text.text = "POLICE";
            text.fontSize = 42;
            text.characterSize = 0.11f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
        }
    }
}