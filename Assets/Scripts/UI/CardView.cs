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
            canvasGroup.alpha = 0.8f;
            canvasGroup.blocksRaycasts = false;
            transform.localScale = originalScale * dragScale;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (canvas != null)
            {
                rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            transform.localScale = originalScale;
            
            // 检测是否放置到时间轴上
            var timeline = FindObjectOfType<TimelineView>();
            if (timeline != null && timeline.IsPointerOverTimeline(eventData.position))
            {
                int timeSlot = timeline.GetTimeSlotAtPosition(eventData.position);
                OnCardPlayedToTimeline(timeSlot);
            }
            else
            {
                // 返回原位置
                transform.position = originalPosition;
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
            if (gameManager != null)
            {
                gameManager.OnPlayerPlayCardToTimeline(card, timeSlot);
                Destroy(gameObject); // 移除手牌UI
            }
        }
    }
}
