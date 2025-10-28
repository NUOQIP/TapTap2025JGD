using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using CardCore.BattleSystem;
using CardCore.CardSystem;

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

        private void OnEndTurnClicked()
        {
            if (battleSystem != null && !battleSystem.IsGameOver)
            {
                Log("玩家结束回合");
                // 触发回合结束事件，由GameManager处理
                var gameManager = FindObjectOfType<GameManager>();
                if (gameManager != null)
                {
                    gameManager.OnPlayerEndTurn();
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
    }
}
