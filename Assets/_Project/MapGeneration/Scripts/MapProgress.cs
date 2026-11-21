using System;
using System.Collections.Generic;

namespace AnadaEterna.MapGeneration
{
    public class MapProgress
    {
        private readonly List<MapNode> visited = new List<MapNode>();
        private readonly MapGraph graph;
        private MapNode current;

        public MapGraph Graph => this.graph;
        public MapNode Current => this.current;
        public IReadOnlyList<MapNode> Visited => this.visited;
        public bool IsComplete => this.current == this.graph.Boss;

        public event Action<MapNode> Moved;

        public MapProgress(MapGraph graph)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }

            this.graph = graph;
        }

        public IReadOnlyList<MapNode> GetAvailableNodes()
        {
            if (this.current == null)
            {
                return this.graph.StartNodes;
            }

            return this.current.Next;
        }

        public bool CanMoveTo(MapNode node)
        {
            if (node == null)
            {
                return false;
            }

            IReadOnlyList<MapNode> available = GetAvailableNodes();
            for (int i = 0; i < available.Count; i++)
            {
                if (available[i] == node)
                {
                    return true;
                }
            }
            return false;
        }

        public void MoveTo(MapNode node)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }
            if (!CanMoveTo(node))
            {
                string from = this.current != null ? this.current.ToString() : "the start";
                throw new InvalidOperationException($"Cannot move to {node} from {from}.");
            }

            this.current = node;
            this.visited.Add(node);
            this.Moved?.Invoke(node);
        }
    }
}
