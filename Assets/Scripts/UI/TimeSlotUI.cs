using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UI;

namespace CardCore.UI
{
    /// <summary>
    /// 时间槽UI - 表示时间轴上的一个时间槽（支持DOTween动画）
    /// 每隔几帧自动检查占用状态并更新颜色
    /// </summary>
    public class TimeSlotUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private Transform cardContainer;
        
        [Header("Auto Update Settings")]
        [SerializeField] private int checkInterval = 10;  // 每隔多少帧检查一次
        [SerializeField] private Color emptyColor = new Color(0.5f, 0.5f, 0.5f, 1f);  // 空闲颜色（灰色）
        [SerializeField] private Color occupiedColor = new Color(0.3f, 0.5f, 0.8f, 1f);  // 占用颜色（蓝色）
        [SerializeField] private Color conflictColor = new Color(0.8f, 0.3f, 0.3f, 1f);  // 冲突颜色（红色）
        [SerializeField] private float colorTransitionSpeed = 5f;  // 颜色过渡速度
        
        private int slotIndex = -1;
        private CardView attachedCard;
        private TimeSlotAnimator animator;  // DOTween动画器
        private bool isOccupied = false;  // ⭐ 是否被占用
        
        private int frameCounter = 0;  // 帧计数器
        private Color targetColor;  // 目标颜色
        private Color currentColor;  // 当前颜色
        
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
            
            // 获取或添加动画器
            animator = GetComponent<TimeSlotAnimator>();
            if (animator == null)
            {
                animator = gameObject.AddComponent<TimeSlotAnimator>();
            }
            
            // 初始化颜色
            currentColor = emptyColor;
            targetColor = emptyColor;
            if (backgroundImage != null)
            {
                backgroundImage.color = currentColor;
            }
        }
        
        private void Update()
        {
            // ⭐ 每隔checkInterval帧检查一次占用状态
            frameCounter++;
            if (frameCounter >= checkInterval)
            {
                frameCounter = 0;
                CheckAndUpdateState();
            }
            
            // ⭐ 平滑过渡到目标颜色
            if (backgroundImage != null && currentColor != targetColor)
            {
                currentColor = Color.Lerp(currentColor, targetColor, Time.deltaTime * colorTransitionSpeed);
                backgroundImage.color = currentColor;
                
                // 当颜色足够接近时，直接设置为目标颜色
                // 使用Vector4.Distance计算RGBA的欧氏距离
                if (Vector4.Distance(currentColor, targetColor) < 0.01f)
                {
                    currentColor = targetColor;
                    backgroundImage.color = currentColor;
                }
            }
        }
        
        /// <summary>
        /// 检查并更新槽位状态
        /// </summary>
        private void CheckAndUpdateState()
        {
            // 根据占用状态决定目标颜色
            if (isOccupied)
            {
                // 被占用 - 蓝色
                if (attachedCard != null)
                {
                    // 有卡牌直接显示在此槽位 - 更深的蓝色
                    targetColor = occupiedColor;
                }
                else
                {
                    // 被其他卡牌占用但不在此显示 - 较浅的蓝色
                    targetColor = new Color(occupiedColor.r * 1.2f, occupiedColor.g * 1.2f, occupiedColor.b * 1.2f, occupiedColor.a * 0.7f);
                }
            }
            else
            {
                // 空闲 - 灰色
                targetColor = emptyColor;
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
                Debug.LogWarning($"[TimeSlotUI] ⚠️ 时间槽 {slotIndex} 已经有卡牌了");
                return;
            }
            
            if (isOccupied && attachedCard == null)
            {
                Debug.LogWarning($"[TimeSlotUI] ⚠️ 时间槽 {slotIndex} 已被其他卡牌占用，不能挂载新卡牌！");
                return;
            }
            
            attachedCard = card;
            
            Debug.Log($"[TimeSlotUI] 📥 卡牌挂载到时间槽 {slotIndex}");
            
            // 将卡牌设置为cardContainer的子对象
            card.transform.SetParent(cardContainer, false);
            card.transform.localPosition = Vector3.zero;
            // 注意：不在这里设置缩放，由CardView的动画控制
            
            // 播放时间槽动画（冲击效果）
            if (animator != null)
            {
                animator.PlayCardPlaced();
            }
        }
        
        public void RemoveCard()
        {
            if (attachedCard != null)
            {
                Debug.Log($"[TimeSlotUI] 从时间槽 {slotIndex} 移除卡牌");
                attachedCard = null;
                
                // 播放卡牌移除动画
                if (animator != null)
                {
                    animator.PlayCardRemoved();
                }
            }
        }
        
        public void SetEmpty()
        {
            isOccupied = false;  // ⭐ 标记为空
            targetColor = emptyColor;  // ⭐ 设置目标颜色
            
            // 立即检查并更新
            CheckAndUpdateState();
        }
        
        public void SetOccupied(Color color, bool isOccupied = true)
        {
            this.isOccupied = isOccupied;  // ⭐ 标记占用状态
            
            // ⭐ 使用传入的颜色作为占用颜色（用于区分玩家/敌人）
            if (isOccupied)
            {
                occupiedColor = color;
                targetColor = color;
            }
            else
            {
                targetColor = emptyColor;
            }
            
            // 立即检查并更新
            CheckAndUpdateState();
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
        public bool IsOccupied => isOccupied;  // ⭐ 暴露占用状态
    }
}
