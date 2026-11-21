using System;
using System.Collections.Generic;
using System.Text;
using AnadaEterna.Core;
using UnityEditor;
using UnityEngine;

namespace AnadaEterna.MapGeneration
{
    public static class MapGeneratorCheckMenu
    {
        private const int SeedCount = 1000;

        private static readonly NodeCategory[] IntermediateCategories =
        {
            NodeCategory.Combat,
            NodeCategory.Elite,
            NodeCategory.Rest,
            NodeCategory.Shop,
            NodeCategory.Event
        };

        [MenuItem("AnadaEterna/Tests/Map Generator")]
        private static void Run()
        {
            List<MapConfigData> configs = LoadConfigs();
            if (configs.Count == 0)
            {
                Debug.LogWarning("[Map Generator] No MapConfigData assets found.");
                return;
            }

            foreach (MapConfigData config in configs)
            {
                CheckConfig(config);
            }
        }

        private static List<MapConfigData> LoadConfigs()
        {
            string[] guids = AssetDatabase.FindAssets("t:MapConfigData");
            List<string> paths = new List<string>(guids.Length);
            foreach (string guid in guids)
            {
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            }
            paths.Sort(StringComparer.Ordinal);

            List<MapConfigData> configs = new List<MapConfigData>(paths.Count);
            foreach (string path in paths)
            {
                MapConfigData config = AssetDatabase.LoadAssetAtPath<MapConfigData>(path);
                if (config != null)
                {
                    configs.Add(config);
                }
            }
            return configs;
        }

        private static void CheckConfig(MapConfigData config)
        {
            MapStats stats = new MapStats();
            System.Diagnostics.Stopwatch totalWatch = System.Diagnostics.Stopwatch.StartNew();
            System.Diagnostics.Stopwatch generationWatch = new System.Diagnostics.Stopwatch();

            for (int seed = 1; seed <= SeedCount; seed++)
            {
                MapGraph graph = null;
                string error;
                try
                {
                    error = CheckSeed(config, seed, generationWatch, out graph);
                }
                catch (Exception exception)
                {
                    error = $"{exception.GetType().Name}: {exception.Message}";
                }

                if (error != null)
                {
                    string map = graph != null ? MapDebugFormatter.Format(graph) : "(no map generated)";
                    Debug.LogError($"[Map Generator] {config.name}, seed {seed}: {error}\n{map}", config);
                    return;
                }

                stats.Add(graph);
            }

            totalWatch.Stop();
            Debug.Log(stats.Format(config, totalWatch.Elapsed.TotalMilliseconds, generationWatch.Elapsed.TotalMilliseconds), config);
        }

        private static string CheckSeed(MapConfigData config, int seed, System.Diagnostics.Stopwatch generationWatch, out MapGraph graph)
        {
            RunSeed runSeed = new RunSeed(seed);

            generationWatch.Start();
            graph = MapGenerator.Generate(config, runSeed);
            generationWatch.Stop();

            if (!MapValidator.TryValidate(graph, config, out string validationError))
            {
                return validationError;
            }

            MapGraph again = MapGenerator.Generate(config, runSeed);
            string againText = MapDebugFormatter.Format(again);
            if (MapDebugFormatter.Format(graph) != againText)
            {
                return $"Not reproducible. Second map:\n{againText}";
            }

            return null;
        }

        private sealed class MapStats
        {
            private readonly Dictionary<NodeCategory, int> intermediateCounts = new Dictionary<NodeCategory, int>();
            private int mapCount;
            private long totalNodes;
            private int minNodes = int.MaxValue;
            private int maxNodes;
            private long totalStartNodes;
            private int intermediateTotal;

            public void Add(MapGraph graph)
            {
                int nodeCount = 0;
                foreach (MapNode node in graph.AllNodes)
                {
                    nodeCount++;
                }

                this.mapCount++;
                this.totalNodes += nodeCount;
                this.minNodes = Math.Min(this.minNodes, nodeCount);
                this.maxNodes = Math.Max(this.maxNodes, nodeCount);
                this.totalStartNodes += graph.StartNodes.Count;

                for (int floor = 1; floor <= graph.FloorCount - 2; floor++)
                {
                    foreach (MapNode node in graph.GetFloor(floor))
                    {
                        NodeCategory category = node.Type.Category;
                        this.intermediateCounts.TryGetValue(category, out int count);
                        this.intermediateCounts[category] = count + 1;
                        this.intermediateTotal++;
                    }
                }
            }

            public string Format(MapConfigData config, double totalMilliseconds, double generationMilliseconds)
            {
                StringBuilder builder = new StringBuilder();
                builder.AppendLine($"[Map Generator] {config.name}: {this.mapCount} seeds OK in {totalMilliseconds:F1} ms ({totalMilliseconds / this.mapCount:F3} ms/seed)");
                builder.AppendLine($"Generation only: {generationMilliseconds:F1} ms ({generationMilliseconds / this.mapCount:F3} ms/map)");
                builder.AppendLine($"Nodes per map: avg {(double)this.totalNodes / this.mapCount:F1}, min {this.minNodes}, max {this.maxNodes} (incl. boss)");
                builder.AppendLine($"Start nodes: avg {(double)this.totalStartNodes / this.mapCount:F1}");
                builder.Append(FormatIntermediateTypes(config));
                return builder.ToString();
            }

            private string FormatIntermediateTypes(MapConfigData config)
            {
                if (this.intermediateTotal == 0)
                {
                    return "Intermediate types: none";
                }

                Dictionary<NodeCategory, double> weights = new Dictionary<NodeCategory, double>();
                double totalWeight = 0;
                foreach (NodeTypeWeight entry in config.RandomTypes)
                {
                    if (entry.Type == null || entry.Weight <= 0f)
                    {
                        continue;
                    }
                    weights.TryGetValue(entry.Type.Category, out double weight);
                    weights[entry.Type.Category] = weight + entry.Weight;
                    totalWeight += entry.Weight;
                }

                List<string> parts = new List<string>(IntermediateCategories.Length);
                foreach (NodeCategory category in IntermediateCategories)
                {
                    this.intermediateCounts.TryGetValue(category, out int count);
                    weights.TryGetValue(category, out double weight);
                    double observed = 100.0 * count / this.intermediateTotal;
                    double expected = totalWeight > 0 ? 100.0 * weight / totalWeight : 0;
                    parts.Add($"{MapDebugFormatter.GetCategoryLetter(category)}={count} ({observed:F1}%, weight {expected:F1}%)");
                }

                return $"Intermediate types ({this.intermediateTotal} nodes): {string.Join(" ", parts)}";
            }
        }
    }
}
