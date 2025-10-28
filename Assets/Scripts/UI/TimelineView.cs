using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using CardCore.BattleSystem;
using UI;

namespace CardCore.UI
{
    /// <summary>
    /// 时间轴类型
    /// </summary>
    public enum TimelineType
    {
        Player,  // 玩家时间轴（可交互）
        Enemy    // 敌人时间轴（不可交互）
    }

    /// <summary>
    /// 时间轴视图 - 可视化时间轴和卡牌放置
    /// </summary>
    public class TimelineView : MonoBehaviour
    {
        [Header("Timeline Settings")]
        [SerializeField] private Transform timelineContainer;
        [SerializeField] private TimelineType timelineType = TimelineType.Player;

        [Header("Visual")]
        [SerializeField] private Color emptySlotColor = Color.gray;
        [SerializeField] private Color playerSlotColor = Color.blue;
        [SerializeField] private Color enemySlotColor = Color.red;
        [SerializeField] private Color conflictSlotColor = Color.yellow;

        private List<TimeSlotUI> timeSlots = new List<TimeSlotUI>();
        private Timeline timeline;
        private RectTransform rectTransform;

        public TimelineType Type => timelineType;
        public List<TimeSlotUI> TimeSlots => timeSlots;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            InitializeTimeSlots();
        }

