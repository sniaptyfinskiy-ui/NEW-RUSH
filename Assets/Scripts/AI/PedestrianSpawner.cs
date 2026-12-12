using UnityEngine;

namespace NeonRush.AI
{
    public sealed class PedestrianSpawner : MonoBehaviour
    {
        public int Count = 12;
        private static readonly Color[] ClothingColors =
        {
            new Color(0.15f, 0.28f, 0.62f), new Color(0.55f, 0.12f, 0.12f),
            new Color(0.16f, 0.38f, 0.25f), new Color(0.58f, 0.48f, 0.28f)
        };

        public void Spawn()
        {
            for (int i = 0; i < Count; i++)
            {
                int gridX = Random.Range(-1, 2);
                int gridZ = Random.Range(-1, 2);
                float x = gridX * 42f;
                float z = gridZ * 42f;
                float side = Random.value > 0.5f ? 7.15f : -7.15f;

                Vector3[] route =
                {
                    new Vector3(x + side, 0.92f, z - 11f),
                    new Vector3(x + side, 0.92f, z + 11f),
                    new Vector3(x - side, 0.92f, z + 11f),
                    new Vector3(x - side, 0.92f, z - 11f)
                };

                GameObject pedestrian = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                pedestrian.name = "Pedestrian_NPC_" + i.ToString("00");
                pedestrian.transform.position = route[Random.Range(0, route.Length)];
                pedestrian.transform.localScale = new Vector3(0.55f, 0.92f, 0.55f);
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                pedestrian.GetComponent<Renderer>().material = new Material(shader)
                {
                    color = ClothingColors[Random.Range(0, ClothingColors.Length)]
                };
                Rigidbody body = pedestrian.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
                PedestrianWalker walker = pedestrian.AddComponent<PedestrianWalker>();
                walker.Waypoints = route;
                walker.Speed = Random.Range(1.0f, 1.65f);
            }
        }
    }
}