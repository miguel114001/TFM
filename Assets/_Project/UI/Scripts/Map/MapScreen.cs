using System;
using System.Collections.Generic;
using AnadaEterna.MapGeneration;
using UnityEngine;
using UnityEngine.UI;

namespace AnadaEterna.UI
{
    public class MapScreen : MonoBehaviour
    {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform connectionsRoot;
        [SerializeField] private RectTransform nodesRoot;
        [SerializeField] private MapNodeView nodePrefab;
        [SerializeField] private MapConnectionView connectionPrefab;
        [SerializeField] private float columnSpacing = 140f;
        [SerializeField] private float floorSpacing = 110f;
        [SerializeField] private float padding = 80f;
        [SerializeField, Range(0.5f, 1.5f)] private float mapZoom = 1.5f;
        [SerializeField, Range(0f, 1f)] private float focusViewportHeight = 0.5f;

        private readonly Dictionary<MapNode, MapNodeView> nodeViews = new Dictionary<MapNode, MapNodeView>();
        private readonly Dictionary<(MapNode from, MapNode to), MapConnectionView> connectionViews = new Dictionary<(MapNode from, MapNode to), MapConnectionView>();
        private MapProgress progress;
        private Func<MapNode, bool> isTypeVisible;

        public event Action<MapNode> NodeChosen;

        public void Show(MapProgress progress, Func<MapNode, bool> isTypeVisible = null)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            Hide();
            this.progress = progress;
            this.isTypeVisible = isTypeVisible;
            this.progress.Moved += this.OnMoved;

            MapGraph graph = progress.Graph;
            float height = (graph.FloorCount + 1) * this.floorSpacing + 2f * this.padding;
            this.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            ApplyZoom();

            foreach (MapNode node in graph.AllNodes)
            {
                foreach (MapNode next in node.Next)
                {
                    CreateConnectionView(node, next, graph);
                }
            }

            foreach (MapNode node in graph.AllNodes)
            {
                CreateNodeView(node, graph);
            }

            Refresh();

            Canvas.ForceUpdateCanvases();
            FocusOn(progress.Current);
        }

        public void Refresh()
        {
            if (this.progress == null)
            {
                return;
            }

            foreach (KeyValuePair<MapNode, MapNodeView> pair in this.nodeViews)
            {
                pair.Value.SetTypeVisible(IsTypeVisible(pair.Key));
                pair.Value.SetState(GetState(pair.Key));
            }

            foreach (MapConnectionView connection in this.connectionViews.Values)
            {
                connection.SetHighlighted(false);
            }

            IReadOnlyList<MapNode> visited = this.progress.Visited;
            for (int i = 1; i < visited.Count; i++)
            {
                if (this.connectionViews.TryGetValue((visited[i - 1], visited[i]), out MapConnectionView connection))
                {
                    connection.SetHighlighted(true);
                }
            }
        }

        public void Hide()
        {
            if (this.progress != null)
            {
                this.progress.Moved -= this.OnMoved;
            }

            foreach (MapNodeView view in this.nodeViews.Values)
            {
                if (view != null)
                {
                    view.Clicked -= this.OnNodeClicked;
                    Destroy(view.gameObject);
                }
            }
            this.nodeViews.Clear();

            foreach (MapConnectionView view in this.connectionViews.Values)
            {
                if (view != null)
                {
                    Destroy(view.gameObject);
                }
            }
            this.connectionViews.Clear();

            this.progress = null;
            this.isTypeVisible = null;
        }

        private void OnDisable()
        {
            Hide();
        }
        private void OnValidate()
        {
            ApplyZoom();
        }

        private bool IsTypeVisible(MapNode node)
        {
            return this.isTypeVisible == null || this.isTypeVisible(node);
        }

        private void CreateNodeView(MapNode node, MapGraph graph)
        {
            MapNodeView view = Instantiate(this.nodePrefab, this.nodesRoot);
            RectTransform rect = (RectTransform)view.transform;
            SetBottomCenterAnchor(rect);
            rect.anchoredPosition = GetNodePosition(node, graph);

            view.Bind(node);
            view.Clicked += OnNodeClicked;
            this.nodeViews.Add(node, view);
        }

        private void CreateConnectionView(MapNode from, MapNode to, MapGraph graph)
        {
            MapConnectionView view = Instantiate(this.connectionPrefab, this.connectionsRoot);
            SetBottomCenterAnchor((RectTransform)view.transform);
            view.Connect(GetNodePosition(from, graph), GetNodePosition(to, graph));
            this.connectionViews.Add((from, to), view);
        }

        private MapNodeState GetState(MapNode node)
        {
            if (node == this.progress.Current)
            {
                return MapNodeState.Current;
            }
            if (Contains(this.progress.Visited, node))
            {
                return MapNodeState.Visited;
            }
            if (this.progress.CanMoveTo(node))
            {
                return MapNodeState.Available;
            }
            return MapNodeState.Locked;
        }

        private Vector2 GetNodePosition(MapNode node, MapGraph graph)
        {
            float x = (node.Column - (graph.ColumnCount - 1) / 2f) * this.columnSpacing;
            float y = this.padding + node.Floor * this.floorSpacing;
            return new Vector2(x, y);
        }

        private void OnNodeClicked(MapNode node)
        {
            if (this.progress == null || !this.progress.CanMoveTo(node))
            {
                return;
            }
            this.NodeChosen?.Invoke(node);
        }

        private void OnMoved(MapNode node)
        {
            Refresh();
        }

        private static void SetBottomCenterAnchor(RectTransform rect)
        {
            Vector2 bottomCenter = new Vector2(0.5f, 0f);
            rect.anchorMin = bottomCenter;
            rect.anchorMax = bottomCenter;
        }

        private static bool Contains(IReadOnlyList<MapNode> nodes, MapNode node)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i] == node)
                {
                    return true;
                }
            }
            return false;
        }
        private void ApplyZoom()
        {
            if(this.content != null)
            {
                this.content.localScale = new Vector3(this.mapZoom, this.mapZoom, 1f);
            }
        }
        private void FocusOn(MapNode node)
        {
            this.scrollRect.StopMovement();
            if(node == null)
            {
                this.scrollRect.verticalNormalizedPosition = 0f;
                return;
            }
            float zoom = this.content.localScale.y;
            float contentHeight = this.content.rect.height * zoom;
            float viewportHeight = this.scrollRect.viewport.rect.height;
            float scrollable = contentHeight - viewportHeight;
            if(scrollable <= 0f)
            {
                this.scrollRect.verticalNormalizedPosition = 0f;
                return;
            }
            float nodeY = GetNodePosition(node, this.progress.Graph).y * zoom;
            float viewportBottom = nodeY - viewportHeight * this.focusViewportHeight;
            this.scrollRect.verticalNormalizedPosition = Mathf.Clamp01(viewportBottom / scrollable);
        }
    }
}
