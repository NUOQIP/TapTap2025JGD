using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using CardSystem;

namespace CardCore.CardSystem
{
    [System.Serializable]
    public class ExecPathData
    {
        public List<List<int>> three;
        public List<List<int>> four;
        public List<List<int>> five;
    }

    [System.Serializable]
    public class ExecPathsRoot
    {
        public List<List<List<int>>> paths_3;
        public List<List<List<int>>> paths_4;
        public List<List<List<int>>> paths_5;
    }

    public class CardGenerator
    {
        private static readonly (int, float)[] ValueSizeWeights = { (1, 0.5f), (2, 0.3f), (3, 0.2f) };
        private System.Random rng;
        private static Dictionary<int, List<List<Vector2Int>>> execPathsDict;

        public CardGenerator(int? seed = null)
        {
            rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
            LoadExecPaths();
        }

        private void LoadExecPaths()
        {
            if (execPathsDict == null)
            {
                execPathsDict = new Dictionary<int, List<List<Vector2Int>>>();
                
                var jsonAsset = Resources.Load<TextAsset>("Data/exec_paths");
                if (jsonAsset == null)
                {
                    Debug.LogError("Failed to load Data/exec_paths from Resources");
                    // 提供默认路径
                    CreateDefaultPaths();
                    return;
                }

                try
                {
                    // 使用 SimpleJSON 或手动解析
                    ParseExecPathsJson(jsonAsset.text);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Failed to parse exec_paths.json: {e.Message}");
                    CreateDefaultPaths();
                }
            }
        }

        private void ParseExecPathsJson(string jsonText)
        {
            // 手动解析 JSON（因为结构是 {"3": [...], "4": [...], "5": [...]}）
            var dict = MiniJSON.Json.Deserialize(jsonText) as Dictionary<string, object>;
            
            if (dict != null)
            {
                ParsePathsForSize(dict, "3", 3);
                ParsePathsForSize(dict, "4", 4);
                ParsePathsForSize(dict, "5", 5);
            }
        }

        private void ParsePathsForSize(Dictionary<string, object> dict, string key, int size)
        {
            if (dict.ContainsKey(key))
            {
                var pathsList = dict[key] as List<object>;
                var convertedPaths = new List<List<Vector2Int>>();

                foreach (List<object> path in pathsList)
                {
                    var convertedPath = new List<Vector2Int>();
                    foreach (List<object> coord in path)
                    {
                        if (coord.Count >= 2)
                        {
                            int x = System.Convert.ToInt32(coord[0]);
                            int y = System.Convert.ToInt32(coord[1]);
                            convertedPath.Add(new Vector2Int(x, y));
                        }
                    }
                    convertedPaths.Add(convertedPath);
                }

                execPathsDict[size] = convertedPaths;
            }
        }

        private void CreateDefaultPaths()
        {
            // 创建默认执行路径
            execPathsDict = new Dictionary<int, List<List<Vector2Int>>>
            {
                [3] = new List<List<Vector2Int>>
                {
                    new List<Vector2Int> { new(1, 1), new(1, 2), new(1, 3) }
                },
                [4] = new List<List<Vector2Int>>
                {
                    new List<Vector2Int> { new(1, 1), new(1, 2), new(1, 3), new(1, 4) }
                },
                [5] = new List<List<Vector2Int>>
                {
                    new List<Vector2Int> { new(1, 1), new(1, 2), new(1, 3), new(1, 4), new(1, 5) }
                }
            };
        }

        private int ChooseValueSize()
        {
            double r = rng.NextDouble();
            float acc = 0.0f;
            foreach (var (size, weight) in ValueSizeWeights)
            {
                acc += weight;
                if (r <= acc) return size;
            }
            return ValueSizeWeights.Last().Item1;
        }

        private List<Vector2Int> ChooseExecPath(int size)
        {
            int pathSize = size switch
            {
                1 => 3,
                2 => 4,
                3 => 5,
                _ => 3
            };

            if (!execPathsDict.ContainsKey(pathSize) || execPathsDict[pathSize].Count == 0)
            {
                Debug.LogWarning($"No exec paths found for size {pathSize}, using default");
                // 返回默认路径
                return Enumerable.Range(1, pathSize).Select(i => new Vector2Int(1, i)).ToList();
            }

            var paths = execPathsDict[pathSize];
            var chosenPath = paths[rng.Next(paths.Count)];
            return new List<Vector2Int>(chosenPath);
        }

        private bool PlaceValueSpell(Card card, int value, int size)
        {
            var shape = size switch
            {
                1 => SpellShape.SmallRect,
                2 => SpellShape.Line2,
                3 => SpellShape.Line3,
                _ => SpellShape.SmallRect
            };
            var numberSpell = new Spell(-1, "Value", SpellType.Number, shape, value, 0, "Value X", false);

            // For simplicity, we try to place it at a few random locations
            for(int i = 0; i < 20; i++)
            {
                int x = rng.Next(0, 5);
                int y = rng.Next(0, 5);
                if (card.AppendSpellLocation(numberSpell, new Vector2Int(x, y)))
                {
                    return true;
                }
            }
            return false;
        }

        private void PlaceRandomSpells(Card card, int countMin = 0, int countMax = 3)
        {
            int[] availableIds = { 1, 2, 3 };
            int n = rng.Next(countMin, countMax + 1);
            for (int i = 0; i < n; i++)
            {
                int sid = availableIds[rng.Next(availableIds.Length)];
                var spell = new Spell(sid);
                
                for (int j = 0; j < 30; j++) // Try 30 times
                {
                    int x = rng.Next(0, 5);
                    int y = rng.Next(0, 5);
                    int rot = rng.Next(0, 4) * 90;
                    if (card.AppendSpellLocation(spell, new Vector2Int(x, y), rot))
                    {
                        break;
                    }
                }
            }
        }

        public Card GenerateCard(int cardId, string namePrefix = "GeneratedCard")
        {
            int value = rng.Next(5, 16);
            int size = ChooseValueSize();
            
            // Create card with a default small value spell first
            var card = new Card(cardId, $"{namePrefix}{cardId}", value);
            
            // Remove the default and place a new one with correct size
            card.RemoveSpellLocation(new Vector2Int(1, 1)); // Default location
            PlaceValueSpell(card, value, size);

            card.BackpackExec = ChooseExecPath(size);
            PlaceRandomSpells(card);
            
            return card;
        }
    }
}
