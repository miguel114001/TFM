using System;
using AnadaEterna.Core;
using AnadaEterna.MapGeneration;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class MapNodeView : MonoBehaviour
    {
        private const string UnknownLabel = "?";

        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Image icon;
        [SerializeField] private Outline outline;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private UiIconSet icons;
        [SerializeField] private Color paperColor = new Color32(0xF4, 0xF1, 0xEA, 0xFF);
        [SerializeField] private Color inkColor = new Color32(0x1F, 0x1A, 0x17, 0xFF);
        [SerializeField] private Color hiddenBackground = new Color32(0x3A, 0x3A, 0x44, 0xFF);
        [SerializeField] private Color currentColor = new Color32(0xE6, 0xC1, 0x4A, 0xFF);
        [SerializeField] private Color availableOutline = new Color32(0xE6, 0xC1, 0x4A, 0xFF);
        [SerializeField, Range(0f, 1f)] private float visitedAlpha = 0.5f;
        private bool typeVisible = true;

        private MapNode node;
        private MapNodeState state;

        public event Action<MapNode> Clicked;
        public MapNode Node => this.node;

        private void Awake()
        {
            this.button.onClick.AddListener(this.OnButtonClicked);
        }

        private void OnDestroy()
        {
            if (this.button != null)
            {
                this.button.onClick.RemoveListener(this.OnButtonClicked);
            }
        }

        public void Bind(MapNode node)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }
            this.node = node;
        }

        public void SetState(MapNodeState state)
        {
            this.state = state;
            ApplyState();
        }
        private void ApplyState()
        {
            bool hidden = !this.typeVisible && this.state != MapNodeState.Current;
            this.background.color = this.state == MapNodeState.Current ? this.currentColor
                : hidden ? this.hiddenBackground : this.paperColor;
            Color ink = hidden ? this.paperColor : this.inkColor;
            this.icon.color = ink;
            this.label.color = ink;
            this.outline.enabled = this.state == MapNodeState.Available;
            this.outline.effectColor = this.availableOutline;
            this.canvasGroup.alpha = this.state == MapNodeState.Visited ? this.visitedAlpha : 1f;
            this.button.interactable = this.state == MapNodeState.Available;
        }

        private void OnButtonClicked()
        {
            if (this.node == null)
            {
                return;
            }
            this.Clicked?.Invoke(this.node);
        }
        public void SetTypeVisible(bool visible)
        {
            this.typeVisible = visible;
            this.label.text = visible ? TextTable.Get(this.node.Type.KeyName) : UnknownLabel;
            Sprite sprite = visible ? this.node.Type.Icon : this.icons.HiddenNode;
            this.icon.sprite = sprite;
            this.icon.enabled = sprite != null;
            ApplyState();
        }
    }
}
