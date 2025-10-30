using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using CardCore.BattleSystem;
using UI;

namespace CardCore.UI
{
    public enum TimelineType { Player, Enemy }

    public class TimelineView : MonoBehaviour
    {
        [Header("Timeline Settings")]
        [SerializeField] private Transform timelineContainer;
        [SerializeField] private TimelineType timelineType = TimelineType.Player;

        [Header("Visual")]
        [SerializeField] private Color emptySlotColor = Color.gray;   // 普通（空槽）
        [SerializeField] private Color playerSlotColor = Color.blue;  // 占用高亮色（玩家）
        [SerializeField] private Color enemySlotColor = Color.red;    // 占用高亮色（敌人）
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
                Debug.LogError("[TimelineView] timelineContainer未设置！");
                return;
            }

            var existing = timelineContainer.GetComponentsInChildren<TimeSlotUI>();
            if (existing.Length == 0)
            {
                Debug.LogWarning("[TimelineView] 容器中没有 TimeSlotUI");
                return;
            }

            timeSlots.AddRange(existing);
            timeSlots.Sort((a, b) => string.Compare(a.name, b.name, System.StringComparison.Ordinal));

            for (int i = 0; i < timeSlots.Count; i++)
            {
                timeSlots[i].Initialize(i);
                var anim = timeSlots[i].GetComponent<TimeSlotAnimator>();
                if (anim != null) anim.SetBaseColor(emptySlotColor, applyImmediately: true);
                timeSlots[i].SetEmpty();
            }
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
                if (slot.IsOccupied)
                {
                    slot.GetComponent<TimeSlotAnimator>()?.SetBaseColor(playerSlotColor, applyImmediately: true);
                }
                else
                {
                    slot.GetComponent<TimeSlotAnimator>()?.SetBaseColor(emptySlotColor, applyImmediately: true);
                }
                
            }
        }

        public bool IsPointerOverTimeline(Vector2 screenPosition)
        {
            if (timelineType != TimelineType.Player) return false;
            Canvas canvas = GetComponentInParent<Canvas>();
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, screenPosition, cam);
        }

        public TimeSlotUI GetTimeSlot(int index) => (index < 0 || index >= timeSlots.Count) ? null : timeSlots[index];

        public int GetTimeSlotAtPosition(Vector2 screenPosition)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;

            for (int i = 0; i < timeSlots.Count; i++)
            {
                var slotRect = timeSlots[i].GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(slotRect, screenPosition, cam))
                    return i;
            }
            return -1;
        }

        /// <summary>临时高亮脉冲，不改变占用状态/最终颜色。</summary>
        public void HighlightSlot(int timeSlot, bool isPlayer, bool hasConflict = false)
        {
            if (timeSlot < 0 || timeSlot >= timeSlots.Count) return;

            Color pulse = hasConflict ? conflictSlotColor : (isPlayer ? playerSlotColor : enemySlotColor);

            var anim = timeSlots[timeSlot].GetComponent<TimeSlotAnimator>();
            if (anim != null)
            {
                anim.PlayHighlightTo(pulse);
            }
        }

        /// <summary>将卡牌挂到 startTimeSlot，按执行时长占用一段槽位，并设置为占用高亮色。</summary>
        public void AttachCardToSlot(int startTimeSlot, CardView cardView)
        {
            if (startTimeSlot < 0 || startTimeSlot >= timeSlots.Count) { Debug.LogError($"[TimelineView] 无效索引: {startTimeSlot}"); return; }
            if (cardView == null || cardView.Card == null) { Debug.LogError("[TimelineView] CardView/Card为空"); return; }

            int executionTime = cardView.Card.GetExecSpellCount();

            // 1) UI 层占用检查（避免覆盖他人）
            for (int i = startTimeSlot; i < startTimeSlot + executionTime && i < timeSlots.Count; i++)
            {
                if (timeSlots[i].IsOccupied)
                {
                    Debug.LogError($"[TimelineView] 时间槽 {i} 已被占用，无法挂载！");
                    return;
                }
            }

            // 2) 起始槽显示卡牌
            timeSlots[startTimeSlot].AttachCard(cardView);

            // 3) 占用整段（最终落点色 = 占用色）
            Color occupiedColor = timelineType == TimelineType.Player ? playerSlotColor : enemySlotColor;

            for (int i = startTimeSlot; i < startTimeSlot + executionTime && i < timeSlots.Count; i++)
            {
                timeSlots[i].SetOccupied(occupiedColor, isOccupied: true);
                var anim = timeSlots[i].GetComponent<TimeSlotAnimator>();
                if (anim != null) anim.SetBaseColor(occupiedColor, applyImmediately: true);

                // 4) 可选：波浪脉冲（回落到已设置好的 occupiedColor）
                float delay = (i - startTimeSlot) * 0.05f;
                StartCoroutine(PlaySlotOccupiedAnimation(i, delay, occupiedColor));
            }
        }

        private System.Collections.IEnumerator PlaySlotOccupiedAnimation(int slotIndex, float delay, Color pulseColor)
        {
            if (delay > 0) yield return new UnityEngine.WaitForSeconds(delay);
            if (slotIndex >= 0 && slotIndex < timeSlots.Count)
            {
                timeSlots[slotIndex].GetComponent<TimeSlotAnimator>()?.PlayHighlightTo(pulseColor);
            }
        }

        /// <summary>释放以 startTimeSlot 开始、按卡牌执行时长占用的全部槽位，恢复为空槽色。</summary>
        public void RemoveCardFromSlot(int startTimeSlot)
        {
            if (startTimeSlot < 0 || startTimeSlot >= timeSlots.Count) { Debug.LogError($"[TimelineView] 无效索引: {startTimeSlot}"); return; }

            var cardView = timeSlots[startTimeSlot].AttachedCard;
            if (cardView != null && cardView.Card != null)
            {
                int executionTime = cardView.Card.GetExecSpellCount();

                timeSlots[startTimeSlot].RemoveCard();

                for (int i = startTimeSlot; i < startTimeSlot + executionTime && i < timeSlots.Count; i++)
                {
                    timeSlots[i].SetOccupied(emptySlotColor, isOccupied: false);
                    var anim = timeSlots[i].GetComponent<TimeSlotAnimator>();
                    if (anim != null)
                    {
                        anim.SetBaseColor(emptySlotColor, applyImmediately: true);
                        anim.PlayCardRemoved();
                    }
                }
            }
            else
            {
                timeSlots[startTimeSlot].RemoveCard();
                timeSlots[startTimeSlot].SetOccupied(emptySlotColor, isOccupied: false);
                var anim = timeSlots[startTimeSlot].GetComponent<TimeSlotAnimator>();
                if (anim != null)
                {
                    anim.SetBaseColor(emptySlotColor, applyImmediately: true);
                    anim.PlayCardRemoved();
                }
            }
        }

        public void ClearAllSlots()
        {
            foreach (var slot in timeSlots)
            {
                slot.RemoveCard();
                slot.SetOccupied(emptySlotColor, isOccupied: false);
                var anim = slot.GetComponent<TimeSlotAnimator>();
                if (anim != null)
                {
                    anim.SetBaseColor(emptySlotColor, applyImmediately: true);
                    anim.PlayUnhighlight();
                }
            }
        }
    }
}
