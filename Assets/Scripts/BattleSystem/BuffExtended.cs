using CardCore.BattleSystem;
using UnityEngine;
using CardSystem;
using CardCore.CardSystem;

namespace BattleSystem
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
        protected CardCore.BattleSystem.BattleSystem battleSystem;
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
        public void SetContext(CardCore.BattleSystem.BattleSystem battle, Unit owner)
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

    /// <summary>
    /// ID 40020【漏洞】受到伤害增加（默认+25%）
    /// </summary>
    public class VulnerableBuff : BuffExtended
    {
        public VulnerableBuff(float percent = 0.25f, int duration = 2)
            : base(40020, "漏洞", CardCore.BattleSystem.BuffType.Generic, percent, false, duration)
        {
        }

        public override float ModifyIncomingDamage(float damage)
        {
            return damage * (1f + Value);
        }
    }

    /// <summary>
    /// ID 40021【破防】护盾无效（简化实现：回合开始清空护盾，持续期间每回合清空）
    /// </summary>
    public class BreakArmorBuff : BuffExtended
    {
        public BreakArmorBuff(int duration = 1)
            : base(40021, "破防", CardCore.BattleSystem.BuffType.Generic, 0, false, duration)
        {
        }

        public override void OnTurnStart()
        {
            if (owner != null && owner.Shield > 0)
            {
                Debug.Log($"[Buff] {owner.Name} 【破防】：护盾清空({owner.Shield} → 0)");
                owner.AddShield(-owner.Shield);
            }
        }
    }

    /// <summary>
    /// ID 40022【折磨】回合结束时损失2点生命
    /// </summary>
    public class EndTurnLose2Buff : BuffExtended
    {
        public EndTurnLose2Buff(int duration = 3)
            : base(40022, "折磨", CardCore.BattleSystem.BuffType.Generic, 2, false, duration)
        {
        }

        public override void OnTurnEnd()
        {
            if (owner != null)
            {
                int dmg = Mathf.RoundToInt(Value);
                owner.TakeDamage(dmg);
                Debug.Log($"[Buff] {owner.Name} 【折磨】：回合结束失去 {dmg} 生命");
            }
        }
    }

    /// <summary>
    /// ID 40023【极限过载】造成伤害提高（默认+50%）
    /// </summary>
    public class ExtremeOverloadBuff : BuffExtended
    {
        public ExtremeOverloadBuff(float percent = 0.5f, int duration = 1)
            : base(40023, "极限过载", CardCore.BattleSystem.BuffType.Attack, percent, false, duration)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            return damage * (1f + Value);
        }
    }
    // ========== 具体BUFF实现 ==========

    /// <summary>
    /// ID 40001【编译】下回合开始时，额外抽取X张卡牌（最多4张）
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
                        // 根据层数抽牌，最多4张
                        int drawCount = Mathf.Min(Stacks, 4);
                        cardSystem.Draw(drawCount);
                        Debug.Log($"[Buff] {owner.Name} 触发【编译】：额外抽{drawCount}张牌");
                    }
                }
            }
        }
    }

    /// <summary>
    /// ID 40002【扫盘】造成伤害减少25%
    /// </summary>
    public class SweepBuff : BuffExtended
    {
        private const float DamageReduction = 0.25f;

        public SweepBuff() : base(40002, "扫盘", CardCore.BattleSystem.BuffType.Defense, DamageReduction, false, -1)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            float reduced = damage * (1f - DamageReduction);
            Debug.Log($"[Buff] {owner.Name} 【扫盘】减少造成伤害：{damage} -> {reduced}");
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
    /// ID 40005【三角同调】下回合开始时，在手牌加入一张【同调素材】（施法时间=1，附带【同调】词条）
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
                        // 创建同调素材卡牌（ID 99001，施法时间=1，附带同调词条）
                        var syncCard = new Card(99001, "同调素材", 5);

                        // 添加同调词条（ID 10009）
                        var syncSpell = new Spell(10009);
                        syncCard.AppendSpellLocation(syncSpell, new Vector2Int(0, 0));

                        cardSystem.Hand.Add(syncCard);
                        Debug.Log($"[Buff] {owner.Name} 触发【三角同调】：在手牌加入【同调素材】");
                    }
                }
            }
        }
    }

    /// <summary>
    /// ID 40006【清机全家桶】下回合开始时，在抽牌堆中加入2张"广告弹窗"（无效果，回合结束时不进入弃牌堆，直接除外）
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
                        // 创建2张广告弹窗卡牌（ID 99002，无效果，特殊处理）
                        for (int i = 0; i < 2; i++)
                        {
                            var adPopup = new Card(99002, "广告弹窗", 0);
                            adPopup.IsExcludedCard = true; // 标记为特殊卡牌，回合结束时除外
                            cardSystem.Deck.Add(adPopup);
                        }
                        Debug.Log($"[Buff] {owner.Name} 触发【清机全家桶】：在抽牌堆加入2张广告弹窗");
                    }
                }
            }
        }
    }

    /// <summary>
    /// ID 40007【骇入】下回合开始时，第一个行动块的X变为-1
    /// </summary>
    public class HackBuff : BuffExtended
    {
        public HackBuff() : base(40007, "骇入", CardCore.BattleSystem.BuffType.Generic, 0, false, -1)
        {
        }

        public override void OnTurnStart()
        {
            if (battleSystem != null)
            {
                var timeline = battleSystem.CurrentTimeline;
                if (timeline != null)
                {
                    // 获取第一个时间槽的卡牌
                    var firstCard = timeline.GetCardAtTime(0);
                    if (firstCard != null)
                    {
                        firstCard.CurrentValue = -1;
                        Debug.Log($"[Buff] {owner.Name} 触发【骇入】：第一个行动块X变为-1");
                    }
                }
            }
        }
    }

    /// <summary>
    /// ID 40008【乱码】(永久)每张牌的运算时间随机化
    /// </summary>
    public class GarbledBuff : BuffExtended
    {
        public GarbledBuff() : base(40008, "乱码", CardCore.BattleSystem.BuffType.Generic, 0, true, -1)
        {
        }

        // 运算时间随机化已在Timeline.AddCardToTimeline中实现
    }

    /// <summary>
    /// ID 40009【农垒】(永久)回合结束时，护盾值将不会被清零
    /// </summary>
    public class FarmWallBuff : BuffExtended
    {
        public FarmWallBuff() : base(40009, "农垒", CardCore.BattleSystem.BuffType.Generic, 0, true, -1)
        {
        }

        public override void OnTurnEnd()
        {
            // 护盾保留逻辑已在Unit.ApplyBuffs的TurnEnd分支中实现
            Debug.Log($"[Buff] {owner.Name} 【农垒】：护盾保留 (当前护盾: {owner.Shield})");
        }
    }

    /// <summary>
    /// ID 40010【冲浪检察官】(永久)每回合最多使用2张卡牌
    /// </summary>
    public class SurfInspectorBuff : BuffExtended
    {
        private const int MaxCardsPerTurn = 2;
        private int cardsPlayedThisTurn = 0;

        public SurfInspectorBuff() : base(40010, "冲浪检察官", CardCore.BattleSystem.BuffType.Generic, 0, true, -1)
        {
        }

        public override void OnTurnStart()
        {
            cardsPlayedThisTurn = 0;
            Debug.Log($"[Buff] {owner.Name} 【冲浪检察官】：本回合可使用{MaxCardsPerTurn}张卡牌");
        }

        /// <summary>
        /// 检查是否可以使用卡牌
        /// </summary>
        public bool CanPlayCard()
        {
            return cardsPlayedThisTurn < MaxCardsPerTurn;
        }

        /// <summary>
        /// 记录卡牌使用
        /// </summary>
        public void OnCardPlayed()
        {
            cardsPlayedThisTurn++;
            Debug.Log($"[Buff] {owner.Name} 【冲浪检察官】：已使用{cardsPlayedThisTurn}/{MaxCardsPerTurn}张卡牌");
        }
    }

    /// <summary>
    /// ID 40011【冷静球】受到的伤害减半
    /// </summary>
    public class CalmBallBuff : BuffExtended
    {
        public CalmBallBuff() : base(40011, "冷静球", CardCore.BattleSystem.BuffType.Defense, 0.5f, false, -1)
        {
        }

        public override float ModifyIncomingDamage(float damage)
        {
            float reduced = damage * 0.5f;
            Debug.Log($"[Buff] {owner.Name} 【冷静球】减伤：{damage} -> {reduced}");
            return reduced;
        }
    }

    /// <summary>
    /// ID 40012【愤怒球】造成的伤害翻倍，受到的伤害翻倍
    /// </summary>
    public class RageBallBuff : BuffExtended
    {
        public RageBallBuff() : base(40012, "愤怒球", CardCore.BattleSystem.BuffType.Attack, 2f, false, -1)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            float doubled = damage * 2f;
            Debug.Log($"[Buff] {owner.Name} 【愤怒球】增伤：{damage} -> {doubled}");
            return doubled;
        }

        public override float ModifyIncomingDamage(float damage)
        {
            float doubled = damage * 2f;
            Debug.Log($"[Buff] {owner.Name} 【愤怒球】受伤：{damage} -> {doubled}");
            return doubled;
        }
    }

    /// <summary>
    /// ID 40013【雷电球】回合结束时对玩家造成7点伤害
    /// </summary>
    public class ThunderBallBuff : BuffExtended
    {
        private const int DamagePerTurn = 7;

        public ThunderBallBuff() : base(40013, "雷电球", CardCore.BattleSystem.BuffType.Generic, -DamagePerTurn, false, -1)
        {
        }

        public override void OnTurnEnd()
        {
            if (owner != null)
            {
                int actualDamage = owner.TakeDamage(DamagePerTurn);
                Debug.Log($"[Buff] {owner.Name} 触发【雷电球】：受到{actualDamage}点伤害");
            }
        }
    }

    /// <summary>
    /// ID 40014【正常状态】(永久)BOSS处于正常状态，X回合内受到的伤害≥Y，则进入【弱化状态】3回合；反之进入【强化状态】3回合
    /// </summary>
    public class NormalStateBuff : BuffExtended
    {
        private int accumulatedDamage = 0;
        private int checkRounds;
        private int damageThreshold;

        public NormalStateBuff(int checkRounds = 3, int damageThreshold = 20)
            : base(40014, "正常状态", CardCore.BattleSystem.BuffType.Generic, 0, true, -1)
        {
            this.checkRounds = checkRounds;
            this.damageThreshold = damageThreshold;
        }

        public override float ModifyIncomingDamage(float damage)
        {
            accumulatedDamage += Mathf.RoundToInt(damage);
            Debug.Log($"[Buff] {owner.Name} 【正常状态】累计受伤：{accumulatedDamage}");
            return damage;
        }

        public override void OnTurnEnd()
        {
            // 每回合检查是否达到判定条件
            if (checkRounds > 0)
            {
                checkRounds--;
                Debug.Log($"[Buff] {owner.Name} 【正常状态】：剩余 {checkRounds} 回合进行判定");
            }

            // 达到判定回合数时进行状态切换
            if (checkRounds == 0)
            {
                Debug.Log($"[Buff] {owner.Name} 【正常状态】进行状态判定（累计伤害: {accumulatedDamage}, 阈值: {damageThreshold}）");

                if (accumulatedDamage >= damageThreshold)
                {
                    // 切换到弱化状态
                    Debug.Log($"[Buff] {owner.Name} 【正常状态】→【弱化状态】（受伤 {accumulatedDamage} ≥ 阈值 {damageThreshold}）");
                    // 按ID查找并移除【正常状态】
                    var normalBuff = owner.GetBuffById(40014);
                    if (normalBuff != null)
                    {
                        owner.RemoveBuff(normalBuff);
                    }

                    // 添加弱化状态BUFF（ID 40015）
                    var weakenedBuff = global::BattleSystem.BuffFactory.CreateBuff(40015);
                    if (weakenedBuff != null)
                    {
                        owner.AddBuff(weakenedBuff);
                    }
                }
                else
                {
                    // 切换到强化状态
                    Debug.Log($"[Buff] {owner.Name} 【正常状态】→【强化状态】（受伤 {accumulatedDamage} < 阈值 {damageThreshold}）");
                    // 按ID查找并移除【正常状态】
                    var normalBuff2 = owner.GetBuffById(40014);
                    if (normalBuff2 != null)
                    {
                        owner.RemoveBuff(normalBuff2);
                    }

                    // 添加强化状态BUFF（ID 40016）
                    var strengthenedBuff = global::BattleSystem.BuffFactory.CreateBuff(40016);
                    if (strengthenedBuff != null)
                    {
                        owner.AddBuff(strengthenedBuff);
                    }
                }
                
                // 状态切换后重置
                accumulatedDamage = 0;
            }
        }
    }

    /// <summary>
    /// ID 40015【弱化状态】(永久)BOSS处于弱化状态
    /// </summary>
    public class WeakenedStateBuff : BuffExtended
    {
        private const float DamageReduction = 0.5f;

        public WeakenedStateBuff() : base(40015, "弱化状态", CardCore.BattleSystem.BuffType.Generic, -DamageReduction, true, 3)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            float reduced = damage * (1f - DamageReduction);
            Debug.Log($"[Buff] {owner.Name} 【弱化状态】减伤：{damage} -> {reduced}");
            return reduced;
        }
    }

    /// <summary>
    /// ID 40016【强化状态】(永久)BOSS处于强化状态
    /// </summary>
    public class EnhancedStateBuff : BuffExtended
    {
        private const float DamageIncrease = 0.5f;

        public EnhancedStateBuff() : base(40016, "强化状态", CardCore.BattleSystem.BuffType.Attack, DamageIncrease, true, 3)
        {
        }

        public override float ModifyOutgoingDamage(float damage)
        {
            float increased = damage * (1f + DamageIncrease);
            Debug.Log($"[Buff] {owner.Name} 【强化状态】增伤：{damage} -> {increased}");
            return increased;
        }
    }

    /// <summary>
    /// ID 40017【数据备份】每回合恢复2点生命值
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
    /// ID 40018【安全组】获得的护盾值*2
    /// </summary>
    public class SecurityGroupBuff : BuffExtended
    {
        public SecurityGroupBuff() : base(40018, "安全组", CardCore.BattleSystem.BuffType.Generic, 2f, false, -1)
        {
        }

        public override float ModifyShieldGain(float shield)
        {
            float doubled = shield * 2f;
            Debug.Log($"[Buff] {owner.Name} 【安全组】护盾加倍：{shield} -> {doubled}");
            return doubled;
        }
    }

    /// <summary>
    /// ID 40019【防火墙】下回合开始时，获得X点护盾
    /// </summary>
    public class FirewallBuff : BuffExtended
    {
        public FirewallBuff() : base(40019, "防火墙", CardCore.BattleSystem.BuffType.ShieldRegen, 0, false, -1)
        {
        }

        public override void OnTurnStart()
        {
            if (owner != null)
            {
                int shieldGain = Mathf.RoundToInt(Stacks);
                owner.AddShield(shieldGain);
                Debug.Log($"[Buff] {owner.Name} 触发【防火墙】：获得{shieldGain}点护盾");
            }
        }
    }
}

