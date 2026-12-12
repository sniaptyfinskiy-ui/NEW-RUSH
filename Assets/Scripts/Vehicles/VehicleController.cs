using UnityEngine;
using NeonRush.InputSystem;

namespace NeonRush.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        public WheelCollider[] Wheels = new WheelCollider[4];
        public Transform[] WheelVisuals = new Transform[4];
        public float MaxMotorTorque = 420f;
        public float MaxSteerAngle = 30f;
        public float BrakeTorque = 2800f;
        public float HandbrakeTorque = 4200f;
        public bool AllWheelDrive;
        public float Downforce = 35f;

        private Rigidbody body;
        public Rigidbody Body => body;
        public bool IsPlayerControlled { get; set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = 1450f;
            body.centerOfMass = new Vector3(0f, -0.42f, 0.02f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            float steer = IsPlayerControlled ? MobileInput.Steer : 0f;
            float throttle = IsPlayerControlled ? MobileInput.Throttle : 0f;
            float brake = IsPlayerControlled ? MobileInput.Brake : 0f;
            bool handbrake = IsPlayerControlled && MobileInput.Handbrake;

            if (IsPlayerControlled)
            {
                steer = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f ? Input.GetAxisRaw("Horizontal") : steer;
                throttle = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : throttle;
                brake = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : brake;
                handbrake |= Input.GetKey(KeyCode.Space);
            }

            for (int i = 0; i < Wheels.Length; i++)
            {
                if (Wheels[i] == null) continue;
                bool front = i < 2;
                bool driven = AllWheelDrive || !front;
                Wheels[i].steerAngle = front ? steer * MaxSteerAngle : 0f;
                Wheels[i].motorTorque = driven ? throttle * MaxMotorTorque : 0f;
                Wheels[i].brakeTorque = brake * BrakeTorque;
                if (handbrake && !front) Wheels[i].brakeTorque = HandbrakeTorque;
                if (WheelVisuals != null && i < WheelVisuals.Length && WheelVisuals[i] != null)
                {
                    Wheels[i].GetWorldPose(out Vector3 pos, out Quaternion rot);
                    WheelVisuals[i].SetPositionAndRotation(pos, rot);
                }
            }

            body.AddForce(-transform.up * Downforce * body.linearVelocity.magnitude, ForceMode.Force);
        }

        public float SpeedKmh => body == null ? 0f : body.linearVelocity.magnitude * 3.6f;
    }
}