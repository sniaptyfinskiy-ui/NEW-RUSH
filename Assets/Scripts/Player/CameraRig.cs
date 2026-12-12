using UnityEngine;
using NeonRush.InputSystem;
using NeonRush.Player;
using NeonRush.Vehicles;
using UnityEngine.EventSystems;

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
        private float photoDistance = 9f;
        private Camera cameraComponent;

        private void Awake()
        {
            cameraComponent = GetComponent<Camera>();
            cameraComponent.nearClipPlane = 0.08f;
            cameraComponent.allowDynamicResolution = true;
        }

        private void LateUpdate()
        {
            if (MobileInput.CameraPressed || Input.GetKeyDown(KeyCode.C))
            {
                FirstPerson = !FirstPerson;
                MobileInput.CameraPressed = false;
            }

            bool inCar = Player != null && Player.IsDriving && Player.CurrentVehicle != null;
            Transform target = inCar ? Player.CurrentVehicle.transform : (Player != null ? Player.transform : null);
            if (target == null) return;

            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, Time.deltaTime * 5f);
            if (PhotoModeController.IsActive)
            {
                UpdatePhotoCamera(target, inCar);
                return;
            }
            cameraComponent.fieldOfView = 60f;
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

        private void UpdatePhotoCamera(Transform target, bool inCar)
        {
            if (cameraComponent != null) cameraComponent.fieldOfView = 38f;
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            yaw += mouseX * 3.2f;
            pitch = Mathf.Clamp(pitch - mouseY * 3.2f, -12f, 65f);

            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId);
                if (touch.phase == TouchPhase.Moved && !overUi)
                {
                    yaw += touch.deltaPosition.x * 0.12f;
                    pitch = Mathf.Clamp(pitch - touch.deltaPosition.y * 0.12f, -12f, 65f);
                }
            }

            Vector3 focus = target.position + Vector3.up * (inCar ? 1.15f : 1.4f);
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 direction = -orbit * Vector3.forward;
            Vector3 desired = focus + direction * photoDistance;
            if (Physics.SphereCast(focus, 0.2f, direction, out RaycastHit hit, photoDistance, ~0, QueryTriggerInteraction.Ignore))
                desired = focus + direction * Mathf.Max(0.7f, hit.distance - 0.15f);
            transform.position = Vector3.Lerp(transform.position, desired, Time.unscaledDeltaTime * 8f);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(focus - transform.position), Time.unscaledDeltaTime * 8f);
        }
    }
}