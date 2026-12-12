using UnityEngine;
using System;

namespace NeonRush.Systems
{
    public sealed class WantedSystem : MonoBehaviour
    {
        public static WantedSystem Instance { get; private set; }
        public int Stars { get; private set; }
        public event Action<int> OnStarsChanged;
        private float unseenTimer;
        private bool playerVisible;

        private void Awake() => Instance = this;

        public void AddWanted(int amount = 1)
        {
            int next = Mathf.Clamp(Stars + amount, 0, 5);
            if (next == Stars) return;
            Stars = next;
            unseenTimer = 0f;
            OnStarsChanged?.Invoke(Stars);
        }

        public void SetPlayerVisible(bool visible)
        {
            playerVisible = visible;
            if (visible) unseenTimer = 0f;
        }

        public void ClearAfterDeath()
        {
            Stars = 0;
            unseenTimer = 0f;
            OnStarsChanged?.Invoke(Stars);
        }

        private void Update()
        {
            if (Stars <= 0 || playerVisible) return;
            unseenTimer += Time.deltaTime;
            if (unseenTimer >= 45f)
            {
                Stars = 0;
                unseenTimer = 0f;
                OnStarsChanged?.Invoke(Stars);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}