using System;
using System.Collections.Generic;
using System.Linq;
using BattleSystem;
using UnityEngine;

namespace CardCore.BattleSystem
{
    public class Unit
    {
        public string Name { get; private set; }
        public int MaxHp { get; private set; }
        private int _hp;
        public int Hp 
        {
            get => _hp;
            private set
            {
                if (_hp != value)
                {
                    _hp = value;
                    OnPropertyChanged(this);
                }
            }
        }
        private int _shield;
        public int Shield {
            get => _shield;
            private set
            {
                if (_shield != value)
                {
                    _shield = value;
                    OnPropertyChanged(this);
                }
            }
        }
        
        public int Id { get; private set; }
        
        private List<Buff> buffs = new List<Buff>();
        
        public IReadOnlyList<Buff> Buffs => buffs;

        public Action<Unit> OnPropertyChanged = delegate { };
        
        public Unit(int id, string name, int maxHp, int? hp = null, int shield = 0)
        {
            Id = id;
            Name = name;
            MaxHp = maxHp;
            Hp = hp ?? maxHp;
            Shield = shield;
        }

        public int TakeDamage(int amount)
        {
            if (amount <= 0) return 0;

            float damage = amount;

            // 应用所有BuffExtended的受伤修改
            foreach (var buff in buffs.OfType<BuffExtended>())
            {
                damage = buff.ModifyIncomingDamage(damage);
            }

            // 防御类 Buff 减伤（兼容旧系统）
            int defense = Mathf.RoundToInt(buffs.Where(b => b.Type == BuffType.Defense).Sum(b => b.Value));
            damage = Mathf.Max(0, damage - defense);

            int finalDamage = Mathf.RoundToInt(damage);

            int actualDamage;
            if (Shield > 0)
            {
                if (Shield >= finalDamage)
                {
                    Shield -= finalDamage;
                    return 0;
                }
                finalDamage -= Shield;
                Shield = 0;
            }

            actualDamage = Mathf.Min(finalDamage, Hp);
            Hp -= actualDamage;
            Hp = Mathf.Max(0, Hp);

            return actualDamage;
        }

        /// <summary>
        /// 对目标造成伤害（考虑攻击方的BUFF加成）
        /// </summary>
        public int DealDamage(Unit target, int baseDamage)
        {
            if (target == null || baseDamage <= 0) return 0;

            float damage = baseDamage;

            // 应用攻击方的伤害加成BUFF
            foreach (var buff in buffs.OfType<BuffExtended>())
            {
                damage = buff.ModifyOutgoingDamage(damage);
            }

            // 目标承受伤害（会自动应用目标的受伤BUFF）
            return target.TakeDamage(Mathf.RoundToInt(damage));
        }

        public void AddShield(int amount)
        {
            if (amount <= 0) return;

            float shield = amount;

            // 应用所有BuffExtended的护盾增强
            foreach (var buff in buffs.OfType<BuffExtended>())
            {
                shield = buff.ModifyShieldGain(shield);
            }

            Shield += Mathf.RoundToInt(shield);
        }

        public void RemoveShield(int amount)
        {
            if (amount > 0)
            {
                Shield = Mathf.Max(0, Shield - amount);
            }
        }

        public void AddBuff(Buff buff, BattleSystem battleSystem = null)
        {
            // 如果是BuffExtended，设置上下文
            if (buff is BuffExtended extBuff)
            {
                extBuff.SetContext(battleSystem, this);
            }
            
            buffs.Add(buff);
            OnPropertyChanged.Invoke(this);
        }

        public void RemoveBuff(Buff buff)
        {
            buffs.Remove(buff);
            OnPropertyChanged.Invoke(this);
        }

        public bool HasBuff(string buffType)
        {
            return buffs.Any(b => b.BuffType == buffType);
        }

        public bool HasBuff(BuffType type)
        {
            return buffs.Any(b => b.Type == type);
        }

        /// <summary>
        /// 检查是否有指定ID的BUFF
        /// </summary>
        public bool HasBuffById(int buffId)
        {
            return buffs.OfType<BuffExtended>().Any(b => b.Id == buffId);
        }

        /// <summary>
        /// 获取指定ID的BUFF
        /// </summary>
        public BuffExtended GetBuffById(int buffId)
        {
            return buffs.OfType<BuffExtended>().FirstOrDefault(b => b.Id == buffId);
        }

        /// <summary>
        /// 添加或叠加BUFF
        /// </summary>
        public void AddOrStackBuff(BuffExtended buff, BattleSystem battleSystem = null)
        {
            var existing = GetBuffById(buff.Id);
            if (existing != null)
            {
                // 已存在，叠加层数
                existing.AddStack(buff.Stacks);
                Debug.Log($"[Buff] {Name} 叠加BUFF '{buff.Name}' 至 {existing.Stacks} 层");
            }
            else
            {
                // 新增BUFF
                AddBuff(buff, battleSystem);
                Debug.Log($"[Buff] {Name} 获得BUFF '{buff.Name}' ({buff.Stacks}层)");
            }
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
                        // 触发所有BuffExtended的OnTurnStart
                        foreach (var buff in buffs.OfType<BuffExtended>())
                        {
                            buff.OnTurnStart();
                        }

                        // 生命回复（兼容旧系统）
                        int regen = Mathf.RoundToInt(buffs.Where(b => b.Type == BuffType.Regen).Sum(b => b.Value));
                        if (regen > 0)
                        {
                            int healed = Heal(regen);
                            if (healed > 0) Debug.Log($"[Buff] {Name} regen +{healed}");
                        }
                        // 护盾回复（兼容旧系统）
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
                        // 触发所有BuffExtended的OnTurnEnd
                        foreach (var buff in buffs.OfType<BuffExtended>())
                        {
                            buff.OnTurnEnd();
                        }
                        
                        // 回合结束时清零护盾（除非有【农垒】BUFF）
                        if (!HasBuffById(40009)) // 40009 是【农垒】的ID
                        {
                            if (Shield > 0)
                            {
                                Debug.Log($"[Unit] {Name} 回合结束：护盾清零 ({Shield} → 0)");
                                Shield = 0;
                            }
                        }
                        else
                        {
                            Debug.Log($"[Unit] {Name} 有【农垒】BUFF：护盾保留 (Shield: {Shield})");
                        }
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
