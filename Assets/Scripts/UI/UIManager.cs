using UnityEngine;
using CardCore.Architecture.Events;

namespace CardCore.UI
{
    public class UIManager : MonoBehaviour
    {
        private bool _isInventoryVisible = false;

        void OnEnable()
        {
            EventManager.StartListening<GameEvents.CardExecuted>("OnCardExecuted", OnCardExecuted);
            EventManager.StartListening(GameEvents.OnInventoryTogglePressed, OnInventoryToggle);
        }

        void OnDisable()
        {
            EventManager.StopListening<GameEvents.CardExecuted>("OnCardExecuted", OnCardExecuted);
            EventManager.StopListening(GameEvents.OnInventoryTogglePressed, OnInventoryToggle);
        }

        private void OnCardExecuted(GameEvents.CardExecuted eventData)
        {
            Debug.Log($"UIManager 收到事件：卡牌 '{eventData.Card.name}' 已执行。");
            // 在这里更新UI，例如显示战斗日志
            foreach (var result in eventData.Results)
            {
                Debug.Log($"UI Log: {result.Message}");
            }
        }

        private void OnInventoryToggle()
        {
            _isInventoryVisible = !_isInventoryVisible;
            Debug.Log($"UIManager 收到事件：切换背包显示。当前状态: {(_isInventoryVisible ? "可见" : "隐藏")}");
            // 在这里添加显示/隐藏背包UI面板的逻辑
        }
    }
}
