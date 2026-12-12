using System.Collections.Generic;
using UnityEngine;

namespace NeonRush.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleDamage : MonoBehaviour
    {
        private sealed class PanelState
        {
            public Transform Transform;
            public Vector3 Position;
            public Vector3 Scale;
            public Quaternion Rotation;
        }

        public float DamageThreshold = 7f;
        public float Health = 100f;
        public bool IsDestroyed => Health <= 0f;
        public float DamagePercent => 100f - Health;
        public float PerformanceMultiplier => Mathf.Lerp(0.45f, 1f, Health / 100f);

        private readonly List<PanelState> panels = new List<PanelState>();

        private void Awake() => CaptureBaseline();

        public void CaptureBaseline()
        {
            panels.Clear();
            foreach (Transform child in GetComponentsInChildren<Transform>())
            {
                string name = child.name;
                if (name.Contains("Body") || name.Contains("Hood") || name.Contains("Deck") ||
                    name.Contains("Bumper") || name.Contains("Roof") || name.Contains("Pillar"))
                {
                    panels.Add(new PanelState
                    {
                        Transform = child,
                        Position = child.localPosition,
                        Scale = child.localScale,
                        Rotation = child.localRotation
                    });
                }
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            float impact = collision.relativeVelocity.magnitude;
            if (impact < DamageThreshold) return;

            float damage = (impact - DamageThreshold) * 2.2f;
            Health = Mathf.Max(0f, Health - damage);
            if (collision.contactCount > 0)
            {
                ContactPoint contact = collision.GetContact(0);
                DeformNearestPanel(contact.point, contact.normal, damage);
                CreateDebris(contact.point, contact.normal, Mathf.Clamp(damage * 0.07f, 0.08f, 0.45f));
            }
        }

        private void DeformNearestPanel(Vector3 worldPoint, Vector3 worldNormal, float damage)
        {
            if (panels.Count == 0) return;
            Vector3 localPoint = transform.InverseTransformPoint(worldPoint);
            Vector3 localNormal = transform.InverseTransformDirection(worldNormal).normalized;
            PanelState nearest = null;
            float bestDistance = float.MaxValue;
            foreach (PanelState panel in panels)
            {
                if (panel.Transform == null) continue;
                float distance = Vector3.Distance(panel.Transform.localPosition, localPoint);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = panel;
                }
            }
            if (nearest == null || bestDistance > 2.2f) return;

            float amount = Mathf.Clamp(damage * 0.0025f, 0.008f, 0.12f);
            nearest.Transform.localPosition -= localNormal * amount;
            nearest.Transform.localScale = Vector3.Scale(nearest.Transform.localScale, new Vector3(1f - amount * 0.35f, 1f - amount, 1f - amount * 0.35f));
            nearest.Transform.localRotation = nearest.Transform.localRotation * Quaternion.Euler(
                Random.Range(-amount * 28f, amount * 28f),
                Random.Range(-amount * 20f, amount * 20f),
                Random.Range(-amount * 28f, amount * 28f));
        }

        public void Repair()
        {
            Health = 100f;
            foreach (PanelState panel in panels)
            {
                if (panel.Transform == null) continue;
                panel.Transform.localPosition = panel.Position;
                panel.Transform.localScale = panel.Scale;
                panel.Transform.localRotation = panel.Rotation;
            }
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