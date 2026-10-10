using UnityEngine;
using System.Collections.Generic;

namespace AnadaEterna.Core
{
    [System.Serializable]
    public class TextEntryList
    {
        [SerializeField] private List<TextEntry> entries = new List<TextEntry>();
        public IReadOnlyList<TextEntry> Entries => entries;
    }
}
