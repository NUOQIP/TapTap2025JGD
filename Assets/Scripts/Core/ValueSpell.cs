using UnityEngine;
using CardCore.Data;

namespace CardCore.Core
{
    public class ValueSpell : Spell
    {
        public int value;
        public bool locked;

        public override void Initialize(SpellData data)
        {
            base.Initialize(data);
            this.value = data.value;
            this.locked = data.locked;
        }

        public override SpellResult Execute(SpellContext context)
        {
            return new SpellResult(spellName, $"提供数值: {value}", value);
        }

        public override void OnAddToCard(Card card, Vector2Int position)
        {
            base.OnAddToCard(card, position);
            if (locked)
            {
                Debug.Log($"{spellName} 已锁定，无法移动");
            }
        }
    }
}
