using UnityEngine;
using NeonRush.InputSystem;
using NeonRush.Player;
using NeonRush.Vehicles;

namespace NeonRush.CameraSystem
{
    [RequireComponent(typeof(Camera))]
    public sealed class CameraRig : MonoBehaviour
    {
        public PlayerController Player;
        public VehicleController Vehicle;
        public bool FirstPerson;
        public float FollowDistance = 6.8f;
        public float FollowHeight = 2.8f;
        public float FollowSmooth = 8f;
        public float LookSensitivity = 2f;
        private float yaw;
        private float pitch = 8f;
        private Camera cameraComponent;

        private void Awake()
        {
            cameraComponent = GetComponent<Camera>();
            cameraComponent.nearClipPlane = 0.08f;
        }

        private void LateUpdate()
        {
            if (MobileInput.CameraPressed)
            {
                FirstPerson = !FirstPerson;
                MobileInput.CameraPressed = false;
            }

            bool inCar = Player != null && Player.IsDriving && Player.CurrentVehicle != null;
            Transform target = inCar ? Player.CurrentVehicle.transform : (Player != null ? Player.transform : null);
            if (target == null) return;

            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, Time.deltaTime * 5f);
            if (FirstPerson)
            {
                Vector3 local = inCar ? new Vector3(-0.42f, 1.42f, 0.42f) : new Vector3(0f, 1.55f, 0.05f);
                transform.position = target.TransformPoint(local);
                transform.rotation = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
                return;
            }

            float orbitYaw = yaw + Input.GetAxis("Mouse X") * LookSensitivity;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * LookSensitivity, -5f, 28f);
            Vector3 focus = target.position + Vector3.up * (inCar ? 1.1f : 1.35f);
            Quaternion orbit = Quaternion.Euler(pitch, orbitYaw, 0f);
            Vector3 desired = focus - orbit * Vector3.forward * FollowDistance + Vector3.up * FollowHeight * 0.25f;

            Vector3 direction = desired - focus;
            float distance = direction.magnitude;
            if (Physics.SphereCast(focus, 0.22f, direction.normalized, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
                desired = focus + direction.normalized * Mathf.Max(0.65f, hit.distance - 0.18f);

            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * FollowSmooth);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(focus - transform.position), Time.deltaTime * FollowSmooth);
        }
    }
}