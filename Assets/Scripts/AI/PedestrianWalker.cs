using UnityEngine;
using NeonRush.Systems;
using NeonRush.Vehicles;

namespace NeonRush.AI
{
    public sealed class PedestrianWalker : MonoBehaviour
    {
        public Vector3[] Waypoints;
        public float Speed = 1.35f;
        private int index;

        private void Update()
        {
            if (Waypoints == null || Waypoints.Length == 0) return;
            Vector3 target = Waypoints[index];
            Vector3 delta = target - transform.position;
            delta.y = 0f;
            if (delta.magnitude < 0.35f)
            {
                index = (index + 1) % Waypoints.Length;
                return;
            }
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(delta.normalized), Time.deltaTime * 4f);
            transform.position += delta.normalized * Speed * Time.deltaTime;
        }

        private void OnCollisionEnter(Collision collision)
        {
            VehicleController vehicle = collision.collider.GetComponentInParent<VehicleController>();
            if (vehicle != null && collision.relativeVelocity.magnitude > 4f && WantedSystem.Instance != null)
                WantedSystem.Instance.AddWanted(2);
        }
    }
}