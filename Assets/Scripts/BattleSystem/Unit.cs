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

        public void UpdateBuffs()
        {
            buffs.ForEach(b => b.Update());
            buffs.RemoveAll(b => b.IsExpired());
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
