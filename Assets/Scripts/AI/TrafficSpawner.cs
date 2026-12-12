using UnityEngine;

namespace NeonRush.AI
{
    public sealed class TrafficSpawner : MonoBehaviour
    {
        public int VehicleCount = 8;
        public float RoadOffset = 0f;

        public void Spawn()
        {
            for (int i = 0; i < VehicleCount; i++)
            {
                GameObject car = GameObject.CreatePrimitive(PrimitiveType.Cube);
                car.name = "Traffic_NPC_" + i;
                car.transform.position = new Vector3(-54f + i * 15f, 0.65f, RoadOffset);
                car.transform.localScale = new Vector3(1.7f, 1.1f, 3.4f);
                Renderer renderer = car.GetComponent<Renderer>();
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                renderer.material = new Material(shader) { color = Color.HSVToRGB(i / (float)VehicleCount, 0.55f, 0.8f) };
                Rigidbody body = car.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
                car.AddComponent<TrafficVehicle>().Direction = Vector3.right;
            }
        }
    }
}