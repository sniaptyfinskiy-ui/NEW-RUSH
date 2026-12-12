using UnityEngine;

namespace NeonRush.AI
{
    public sealed class TrafficVehicle : MonoBehaviour
    {
        public Vector3 Direction = Vector3.forward;
        public float Speed = 7f;
        public float TurnAtDistance = 45f;
        private Vector3 origin;

        private void Start() => origin = transform.position;

        private void Update()
        {
            transform.position += Direction.normalized * Speed * Time.deltaTime;
            if (Vector3.Distance(origin, transform.position) > TurnAtDistance)
            {
                transform.position = origin;
                Direction = Quaternion.Euler(0f, 90f, 0f) * Direction;
            }
        }
    }
}