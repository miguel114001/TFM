using UnityEngine;
using TMPro;
using AnadaEterna.Core;
using UnityEngine.InputSystem;

namespace AnadaEterna.UI
{
    public class TooltipView : MonoBehaviour
    {
        [SerializeField] private RectTransform panel;
        [SerializeField] private TMP_Text text;
        [SerializeField] private Vector2 offset = new Vector2(16f, -16f);
        private Canvas canvas;

        private void Awake()
        {
            this.canvas = this.GetComponentInParent<Canvas>();
            if (this.canvas == null)
            {
                Debug.LogWarning("TooltipView: No Canvas found in parent hierarchy.", this);
            }
        }
        private void Update()
        {
            if (this.panel.gameObject.activeSelf && Mouse.current != null)
            {
                Vector2 mousePosition = Mouse.current.position.ReadValue();
                this.MoveTo(mousePosition);
            }
        }

        public void Show(string content, Vector2 screenPosition)
        {
            if(content == null || content.Length == 0)
            {
                this.Hide();
                return;
            }
            else
            {
                this.text.text = content;
                this.panel.gameObject.SetActive(true);
                this.MoveTo(screenPosition);
            }
        }

        public void Hide()
        {
            this.panel.gameObject.SetActive(false);
        }

        private void MoveTo(Vector2 screenPosition)
        {
            RectTransform parentRect = this.panel.parent as RectTransform;
            Camera eventCamera = this.canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : this.canvas.worldCamera;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPosition, eventCamera, out Vector2 localPosition);

            Vector2 appliedOffset = this.offset;
            if (screenPosition.x > Screen.width / 2f)
            {
                this.panel.pivot = new Vector2(1f, 1f);
                appliedOffset.x = -appliedOffset.x;
            }
            else
            {
                this.panel.pivot = new Vector2(0f, 1f);
            }

            this.panel.localPosition = localPosition + appliedOffset;
        }
    }
}
