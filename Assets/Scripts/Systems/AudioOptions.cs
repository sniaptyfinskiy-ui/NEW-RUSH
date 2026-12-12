using UnityEngine;

namespace NeonRush.Systems
{
    public static class AudioOptions
    {
        private const string MusicKey = "nr.audio.music";
        private const string EffectsKey = "nr.audio.effects";

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, 1f);
            set { PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static float EffectsVolume
        {
            get => PlayerPrefs.GetFloat(EffectsKey, 1f);
            set { PlayerPrefs.SetFloat(EffectsKey, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        public static void Apply(AudioSource musicSource)
        {
            if (musicSource != null) musicSource.volume = MusicVolume;
            AudioListener.volume = EffectsVolume;
        }

        public static void MuteMusic(AudioSource musicSource)
        {
            MusicVolume = 0f;
            if (musicSource != null) musicSource.Stop();
        }
    }
}