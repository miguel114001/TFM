using System.Collections.Generic;
using UnityEngine;

namespace AnadaEterna.MapGeneration
{
    [CreateAssetMenu(fileName = "MapConfig_New", menuName = "AnadaEterna/MapGeneration/MapConfig")]
    public class MapConfigData : ScriptableObject
    {
        [SerializeField, Min(2)] private int floorCount;
        [SerializeField, Min(1)] private int columnCount;
        [SerializeField, Min(1)] private int pathCount;
        [SerializeField] private NodeTypeData firstFloorType;
        [SerializeField] private NodeTypeData preBossFloorType;
        [SerializeField] private NodeTypeData bossType;
        [SerializeField] private NodeTypeData fallbackType;
        [SerializeField, Min(1)] private int visionSteps = 2;
        [SerializeField, Min(1)] private int revealFloorCount = 3;
        [SerializeField] private List<NodeTypeWeight> randomTypes = new List<NodeTypeWeight>();
        public int FloorCount => this.floorCount;
        public int ColumnCount => this.columnCount;
        public int PathCount => this.pathCount;
        public NodeTypeData FirstFloorType => this.firstFloorType;
        public NodeTypeData PreBossFloorType => this.preBossFloorType;
        public NodeTypeData BossType => this.bossType;
        public NodeTypeData FallbackType => this.fallbackType;
        public IReadOnlyList<NodeTypeWeight> RandomTypes => this.randomTypes;
        public int VisionSteps => this.visionSteps;
        public int RevealFloorCount => this.revealFloorCount;

        private void OnValidate()
        {
            ValidateFixedType(this.firstFloorType, "first floor type");
            ValidateFixedType(this.preBossFloorType, "pre-boss floor type");
            ValidateFixedType(this.bossType, "boss type");
            ValidateFixedType(this.fallbackType, "fallback type");

            if (this.bossType != null && this.bossType.Category != NodeCategory.Boss)
            {
                Debug.LogWarning($"Map config '{name}': boss type '{this.bossType.name}' is not of category Boss.", this);
            }
            if(this.fallbackType != null && this.fallbackType.Category == NodeCategory.Boss)
            {
                Debug.LogWarning($"Map config '{name}': fallback type '{this.fallbackType.name}' cannot be category Boss.", this);
            }

            if (this.randomTypes.Count == 0)
            {
                Debug.LogWarning($"Map config '{name}' has no random types.", this);
                return;
            }

            bool hasPositiveWeight = false;
            HashSet<NodeTypeData> seenTypes = new HashSet<NodeTypeData>();
            for (int i = 0; i < this.randomTypes.Count; i++)
            {
                NodeTypeWeight entry = this.randomTypes[i];
                if (entry.Type == null)
                {
                    Debug.LogWarning($"Map config '{name}': random entry {i} has no type assigned.", this);
                    continue;
                }
                if (entry.Weight > 0f)
                {
                    hasPositiveWeight = true;
                }
                if (!seenTypes.Add(entry.Type))
                {
                    Debug.LogWarning($"Map config '{name}': random entry {i} repeats type '{entry.Type.name}'.", this);
                }
                if (entry.Type.Category == NodeCategory.Boss)
                {
                    Debug.LogWarning($"Map config '{name}': random entry {i} is of category Boss; the boss is only placed by the fixed rule.", this);
                }
                if (entry.MinFloor >= this.floorCount - 1)
                {
                    Debug.LogWarning($"Map config '{name}': random entry {i} has min floor {entry.MinFloor} and will never appear (floor count {this.floorCount}).", this);
                }
            }

            if (!hasPositiveWeight)
            {
                Debug.LogWarning($"Map config '{name}': no random entry has a weight greater than 0.", this);
            }
        }

        private void ValidateFixedType(NodeTypeData type, string label)
        {
            if (type == null)
            {
                Debug.LogWarning($"Map config '{name}' has no {label} assigned.", this);
            }
        }
    }
}
