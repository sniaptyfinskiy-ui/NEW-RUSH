using UnityEngine;

namespace NeonRush.Vehicles
{
    [RequireComponent(typeof(VehicleController))]
    public sealed class DriftScoring : MonoBehaviour
    {
        public float MinimumSpeedKmh = 25f;
        public float MinimumSlip = 0.22f;
        public float PointsPerSecond = 80f;
        public int TotalPoints { get; private set; }
        public bool IsDrifting { get; private set; }
        private VehicleController vehicle;
        private float combo;

        private void Awake() => vehicle = GetComponent<VehicleController>();

        private void FixedUpdate()
        {
            bool slipping = false;
            if (vehicle.SpeedKmh >= MinimumSpeedKmh)
            {
                foreach (WheelCollider wheel in vehicle.Wheels)
                {
                    if (wheel != null && wheel.GetGroundHit(out WheelHit hit) && Mathf.Abs(hit.sidewaysSlip) >= MinimumSlip)
                    {
                        slipping = true;
                        break;
                    }
                }
            }

            IsDrifting = slipping;
            if (slipping)
            {
                combo += Time.fixedDeltaTime;
                TotalPoints += Mathf.RoundToInt(PointsPerSecond * Time.fixedDeltaTime * Mathf.Clamp(vehicle.SpeedKmh / 60f, 0.5f, 2.5f));
            }
            else combo = Mathf.Max(0f, combo - Time.fixedDeltaTime * 2f);
        }
    }
}