using System;
using System.Collections.Generic;
using AnadaEterna.Core;

namespace AnadaEterna.MapGeneration
{
    public static class MapGenerator
    {
        public const string SeedContext = "map";
        public static MapGraph Generate(MapConfigData config, RunSeed seed)
        {
            if(config == null)
            {
                throw new ArgumentNullException(nameof(config));

            }

            RandomStream random = seed.CreateStream(SeedContext, 0);
            MapGraph graph = new MapGraph(config.FloorCount, config.ColumnCount);
            TracePaths(graph, config.PathCount, random);
            AssignTypes(graph, config, random);
            return graph;
        }

        private static void TracePaths(MapGraph graph, int pathCount, RandomStream random)
        {
            List<int> candidates = new List<int>();
            int firstColumn = 0;

            for (int path = 0; path < pathCount; path++)
            {
                int column = PickStartColumn(graph.ColumnCount, path, firstColumn, random);
                if (path == 0)
                {
                    firstColumn = column;
                }

                MapNode current = graph.GetOrCreateNode(0, column);
                for (int floor = 0; floor <= graph.FloorCount - 2; floor++)
                {
                    int nextColumn = PickNextColumn(graph, floor, current.Column, candidates, random);
                    MapNode next = graph.GetOrCreateNode(floor + 1, nextColumn);
                    current.ConnectTo(next);
                    current = next;
                }

                current.ConnectTo(graph.Boss);
            }
        }

        private static int PickStartColumn(int columnCount, int path, int firstColumn, RandomStream random)
        {
            if (path == 1 && columnCount >= 2)
            {
                int column = random.Next(0, columnCount - 1);
                if (column >= firstColumn)
                {
                    column++;
                }
                return column;
            }

            return random.Next(0, columnCount);
        }

        private static int PickNextColumn(MapGraph graph, int floor, int column, List<int> candidates, RandomStream random)
        {
            candidates.Clear();

            if (column > 0 && !HasConnection(graph, floor, column - 1, column))
            {
                candidates.Add(column - 1);
            }

            candidates.Add(column);

            if (column < graph.ColumnCount - 1 && !HasConnection(graph, floor, column + 1, column))
            {
                candidates.Add(column + 1);
            }

            return candidates[random.Next(0, candidates.Count)];
        }

        private static bool HasConnection(MapGraph graph, int floor, int fromColumn, int toColumn)
        {
            MapNode from = graph.GetNode(floor, fromColumn);
            if (from == null)
            {
                return false;
            }

            foreach (MapNode next in from.Next)
            {
                if (next.Column == toColumn)
                {
                    return true;
                }
            }

            return false;
        }
        private static void AssignTypes(MapGraph graph, MapConfigData config, RandomStream random)
        {
            foreach (MapNode node in graph.GetFloor(0))
            {
                node.AssignType(config.FirstFloorType);
            }
            foreach (MapNode node in graph.GetFloor(graph.FloorCount - 1))
            {
                node.AssignType(config.PreBossFloorType);
            }
            graph.Boss.AssignType(config.BossType);

            List<NodeTypeWeight> candidates = new List<NodeTypeWeight>();
            for (int floor = 1; floor <= graph.FloorCount - 2; floor++)
            {
                foreach (MapNode node in graph.GetFloor(floor))
                {
                    node.AssignType(PickType(node, config, candidates, random));
                }
            }
        }

        private static NodeTypeData PickType(MapNode node, MapConfigData config, List<NodeTypeWeight> candidates, RandomStream random)
        {
            candidates.Clear();

            foreach (NodeTypeWeight entry in config.RandomTypes)
            {
                if (entry.Type != null
                    && entry.Weight > 0f
                    && entry.MinFloor <= node.Floor
                    && IsAllowed(node, entry.Type))
                {
                    candidates.Add(entry);
                }
            }

            if (candidates.Count == 0)
            {
                return config.FallbackType;
            }

            double total = 0;
            foreach (NodeTypeWeight candidate in candidates)
            {
                total += candidate.Weight;
            }

            double target = random.NextDouble() * total;
            foreach (NodeTypeWeight candidate in candidates)
            {
                target -= candidate.Weight;
                if (target < 0)
                {
                    return candidate.Type;
                }
            }

            return candidates[candidates.Count - 1].Type;
        }

        private static bool IsAllowed(MapNode node, NodeTypeData type)
        {
            NodeCategory category = type.Category;
            if (!IsSpecial(category))
            {
                return true;
            }

            if (ContainsCategory(node.Previous, category, null))
            {
                return false;
            }
            if (ContainsCategory(node.Next, category, null))
            {
                return false;
            }
            foreach (MapNode parent in node.Previous)
            {
                if (ContainsCategory(parent.Next, category, node))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ContainsCategory(IReadOnlyList<MapNode> nodes, NodeCategory category, MapNode ignored)
        {
            foreach (MapNode other in nodes)
            {
                if (other != ignored && other.Type != null && other.Type.Category == category)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsSpecial(NodeCategory category)
        {
            return category == NodeCategory.Elite || category == NodeCategory.Rest || category == NodeCategory.Shop || category == NodeCategory.Event;
        }
    }
}
