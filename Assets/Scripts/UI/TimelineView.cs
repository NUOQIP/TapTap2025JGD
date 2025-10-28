using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using CardCore.BattleSystem;

namespace CardCore.UI
{
    /// <summary>
    /// 时间轴视图 - 可视化时间轴和卡牌放置
    /// </summary>
    public class TimelineView : MonoBehaviour
    {
        [Header("Timeline Settings")]
        [SerializeField] private Transform timelineContainer;

        [Header("Visual")]
        [SerializeField] private Color emptySlotColor = Color.gray;
        [SerializeField] private Color playerSlotColor = Color.blue;
        [SerializeField] private Color enemySlotColor = Color.red;
        [SerializeField] private Color conflictSlotColor = Color.yellow;

        private List<TimeSlotUI> timeSlots = new List<TimeSlotUI>();
        private Timeline timeline;
        private RectTransform rectTransform;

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
            // 获取Canvas的相机（如果有）
            Canvas canvas = GetComponentInParent<Canvas>();
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            
            bool result = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPosition, cam);
            Debug.Log($"[TimelineView] IsPointerOverTimeline: {result}, Position: {screenPosition}");
            return result;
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
        /// 将卡牌UI挂载到指定时间槽
        /// </summary>
        public void AttachCardToSlot(int timeSlot, CardView cardView)
        {
            if (timeSlot < 0 || timeSlot >= timeSlots.Count) return;
            timeSlots[timeSlot].AttachCard(cardView);
        }

        /// <summary>
        /// 从指定时间槽移除卡牌
        /// </summary>
        public void RemoveCardFromSlot(int timeSlot)
        {
            if (timeSlot < 0 || timeSlot >= timeSlots.Count) return;
            timeSlots[timeSlot].RemoveCard();
        }
    }
}

