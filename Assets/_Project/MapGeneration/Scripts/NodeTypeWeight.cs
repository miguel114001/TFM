using System;
using UnityEngine;

namespace AnadaEterna.MapGeneration
{
    [Serializable]
    public class NodeTypeWeight
    {
        [SerializeField] private NodeTypeData type;
        [SerializeField, Min(0)] private float weight;
        [SerializeField, Min(0)] private int minFloor;
        public NodeTypeData Type => this.type;
        public float Weight => this.weight;
        public int MinFloor => this.minFloor; 
    }
}
