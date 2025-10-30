using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UI;

namespace CardCore.UI
{
    /// <summary>
    /// 时间槽UI - 颜色/状态由 TimelineView 决定；本类只在状态变更时同步颜色，并通知 Animator 的 baseColor
    /// </summary>
    public class TimeSlotUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private Transform cardContainer;

        [Header("Colors")]
        [SerializeField] private Color emptyColor    = new Color(0.5f, 0.5f, 0.5f, 1f);

        private int slotIndex = -1;
        private CardView attachedCard;
        private TimeSlotAnimator animator;
        private bool isOccupied = false;

        public Image BackgroundImage => backgroundImage; // ★ 暴露给 Animator/外部使用

        private void Awake()
        {
            if (backgroundImage == null) backgroundImage = GetComponent<Image>();
            if (backgroundImage == null) backgroundImage = GetComponentInChildren<Image>(true);
            if (timeText == null)
            {
                var t = transform.Find("TimeText");
                if (t != null) timeText = t.GetComponent<TextMeshProUGUI>();
            }
            if (cardContainer == null) cardContainer = transform;

            animator = GetComponent<TimeSlotAnimator>();
            if (animator == null) animator = gameObject.AddComponent<TimeSlotAnimator>();

            // 初始为空槽视觉
            if (backgroundImage != null) backgroundImage.color = emptyColor;
            animator?.SetBaseColor(emptyColor, applyImmediately: true);
        }

        public void Initialize(int index)
        {
            slotIndex = index;
            if (timeText != null) timeText.text = index.ToString();
        }

        public void AttachCard(CardView card)
        {
            if (attachedCard != null) { Debug.LogWarning($"[TimeSlotUI] 槽 {slotIndex} 已有卡牌"); return; }
            if (isOccupied && attachedCard == null) { Debug.LogWarning($"[TimeSlotUI] 槽 {slotIndex} 被占用"); return; }

            attachedCard = card;
            card.transform.SetParent(cardContainer, false);
            card.transform.localPosition = Vector3.zero;

            animator?.PlayCardPlaced();
        }

        public void RemoveCard()
        {
            if (attachedCard != null)
            {
                attachedCard = null;
                animator?.PlayCardRemoved();
            }
        }

        public void SetEmpty()
        {
            isOccupied = false;
            if (backgroundImage != null) backgroundImage.color = emptyColor;
            animator?.SetBaseColor(emptyColor, applyImmediately: true);
        }

        /// <summary>标记占用/空闲（由 TimelineView 传入应呈现的颜色</summary>
        public void SetOccupied(Color color, bool isOccupied = true)
        {
            this.isOccupied = isOccupied;
            Color final = isOccupied ? color : emptyColor;

            if (backgroundImage != null) backgroundImage.color = final;
            animator?.SetBaseColor(final, applyImmediately: true);
        }

        public int      SlotIndex   => slotIndex;
        public CardView AttachedCard => attachedCard;
        public bool     HasCard     => attachedCard != null;
        public bool     IsOccupied  => isOccupied;
    }
}
