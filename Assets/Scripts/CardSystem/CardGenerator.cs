using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace CardCore.CardSystem
{
    [System.Serializable]
    public class ExecPathData
    {
        public List<List<int>> three;
        public List<List<int>> four;
        public List<List<int>> five;
    }


    public class CardGenerator
    {
        private static readonly (int, float)[] ValueSizeWeights = { (1, 0.5f), (2, 0.3f), (3, 0.2f) };
        private System.Random rng;
        private static ExecPathData execPaths;

        public CardGenerator(int? seed = null)
        {
            rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
            LoadExecPaths();
        }

        private void LoadExecPaths()
        {
            if (execPaths == null)
            {
                var jsonAsset = Resources.Load<TextAsset>("Data/exec_paths");
                // A bit of a hack to match the python json structure
                var jsonString = jsonAsset.text.Replace("\"3\"", "\"three\"").Replace("\"4\"", "\"four\"").Replace("\"5\"", "\"five\"");
                execPaths = JsonUtility.FromJson<ExecPathData>(jsonString);
            }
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
            var paths = size switch
            {
                1 => execPaths.three,
                2 => execPaths.four,
                3 => execPaths.five,
                _ => new List<List<int>>()
            };

            if (paths.Count == 0) throw new System.Exception($"No exec paths found for size {size}");
            
            var chosenPath = paths[rng.Next(paths.Count)];
            return chosenPath.Select(p => new Vector2Int(p[0], p[1])).ToList();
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
