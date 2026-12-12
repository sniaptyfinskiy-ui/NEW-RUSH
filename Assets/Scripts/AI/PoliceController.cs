using UnityEngine;
using NeonRush.Systems;
using NeonRush.Player;
using NeonRush.Vehicles;

namespace NeonRush.AI
{
    public sealed class PoliceController : MonoBehaviour
    {
        public Transform Target;
        public PlayerController Player;
        public float DetectRange = 42f;
        public float PursuitSpeed = 11f;
        public float TurnSpeed = 2.6f;
        public LayerMask ObstacleMask = ~0;
        private bool pursuing;

        private void Update()
        {
            if (Player != null)
            {
                if (Player.IsDriving && Player.CurrentVehicle != null) Target = Player.CurrentVehicle.transform;
                else Target = Player.transform;
            }

            if (Target == null || WantedSystem.Instance == null || WantedSystem.Instance.Stars <= 0)
            {
                pursuing = false;
                if (WantedSystem.Instance != null) WantedSystem.Instance.SetPlayerVisible(false);
                return;
            }

            Vector3 origin = transform.position + Vector3.up;
            Vector3 destination = Target.position + Vector3.up;
            Vector3 delta = destination - origin;
            bool blocked = false;
            if (delta.magnitude <= DetectRange && Physics.Raycast(origin, delta.normalized, out RaycastHit hit, delta.magnitude, ObstacleMask, QueryTriggerInteraction.Ignore))
                blocked = hit.transform != Target && !hit.transform.IsChildOf(Target);

            bool visible = delta.magnitude <= DetectRange && !blocked;
            WantedSystem.Instance.SetPlayerVisible(visible);
            if (visible) pursuing = true;
            if (!pursuing) return;

            Vector3 flat = Target.position - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 3f)
            {
                Quaternion look = Quaternion.LookRotation(flat.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * TurnSpeed);
                transform.position += transform.forward * PursuitSpeed * Time.deltaTime;
            }
        }
    }
}