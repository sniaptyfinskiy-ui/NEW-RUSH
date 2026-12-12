using System;
using System.IO;
using UnityEngine;

namespace NeonRush.Core
{
    [Serializable]
    public sealed class SaveData
    {
        public int version = 3;
        public string playerName = "нона";
        public int cash = 25000;
        public Vector3 playerPosition = new Vector3(2.5f, 0f, -2f);
        public Vector3 vehiclePosition = new Vector3(0f, 0.05f, 0f);
        public float vehicleRotationY;
        public Vector3 waypointPosition = Vector3.zero;
        public bool hasWaypoint;
        public bool hasVehiclePosition;
        public string selectedVehicle = "starter_sedan";
        public string[] ownedVehicles = { "starter_sedan" };
        public string[] ownedHomes = { };
        public float masterVolume = 1f;
        public float musicVolume = 1f;
        public int graphicsQuality = 2;
        public float resolutionScale = 1f;
        public float timeOfDay = 15f;
        public float vehicleFuel = 55f;
        public int engineUpgrade;
        public int tireUpgrade;
        public int suspensionUpgrade;
        public int paintIndex = -1;
        public bool rain;
    }

    public static class SaveSystem
    {
        private const string SaveFileName = "neonrush_save.json";
        private static SaveData current;
        private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static SaveData Current
        {
            get
            {
                if (current == null) Load();
                return current;
            }
        }

        public static string PlayerName
        {
            get => Current.playerName;
            set => Current.playerName = string.IsNullOrWhiteSpace(value) ? "нона" : value.Trim();
        }

        public static int Cash
        {
            get => Current.cash;
            set => Current.cash = Mathf.Max(0, value);
        }

        public static void Load()
        {
            string backupPath = SavePath + ".bak";
            try
            {
                if (File.Exists(SavePath))
                {
                    current = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
                }
                else if (File.Exists(backupPath))
                {
                    current = JsonUtility.FromJson<SaveData>(File.ReadAllText(backupPath));
                    Debug.LogWarning("NEON RUSH: restored save data from backup.");
                }
                else
                {
                    current = new SaveData();
                    current.cash = PlayerPrefs.GetInt("nr.player.cash", current.cash);
                    current.playerName = PlayerPrefs.GetString("nr.player.name", current.playerName);
                }
            }
            catch (Exception exception)
            {
                Debug.LogError("NEON RUSH save load failed: " + exception.Message);
                try
                {
                    current = File.Exists(backupPath)
                        ? JsonUtility.FromJson<SaveData>(File.ReadAllText(backupPath))
                        : null;
                }
                catch
                {
                    current = null;
                }
            }

            if (current == null) current = new SaveData();
            if (current.version < 1) current.version = 1;
            if (current.version < 2)
            {
                if (!current.hasVehiclePosition)
                    current.vehiclePosition = new Vector3(0f, 0.05f, 0f);
                current.version = 2;
            }
            if (current.version < 3)
            {
                current.waypointPosition = Vector3.zero;
                current.hasWaypoint = false;
                current.version = 3;
            }
            if (current.ownedVehicles == null || current.ownedVehicles.Length == 0)
                current.ownedVehicles = new[] { "starter_sedan" };
            if (current.ownedHomes == null)
                current.ownedHomes = Array.Empty<string>();
            if (string.IsNullOrWhiteSpace(current.selectedVehicle))
                current.selectedVehicle = "starter_sedan";
            if (string.IsNullOrWhiteSpace(current.playerName))
                current.playerName = "нона";
            current.cash = Mathf.Max(0, current.cash);
            current.vehicleFuel = Mathf.Clamp(current.vehicleFuel, 0f, 55f);
            current.resolutionScale = Mathf.Clamp(current.resolutionScale, 0.6f, 1f);
            current.timeOfDay = Mathf.Repeat(current.timeOfDay, 24f);
        }

        public static void Save()
        {
            if (current == null) current = new SaveData();
            try
            {
                string json = JsonUtility.ToJson(current, true);
                string tempPath = SavePath + ".tmp";
                string backupPath = SavePath + ".bak";
                File.WriteAllText(tempPath, json);
                if (File.Exists(SavePath))
                {
                    File.Copy(SavePath, backupPath, true);
                    File.Delete(SavePath);
                }
                File.Move(tempPath, SavePath);
                PlayerPrefs.SetInt("nr.player.cash", current.cash);
                PlayerPrefs.SetString("nr.player.name", current.playerName);
                PlayerPrefs.Save();
            }
            catch (Exception exception)
            {
                Debug.LogError("NEON RUSH save failed: " + exception.Message);
            }
        }

        public static void SavePosition(Vector3 position)
        {
            Current.playerPosition = position;
            Save();
        }

        public static Vector3 LoadPosition(Vector3 fallback)
        {
            Vector3 saved = Current.playerPosition;
            return saved == Vector3.zero ? fallback : saved;
        }

        public static bool OwnsVehicle(string id)
        {
            return Array.IndexOf(Current.ownedVehicles, id) >= 0;
        }

        public static void AddOwnedVehicle(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || OwnsVehicle(id)) return;
            var list = new System.Collections.Generic.List<string>(Current.ownedVehicles);
            list.Add(id);
            Current.ownedVehicles = list.ToArray();
            Save();
        }

        public static bool OwnsHome(string id)
        {
            return Current.ownedHomes != null && Array.IndexOf(Current.ownedHomes, id) >= 0;
        }

        public static void AddOwnedHome(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || OwnsHome(id)) return;
            var list = Current.ownedHomes == null
                ? new System.Collections.Generic.List<string>()
                : new System.Collections.Generic.List<string>(Current.ownedHomes);
            list.Add(id);
            Current.ownedHomes = list.ToArray();
            Save();
        }
    }
}