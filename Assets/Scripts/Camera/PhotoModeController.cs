using UnityEngine;

namespace NeonRush.CameraSystem
{
    public static class PhotoModeController
    {
        public static bool IsActive { get; private set; }

        public static void Toggle()
        {
            SetActive(!IsActive);
        }

        public static void SetActive(bool active)
        {
            IsActive = active;
            Time.timeScale = active ? 0f : 1f;
            AudioListener.pause = active;
        }
    }
}