using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using BattleSystem;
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
        
        [Header("Top Panel")]
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI playerHPText;
        [SerializeField] private TextMeshProUGUI playerShieldText;
        [SerializeField] private RectTransform playerBuffContainer;
        [SerializeField] private Image playerImage;
        
        [SerializeField] private TextMeshProUGUI enemyNameText;
        [SerializeField] private TextMeshProUGUI enemyHPText;
        [SerializeField] private TextMeshProUGUI enemyShieldText;
        [SerializeField] private RectTransform enemyBuffContainer;
        [SerializeField] private Image enemyImage;

        [SerializeField] private GameObject buffPrefab;
        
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
            enemyImage.sprite = Resources.Load<Sprite>("Sprites/Monster/"+battle.Enemy.Id);
            enemyNameText.text = battle.Enemy.Name;
            battle.Player.OnPropertyChanged+= OnUnitPropertyChanged;
            battle.Enemy.OnPropertyChanged+= OnUnitPropertyChanged;
            OnUnitPropertyChanged(battle.Player);
            OnUnitPropertyChanged(battle.Enemy);
            Log("战斗开始！");
        }

        private void OnUnitPropertyChanged(Unit unit)
        {
            if (unit == battleSystem.Player)
            {
                if (playerHPText)
                    playerHPText.text = $"HP: {unit.Hp}/{unit.MaxHp}";
                if (playerShieldText)
                    playerShieldText.text = $"护盾: {unit.Shield}";
                if (playerBuffContainer)
                {
                    // 清空现有Buff图标
                    foreach (Transform child in playerBuffContainer)
                    {
                        Destroy(child.gameObject);
                    }
                    foreach (var buff in unit.Buffs)
                    {
                        if(buff is not BuffExtended buffExtended) throw new System.Exception("Buff is not BuffExtended type");
                        Sprite sprite = Resources.Load<Sprite>("Sprites/UI/Buff/" + buffExtended.Id);
                        Instantiate(buffPrefab, playerBuffContainer).GetComponent<Image>().sprite = sprite;
                    }
                }
            }
            else if (unit == battleSystem.Enemy)
            {
                if (enemyHPText != null)
                    enemyHPText.text = $"HP: {unit.Hp}/{unit.MaxHp}";
                if (enemyShieldText != null)
                    enemyShieldText.text = $"护盾: {unit.Shield}";
                if (enemyBuffContainer != null)
                {
                    // 清空现有Buff图标
                    foreach (Transform child in enemyBuffContainer)
                    {
                        Destroy(child.gameObject);
                    }
                    foreach (var buff in unit.Buffs)
                    {
                        Sprite sprite = Resources.Load<Sprite>("Sprites/UI/Buff/" + buff.Name);
                        Instantiate(buffPrefab, enemyBuffContainer).GetComponent<Image>().sprite = sprite;
                    }
                }
            }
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
            OnUnitPropertyChanged(battleSystem.Player);
            OnUnitPropertyChanged(battleSystem.Enemy);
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

        // 结束回合按钮：每次点击推进时间+1；到达末尾则结算回合（弃牌/摸牌）
        private void OnEndTurnClicked()
        {
            var gm = GameManager.Instance ?? FindObjectOfType<GameManager>();
            if (gm == null) { Debug.LogWarning("[BattleUIManager] GameManager not found"); return; }
            gm.OnEndTurnButtonStep();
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
