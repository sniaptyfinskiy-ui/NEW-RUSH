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
        public static bool MenuPressed;
        public static bool MapPressed;

        public static void ResetTransient()
        {
            InteractPressed = false;
            CameraPressed = false;
            MenuPressed = false;
            MapPressed = false;
        }

        public static void ResetAll()
        {
            Steer = 0f;
            Throttle = 0f;
            Brake = 0f;
            Handbrake = false;
            ResetTransient();
        }
    }
}