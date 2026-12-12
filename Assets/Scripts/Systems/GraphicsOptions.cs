using UnityEngine;

namespace NeonRush.Systems
{
    public static class GraphicsOptions
    {
        private const string QualityKey = "nr.graphics.quality";
        private const string ResolutionKey = "nr.graphics.resolutionScale";

        public static int QualityLevel
        {
            get => PlayerPrefs.GetInt(QualityKey, Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, QualitySettings.names.Length - 1));
            set
            {
                int level = Mathf.Clamp(value, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
                QualitySettings.SetQualityLevel(level, true);
                PlayerPrefs.SetInt(QualityKey, level);
                PlayerPrefs.Save();
            }
        }

        public static float ResolutionScale
        {
            get => PlayerPrefs.GetFloat(ResolutionKey, 1f);
            set
            {
                float scale = Mathf.Clamp(value, 0.6f, 1f);
                ScalableBufferManager.ResizeBuffers(scale, scale);
                PlayerPrefs.SetFloat(ResolutionKey, scale);
                PlayerPrefs.Save();
            }
        }
    }
}