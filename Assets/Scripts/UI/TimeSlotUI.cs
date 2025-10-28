using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CardCore.UI
{
    /// <summary>
    /// 时间槽UI - 表示时间轴上的一个时间槽
    /// </summary>
    public class TimeSlotUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private Transform cardContainer;
        
        private int slotIndex = -1;
        private CardView attachedCard;
        
        private void Awake()
        {
            // 尝试自动获取引用
            if (backgroundImage == null)
            {
                backgroundImage = GetComponent<Image>();
            }
            
            if (timeText == null)
            {
                // 查找名为TimeText的子对象
                Transform timeTextObj = transform.Find("TimeText");
                if (timeTextObj != null)
                {
                    timeText = timeTextObj.GetComponent<TextMeshProUGUI>();
                }
            }
            
            if (cardContainer == null)
            {
                // 如果没有cardContainer，使用自己作为容器
                cardContainer = transform;
            }
        }
        
        public void Initialize(int index)
        {
            slotIndex = index;
            if (timeText != null)
            {
                timeText.text = index.ToString();
            }
            Debug.Log($"[TimeSlotUI] 初始化时间槽 {index}");
        }
        
        public void AttachCard(CardView card)
        {
            if (attachedCard != null)
            {
                Debug.LogWarning($"[TimeSlotUI] 时间槽 {slotIndex} 已经有卡牌了");
                return;
            }
            
            attachedCard = card;
            
            // 将卡牌设置为cardContainer的子对象
            card.transform.SetParent(cardContainer, false);
            card.transform.localPosition = Vector3.zero;
            card.transform.localScale = Vector3.one * 0.8f; // 稍微缩小卡牌
            
            Debug.Log($"[TimeSlotUI] 卡牌挂载到时间槽 {slotIndex}");
        }
        
        public void RemoveCard()
        {
            if (attachedCard != null)
            {
                Debug.Log($"[TimeSlotUI] 从时间槽 {slotIndex} 移除卡牌");
                attachedCard = null;
            }
        }
        
        public void SetEmpty()
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = Color.gray;
            }
        }
        
        public void SetOccupied(Color color)
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = color;
            }
        }
        
        public void SetPlayerSlot()
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = Color.blue;
            }
        }
        
        public void SetEnemySlot()
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = Color.red;
            }
        }
        
        public void SetConflictSlot()
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = Color.yellow;
            }
        }
        
        public int SlotIndex => slotIndex;
        public CardView AttachedCard => attachedCard;
        public bool HasCard => attachedCard != null;
    }
}
