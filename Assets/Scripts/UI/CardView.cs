using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using CardCore.CardSystem;

namespace CardCore.UI
{
    /// <summary>
    /// 卡牌视图 - 卡牌的可视化表示，支持拖拽和交互
    /// </summary>
    public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI cardNameText;
        [SerializeField] private TextMeshProUGUI cardValueText;
        [SerializeField] private Image cardImage;
        [SerializeField] private Transform spellContainer;
        
        [Header("Drag Settings")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private float dragScale = 1.2f;
        [SerializeField] private float hoverScale = 1.1f;
        
        private Card card;
        private Vector3 originalPosition;
        private Vector3 originalScale;
        private CanvasGroup canvasGroup;
        private RectTransform rectTransform;
        private bool isDragging = false;
        private Transform originalParent;
        private int timeSlotIndex = -1; // 记录卡牌所在的时间槽索引，-1表示不在时间轴上

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            
            if (canvas == null)
            {
                canvas = GetComponentInParent<Canvas>();
            }
            
            originalScale = transform.localScale;
        }

        public void SetCard(Card cardData)
        {
            card = cardData;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (card == null) return;
            
            if (cardNameText != null)
                cardNameText.text = card.CardName;
                
            if (cardValueText != null)
                cardValueText.text = card.CurrentValue.ToString();
                
            // TODO: 显示卡牌背包中的法术
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
            originalPosition = transform.position;
            originalParent = transform.parent;
            canvasGroup.alpha = 0.8f;
            canvasGroup.blocksRaycasts = false;
            transform.localScale = originalScale * dragScale;
            // 拖拽时提升到Canvas根节点，避免布局干扰
            if (canvas != null)
            {
                transform.SetParent(canvas.transform, true);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (rectTransform != null)
            {
                rectTransform.position = eventData.position;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            transform.localScale = originalScale;
            
            Debug.Log($"[CardView] OnEndDrag - Card: {card?.CardName}, timeSlotIndex: {timeSlotIndex}");
            
            // 检测是否放置到时间轴上
            var timeline = FindObjectOfType<TimelineView>();
            bool isOverTimeline = timeline != null && timeline.IsPointerOverTimeline(eventData.position);
            int timeSlot = isOverTimeline ? timeline.GetTimeSlotAtPosition(eventData.position) : -1;
            
            Debug.Log($"[CardView] IsOverTimeline: {isOverTimeline}, TimeSlot: {timeSlot}");
            
            // 只有当指针在时间轴上且找到了有效的时间槽时才处理时间轴逻辑
            if (isOverTimeline && timeSlot >= 0)
            {
                if (timeSlotIndex >= 0)
                {
                    // 如果卡牌原本在时间轴上
                    Debug.Log($"[CardView] 卡牌原本在时间轴上，从槽位 {timeSlotIndex} 移动到 {timeSlot}");
                    if (timeSlot != timeSlotIndex)
                    {
                        // 移动到新时间槽（不返回手牌）
                        Debug.Log($"[CardView] 移动到新时间槽: {timeSlot}");
                        timeline.RemoveCardFromSlot(timeSlotIndex);
                        var gameManager = FindObjectOfType<GameManager>();
                        if (gameManager != null)
                        {
                            // 从旧时间槽移除，但不返回手牌
                            gameManager.BattleSystem.RemoveCardFromTimeline(timeSlotIndex, true);
                        }
                        OnCardPlayedToTimeline(timeSlot);
                    }
                    else
                    {
                        // 拖回原位置，恢复到时间槽UI
                        Debug.Log($"[CardView] 拖回原位置: {timeSlotIndex}");
                        timeline.AttachCardToSlot(timeSlotIndex, this);
                    }
                }
                else
                {
                    // 从手牌出牌到时间轴
                    Debug.Log($"[CardView] 从手牌出牌到时间轴: {timeSlot}");
                    OnCardPlayedToTimeline(timeSlot);
                }
            }
            else
            {
                // 拖拽到非时间轴区域
                if (timeSlotIndex >= 0)
                {
                    // 如果卡牌在时间轴上，取下卡牌返回手牌
                    if (timeline != null)
                    {
                        timeline.RemoveCardFromSlot(timeSlotIndex);
                    }
                    
                    var gameManager = FindObjectOfType<GameManager>();
                    var battleUI = FindObjectOfType<BattleUIManager>();
                    
                    if (gameManager != null && battleUI != null)
                    {
                        Debug.Log($"[CardView] 从时间轴取下卡牌: {card.CardName}");
                        
                        // 通知GameManager从时间轴移除卡牌
                        gameManager.BattleSystem.RemoveCardFromTimeline(timeSlotIndex, true);
                        
                        // 将卡牌返回手牌列表
                        gameManager.PlayerCardSystem.Hand.Add(card);
                        
                        // 记录日志
                        battleUI.Log($"取下卡牌: {card.CardName}");
                        
                        // 重置时间槽索引
                        timeSlotIndex = -1;
                        
                        // 检查HandCardContainer是否存在
                        if (battleUI.HandCardContainer != null)
                        {
                            Debug.Log($"[CardView] HandCardContainer找到: {battleUI.HandCardContainer.name}");
                        }
                        else
                        {
                            Debug.LogError("[CardView] HandCardContainer为null！请在Unity编辑器中检查BattleUIManager的HandCardContainer引用！");
                        }
                        
                        // 销毁此UI
                        Destroy(gameObject);
                        
                        // 更新手牌UI - 这会重新创建所有手牌UI在正确的位置
                        battleUI.UpdateHandCards(gameManager.PlayerCardSystem.Hand);
                    }
                }
                else
                {
                    // 如果不在时间轴上，返回原父容器
                    if (originalParent != null)
                    {
                        transform.SetParent(originalParent, true);
                        rectTransform.anchoredPosition = ((RectTransform)originalParent).InverseTransformPoint(originalPosition);
                    }
                }
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!isDragging)
            {
                transform.localScale = originalScale * hoverScale;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isDragging)
            {
                transform.localScale = originalScale;
            }
        }

        private void OnCardPlayedToTimeline(int timeSlot)
        {
            Debug.Log($"卡牌 {card.CardName} 放置到时间槽 {timeSlot}");
            var gameManager = FindObjectOfType<GameManager>();
            var timeline = FindObjectOfType<TimelineView>();
            if (gameManager != null && timeline != null)
            {
                gameManager.OnPlayerPlayCardToTimeline(card, timeSlot);
                timeline.AttachCardToSlot(timeSlot, this); // 挂载到时间槽
                timeSlotIndex = timeSlot; // 记录时间槽索引
            }
        }
    }
}

