using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class StatusTagView : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Image icon;

        public void Set(Sprite sprite, string text, Color backgroundColor, Color textColor)
        {
            this.background.color = backgroundColor;
            this.icon.sprite = sprite;
            this.icon.enabled = sprite != null;
            this.icon.color = textColor;
            this.label.text = text;
            this.label.color = textColor;
        }
    }
}
