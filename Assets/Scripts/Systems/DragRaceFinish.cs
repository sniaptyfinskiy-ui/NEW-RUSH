using UnityEngine;
using NeonRush.Vehicles;

namespace NeonRush.Systems
{
    [RequireComponent(typeof(Collider))]
    public sealed class DragRaceFinish : MonoBehaviour
    {
        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            VehicleController vehicle = other.GetComponentInParent<VehicleController>();
            if (vehicle != null && vehicle.IsPlayerControlled) DragRaceEvent.Finish(vehicle);
        }
    }
}