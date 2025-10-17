using UnityEngine;
using System.Collections.Generic;
using CardCore.Data;
using System.Linq;

namespace CardCore.Core
{
    public class Card : MonoBehaviour
    {
        [Header("卡牌配置")] public int styleId;
        public string description;
        public List<Vector2Int> containerShape;
        public List<Vector2Int> executionSequence;
        public int cardCost;

        [Header("运行时数据")] private Dictionary<Vector2Int, Spell> _container = new Dictionary<Vector2Int, Spell>();
        private Dictionary<Vector2Int, Spell> _occupiedPositions = new Dictionary<Vector2Int, Spell>();

        public void Initialize(CardStyleData data)
        {
            this.styleId = data.id;
            this.description = data.description;
            this.containerShape = new List<Vector2Int>(data.containerShape);
            this.executionSequence = new List<Vector2Int>(data.executionSequence);
            this.cardCost = data.cardCost;
        }

        public bool AddSpell(Spell spell, Vector2Int anchorPos)
        {
            List<Vector2Int> occupied = spell.GetOccupiedPositions(anchorPos);

            foreach (var pos in occupied)
            {
                if (!containerShape.Contains(pos))
                {
                    Debug.LogError($"位置 {pos} 不在卡牌的有效范围内");
                    return false;
                }

                if (_occupiedPositions.ContainsKey(pos))
                {
                    Debug.LogError($"位置 {pos} 已被 {_occupiedPositions[pos].spellName} 占据");
                    return false;
                }
            }

            _container[anchorPos] = spell;
            foreach (var pos in occupied)
            {
                _occupiedPositions[pos] = spell;
            }

            spell.transform.SetParent(this.transform);
            spell.OnAddToCard(this, anchorPos);
            Debug.Log($"已将 {spell.spellName} 添加到位置 {anchorPos}");
            return true;
        }

        public Spell RemoveSpell(Vector2Int anchorPos)
        {
            if (!_container.ContainsKey(anchorPos)) return null;

            Spell spell = _container[anchorPos];
            _container.Remove(anchorPos);

            List<Vector2Int> occupied = spell.GetOccupiedPositions(anchorPos);
            foreach (var pos in occupied)
            {
                _occupiedPositions.Remove(pos);
            }

            spell.OnRemoveFromCard();
            Debug.Log($"已从 {anchorPos} 移除 {spell.spellName}");
            return spell;
        }

        public bool MoveSpell(Vector2Int fromPos, Vector2Int toPos)
        {
            if (!_container.ContainsKey(fromPos)) return false;

            Spell spell = _container[fromPos];

            if (spell is ValueSpell valueSpell && valueSpell.locked)
            {
                Debug.LogError($"{spell.spellName} 已锁定，无法移动");
                return false;
            }

            RemoveSpell(fromPos);
            if (!AddSpell(spell, toPos))
            {
                // 如果移动失败，则恢复原位
                AddSpell(spell, fromPos);
                Debug.LogError($"移动 {spell.spellName} 到 {toPos} 失败，已恢复原位");
                return false;
            }

            Debug.Log($"已将 {spell.spellName} 从 {fromPos} 移动到 {toPos}");
            return true;
        }

        public List<Spell> GetExecutionSequenceSpells()
        {
            var spells = new List<Spell>();
            var seenSpells = new HashSet<int>();

            foreach (var pos in executionSequence)
            {
                if (_occupiedPositions.TryGetValue(pos, out Spell spell))
                {
                    int spellId = spell.GetInstanceID();
                    if (!seenSpells.Contains(spellId))
                    {
                        spells.Add(spell);
                        seenSpells.Add(spellId);
                    }
                }
            }

            return spells;
        }

        public List<SpellResult> ExecuteSpells()
        {
            Debug.Log("--- 开始执行卡牌 ---");
            var results = new List<SpellResult>();
            var spellsToExecute = GetExecutionSequenceSpells();

            for (int i = 0; i < spellsToExecute.Count; i++)
            {
                Spell spell = spellsToExecute[i];
                var context = new SpellContext(this, spell.position, i);

                if (spell is BaseSpell baseSpell)
                {
                    int value = CollectValueForSpell(baseSpell);
                    value = ApplyModifiersToSpell(baseSpell, value);
                    context.Value = value;
                    results.Add(baseSpell.Execute(context));
                }
                else
                {
                    results.Add(spell.Execute(context));
                }
            }

            Debug.Log("--- 卡牌执行完毕 ---");
            foreach (var result in results)
            {
                Debug.Log(result.ToString());
            }

            return results;
        }

        private int CollectValueForSpell(BaseSpell spell)
        {
            int totalValue = 0;
            foreach (var s in _container.Values.OfType<ValueSpell>())
            {
                totalValue += s.value;
            }

            Debug.Log($"收集到总数值: {totalValue}");
            return totalValue;
        }

        private int ApplyModifiersToSpell(Spell spell, int value)
        {
            int modifiedValue = value;
            foreach (var modifier in _container.Values.OfType<ModifierSpell>())
            {
                List<Vector2Int> affectedPositions = modifier.GetAffectedPositions();
                if (affectedPositions.Contains(spell.position))
                {
                    int oldValue = modifiedValue;
                    modifiedValue = modifier.ApplyModifier(modifiedValue);
                    Debug.Log($"应用修饰 '{modifier.spellName}' 于 '{spell.spellName}', 数值从 {oldValue} 变为 {modifiedValue}");
                }
            }

            return modifiedValue;
        }

        public int GetTotalManaCost()
        {
            return cardCost + _container.Values.Sum(s => s.manaCost);
        }
    }
}