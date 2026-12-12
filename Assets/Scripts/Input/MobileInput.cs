using UnityEngine;

namespace NeonRush.InputSystem
{
    public static class MobileInput
    {
        public static float Steer;
        public static float Throttle;
        public static float Brake;
        public static bool Handbrake;
        public static bool InteractPressed;
        public static bool CameraPressed;

        public static void ResetTransient()
        {
            InteractPressed = false;
            CameraPressed = false;
        }
    }
}