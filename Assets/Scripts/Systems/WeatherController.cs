using UnityEngine;
using NeonRush.Core;
using NeonRush.Player;

namespace NeonRush.Systems
{
    public sealed class WeatherController : MonoBehaviour
    {
        public static WeatherController Instance { get; private set; }
        public Light Sun;
        public bool Rain;
        [Range(0f, 1f)] public float Wetness;
        public float TimeOfDay = 15f;

        private ParticleSystem rainParticles;
        private Light[] streetLights;
        private Transform weatherFollowTarget;
        private float weatherTimer;
        private float nextWeatherChange = 300f;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            TimeOfDay = SaveSystem.Current.timeOfDay;
            Rain = SaveSystem.Current.rain;
            nextWeatherChange = Random.Range(210f, 420f);
            if (Sun == null)
            {
                GameObject lightObject = new GameObject("Sun");
                Sun = lightObject.AddComponent<Light>();
                Sun.type = LightType.Directional;
                Sun.intensity = 1.1f;
                lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }

            GameObject rainObject = new GameObject("RainParticles");
            rainParticles = rainObject.AddComponent<ParticleSystem>();
            var main = rainParticles.main;
            main.startLifetime = 1.8f;
            main.startSpeed = 0f;
            main.startSize = 0.035f;
            main.startColor = new Color(0.72f, 0.8f, 0.9f, 0.62f);
            main.maxParticles = 1400;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var shape = rainParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(48f, 1f, 48f);
            var velocity = rainParticles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.y = -20f;
            ParticleSystemRenderer rainRenderer = rainParticles.GetComponent<ParticleSystemRenderer>();
            rainRenderer.renderMode = ParticleSystemRenderMode.Stretch;
            rainRenderer.lengthScale = 2.4f;
            Shader rainShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (rainShader == null) rainShader = Shader.Find("Particles/Standard Unlit");
            if (rainShader != null)
            {
                Material rainMaterial = new Material(rainShader);
                if (rainMaterial.HasProperty("_BaseColor"))
                    rainMaterial.SetColor("_BaseColor", new Color(0.72f, 0.8f, 0.9f, 0.62f));
                else if (rainMaterial.HasProperty("_Color"))
                    rainMaterial.SetColor("_Color", new Color(0.72f, 0.8f, 0.9f, 0.62f));
                rainRenderer.sharedMaterial = rainMaterial;
            }

            var emission = rainParticles.emission;
            emission.rateOverTime = 0f;

            streetLights = FindObjectsOfType<Light>();
            weatherFollowTarget = Camera.main != null ? Camera.main.transform : null;
            UpdateLighting(true);
        }

        private void Update()
        {
            TimeOfDay = (TimeOfDay + Time.deltaTime * 0.02f) % 24f;
            weatherTimer += Time.deltaTime;
            if (weatherTimer >= nextWeatherChange)
            {
                weatherTimer = 0f;
                nextWeatherChange = Random.Range(210f, 420f);
                SetRain(!Rain);
            }
            Wetness = Mathf.MoveTowards(Wetness, Rain ? 1f : 0f, Time.deltaTime * (Rain ? 0.08f : 0.025f));

            if (weatherFollowTarget == null && Camera.main != null) weatherFollowTarget = Camera.main.transform;
            if (weatherFollowTarget != null && rainParticles != null)
                rainParticles.transform.position = weatherFollowTarget.position + Vector3.up * 18f;

            var emission = rainParticles.emission;
            emission.rateOverTime = Rain ? 520f : 0f;
            if (Rain && !rainParticles.isPlaying) rainParticles.Play();
            if (!Rain && rainParticles.isPlaying) rainParticles.Stop();

            UpdateLighting(false);
            RenderSettings.fog = true;
            RenderSettings.fogDensity = Rain ? 0.014f : 0.0035f;
            RenderSettings.fogColor = Rain ? new Color(0.31f, 0.36f, 0.39f) : new Color(0.55f, 0.62f, 0.68f);
        }

        private void UpdateLighting(bool force)
        {
            float daylight = Mathf.Clamp01(Mathf.Sin((TimeOfDay - 6f) / 12f * Mathf.PI));
            float angle = (TimeOfDay / 24f) * 360f - 90f;
            Sun.transform.rotation = Quaternion.Euler(angle, -30f, 0f);
            Sun.intensity = Mathf.Lerp(0.08f, 1.2f, daylight);
            Sun.color = Color.Lerp(new Color(0.52f, 0.62f, 0.82f), new Color(1f, 0.92f, 0.8f), daylight);
            RenderSettings.ambientLight = Color.Lerp(new Color(0.09f, 0.11f, 0.17f), new Color(0.48f, 0.49f, 0.47f), daylight);

            bool night = TimeOfDay < 6.5f || TimeOfDay > 18.5f;
            if (streetLights == null) return;
            foreach (Light light in streetLights)
            {
                if (light == null || light == Sun) continue;
                if (light.gameObject.name == "LampBulb") light.enabled = night;
            }
        }

        public void SetRain(bool enabled)
        {
            Rain = enabled;
            SaveSystem.Current.rain = enabled;
            SaveSystem.Save();
        }

        public void SetTime(float hour)
        {
            TimeOfDay = Mathf.Repeat(hour, 24f);
            SaveSystem.Current.timeOfDay = TimeOfDay;
            SaveSystem.Save();
            UpdateLighting(true);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}