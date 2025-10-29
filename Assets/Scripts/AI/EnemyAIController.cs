using System.Collections.Generic;
using BattleSystem;
using CardCore.AI;
using CardCore.BattleSystem;
using UnityEngine;
using CardSystem; // 引入卡牌词条系统（Spell/SpellType/SpellShape）

namespace CardCore.AI
{
    /// <summary>
    /// 敌人 AI 执行器
    /// - 读取 EnemyDefinition 的 phases 按回合执行
    /// - 将动作映射为“事件卡牌”放入敌人时间轴（结合核心BattleSystem与Timeline API）
    /// - 支持时间槽占用安全策略：优先顺延，其次回退，最后放弃
    /// </summary>
    public class EnemyAIController : MonoBehaviour
    {
        [Header("Data")]
        public EnemyDefinition definition;

        private int currentPhaseIndex;
        private bool[] phaseOnceExecuted; // 标记 once 的 phase 是否已执行

        private CardCore.BattleSystem.BattleSystem battle;
        private Unit player => battle?.Player;
        private Unit enemy => battle?.Enemy;

        // Boss 50010：返回正常态时阈值递增
        private int bossNormalThreshold = 20; // 初始阈值，回到正常时 +10

    // 状态机索引与once标记
    private int normalIdx = 0, weakIdx = 0, enhIdx = 0;
    private bool[] normalOnceExecuted = new bool[0];
    private bool[] weakOnceExecuted = new bool[0];
    private bool[] enhOnceExecuted = new bool[0];

        public void Init(CardCore.BattleSystem.BattleSystem battleSystem)
        {
            battle = battleSystem;
            currentPhaseIndex = 0;
            phaseOnceExecuted = new bool[definition?.phases?.Count ?? 0];

            // 初始化状态机一次性标记
            normalIdx = weakIdx = enhIdx = 0;
            normalOnceExecuted = new bool[definition?.normalPhases?.Count ?? 0];
            weakOnceExecuted = new bool[definition?.weakenedPhases?.Count ?? 0];
            enhOnceExecuted = new bool[definition?.enhancedPhases?.Count ?? 0];

            // 应用常驻 Buff
            if (definition != null && enemy != null)
            {
                foreach (var id in definition.persistentBuffIds)
                {
                    var buff = global::BattleSystem.BuffFactory.CreateBuff(id);
                    if (buff != null)
                    {
                        enemy.AddOrStackBuff(buff as BuffExtended, battle);
                    }
                }
            }
        }

        /// <summary>
        /// 在敌人回合开始时调用
        /// </summary>
        public void OnEnemyTurnStart()
        {
            // 仅检查必要对象；具体可用phase列表由后续选择逻辑决定
            if (battle == null || definition == null) return;

            // 根据BOSS状态或通用逻辑选择phase列表
            var phases = SelectActivePhaseList(out int index, out bool[] onceArr);
            if (phases == null || phases.Count == 0) return;

            // 跳过 once 已执行的 phase
            int safety = phases.Count;
            while (safety-- > 0)
            {
                var p = phases[index];
                if (!(p.once && onceArr[index])) break;
                index = (index + 1) % phases.Count;
            }

            var current = phases[index];
            SchedulePhaseToTimeline(current);

            // 50011 完美机器人：每回合开始随机获得三球之一，回合结束移除（设置持续1回合）
            if (definition.id == 50011 && enemy != null)
            {
                int[] balls = { 40011, 40012, 40013 };
                int rnd = Random.Range(0, balls.Length);
                var ballBuff = global::BattleSystem.BuffFactory.CreateBuff(balls[rnd]);
                if (ballBuff != null)
                {
                    ballBuff.Duration = 1; // 1回合
                    if (ballBuff is BuffExtended ext)
                        enemy.AddOrStackBuff(ext, battle);
                    else
                        enemy.AddBuff(ballBuff, battle);
                    Debug.Log($"[EnemyAI] 完美机器人获得：{ballBuff.Name}(1回合)");
                }
            }

            // 50010 刚大木：若处于无状态，则重新进入正常状态并提升阈值
            if (definition.id == 50010 && enemy != null)
            {
                bool hasAny = enemy.HasBuffById(40014) || enemy.HasBuffById(40015) || enemy.HasBuffById(40016);
                if (!hasAny)
                {
                    // 回到正常态并提升阈值
                    var normal = new NormalStateBuff(3, bossNormalThreshold);
                    enemy.AddBuff(normal, battle);
                    Debug.Log($"[EnemyAI] 刚大木回到【正常状态】 阈值={bossNormalThreshold}");
                    bossNormalThreshold += 10;
                }
            }

            // 标记 once
            if (current.once)
            {
                onceArr[index] = true;
            }

            // 递增索引（各自列表内循环）
            AdvanceActivePhaseIndex(phases, ref index);
            ApplyActivePhaseIndex(index, onceArr);
        }

        private System.Collections.Generic.List<EnemyPhase> SelectActivePhaseList(out int index, out bool[] onceArr)
        {
            index = 0; onceArr = phaseOnceExecuted;

            bool boss = definition != null && definition.id == 50010;
            if (boss && (definition.normalPhases.Count > 0 || definition.weakenedPhases.Count > 0 || definition.enhancedPhases.Count > 0))
            {
                // 判断当前状态
                if (enemy != null && enemy.HasBuffById(40015)) // 弱化
                {
                    index = weakIdx; onceArr = weakOnceExecuted;
                    return definition.weakenedPhases;
                }
                if (enemy != null && enemy.HasBuffById(40016)) // 强化
                {
                    index = enhIdx; onceArr = enhOnceExecuted;
                    return definition.enhancedPhases;
                }
                // 默认正常
                index = normalIdx; onceArr = normalOnceExecuted;
                return definition.normalPhases.Count > 0 ? definition.normalPhases : definition.phases;
            }

            // 默认路径（非Boss或无状态脚本）
            index = currentPhaseIndex; onceArr = phaseOnceExecuted;
            return definition.phases;
        }

