using System;
using System.Collections.Generic;
using System.Linq;
using CardSystem;
using UnityEngine;

namespace CardCore.CardSystem
{
    public class Card
    {
        public int CardId { get; private set; }
        public string CardName { get; private set; }
        public int CurrentValue { get; set; }
        
        // 卡牌的使用者（用于BUFF系统）
        public BattleSystem.Unit Owner { get; set; }
        
        // 特殊卡牌标记（如广告弹窗，回合结束时除外而非进入弃牌堆）
        public bool IsExcludedCard { get; set; } = false;

        private class BackpackContent
        {
            public Spell Spell;
            public Vector2Int Location;
            public int Rotation;
        }

        private List<BackpackContent> backpackContent = new List<BackpackContent>();
        private int[,] backpackActive = new int[5, 5]
        {
            {0, 0, 0, 0, 0},
            {0, 1, 1, 1, 0},
            {0, 1, 1, 1, 0},
            {0, 1, 1, 1, 0},
            {0, 0, 0, 0, 0}
        };
        private int[,] backpackContentId = new int[5, 5]
        {
            {-1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1},
            {-1, -1, -1, -1, -1}
        };
        public List<Vector2Int> BackpackExec { get; set; } = new List<Vector2Int>
        {
            new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(1, 3)
        };

        public Card(int cardId, string cardName, int value = 5, Vector2Int? valueLocation = null)
        {
            CardId = cardId;
            CardName = cardName;

            var spell = new Spell(-1, "Value", SpellType.Number, SpellShape.SmallRect, value, 0, "Value X", false);
            AppendSpellLocation(spell, valueLocation ?? new Vector2Int(1, 1));
            CurrentValue = GetCardValue();
        }

        public void ExecSpell(BattleSystem.Unit target = null)
        {
            CurrentValue = GetCardValue();
            var executedIds = new HashSet<int>();

            foreach (var item in backpackContent)
            {
                var spell = item.Spell;
                if (spell.IsTrigger || spell.Type == SpellType.Number) continue;
                if (executedIds.Contains(spell.Id)) continue;
                
                executedIds.Add(spell.Id);
                spell.Execute(target, this, Owner);
            }

            foreach (var spell in GetExecSpellList())
            {
                if (spell.IsTrigger)
                {
                    spell.Execute(target, this, Owner);
                }
            }
        }

        public int GetCardValue()
        {
            return backpackContent.FirstOrDefault(item => item.Spell.Type == SpellType.Number)?.Spell.Value ?? 0;
        }

        public bool AppendSpellLocation(Spell spell, Vector2Int location, int rotation = 0)
        {
            var normCoords = GetSpellNormalizedCoords(spell, rotation);
            int rows = backpackActive.GetLength(0);
            int cols = backpackActive.GetLength(1);

            foreach (var coord in normCoords)
            {
                int x = location.x + coord.x;
                int y = location.y + coord.y;
                if (x < 0 || x >= rows || y < 0 || y >= cols || backpackActive[x, y] != 1)
                {
                    return false;
                }
            }

            int spellIndex = backpackContent.Count;
            foreach (var coord in normCoords)
            {
                int x = location.x + coord.x;
                int y = location.y + coord.y;
                backpackActive[x, y] = 2;
                backpackContentId[x, y] = spellIndex;
            }

            backpackContent.Add(new BackpackContent { Spell = spell, Location = location, Rotation = rotation });
            return true;
        }

        public bool RemoveSpellLocation(Vector2Int location)
        {
            if (location.x < 0 || location.x >= backpackContentId.GetLength(0) || location.y < 0 || location.y >= backpackContentId.GetLength(1))
                return false;

            int spellId = backpackContentId[location.x, location.y];
            if (spellId < 0 || spellId >= backpackContent.Count) return false;

            var spellInfo = backpackContent[spellId];
            var normCoords = GetSpellNormalizedCoords(spellInfo.Spell, spellInfo.Rotation);

            foreach (var coord in normCoords)
            {
                int x = spellInfo.Location.x + coord.x;
                int y = spellInfo.Location.y + coord.y;
                if (x >= 0 && x < backpackActive.GetLength(0) && y >= 0 && y < backpackActive.GetLength(1))
                {
                    backpackActive[x, y] = 1;
                    backpackContentId[x, y] = -1;
                }
            }

            backpackContent.RemoveAt(spellId);

            for (int r = 0; r < backpackContentId.GetLength(0); r++)
            {
                for (int c = 0; c < backpackContentId.GetLength(1); c++)
                {
                    if (backpackContentId[r, c] > spellId)
                    {
                        backpackContentId[r, c]--;
                    }
                }
            }
            return true;
        }

