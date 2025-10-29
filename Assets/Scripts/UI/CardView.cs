using CardCore;
using CardCore.CardSystem;
using CardCore.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// DOTween命名空间

namespace UI
{
    /// <summary>
    /// 卡牌视图 - 卡牌的可视化表示，支持拖拽和交互（使用DOTween动画）
    /// </summary>
    public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI References")]
    [SerializeField] private TextMeshProUGUI cardNameText;
    [SerializeField] private TextMeshProUGUI cardValueText;
    [SerializeField] private TextMeshProUGUI spellDetailText; // 显示内部词条名字
        [SerializeField] private Image cardImage;
        [SerializeField] private Transform spellContainer;
        
        [Header("Drag Settings")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private float dragScale = 1.2f;
        [SerializeField] private float hoverScale = 1.1f;
        
        [Header("Timeline Drag Settings")]
        [SerializeField] private float timelineSnapScale = 0.7f;  // 吸附到时间轴时的缩放比例
        [SerializeField] private float timelineSnapDistance = 200f;  // 吸附距离阈值
        [SerializeField] private float snapStrength = 0.8f;  // 吸附强度 (0-1) - 提高让吸附更快
        [SerializeField] private float positionSmoothSpeed = 20f;  // 位置平滑速度
        
        [Header("Animation Settings (DOTween)")]
        [SerializeField] private float scaleDuration = 0.2f;  // 缩放动画时长
        [SerializeField] private float snapDuration = 0.15f;  // 吸附动画时长
        [SerializeField] private float hoverDuration = 0.15f;  // 悬停动画时长
        [SerializeField] private Ease scaleEase = Ease.OutBack;  // 缩放缓动类型
        [SerializeField] private Ease snapEase = Ease.OutQuad;  // 吸附缓动类型
        [SerializeField] private float rotationAmount = 5f;  // 拖拽时的旋转角度
        [SerializeField] private bool enableDragRotation = true;  // 是否启用拖拽旋转
        
        private Card card;
        private Vector3 originalPosition;
        private Vector3 originalScale;
        private CanvasGroup canvasGroup;
        private RectTransform rectTransform;
        private bool isDragging = false;
        private Transform originalParent;
        private int timeSlotIndex = -1; // 记录卡牌所在的时间槽索引，-1表示不在时间轴上
        
        private bool isNearTimeline = false;  // 是否靠近时间轴
        private int hoveredTimeSlot = -1;  // 当前悬停的时间槽
        private Vector3 lastMousePosition;  // 上一帧鼠标位置（用于计算旋转）
        
        // 缓存的时间轴引用
        private TimelineView cachedPlayerTimeline;
        
        // DOTween动画序列
        private Sequence currentScaleSequence;
        private Tweener positionTweener;
        private Tweener rotationTweener;

        // 公共属性用于访问卡牌数据
        public Card Card => card;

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
            
            // 缓存时间轴引用
            CacheTimelineReference();
            
            // 配置DOTween
            DOTween.Init();
            DOTween.defaultEaseType = Ease.OutQuad;
        }
        
        private void Start()
        {
            // 如果Awake中没找到，Start时再试一次
            if (cachedPlayerTimeline == null)
            {
                CacheTimelineReference();
            }
        }
        
        private void OnDestroy()
        {
            // 清理所有DOTween动画
            KillAllTweens();
        }
        
        private void CacheTimelineReference()
        {
            // 方法1: 通过GameManager获取
            var gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null && gameManager.PlayerTimelineView != null)
            {
                cachedPlayerTimeline = gameManager.PlayerTimelineView;
                Debug.Log($"[CardView] 通过GameManager成功缓存PlayerTimelineView");
                return;
            }
            
            // 方法2: 直接查找所有TimelineView，找到Player类型的
            TimelineView[] allTimelines = FindObjectsOfType<TimelineView>();
            Debug.Log($"[CardView] 🔍 找到 {allTimelines.Length} 个TimelineView");
            
            foreach (var timeline in allTimelines)
            {
                Debug.Log($"[CardView] 检查TimelineView: {timeline.name}, Type: {timeline.Type}");
                if (timeline.Type == TimelineType.Player)
                {
                    cachedPlayerTimeline = timeline;
                    Debug.Log($"[CardView] 直接找到PlayerTimelineView: {timeline.name}");
                    return;
                }
            }
            
