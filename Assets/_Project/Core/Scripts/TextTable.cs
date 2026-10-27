using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.Core
{
    public static class TextTable
    {
        private const string ResourceName = "Texts_en";
        private static Dictionary<string, string> table;
        private static TextAsset sourceAsset;

        //With Reload Domain disabled in Enter Play Mode options, statics survive between Play sessions
        //and the table would keep the JSON loaded before the last edit. Clearing it forces a reload.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlayMode()
        {
            table = null;
            sourceAsset = null;
        }

        public static string Get(string key)
        {
            EnsureLoaded();

            if (string.IsNullOrEmpty(key))
            {
                Debug.LogWarning("Text key is null or empty.");
                return string.Empty;
            }

            if (table.TryGetValue(key, out string value))
            {
                return value;
            }

            Debug.LogWarning($"Text key '{key}' not found in the text table.");
            return key;
        }

        public static bool Contains(string key)
        {
            EnsureLoaded();
            return !string.IsNullOrEmpty(key) && table.ContainsKey(key);
        }

        private static void EnsureLoaded()
        {
            if (table != null && sourceAsset != null)
            {
                return;
            }
            Load();
        }

        private static void Load()
        {
            table = new Dictionary<string, string>();
            sourceAsset = Resources.Load<TextAsset>(ResourceName);
            if (sourceAsset == null)
            {
                Debug.LogError($"Text table '{ResourceName}' not found. Expected at a Resources folder (Assets/_Project/Core/Resources/{ResourceName}.json).");
                return;
            }

            TextEntryList entryList;
            try
            {
                entryList = JsonUtility.FromJson<TextEntryList>(sourceAsset.text);
            }
            catch (System.ArgumentException exception)
            {
                Debug.LogError($"Text table '{ResourceName}' has invalid JSON: {exception.Message}");
                return;
            }

            if (entryList == null)
            {
                Debug.LogError($"Text table '{ResourceName}' could not be parsed.");
                return;
            }

            foreach (TextEntry entry in entryList.Entries)
            {
                if (string.IsNullOrEmpty(entry.Key))
                {
                    Debug.LogWarning($"Text table '{ResourceName}' has an entry with an empty key. Skipped.");
                    continue;
                }

                if (table.ContainsKey(entry.Key))
                {
                    Debug.LogWarning($"Text table '{ResourceName}' has a duplicate key '{entry.Key}'. Keeping the first one.");
                    continue;
                }

                table.Add(entry.Key, entry.Text);
            }
        }
    }
}
