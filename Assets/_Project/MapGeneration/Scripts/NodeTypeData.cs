using UnityEngine;
using AnadaEterna.Core;

namespace AnadaEterna.MapGeneration
{
    [CreateAssetMenu(fileName = "NodeType_New", menuName = "AnadaEterna/MapGeneration/NodeType")]
    public class NodeTypeData : ScriptableObject
    {
        [SerializeField] private NodeCategory category;
        [SerializeField] private string keyName;
        [SerializeField] private Sprite icon;
        public NodeCategory Category => this.category;
        public string KeyName => this.keyName;
        public Sprite Icon => this.icon;

        private void OnValidate()
        {
            if (this.category == NodeCategory.None)
            {
                Debug.LogWarning($"Node type '{name}' has category None.", this);
            }

            if (string.IsNullOrWhiteSpace(this.keyName))
            {
                Debug.LogWarning($"Node type '{name}' has an empty name key.", this);
            }
            else if (!TextTable.Contains(this.keyName))
            {
                Debug.LogWarning($"Node type '{name}': key '{this.keyName}' was not found in the text table.", this);
            }
        }
    }
}
