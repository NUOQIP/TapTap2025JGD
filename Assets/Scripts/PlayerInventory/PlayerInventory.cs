using System;
using System.Collections.Generic;
using CardCore.CardSystem;
using CardSystem;

namespace CardCore.Inventory
{
    public class PlayerInventory
    {
        // 背包变化事件
        public event Action OnInventoryChanged;

        public List<Card> Cards { get; private set; }      // 拥有的卡牌
        public List<Spell> Spells { get; private set; }    // 拥有的词条
        
        public PlayerInventory()
        {
            Cards = new List<Card>();
            Spells = new List<Spell>();
        }

        // 卡牌
        public void AddCard(Card card)
        {
            Cards.Add(card);
            OnInventoryChanged?.Invoke();
        }

        public void RemoveCard(Card card)
        {
            Cards.Remove(card);
            OnInventoryChanged?.Invoke();
        }

        public bool HasCard(Card card)
        {
            return Cards.Contains(card);
        }

        public Card GetCard(int index)
        {
            if (index >= 0 && index < Cards.Count)
                return Cards[index];
            return null;
        }

        // 词条
        public void AddSpell(Spell spell)
        {
            Spells.Add(spell);
            OnInventoryChanged?.Invoke();
        }

        public void RemoveSpell(Spell spell)
        {
            Spells.Remove(spell);
            OnInventoryChanged?.Invoke();
        }

        public bool HasSpell(Spell spell)
        {
            return Spells.Contains(spell);
        }

        public Spell GetSpell(int index)
        {
            if (index >= 0 && index < Spells.Count)
                return Spells[index];
            return null;
        }

        public List<Card> GetAllCards()
        {
            return new List<Card>(Cards);
        }

        public List<Spell> GetAllSpells()
        {
            return new List<Spell>(Spells);
        }
    }
}
