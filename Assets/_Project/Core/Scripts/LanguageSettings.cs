using UnityEngine;

namespace AnadaEterna.Core
{
    public static class LanguageSettings
    {
        public const string Catalan = "ca";
        public const string English = "en";
        public const string Default = "ca";
        private const string PrefsKey = "language";

        public static bool IsSupported(string code)
        {
            return code == Catalan || code == English;
        }
        public static string Load()
        {
            try
            {
                string code = PlayerPrefs.GetString(PrefsKey, Default);
                return IsSupported(code) ? code : Default;
            }
            catch (UnityException)
            {
                return Default;
            }
        }
        public static void Save(string code)
        {
            PlayerPrefs.SetString(PrefsKey, code);
            PlayerPrefs.Save();
        }
    }
}