        private void AdvanceActivePhaseIndex(System.Collections.Generic.List<EnemyPhase> phases, ref int index)
        {
            if (phases == null || phases.Count == 0) return;
            index = (index + 1) % phases.Count;
        }

        private void ApplyActivePhaseIndex(int index, bool[] onceArr)
        {
            bool boss = definition != null && definition.id == 50010;
            if (boss && (definition.normalPhases.Count > 0 || definition.weakenedPhases.Count > 0 || definition.enhancedPhases.Count > 0))
            {
                if (enemy != null && enemy.HasBuffById(40015)) { weakIdx = index; weakOnceExecuted = onceArr; return; }
                if (enemy != null && enemy.HasBuffById(40016)) { enhIdx = index; enhOnceExecuted = onceArr; return; }
                normalIdx = index; normalOnceExecuted = onceArr; return;
            }
            currentPhaseIndex = index; phaseOnceExecuted = onceArr;
        }

        private void SchedulePhaseToTimeline(EnemyPhase phase)
        {
            if (phase == null || phase.actions == null) return;
            int nextFallbackSlot = 0; // 没指定timeSlots时，顺序填入

            foreach (var act in phase.actions)
            {
                // 计算目标时间槽列表
                var slots = (act.timeSlots != null && act.timeSlots.Count > 0)
                    ? act.timeSlots
                    : new List<int> { nextFallbackSlot++ };

                foreach (var slot in slots)
                {
                    var card = BuildActionCard(act);
                    if (card == null) continue;
                    card.Owner = enemy; // 执行时作为攻击者/施法者

                    TryPlaceWithSafety(card, slot);

                    if (act.once) break; // 该动作只放一张
                }
            }
        }

        private CardCore.CardSystem.Card BuildActionCard(EnemyAction act)
        {
            var name = $"AI {act.type}";
            int x = Mathf.Max(1, act.value);
            var card = new CardCore.CardSystem.Card(97000 + Random.Range(0, 1000), name, x);

            switch (act.type)
            {
                case EnemyActionType.Damage:
                {
                    // 伤害：使用扩展/基础伤害策略，触发类法术，占1格
                    var dmg = new global::CardSystem.Spell(10001, "AI-Damage", global::CardSystem.SpellType.Damage, global::CardSystem.SpellShape.SmallRect, 0, 0, "AI Damage", true);
                    card.AppendSpellLocation(dmg, new Vector2Int(1, 1));
                    break;
                }
                case EnemyActionType.Shield:
                {
                    // 护盾：用Buff策略，描述包含“护盾”
                    var sh = new global::CardSystem.Spell(-1, "AI-Shield", global::CardSystem.SpellType.Buff, global::CardSystem.SpellShape.SmallRect, 0, 0, "获得护盾", true);
                    card.AppendSpellLocation(sh, new Vector2Int(1, 1));
                    break;
                }
                case EnemyActionType.ApplyBuffToSelf:
                {
                    // 使用扩展策略ID=10100，自身加Buff，Value=buffId，Rare=duration
                    var s = new global::CardSystem.Spell(10100, "AI-BuffSelf", global::CardSystem.SpellType.Special, global::CardSystem.SpellShape.SmallRect, act.buffId, act.duration, "BuffSelf", true);
                    card.AppendSpellLocation(s, new Vector2Int(1, 1));
                    break;
                }
                case EnemyActionType.ApplyBuffToPlayer:
                {
                    // 使用扩展策略ID=10101，目标加Buff，Value=buffId，Rare=duration
                    var s = new global::CardSystem.Spell(10101, "AI-BuffTarget", global::CardSystem.SpellType.Special, global::CardSystem.SpellShape.SmallRect, act.buffId, act.duration, "BuffTarget", true);
                    card.AppendSpellLocation(s, new Vector2Int(1, 1));
                    break;
                }
                case EnemyActionType.Custom:
                default:
                {
                    // 默认按一次伤害处理
                    var dmg = new global::CardSystem.Spell(10001, "AI-Damage", global::CardSystem.SpellType.Damage, global::CardSystem.SpellShape.SmallRect, 0, 0, "AI Damage", true);
                    card.AppendSpellLocation(dmg, new Vector2Int(1, 1));
                    break;
                }
            }

            return card;
        }

        private void TryPlaceWithSafety(CardCore.CardSystem.Card card, int desiredSlot)
        {
            if (battle == null) return;
            int dur = Mathf.Max(1, card.GetExecSpellCount());
            int L = battle.TimelineLength;

            // 首选：原位
            if (battle.EnemyAction(card, Mathf.Clamp(desiredSlot, 0, Mathf.Max(0, L - dur))))
            {
                return;
            }

            // 策略1：顺延
            for (int t = desiredSlot + 1; t <= L - dur; t++)
            {
                if (battle.EnemyAction(card, t)) return;
            }
            // 策略2：回退
            for (int t = desiredSlot - 1; t >= 0; t--)
            {
                if (battle.EnemyAction(card, t)) return;
            }

            // 放弃
            Debug.LogWarning($"[EnemyAI] 时间槽拥挤，放弃动作卡：{card.CardName}");
        }
    }
}
