using TMPro;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class StatRowView : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text value;
        [SerializeField] private Color labelColor = new Color32(0xC8, 0xC8, 0xD0, 0xFF);
        [SerializeField] private Color valueColor = new Color32(0xED, 0xED, 0xED, 0xFF);
        [SerializeField] private Color mutedColor = new Color32(0x9A, 0x9A, 0xA5, 0xFF);

        public void Set(string labelText, string valueText, bool muted = false)
        {
            this.label.text = labelText;
            this.value.text = valueText;
            this.label.color = muted ? this.mutedColor : this.labelColor;
            this.value.color = muted ? this.mutedColor : this.valueColor;
        }

    }
}
