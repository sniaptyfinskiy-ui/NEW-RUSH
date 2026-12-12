using UnityEngine;

namespace NeonRush.World
{
    public sealed class CityGenerator : MonoBehaviour
    {
        public int BlocksPerSide = 4;
        public float BlockSize = 42f;
        public float RoadWidth = 12f;

        public void Generate()
        {
            CreatePrimitive("CityGround", PrimitiveType.Plane, new Vector3(0f, -0.12f, 0f), new Vector3(34f, 1f, 34f), new Color(0.19f, 0.22f, 0.2f));
            int half = BlocksPerSide / 2;
            for (int x = -half; x <= half; x++)
            for (int z = -half; z <= half; z++)
            {
                Vector3 center = new Vector3(x * BlockSize, 0f, z * BlockSize);
                CreatePrimitive("Road_NS", PrimitiveType.Cube, new Vector3(center.x, 0.01f, center.z), new Vector3(RoadWidth, 0.08f, BlockSize), new Color(0.12f, 0.13f, 0.14f));
                CreatePrimitive("Road_EW", PrimitiveType.Cube, new Vector3(center.x, 0.015f, center.z), new Vector3(BlockSize, 0.08f, RoadWidth), new Color(0.12f, 0.13f, 0.14f));
                BuildBlock(center, x, z);
            }
        }

        private void BuildBlock(Vector3 center, int x, int z)
        {
            float offset = BlockSize * 0.31f;
            for (int i = 0; i < 4; i++)
            {
                float px = (i % 2 == 0 ? -offset : offset);
                float pz = (i < 2 ? -offset : offset);
                float height = Random.Range(9f, 25f);
                Color color = Color.Lerp(new Color(0.27f, 0.3f, 0.34f), new Color(0.53f, 0.48f, 0.4f), Random.value);
                GameObject building = CreatePrimitive("Building_" + x + "_" + z + "_" + i, PrimitiveType.Cube,
                    center + new Vector3(px, height * 0.5f, pz), new Vector3(12f, height, 13f), color);
                building.AddComponent<World.InteriorPortal>();
            }
        }

        private GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.position = position;
            go.transform.localScale = scale;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var mat = new Material(shader) { color = color };
            go.GetComponent<Renderer>().material = mat;
            return go;
        }
    }
}