using System;
using System.Collections.Generic;

namespace AnadaEterna.MapGeneration
{
    public static class MapValidator
    {
        public static bool TryValidate(MapGraph graph, MapConfigData config, out string error)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            error = CheckShape(graph, config)
                ?? CheckConnections(graph)
                ?? CheckReachability(graph)
                ?? CheckCrossings(graph)
                ?? CheckTypes(graph, config)
                ?? CheckVariety(graph);
            return error == null;
        }

        private static string CheckShape(MapGraph graph, MapConfigData config)
        {
            if (graph.FloorCount != config.FloorCount || graph.ColumnCount != config.ColumnCount)
            {
                return $"Graph has {graph.FloorCount} floors and {graph.ColumnCount} columns, config expects {config.FloorCount} and {config.ColumnCount}";
            }

            for (int floor = 0; floor < graph.FloorCount; floor++)
            {
                if (graph.GetFloor(floor).Count == 0)
                {
                    return $"Floor {floor} has no nodes";
                }
            }

            if (graph.ColumnCount >= 2 && config.PathCount >= 2 && graph.StartNodes.Count < 2)
            {
                return $"Only {graph.StartNodes.Count} start node(s) with {graph.ColumnCount} columns and {config.PathCount} paths";
            }

            return null;
        }

        private static string CheckConnections(MapGraph graph)
        {
            foreach (MapNode node in graph.AllNodes)
            {
                if (node != graph.Boss && node.Next.Count == 0)
                {
                    return $"Node {node} has no next connection";
                }
                if (node.Floor > 0 && node.Previous.Count == 0)
                {
                    return $"Node {node} has no previous connection";
                }
                foreach (MapNode next in node.Next)
                {
                    if (next != graph.Boss && Math.Abs(next.Column - node.Column) > 1)
                    {
                        return $"Connection {node}→{next} changes more than one column";
                    }
                }
            }

            return null;
        }

        private static string CheckReachability(MapGraph graph)
        {
            HashSet<MapNode> fromStart = CollectReachable(graph.StartNodes, true);
            foreach (MapNode node in graph.AllNodes)
            {
                if (!fromStart.Contains(node))
                {
                    return $"Node {node} is not reachable from the start";
                }
            }

            HashSet<MapNode> toBoss = CollectReachable(new[] { graph.Boss }, false);
            foreach (MapNode node in graph.AllNodes)
            {
                if (!toBoss.Contains(node))
                {
                    return $"Node {node} does not lead to the boss";
                }
            }

            return null;
        }

        private static HashSet<MapNode> CollectReachable(IEnumerable<MapNode> roots, bool forward)
        {
            HashSet<MapNode> visited = new HashSet<MapNode>();
            Queue<MapNode> queue = new Queue<MapNode>();
            foreach (MapNode root in roots)
            {
                if (visited.Add(root))
                {
                    queue.Enqueue(root);
                }
            }

            while (queue.Count > 0)
            {
                MapNode current = queue.Dequeue();
                IReadOnlyList<MapNode> neighbours = forward ? current.Next : current.Previous;
                foreach (MapNode neighbour in neighbours)
                {
                    if (visited.Add(neighbour))
                    {
                        queue.Enqueue(neighbour);
                    }
                }
            }

            return visited;
        }

        private static string CheckCrossings(MapGraph graph)
        {
            List<(MapNode from, MapNode to)> connections = new List<(MapNode from, MapNode to)>();
            for (int floor = 0; floor <= graph.FloorCount - 2; floor++)
            {
                connections.Clear();
                foreach (MapNode node in graph.GetFloor(floor))
                {
                    foreach (MapNode next in node.Next)
                    {
                        connections.Add((node, next));
                    }
                }

                for (int i = 0; i < connections.Count; i++)
                {
                    for (int j = i + 1; j < connections.Count; j++)
                    {
                        (MapNode from, MapNode to) a = connections[i];
                        (MapNode from, MapNode to) b = connections[j];
                        bool crosses = (a.from.Column < b.from.Column && a.to.Column > b.to.Column)
                            || (b.from.Column < a.from.Column && b.to.Column > a.to.Column);
                        if (crosses)
                        {
                            return $"Crossing on floor {floor}: {a.from}→{a.to} and {b.from}→{b.to}";
                        }
                    }
                }
            }

            return null;
        }

        private static string CheckTypes(MapGraph graph, MapConfigData config)
        {
            foreach (MapNode node in graph.AllNodes)
            {
                if (node.Type == null)
                {
                    return $"Node {node} has no type";
                }
            }

            int lastFloor = graph.FloorCount - 1;
            foreach (MapNode node in graph.GetFloor(0))
            {
                string error = CheckFixedType(node, config.FirstFloorType);
                if (error != null)
                {
                    return error;
                }
            }
            foreach (MapNode node in graph.GetFloor(lastFloor))
            {
                string error = CheckFixedType(node, config.PreBossFloorType);
                if (error != null)
                {
                    return error;
                }
            }
            string bossError = CheckFixedType(graph.Boss, config.BossType);
            if (bossError != null)
            {
                return bossError;
            }

            for (int floor = 1; floor <= lastFloor - 1; floor++)
            {
                foreach (MapNode node in graph.GetFloor(floor))
                {
                    if (node.Type != config.FallbackType && !IsValidRandomType(config, node.Type, floor))
                    {
                        return $"Node {node} has type '{node.Type.name}', which is not allowed on floor {floor}";
                    }
                }
            }

            return null;
        }

        private static string CheckFixedType(MapNode node, NodeTypeData expected)
        {
            if (node.Type != expected)
            {
                string expectedName = expected != null ? expected.name : "none";
                return $"Node {node} has type '{node.Type.name}', expected '{expectedName}'";
            }

            return null;
        }

        private static bool IsValidRandomType(MapConfigData config, NodeTypeData type, int floor)
        {
            foreach (NodeTypeWeight entry in config.RandomTypes)
            {
                if (entry.Type == type && entry.Weight > 0f && entry.MinFloor <= floor)
                {
                    return true;
                }
            }

            return false;
        }

        private static string CheckVariety(MapGraph graph)
        {
            int lastFloor = graph.FloorCount - 1;

            for (int floor = 0; floor <= lastFloor - 1; floor++)
            {
                foreach (MapNode node in graph.GetFloor(floor))
                {
                    foreach (MapNode next in node.Next)
                    {
                        bool touchesIntermediate = node.Floor >= 1 || next.Floor <= lastFloor - 1;
                        if (touchesIntermediate && IsSameSpecial(node, next))
                        {
                            return $"Connected nodes {node}→{next} share special category {node.Type.Category}";
                        }
                    }
                }
            }

            for (int floor = 0; floor <= lastFloor - 2; floor++)
            {
                foreach (MapNode parent in graph.GetFloor(floor))
                {
                    IReadOnlyList<MapNode> children = parent.Next;
                    for (int i = 0; i < children.Count; i++)
                    {
                        for (int j = i + 1; j < children.Count; j++)
                        {
                            if (IsSameSpecial(children[i], children[j]))
                            {
                                return $"Siblings {children[i]} and {children[j]} of {parent} share special category {children[i].Type.Category}";
                            }
                        }
                    }
                }
            }

            return null;
        }

        private static bool IsSameSpecial(MapNode a, MapNode b)
        {
            return a.Type.Category == b.Type.Category && MapGenerator.IsSpecial(a.Type.Category);
        }
    }
}
