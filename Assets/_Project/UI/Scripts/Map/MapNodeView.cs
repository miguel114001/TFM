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
        [SerializeField] private Color availableColor = new Color(0.95f, 0.80f, 0.35f, 1f);
        [SerializeField] private Color currentColor = new Color(0.40f, 0.75f, 1f, 1f);
        [SerializeField] private Color visitedColor = new Color(0.45f, 0.45f, 0.45f, 1f);
        [SerializeField] private Color lockedColor = Color.white;
        [SerializeField] private Color hiddenColor = new Color(0.55f, 0.52f, 0.49f, 1f);
        private bool typeVisible = true;

        private MapNode node;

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
            this.background.color = this.GetColor(state);
            this.button.interactable = state == MapNodeState.Available;
        }

        private Color GetColor(MapNodeState state)
        {
            if(state == MapNodeState.Locked && !this.typeVisible)
            {
                return this.hiddenColor;
            }
            switch (state)
            {
                case MapNodeState.Available:
                    return this.availableColor;
                case MapNodeState.Current:
                    return this.currentColor;
                case MapNodeState.Visited:
                    return this.visitedColor;
                case MapNodeState.Locked:
                    return this.lockedColor;
                default:
                    Debug.LogWarning($"MapNodeView: state '{state}' has no color, using the locked color.", this);
                    return this.lockedColor;
            }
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
            this.label.text = visible ? TextTable.Get(node.Type.KeyName) : UnknownLabel;
        }
    }
}
