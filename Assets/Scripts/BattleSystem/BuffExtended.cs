using System.Collections.Generic;
using UnityEngine;
using CardCore.CardSystem;

namespace CardCore.BattleSystem
{
    /// <summary>
    /// 扩展Buff类，支持层数、ID和自定义效果
    /// </summary>
    public class BuffExtended : Buff
    {
        public int Id { get; private set; }
        public int Stacks { get; private set; }
        public bool IsPermanent { get; private set; }
        
        // 引用上下文对象
        protected BattleSystem battleSystem;
        protected Unit owner;

        public BuffExtended(int id, string name, CardCore.BattleSystem.BuffType type, float value, bool isPermanent = false, int duration = -1, int stacks = 1)
            : base(name, type, value, duration)
        {
            Id = id;
            IsPermanent = isPermanent;
            Stacks = stacks;
        }

        /// <summary>
        /// 设置上下文引用
        /// </summary>
        public void SetContext(BattleSystem battle, Unit owner)
        {
            this.battleSystem = battle;
            this.owner = owner;
        }

        /// <summary>
        /// 添加层数
        /// </summary>
        public virtual void AddStack(int count = 1)
        {
            Stacks += count;
            OnStackChanged();
        }

        /// <summary>
        /// 移除层数
        /// </summary>
        public virtual void RemoveStack(int count = 1)
        {
            Stacks = Mathf.Max(0, Stacks - count);
            OnStackChanged();
        }

        /// <summary>
        /// 层数变化时的回调（供子类重写）
        /// </summary>
        protected virtual void OnStackChanged()
        {
        }

        /// <summary>
        /// 回合开始触发
        /// </summary>
        public virtual void OnTurnStart()
        {
        }

        /// <summary>
        /// 回合结束触发
        /// </summary>
        public virtual void OnTurnEnd()
        {
        }

        /// <summary>
        /// 造成伤害时触发（在伤害计算前）
        /// </summary>
        public virtual float ModifyOutgoingDamage(float damage)
        {
            return damage;
        }

        /// <summary>
        /// 受到伤害时触发（在伤害计算前）
        /// </summary>
        public virtual float ModifyIncomingDamage(float damage)
        {
            return damage;
        }

        /// <summary>
        /// 获得护盾时触发（在护盾增加前）
        /// </summary>
        public virtual float ModifyShieldGain(float shield)
        {
            return shield;
        }

        public override string ToString()
        {
            string stackInfo = Stacks > 1 ? $" x{Stacks}" : "";
            string durationInfo = IsPermanent ? "[永久]" : (Duration == -1 ? "" : $"[{Duration}回合]");
            return $"{Name}{stackInfo} {durationInfo}";
        }
    }

    // ========== 具体BUFF实现 ==========

    /// <summary>
    /// 40001 【编译】回合开始额外抽1张牌
    /// </summary>
    public class CompileBuff : BuffExtended
    {
        public CompileBuff() : base(40001, "编译", CardCore.BattleSystem.BuffType.Generic, 0, false, -1)
        {
        }

        public override void OnTurnStart()
        {
            if (battleSystem != null)
            {
                Debug.Log($"[Buff] {owner.Name} 触发【编译】效果：额外抽1张牌");
                
                // 获取GameManager
                var gameManager = GameManager.Instance;
                if (gameManager != null)
                {
                    // 判断是玩家还是敌人
                    var cardSystem = (owner == battleSystem.Player) 
                        ? gameManager.PlayerCardSystem 
                        : gameManager.EnemyCardSystem;
                    
                    if (cardSystem != null)
                    {
                        cardSystem.Draw(1);
                        Debug.Log($"[Buff] {owner.Name} 通过【编译】抽了1张牌");
                    }
                }
            }
        }
    }

    /// <summary>
    /// 40002 【扫盘】受到的伤害减少25%
    /// </summary>
    public class SweepBuff : BuffExtended
    {
        private const float DamageReduction = 0.25f;

        public SweepBuff() : base(40002, "扫盘", CardCore.BattleSystem.BuffType.Defense, DamageReduction, false, -1)
        {
        }

        public override float ModifyIncomingDamage(float damage)
        {
            float reduced = damage * (1f - DamageReduction);
            Debug.Log($"[Buff] {owner.Name} 【扫盘】减伤：{damage} -> {reduced}");
            return reduced;
        }
    }

