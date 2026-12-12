using UnityEngine;

namespace NeonRush.Core
{
    public static class SaveSystem
    {
        private const string PlayerNameKey = "nr.player.name";
        private const string CashKey = "nr.player.cash";
        private const string XKey = "nr.player.x";
        private const string YKey = "nr.player.y";
        private const string ZKey = "nr.player.z";

        public static string PlayerName
        {
            get => PlayerPrefs.GetString(PlayerNameKey, "нона");
            set => PlayerPrefs.SetString(PlayerNameKey, value);
        }

        public static int Cash
        {
            get => PlayerPrefs.GetInt(CashKey, 25000);
            set => PlayerPrefs.SetInt(CashKey, value);
        }

        public static void SavePosition(Vector3 position)
        {
            PlayerPrefs.SetFloat(XKey, position.x);
            PlayerPrefs.SetFloat(YKey, position.y);
            PlayerPrefs.SetFloat(ZKey, position.z);
            PlayerPrefs.Save();
        }

        public static Vector3 LoadPosition(Vector3 fallback)
        {
            if (!PlayerPrefs.HasKey(XKey)) return fallback;
            return new Vector3(PlayerPrefs.GetFloat(XKey), PlayerPrefs.GetFloat(YKey), PlayerPrefs.GetFloat(ZKey));
        }
    }
}