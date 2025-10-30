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
        public BattleSystem.Unit Owner { get; set; }
        public bool IsExcludedCard { get; set; } = false;
        
        private class BackpackContent
        {
            public int PlacementId;
            public Spell Spell;
            public Vector2Int Location;
            public int Rotation;
        }
        
        private readonly Dictionary<int, BackpackContent> _placements = new Dictionary<int, BackpackContent>();
        private int _nextPlacementId = 1;
        
        private readonly int[,] backpackActive = new int[5, 5]
        {
            {0, 0, 0, 0, 0},
            {0, 1, 1, 1, 0},
            {0, 1, 1, 1, 0},
            {0, 1, 1, 1, 0},
            {0, 0, 0, 0, 0}
        };
        
        private readonly int[,] backpackContentId = new int[5, 5]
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

        /// <summary>
        /// 若该 placement 对应的触发类 Spell 的任一覆盖格不在 BackpackExec，则把其“主格”加入执行路径。
        /// insertIndex=null 表示追加到末尾；否则在指定位置插入。
        /// 返回 true 表示路径有改动。
        /// </summary>
        public bool EnsureExecIncludesPlacement(int placementId, int? insertIndex = null)
        {
            if (!_placements.TryGetValue(placementId, out var info)) return false;
            var spell = info.Spell;
            if (spell == null || !spell.IsTrigger) return false;

            var world = GetSpellWorldCells(placementId);
            if (world == null || world.Count == 0) return false;
            
            foreach (var p in world)
            {
                if (BackpackExec.Contains(p)) return false;
            }
            
            int minX = world.Min(v => v.x);
            int minY = world.Min(v => v.y);
            var primary = new Vector2Int(minX, minY);

            if (insertIndex.HasValue && insertIndex.Value >= 0 && insertIndex.Value <= BackpackExec.Count)
                BackpackExec.Insert(insertIndex.Value, primary);
            else
                BackpackExec.Add(primary);

            return true;
        }

        /// <summary>
        /// 清理执行路径中不再被任何“触发类”放置覆盖的节点。
        /// </summary>
        public int PruneExecCellsWithoutTriggers()
        {
            int removed = 0;
            for (int i = BackpackExec.Count - 1; i >= 0; i--)
            {
                var cell = BackpackExec[i];
                bool coveredByTrigger = false;

                foreach (var kv in _placements)
                {
                    var bc = kv.Value;
                    if (bc.Spell == null || !bc.Spell.IsTrigger) continue;

                    var world = GetSpellWorldCells(bc.PlacementId);
                    for (int j = 0; j < world.Count; j++)
                    {
                        if (world[j].x == cell.x && world[j].y == cell.y)
                        {
                            coveredByTrigger = true;
                            break;
                        }
                    }
                    if (coveredByTrigger) break;
                }

                if (!coveredByTrigger)
                {
                    BackpackExec.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        public void GetBackpackDimensions(out int rows, out int cols)
        {
            rows = backpackActive.GetLength(0);
            cols = backpackActive.GetLength(1);
        }

        public bool IsCellUsable(int x, int y)
        {
            if (x < 0 || y < 0 || x >= backpackActive.GetLength(0) || y >= backpackActive.GetLength(1)) return false;
            return backpackActive[x, y] != 0;
        }
        
        public int GetSpellIdAt(int x, int y)
        {
            if (x < 0 || y < 0 || x >= backpackContentId.GetLength(0) || y >= backpackContentId.GetLength(1))
                return -1;
            return backpackContentId[x, y];
        }

        public Spell GetSpellAtCell(Vector2Int cell)
        {
            int pid = GetSpellIdAt(cell.x, cell.y);
            return (pid >= 0 && _placements.TryGetValue(pid, out var bc)) ? bc.Spell : null;
        }
        
        public List<Vector2Int> GetSpellWorldCells(int placementId)
        {
            if (!_placements.TryGetValue(placementId, out var info)) return new List<Vector2Int>();
            var coords = GetSpellNormalizedCoords(info.Spell, info.Rotation);
            var world = new List<Vector2Int>(coords.Count);
            foreach (var c in coords)
                world.Add(new Vector2Int(info.Location.x + c.x, info.Location.y + c.y));
            return world;
        }
        
        public bool TryPlaceSpellCoveringCellWithRotation(Spell spell, Vector2Int targetCell, int rotation)
        {
            rotation = ((rotation % 360) + 360) % 360;
            var norm = GetSpellNormalizedCoords(spell, rotation);
            foreach (var c in norm)
            {
                var location = new Vector2Int(targetCell.x - c.x, targetCell.y - c.y);
                if (AppendSpellLocation(spell, location, rotation))
                    return true;
            }
            return false;
        }

        public List<Vector2Int> GetSpellWorldCellsByCell(Vector2Int cell)
        {
            int pid = GetSpellIdAt(cell.x, cell.y);
            return GetSpellWorldCells(pid);
        }

        public bool IsPrimaryCellOfSpell(int placementId, Vector2Int cell)
        {
            var world = GetSpellWorldCells(placementId);
            if (world.Count == 0) return false;
            int minX = world.Min(p => p.x);
            int minY = world.Min(p => p.y);
            return cell.x == minX && cell.y == minY;
        }

        public int GetSpellCount() => _placements.Count;

        public int GetCardValue()
        {
            foreach (var kv in _placements)
            {
                if (kv.Value.Spell.Type == SpellType.Number) return kv.Value.Spell.Value;
            }
            return 0;
        }
        

        public bool TryPlaceSpellCoveringCell(Spell spell, Vector2Int targetCell)
        {
            int[] rotations = { 0, 90, 180, 270 };
            foreach (var rot in rotations)
            {
                var norm = GetSpellNormalizedCoords(spell, rot);
                foreach (var c in norm)
                {
                    var location = new Vector2Int(targetCell.x - c.x, targetCell.y - c.y);
                    if (AppendSpellLocation(spell, location, rot))
                        return true;
                }
            }
            return false;
        }

        public bool TryPlaceSpellCoveringExecIndex(Spell spell, int execIndex)
        {
            if (BackpackExec == null || execIndex < 0 || execIndex >= BackpackExec.Count) return false;
            var targetCell = BackpackExec[execIndex];
            int[] rotations = { 0, 90, 180, 270 };

            foreach (var rot in rotations)
            {
                var coords = GetSpellNormalizedCoords(spell, rot);
                foreach (var c in coords)
                {
                    var location = new Vector2Int(targetCell.x - c.x, targetCell.y - c.y);
                    if (AppendSpellLocation(spell, location, rot))
                        return true;
                }
            }
            return false;
        }

        public bool AppendSpellLocation(
            Spell spell,
            Vector2Int location,
            int rotation = 0,
            bool allowOverwrite = false,
            bool replaceExistingNumber = true
        )
        {
            rotation = ((rotation % 360) + 360) % 360;
            if (rotation % 90 != 0) rotation = 0;

            var normCoords = GetSpellNormalizedCoords(spell, rotation);
            if (normCoords == null || normCoords.Count == 0) return false;

            int rows = backpackActive.GetLength(0);
            int cols = backpackActive.GetLength(1);

            var worldCells = new List<Vector2Int>(normCoords.Count);
            foreach (var c in normCoords)
            {
                int x = location.x + c.x;
                int y = location.y + c.y;
                if (x < 0 || x >= rows || y < 0 || y >= cols) return false;
                if (backpackActive[x, y] == 0) return false; // 禁用区
                worldCells.Add(new Vector2Int(x, y));
            }

            // 冲突检查
            int overlappingPlacementId = -1;
            foreach (var cell in worldCells)
            {
                if (backpackActive[cell.x, cell.y] == 2)
                {
                    int pid = backpackContentId[cell.x, cell.y];
                    if (!allowOverwrite) return false;
                    if (overlappingPlacementId == -1) overlappingPlacementId = pid;
                    else if (overlappingPlacementId != pid) return false; // 不能跨多张覆盖
                }
            }
            
            if (spell.Type == SpellType.Number && replaceExistingNumber)
            {
                var toRemove = _placements.Values.FirstOrDefault(p => p.Spell.Type == SpellType.Number);
                if (toRemove != null)
                {
                    RemovePlacementById(toRemove.PlacementId);
                }
            }
            
            if (allowOverwrite && overlappingPlacementId >= 0)
            {
                RemovePlacementById(overlappingPlacementId);
            }
            
            int newPid = _nextPlacementId++;
            _placements[newPid] = new BackpackContent
            {
                PlacementId = newPid,
                Spell = spell,
                Location = location,
                Rotation = rotation
            };

            foreach (var cell in worldCells)
            {
                backpackActive[cell.x, cell.y] = 2;
                backpackContentId[cell.x, cell.y] = newPid;
            }

            CurrentValue = GetCardValue();
            return true;
        }

        public bool RemoveSpellLocation(Vector2Int location)
        {
            if (location.x < 0 || location.x >= backpackContentId.GetLength(0) || location.y < 0 || location.y >= backpackContentId.GetLength(1))
                return false;

            int pid = backpackContentId[location.x, location.y];
            if (pid < 0) return false;

            return RemovePlacementById(pid);
        }

        private bool RemovePlacementById(int placementId)
        {
            if (!_placements.TryGetValue(placementId, out var info)) return false;
            var normCoords = GetSpellNormalizedCoords(info.Spell, info.Rotation);

            foreach (var coord in normCoords)
            {
                int x = info.Location.x + coord.x;
                int y = info.Location.y + coord.y;
                if (x >= 0 && x < backpackActive.GetLength(0) && y >= 0 && y < backpackActive.GetLength(1))
                {
                    backpackActive[x, y] = 1;
                    if (backpackContentId[x, y] == placementId)
                        backpackContentId[x, y] = -1;
                }
            }

            _placements.Remove(placementId);
            CurrentValue = GetCardValue();
            return true;
        }

        public void ExecSpell(BattleSystem.Unit target = null)
        {
            CurrentValue = GetCardValue();
            var executedPids = new HashSet<int>();
            
            foreach (var kv in _placements.Values)
            {
                var spell = kv.Spell;
                if (spell.IsTrigger || spell.Type == SpellType.Number) continue;
                if (executedPids.Contains(kv.PlacementId)) continue;
                executedPids.Add(kv.PlacementId);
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

        public int GetExecSpellCount()
        {
            int count = GetExecSpellList().Count;
            Debug.Log($"[Card-{CardName}] GetExecSpellCount() = {count}");
            return count;
        }

        public List<Spell> GetExecSpellList()
        {
            var execSpellList = new List<Spell>();
            var visited = new HashSet<int>();

            Debug.Log($"[Card-{CardName}] GetExecSpellList() - BackpackExec路径数: {BackpackExec?.Count ?? 0}");

            if (BackpackExec == null || BackpackExec.Count == 0)
            {
                Debug.LogWarning($"[Card-{CardName}] ⚠️ BackpackExec为空或没有路径！");
                return execSpellList;
            }

            foreach (var position in BackpackExec)
            {
                if (position.x >= 0 && position.x < backpackContentId.GetLength(0) && position.y >= 0 && position.y < backpackContentId.GetLength(1))
                {
                    int pid = backpackContentId[position.x, position.y];
                    if (pid >= 0 && !visited.Contains(pid) && _placements.TryGetValue(pid, out var bc))
                    {
                        var spell = bc.Spell;
                        if (spell.IsTrigger)
                        {
                            visited.Add(pid);
                            execSpellList.Add(spell);
                        }
                    }
                }
            }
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
                90  => coords.Select(c => new Vector2Int(-c.y,  c.x)).ToList(),
                180 => coords.Select(c => new Vector2Int(-c.x, -c.y)).ToList(),
                270 => coords.Select(c => new Vector2Int( c.y, -c.x)).ToList(),
                _   => coords,
            };
        }

        public bool IsExecCell(Vector2Int cell, out int execIndex)
        {
            execIndex = -1;
            if (BackpackExec == null) return false;
            for (int i = 0; i < BackpackExec.Count; i++)
            {
                if (BackpackExec[i] == cell)
                {
                    execIndex = i;
                    return true;
                }
            }
            return false;
        }
        
        private List<Vector2Int> NormalizeCoords(List<Vector2Int> coords)
        {
            if (!coords.Any()) return coords;
            int minX = coords.Min(c => c.x);
            int minY = coords.Min(c => c.y);
            return coords.Select(c => new Vector2Int(c.x - minX, c.y - minY)).ToList();
        }
        
        private int useCount = 0;
        private bool loopFlag = false;
        public int  GetUseCount()        => useCount;
        public void IncrementUseCount()  => useCount++;
        public void ResetUseCount()      => useCount = 0;
        public void SetLoopFlag(bool v)  => loopFlag = v;
        public bool GetLoopFlag()        => loopFlag;
    }
}
