namespace CardCore.CardSystem
{
    public interface ISpellStrategy
    {
        void Execute(Spell spell, BattleSystem.Unit target, Card card);
    }

    public class DamageSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card)
        {
            if (target == null) return;
            float damage = card.CurrentValue * (spell.CustomData?.crit ?? 1.0f);
            target.TakeDamage((int)damage);
            UnityEngine.Debug.Log($"Dealt {(int)damage} damage to {target.Name}");
        }
    }

    public class DrawSpellStrategy : ISpellStrategy
    {
        public void Execute(Spell spell, BattleSystem.Unit target, Card card)
        {
            // This requires a reference to the CardSystem, which is not directly available here.
            // This logic needs to be handled at a higher level, e.g., in the BattleSystem or a controller.
            int drawAmount = spell.Value + (spell.CustomData?.extra_draw ?? 0);
            UnityEngine.Debug.Log($"Should draw {drawAmount} cards.");
            // Example: FindObjectOfType<GameController>().PlayerCardSystem.Draw(drawAmount);
        }
    }
    
    // Other strategies like Discard, Buff, etc. would be implemented here.
}
