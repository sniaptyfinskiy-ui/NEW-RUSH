using UnityEngine;

namespace NeonRush.AI
{
    public sealed class TrafficSpawner : MonoBehaviour
    {
        public int VehicleCount = 12;
        public float VehicleSpeed = 8f;

        public void Spawn()
        {
            for (int i = 0; i < VehicleCount; i++)
            {
                int routeType = i % 6;
                int lane = i / 6;
                Vector3 start;
                Vector3 end;

                if (routeType < 3)
                {
                    float z = (routeType - 1) * 42f + (lane == 0 ? -2.1f : 2.1f);
                    bool leftToRight = lane == 0;
                    start = new Vector3(leftToRight ? -57f : 57f, 0.65f, z);
                    end = new Vector3(leftToRight ? 57f : -57f, 0.65f, z);
                }
                else
                {
                    float x = (routeType - 4) * 42f + (lane == 0 ? -2.1f : 2.1f);
                    bool bottomToTop = lane == 0;
                    start = new Vector3(x, 0.65f, bottomToTop ? -57f : 57f);
                    end = new Vector3(x, 0.65f, bottomToTop ? 57f : -57f);
                }

                GameObject car = GameObject.CreatePrimitive(PrimitiveType.Cube);
                car.name = "Traffic_NPC_" + i.ToString("00");
                car.transform.position = start;
                car.transform.localScale = new Vector3(1.72f, 1.05f, 3.5f);
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                car.GetComponent<Renderer>().material = new Material(shader)
                {
                    color = Color.HSVToRGB(i / (float)VehicleCount, 0.58f, 0.78f)
                };
                Rigidbody body = car.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
                TrafficVehicle traffic = car.AddComponent<TrafficVehicle>();
                traffic.Speed = VehicleSpeed + Random.Range(-1.5f, 1.5f);
                traffic.Waypoints = new[] { start, end };
            }
        }
    }
}