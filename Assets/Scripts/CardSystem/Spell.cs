using System.Collections.Generic;
using System.Linq;
using CardCore.CardSystem;
using UnityEngine;

namespace CardSystem
{
    public enum SpellType { Number = -1, Damage = 0, Draw = 1, Discard = 2, Buff = 3, Muti = 4, Passive = 5, Special = 6 }
    public enum SpellShape { SmallRect = 0, MediumRect = 1, LargeRect = 2, Line2 = 3, Line3 = 4, Line4 = 5, Corner3 = 6, LShape = 7, LShapeMirror = 8, ZShape = 9, ZShapeMirror = 10, TShape = 11 }

    [System.Serializable]
    public class SpellJsonData
    {
        public int spell_id;
        public string spell_name;
        public string spell_type;
        public string spell_shape;
        public int spell_value;
        public int spell_rare;
        public string spell_desc;
        public bool spell_trigger;
        public CustomSpellData spell_custom;
    }

    [System.Serializable]
    public class CustomSpellData
    {
        public float crit = 1;
        public int extra_draw = 0;
    }

    [System.Serializable]
    public class SpellDataWrapper
    {
        public List<SpellJsonData> spells;
    }

    public class Spell
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public SpellType Type { get; private set; }
        public SpellShape Shape { get; private set; }
        public int Value { get; private set; }
        public int Rare { get; private set; }
        public string Description { get; private set; }
        public bool IsTrigger { get; private set; }
        public CustomSpellData CustomData { get; private set; }

        private static SpellJsonData[] allSpells;
        private static readonly Dictionary<SpellType, ISpellStrategy> strategyMap = new Dictionary<SpellType, ISpellStrategy>
        {
            { SpellType.Damage, new DamageSpellStrategy() },
            { SpellType.Draw, new DrawSpellStrategy() },
            { SpellType.Discard, new DiscardSpellStrategy() },
            { SpellType.Buff, new BuffSpellStrategy() },
            { SpellType.Muti, new MutiSpellStrategy() },
            { SpellType.Passive, new PassiveSpellStrategy() },
            { SpellType.Special, new SpecialSpellStrategy() }
        };

        // 扩展策略实例（用于新词条系统）
        private static readonly ExtendedSpellStrategy extendedStrategy = new ExtendedSpellStrategy();

        public Spell(int id, string name = "Default", SpellType type = SpellType.Damage, SpellShape shape = SpellShape.SmallRect, int value = 0, int rare = 0, string desc = "", bool trigger = false, CustomSpellData custom = null)
        {
            Id = id;
            Name = name;
            Type = type;
            Shape = shape;
            Value = value;
            Rare = rare;
            Description = desc;
            IsTrigger = trigger;
            CustomData = custom ?? new CustomSpellData();

            if (id >= 0)
            {
                LoadSpellFromData(id);
            }
        }

        private void LoadSpellFromData(int spellId)
        {
            if (allSpells == null)
            {
                var jsonAsset = Resources.Load<TextAsset>("Data/spells");
                if (jsonAsset == null)
                {
                    Debug.LogError("Failed to load Data/spells from Resources");
                    return;
                }

                // JSON 是一个数组，需要包装成对象
                string wrappedJson = "{\"spells\":" + jsonAsset.text + "}";
                var wrapper = JsonUtility.FromJson<SpellDataWrapper>(wrappedJson);
                allSpells = wrapper.spells.ToArray();
            }

            var data = allSpells.FirstOrDefault(s => s.spell_id == spellId);
            if (data != null)
            {
                Id = data.spell_id;
                Name = data.spell_name;
                System.Enum.TryParse(data.spell_type, true, out SpellType parsedType);
                Type = parsedType;
                System.Enum.TryParse(data.spell_shape, true, out SpellShape parsedShape);
                Shape = parsedShape;
                Value = data.spell_value;
                Rare = data.spell_rare;
                Description = data.spell_desc;
                IsTrigger = data.spell_trigger;
                CustomData = data.spell_custom ?? new CustomSpellData();
            }
        }

        public List<Vector2Int> GetShapeCoords()
        {
            return Shape switch
            {
                SpellShape.SmallRect => new List<Vector2Int> { new(0, 0) },
                SpellShape.MediumRect => new List<Vector2Int> { new(0, 0), new(0, 1), new(1, 0), new(1, 1) },
                SpellShape.LargeRect => new List<Vector2Int> { new(0, 0), new(0, 1), new(0, 2), new(1, 0), new(1, 1), new(1, 2), new(2, 0), new(2, 1), new(2, 2) },
                SpellShape.Line2 => new List<Vector2Int> { new(0, 0), new(0, 1) },
                SpellShape.Line3 => new List<Vector2Int> { new(0, 0), new(0, 1), new(0, 2) },
                SpellShape.Line4 => new List<Vector2Int> { new(0, 0), new(0, 1), new(0, 2), new(0, 3) },
                SpellShape.Corner3 => new List<Vector2Int> { new(0, 0), new(0, 1), new(1, 0) },
                SpellShape.LShape => new List<Vector2Int> { new(0, 0), new(1, 0), new(2, 0), new(2, 1) },
                SpellShape.LShapeMirror => new List<Vector2Int> { new(0, 1), new(1, 1), new(2, 0), new(2, 1) },
                SpellShape.ZShape => new List<Vector2Int> { new(0, 0), new(0, 1), new(1, 1), new(1, 2) },
                SpellShape.ZShapeMirror => new List<Vector2Int> { new(0, 1), new(0, 2), new(1, 0), new(1, 1) },
                SpellShape.TShape => new List<Vector2Int> { new(0, 0), new(0, 1), new(0, 2), new(1, 1) },
                _ => new List<Vector2Int> { new(0, 0) },
            };
        }

        public void Execute(CardCore.BattleSystem.Unit target, Card card, CardCore.BattleSystem.Unit attacker = null)
        {
            // 优先使用扩展策略处理特定ID的词条（10000-19999范围）
            if (Id >= 10000 && Id < 20000)
            {
                extendedStrategy.Execute(this, target, card, attacker);
                return;
            }
            
            // 使用传统策略映射
            if (strategyMap.TryGetValue(Type, out var strategy))
            {
                strategy.Execute(this, target, card, attacker);
            }
            else
            {
                Debug.LogWarning($"No strategy implemented for spell type: {Type}");
            }
        }
    }
}
