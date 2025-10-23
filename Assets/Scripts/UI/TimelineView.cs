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
        [SerializeField] private int maxTimeSlots = 10;
        [SerializeField] private Transform timelineContainer;
        [SerializeField] private GameObject timeSlotPrefab;
        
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
            CreateTimeSlots();
        }

        public void SetTimeline(Timeline timelineData)
        {
            timeline = timelineData;
            UpdateUI();
        }

        private void CreateTimeSlots()
        {
            if (timelineContainer == null || timeSlotPrefab == null) return;
            
            for (int i = 0; i < maxTimeSlots; i++)
            {
                GameObject slotObj = Instantiate(timeSlotPrefab, timelineContainer);
                var slotUI = slotObj.GetComponent<TimeSlotUI>();
                if (slotUI == null)
                {
                    slotUI = slotObj.AddComponent<TimeSlotUI>();
                }
                slotUI.Initialize(i);
                timeSlots.Add(slotUI);
            }
        }

        public void UpdateUI()
        {
            if (timeline == null) return;
            
            // 重置所有槽位
            foreach (var slot in timeSlots)
            {
                slot.SetEmpty();
            }
            
            // TODO: 根据timeline数据更新UI
            // 这需要访问timeline的内部数据结构
        }

        public bool IsPointerOverTimeline(Vector2 screenPosition)
        {
            return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPosition);
        }

        public int GetTimeSlotAtPosition(Vector2 screenPosition)
        {
            for (int i = 0; i < timeSlots.Count; i++)
            {
                var slotRect = timeSlots[i].GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(slotRect, screenPosition))
                {
                    return i;
                }
            }
            return -1;
        }

        public void HighlightSlot(int timeSlot, bool isPlayer, bool hasConflict = false)
        {
            if (timeSlot < 0 || timeSlot >= timeSlots.Count) return;
            
            Color color = hasConflict ? conflictSlotColor : (isPlayer ? playerSlotColor : enemySlotColor);
            timeSlots[timeSlot].SetOccupied(color);
        }
    }

    /// <summary>
    /// 时间槽UI - 单个时间槽的可视化
    /// </summary>
    public class TimeSlotUI : MonoBehaviour
    {
        private Image image;
        private TextMeshProUGUI timeText;
        private int timeValue;

        public void Initialize(int time)
        {
            timeValue = time;
            image = GetComponent<Image>();
            timeText = GetComponentInChildren<TextMeshProUGUI>();
            
            if (timeText != null)
            {
                timeText.text = time.ToString();
            }
        }

        public void SetEmpty()
        {
            if (image != null)
            {
                image.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);
            }
        }

        public void SetOccupied(Color color)
        {
            if (image != null)
            {
                image.color = color;
            }
        }
    }
}
