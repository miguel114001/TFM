using System;
using System.Collections.Generic;

namespace AnadaEterna.MapGeneration
{
    public class MapGraph
    {
        private readonly MapNode[,] nodeGrid;
        private readonly List<MapNode>[] floorNodes;
        private readonly int floorCount;
        private readonly int columnCount;
        private readonly MapNode boss;

        public int FloorCount => this.floorCount;
        public int ColumnCount => this.columnCount;
        public MapNode Boss => this.boss;
        public IReadOnlyList<MapNode> StartNodes => GetFloor(0);

        public IEnumerable<MapNode> AllNodes
        {
            get
            {
                for (int floor = 0; floor < this.floorCount; floor++)
                {
                    foreach (MapNode node in this.floorNodes[floor])
                    {
                        yield return node;
                    }
                }
                yield return this.boss;
            }
        }

        public MapGraph(int floorCount, int columnCount)
        {
            if (floorCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(floorCount), "floorCount must be at least 1.");
            }
            if (columnCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(columnCount), "columnCount must be at least 1.");
            }

            this.floorCount = floorCount;
            this.columnCount = columnCount;
            this.nodeGrid = new MapNode[floorCount, columnCount];
            this.floorNodes = new List<MapNode>[floorCount];
            for (int floor = 0; floor < floorCount; floor++)
            {
                this.floorNodes[floor] = new List<MapNode>();
            }
            this.boss = new MapNode(floorCount, columnCount / 2);
        }

        public IReadOnlyList<MapNode> GetFloor(int floor)
        {
            ValidateFloor(floor);
            return this.floorNodes[floor];
        }

        public MapNode GetNode(int floor, int column)
        {
            ValidateFloor(floor);
            ValidateColumn(column);
            return this.nodeGrid[floor, column];
        }

        public MapNode GetOrCreateNode(int floor, int column)
        {
            ValidateFloor(floor);
            ValidateColumn(column);

            MapNode existing = this.nodeGrid[floor, column];
            if (existing != null)
            {
                return existing;
            }

            MapNode node = new MapNode(floor, column);
            this.nodeGrid[floor, column] = node;

            List<MapNode> nodes = this.floorNodes[floor];
            int insertIndex = nodes.Count;
            for (int i = 0; i < nodes.Count; i++)
            {
                if (nodes[i].Column > column)
                {
                    insertIndex = i;
                    break;
                }
            }
            nodes.Insert(insertIndex, node);

            return node;
        }

        private void ValidateFloor(int floor)
        {
            if (floor < 0 || floor >= this.floorCount)
            {
                throw new ArgumentOutOfRangeException(nameof(floor), $"floor must be between 0 and {this.floorCount - 1}.");
            }
        }

        private void ValidateColumn(int column)
        {
            if (column < 0 || column >= this.columnCount)
            {
                throw new ArgumentOutOfRangeException(nameof(column), $"column must be between 0 and {this.columnCount - 1}.");
            }
        }
    }
}
