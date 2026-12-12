using UnityEngine;
using NeonRush.Core;

namespace NeonRush.Systems
{
    public static class AudioOptions
    {
        public static float MusicVolume
        {
            get => Mathf.Clamp01(SaveSystem.Current.musicVolume);
            set { SaveSystem.Current.musicVolume = Mathf.Clamp01(value); SaveSystem.Save(); }
        }

        public static float EffectsVolume
        {
            get => Mathf.Clamp01(SaveSystem.Current.masterVolume);
            set
            {
                SaveSystem.Current.masterVolume = Mathf.Clamp01(value);
                AudioListener.volume = SaveSystem.Current.masterVolume;
                SaveSystem.Save();
            }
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