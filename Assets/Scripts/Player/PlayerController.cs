using UnityEngine;
using NeonRush.InputSystem;
using NeonRush.Vehicles;
using NeonRush.World;
using NeonRush.Systems;

namespace NeonRush.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        public float MoveSpeed = 4.4f;
        public float RotationSpeed = 12f;
        private CharacterController character;
        private VehicleController nearbyVehicle;
        private InteriorPortal nearbyPortal;
        private bool driving;
        private Camera viewCamera;

        public bool IsDriving => driving;
        public VehicleController CurrentVehicle => driving ? nearbyVehicle : null;
        public bool CanEnterVehicle => !driving && nearbyVehicle != null;

        public void RegisterVehicle(VehicleController vehicle)
        {
            nearbyVehicle = vehicle;
        }

        public void ForceExitVehicle()
        {
            if (driving) ExitVehicle();
        }
        public string InteractionHint
        {
            get
            {
                if (driving)
                {
                    if (GarageServicePoint.IsVehicleInServiceZone(nearbyVehicle)) return "ENTER — РЕМОНТ ₽2 500";
                    if (FuelStation.IsVehicleAtStation(nearbyVehicle)) return "ENTER — ЗАПРАВИТЬСЯ";
                    if (CarMeetZone.NearbyZone != null) return "ENTER — АВТОСЛЁТ";
                    if (DriftEventZone.NearbyZone != null) return "ENTER — ДРИФТ-ЗАЕЗД";
                    if (DragRaceEvent.IsRacing) return "ДРЭГ-ЗАЕЗД — ФИНИШ";
                    return "ENTER — ВЫЙТИ ИЗ АВТО";
                }
                if (nearbyPortal != null)
                    return nearbyPortal.Property != null ? nearbyPortal.Property.GetPrompt() : "ENTER — ВОЙТИ";
                if (nearbyVehicle != null) return "ENTER — СЕСТЬ В АВТО";
                return "";
            }
        }

        private void Awake()
        {
            character = GetComponent<CharacterController>();
            viewCamera = Camera.main;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E)) MobileInput.InteractPressed = true;
            if (MobileInput.InteractPressed)
            {
                MobileInput.InteractPressed = false;
                if (driving)
                {
                    if (GarageServicePoint.IsVehicleInServiceZone(nearbyVehicle))
                        GarageServicePoint.Instance?.Repair(nearbyVehicle);
                    else if (FuelStation.IsVehicleAtStation(nearbyVehicle))
                        FuelStation.Instance?.Refuel(nearbyVehicle);
                    else if (CarMeetZone.NearbyZone != null)
                        CarMeetZone.NearbyZone.Register(nearbyVehicle);
                    else if (DriftEventZone.NearbyZone != null)
                        DriftEventZone.NearbyZone.ToggleEvent(nearbyVehicle);
                    else ExitVehicle();
                }
                else if (nearbyPortal != null && nearbyPortal.Activate(transform)) nearbyPortal = null;
                else if (nearbyVehicle != null) EnterVehicle(nearbyVehicle);
            }

            if (driving) return;
            if (viewCamera == null) viewCamera = Camera.main;

            float x = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f ? Input.GetAxisRaw("Horizontal") : MobileInput.Steer;
            float z = Input.GetAxisRaw("Vertical");
            if (Mathf.Abs(z) < 0.01f)
                z = MobileInput.Throttle > 0.1f ? 1f : (MobileInput.Brake > 0.1f ? -1f : 0f);

            Vector3 forward = viewCamera != null ? viewCamera.transform.forward : transform.forward;
            Vector3 right = viewCamera != null ? viewCamera.transform.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 direction = forward * z + right * x;
            if (direction.sqrMagnitude > 1f) direction.Normalize();
            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * RotationSpeed);
            }

            Vector3 velocity = direction * MoveSpeed;
            velocity.y = -2f;
            character.Move(velocity * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            InteriorPortal portal = other.GetComponentInParent<InteriorPortal>();
            if (portal != null) nearbyPortal = portal;
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null && !vehicle.IsPlayerControlled) nearbyVehicle = vehicle;
        }

        private void OnTriggerExit(Collider other)
        {
            InteriorPortal portal = other.GetComponentInParent<InteriorPortal>();
            if (portal != null && portal == nearbyPortal) nearbyPortal = null;
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null && vehicle == nearbyVehicle && !driving) nearbyVehicle = null;
        }

        private void EnterVehicle(VehicleController vehicle)
        {
            if (vehicle == null || Vector3.Distance(transform.position, vehicle.transform.position) > 4f) return;
            driving = true;
            nearbyVehicle = vehicle;
            vehicle.IsPlayerControlled = true;
            character.enabled = false;
            transform.SetParent(vehicle.transform, false);
            transform.localPosition = new Vector3(-0.42f, 1.15f, 0.25f);
            transform.localRotation = Quaternion.identity;
            foreach (Renderer renderer in GetComponentsInChildren<Renderer>()) renderer.enabled = false;
        }

        private void ExitVehicle()
        {
            if (nearbyVehicle == null) return;
            VehicleController oldVehicle = nearbyVehicle;
            oldVehicle.IsPlayerControlled = false;
            transform.SetParent(null, true);
            transform.position = oldVehicle.transform.position + oldVehicle.transform.right * 2.1f + Vector3.up * 0.1f;
            transform.rotation = Quaternion.Euler(0f, oldVehicle.transform.eulerAngles.y, 0f);
            foreach (Renderer renderer in GetComponentsInChildren<Renderer>()) renderer.enabled = true;
            character.enabled = true;
            driving = false;
            nearbyVehicle = oldVehicle;
            MobileInput.ResetAll();
        }
    }
}