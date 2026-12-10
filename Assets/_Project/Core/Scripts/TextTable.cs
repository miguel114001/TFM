using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.Core
{
    public static class TextTable
    {
        private const string ResourcePrefix = "Texts_";
        private const string English = LanguageSettings.English;
        private static string language;

        private static Dictionary<string, string> table;
        private static TextAsset tableAsset;
        private static Dictionary<string, string> fallback;
        private static TextAsset fallbackAsset;
        private static readonly HashSet<string> warnedKeys = new HashSet<string>();

        //With Reload Domain disabled in Enter Play Mode options, statics survive between Play sessions
        //and the table would keep the JSON loaded before the last edit. Clearing it forces a reload.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlayMode()
        {
            language = null;
            table = null;
            tableAsset = null;
            fallback = null;
            fallbackAsset = null;
            warnedKeys.Clear();
        }
        public static string CurrentLanguage
        {
            get
            {
                EnsureLoaded();
                return language;
            }
        }
        public static void SetLanguage(string code)
        {
            if (!LanguageSettings.IsSupported(code))
            {
                Debug.LogWarning($"Language '{code}' is not supported.");
                return;
            }
            LanguageSettings.Save(code);
            language = code;
            table = null;
            warnedKeys.Clear();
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

            if (fallback.TryGetValue(key, out string fallbackValue))
            {
                if (warnedKeys.Add(key))
                {
                    Debug.LogWarning($"Text key '{key}' missing in '{language}', using '{English}'.");
                }
                return fallbackValue;
            }

            if (warnedKeys.Add(key))
            {
                Debug.LogWarning($"Text key '{key}' not found in the text table.");
            }
            return key;
        }

        public static bool Contains(string key)
        {
            EnsureLoaded();
            return !string.IsNullOrEmpty(key) && (table.ContainsKey(key) || fallback.ContainsKey(key));
        }

        private static void EnsureLoaded()
        {
            if (table != null && tableAsset != null && fallback != null && fallbackAsset != null)
            {
                return;
            }
            language ??= LanguageSettings.Load();
            fallback = LoadTable(English, out fallbackAsset);
            if (language == English)
            {
                table = fallback;
                tableAsset = fallbackAsset;
            }
            else
            {
                table = LoadTable(language, out tableAsset);
            }
        }

        private static Dictionary<string, string> LoadTable(string code, out TextAsset asset)
        {
            string resourceName = ResourcePrefix + code;
            var result = new Dictionary<string, string>();

            asset = Resources.Load<TextAsset>(resourceName);
            if (asset == null)
            {
                Debug.LogError($"Text table '{resourceName}' not found. Expected at a Resources folder (Assets/_Project/Core/Resources/{resourceName}.json).");
                return result;
            }

            TextEntryList entryList;
            try
            {
                entryList = JsonUtility.FromJson<TextEntryList>(asset.text);
            }
            catch (System.ArgumentException exception)
            {
                Debug.LogError($"Text table '{resourceName}' has invalid JSON: {exception.Message}");
                return result;
            }

            if (entryList == null)
            {
                Debug.LogError($"Text table '{resourceName}' could not be parsed.");
                return result;
            }

            foreach (TextEntry entry in entryList.Entries)
            {
                if (string.IsNullOrEmpty(entry.Key))
                {
                    Debug.LogWarning($"Text table '{resourceName}' has an entry with an empty key. Skipped.");
                    continue;
                }

                if (result.ContainsKey(entry.Key))
                {
                    Debug.LogWarning($"Text table '{resourceName}' has a duplicate key '{entry.Key}'. Keeping the first one.");
                    continue;
                }

                result.Add(entry.Key, entry.Text);
            }

            return result;
        }
    }
}
