using UnityEngine;
using CardCore.BattleSystem;
using CardSystem;

namespace CardCore.CardSystem
{
    public interface ISpellStrategy
    {
        void Execute(Spell spell, BattleSystem.Unit target, Card card, BattleSystem.Unit attacker = null);
    }

    /// <summary>
    /// 伤害型法术策略
    /// </summary>
    public class DamageSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card, BattleSystem.Unit attacker = null)
        {
            if (target == null) return;
            float damage = card.CurrentValue * (spell.CustomData?.crit ?? 1.0f);
            
            int actualDamage;
            if (attacker != null)
            {
                // 使用DealDamage方法，应用攻击方的伤害加成
                actualDamage = attacker.DealDamage(target, (int)damage);
            }
            else
            {
                // 无攻击者时直接造成伤害
                actualDamage = target.TakeDamage((int)damage);
            }
            
            Debug.Log($"[Damage] Dealt {actualDamage} damage to {target.Name} (HP: {target.Hp}/{target.MaxHp})");
        }
    }

    /// <summary>
    /// 抽牌型法术策略
    /// </summary>
    public class DrawSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card, BattleSystem.Unit attacker = null)
        {
            int drawAmount = spell.Value + (spell.CustomData?.extra_draw ?? 0);
            
            // 通过 GameManager 访问 CardSystem
            var gameManager = GameManager.Instance;
            if (gameManager != null && gameManager.PlayerCardSystem != null)
            {
                var drawnCards = gameManager.PlayerCardSystem.Draw(drawAmount);
                Debug.Log($"[Draw] Drew {drawnCards.Count} cards");
            }
            else
            {
                Debug.LogWarning($"[Draw] Cannot execute: GameManager not found. Should draw {drawAmount} cards.");
            }
        }
    }

    /// <summary>
    /// 弃牌型法术策略
    /// </summary>
    public class DiscardSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card, BattleSystem.Unit attacker = null)
        {
            int discardAmount = spell.Value;
            
            var gameManager = GameManager.Instance;
            if (gameManager != null && gameManager.PlayerCardSystem != null)
            {
                var cardSystem = gameManager.PlayerCardSystem;
                int actualDiscard = Mathf.Min(discardAmount, cardSystem.Hand.Count);
                
                for (int i = 0; i < actualDiscard; i++)
                {
                    if (cardSystem.Hand.Count > 0)
                    {
                        cardSystem.Discard(0); // 弃掉第一张
                    }
                }
                
                Debug.Log($"[Discard] Discarded {actualDiscard} cards");
            }
            else
            {
                Debug.LogWarning($"[Discard] Cannot execute: GameManager not found. Should discard {discardAmount} cards.");
            }
        }
    }

    /// <summary>
    /// Buff/效果型法术策略
    /// </summary>
    public class BuffSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card, BattleSystem.Unit attacker = null)
        {
            if (target == null) return;

            int buffValue = card.CurrentValue;
            int duration = spell.Value > 0 ? spell.Value : 3; // 默认持续3回合

            if (spell.Description.Contains("护盾"))
            {
                target.AddShield(buffValue);
                Debug.Log($"[Buff] Added {buffValue} shield to {target.Name} (Shield: {target.Shield})");
            }
            else
            {
                var buff = new BattleSystem.Buff(spell.Name, BuffType.Generic, buffValue, duration);
                target.AddBuff(buff);
                Debug.Log($"[Buff] Added buff '{spell.Name}' to {target.Name} (Duration: {duration})");
            }
        }
    }

    /// <summary>
    /// 多重型法术策略（执行多个效果）
    /// </summary>
    public class MutiSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card, BattleSystem.Unit attacker = null)
        {
            Debug.Log($"[Multi] Executing multi-effect spell: {spell.Name}");
            
            // 多重法术可以组合其他效果
            // 例如：同时造成伤害和抽牌
            if (target != null)
            {
                int damage = card.CurrentValue / 2;
                if (attacker != null)
                {
                    attacker.DealDamage(target, damage);
                }
                else
                {
                    target.TakeDamage(damage);
                }
                Debug.Log($"[Multi] Dealt {damage} damage");
            }

            var gameManager = GameManager.Instance;
            if (gameManager != null && gameManager.PlayerCardSystem != null)
            {
                gameManager.PlayerCardSystem.Draw(1);
                Debug.Log($"[Multi] Drew 1 card");
            }
        }
    }

    /// <summary>
    /// 被动型法术策略（修改卡牌属性）
    /// </summary>
    public class PassiveSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card, BattleSystem.Unit attacker = null)
        {
            // 调参型词条（20001-20008）
            switch (spell.Id)
            {
                case 20001: // 调参（+1）
                    card.CurrentValue += 1;
                    Debug.Log($"[调参+1] 卡牌数值: {card.CurrentValue}");
                    break;
                
                case 20002: // 调参（+2）
                    card.CurrentValue += 2;
                    Debug.Log($"[调参+2] 卡牌数值: {card.CurrentValue}");
                    break;
                
                case 20003: // 调参（+3）
                    card.CurrentValue += 3;
                    Debug.Log($"[调参+3] 卡牌数值: {card.CurrentValue}");
                    break;
                
                case 20004: // 调参（-1）
                    card.CurrentValue -= 1;
                    Debug.Log($"[调参-1] 卡牌数值: {card.CurrentValue}");
                    break;
                
                case 20005: // 调参（-2）
                    card.CurrentValue -= 2;
                    Debug.Log($"[调参-2] 卡牌数值: {card.CurrentValue}");
                    break;
                
                case 20006: // 调参（-3）
                    card.CurrentValue -= 3;
                    Debug.Log($"[调参-3] 卡牌数值: {card.CurrentValue}");
                    break;
                
                case 20007: // 调参（*2）
                    card.CurrentValue *= 2;
                    Debug.Log($"[调参×2] 卡牌数值: {card.CurrentValue}");
                    break;
                
                case 20008: // 调参（±）正负反转
                    card.CurrentValue = -card.CurrentValue;
                    Debug.Log($"[调参±] 卡牌数值反转: {card.CurrentValue}");
                    break;
                
                default:
                    // 通用被动修改
                    int modifier = spell.Value;
                    card.CurrentValue += modifier;
                    Debug.Log($"[Passive] Modified card value by {modifier}. New value: {card.CurrentValue}");
                    break;
            }
        }
    }

    /// <summary>
    /// 特殊型法术策略（自定义效果）
    /// </summary>
    public class SpecialSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card, BattleSystem.Unit attacker = null)
        {
            Debug.Log($"[Special] Executing special spell: {spell.Name}");
            
            // 特殊效果可以根据法术名称或描述来实现不同逻辑
            if (spell.Description.Contains("治疗"))
            {
                if (target != null)
                {
                    int healAmount = card.CurrentValue;
                    int actualHeal = target.Heal(healAmount);
                    Debug.Log($"[Special] Healed {actualHeal} HP to {target.Name}");
                }
            }
            else if (spell.Description.Contains("双倍"))
            {
                card.CurrentValue *= 2;
                Debug.Log($"[Special] Doubled card value to {card.CurrentValue}");
            }
            else
            {
                Debug.Log($"[Special] No specific effect implemented for: {spell.Description}");
            }
        }
    }
}
