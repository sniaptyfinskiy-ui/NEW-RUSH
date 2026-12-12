using System;
using System.IO;
using UnityEngine;

namespace NeonRush.CameraSystem
{
    public static class PhotoModeController
    {
        public static bool IsActive { get; private set; }

        public static void Toggle() => SetActive(!IsActive);

        public static void SetActive(bool active)
        {
            IsActive = active;
            Time.timeScale = active ? 0f : 1f;
            AudioListener.pause = active;
        }

        public static string CaptureScreenshot()
        {
            string fileName = "NEON_RUSH_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
            string path = Path.Combine(Application.persistentDataPath, fileName);
            ScreenCapture.CaptureScreenshot(path, 2);
            return path;
        }
    }
}