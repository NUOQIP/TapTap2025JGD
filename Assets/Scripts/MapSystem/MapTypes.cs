using System.Collections.Generic;
using UnityEngine;

namespace CardCore.MapSystem
{
    public enum MapNodeType
    {
        Enemy,
        Elite,
        Rest,
        Shop,
        Event,
        Boss
    }

    public class MapNode
    {
        public int Id { get; private set; }
        public int Row { get; private set; }
        public int Col { get; private set; }
        public MapNodeType Type { get; private set; }
        public readonly List<MapNode> Next = new List<MapNode>();

        // 供UI定位
        public Vector2 UIPos;

        public MapNode(int id, int row, int col, MapNodeType type)
        {
            Id = id;
            Row = row;
            Col = col;
            Type = type;
        }
    }

    public class MapGraph
    {
        public List<List<MapNode>> Rows = new List<List<MapNode>>();
        public MapNode StartNode;
        public MapNode BossNode;
    }
}
