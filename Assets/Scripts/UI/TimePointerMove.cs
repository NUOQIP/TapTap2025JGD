using CardCore;
using CardCore.BattleSystem;
using CardCore.UI;
using DG.Tweening;
using UnityEngine;

namespace UI
{
    /// <summary>
    /// 时间指针移动控制器
    /// 每隔N帧检测Timeline的CurrentTime，并根据时间变化触发移动动画
    /// </summary>
    public class TimePointerMove : MonoBehaviour
    {
        [Header("References")] [SerializeField]
        private RectTransform pointerTransform; // 指针的RectTransform

        [SerializeField] private TimelineView targetTimelineView; // 目标时间轴视图

        [Header("Settings")] [SerializeField] private int checkInterval = 10; // 每隔多少帧检查一次
        [SerializeField] private float moveDuration = 0.5f; // 移动动画时长
        [SerializeField] private Ease moveEase = Ease.OutQuad; // 移动缓动类型
        [SerializeField] private float pixelsPerTimeUnit = 100f; // 每个时间单位移动的像素数
        [SerializeField] private Vector3 initialPosition; // 初始位置（时间0的位置）
        
        private Timeline timeline;  // 当前监听的Timeline
        private int lastCheckedTime = -1;  // 上次检查的时间
        private int frameCounter = 0;  // 帧计数器
        private Tweener currentMoveTweener;  // 当前移动动画
        private bool hasTriedInitialize = false;  // 是否已尝试初始化（避免重复错误日志）
        private GameManager cachedGameManager;  // 缓存的GameManager引用
        private bool hasRecordedInitialPosition = false;  // 是否已记录初始位置

        private void Awake()
        {
            // 如果没有设置指针Transform，使用自己
            if (pointerTransform == null)
            {
                pointerTransform = GetComponent<RectTransform>();
            }
            
            // 记录初始位置（时间0的位置）
            if (pointerTransform != null && !hasRecordedInitialPosition)
            {
                initialPosition = pointerTransform.position;
                hasRecordedInitialPosition = true;
            }

            // 尝试自动查找TimelineView
            if (targetTimelineView == null)
            {
                targetTimelineView = GetComponentInParent<TimelineView>();
            }
        }

        private void Start()
        {
            // 缓存GameManager引用
            cachedGameManager = FindObjectOfType<GameManager>();
            
            // 延迟初始化，等待GameManager准备好
            TryInitializeTimeline();
        }

        private void Update()
        {
            // 如果Timeline为null，尝试重新初始化（只在前几帧尝试）
            if (timeline == null && Time.frameCount < 300)
            {
                if (!hasTriedInitialize || Time.frameCount % 60 == 0)
                {
                    TryInitializeTimeline();
                    hasTriedInitialize = true;
                }

                return;
            }

            if (timeline == null || targetTimelineView == null)
            {
                return;
            }

            // 每隔checkInterval帧检查一次
            frameCounter++;
            if (frameCounter >= checkInterval)
            {
                frameCounter = 0;
                CheckAndUpdatePosition();
            }
        }

        /// <summary>
        /// 尝试初始化Timeline引用
        /// </summary>
        private void TryInitializeTimeline()
        {
            // 使用缓存的GameManager
            if (cachedGameManager == null)
            {
                cachedGameManager = FindObjectOfType<GameManager>();
            }
            
            if (cachedGameManager == null || cachedGameManager.BattleSystem == null)
            {
                return;
            }

            // 根据targetTimelineView的类型选择对应的Timeline
            if (targetTimelineView != null)
            {
                if (targetTimelineView.Type == TimelineType.Player)
                {
                    timeline = cachedGameManager.BattleSystem.PlayerTimeline;
                }
                else
                {
                    timeline = cachedGameManager.BattleSystem.EnemyTimeline;
                }
            }
            else
            {
                // 默认使用玩家时间轴
                timeline = cachedGameManager.BattleSystem.PlayerTimeline;
            }

            // 初始化到时间0的位置
            if (timeline != null)
            {
                lastCheckedTime = timeline.CurrentTime;
                MoveToTimeSlot(lastCheckedTime, immediate: true);
            }
        }


