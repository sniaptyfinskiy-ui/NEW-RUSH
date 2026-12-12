namespace NeonRush.InputSystem
{
    public static class MobileInput
    {
        private static bool leftHeld;
        private static bool rightHeld;
        public static float Steer { get; private set; }
        public static float Throttle;
        public static float Brake;
        public static bool Handbrake;
        public static bool InteractPressed;
        public static bool CameraPressed;
        public static bool MenuPressed;
        public static bool MapPressed;
        public static bool PhotoPressed;
        public static bool CapturePressed;
        public static bool LightsPressed;

        public static void SetLeft(bool pressed)
        {
            leftHeld = pressed;
            UpdateSteering();
        }

        public static void SetRight(bool pressed)
        {
            rightHeld = pressed;
            UpdateSteering();
        }

        private static void UpdateSteering()
        {
            Steer = leftHeld == rightHeld ? 0f : leftHeld ? -1f : 1f;
        }

        public static void ResetTransient()
        {
            InteractPressed = false;
            CameraPressed = false;
            MenuPressed = false;
            MapPressed = false;
            PhotoPressed = false;
            CapturePressed = false;
            LightsPressed = false;
        }

        public static void ResetAll()
        {
            leftHeld = false;
            rightHeld = false;
            Steer = 0f;
            Throttle = 0f;
            Brake = 0f;
            Handbrake = false;
            ResetTransient();
        }
    }
}