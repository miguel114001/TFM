using System;
using System.Collections.Generic;

namespace AnadaEterna.MapGeneration
{
    public static class MapVisibility
    {
        public static bool IsFixed(MapGraph graph, MapNode node)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            return node == graph.Boss
                || node.Floor == 0
                || node.Floor == graph.FloorCount - 1;
        }

        public static void AddReachable(MapNode from, int steps, ISet<MapNode> result)
        {
            if (from == null)
            {
                throw new ArgumentNullException(nameof(from));
            }
            if (steps < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(steps), "steps must not be negative.");
            }
            if (result == null)
            {
                throw new ArgumentNullException(nameof(result));
            }

            List<MapNode> frontier = new List<MapNode> { from };

            for (int step = 1; step <= steps; step++)
            {
                HashSet<MapNode> nextFrontier = new HashSet<MapNode>();

                foreach (MapNode node in frontier)
                {
                    foreach (MapNode next in node.Next)
                    {
                        nextFrontier.Add(next);
                        result.Add(next);
                    }
                }

                if (nextFrontier.Count == 0)
                {
                    break;
                }

                frontier = new List<MapNode>(nextFrontier);
            }
        }

        public static void AddFloors(MapGraph graph, int fromFloor, int toFloor, ISet<MapNode> result)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }
            if (result == null)
            {
                throw new ArgumentNullException(nameof(result));
            }

            int from = Math.Max(0, fromFloor);
            int to = Math.Min(graph.FloorCount - 1, toFloor);

            for (int floor = from; floor <= to; floor++)
            {
                foreach (MapNode node in graph.GetFloor(floor))
                {
                    result.Add(node);
                }
            }
        }

        public static int GetHighestFloor(MapGraph graph, IEnumerable<MapNode> nodes)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }
            if (nodes == null)
            {
                throw new ArgumentNullException(nameof(nodes));
            }

            int highest = 0;

            foreach (MapNode node in nodes)
            {
                if (IsFixed(graph, node))
                {
                    continue;
                }
                if (node.Floor > highest)
                {
                    highest = node.Floor;
                }
            }

            return highest;
        }

        public static bool HasHiddenAbove(MapGraph graph, ISet<MapNode> seen, int floor)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }
            if (seen == null)
            {
                throw new ArgumentNullException(nameof(seen));
            }

            foreach (MapNode node in graph.AllNodes)
            {
                if (node.Floor > floor && !IsFixed(graph, node) && !seen.Contains(node))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