        private void InitializeTimeSlots()
        {
            timeSlots.Clear();
            
            if (timelineContainer == null)
            {
                Debug.LogError("[TimelineView] timelineContainer未设置！请在Inspector中设置TimelineContainer字段。");
                return;
            }
            
            // 从TimelineContainer中获取所有TimeSlotUI组件
            var existingSlots = timelineContainer.GetComponentsInChildren<TimeSlotUI>();
            
            if (existingSlots.Length == 0)
            {
                Debug.LogWarning("[TimelineView] TimelineContainer中没有找到TimeSlotUI组件。请确保每个TimeSlot对象都有TimeSlotUI脚本。");
                return;
            }
            
            Debug.Log($"[TimelineView] 找到 {existingSlots.Length} 个TimeSlot");
            
            foreach (var slot in existingSlots)
            {
                timeSlots.Add(slot);
            }
            
            // 按照名字排序，确保顺序正确（TimeSlot 0, TimeSlot 1, ...）
            timeSlots.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.Ordinal));
            
            // 重新初始化每个槽位的索引
            for (int i = 0; i < timeSlots.Count; i++)
            {
                timeSlots[i].Initialize(i);
            }
            
            Debug.Log($"[TimelineView] TimeSlots初始化完成，共 {timeSlots.Count} 个");
        }

        public void SetTimeline(Timeline timelineData)
        {
            timeline = timelineData;
            UpdateUI();
        }

        public void UpdateUI()
        {
            if (timeline == null) return;
            foreach (var slot in timeSlots)
            {
                slot.SetEmpty();
            }
            // TODO: 根据timeline数据更新UI
        }

        public bool IsPointerOverTimeline(Vector2 screenPosition)
        {
            // 只有玩家时间轴才能交互
            if (timelineType != TimelineType.Player)
            {
                return false;
            }

            // 获取Canvas的相机（如果有）
            Canvas canvas = GetComponentInParent<Canvas>();
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            
            bool result = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPosition, cam);
            Debug.Log($"[TimelineView-{timelineType}] IsPointerOverTimeline: {result}, Position: {screenPosition}");
            return result;
        }

        /// <summary>
        /// 获取指定索引的时间槽UI
        /// </summary>
        public TimeSlotUI GetTimeSlot(int index)
        {
            if (index < 0 || index >= timeSlots.Count)
                return null;
            return timeSlots[index];
        }

        public int GetTimeSlotAtPosition(Vector2 screenPosition)
        {
            // 获取Canvas的相机（如果有）
            Canvas canvas = GetComponentInParent<Canvas>();
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            
            for (int i = 0; i < timeSlots.Count; i++)
            {
                var slotRect = timeSlots[i].GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(slotRect, screenPosition, cam))
                {
                    Debug.Log($"[TimelineView] 找到时间槽: {i}, Position: {screenPosition}");
                    return i;
                }
            }
            Debug.Log($"[TimelineView] 未找到时间槽, Position: {screenPosition}, TimeSlots Count: {timeSlots.Count}");
            return -1;
        }

        public void HighlightSlot(int timeSlot, bool isPlayer, bool hasConflict = false)
        {
            if (timeSlot < 0 || timeSlot >= timeSlots.Count) return;
            Color color = hasConflict ? conflictSlotColor : (isPlayer ? playerSlotColor : enemySlotColor);
            timeSlots[timeSlot].SetOccupied(color);
        }

        /// <summary>
        /// 将卡牌UI挂载到指定时间槽，并根据卡牌执行时间占用多个槽位
        /// </summary>
        public void AttachCardToSlot(int startTimeSlot, CardView cardView)
        {
            if (startTimeSlot < 0 || startTimeSlot >= timeSlots.Count)
            {
                Debug.LogError($"[TimelineView] ❌ 无效的时间槽索引: {startTimeSlot}");
                return;
            }
            
            if (cardView == null || cardView.Card == null)
            {
                Debug.LogError($"[TimelineView] ❌ CardView或Card为空！");
                return;
            }
            
            // 获取卡牌的执行时间长度
            int executionTime = cardView.Card.GetExecSpellCount();
            
            Debug.Log($"[TimelineView] 🎯 开始挂载卡牌 {cardView.Card.CardName}");
            Debug.Log($"[TimelineView]   - 执行时间: {executionTime}");
            Debug.Log($"[TimelineView]   - 起始槽位: {startTimeSlot}");
            Debug.Log($"[TimelineView]   - 占用槽位: {startTimeSlot} 到 {startTimeSlot + executionTime - 1}");
            
            // ⭐ 1. 先检查所有槽位是否已被占用
            for (int i = startTimeSlot; i < startTimeSlot + executionTime && i < timeSlots.Count; i++)
            {
                if (timeSlots[i].IsOccupied)
                {
                    Debug.LogError($"[TimelineView] ❌ 时间槽 {i} 已被占用，无法挂载卡牌！");
                    return;
                }
            }
            
            // ⭐ 2. 只在起始槽位显示卡牌UI
            timeSlots[startTimeSlot].AttachCard(cardView);
            
            // ⭐ 3. 将所有占用的时间槽标记为已占用（带动画）
            Color occupiedColor = timelineType == TimelineType.Player ? playerSlotColor : enemySlotColor;
            
            for (int i = startTimeSlot; i < startTimeSlot + executionTime && i < timeSlots.Count; i++)
            {
                // 标记为已占用
                timeSlots[i].SetOccupied(occupiedColor, isOccupied: true);
                
                // 播放占用动画（延迟播放，形成波浪效果）
                float delay = (i - startTimeSlot) * 0.05f;
                StartCoroutine(PlaySlotOccupiedAnimation(i, delay));
            }
            
            Debug.Log($"[TimelineView] ✅ 卡牌 {cardView.Card.CardName} 已成功挂载到时间轴");
        }
        
        /// <summary>
        /// 播放槽位被占用的动画
        /// </summary>
        private System.Collections.IEnumerator PlaySlotOccupiedAnimation(int slotIndex, float delay)
        {
            if (delay > 0)
                yield return new UnityEngine.WaitForSeconds(delay);
            
            if (slotIndex >= 0 && slotIndex < timeSlots.Count)
            {
                var animator = timeSlots[slotIndex].GetComponent<TimeSlotAnimator>();
                if (animator != null)
                {
                    animator.PlayHighlight();
                }
            }
        }

        /// <summary>
        /// 从指定时间槽移除卡牌，并清除所有被占用的槽位
        /// </summary>
        public void RemoveCardFromSlot(int startTimeSlot)
        {
            if (startTimeSlot < 0 || startTimeSlot >= timeSlots.Count)
            {
                Debug.LogError($"[TimelineView] ❌ 无效的时间槽索引: {startTimeSlot}");
                return;
            }
            
            // 获取该槽位上的卡牌
            var cardView = timeSlots[startTimeSlot].AttachedCard;
            if (cardView != null && cardView.Card != null)
            {
                int executionTime = cardView.Card.GetExecSpellCount();
                
                Debug.Log($"[TimelineView] 🔓 开始移除卡牌 {cardView.Card.CardName}");
                Debug.Log($"[TimelineView]   - 起始槽位: {startTimeSlot}");
                Debug.Log($"[TimelineView]   - 释放槽位: {startTimeSlot} 到 {startTimeSlot + executionTime - 1}");
                
                // 清除卡牌UI
                timeSlots[startTimeSlot].RemoveCard();
                
                // 清除所有占用的时间槽（带动画）
                for (int i = startTimeSlot; i < startTimeSlot + executionTime && i < timeSlots.Count; i++)
                {
                    timeSlots[i].SetOccupied(emptySlotColor, isOccupied: false);
                    
                    // 播放释放动画
                    var animator = timeSlots[i].GetComponent<TimeSlotAnimator>();
                    if (animator != null)
                    {
                        animator.PlayUnhighlight();
                    }
                }
                
                Debug.Log($"[TimelineView] ✅ 卡牌已移除，时间槽 {startTimeSlot} 到 {startTimeSlot + executionTime - 1} 已释放");
            }
            else
            {
                // 如果没有卡牌信息，只清空当前槽位
                Debug.LogWarning($"[TimelineView] ⚠️ 时间槽 {startTimeSlot} 没有卡牌，只清空当前槽位");
                timeSlots[startTimeSlot].RemoveCard();
                timeSlots[startTimeSlot].SetOccupied(emptySlotColor, isOccupied: false);
            }
        }

        /// <summary>
        /// 清空所有时间槽
        /// </summary>
        public void ClearAllSlots()
        {
            foreach (var slot in timeSlots)
            {
                slot.RemoveCard();
                slot.SetOccupied(emptySlotColor, isOccupied: false);  // ⭐ 正确清除占用状态
            }
            Debug.Log("[TimelineView] 所有时间槽已清空");
        }
    }
}

