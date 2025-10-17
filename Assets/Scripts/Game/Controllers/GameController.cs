using UnityEngine;
using CardCore.Architecture.Services;
using CardCore.Managers;
using CardCore.Architecture.Events;
using CardCore.Game.Inventory;
using CardCore.Core;

namespace CardCore.Game.Controllers
{
    /// <summary>
    /// 游戏主控制器，响应事件并驱动核心玩法
    /// </summary>
    public class GameController : MonoBehaviour
    {
        private CardManager _cardManager;
        private SpellManager _spellManager;
        private BackpackSystem _backpackSystem;

        void Start()
        {
            // 从服务定位器获取依赖
            _cardManager = ServiceLocator.Get<CardManager>();
            _spellManager = ServiceLocator.Get<SpellManager>();
            _backpackSystem = ServiceLocator.Get<BackpackSystem>();

            // 监听玩家回合开始事件
            EventManager.StartListening<GameEvents.PlayerTurnStarted>("OnPlayerTurnStarted", OnPlayerTurnStarted);
        }

        private void OnDestroy()
        {
            EventManager.StopListening<GameEvents.PlayerTurnStarted>("OnPlayerTurnStarted", OnPlayerTurnStarted);
        }

        private void OnPlayerTurnStarted(GameEvents.PlayerTurnStarted eventData)
        {
            Debug.Log($"GameController 收到事件：玩家回合 {eventData.TurnNumber} 开始！");

            // 在第一个回合创建一个示例卡牌并放入背包
            if (eventData.TurnNumber == 1)
            {
                SetupInitialBackpack();
                ExecuteActiveCard();
            }
        }

        private void SetupInitialBackpack()
        {
            var card = _cardManager.CreateCard(1, Vector3.zero, Quaternion.identity);
            if (card == null) return;

            var damageSpell = _spellManager.GetSpell("damage_001");
            var value5 = _spellManager.GetSpell("value_005");
            var modAdd = _spellManager.GetSpell("mod_add");

            if (damageSpell == null || value5 == null || modAdd == null) return;

            card.AddSpell(value5, new Vector2Int(0, 0));
            card.AddSpell(modAdd, new Vector2Int(0, 1));
            card.AddSpell(damageSpell, new Vector2Int(0, 2));

            _backpackSystem.AddCardToBackpack(card);
        }

        private void ExecuteActiveCard()
        {
            Card activeCard = _backpackSystem.GetActiveCard();
            if (activeCard != null)
            {
                activeCard.ExecuteSpells();
            }
            else
            {
                Debug.LogWarning("背包中没有可执行的卡牌。");
            }
        }
    }
}
