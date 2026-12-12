using UnityEngine;
using NeonRush.InputSystem;
using NeonRush.Player;
using NeonRush.Vehicles;

namespace NeonRush.CameraSystem
{
    public sealed class CameraRig : MonoBehaviour
    {
        public PlayerController Player;
        public VehicleController Vehicle;
        public bool FirstPerson;
        public float FollowDistance = 6.5f;
        public float FollowHeight = 2.6f;
        private float yaw;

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
                Vector3 local = inCar ? new Vector3(0f, 1.25f, 0.32f) : new Vector3(0f, 1.55f, 0.05f);
                transform.position = target.TransformPoint(local);
                transform.rotation = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
            }
            else
            {
                Vector3 desired = target.position - target.forward * FollowDistance + Vector3.up * FollowHeight;
                transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * 7f);
                transform.LookAt(target.position + Vector3.up * 1.1f);
            }
        }
    }
}