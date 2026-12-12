using UnityEngine;

namespace NeonRush.Vehicles
{
    public static class VehicleFactory
    {
        public static VehicleController CreateStarterCar(Vector3 position)
        {
            GameObject root = new GameObject("NR_Starter_Sedan");
            root.transform.position = position;

            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 1480f;
            rb.linearDamping = 0.015f;
            rb.angularDamping = 0.42f;

            Material paint = MakeMaterial(new Color(0.035f, 0.19f, 0.42f), 0.72f, 0.48f);
            Material trim = MakeMaterial(new Color(0.018f, 0.022f, 0.03f), 0.05f, 0.18f);
            Material glass = MakeMaterial(new Color(0.035f, 0.11f, 0.16f), 0.82f, 0.12f);
            Material chrome = MakeMaterial(new Color(0.42f, 0.48f, 0.52f), 0.9f, 0.62f);
            Material tire = MakeMaterial(new Color(0.012f, 0.014f, 0.017f), 0f, 0.08f);
            Material headlamp = MakeMaterial(new Color(0.8f, 0.88f, 1f), 0.1f, 0.9f);
            Material taillamp = MakeMaterial(new Color(0.55f, 0.018f, 0.025f), 0.15f, 0.65f);

            AddPart(root.transform, "LowerBody", new Vector3(0f, 0.69f, 0f), new Vector3(1.86f, 0.5f, 4.35f), paint);
            AddPart(root.transform, "FrontHood", new Vector3(0f, 0.91f, 1.28f), new Vector3(1.72f, 0.13f, 1.25f), paint);
            AddPart(root.transform, "RearDeck", new Vector3(0f, 0.92f, -1.52f), new Vector3(1.72f, 0.12f, 0.82f), paint);
            AddPart(root.transform, "FrontBumper", new Vector3(0f, 0.48f, 2.19f), new Vector3(1.9f, 0.22f, 0.16f), trim);
            AddPart(root.transform, "RearBumper", new Vector3(0f, 0.48f, -2.19f), new Vector3(1.9f, 0.22f, 0.16f), trim);
            AddPart(root.transform, "Roof", new Vector3(0f, 1.68f, -0.13f), new Vector3(1.46f, 0.16f, 1.78f), paint);

            AddPart(root.transform, "Windshield", new Vector3(0f, 1.35f, 0.83f), new Vector3(1.42f, 0.62f, 0.055f), glass, new Vector3(18f, 0f, 0f));
            AddPart(root.transform, "RearWindow", new Vector3(0f, 1.34f, -1.1f), new Vector3(1.4f, 0.55f, 0.05f), glass, new Vector3(-18f, 0f, 0f));
            AddPart(root.transform, "LeftWindow", new Vector3(-0.75f, 1.37f, -0.12f), new Vector3(0.045f, 0.48f, 1.5f), glass);
            AddPart(root.transform, "RightWindow", new Vector3(0.75f, 1.37f, -0.12f), new Vector3(0.045f, 0.48f, 1.5f), glass);

            AddPart(root.transform, "LeftFrontPillar", new Vector3(-0.72f, 1.39f, 0.77f), new Vector3(0.09f, 0.66f, 0.12f), paint, new Vector3(18f, 0f, -10f));
            AddPart(root.transform, "RightFrontPillar", new Vector3(0.72f, 1.39f, 0.77f), new Vector3(0.09f, 0.66f, 0.12f), paint, new Vector3(18f, 0f, 10f));
            AddPart(root.transform, "LeftRearPillar", new Vector3(-0.72f, 1.39f, -1.06f), new Vector3(0.09f, 0.62f, 0.12f), paint, new Vector3(-18f, 0f, -10f));
            AddPart(root.transform, "RightRearPillar", new Vector3(0.72f, 1.39f, -1.06f), new Vector3(0.09f, 0.62f, 0.12f), paint, new Vector3(-18f, 0f, 10f));

            AddPart(root.transform, "Dashboard", new Vector3(0f, 1.12f, 0.79f), new Vector3(1.42f, 0.2f, 0.38f), trim);
            AddPart(root.transform, "InstrumentCluster", new Vector3(-0.38f, 1.25f, 0.57f), new Vector3(0.46f, 0.12f, 0.08f), chrome);
            GameObject steeringWheel = AddPart(root.transform, "SteeringWheel", new Vector3(-0.43f, 1.22f, 0.46f), new Vector3(0.48f, 0.055f, 0.48f), trim);
            steeringWheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            AddPart(root.transform, "CenterConsole", new Vector3(0.22f, 0.96f, 0.05f), new Vector3(0.34f, 0.18f, 0.85f), trim);

            AddPart(root.transform, "Headlight_L", new Vector3(-0.65f, 0.82f, 2.2f), new Vector3(0.42f, 0.16f, 0.045f), headlamp);
            AddPart(root.transform, "Headlight_R", new Vector3(0.65f, 0.82f, 2.2f), new Vector3(0.42f, 0.16f, 0.045f), headlamp);
            AddPart(root.transform, "Taillight_L", new Vector3(-0.65f, 0.83f, -2.2f), new Vector3(0.4f, 0.16f, 0.045f), taillamp);
            AddPart(root.transform, "Taillight_R", new Vector3(0.65f, 0.83f, -2.2f), new Vector3(0.4f, 0.16f, 0.045f), taillamp);
            AddPart(root.transform, "FrontGrille", new Vector3(0f, 0.68f, 2.205f), new Vector3(0.62f, 0.16f, 0.035f), chrome);

            BoxCollider chassis = root.AddComponent<BoxCollider>();
            chassis.center = new Vector3(0f, 0.69f, 0f);
            chassis.size = new Vector3(1.86f, 0.56f, 4.35f);
            SphereCollider entryTrigger = root.AddComponent<SphereCollider>();
            entryTrigger.isTrigger = true;
            entryTrigger.radius = 3.2f;

            VehicleController controller = root.AddComponent<VehicleController>();
            root.AddComponent<VehicleDamage>();
            root.AddComponent<DriftScoring>();
            controller.Wheels = new WheelCollider[4];
            controller.WheelVisuals = new Transform[4];

            Vector3[] wheelPoints =
            {
                new Vector3(-0.91f, 0.36f, 1.36f),
                new Vector3( 0.91f, 0.36f, 1.36f),
                new Vector3(-0.91f, 0.36f,-1.36f),
                new Vector3( 0.91f, 0.36f,-1.36f)
            };

            for (int i = 0; i < 4; i++)
            {
                GameObject wheelObject = new GameObject("WheelCollider_" + i);
                wheelObject.transform.SetParent(root.transform, false);
                wheelObject.transform.localPosition = wheelPoints[i];
                WheelCollider wheel = wheelObject.AddComponent<WheelCollider>();
                wheel.radius = 0.345f;
                wheel.suspensionDistance = 0.2f;
                wheel.mass = 24f;
                wheel.wheelDampingRate = 0.42f;
                controller.Wheels[i] = wheel;

                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.name = "WheelVisual_" + i;
                visual.transform.SetParent(root.transform, false);
                visual.transform.localPosition = wheelPoints[i];
                visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                visual.transform.localScale = new Vector3(0.34f, 0.145f, 0.34f);
                visual.GetComponent<Renderer>().sharedMaterial = tire;
                Object.Destroy(visual.GetComponent<Collider>());
                controller.WheelVisuals[i] = visual.transform;

                GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                hub.name = "WheelHub_" + i;
                hub.transform.SetParent(visual.transform, false);
                hub.transform.localPosition = new Vector3(0f, 0f, 0f);
                hub.transform.localRotation = Quaternion.identity;
                hub.transform.localScale = new Vector3(0.5f, 0.16f, 0.5f);
                hub.GetComponent<Renderer>().sharedMaterial = chrome;
                Object.Destroy(hub.GetComponent<Collider>());
            }

            controller.RefreshWheelSetup();
            root.AddComponent<EngineAudioController>();
            return controller;
        }

        private static GameObject AddPart(Transform parent, string name, Vector3 position, Vector3 scale, Material material, Vector3? rotation = null)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            if (rotation.HasValue) part.transform.localRotation = Quaternion.Euler(rotation.Value);
            part.GetComponent<Renderer>().sharedMaterial = material;
            Object.Destroy(part.GetComponent<Collider>());
            return part;
        }

        private static Material MakeMaterial(Color color, float metallic, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }
    }
}