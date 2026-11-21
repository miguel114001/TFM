using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class StatusTagView : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;

        public void Set(string text, Color backgroundColor, Color textColor)
        {
            this.background.color = backgroundColor;
            this.label.text = text;
            this.label.color = textColor;
        }
    }
}
