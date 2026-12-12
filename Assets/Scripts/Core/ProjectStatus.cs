using UnityEngine;

namespace NeonRush.Core
{
    public sealed class ProjectStatus : MonoBehaviour
    {
        private float autosaveTimer;

        private void Update()
        {
            autosaveTimer += Time.unscaledDeltaTime;
            if (autosaveTimer < 20f) return;
            autosaveTimer = 0f;
            var player = FindObjectOfType<NeonRush.Player.PlayerController>();
            if (player != null && !player.IsDriving)
                SaveSystem.SavePosition(player.transform.position);
            else if (player != null && player.CurrentVehicle != null)
                SaveSystem.SavePosition(player.CurrentVehicle.transform.position);
        }
    }
}