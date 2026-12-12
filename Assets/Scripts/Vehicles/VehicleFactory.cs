using UnityEngine;

namespace NeonRush.Vehicles
{
    public static class VehicleFactory
    {
        public static VehicleController CreateStarterCar(Vector3 position)
        {
            GameObject root = new GameObject("NR_Starter_Sedan");
            root.transform.position = position;

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1450f;
            rb.linearDamping = 0.02f;
            rb.angularDamping = 0.45f;

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Bodywork_Blockout";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            body.transform.localScale = new Vector3(1.82f, 0.58f, 4.25f);
            body.GetComponent<Renderer>().material = MakeMaterial(new Color(0.06f, 0.24f, 0.52f));
            Object.Destroy(body.GetComponent<Collider>());

            GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cabin.name = "Cabin_Blockout";
            cabin.transform.SetParent(root.transform, false);
            cabin.transform.localPosition = new Vector3(0f, 1.22f, -0.12f);
            cabin.transform.localScale = new Vector3(1.55f, 0.62f, 2.0f);
            cabin.GetComponent<Renderer>().material = MakeMaterial(new Color(0.08f, 0.1f, 0.13f));
            Object.Destroy(cabin.GetComponent<Collider>());

            BoxCollider chassis = root.AddComponent<BoxCollider>();
            chassis.center = new Vector3(0f, 0.72f, 0f);
            chassis.size = new Vector3(1.82f, 0.65f, 4.25f);
            SphereCollider entryTrigger = root.AddComponent<SphereCollider>();
            entryTrigger.isTrigger = true;
            entryTrigger.radius = 3.1f;

            var controller = root.AddComponent<VehicleController>();
            root.AddComponent<VehicleDamage>();
            root.AddComponent<DriftScoring>();
            controller.Wheels = new WheelCollider[4];
            controller.WheelVisuals = new Transform[4];

            Vector3[] points =
            {
                new Vector3(-0.88f, 0.36f, 1.35f),
                new Vector3( 0.88f, 0.36f, 1.35f),
                new Vector3(-0.88f, 0.36f,-1.35f),
                new Vector3( 0.88f, 0.36f,-1.35f)
            };

            for (int i = 0; i < 4; i++)
            {
                GameObject wheelObject = new GameObject("WheelCollider_" + i);
                wheelObject.transform.SetParent(root.transform, false);
                wheelObject.transform.localPosition = points[i];
                WheelCollider wc = wheelObject.AddComponent<WheelCollider>();
                wc.radius = 0.34f;
                wc.suspensionDistance = 0.19f;
                wc.mass = 22f;
                wc.wheelDampingRate = 0.35f;
                JointSpring spring = wc.suspensionSpring;
                spring.spring = 32000f;
                spring.damper = 4200f;
                spring.targetPosition = 0.5f;
                wc.suspensionSpring = spring;
                controller.Wheels[i] = wc;

                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.name = "WheelVisual_" + i;
                visual.transform.SetParent(root.transform, false);
                visual.transform.localPosition = points[i];
                visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                visual.transform.localScale = new Vector3(0.34f, 0.14f, 0.34f);
                visual.GetComponent<Renderer>().material = MakeMaterial(new Color(0.025f, 0.025f, 0.03f));
                Object.Destroy(visual.GetComponent<Collider>());
                controller.WheelVisuals[i] = visual.transform;
            }

            return controller;
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}