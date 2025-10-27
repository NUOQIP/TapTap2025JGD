using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CardCore.BattleSystem
{
    public class Unit
    {
        public string Name { get; private set; }
        public int MaxHp { get; private set; }
        public int Hp { get; private set; }
        public int Shield { get; private set; }
        private List<Buff> buffs = new List<Buff>();
        
        // 公共属性用于访问buffs列表
        public IReadOnlyList<Buff> Buffs => buffs;

        public Unit(string name, int maxHp, int? hp = null, int shield = 0)
        {
            Name = name;
            MaxHp = maxHp;
            Hp = hp ?? maxHp;
            Shield = shield;
        }

        public int TakeDamage(int amount)
        {
            if (amount <= 0) return 0;

            // 防御类 Buff 减伤
            int defense = Mathf.RoundToInt(buffs.Where(b => b.Type == BuffType.Defense).Sum(b => b.Value));
            amount = Mathf.Max(0, amount - defense);

            int actualDamage;
            if (Shield > 0)
            {
                if (Shield >= amount)
                {
                    Shield -= amount;
                    return 0;
                }
                amount -= Shield;
                Shield = 0;
            }

            actualDamage = Mathf.Min(amount, Hp);
            Hp -= actualDamage;
            Hp = Mathf.Max(0, Hp);

            return actualDamage;
        }

        public void AddShield(int amount)
        {
            if (amount > 0)
            {
                Shield += amount;
            }
        }

        public void AddBuff(Buff buff)
        {
            buffs.Add(buff);
        }

        public void RemoveBuff(Buff buff)
        {
            buffs.Remove(buff);
        }

        public bool HasBuff(string buffType)
        {
            return buffs.Any(b => b.BuffType == buffType);
        }

        public bool HasBuff(BuffType type)
        {
            return buffs.Any(b => b.Type == type);
        }

        public void UpdateBuffs()
        {
            buffs.ForEach(b => b.Update());
            buffs.RemoveAll(b => b.IsExpired());
        }

        public void ApplyBuffs(BuffTrigger trigger)
        {
            switch (trigger)
            {
                case BuffTrigger.TurnStart:
                    {
                        // 生命回复
                        int regen = Mathf.RoundToInt(buffs.Where(b => b.Type == BuffType.Regen).Sum(b => b.Value));
                        if (regen > 0)
                        {
                            int healed = Heal(regen);
                            if (healed > 0) Debug.Log($"[Buff] {Name} regen +{healed}");
                        }
                        // 护盾回复
                        int sregen = Mathf.RoundToInt(buffs.Where(b => b.Type == BuffType.ShieldRegen).Sum(b => b.Value));
                        if (sregen > 0)
                        {
                            AddShield(sregen);
                            Debug.Log($"[Buff] {Name} shield +{sregen} (Shield: {Shield})");
                        }
                        break;
                    }
                case BuffTrigger.TurnEnd:
                    {
                        // 可在此处实现随回合结束的衰减或结算
                        break;
                    }
                case BuffTrigger.OnHit:
                case BuffTrigger.OnDealDamage:
                default:
                    break;
            }
        }

        public bool IsAlive()
        {
            return Hp > 0;
        }
        
        public int Heal(int amount)
        {
            if (amount <= 0) return 0;
            int oldHp = Hp;
            Hp = Mathf.Min(Hp + amount, MaxHp);
            return Hp - oldHp;
        }

        public List<Buff> GetBuffsByType(string buffType)
        {
            return buffs.Where(b => b.BuffType == buffType).ToList();
        }

        public List<Buff> GetBuffsByType(BuffType type)
        {
            return buffs.Where(b => b.Type == type).ToList();
        }

        public void ClearBuffs()
        {
            buffs.Clear();
        }

        public override string ToString()
        {
            return $"{Name} [HP: {Hp}/{MaxHp}, Shield: {Shield}, Buffs: {buffs.Count}]";
        }
    }
}
