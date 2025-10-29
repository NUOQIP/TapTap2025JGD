using BattleSystem;
using CardCore;
using CardCore.BattleSystem;
using CardCore.CardSystem;
using UnityEngine;

namespace CardSystem
{
    // ========== 攻击类词条 ==========
    
    /// <summary>
    /// ID 10001【BUG】造成X点伤害
    /// </summary>
    public class BugSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (target == null || attacker == null) return;
            
            int damage = card.CurrentValue;
            int actualDamage = attacker.DealDamage(target, damage);
            Debug.Log($"[BUG] {attacker.Name} 对 {target.Name} 造成 {actualDamage} 点伤害");
        }
    }
    
    /// <summary>
    /// ID 10005【迭代】造成X点伤害，（X≥4）再造成 X/2 点伤害，（X≥8）再造成 X/2 点伤害
    /// </summary>
    public class IterationSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (target == null || attacker == null) return;
            
            int x = card.CurrentValue;
            attacker.DealDamage(target, x);
            
            if (x >= 4)
            {
                attacker.DealDamage(target, x / 2);
            }
            
            if (x >= 8)
            {
                attacker.DealDamage(target, x / 2);
            }
            
            Debug.Log($"[迭代] {attacker.Name} 对 {target.Name} 造成多段伤害");
        }
    }
    
    /// <summary>
    /// ID 10006【回响Echo】造成X点伤害，（X≥6）再造成X点伤害
    /// </summary>
    public class EchoSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (target == null || attacker == null) return;
            
            int x = card.CurrentValue;
            attacker.DealDamage(target, x);
            
            if (x >= 6)
            {
                attacker.DealDamage(target, x);
                Debug.Log($"[回响] {attacker.Name} 对 {target.Name} 触发回响效果");
            }
        }
    }
    
    // ========== 防御类词条 ==========
    
    /// <summary>
    /// ID 10002【DEBUG】获得X点护盾
    /// </summary>
    public class DebugSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (attacker == null) return;
            
            int shield = card.CurrentValue;
            attacker.AddShield(shield);
            Debug.Log($"[DEBUG] {attacker.Name} 获得 {shield} 点护盾");
        }
    }
    
    // ========== 效果类词条 ==========
    
    /// <summary>
    /// ID 10003【编译】赋予【编译】1回合
    /// </summary>
    public class CompileSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (attacker == null) return;
            
            var gameManager = GameManager.Instance;
            if (gameManager != null && gameManager.BattleSystem != null)
            {
                var compileBuff = BuffFactory.CreateBuff(40001);
                if (compileBuff != null)
                {
                    compileBuff.Duration = 1;
                    attacker.AddBuff(compileBuff, gameManager.BattleSystem);
                    Debug.Log($"[编译] {attacker.Name} 获得【编译】BUFF 1回合");
                }
            }
        }
    }
    
    /// <summary>
    /// ID 10025【超频】添加X层【超频】
    /// </summary>
    public class OverclockSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (attacker == null) return;
            
            var gameManager = GameManager.Instance;
            if (gameManager != null && gameManager.BattleSystem != null)
            {
                var overclockBuff = BuffFactory.CreateBuff(40004, card.CurrentValue);
                if (overclockBuff != null)
                {
                    attacker.AddOrStackBuff(overclockBuff, gameManager.BattleSystem);
                    Debug.Log($"[超频] {attacker.Name} 添加 {card.CurrentValue} 层【超频】");
                }
            }
        }
    }
    
    // ========== 调参类词条 ==========
    
    /// <summary>
    /// ID 20001【调参（+1）】X+1
    /// </summary>
    public class ParamAdd1Strategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            card.CurrentValue += 1;
            Debug.Log($"[调参+1] X = {card.CurrentValue}");
        }
    }
    
    /// <summary>
    /// ID 20002【调参（+2）】X+2
    /// </summary>
    public class ParamAdd2Strategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            card.CurrentValue += 2;
            Debug.Log($"[调参+2] X = {card.CurrentValue}");
        }
    }
    
    /// <summary>
    /// ID 20003【调参（+3）】X+3
    /// </summary>
    public class ParamAdd3Strategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            card.CurrentValue += 3;
            Debug.Log($"[调参+3] X = {card.CurrentValue}");
        }
    }
    
    /// <summary>
    /// ID 20004【调参（-1）】X-1
    /// </summary>
    public class ParamSub1Strategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            card.CurrentValue -= 1;
            Debug.Log($"[调参-1] X = {card.CurrentValue}");
        }
    }
    
    /// <summary>
    /// ID 20005【调参（-2）】X-2
    /// </summary>
    public class ParamSub2Strategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            card.CurrentValue -= 2;
            Debug.Log($"[调参-2] X = {card.CurrentValue}");
        }
    }
    
    /// <summary>
    /// ID 20006【调参（-3）】X-3
    /// </summary>
    public class ParamSub3Strategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            card.CurrentValue -= 3;
            Debug.Log($"[调参-3] X = {card.CurrentValue}");
        }
    }
    
    /// <summary>
    /// ID 20007【调参（*2）】X*2
    /// </summary>
    public class ParamMul2Strategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            card.CurrentValue *= 2;
            Debug.Log($"[调参*2] X = {card.CurrentValue}");
        }
    }
    
    /// <summary>
    /// ID 20008【调参（±）】X正负反转
    /// </summary>
    public class ParamInvertStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            card.CurrentValue = -card.CurrentValue;
            Debug.Log($"[调参±] X = {card.CurrentValue}");
        }
    }

    /// <summary>
    /// 扩展法术策略分发器 - 根据Spell ID分发到对应的策略类
    /// 支持ID范围：10001-20008
    /// </summary>
    public class ExtendedSpellStrategy : ISpellStrategy
    {
        private static readonly System.Collections.Generic.Dictionary<int, ISpellStrategy> strategyMap = 
            new System.Collections.Generic.Dictionary<int, ISpellStrategy>
        {
            // 攻击类词条
            { 10001, new BugSpellStrategy() },
            { 10005, new IterationSpellStrategy() },
            { 10006, new EchoSpellStrategy() },
            
            // 防御类词条
            { 10002, new DebugSpellStrategy() },
            
            // 效果类词条
            { 10003, new CompileSpellStrategy() },
            { 10025, new OverclockSpellStrategy() },
            // 敌人AI用：在时间轴生效的通用加Buff（对自身/对目标）
            { 10100, new ApplyBuffSelfStrategy() },
            { 10101, new ApplyBuffTargetStrategy() },
            
            // 调参类词条
            { 20001, new ParamAdd1Strategy() },
            { 20002, new ParamAdd2Strategy() },
            { 20003, new ParamAdd3Strategy() },
            { 20004, new ParamSub1Strategy() },
            { 20005, new ParamSub2Strategy() },
            { 20006, new ParamSub3Strategy() },
            { 20007, new ParamMul2Strategy() },
            { 20008, new ParamInvertStrategy() }
        };

        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (strategyMap.TryGetValue(spell.Id, out var strategy))
            {
                strategy.Execute(spell, target, card, attacker);
            }
            else
            {
                Debug.LogWarning($"[ExtendedSpellStrategy] 未实现的词条ID: {spell.Id} ({spell.Name})");
            }
        }
    }

    /// <summary>
    /// 敌人AI通用：在卡牌执行时给自己添加指定ID的Buff
    /// - 使用约定：Spell.Value 传入 buffId，Spell.Rare 传入 duration（回合数）
    /// - 由 EnemyAIController 生成该法术（ID=10100，IsTrigger=true）
    /// </summary>
    public class ApplyBuffSelfStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (attacker == null) return;
            var gm = GameManager.Instance;
            var battle = gm != null ? gm.BattleSystem : null;

            int buffId = spell.Value;
            int duration = spell.Rare; // 0或负数表示使用Buff默认持续时间
            int stacks = Mathf.Max(1, card != null ? card.CurrentValue : 1);

            var buff = BuffFactory.CreateBuff(buffId, stacks);
            if (buff == null)
            {
                Debug.LogWarning($"[AI-Spell] ApplyBuffSelf: 未找到Buff {buffId}");
                return;
            }

            if (duration > 0)
            {
                buff.Duration = duration;
            }
            if (buff is BuffExtended ext)
            {
                attacker.AddOrStackBuff(ext, battle);
            }
            else
            {
                attacker.AddBuff(buff, battle);
            }
            Debug.Log($"[AI-Spell] {attacker.Name} 获得BUFF {buff.Name}({buffId}) 持续{duration}回合");
        }
    }

    /// <summary>
    /// 敌人AI通用：在卡牌执行时给目标（对手）添加指定ID的Buff
    /// - 使用约定：Spell.Value 传入 buffId，Spell.Rare 传入 duration（回合数）
    /// - 由 EnemyAIController 生成该法术（ID=10101，IsTrigger=true）
    /// </summary>
    public class ApplyBuffTargetStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, Unit target, Card card, Unit attacker = null)
        {
            if (target == null) return;
            var gm = GameManager.Instance;
            var battle = gm != null ? gm.BattleSystem : null;

            int buffId = spell.Value;
            int duration = spell.Rare; // 0或负数表示使用Buff默认持续时间
            int stacks = Mathf.Max(1, card != null ? card.CurrentValue : 1);

            var buff = BuffFactory.CreateBuff(buffId, stacks);
            if (buff == null)
            {
                Debug.LogWarning($"[AI-Spell] ApplyBuffTarget: 未找到Buff {buffId}");
                return;
            }

            if (duration > 0)
            {
                buff.Duration = duration;
            }
            if (buff is BuffExtended ext)
            {
                target.AddOrStackBuff(ext, battle);
            }
            else
            {
                target.AddBuff(buff, battle);
            }
            Debug.Log($"[AI-Spell] {target.Name} 获得BUFF {buff.Name}({buffId}) 持续{duration}回合");
        }
    }
}
