using UnityEngine;
using NeonRush.Systems;
using NeonRush.Player;

namespace NeonRush.AI
{
    public sealed class PoliceController : MonoBehaviour
    {
        public Transform Target;
        public PlayerController Player;
        public Vector3[] PatrolPoints;
        public float DetectRange = 42f;
        public float PursuitSpeed = 11f;
        public float PatrolSpeed = 4f;
        public float TurnSpeed = 2.6f;
        public LayerMask ObstacleMask = ~0;

        private bool pursuing;
        private int patrolIndex;
        private Light redLight;
        private Light blueLight;
        private Renderer redLampRenderer;
        private Renderer blueLampRenderer;

        private void Start()
        {
            CreateSirenLights();
        }

        private void Update()
        {
            UpdateSiren();
            if (Player != null)
            {
                if (Player.IsDriving && Player.CurrentVehicle != null) Target = Player.CurrentVehicle.transform;
                else Target = Player.transform;
            }

            if (Target == null || WantedSystem.Instance == null || WantedSystem.Instance.Stars <= 0)
            {
                pursuing = false;
                if (WantedSystem.Instance != null) WantedSystem.Instance.SetPlayerVisible(false);
                Patrol();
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
            if (!pursuing) { Patrol(); return; }

            MoveTowards(Target.position, PursuitSpeed);
        }

        private void Patrol()
        {
            if (PatrolPoints == null || PatrolPoints.Length == 0) return;
            Vector3 point = PatrolPoints[patrolIndex];
            Vector3 flat = point - transform.position;
            flat.y = 0f;
            if (flat.magnitude < 3f)
            {
                patrolIndex = (patrolIndex + 1) % PatrolPoints.Length;
                return;
            }
            MoveTowards(point, PatrolSpeed);
        }

        private void MoveTowards(Vector3 destination, float speed)
        {
            Vector3 flat = destination - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.25f) return;
            Quaternion look = Quaternion.LookRotation(flat.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * TurnSpeed);
            transform.position += transform.forward * speed * Time.deltaTime;
        }

        private void CreateSirenLights()
        {
            redLight = CreateEmergencyLight("Siren_Red", new Color(1f, 0.025f, 0.015f), new Vector3(-0.45f, 1.84f, 0f));
            blueLight = CreateEmergencyLight("Siren_Blue", new Color(0.02f, 0.22f, 1f), new Vector3(0.45f, 1.84f, 0f));
        }

        private Light CreateEmergencyLight(string lightName, Color color, Vector3 localPosition)
        {
            GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lamp.name = lightName;
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = localPosition;
            lamp.transform.localScale = new Vector3(0.52f, 0.16f, 0.34f);
            Collider collider = lamp.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.8f);
            }
            Renderer lampRenderer = lamp.GetComponent<Renderer>();
            lampRenderer.sharedMaterial = material;
            lampRenderer.enabled = false;
            if (lightName.Contains("Red")) redLampRenderer = lampRenderer;
            else blueLampRenderer = lampRenderer;
            Light light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.range = 8f;
            light.intensity = 0f;
            return light;
        }

        private void UpdateSiren()
        {
            if (redLight == null || blueLight == null) return;
            bool active = pursuing && WantedSystem.Instance != null && WantedSystem.Instance.Stars > 0;
            float pulse = Mathf.Sin(Time.time * 14f) > 0f ? 1f : 0f;
            bool redActive = active && pulse > 0f;
            bool blueActive = active && pulse <= 0f;
            redLight.intensity = redActive ? 2.8f : 0f;
            blueLight.intensity = blueActive ? 2.8f : 0f;
            if (redLampRenderer != null) redLampRenderer.enabled = redActive;
            if (blueLampRenderer != null) blueLampRenderer.enabled = blueActive;
        }
    }
}