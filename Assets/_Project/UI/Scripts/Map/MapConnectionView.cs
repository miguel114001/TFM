using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class MapConnectionView : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField, Min(1f)] private float thickness = 4f;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color highlightedColor = new Color(0.95f, 0.80f, 0.35f, 1f);

        private RectTransform Rect => (RectTransform)this.transform;

        private void Awake()
        {
            SetHighlighted(false);
        }

        public void Connect(Vector2 from, Vector2 to)
        {
            Vector2 delta = to - from;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

            this.Rect.anchoredPosition = (from + to) * 0.5f;
            this.Rect.sizeDelta = new Vector2(delta.magnitude, this.thickness);
            this.Rect.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void SetHighlighted(bool highlighted)
        {
            this.image.color = highlighted ? this.highlightedColor : this.normalColor;
        }
    }
}
