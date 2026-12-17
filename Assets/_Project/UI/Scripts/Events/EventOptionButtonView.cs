using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace AnadaEterna.UI
{
    public class EventOptionButtonView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.45f;
        private int index;
        public event Action<int> Clicked;
        private void Awake()
        {
            this.button.onClick.AddListener(OnButtonClicked);
        }
        private void OnDestroy()
        {
            this.button.onClick.RemoveListener(OnButtonClicked);
        }
        public void Bind(int index, string labelText, string hintText)
        {
            this.index = index;
            this.label.text = labelText;
            this.hint.text = hintText;
            this.hint.gameObject.SetActive(!string.IsNullOrWhiteSpace(hintText));
        }
        public void SetInteractable(bool interactable)
        {
            this.button.interactable = interactable;
            this.canvasGroup.alpha = interactable ? 1f : this.disabledAlpha;
        }
        private void OnButtonClicked()
        {
            Clicked?.Invoke(index);
        }

    }
}
