using UnityEngine;
using NeonRush.Systems;
using NeonRush.Vehicles;

namespace NeonRush.AI
{
    public sealed class TrafficVehicle : MonoBehaviour
    {
        public Vector3 Direction = Vector3.forward;
        public Vector3[] Waypoints;
        public float Speed = 7f;
        private int waypointIndex;
        private float currentSpeed;

        private void Start() => currentSpeed = Speed;

        private void Update()
        {
            if (Waypoints != null && Waypoints.Length > 0)
            {
                Vector3 delta = Waypoints[waypointIndex] - transform.position;
                delta.y = 0f;
                if (delta.magnitude < 2f)
                {
                    waypointIndex = (waypointIndex + 1) % Waypoints.Length;
                    return;
                }
                Direction = delta.normalized;
            }
            float targetSpeed = TrafficSignal.ShouldStop(transform.position, Direction) ? 0f : Speed;
            float acceleration = targetSpeed < currentSpeed ? 12f : 4f;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(Direction), Time.deltaTime * 4f);
            transform.position += Direction.normalized * currentSpeed * Time.deltaTime;
        }

        private void OnCollisionEnter(Collision collision)
        {
            VehicleController vehicle = collision.collider.GetComponentInParent<VehicleController>();
            if (vehicle != null && collision.relativeVelocity.magnitude > 6f && WantedSystem.Instance != null)
                WantedSystem.Instance.AddWanted(1);
        }
    }
}