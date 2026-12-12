using System.Collections.Generic;
using UnityEngine;

namespace NeonRush.AI
{
    public sealed class TrafficSignal : MonoBehaviour
    {
        private static readonly List<TrafficSignal> ActiveSignals = new List<TrafficSignal>();
        private Renderer[] northSouthLamps;
        private Renderer[] eastWestLamps;
        private Material red;
        private Material amber;
        private Material green;
        private Material off;

        private void OnEnable()
        {
            if (!ActiveSignals.Contains(this)) ActiveSignals.Add(this);
        }

        private void OnDisable() => ActiveSignals.Remove(this);

        private void Start()
        {
            red = MakeLampMaterial(new Color(1f, 0.025f, 0.02f));
            amber = MakeLampMaterial(new Color(1f, 0.58f, 0.03f));
            green = MakeLampMaterial(new Color(0.02f, 0.95f, 0.18f));
            off = MakeLampMaterial(new Color(0.055f, 0.06f, 0.065f));

            CreateSignalHead(new Vector3(-6.7f, 3.2f, -6.7f), out northSouthLamps);
            CreateSignalHead(new Vector3(6.7f, 3.2f, 6.7f), out eastWestLamps);
        }

        private void Update()
        {
            float phase = Mathf.Repeat(Time.time, 28f);
            bool nsGreen = phase < 11f;
            bool nsAmber = phase >= 11f && phase < 13f;
            bool ewGreen = phase >= 13f && phase < 24f;
            bool ewAmber = phase >= 24f && phase < 26f;
            ApplyLamps(northSouthLamps, nsGreen, nsAmber);
            ApplyLamps(eastWestLamps, ewGreen, ewAmber);
        }

        private void CreateSignalHead(Vector3 localPosition, out Renderer[] lamps)
        {
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.name = "TrafficSignalPost";
            post.transform.SetParent(transform, false);
            post.transform.localPosition = new Vector3(localPosition.x, 1.6f, localPosition.z);
            post.transform.localScale = new Vector3(0.11f, 1.6f, 0.11f);
            post.GetComponent<Renderer>().sharedMaterial = off;
            Object.Destroy(post.GetComponent<Collider>());

            GameObject housing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            housing.name = "TrafficSignalHousing";
            housing.transform.SetParent(transform, false);
            housing.transform.localPosition = localPosition;
            housing.transform.localScale = new Vector3(0.42f, 1.05f, 0.28f);
            housing.GetComponent<Renderer>().sharedMaterial = off;
            Object.Destroy(housing.GetComponent<Collider>());

            lamps = new Renderer[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                lamp.name = "TrafficLamp";
                lamp.transform.SetParent(transform, false);
                lamp.transform.localPosition = localPosition + new Vector3(0f, 0.34f - i * 0.34f, 0.16f);
                lamp.transform.localScale = Vector3.one * 0.22f;
                lamps[i] = lamp.GetComponent<Renderer>();
                lamps[i].sharedMaterial = off;
                Object.Destroy(lamp.GetComponent<Collider>());
            }
        }

        private void ApplyLamps(Renderer[] lamps, bool isGreen, bool isAmber)
        {
            if (lamps == null || lamps.Length < 3) return;
            lamps[0].sharedMaterial = !isGreen && !isAmber ? red : off;
            lamps[1].sharedMaterial = isAmber ? amber : off;
            lamps[2].sharedMaterial = isGreen ? green : off;
        }

        private Material MakeLampMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.7f);
            }
            return material;
        }

        public static bool ShouldStop(Vector3 position, Vector3 direction)
        {
            bool northSouth = Mathf.Abs(direction.z) > Mathf.Abs(direction.x);
            foreach (TrafficSignal signal in ActiveSignals)
            {
                if (signal == null) continue;
                Vector3 delta = signal.transform.position - position;
                delta.y = 0f;
                if (delta.magnitude > 9.5f) continue;
                float phase = Mathf.Repeat(Time.time, 28f);
                bool greenForDirection = northSouth ? phase < 11f : phase >= 13f && phase < 24f;
                if (!greenForDirection) return true;
            }
            return false;
        }
    }
}