using System.Collections.Generic;
using UnityEngine;

namespace CardCore.CardSystem
{
    public class CardSystem
    {
        public List<Card> Deck { get; private set; } = new List<Card>();
        public List<Card> DiscardPile { get; private set; } = new List<Card>();
        public List<Card> Hand { get; private set; } = new List<Card>();

        public List<Card> Draw(int amount = 1)
        {
            var drawnCards = new List<Card>();
            for (int i = 0; i < amount; i++)
            {
                if (Deck.Count == 0)
                {
                    Shuffle();
                    if (Deck.Count == 0) break;
                }
                var card = Deck[0];
                Deck.RemoveAt(0);
                Hand.Add(card);
                drawnCards.Add(card);
            }
            return drawnCards;
        }

        /// <summary>
        /// 丢弃所有手牌到弃牌堆
        /// </summary>
        public void DiscardAllHand()
        {
            while (Hand.Count > 0)
            {
                Discard(0);
            }
        }

        /// <summary>
        /// 将手牌抽到指定数量（不足则抽牌，遵循洗牌规则）
        /// </summary>
        public void DrawToCount(int targetCount)
        {
            if (targetCount <= 0) return;
            int need = targetCount - Hand.Count;
            if (need > 0)
            {
                Draw(need);
            }
        }

        public Card Discard(int handIndex)
        {
            if (handIndex < 0 || handIndex >= Hand.Count) return null;
            
            var card = Hand[handIndex];
            Hand.RemoveAt(handIndex);
            DiscardPile.Add(card);
            return card;
        }

        public Card Play(int handIndex, BattleSystem.Unit target)
        {
            if (handIndex < 0 || handIndex >= Hand.Count) return null;

            var card = Hand[handIndex];
            card.ExecSpell(target);
            return Discard(handIndex);
        }

        public void Shuffle()
        {
            Deck.AddRange(DiscardPile);
            DiscardPile.Clear();
            
            var rng = new System.Random();
            int n = Deck.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (Deck[k], Deck[n]) = (Deck[n], Deck[k]);
            }
        }
    }
}
