using UnityEngine;
using CardCore.Data;

namespace CardCore.Core
{
    public class BaseSpell : Spell
    {
        public SpellAction action;

        public override void Initialize(SpellData data)
        {
            base.Initialize(data);
            this.action = data.action;
        }

        public override SpellResult Execute(SpellContext context)
        {
            int value = context.Value;
            switch (action)
            {
                case SpellAction.Damage:
                    return DealDamage(value, context);
                case SpellAction.Draw:
                    return DrawCards(value, context);
                case SpellAction.Discard:
                    return DiscardCards(value, context);
                default:
                    return new SpellResult(spellName, $"未知的动作: {action}");
            }
        }

        private SpellResult DealDamage(int value, SpellContext context)
        {
            // 在这里实现造成伤害的逻辑
            Debug.Log($"对目标造成 {value} 点伤害。");
            return new SpellResult(spellName, $"造成 {value} 点伤害");
        }

        private SpellResult DrawCards(int value, SpellContext context)
        {
            // 在这里实现抽卡的逻辑
            Debug.Log($"抽取 {value} 张卡牌。");
            return new SpellResult(spellName, $"抽取 {value} 张卡牌");
        }

        private SpellResult DiscardCards(int value, SpellContext context)
        {
            // 在这里实现弃卡的逻辑
            Debug.Log($"丢弃 {value} 张卡牌。");
            return new SpellResult(spellName, $"丢弃 {value} 张卡牌");
        }
    }
}
