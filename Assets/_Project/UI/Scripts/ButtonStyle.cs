using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public enum ButtonStyleType
    {
        Primary,
        Secondary,
        Price,
        Row
    }
    [RequireComponent(typeof(Button))]
    [RequireComponent(typeof(CanvasGroup))]

    public class ButtonStyle : MonoBehaviour
    {
        private static readonly Color Gold = new Color32(0xE6, 0xC1, 0x4A, 0xFF);
        private static readonly Color GoldHighlighted = new Color32(0xF2, 0xD6, 0x77, 0xFF);
        private static readonly Color GoldPressed = new Color32(0xC9, 0xA7, 0x3A, 0xFF);
        private static readonly Color Dark = new Color32(0x3A, 0x3A, 0x44, 0xFF);
        private static readonly Color DarkHighlighted = new Color32(0x4A, 0x4A, 0x56, 0xFF);
        private static readonly Color DarkPressed = new Color32(0x2A, 0x2A, 0x32, 0xFF);
        private static readonly Color RowBorder = new Color32(0x44, 0x44, 0x4E, 0xFF);
        private static readonly Color Ink = new Color32(0x1F, 0x1A, 0x17, 0xFF);
        private static readonly Color Paper = new Color32(0xF4, 0xF1, 0xEA, 0xFF);
        [SerializeField] private ButtonStyleType style = ButtonStyleType.Secondary;
        [SerializeField] private TMP_Text label;
        [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.45f;
        private Button button;
        private CanvasGroup canvasGroup;
        public void SetStyle(ButtonStyleType value)
        {
            this.style = value;
            Apply();
        }
        private void Awake()
        {
            Apply();
        }
        private void OnValidate()
        {
            Apply();
        }
        private void LateUpdate()
        {
            this.canvasGroup.alpha = this.button.interactable ? 1f : this.disabledAlpha;
        }
        private void Apply()
        {
            this.button = GetComponent<Button>();
            this.canvasGroup = GetComponent<CanvasGroup>();

            Color normal;
            Color highlighted;
            Color pressed;
            Color text;
            switch (this.style)
            {
                case ButtonStyleType.Primary:
                    normal = Gold; highlighted = GoldHighlighted; pressed = GoldPressed; text = Ink;
                    break;
                case ButtonStyleType.Price:
                    normal = Dark; highlighted = DarkHighlighted; pressed = DarkPressed; text = Gold;
                    break;
                case ButtonStyleType.Row:
                    normal = RowBorder; highlighted = Gold; pressed = GoldPressed; text = Paper;
                    break;
                default:
                    normal = Dark; highlighted = DarkHighlighted; pressed = DarkPressed; text = Paper;
                    break;
            }

            if (this.button.targetGraphic != null)
            {
                this.button.targetGraphic.color = Color.white;
            }
            this.button.transition = Selectable.Transition.ColorTint;
            this.button.navigation = new Navigation { mode = Navigation.Mode.None };

            ColorBlock colors = this.button.colors;
            colors.normalColor = normal;
            colors.highlightedColor = highlighted;
            colors.pressedColor = pressed;
            colors.selectedColor = normal;
            colors.disabledColor = normal;
            colors.colorMultiplier = 1f;
            this.button.colors = colors;

            if (this.label != null)
            {
                this.label.color = text;
                if (this.style != ButtonStyleType.Row)
                {
                    this.label.fontStyle = FontStyles.Bold;
                }
            }
        }
    }
}