        /// <summary>
        /// 检查当前时间并更新位置
        /// </summary>
        private void CheckAndUpdatePosition()
        {
            // 每次检查都刷新Timeline引用（防止回合重置后引用失效）
            RefreshTimelineReference();
            
            if (timeline == null)
            {
                return;
            }
            
            int currentTime = timeline.CurrentTime;

            // 只有当时间发生变化时才移动
            if (currentTime != lastCheckedTime)
            {
                Debug.Log(currentTime);
                // 如果当前时间小于上次检查时间，说明时间轴重置了（新回合）
                if (currentTime < lastCheckedTime)
                {
                    // 立即重置到时间0
                    lastCheckedTime = 0;
                    MoveToTimeSlot(0, immediate: true);
                }
                else
                {
                    // 正常时间推进，平滑移动
                    lastCheckedTime = currentTime;
                    MoveToTimeSlot(currentTime, immediate: false);
                }
            }
        }
        
        /// <summary>
        /// 刷新Timeline引用（每次检查时调用）
        /// </summary>
        private void RefreshTimelineReference()
        {
            if (cachedGameManager == null)
            {
                cachedGameManager = FindObjectOfType<GameManager>();
            }
            
            if (cachedGameManager == null || cachedGameManager.BattleSystem == null)
            {
                return;
            }
            
            // 重新获取Timeline引用
            if (targetTimelineView != null)
            {
                if (targetTimelineView.Type == TimelineType.Player)
                {
                    timeline = cachedGameManager.BattleSystem.PlayerTimeline;
                }
                else
                {
                    timeline = cachedGameManager.BattleSystem.EnemyTimeline;
                }
            }
            else
            {
                timeline = cachedGameManager.BattleSystem.PlayerTimeline;
            }
        }

        /// <summary>
        /// 移动到指定时间点
        /// </summary>
        /// <param name="timeSlot">目标时间点</param>
        /// <param name="immediate">是否立即移动（无动画）</param>
        private void MoveToTimeSlot(int timeSlot, bool immediate = false)
        {
            if (pointerTransform == null)
            {
                return;
            }
            
            // 确保有初始位置记录
            if (!hasRecordedInitialPosition)
            {
                initialPosition = pointerTransform.position;
                hasRecordedInitialPosition = true;
            }

            // 计算目标位置：初始位置 + (时间 * 每单位像素数) 向右移动
            Vector3 targetPosition = initialPosition + new Vector3(timeSlot * pixelsPerTimeUnit, 0, 0);

            // 杀死当前动画
            currentMoveTweener?.Kill();

            if (immediate)
            {
                // 立即移动（无动画）
                pointerTransform.position = targetPosition;
            }
            else
            {
                // 平滑移动（DOTween动画）
                currentMoveTweener = pointerTransform.DOMove(targetPosition, moveDuration)
                    .SetEase(moveEase);
            }
        }

        /// <summary>
        /// 手动设置Timeline（可选）
        /// </summary>
        public void SetTimeline(Timeline newTimeline)
        {
            timeline = newTimeline;
            lastCheckedTime = timeline?.CurrentTime ?? -1;

            if (timeline != null)
            {
                MoveToTimeSlot(lastCheckedTime, immediate: true);
            }
        }

        /// <summary>
        /// 手动设置TimelineView（可选）
        /// </summary>
        public void SetTimelineView(TimelineView view)
        {
            targetTimelineView = view;
        }

        /// <summary>
        /// 强制刷新位置（立即移动到当前时间）
        /// </summary>
        public void ForceRefresh()
        {
            if (timeline != null)
            {
                lastCheckedTime = timeline.CurrentTime;
                MoveToTimeSlot(lastCheckedTime, immediate: true);
            }
        }
        
        /// <summary>
        /// 手动设置初始位置（时间0的位置）
        /// </summary>
        public void SetInitialPosition(Vector3 position)
        {
            initialPosition = position;
            hasRecordedInitialPosition = true;
            
            // 立即移动到当前时间
            if (timeline != null)
            {
                MoveToTimeSlot(timeline.CurrentTime, immediate: true);
            }
        }

        private void OnDestroy()
        {
            // 清理动画
            currentMoveTweener?.Kill();
        }
    }
}