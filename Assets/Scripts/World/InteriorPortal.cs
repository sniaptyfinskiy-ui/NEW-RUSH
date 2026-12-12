using UnityEngine;

namespace NeonRush.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class InteriorPortal : MonoBehaviour
    {
        public Transform Destination;
        public string LocationName = "Interior";
        public HomeProperty Property;
        public Light[] RoomLights;

        private void Reset()
        {
            Collider portalCollider = GetComponent<Collider>();
            portalCollider.isTrigger = true;
        }

        public bool Activate(Transform actor)
        {
            if (actor == null || Destination == null) return false;
            if (Property != null && !Property.TryPurchase()) return false;
            if (RoomLights != null)
            {
                bool enteringRoom = LocationName != "Street";
                foreach (Light roomLight in RoomLights)
                    if (roomLight != null) roomLight.enabled = enteringRoom;
            }
            CharacterController controller = actor.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            actor.SetParent(null, true);
            actor.SetPositionAndRotation(Destination.position, Destination.rotation);
            if (controller != null) controller.enabled = true;
            return true;
        }
    }
}