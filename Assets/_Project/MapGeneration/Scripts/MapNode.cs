using System;
using System.Collections.Generic;

namespace AnadaEterna.MapGeneration
{
    public class MapNode
    {
        private readonly List<MapNode> nextNodes = new List<MapNode>();
        private readonly List<MapNode> previousNodes = new List<MapNode>();
        private readonly int floor;
        private readonly int column;
        private NodeTypeData type;

        public int Floor => this.floor;
        public int Column => this.column;
        public NodeTypeData Type => this.type;
        public IReadOnlyList<MapNode> Next => this.nextNodes;
        public IReadOnlyList<MapNode> Previous => this.previousNodes;

        public MapNode(int floor, int column)
        {
            if (floor < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(floor), "floor must not be negative.");
            }
            if (column < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(column), "column must not be negative.");
            }

            this.floor = floor;
            this.column = column;
        }

        public void AssignType(NodeTypeData type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            this.type = type;
        }

        public void ConnectTo(MapNode next)
        {
            if (next == null)
            {
                throw new ArgumentNullException(nameof(next));
            }
            if (next.Floor != this.floor + 1)
            {
                throw new ArgumentException($"Cannot connect {this} to {next}: target must be on floor {this.floor + 1}.", nameof(next));
            }
            if (this.nextNodes.Contains(next))
            {
                return;
            }

            this.nextNodes.Add(next);
            next.previousNodes.Add(this);
        }

        public override string ToString() => $"({this.floor}, {this.column})";
    }
}
