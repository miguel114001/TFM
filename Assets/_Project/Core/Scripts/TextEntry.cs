using UnityEngine;

namespace AnadaEterna.Core
{
    [System.Serializable]
    public struct TextEntry
    {
        [SerializeField] private string key;
        [SerializeField] private string text;

        public string Key => key;
        public string Text => text;
    }
}