            // 方法3: 通过名字查找（最后的备选方案）
            GameObject playerTimelineObj = GameObject.Find("PlayerTimeline");
            if (playerTimelineObj == null)
            {
                playerTimelineObj = GameObject.Find("PlayerTimelineView");
            }
            if (playerTimelineObj == null)
            {
                playerTimelineObj = GameObject.Find("Timeline_Player");
            }
            
            if (playerTimelineObj != null)
            {
                cachedPlayerTimeline = playerTimelineObj.GetComponent<TimelineView>();
                if (cachedPlayerTimeline != null)
                {
                    Debug.Log($"[CardView] 通过名字找到PlayerTimelineView: {playerTimelineObj.name}");
                    return;
                }
            }
            
            Debug.LogError("[CardView] 所有方法都未能找到PlayerTimelineView！请检查场景设置。");
        }
        
        /// <summary>
        /// 杀死所有当前的Tween动画
        /// </summary>
        private void KillAllTweens()
        {
            currentScaleSequence?.Kill();
            positionTweener?.Kill();
            rotationTweener?.Kill();
            transform.DOKill();
        }

        /// <summary>
        /// 使用DOTween播放缩放动画
        /// </summary>
        private void AnimateScale(Vector3 targetScale, float duration = -1)
        {
            if (duration < 0) duration = scaleDuration;
            
            currentScaleSequence?.Kill();
            currentScaleSequence = DOTween.Sequence();
            currentScaleSequence.Append(transform.DOScale(targetScale, duration).SetEase(scaleEase));
        }
        
        /// <summary>
        /// 使用DOTween播放位置动画
        /// </summary>
        private void AnimatePosition(Vector3 targetPosition, float duration = -1)
        {
            if (duration < 0) duration = snapDuration;
            
            positionTweener?.Kill();
            positionTweener = rectTransform.DOMove(targetPosition, duration).SetEase(snapEase);
        }
        
        /// <summary>
        /// 使用DOTween播放旋转动画
        /// </summary>
        private void AnimateRotation(float zRotation, float duration = -1)
        {
            if (duration < 0) duration = scaleDuration;
            
            rotationTweener?.Kill();
            rotationTweener = transform.DORotate(new Vector3(0, 0, zRotation), duration).SetEase(Ease.OutQuad);
        }

        public void SetCard(Card cardData)
        {
            card = cardData;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (card == null) return;
            
            // 卡名位置显示施法时间："/" 表示1格，"//" 表示2格，"///" 表示3格...
            if (cardNameText != null)
            {
                int dur = Mathf.Max(1, card.GetExecSpellCount());
                cardNameText.text = new string('/', dur);
            }
                
            if (cardValueText != null)
                cardValueText.text = card.CurrentValue.ToString();
                
            // 显示内部触发词条名字列表
            if (spellDetailText != null)
            {
                var spells = card.GetExecSpellList();
                if (spells != null && spells.Count > 0)
                {
                    var names = new System.Text.StringBuilder();
                    for (int i = 0; i < spells.Count; i++)
                    {
                        names.Append(spells[i]?.Name ?? "");
                        if (i < spells.Count - 1) names.Append("、");
                    }
                    spellDetailText.text = names.ToString();
                }
                else
                {
                    spellDetailText.text = "";
                }
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
            originalPosition = transform.position;
            originalParent = transform.parent;
            lastMousePosition = eventData.position;
            
            Debug.Log($"[CardView] 🎮 开始拖拽 - 卡牌: {card?.CardName}");
            
            // 拖拽时提升到Canvas根节点，避免布局干扰
            if (canvas != null)
            {
                transform.SetParent(canvas.transform, true);
            }
            
            // 确保有时间轴引用
            if (cachedPlayerTimeline == null)
            {
                CacheTimelineReference();
            }
            
            // ⭐ 杀死所有现有动画，避免冲突
            KillAllTweens();
            
            // ⭐ 快速放大，使用更短的时间
            AnimateScale(originalScale * dragScale, 0.15f);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (rectTransform == null) return;
            
            // 计算鼠标移动方向（用于旋转效果）
            Vector3 mouseDelta = (Vector3)eventData.position - lastMousePosition;
            lastMousePosition = eventData.position;
            
            // 目标位置和旋转
            Vector3 targetPosition = eventData.position;
            float targetRotation = 0f;
            Vector3 targetScale = originalScale * dragScale;  // 默认拖拽大小
            
            // 根据鼠标移动方向添加旋转效果
            if (enableDragRotation && mouseDelta.magnitude > 0.1f)
            {
                targetRotation = Mathf.Clamp(mouseDelta.x * 0.3f, -rotationAmount, rotationAmount);
            }
            
            // 确保有时间轴引用
            if (cachedPlayerTimeline == null)
            {
                CacheTimelineReference();
            }
            
            // 检测时间轴吸附
            if (cachedPlayerTimeline != null && cachedPlayerTimeline.TimeSlots != null && cachedPlayerTimeline.TimeSlots.Count > 0)
            {
                // 查找最近的时间槽
                int closestSlot = -1;
                float minDistance = float.MaxValue;
                Vector3 closestSlotPosition = Vector3.zero;
                
                for (int i = 0; i < cachedPlayerTimeline.TimeSlots.Count; i++)
                {
                    TimeSlotUI slot = cachedPlayerTimeline.TimeSlots[i];
                    if (slot != null)
                    {
                        float distance = Vector2.Distance(eventData.position, slot.transform.position);
                        if (distance < minDistance)
                        {
                            minDistance = distance;
                            closestSlot = i;
                            closestSlotPosition = slot.transform.position;
                        }
                    }
                }
                
                // 判断是否在吸附范围内
                bool shouldSnap = minDistance <= timelineSnapDistance;
                
                if (shouldSnap)
                {
                    // ⭐ 进入吸附状态 - 只在状态改变时触发动画
                    if (!isNearTimeline)
                    {
                        isNearTimeline = true;
                        Debug.Log($"[CardView] 进入吸附！槽位: {closestSlot}, 距离: {minDistance:F1}");
                        
                        // 只触发一次缩放动画
                        AnimateScale(originalScale * timelineSnapScale, 0.2f);
                    }
                    
                    // ⭐ 槽位切换 - 减少反馈动画
                    if (hoveredTimeSlot != closestSlot)
                    {
                        hoveredTimeSlot = closestSlot;
                        // 移除Punch动画，避免卡顿
                    }
                    
                    // ⭐ 平滑吸附到目标位置（使用更快的插值）
                    targetPosition = Vector3.Lerp(
                        rectTransform.position, 
                        closestSlotPosition, 
                        Time.deltaTime * positionSmoothSpeed  // 基于时间的平滑
                    );
                    targetRotation = 0f;  // 吸附时不旋转
                    targetScale = originalScale * timelineSnapScale;  // 保持缩小状态
                }
                else
                {
                    // ⭐ 离开吸附状态 - 只在状态改变时触发动画
                    if (isNearTimeline)
                    {
                        isNearTimeline = false;
                        hoveredTimeSlot = -1;
                        Debug.Log($"[CardView] 离开吸附！距离: {minDistance:F1}");
                        
                        // 只触发一次恢复动画
                        AnimateScale(originalScale * dragScale, 0.15f);
                    }
                }
            }
            
            // ⭐ 直接设置位置，跟随鼠标（不用Lerp，保证跟手）
            rectTransform.position = targetPosition;
            
            // ⭐ 平滑应用缩放（不用动画，直接Lerp更新）
            if (!isNearTimeline || Vector3.Distance(transform.localScale, targetScale) > 0.01f)
            {
                transform.localScale = Vector3.Lerp(
                    transform.localScale, 
                    targetScale, 
                    Time.deltaTime * 15f  // 快速但平滑的缩放
                );
            }
            
            // ⭐ 平滑应用旋转
            if (enableDragRotation)
            {
                float currentZ = transform.eulerAngles.z;
                if (currentZ > 180) currentZ -= 360;
                float newZ = Mathf.Lerp(currentZ, targetRotation, Time.deltaTime * 10f);
                transform.rotation = Quaternion.Euler(0, 0, newZ);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
            int finalHoveredSlot = hoveredTimeSlot;
            
            Debug.Log($"[CardView] 🏁 结束拖拽 - 卡牌: {card?.CardName}, 最终悬停槽位: {finalHoveredSlot}");
            
            // 重置状态
            isNearTimeline = false;
            hoveredTimeSlot = -1;
            
            // ⭐ 立即杀死拖拽过程中的所有动画
            KillAllTweens();
            
            // ⭐ 快速恢复缩放和旋转
            AnimateScale(originalScale, 0.2f);
            AnimateRotation(0f, 0.15f);
            
            // 使用缓存的时间轴引用
            TimelineView timeline = cachedPlayerTimeline;
            if (timeline == null)
            {
                timeline = GetPlayerTimelineView();
            }
            
            bool isOverTimeline = timeline != null && timeline.IsPointerOverTimeline(eventData.position);
            int timeSlot = isOverTimeline ? timeline.GetTimeSlotAtPosition(eventData.position) : -1;
            
            // 如果没有检测到槽位，但我们有悬停记录，使用悬停的槽位
            if (timeSlot < 0 && finalHoveredSlot >= 0)
            {
                timeSlot = finalHoveredSlot;
                isOverTimeline = true;
                Debug.Log($"[CardView] 📍 使用吸附槽位: {timeSlot}");
            }
            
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
                        // ⚠️ 移动到新时间槽（需要先检查目标是否可用，再移除原位置）
                        Debug.Log($"[CardView] 尝试移动到新时间槽: {timeSlot}");
                        
                        var gameManager = FindObjectOfType<GameManager>();
                        if (gameManager != null)
                        {
                            // ⭐ 1. 先检查目标位置是否可以放置（不实际放置）
                            int executionTime = card.GetExecSpellCount();
                            bool canMove = true;
                            
                            // UI层预检查
                            if (gameManager.PlayerTimelineView != null)
                            {
                                for (int i = timeSlot; i < timeSlot + executionTime && i < gameManager.PlayerTimelineView.TimeSlots.Count; i++)
                                {
                                    var slot = gameManager.PlayerTimelineView.GetTimeSlot(i);
                                    // 跳过自己当前占用的槽位
                                    bool isOwnSlot = (i >= timeSlotIndex && i < timeSlotIndex + executionTime);
                                    
                                    if (!isOwnSlot && slot != null && slot.IsOccupied)
                                    {
                                        Debug.LogWarning($"[CardView] ⚠️ 移动失败: 目标槽位 {i} 已被其他卡牌占用！");
                                        canMove = false;
                                        break;
                                    }
                                }
                            }
                            
                            if (canMove)
                            {
                                // ⭐ 2. 可以移动，先从原位置移除
                                int oldSlotIndex = timeSlotIndex;
                                
                                // ⭐⭐ 先从核心API移除
                                bool coreRemoved = gameManager.BattleSystem.CurrentTimeline.RemoveFromTimeline(card);
                                
                                if (coreRemoved)
                                {
                                    Debug.Log($"[CardView] ✅ 从核心API移除成功");
                                    
                                    // 从UI移除
                                    timeline.RemoveCardFromSlot(oldSlotIndex);
                                    
                                    // ⭐ 3. 尝试放置到新位置（这会调用核心API）
                                    bool placed = OnCardPlayedToTimeline(timeSlot);
                                    
                                    if (!placed)
                                    {
                                        // ⭐⭐ 如果放置失败，需要恢复到原位置！
                                        Debug.LogError($"[CardView] ❌ 放置到新槽位 {timeSlot} 失败！尝试恢复到原槽位 {oldSlotIndex}");
                                        
                                        // 重新添加到核心API
                                        bool restored = gameManager.BattleSystem.CurrentTimeline.AddCardToTimeline(card, oldSlotIndex);
                                        
                                        if (restored)
                                        {
                                            Debug.Log($"[CardView] ✅ 成功恢复到原槽位 {oldSlotIndex}");
                                            // 恢复UI
                                            timeline.AttachCardToSlot(oldSlotIndex, this);
                                            timeSlotIndex = oldSlotIndex;  // 确保索引正确
                                        }
                                        else
                                        {
                                            Debug.LogError($"[CardView] ❌❌ 无法恢复到原槽位！卡牌状态异常！");
                                            // 最坏情况：返回手牌
                                            timeSlotIndex = -1;
                                            gameManager.PlayerCardSystem.Hand.Add(card);
                                        }
                                    }
                                }
                                else
                                {
                                    Debug.LogError($"[CardView] ❌ 从核心API移除失败！恢复原位置");
                                    // 恢复到原位置
                                    timeline.AttachCardToSlot(oldSlotIndex, this);
                                }
                            }
                            else
                            {
                                // ⭐ 4. 无法移动，播放失败动画并保持在原位置
                                Debug.LogWarning($"[CardView] ❌ 无法移动到槽位 {timeSlot}，保持在原位置 {timeSlotIndex}");
                                PlayPlacementFailedAnimation();
                                
                                // 恢复到原位置的UI
                                timeline.AttachCardToSlot(timeSlotIndex, this);
                            }
                        }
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
                    // ⭐ 从手牌出牌到时间轴 - 会调用核心API
                    Debug.Log($"[CardView] 从手牌出牌到时间轴: {timeSlot}");
                    OnCardPlayedToTimeline(timeSlot);
                }
            }
            else
            {
                // 拖拽到非时间轴区域
                if (timeSlotIndex >= 0)
                {
                    // ⭐ 如果卡牌在时间轴上，取下卡牌返回手牌
                    var gameManager = FindObjectOfType<GameManager>();
                    var battleUI = FindObjectOfType<BattleUIManager>();
                    
                    if (gameManager != null && battleUI != null)
                    {
                        Debug.Log($"[CardView] 📤 从时间轴取下卡牌: {card.CardName} (ID: {card.CardId})，槽位: {timeSlotIndex}");
                        
                        // ⭐⭐ 使用核心API从时间轴移除
                        bool removed = gameManager.BattleSystem.CurrentTimeline.RemoveFromTimeline(card);
                        
                        if (removed)
                        {
                            Debug.Log($"[CardView] ✅ 成功从核心API移除卡牌");
                            
                            // 播放移除动画
                            PlayRemoveFromSlotAnimation(() =>
                            {
                                // 动画完成后的回调
                                Debug.Log($"[CardView] 🎬 移除动画完成，更新UI");
                                
                                // ⭐ 将卡牌返回手牌列表
                                gameManager.PlayerCardSystem.Hand.Add(card);
                                
                                // UI更新 - 更新玩家时间轴
                                if (gameManager.PlayerTimelineView != null)
                                {
                                    gameManager.PlayerTimelineView.RemoveCardFromSlot(timeSlotIndex);
                                }
                                
                                // 同步敌人时间轴
                                if (gameManager.EnemyTimelineView != null)
                                {
                                    gameManager.EnemyTimelineView.UpdateUI();
                                }
                                
                                // 记录日志
                                battleUI.Log($"取下卡牌: {card.CardName}");
                                
                                // 重置时间槽索引
                                timeSlotIndex = -1;
                                
                                // 销毁此UI并更新手牌UI
                                Destroy(gameObject);
                                battleUI.UpdateHandCards(gameManager.PlayerCardSystem.Hand);
                            });
                        }
                        else
                        {
                            Debug.LogError($"[CardView] ❌ 无法从时间轴移除卡牌: {card.CardName}");
                            
                            // 播放失败动画
                            PlayPlacementFailedAnimation();
                        }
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
                // DOTween动画：悬停放大 + 轻微上浮
                AnimateScale(originalScale * hoverScale, hoverDuration);
                transform.DOLocalMoveY(transform.localPosition.y + 10f, hoverDuration).SetEase(Ease.OutQuad);
                
                // 添加轻微的脉冲效果
                var pulseSequence = DOTween.Sequence();
                pulseSequence.Append(transform.DOPunchScale(Vector3.one * 0.05f, 0.3f, 3, 0.5f));
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!isDragging)
            {
                // DOTween动画：恢复原始大小和位置
                AnimateScale(originalScale, hoverDuration);
                transform.DOLocalMoveY(transform.localPosition.y - 10f, hoverDuration).SetEase(Ease.OutQuad);
            }
        }

        private bool OnCardPlayedToTimeline(int timeSlot)
        {
            var gameManager = FindObjectOfType<GameManager>();
            
            if (gameManager == null || card == null)
            {
                Debug.LogError("[CardView] GameManager或Card为空！");
                return false;
            }
            
            Debug.Log($"[CardView] 🎯 准备放置卡牌: {card.CardName} (ID: {card.CardId})，目标槽位: {timeSlot}");
            Debug.Log($"[CardView] Card对象引用: {card.GetHashCode()}");
            
            // 📊 显示卡牌的执行时间
            int executionTime = card.GetExecSpellCount();
            Debug.Log($"[CardView] 卡牌执行时间: {executionTime}，将占用槽位: {timeSlot} 到 {timeSlot + executionTime - 1}");
            
            // ⭐ 1. 先检查UI层是否有槽位被占用
            if (gameManager.PlayerTimelineView != null)
            {
                bool hasOccupiedSlot = false;
                
                Debug.Log($"[CardView] 🔍 UI层预检查: 检查槽位 {timeSlot} 到 {timeSlot + executionTime - 1}");
                
                for (int i = timeSlot; i < timeSlot + executionTime && i < gameManager.PlayerTimelineView.TimeSlots.Count; i++)
                {
                    var slot = gameManager.PlayerTimelineView.GetTimeSlot(i);
                    Debug.Log($"[CardView]   - 槽位 {i}: IsOccupied={slot?.IsOccupied ?? false}, HasCard={slot?.HasCard ?? false}");
                    
                    if (slot != null && slot.IsOccupied)
                    {
                        Debug.LogWarning($"[CardView] ⚠️ UI层检测: 时间槽 {i} 已被占用！");
                        hasOccupiedSlot = true;
                        break;
                    }
                }
                
                if (hasOccupiedSlot)
                {
                    Debug.LogWarning($"[CardView] ❌ 放置失败: 目标槽位已被占用（UI层检查）");
                    PlayPlacementFailedAnimation();
                    
                    // 返回原位置
                    var returnSequence = DOTween.Sequence();
                    returnSequence.AppendInterval(0.3f);
                    returnSequence.Append(transform.DOMove(originalPosition, 0.3f).SetEase(Ease.OutBack));
                    returnSequence.Join(transform.DOScale(originalScale, 0.3f));
                    returnSequence.OnComplete(() =>
                    {
                        transform.SetParent(originalParent, true);
                        canvasGroup.blocksRaycasts = true;
                    });
                    return false;  // ⭐ 返回false表示失败
                }
            }
            
            // ⭐ 2. 使用核心API检查是否可以放置
            bool canPlace = gameManager.BattleSystem.CurrentTimeline.AddCardToTimeline(card, timeSlot);
            
            if (canPlace)
            {
                Debug.Log($"[CardView] ✅ 卡牌 {card.CardName} 成功放置到时间槽 {timeSlot}（核心API已同步）");
                
                // 从手牌移除
                gameManager.PlayerCardSystem.Hand.Remove(card);
                
                // 播放放置成功动画序列
                var placementSequence = DOTween.Sequence();
                
                // 1. 先震动一下表示确认
                placementSequence.Append(transform.DOPunchScale(Vector3.one * 0.3f, 0.3f, 8, 0.8f));
                
                // 2. 闪烁效果
                if (canvasGroup != null)
                {
                    placementSequence.Join(canvasGroup.DOFade(0.3f, 0.15f).SetLoops(2, LoopType.Yoyo));
                }
                
                // 3. 完成后更新UI
                placementSequence.OnComplete(() =>
                {
                    // ⭐ UI更新 - 玩家时间轴（这会将卡牌移动到槽位、缩小、并标记槽位占用）
                    if (gameManager.PlayerTimelineView != null)
                    {
                        gameManager.PlayerTimelineView.AttachCardToSlot(timeSlot, this);
                        
                        // 播放飞入动画 + 缩小动画
                        PlayAttachToSlotAnimation();
                    }
                    
                    // 同步敌人时间轴
                    if (gameManager.EnemyTimelineView != null)
                    {
                        gameManager.EnemyTimelineView.UpdateUI();
                    }
                    
                    timeSlotIndex = timeSlot;
                    
                    // 记录日志
                    var battleUI = FindObjectOfType<BattleUIManager>();
                    if (battleUI != null)
                    {
                        battleUI.Log($"放置卡牌: {card.CardName} 到时间 {timeSlot}");
                    }
                });
                
                return true;  // ⭐ 返回true表示成功
            }
            else
            {
                Debug.LogWarning($"[CardView] ❌ 卡牌 {card.CardName} 无法放置到时间槽 {timeSlot}（核心API拒绝：位置被占用或超出范围）");
                
                // 播放失败动画
                PlayPlacementFailedAnimation();
                
                // 返回原位置
                var returnSequence = DOTween.Sequence();
                returnSequence.AppendInterval(0.3f); // 等待失败动画
                returnSequence.Append(transform.DOMove(originalPosition, 0.3f).SetEase(Ease.OutBack));
                returnSequence.Join(transform.DOScale(originalScale, 0.3f));
                returnSequence.OnComplete(() =>
                {
                    transform.SetParent(originalParent, true);
                    canvasGroup.blocksRaycasts = true;
                });
                
                return false;  // ⭐ 返回false表示失败
            }
        }
        
        /// <summary>
        /// 播放卡牌挂载到槽位的动画
        /// </summary>
        private void PlayAttachToSlotAnimation()
        {
            // 杀死现有动画
            KillAllTweens();
            
            var attachSequence = DOTween.Sequence();
            
            // 1. 缩小到0.5倍（更小的尺寸）
            attachSequence.Append(transform.DOScale(originalScale * 0.5f, 0.4f).SetEase(Ease.OutBack));
            
            // 2. 轻微弹跳
            attachSequence.Append(transform.DOPunchScale(Vector3.one * 0.05f, 0.2f, 5, 0.3f));
            
            // 3. 发光效果（透明度脉冲）
            if (canvasGroup != null)
            {
                attachSequence.Join(canvasGroup.DOFade(1f, 0.2f));
            }
            
            Debug.Log($"[CardView] 🎬 播放挂载动画 - 缩放到0.5倍");
        }
        
        /// <summary>
        /// 播放放置失败动画（摇晃 + 红色闪烁）
        /// </summary>
        private void PlayPlacementFailedAnimation()
        {
            var failSequence = DOTween.Sequence();
            
            // 1. 摇晃
            failSequence.Append(transform.DOShakePosition(0.3f, 20f, 20, 90f, false, true));
            failSequence.Join(transform.DOShakeRotation(0.3f, 10f, 10, 90f));
            
            // 2. 红色闪烁（如果有Image组件）
            if (cardImage != null)
            {
                var originalColor = cardImage.color;
                failSequence.Join(cardImage.DOColor(Color.red, 0.1f).SetLoops(3, LoopType.Yoyo)
                    .OnComplete(() => cardImage.color = originalColor));
            }
            
            Debug.Log($"[CardView] ❌ 播放放置失败动画");
        }
        
        /// <summary>
        /// 播放从槽位移除的动画
        /// </summary>
        public void PlayRemoveFromSlotAnimation(System.Action onComplete = null)
        {
            Debug.Log($"[CardView] 🎬 播放移除动画");
            
            var removeSequence = DOTween.Sequence();
            
            // 1. 放大并上浮（无旋转）
            removeSequence.Append(transform.DOScale(originalScale, 0.3f).SetEase(Ease.OutBack));
            removeSequence.Join(transform.DOLocalMoveY(transform.localPosition.y + 20f, 0.3f));
            
            // 2. 透明度变化
            if (canvasGroup != null)
            {
                removeSequence.Join(canvasGroup.DOFade(0.8f, 0.2f));
            }
            
            // 3. 完成回调
            removeSequence.OnComplete(() =>
            {
                onComplete?.Invoke();
            });
        }

        /// <summary>
        /// 获取玩家时间轴视图（只有玩家时间轴可以交互）
        /// </summary>
        private TimelineView GetPlayerTimelineView()
        {
            // 优先使用缓存
            if (cachedPlayerTimeline != null)
                return cachedPlayerTimeline;
            
            // 缓存失效，重新查找
            CacheTimelineReference();
            
            return cachedPlayerTimeline;
        }
    }
}
