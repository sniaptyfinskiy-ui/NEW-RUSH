using UnityEngine;

namespace NeonRush.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleDamage : MonoBehaviour
    {
        public float DamageThreshold = 7f;
        public float Health = 100f;
        public bool IsDestroyed => Health <= 0f;
        public float DamagePercent => 100f - Health;

        private void OnCollisionEnter(Collision collision)
        {
            float impact = collision.relativeVelocity.magnitude;
            if (impact < DamageThreshold) return;
            float damage = (impact - DamageThreshold) * 2.2f;
            Health = Mathf.Max(0f, Health - damage);
            if (collision.contactCount > 0)
            {
                ContactPoint contact = collision.GetContact(0);
                CreateDebris(contact.point, contact.normal, Mathf.Clamp(damage * 0.07f, 0.08f, 0.45f));
            }
        }

        public void Repair()
        {
            Health = 100f;
        }

        private void CreateDebris(Vector3 point, Vector3 normal, float scale)
        {
            if (Random.value > 0.35f) return;
            GameObject debris = GameObject.CreatePrimitive(PrimitiveType.Cube);
            debris.name = "Vehicle_Damage_Debris";
            debris.transform.position = point;
            debris.transform.localScale = Vector3.one * scale;
            Rigidbody rb = debris.AddComponent<Rigidbody>();
            rb.mass = 2f;
            rb.AddForce((normal + Vector3.up) * 3f, ForceMode.Impulse);
            Destroy(debris, 8f);
        }
    }
}