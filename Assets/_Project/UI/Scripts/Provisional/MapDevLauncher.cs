using UnityEngine;
using AnadaEterna.Core;
using AnadaEterna.MapGeneration;

namespace AnadaEterna.UI
{
    public class MapDevLauncher : MonoBehaviour
    {
        [SerializeField] private MapConfigData config;
        [SerializeField] private int runSeedValue;
        [SerializeField] private float columnSpacing = 1f;
        [SerializeField] private float floorSpacing = 1f;
        [SerializeField] private float nodeRadius = 0.2f;
        [SerializeField] private MapScreen mapScreen;

        private MapGraph graph;
        private MapProgress progress;

        private void OnEnable()
        {
            if (this.mapScreen != null)
            {
                this.mapScreen.NodeChosen += this.OnNodeChosen;
            }
        }

        private void OnDisable()
        {
            if (this.mapScreen != null)
            {
                this.mapScreen.NodeChosen -= this.OnNodeChosen;
            }
        }

        void Start()
        {
            this.Generate();
        }

        [ContextMenu("Regenerate")]
        private void Regenerate() => this.Generate();

        private void Generate()
        {
            if (this.config == null)
            {
                Debug.LogWarning("MapDevLauncher: config is not assigned", this);
                return;
            }

            RunSeed seed = ResolveSeed();
            this.graph = MapGenerator.Generate(this.config, seed);
            Debug.Log($"Map seed: {seed.Value}\n{MapDebugFormatter.Format(this.graph)}");

            this.progress = new MapProgress(this.graph);
            if (this.mapScreen != null && Application.isPlaying)
            {
                this.mapScreen.Show(this.progress);
            }

#if UNITY_EDITOR
            UnityEditor.SceneView.RepaintAll();
#endif
        }

        private void OnNodeChosen(MapNode node)
        {
            if (this.progress == null)
            {
                return;
            }

            this.progress.MoveTo(node);
            Debug.Log($"Moved to {node} {MapDebugFormatter.GetNodeLabel(node)}", this);

            if (this.progress.IsComplete)
            {
                Debug.Log("Map complete", this);
            }
        }

        private RunSeed ResolveSeed()
        {
            int seedValue = this.runSeedValue;
            if (seedValue == 0)
            {
                seedValue = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
                if (seedValue == 0)
                {
                    seedValue = 1;
                }
            }
            return new RunSeed(seedValue);
        }

        private Vector3 GetNodePosition(MapNode node)
        {
            return this.transform.position + new Vector3(node.Column * this.columnSpacing, node.Floor * this.floorSpacing, 0f);
        }

        private static Color GetNodeColor(MapNode node)
        {
            if (node.Type == null)
            {
                return Color.white;
            }

            return node.Type.Category switch
            {
                NodeCategory.Combat => Color.gray,
                NodeCategory.Elite => Color.red,
                NodeCategory.Rest => Color.green,
                NodeCategory.Shop => Color.yellow,
                NodeCategory.Event => Color.cyan,
                NodeCategory.Boss => Color.magenta,
                _ => Color.white
            };
        }

        private void OnDrawGizmos()
        {
            if (this.graph == null)
            {
                return;
            }

            foreach (MapNode node in this.graph.AllNodes)
            {
                Vector3 position = GetNodePosition(node);

                Gizmos.color = Color.white;
                foreach (MapNode next in node.Next)
                {
                    Gizmos.DrawLine(position, GetNodePosition(next));
                }

                Gizmos.color = GetNodeColor(node);
                Gizmos.DrawSphere(position, this.nodeRadius);

#if UNITY_EDITOR
                UnityEditor.Handles.Label(position + Vector3.up * this.nodeRadius * 1.5f, MapDebugFormatter.GetNodeLabel(node));
#endif
            }
        }
    }
}
