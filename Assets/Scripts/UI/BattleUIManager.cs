using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using CardCore.BattleSystem;
using CardCore.CardSystem;
using UI;

namespace CardCore.UI
{
    /// <summary>
    /// 战斗UI管理器 - 统一管理战斗界面的所有UI元素
    /// </summary>
    public class BattleUIManager : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI turnText;
        [SerializeField] private TextMeshProUGUI roundText;
        [SerializeField] private TextMeshProUGUI logText;
        [SerializeField] private ScrollRect logScrollRect;
        [SerializeField] private Button endTurnButton;
        
        [Header("Player UI")]
        [SerializeField] private Transform handCardContainer;
        [SerializeField] private GameObject cardViewPrefab;
        
        [Header("Settings")]
        [SerializeField] private int maxLogLines = 20;
        
        private Queue<string> logLines = new Queue<string>();
        private BattleSystem.BattleSystem battleSystem;
        private CardSystem.CardSystem cardSystem;

        public Transform HandCardContainer => handCardContainer;

        public void Initialize(BattleSystem.BattleSystem battle, CardSystem.CardSystem cards)
        {
            battleSystem = battle;
            cardSystem = cards;
            
            if (endTurnButton != null)
            {
                endTurnButton.onClick.AddListener(OnEndTurnClicked);
            }
            
            UpdateUI();
            Log("战斗开始！");
        }

        public void UpdateUI()
        {
            if (battleSystem != null)
            {
                if (turnText != null)
                    turnText.text = $"回合: {battleSystem.CurrentTurn}";
                    
                if (roundText != null)
                    roundText.text = $"轮次: {battleSystem.Round}";
            }
        }

        public void Log(string message)
        {
            if (logText == null) return;
            
            string timestampedMessage = $"[{System.DateTime.Now:HH:mm:ss}] {message}";
            logLines.Enqueue(timestampedMessage);
            
            while (logLines.Count > maxLogLines)
            {
                logLines.Dequeue();
            }
            
            logText.text = string.Join("\n", logLines);
            
            // 自动滚动到底部
            if (logScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                logScrollRect.verticalNormalizedPosition = 0f;
            }
        }

        public void UpdateHandCards(List<Card> handCards)
        {
            if (handCardContainer == null || cardViewPrefab == null) return;
            
            Debug.Log($"[BattleUIManager] UpdateHandCards called. HandCardContainer: {handCardContainer.name}, Card count: {handCards.Count}");
            
            // 清空现有卡牌
            foreach (Transform child in handCardContainer)
            {
                Destroy(child.gameObject);
            }
            
            // 创建新卡牌UI
            foreach (var card in handCards)
            {
                GameObject cardObj = Instantiate(cardViewPrefab, handCardContainer);
                var cardView = cardObj.GetComponent<CardView>();
                if (cardView != null)
                {
                    cardView.SetCard(card);
                }
                Debug.Log($"[BattleUIManager] Created card UI: {card.CardName} under {handCardContainer.name}");
            }
        }

        // 播放键执行方法
        private void OnEndTurnClicked()
        {
            if (battleSystem != null && !battleSystem.IsGameOver)
            {
                // 调用时间轴步进时间
                var gameManager = FindObjectOfType<GameManager>();
                // 检查时间是否结束回合
                var currentTime = gameManager.BattleSystem.CurrentTimeline.CurrentTime;
                if (currentTime > 9)
                {
                    // 进入下一回合
                    gameManager.BattleSystem.EndTurn();
                    UpdateUI();
                    Log("回合结束，进入下一回合");
                }
                else
                {
                    gameManager.BattleSystem.CurrentTimeline.AdvanceTimeline();
                    Debug.Log("当前时间: "+currentTime);
                }
            }
        }

        public void ShowVictory()
        {
            Log("<color=green>胜利！</color>");
            if (endTurnButton != null)
                endTurnButton.interactable = false;
        }

        public void ShowDefeat()
        {
            Log("<color=red>失败！</color>");
            if (endTurnButton != null)
                endTurnButton.interactable = false;
        }

        // ==================== 测试按钮（在Inspector中可调用） ====================
        
        [ContextMenu("测试: 清空时间轴")]
        public void Test_ClearTimeline()
        {
            var gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null && gameManager.BattleSystem != null)
            {
                gameManager.BattleSystem.CurrentTimeline.ClearTimeline();
                Log("时间轴已清空");
                
                // 清空所有时间槽UI
                var timelineView = FindObjectOfType<TimelineView>();
                if (timelineView != null)
                {
                    timelineView.ClearAllSlots();
                }
                
                Debug.Log("[BattleUIManager] 时间轴已清空");
            }
            else
            {
                Debug.LogWarning("[BattleUIManager] 无法找到GameManager或BattleSystem");
            }
        }

        [ContextMenu("测试: 抽牌")]
        public void Test_DrawCard()
        {
            var gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null && gameManager.PlayerCardSystem != null)
            {
                var drawnCards = gameManager.PlayerCardSystem.Draw(1);
                if (drawnCards != null && drawnCards.Count > 0)
                {
                    Log($"抽取卡牌: {drawnCards[0].CardName}");
                    UpdateHandCards(gameManager.PlayerCardSystem.Hand);
                    Debug.Log($"[BattleUIManager] 抽取卡牌: {drawnCards[0].CardName}");
                }
                else
                {
                    Log("牌库为空，无法抽牌");
                    Debug.LogWarning("[BattleUIManager] 牌库为空");
                }
            }
            else
            {
                Debug.LogWarning("[BattleUIManager] 无法找到GameManager或PlayerCardSystem");
            }
        }

        [ContextMenu("测试: 洗牌")]
        public void Test_ShuffleDeck()
        {
            var gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null && gameManager.PlayerCardSystem != null)
            {
                int deckCount = gameManager.PlayerCardSystem.Deck.Count;
                int discardCount = gameManager.PlayerCardSystem.DiscardPile.Count;
                gameManager.PlayerCardSystem.Shuffle();
                Log($"牌库已洗牌 (牌库:{deckCount}张 + 弃牌堆:{discardCount}张)");
                Debug.Log($"[BattleUIManager] 牌库已洗牌，总共{deckCount + discardCount}张卡牌");
            }
            else
            {
                Debug.LogWarning("[BattleUIManager] 无法找到GameManager或PlayerCardSystem");
            }
        }

        [ContextMenu("测试: 更新手牌UI")]
        public void Test_RefreshHandUI()
        {
            var gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null && gameManager.PlayerCardSystem != null)
            {
                UpdateHandCards(gameManager.PlayerCardSystem.Hand);
                Log($"手牌UI已更新 (共{gameManager.PlayerCardSystem.Hand.Count}张)");
                Debug.Log($"[BattleUIManager] 手牌UI已更新");
            }
            else
            {
                Debug.LogWarning("[BattleUIManager] 无法找到GameManager或PlayerCardSystem");
            }
        }

        [ContextMenu("测试: 执行时间轴")]
        public void Test_ExecuteTimeline()
        {
            var gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.ExecuteTimeline();
                Log("时间轴执行完成");
                Debug.Log("[BattleUIManager] 时间轴执行完成");
            }
            else
            {
                Debug.LogWarning("[BattleUIManager] 无法找到GameManager");
            }
        }
    }
}
