using UnityEngine;
using CardCore.Architecture.Events;

namespace CardCore.UI
{
    public class UIManager : MonoBehaviour
    {
        void OnEnable()
        {
            EventManager.StartListening<GameEvents.CardExecuted>("OnCardExecuted", OnCardExecuted);
        }

        void OnDisable()
        {
            EventManager.StopListening<GameEvents.CardExecuted>("OnCardExecuted", OnCardExecuted);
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
    }
}
