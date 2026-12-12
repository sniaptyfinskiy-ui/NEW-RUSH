using UnityEngine;
using NeonRush.Systems;

namespace NeonRush.Vehicles
{
    [RequireComponent(typeof(VehicleController))]
    public sealed class VehicleLightsController : MonoBehaviour
    {
        private VehicleController vehicle;
        private Light[] headlights;
        private Light[] brakeLights;
        private Light[] reverseLights;
        private Light[] leftIndicators;
        private Light[] rightIndicators;
        private bool manualLights;

        public bool ManualLights => manualLights;

        private void Awake()
        {
            vehicle = GetComponent<VehicleController>();
            headlights = new[]
            {
                CreateLight("Headlight_Left", LightType.Spot, new Color(0.82f, 0.9f, 1f),
                    new Vector3(-0.65f, 0.82f, 2.12f), 48f, 2.3f, 42f),
                CreateLight("Headlight_Right", LightType.Spot, new Color(0.82f, 0.9f, 1f),
                    new Vector3(0.65f, 0.82f, 2.12f), 48f, 2.3f, 42f)
            };
            brakeLights = new[]
            {
                CreateLight("BrakeLight_Left", LightType.Point, new Color(1f, 0.025f, 0.015f),
                    new Vector3(-0.65f, 0.82f, -2.18f), 3.8f, 1.8f, 0f),
                CreateLight("BrakeLight_Right", LightType.Point, new Color(1f, 0.025f, 0.015f),
                    new Vector3(0.65f, 0.82f, -2.18f), 3.8f, 1.8f, 0f)
            };
            reverseLights = new[]
            {
                CreateLight("ReverseLight_Left", LightType.Point, Color.white,
                    new Vector3(-0.42f, 0.82f, -2.2f), 2.5f, 1.1f, 0f),
                CreateLight("ReverseLight_Right", LightType.Point, Color.white,
                    new Vector3(0.42f, 0.82f, -2.2f), 2.5f, 1.1f, 0f)
            };
            leftIndicators = new[]
            {
                CreateLight("Indicator_Front_Left", LightType.Point, new Color(1f, 0.48f, 0.04f),
                    new Vector3(-0.76f, 0.82f, 2.14f), 2.2f, 1.4f, 0f),
                CreateLight("Indicator_Rear_Left", LightType.Point, new Color(1f, 0.48f, 0.04f),
                    new Vector3(-0.76f, 0.82f, -2.2f), 2.2f, 1.4f, 0f)
            };
            rightIndicators = new[]
            {
                CreateLight("Indicator_Front_Right", LightType.Point, new Color(1f, 0.48f, 0.04f),
                    new Vector3(0.76f, 0.82f, 2.14f), 2.2f, 1.4f, 0f),
                CreateLight("Indicator_Rear_Right", LightType.Point, new Color(1f, 0.48f, 0.04f),
                    new Vector3(0.76f, 0.82f, -2.2f), 2.2f, 1.4f, 0f)
            };
        }

        private void Update()
        {
            bool automaticNight = WeatherController.Instance != null &&
                (WeatherController.Instance.Rain ||
                 WeatherController.Instance.TimeOfDay < 6.5f ||
                 WeatherController.Instance.TimeOfDay > 18.5f);

            SetLights(headlights, manualLights || automaticNight);
            SetLights(brakeLights, vehicle != null && vehicle.BrakeInput > 0.08f);
            SetLights(reverseLights, vehicle != null && vehicle.CurrentGear < 0);
            bool blink = Mathf.Repeat(Time.time, 0.8f) < 0.4f;
            SetLights(leftIndicators, vehicle != null && vehicle.SteeringInput < -0.72f && blink);
            SetLights(rightIndicators, vehicle != null && vehicle.SteeringInput > 0.72f && blink);
        }

        public void ToggleLights()
        {
            manualLights = !manualLights;
        }

        private Light CreateLight(string lightName, LightType type, Color color,
            Vector3 localPosition, float range, float intensity, float spotAngle)
        {
            GameObject lightObject = new GameObject(lightName);
            lightObject.transform.SetParent(transform, false);
            lightObject.transform.localPosition = localPosition;
            Light light = lightObject.AddComponent<Light>();
            light.type = type;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            if (type == LightType.Spot) light.spotAngle = spotAngle;
            light.enabled = false;
            return light;
        }

        private static void SetLights(Light[] lights, bool enabled)
        {
            if (lights == null) return;
            foreach (Light light in lights)
                if (light != null) light.enabled = enabled;
        }
    }
}