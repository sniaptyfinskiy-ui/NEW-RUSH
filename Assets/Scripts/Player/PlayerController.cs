using UnityEngine;
using NeonRush.InputSystem;
using NeonRush.Vehicles;

namespace NeonRush.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        public float MoveSpeed = 4.2f;
        private CharacterController character;
        private VehicleController nearbyVehicle;
        private bool driving;

        public bool IsDriving => driving;
        public VehicleController CurrentVehicle => driving ? nearbyVehicle : null;

        private void Awake() => character = GetComponent<CharacterController>();

        private void Update()
        {
            if (MobileInput.InteractPressed)
            {
                MobileInput.InteractPressed = false;
                if (driving) ExitVehicle();
                else if (nearbyVehicle != null) EnterVehicle(nearbyVehicle);
            }

            if (driving) return;

            float x = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f ? Input.GetAxisRaw("Horizontal") : MobileInput.Steer;
            float z = Input.GetAxisRaw("Vertical");
            if (Mathf.Abs(z) < 0.01f)
                z = MobileInput.Throttle > 0.1f ? 1f : (MobileInput.Brake > 0.1f ? -1f : 0f);
            Vector3 direction = new Vector3(x, 0f, z);
            if (direction.sqrMagnitude > 1f) direction.Normalize();
            Vector3 move = transform.TransformDirection(direction) * MoveSpeed;
            move.y = -1.5f;
            character.Move(move * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null) nearbyVehicle = vehicle;
        }

        private void OnTriggerExit(Collider other)
        {
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null && vehicle == nearbyVehicle) nearbyVehicle = null;
        }

        private void EnterVehicle(VehicleController vehicle)
        {
            driving = true;
            nearbyVehicle = vehicle;
            vehicle.IsPlayerControlled = true;
            character.enabled = false;
            transform.SetParent(vehicle.transform);
            transform.localPosition = new Vector3(0f, 0.2f, 0f);
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        }

        private void ExitVehicle()
        {
            if (nearbyVehicle == null) return;
            VehicleController old = nearbyVehicle;
            old.IsPlayerControlled = false;
            transform.SetParent(null);
            transform.position = old.transform.position + old.transform.right * 2f + Vector3.up * 0.2f;
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = true;
            character.enabled = true;
            driving = false;
            nearbyVehicle = null;
        }
    }
}