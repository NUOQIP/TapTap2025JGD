using System.Collections.Generic;
using CardCore.Core;
using UnityEngine;

namespace CardCore.Game.Inventory
{
    public class BackpackSystem
    {
        private List<Card> _cardsInBackpack = new List<Card>();
        private int _activeCardIndex = -1;

        public void AddCardToBackpack(Card card)
        {
            _cardsInBackpack.Add(card);
            Debug.Log($"卡牌 {card.name} 已添加到背包。背包当前有 {_cardsInBackpack.Count} 张卡牌。");

            // 如果这是第一张卡牌，则自动设为激活状态
            if (_activeCardIndex == -1)
            {
                _activeCardIndex = 0;
            }
        }

        public Card GetActiveCard()
        {
            if (_activeCardIndex >= 0 && _activeCardIndex < _cardsInBackpack.Count)
            {
                return _cardsInBackpack[_activeCardIndex];
            }
            return null;
        }

        public void SwitchToNextCard()
        {
            if (_cardsInBackpack.Count == 0) return;
            _activeCardIndex = (_activeCardIndex + 1) % _cardsInBackpack.Count;
            Debug.Log($"切换到下一张卡牌: {_cardsInBackpack[_activeCardIndex].name}");
        }
    }
}
