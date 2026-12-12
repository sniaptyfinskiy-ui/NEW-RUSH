using UnityEngine;

namespace NeonRush.Vehicles
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class EngineAudioController : MonoBehaviour
    {
        private AudioSource source;
        private VehicleController vehicle;
        private const int SampleRate = 44100;

        private void Awake()
        {
            vehicle = GetComponent<VehicleController>();
            source = GetComponent<AudioSource>();
            source.clip = CreateEngineLoop();
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.minDistance = 4f;
            source.maxDistance = 38f;
            source.dopplerLevel = 0.15f;
            source.volume = 0.24f;
            source.Play();
        }

        private void Update()
        {
            if (vehicle == null || source == null) return;
            float rpmFactor = Mathf.InverseLerp(vehicle.IdleRPM, vehicle.MaxRPM, vehicle.EngineRPM);
            source.pitch = Mathf.Lerp(0.72f, 1.85f, rpmFactor);
            source.volume = Mathf.Lerp(0.12f, 0.42f, Mathf.Max(rpmFactor, vehicle.ThrottleInput * 0.65f));
        }

        private static AudioClip CreateEngineLoop()
        {
            float[] samples = new float[SampleRate];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)SampleRate;
                float phase = 2f * Mathf.PI * 42f * t;
                float wave = 0.42f * Mathf.Sin(phase)
                           + 0.24f * Mathf.Sin(phase * 2f)
                           + 0.14f * Mathf.Sin(phase * 3f)
                           + 0.08f * Mathf.Sin(phase * 4f)
                           + 0.035f * Mathf.Sin(phase * 7f);
                float pulse = 0.78f + 0.22f * Mathf.Sin(2f * Mathf.PI * 3f * t);
                samples[i] = Mathf.Clamp(wave * pulse * 0.28f, -0.8f, 0.8f);
            }

            AudioClip clip = AudioClip.Create("NEON_RUSH_Procedural_Engine", samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}