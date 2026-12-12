using UnityEngine;
using NeonRush.InputSystem;

namespace NeonRush.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Header("Wheel setup: front left, front right, rear left, rear right")]
        public WheelCollider[] Wheels = new WheelCollider[4];
        public Transform[] WheelVisuals = new Transform[4];

        [Header("Powertrain")]
        public float EngineTorque = 460f;
        public float IdleRPM = 850f;
        public float MaxRPM = 6500f;
        public float ShiftUpRPM = 5900f;
        public float ShiftDownRPM = 1900f;
        public float FinalDrive = 3.45f;
        public float ReverseRatio = -3.1f;
        public float[] GearRatios = { 3.45f, 2.15f, 1.48f, 1.12f, 0.86f, 0.68f };
        public bool AutomaticTransmission = true;
        public bool AllWheelDrive;
        public bool FrontWheelDrive;

        [Header("Handling")]
        public float MaxSteerAngle = 32f;
        public float HighSpeedSteerAngle = 10f;
        public float BrakeTorque = 3200f;
        public float HandbrakeTorque = 5200f;
        public float Downforce = 42f;
        public float TractionControl = 0.65f;
        public bool ABS = true;
        public float SuspensionSpring = 36000f;
        public float SuspensionDamper = 4600f;
        public float TireGripMultiplier = 1f;

        private Rigidbody body;
        private float engineRPM;
        private int currentGear = 1;
        private float steerInput;
        private float throttleInput;
        private float brakeInput;
        private bool handbrakeInput;
        private bool brakeWasPressed;

        public string VehicleId = "starter_sedan";
        public Rigidbody Body => body;
        public bool IsPlayerControlled { get; set; }
        public float SpeedKmh => body == null ? 0f : body.linearVelocity.magnitude * 3.6f;
        public float EngineRPM => engineRPM;
        public int CurrentGear => currentGear;
        public float SteeringInput => steerInput;
        public float ThrottleInput => throttleInput;
        public float BrakeInput => brakeInput;
        public bool IsGrounded
        {
            get
            {
                if (Wheels == null) return false;
                foreach (WheelCollider wheel in Wheels)
                    if (wheel != null && wheel.isGrounded) return true;
                return false;
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = 1480f;
            body.centerOfMass = new Vector3(0f, -0.48f, 0.05f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.maxAngularVelocity = 7f;
            engineRPM = IdleRPM;
            ConfigureWheels();
        }

        public void RefreshWheelSetup() => ConfigureWheels();

        private void ConfigureWheels()
        {
            if (Wheels == null) return;
            foreach (WheelCollider wheel in Wheels)
            {
                if (wheel == null) continue;
                wheel.ConfigureVehicleSubsteps(5f, 12, 15);
                JointSpring spring = wheel.suspensionSpring;
                spring.spring = SuspensionSpring;
                spring.damper = SuspensionDamper;
                spring.targetPosition = 0.52f;
                wheel.suspensionSpring = spring;
                WheelFrictionCurve forward = wheel.forwardFriction;
                forward.extremumSlip = 0.4f;
                forward.extremumValue = 1f;
                forward.asymptoteSlip = 0.8f;
                forward.asymptoteValue = 0.72f;
                forward.stiffness = 1.15f;
                wheel.forwardFriction = forward;
                WheelFrictionCurve sideways = wheel.sidewaysFriction;
                sideways.extremumSlip = 0.22f;
                sideways.extremumValue = 1f;
                sideways.asymptoteSlip = 0.5f;
                sideways.asymptoteValue = 0.75f;
                sideways.stiffness = 1.2f;
                wheel.sidewaysFriction = sideways;
            }
        }

        private void FixedUpdate()
        {
            ReadInput();
            ApplySteering();
            ApplyPowertrain();
            ApplyBrakes();
            ApplySurfaceGrip();
            UpdateWheelVisuals();
            body.AddForce(-transform.up * Downforce * body.linearVelocity.sqrMagnitude * 0.08f, ForceMode.Force);
        }

        private void ReadInput()
        {
            steerInput = IsPlayerControlled ? MobileInput.Steer : 0f;
            throttleInput = IsPlayerControlled ? MobileInput.Throttle : 0f;
            brakeInput = IsPlayerControlled ? MobileInput.Brake : 0f;
            handbrakeInput = IsPlayerControlled && MobileInput.Handbrake;

            if (!IsPlayerControlled) return;
            float keyboardSteer = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(keyboardSteer) > 0.01f) steerInput = keyboardSteer;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) throttleInput = 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) brakeInput = 1f;
            handbrakeInput |= Input.GetKey(KeyCode.Space);
            steerInput = Mathf.Clamp(steerInput, -1f, 1f);
            throttleInput = Mathf.Clamp01(throttleInput);
            brakeInput = Mathf.Clamp01(brakeInput);
        }

        private void ApplySteering()
        {
            float speedFactor = Mathf.InverseLerp(0f, 180f, SpeedKmh);
            float maxAngle = Mathf.Lerp(MaxSteerAngle, HighSpeedSteerAngle, speedFactor);
            float angle = steerInput * maxAngle;
            if (Wheels.Length >= 2)
            {
                Wheels[0].steerAngle = angle;
                Wheels[1].steerAngle = angle;
            }
        }

        private void ApplyPowertrain()
        {
            float drivenWheelRPM = GetDrivenWheelRPM();
            if (AutomaticTransmission && brakeInput > 0.82f && !brakeWasPressed && SpeedKmh < 1.5f)
                currentGear = currentGear < 0 ? 1 : -1;
            brakeWasPressed = brakeInput > 0.82f;
            float ratio = currentGear == 0 ? 0f : (currentGear < 0 ? ReverseRatio : GearRatios[Mathf.Clamp(currentGear - 1, 0, GearRatios.Length - 1)]);
            float wheelBasedRPM = Mathf.Abs(drivenWheelRPM * ratio * FinalDrive);
            float freeRevRPM = IdleRPM + throttleInput * (MaxRPM - IdleRPM) * 0.58f;
            float targetRPM = Mathf.Abs(drivenWheelRPM) > 5f && ratio != 0f ? Mathf.Max(IdleRPM, wheelBasedRPM) : freeRevRPM;
            engineRPM = Mathf.Lerp(engineRPM, Mathf.Clamp(targetRPM, IdleRPM, MaxRPM), Time.fixedDeltaTime * 7f);

            if (AutomaticTransmission && GearRatios != null && GearRatios.Length > 0 && currentGear > 0)
            {
                if (engineRPM > ShiftUpRPM && currentGear < GearRatios.Length) currentGear++;
                else if (engineRPM < ShiftDownRPM && currentGear > 1) currentGear--;
                ratio = GearRatios[Mathf.Clamp(currentGear - 1, 0, GearRatios.Length - 1)];
            }

            float rpmFactor = Mathf.Clamp01(1f - Mathf.Pow((engineRPM / MaxRPM) - 0.72f, 2f));
            VehicleDamage damageState = GetComponent<VehicleDamage>();
            float condition = damageState != null ? damageState.PerformanceMultiplier : 1f;
            FuelSystem fuel = GetComponent<FuelSystem>();
            float fuelFactor = fuel != null && fuel.IsEmpty ? 0f : 1f;
            float torque = EngineTorque * condition * fuelFactor * Mathf.Lerp(0.65f, 1f, rpmFactor) * ratio * FinalDrive * throttleInput;
            int drivenCount = AllWheelDrive ? Wheels.Length : Mathf.Max(1, Wheels.Length - 2);
            float perWheelTorque = torque / drivenCount;

            for (int i = 0; i < Wheels.Length; i++)
            {
                WheelCollider wheel = Wheels[i];
                if (wheel == null) continue;
                bool driven = AllWheelDrive || (FrontWheelDrive ? i < 2 : i >= 2);
                float appliedTorque = driven ? perWheelTorque : 0f;
                if (driven && TractionControl > 0f && wheel.isGrounded && SpeedKmh > 8f)
                {
                    wheel.GetGroundHit(out WheelHit hit);
                    float slip = Mathf.Abs(hit.forwardSlip);
                    if (slip > 0.35f) appliedTorque *= Mathf.Lerp(1f, 0.35f, Mathf.Clamp01((slip - 0.35f) * TractionControl * 2f));
                }
                wheel.motorTorque = appliedTorque;
            }
        }

        private float GetDrivenWheelRPM()
        {
            if (Wheels == null || Wheels.Length == 0) return 0f;
            float total = 0f;
            int count = 0;
            for (int i = 0; i < Wheels.Length; i++)
            {
                if (Wheels[i] == null || (!AllWheelDrive && (FrontWheelDrive ? i >= 2 : i < 2))) continue;
                total += Wheels[i].rpm;
                count++;
            }
            return count == 0 ? 0f : total / count;
        }

        private void ApplyBrakes()
        {
            for (int i = 0; i < Wheels.Length; i++)
            {
                WheelCollider wheel = Wheels[i];
                if (wheel == null) continue;
                float torque = brakeInput * BrakeTorque;
                if (handbrakeInput && i >= 2) torque = HandbrakeTorque;
                if (ABS && brakeInput > 0.1f && wheel.isGrounded)
                {
                    wheel.GetGroundHit(out WheelHit hit);
                    if (Mathf.Abs(hit.forwardSlip) > 0.45f) torque *= 0.55f;
                }
                wheel.brakeTorque = torque;

            }
        }

        private void ApplySurfaceGrip()
        {
            float wetness = NeonRush.Systems.WeatherController.Instance != null
                ? NeonRush.Systems.WeatherController.Instance.Wetness : 0f;
            float wetGrip = Mathf.Lerp(1f, 0.68f, Mathf.Clamp01(wetness));
            float upgradeGrip = Mathf.Max(0.5f, TireGripMultiplier);

            for (int i = 0; i < Wheels.Length; i++)
            {
                WheelCollider wheel = Wheels[i];
                if (wheel == null) continue;

                WheelFrictionCurve forward = wheel.forwardFriction;
                forward.stiffness = 1.15f * upgradeGrip * wetGrip;
                wheel.forwardFriction = forward;

                WheelFrictionCurve sideways = wheel.sidewaysFriction;
                float baseGrip = handbrakeInput && i >= 2 ? 0.58f : 1.2f;
                sideways.stiffness = baseGrip * upgradeGrip * wetGrip;
                wheel.sidewaysFriction = sideways;
            }
        }

        private void UpdateWheelVisuals()
        {
            if (WheelVisuals == null) return;
            for (int i = 0; i < Wheels.Length && i < WheelVisuals.Length; i++)
            {
                if (Wheels[i] == null || WheelVisuals[i] == null) continue;
                Wheels[i].GetWorldPose(out Vector3 position, out Quaternion rotation);
                WheelVisuals[i].SetPositionAndRotation(position, rotation);
            }
        }

        public void SetGear(int gear)
        {
            if (AutomaticTransmission) return;
            currentGear = Mathf.Clamp(gear, -1, GearRatios.Length);
        }
    }
}