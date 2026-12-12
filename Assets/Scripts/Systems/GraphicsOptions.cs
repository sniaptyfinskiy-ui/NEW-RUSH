using UnityEngine;
using UnityEngine.Rendering;
using NeonRush.Core;

namespace NeonRush.Systems
{
    public static class GraphicsOptions
    {
        public static int QualityLevel
        {
            get => Mathf.Clamp(SaveSystem.Current.graphicsQuality, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
            set
            {
                int level = Mathf.Clamp(value, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
                QualitySettings.SetQualityLevel(level, true);
                SaveSystem.Current.graphicsQuality = level;
                SaveSystem.Save();
            }
        }

        public static float ResolutionScale
        {
            get => SaveSystem.Current.resolutionScale;
            set
            {
                float scale = Mathf.Clamp(value, 0.6f, 1f);
                ScalableBufferManager.ResizeBuffers(scale, scale);
                SaveSystem.Current.resolutionScale = scale;
                SaveSystem.Save();
            }
        }

        public static void ApplySavedSettings()
        {
            int count = QualitySettings.names.Length;
            if (count > 0) QualitySettings.SetQualityLevel(Mathf.Clamp(QualityLevel, 0, count - 1), true);
            ResolutionScale = ResolutionScale;
        }
    }
}