        public int GetExecSpellCount()
        {
            int count = GetExecSpellList().Count;
            Debug.Log($"[Card-{CardName}] GetExecSpellCount() = {count}");
            return count;
        }

        public List<Spell> GetExecSpellList()
        {
            var execSpellList = new List<Spell>();
            var visitedSpellIds = new HashSet<int>();

            Debug.Log($"[Card-{CardName}] GetExecSpellList() - BackpackExec路径数: {BackpackExec?.Count ?? 0}");
            
            if (BackpackExec == null || BackpackExec.Count == 0)
            {
                Debug.LogWarning($"[Card-{CardName}] ⚠️ BackpackExec为空或没有路径！");
                return execSpellList;
            }

            foreach (var position in BackpackExec)
            {
                Debug.Log($"[Card-{CardName}]   - 检查位置: ({position.x}, {position.y})");
                
                if (position.x >= 0 && position.x < backpackContentId.GetLength(0) && position.y >= 0 && position.y < backpackContentId.GetLength(1))
                {
                    int spellId = backpackContentId[position.x, position.y];
                    Debug.Log($"[Card-{CardName}]     SpellId: {spellId}");
                    
                    if (spellId >= 0 && !visitedSpellIds.Contains(spellId))
                    {
                        var spell = backpackContent[spellId].Spell;
                        Debug.Log($"[Card-{CardName}]     Spell: {spell.Name}, IsTrigger: {spell.IsTrigger}");
                        
                        if (spell.IsTrigger)
                        {
                            visitedSpellIds.Add(spellId);
                            execSpellList.Add(spell);
                            Debug.Log($"[Card-{CardName}]     ✅ 添加到执行列表");
                        }
                        else
                        {
                            Debug.Log($"[Card-{CardName}]     ❌ 非触发类法术，跳过");
                        }
                    }
                }
                else
                {
                    Debug.LogWarning($"[Card-{CardName}]     ⚠️ 位置超出背包范围！");
                }
            }
            
            Debug.Log($"[Card-{CardName}] 最终执行列表: {execSpellList.Count} 个触发类法术");
            return execSpellList;
        }

        private List<Vector2Int> GetSpellNormalizedCoords(Spell spell, int rotation)
        {
            var shapeCoords = spell.GetShapeCoords();
            var rotated = RotateCoords(shapeCoords, rotation);
            return NormalizeCoords(rotated);
        }

        private List<Vector2Int> RotateCoords(List<Vector2Int> coords, int angle)
        {
            return angle switch
            {
                90 => coords.Select(c => new Vector2Int(-c.y, c.x)).ToList(),
                180 => coords.Select(c => new Vector2Int(-c.x, -c.y)).ToList(),
                270 => coords.Select(c => new Vector2Int(c.y, -c.x)).ToList(),
                _ => coords,
            };
        }

        private List<Vector2Int> NormalizeCoords(List<Vector2Int> coords)
        {
            if (!coords.Any()) return coords;
            int minX = coords.Min(c => c.x);
            int minY = coords.Min(c => c.y);
            return coords.Select(c => new Vector2Int(c.x - minX, c.y - minY)).ToList();
        }
        
        // ==================== 扩展方法（用于词条系统） ====================
        
        private int useCount = 0; // 卡牌使用次数
        private bool loopFlag = false; // 循环标记
        
        /// <summary>
        /// 获取卡牌使用次数（用于【自增】词条）
        /// </summary>
        public int GetUseCount()
        {
            return useCount;
        }
        
        /// <summary>
        /// 增加使用次数
        /// </summary>
        public void IncrementUseCount()
        {
            useCount++;
        }
        
        /// <summary>
        /// 重置使用次数
        /// </summary>
        public void ResetUseCount()
        {
            useCount = 0;
        }
        
        /// <summary>
        /// 设置循环标记（用于【循环】词条）
        /// </summary>
        public void SetLoopFlag(bool value)
        {
            loopFlag = value;
        }
        
        /// <summary>
        /// 获取循环标记
        /// </summary>
        public bool GetLoopFlag()
        {
            return loopFlag;
        }
        
        /// <summary>
        /// 获取卡牌词条数量（用于【超量】【矩阵】词条）
        /// </summary>
        public int GetSpellCount()
        {
            return backpackContent.Count;
        }
    }
}
