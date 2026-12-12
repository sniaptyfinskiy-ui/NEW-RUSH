using UnityEngine;

namespace NeonRush.Systems
{
    public sealed class WeatherController : MonoBehaviour
    {
        public Light Sun;
        public bool Rain;
        public float TimeOfDay = 15f;
        private ParticleSystem rainParticles;

        private void Start()
        {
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
            main.startLifetime = 1.5f;
            main.startSpeed = 18f;
            main.startSize = 0.035f;
            main.maxParticles = 3500;
            var emission = rainParticles.emission;
            emission.rateOverTime = 0f;
        }

        private void Update()
        {
            TimeOfDay = (TimeOfDay + Time.deltaTime * 0.02f) % 24f;
            float angle = (TimeOfDay / 24f) * 360f - 90f;
            Sun.transform.rotation = Quaternion.Euler(angle, -30f, 0f);
            Sun.intensity = Mathf.Clamp01(Mathf.Sin((TimeOfDay / 24f) * Mathf.PI * 2f) * 1.2f + 0.12f);
            var emission = rainParticles.emission;
            emission.rateOverTime = Rain ? 1200f : 0f;
            if (Rain && !rainParticles.isPlaying) rainParticles.Play();
            if (!Rain && rainParticles.isPlaying) rainParticles.Stop();
            RenderSettings.fog = true;
            RenderSettings.fogDensity = Rain ? 0.012f : 0.003f;
        }

        public void SetRain(bool enabled) => Rain = enabled;
    }
}