    /// <summary>
    /// 40003 【广告】受到的伤害增加50%
    /// </summary>
    public class AdBuff : BuffExtended
    {
        private const float DamageIncrease = 0.5f;

        public AdBuff() : base(40003, "广告", CardCore.BattleSystem.BuffType.Generic, DamageIncrease, false, -1)
        {
        }

        public override float ModifyIncomingDamage(float damage)
        {
            float increased = damage * (1f + DamageIncrease);
            Debug.Log($"[Buff] {owner.Name} 【广告】增伤：{damage} -> {increased}");
            return increased;
        }
    }

    /// <summary>
    /// 40004 【超频】每10层+1伤害
    /// </summary>
    public class OverclockBuff : BuffExtended
    {
        private const int StacksPerDamage = 10;

        public OverclockBuff(int stacks = 1) : base(40004, "超频", CardCore.BattleSystem.BuffType.Attack, 0, true, -1, stacks)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            int bonusDamage = Stacks / StacksPerDamage;
            if (bonusDamage > 0)
            {
                float newDamage = damage + bonusDamage;
                Debug.Log($"[Buff] {owner.Name} 【超频】({Stacks}层) 增伤：{damage} -> {newDamage}");
                return newDamage;
            }
            return damage;
        }

        protected override void OnStackChanged()
        {
            Debug.Log($"[Buff] {owner.Name} 【超频】层数变化：{Stacks}层 (额外伤害: +{Stacks / StacksPerDamage})");
        }
    }

    /// <summary>
    /// 40005 【三角同调】添加特殊卡牌
    /// </summary>
    public class TriangleSyncBuff : BuffExtended
    {
        public TriangleSyncBuff() : base(40005, "三角同调", CardCore.BattleSystem.BuffType.Generic, 0, false, -1)
        {
        }

        public override void OnTurnStart()
        {
            if (battleSystem != null)
            {
                Debug.Log($"[Buff] {owner.Name} 触发【三角同调】：添加特殊卡牌");
                
                // 获取GameManager
                var gameManager = GameManager.Instance;
                if (gameManager != null)
                {
                    // 判断是玩家还是敌人
                    var cardSystem = (owner == battleSystem.Player) 
                        ? gameManager.PlayerCardSystem 
                        : gameManager.EnemyCardSystem;
                    
                    if (cardSystem != null)
                    {
                        // 创建三角同调专属卡牌
                        var specialCard = new CardCore.CardSystem.Card(99001, "三角同调卡", 5);
                        cardSystem.Hand.Add(specialCard);
                        Debug.Log($"[Buff] {owner.Name} 通过【三角同调】获得了特殊卡牌");
                    }
                }
            }
        }
    }

    /// <summary>
    /// 40006 【清机全家桶】添加垃圾卡牌
    /// </summary>
    public class JunkBundleBuff : BuffExtended
    {
        public JunkBundleBuff() : base(40006, "清机全家桶", CardCore.BattleSystem.BuffType.Generic, 0, false, -1)
        {
        }

        public override void OnTurnStart()
        {
            if (battleSystem != null)
            {
                Debug.Log($"[Buff] {owner.Name} 触发【清机全家桶】：添加垃圾卡牌");
                
                // 获取GameManager
                var gameManager = GameManager.Instance;
                if (gameManager != null)
                {
                    // 判断是玩家还是敌人
                    var cardSystem = (owner == battleSystem.Player) 
                        ? gameManager.PlayerCardSystem 
                        : gameManager.EnemyCardSystem;
                    
                    if (cardSystem != null)
                    {
                        // 创建垃圾卡牌（低价值的卡牌）
                        var junkCard = new CardCore.CardSystem.Card(99002, "垃圾文件", 1);
                        cardSystem.Hand.Add(junkCard);
                        Debug.Log($"[Buff] {owner.Name} 通过【清机全家桶】获得了垃圾卡牌");
                    }
                }
            }
        }
    }

    /// <summary>
    /// 40007 【蓝屏】造成的伤害减少25%
    /// </summary>
    public class BlueScreenBuff : BuffExtended
    {
        private const float DamageReduction = 0.25f;

        public BlueScreenBuff() : base(40007, "蓝屏", CardCore.BattleSystem.BuffType.Generic, DamageReduction, false, -1)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            float reduced = damage * (1f - DamageReduction);
            Debug.Log($"[Buff] {owner.Name} 【蓝屏】减伤：{damage} -> {reduced}");
            return reduced;
        }
    }

    /// <summary>
    /// 40008 【蜂鸣器】造成的伤害增加25%
    /// </summary>
    public class BuzzerBuff : BuffExtended
    {
        private const float DamageIncrease = 0.25f;

        public BuzzerBuff() : base(40008, "蜂鸣器", CardCore.BattleSystem.BuffType.Attack, DamageIncrease, false, -1)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            float increased = damage * (1f + DamageIncrease);
            Debug.Log($"[Buff] {owner.Name} 【蜂鸣器】增伤：{damage} -> {increased}");
            return increased;
        }
    }

    /// <summary>
    /// 40009 【网络延迟】持续3回合，回合开始抽-1张牌
    /// </summary>
    public class NetworkDelayBuff : BuffExtended
    {
        public NetworkDelayBuff() : base(40009, "网络延迟", CardCore.BattleSystem.BuffType.Generic, -1, false, 3)
        {
        }

        public override void OnTurnStart()
        {
            if (battleSystem != null)
            {
                Debug.Log($"[Buff] {owner.Name} 触发【网络延迟】：抽牌-1");
                
                // 获取GameManager
                var gameManager = GameManager.Instance;
                if (gameManager != null)
                {
                    // 判断是玩家还是敌人
                    var cardSystem = (owner == battleSystem.Player) 
                        ? gameManager.PlayerCardSystem 
                        : gameManager.EnemyCardSystem;
                    
                    if (cardSystem != null && cardSystem.Hand.Count > 0)
                    {
                        // 随机弃掉一张手牌
                        int randomIndex = UnityEngine.Random.Range(0, cardSystem.Hand.Count);
                        var discardedCard = cardSystem.Discard(randomIndex);
                        Debug.Log($"[Buff] {owner.Name} 通过【网络延迟】弃掉了 {discardedCard?.CardName ?? "未知卡牌"}");
                    }
                    else
                    {
                        Debug.Log($"[Buff] {owner.Name} 手牌为空，【网络延迟】无法弃牌");
                    }
                }
            }
        }
    }

    /// <summary>
    /// 40010 【散热】持续3回合，回合开始额外抽1张牌
    /// </summary>
    public class CoolingBuff : BuffExtended
    {
        public CoolingBuff() : base(40010, "散热", CardCore.BattleSystem.BuffType.Generic, 1, false, 3)
        {
        }

        public override void OnTurnStart()
        {
            if (battleSystem != null)
            {
                Debug.Log($"[Buff] {owner.Name} 触发【散热】：额外抽1张牌");
                
                // 获取GameManager
                var gameManager = GameManager.Instance;
                if (gameManager != null)
                {
                    // 判断是玩家还是敌人
                    var cardSystem = (owner == battleSystem.Player) 
                        ? gameManager.PlayerCardSystem 
                        : gameManager.EnemyCardSystem;
                    
                    if (cardSystem != null)
                    {
                        cardSystem.Draw(1);
                        Debug.Log($"[Buff] {owner.Name} 通过【散热】抽了1张牌");
                    }
                }
            }
        }
    }

    /// <summary>
    /// 40011 【固件更新】持续3回合，回合开始获得2点护盾
    /// </summary>
    public class FirmwareUpdateBuff : BuffExtended
    {
        private const int ShieldPerTurn = 2;

        public FirmwareUpdateBuff() : base(40011, "固件更新", CardCore.BattleSystem.BuffType.ShieldRegen, ShieldPerTurn, false, 3)
        {
        }

        public override void OnTurnStart()
        {
            if (owner != null)
            {
                owner.AddShield(ShieldPerTurn);
                Debug.Log($"[Buff] {owner.Name} 触发【固件更新】：获得{ShieldPerTurn}点护盾");
            }
        }
    }

    /// <summary>
    /// 40012 【硬件损坏】持续3回合，回合开始失去2点护盾
    /// </summary>
    public class HardwareDamageBuff : BuffExtended
    {
        private const int ShieldLoss = 2;

        public HardwareDamageBuff() : base(40012, "硬件损坏", CardCore.BattleSystem.BuffType.Generic, -ShieldLoss, false, 3)
        {
        }

        public override void OnTurnStart()
        {
            if (owner != null && owner.Shield > 0)
            {
                int lostShield = Mathf.Min(owner.Shield, ShieldLoss);
                owner.RemoveShield(ShieldLoss);
                Debug.Log($"[Buff] {owner.Name} 触发【硬件损坏】：失去{lostShield}点护盾 (剩余护盾: {owner.Shield})");
            }
        }
    }

    /// <summary>
    /// 40013 【加固】获得的护盾增加50%
    /// </summary>
    public class ReinforceBuff : BuffExtended
    {
        private const float ShieldBonus = 0.5f;

        public ReinforceBuff() : base(40013, "加固", CardCore.BattleSystem.BuffType.Generic, ShieldBonus, false, -1)
        {
        }

        public override float ModifyShieldGain(float shield)
        {
            float increased = shield * (1f + ShieldBonus);
            Debug.Log($"[Buff] {owner.Name} 【加固】增强护盾：{shield} -> {increased}");
            return increased;
        }
    }

    /// <summary>
    /// 40014 【待机模式】BOSS专属，造成的伤害减少50%，受到的伤害减少50%
    /// </summary>
    public class StandbyModeBuff : BuffExtended
    {
        private const float Reduction = 0.5f;

        public StandbyModeBuff() : base(40014, "待机模式", CardCore.BattleSystem.BuffType.Generic, Reduction, true, -1)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            return damage * (1f - Reduction);
        }

        public override float ModifyIncomingDamage(float damage)
        {
            return damage * (1f - Reduction);
        }
    }

    /// <summary>
    /// 40015 【工作模式】BOSS专属，无特殊效果（平衡状态）
    /// </summary>
    public class WorkModeBuff : BuffExtended
    {
        public WorkModeBuff() : base(40015, "工作模式", CardCore.BattleSystem.BuffType.Generic, 0, true, -1)
        {
        }
    }

    /// <summary>
    /// 40016 【性能模式】BOSS专属，造成的伤害增加50%，受到的伤害增加50%
    /// </summary>
    public class PerformanceModeBuff : BuffExtended
    {
        private const float Increase = 0.5f;

        public PerformanceModeBuff() : base(40016, "性能模式", CardCore.BattleSystem.BuffType.Generic, Increase, true, -1)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            return damage * (1f + Increase);
        }

        public override float ModifyIncomingDamage(float damage)
        {
            return damage * (1f + Increase);
        }
    }

    /// <summary>
    /// 40017 【数据备份】每回合恢复2点生命值
    /// </summary>
    public class DataBackupBuff : BuffExtended
    {
        private const int HealPerTurn = 2;

        public DataBackupBuff() : base(40017, "数据备份", CardCore.BattleSystem.BuffType.Regen, HealPerTurn, false, -1)
        {
        }

        public override void OnTurnStart()
        {
            if (owner != null)
            {
                int healed = owner.Heal(HealPerTurn);
                Debug.Log($"[Buff] {owner.Name} 触发【数据备份】：恢复{healed}点生命值");
            }
        }
    }

    /// <summary>
    /// 40018 【病毒感染】每回合失去2点生命值
    /// </summary>
    public class VirusInfectionBuff : BuffExtended
    {
        private const int DamagePerTurn = 2;

        public VirusInfectionBuff() : base(40018, "病毒感染", CardCore.BattleSystem.BuffType.Generic, -DamagePerTurn, false, -1)
        {
        }

        public override void OnTurnStart()
        {
            if (owner != null)
            {
                int actualDamage = owner.TakeDamage(DamagePerTurn);
                Debug.Log($"[Buff] {owner.Name} 触发【病毒感染】：失去{actualDamage}点生命值");
            }
        }
    }

    /// <summary>
    /// 40019 【系统重启】持续1回合，无法行动
    /// </summary>
    public class SystemRestartBuff : BuffExtended
    {
        public SystemRestartBuff() : base(40019, "系统重启", CardCore.BattleSystem.BuffType.Generic, 0, false, 1)
        {
        }

        // 无法行动的效果需要在BattleSystem中实现检查
        public bool CannotAct()
        {
            return true;
        }
    }
}

