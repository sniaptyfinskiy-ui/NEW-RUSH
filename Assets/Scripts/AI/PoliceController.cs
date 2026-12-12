using UnityEngine;

namespace NeonRush.AI
{
    public sealed class PoliceController : MonoBehaviour
    {
        public Transform Target;
        public float DetectRange = 35f;
        public float PursuitSpeed = 9f;
        public LayerMask ObstacleMask = ~0;
        private bool pursuing;

        private void Update()
        {
            if (Target == null) return;
            Vector3 origin = transform.position + Vector3.up;
            Vector3 destination = Target.position + Vector3.up;
            Vector3 delta = destination - origin;
            bool blocked = false;
            if (delta.magnitude <= DetectRange && Physics.Raycast(origin, delta.normalized, out RaycastHit hit, delta.magnitude, ObstacleMask))
            {
                blocked = hit.transform != Target && !hit.transform.IsChildOf(Target);
            }
            bool visible = delta.magnitude <= DetectRange && !blocked;
            if (WantedSystem.Instance != null) WantedSystem.Instance.SetPlayerVisible(visible);
            if (visible) pursuing = true;
            if (!pursuing) return;

            Vector3 flat = Target.position - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 3f)
            {
                Quaternion look = Quaternion.LookRotation(flat.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 2f);
                transform.position += transform.forward * PursuitSpeed * Time.deltaTime;
            }
        }
    }
}