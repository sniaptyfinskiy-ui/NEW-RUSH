using UnityEngine;

namespace NeonRush.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class InteriorPortal : MonoBehaviour
    {
        public Transform Destination;
        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if (Destination == null || !other.CompareTag("Player")) return;
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            other.transform.position = Destination.position;
            if (cc != null) cc.enabled = true;
        }
    }
}