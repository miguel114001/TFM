using System;
using System.Collections.Generic;
using System.Text;

namespace AnadaEterna.MapGeneration
{
    public static class MapDebugFormatter
    {
        private const string NodeSeparator = " · ";
        private const string UntypedLetter = "c";

        // Order of the type counts in the summary line.
        private static readonly NodeCategory[] SummaryCategories =
        {
            NodeCategory.Combat,
            NodeCategory.Elite,
            NodeCategory.Rest,
            NodeCategory.Shop,
            NodeCategory.Event,
            NodeCategory.Boss
        };

        public static string Format(MapGraph graph)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }

            StringBuilder builder = new StringBuilder();
            for (int floor = graph.FloorCount - 1; floor >= 0; floor--)
            {
                builder.AppendLine(FormatFloor(graph, floor));
            }
            builder.Append(FormatSummary(graph));
            return builder.ToString();
        }

        private static string FormatFloor(MapGraph graph, int floor)
        {
            IReadOnlyList<MapNode> nodes = graph.GetFloor(floor);
            List<string> parts = new List<string>(nodes.Count);
            foreach (MapNode node in nodes)
            {
                parts.Add(FormatNode(graph, node));
            }
            return $"F{floor}: {string.Join(NodeSeparator, parts)}";
        }

        private static string FormatNode(MapGraph graph, MapNode node)
        {
            if (node.Next.Count == 0)
            {
                return $"{GetNodeLabel(node)}→-";
            }

            bool connectsToBoss = false;
            List<int> columns = new List<int>(node.Next.Count);
            foreach (MapNode next in node.Next)
            {
                if (next == graph.Boss)
                {
                    connectsToBoss = true;
                }
                else
                {
                    columns.Add(next.Column);
                }
            }
            columns.Sort();

            List<string> targets = new List<string>(node.Next.Count);
            foreach (int column in columns)
            {
                targets.Add(column.ToString());
            }
            if (connectsToBoss)
            {
                targets.Add("B");
            }

            return $"{GetNodeLabel(node)}→{string.Join(",", targets)}";
        }

        public static string GetCategoryLetter(NodeCategory category)
        {
             switch (category)
            {
                case NodeCategory.Combat:
                    return "C";
                case NodeCategory.Elite:
                    return "E";
                case NodeCategory.Rest:
                    return "R";
                case NodeCategory.Shop:
                    return "S";
                case NodeCategory.Event:
                    return "V";
                case NodeCategory.Boss:
                    return "B";
                default:
                    return UntypedLetter;
            }
        }

        public static string GetNodeLabel(MapNode node)
        {
            if (node.Type == null)
            {
                return $"{UntypedLetter}{node.Column}";
            }

            return $"{GetCategoryLetter(node.Type.Category)}{node.Column}";
        }

        private static string FormatSummary(MapGraph graph)
        {
            int totalNodes = 0;
            Dictionary<string, int> letterCounts = new Dictionary<string, int>();
            foreach (MapNode node in graph.AllNodes)
            {
                totalNodes++;
                string letter = node.Type == null ? UntypedLetter : GetCategoryLetter(node.Type.Category);
                letterCounts.TryGetValue(letter, out int count);
                letterCounts[letter] = count + 1;
            }

            List<string> perFloor = new List<string>(graph.FloorCount);
            for (int floor = 0; floor < graph.FloorCount; floor++)
            {
                perFloor.Add($"F{floor}={graph.GetFloor(floor).Count}");
            }

            List<string> perType = new List<string>(SummaryCategories.Length + 1);
            foreach (NodeCategory category in SummaryCategories)
            {
                string letter = GetCategoryLetter(category);
                letterCounts.TryGetValue(letter, out int count);
                perType.Add($"{letter}={count}");
            }
            if (letterCounts.TryGetValue(UntypedLetter, out int untypedCount))
            {
                perType.Add($"{UntypedLetter}={untypedCount}");
            }

            return $"Nodes: {totalNodes} (incl. boss) | Per floor: {string.Join(" ", perFloor)} | Start nodes: {graph.StartNodes.Count} | Types: {string.Join(" ", perType)}";
        }
    }
}
