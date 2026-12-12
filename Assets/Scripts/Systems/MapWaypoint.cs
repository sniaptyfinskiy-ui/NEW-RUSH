using UnityEngine;
using NeonRush.Core;

namespace NeonRush.Systems
{
    public static class MapWaypoint
    {
        public static bool IsSet => SaveSystem.Current.hasWaypoint;
        public static Vector3 Position => SaveSystem.Current.waypointPosition;

        public static void Set(Vector3 position)
        {
            SaveSystem.Current.waypointPosition = new Vector3(position.x, 0f, position.z);
            SaveSystem.Current.hasWaypoint = true;
            SaveSystem.Save();
        }

        public static void Clear()
        {
            SaveSystem.Current.hasWaypoint = false;
            SaveSystem.Current.waypointPosition = Vector3.zero;
            SaveSystem.Save();
        }
    }
}