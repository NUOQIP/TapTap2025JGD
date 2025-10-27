using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CardCore.BattleSystem
{
    public enum BuffType
    {
        Generic = 0,
        Attack = 1,
        Defense = 2,
        Regen = 3,        // 回合开始时恢复生命
        ShieldRegen = 4,  // 回合开始时获得护盾
        Thorns = 5,       // 受击反伤（需要攻击者上下文）
        Speed = 6
    }

    public enum BuffTrigger
    {
        TurnStart,
        TurnEnd,
        OnHit,
        OnDealDamage
    }

    public class Buff
    {
        public string Name { get; private set; }
        // 兼容旧逻辑的字符串类型（将保留但不推荐直接使用）
        public string BuffType { get; private set; } // Deprecated-compatible
        public CardCore.BattleSystem.BuffType Type { get; private set; }
        public float Value { get; private set; }
        public int Duration { get; private set; } // -1 for permanent

        public Buff(string name, string buffType, float value, int duration = -1)
        {
            Name = name;
            BuffType = buffType;
            Type = ParseType(buffType);
            Value = value;
            Duration = duration;
        }

        public Buff(string name, CardCore.BattleSystem.BuffType type, float value, int duration = -1)
        {
            Name = name;
            Type = type;
            BuffType = type.ToString(); // 兼容旧逻辑
            Value = value;
            Duration = duration;
        }

        private static CardCore.BattleSystem.BuffType ParseType(string s)
        {
            if (string.IsNullOrEmpty(s)) return CardCore.BattleSystem.BuffType.Generic;
            // 常见字符串到枚举的映射
            switch (s.Trim().ToLowerInvariant())
            {
                case "attack":
                case "atk": return CardCore.BattleSystem.BuffType.Attack;
                case "defense":
                case "def": return CardCore.BattleSystem.BuffType.Defense;
                case "regen":
                case "heal": return CardCore.BattleSystem.BuffType.Regen;
                case "shield":
                case "shieldregen": return CardCore.BattleSystem.BuffType.ShieldRegen;
                case "thorns": return CardCore.BattleSystem.BuffType.Thorns;
                case "speed": return CardCore.BattleSystem.BuffType.Speed;
                default: return CardCore.BattleSystem.BuffType.Generic;
            }
        }

        /// <summary>
        /// Updates the buff's state, typically called once per turn.
        /// </summary>
        public void Update()
        {
            if (Duration > 0)
            {
                Duration--;
            }
        }

        /// <summary>
        /// Checks if the buff has expired.
        /// </summary>
        public bool IsExpired()
        {
            return Duration == 0;
        }

        public override string ToString()
        {
            if (Duration == -1)
            {
                return $"{Name}({BuffType}:{Value})[Permanent]";
            }
            return $"{Name}({BuffType}:{Value})[{Duration} turns left]";
        }
    }
}
