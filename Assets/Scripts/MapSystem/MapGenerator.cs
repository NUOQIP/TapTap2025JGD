using System.Collections.Generic;
using UnityEngine;

namespace CardCore.MapSystem
{
    public static class MapGenerator
    {
        private static readonly MapNodeType[] midTypes = new[]
        {
            MapNodeType.Enemy, MapNodeType.Event, MapNodeType.Rest, MapNodeType.Shop, MapNodeType.Enemy,
            MapNodeType.Enemy, MapNodeType.Elite
        };

        public static MapGraph Generate(int rows = 8, int minCols = 3, int maxCols = 5, int seed = 0)
        {
            var rng = (seed == 0) ? new System.Random() : new System.Random(seed);
            var graph = new MapGraph();
            int idCounter = 0;

            // 起始行（第0行）
            var startRow = new List<MapNode> { new MapNode(idCounter++, 0, 0, MapNodeType.Event) };
            graph.Rows.Add(startRow);
            graph.StartNode = startRow[0];

            // 中间行
            for (int r = 1; r < rows - 1; r++)
            {
                int cols = rng.Next(minCols, maxCols + 1);
                var row = new List<MapNode>();
                for (int c = 0; c < cols; c++)
                {
                    var type = midTypes[rng.Next(0, midTypes.Length)];
                    row.Add(new MapNode(idCounter++, r, c, type));
                }
                graph.Rows.Add(row);
            }

            // Boss 行
            var bossRow = new List<MapNode> { new MapNode(idCounter++, rows - 1, 0, MapNodeType.Boss) };
            graph.Rows.Add(bossRow);
            graph.BossNode = bossRow[0];

            // 连接边：每个节点连到下一行1-2个节点，确保连通
            for (int r = 0; r < graph.Rows.Count - 1; r++)
            {
                var cur = graph.Rows[r];
                var nxt = graph.Rows[r + 1];
                foreach (var n in cur)
                {
                    int links = rng.Next(1, Mathf.Min(3, nxt.Count + 1)); // 1或2条边
                    var used = new HashSet<int>();
                    for (int i = 0; i < links; i++)
                    {
                        int idx = rng.Next(0, nxt.Count);
                        if (used.Contains(idx)) { i--; continue; }
                        used.Add(idx);
                        n.Next.Add(nxt[idx]);
                    }
                }

                // 确保下一行的每个点都至少被一个上一行点连接
                for (int i = 0; i < nxt.Count; i++)
                {
                    bool incoming = false;
                    foreach (var n in cur)
                    {
                        if (n.Next.Contains(nxt[i])) { incoming = true; break; }
                    }
                    if (!incoming)
                    {
                        // 连接到当前行的随机一个点
                        cur[rng.Next(0, cur.Count)].Next.Add(nxt[i]);
                    }
                }
            }

            // 计算UI坐标（规范化到0..1范围内，UI再缩放）
            for (int r = 0; r < graph.Rows.Count; r++)
            {
                var row = graph.Rows[r];
                int count = row.Count;
                for (int c = 0; c < count; c++)
                {
                    float x = (count == 1) ? 0.5f : (0.1f + 0.8f * c / (count - 1));
                    float y = (float)r / (graph.Rows.Count - 1);
                    row[c].UIPos = new Vector2(x, y);
                }
            }

            return graph;
        }
    }
}
