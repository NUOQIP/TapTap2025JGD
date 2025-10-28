using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace CardCore.UI
{
    /// <summary>
    /// 时间槽动画控制器 - 使用DOTween为时间槽添加动画效果
    /// </summary>
    [RequireComponent(typeof(TimeSlotUI))]
    public class TimeSlotAnimator : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float highlightDuration = 0.3f;
        [SerializeField] private float pulseScale = 1.1f;
        [SerializeField] private float glowIntensity = 1.5f;
        [SerializeField] private Ease highlightEase = Ease.OutBack;
        
        [Header("Color Settings")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color highlightColor = new Color(1f, 1f, 0f, 1f);
        [SerializeField] private Color occupiedColor = new Color(1f, 0.5f, 0.5f, 1f);
        
        private TimeSlotUI timeSlotUI;
        private Image slotImage;
        private Vector3 originalScale;
        private Sequence currentSequence;
        
        private void Awake()
        {
            timeSlotUI = GetComponent<TimeSlotUI>();
            slotImage = GetComponent<Image>();
            originalScale = transform.localScale;
        }
        
        private void OnDestroy()
        {
            currentSequence?.Kill();
            transform.DOKill();
        }
        
        /// <summary>
        /// 播放高亮动画
        /// </summary>
        public void PlayHighlight()
        {
            currentSequence?.Kill();
            
            currentSequence = DOTween.Sequence();
            
            // 缩放动画
            currentSequence.Append(transform.DOScale(originalScale * pulseScale, highlightDuration)
                .SetEase(highlightEase));
            
            // 颜色动画
            if (slotImage != null)
            {
                currentSequence.Join(slotImage.DOColor(highlightColor, highlightDuration));
            }
            
            // 添加发光效果（通过脉冲）
            currentSequence.Append(transform.DOPunchScale(Vector3.one * 0.1f, 0.3f, 5, 0.5f));
        }
        
        /// <summary>
        /// 播放取消高亮动画
        /// </summary>
        public void PlayUnhighlight()
        {
            currentSequence?.Kill();
            
            currentSequence = DOTween.Sequence();
            
            // 恢复缩放
            currentSequence.Append(transform.DOScale(originalScale, highlightDuration)
                .SetEase(Ease.OutQuad));
            
            // 恢复颜色
            if (slotImage != null)
            {
                currentSequence.Join(slotImage.DOColor(normalColor, highlightDuration));
            }
        }
        
        /// <summary>
        /// 播放卡牌放置动画
        /// </summary>
        public void PlayCardPlaced()
        {
            currentSequence?.Kill();
            
            currentSequence = DOTween.Sequence();
            
            // 冲击效果
            currentSequence.Append(transform.DOPunchScale(Vector3.one * 0.3f, 0.5f, 8, 0.8f));
            currentSequence.Join(transform.DOShakeRotation(0.3f, 10f, 10, 90f));
            
            // 颜色变化
            if (slotImage != null)
            {
                currentSequence.Join(slotImage.DOColor(occupiedColor, 0.3f));
            }
        }
        
        /// <summary>
        /// 播放卡牌移除动画
        /// </summary>
        public void PlayCardRemoved()
        {
            currentSequence?.Kill();
            
            currentSequence = DOTween.Sequence();
            
            // 恢复动画
            currentSequence.Append(transform.DOScale(originalScale, 0.3f)
                .SetEase(Ease.OutElastic));
            
            if (slotImage != null)
            {
                currentSequence.Join(slotImage.DOColor(normalColor, 0.3f));
            }
        }
        
        /// <summary>
        /// 播放脉冲动画（用于吸引注意）
        /// </summary>
        public void PlayPulse()
        {
            transform.DOPunchScale(Vector3.one * 0.15f, 0.4f, 3, 0.5f);
        }
        
        /// <summary>
        /// 播放摇晃动画（表示无法放置）
        /// </summary>
        public void PlayShake()
        {
            transform.DOShakePosition(0.3f, 10f, 20, 90f, false, true);
            
            if (slotImage != null)
            {
                var originalColor = slotImage.color;
                var seq = DOTween.Sequence();
                seq.Append(slotImage.DOColor(Color.red, 0.1f));
                seq.Append(slotImage.DOColor(originalColor, 0.2f));
            }
        }
    }
}
