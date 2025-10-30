using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace CardCore.UI
{
    [RequireComponent(typeof(TimeSlotUI))]
    public class TimeSlotAnimator : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float highlightDuration = 0.3f;
        [SerializeField] private float pulseScale = 1.1f;
        [SerializeField] private Ease highlightEase = Ease.OutBack;

        [Header("Fallback Colors")]
        [SerializeField] private Color highlightColor = new Color(1f, 1f, 0f, 1f);

        // ★ 统一作用的真实图片（与 TimeSlotUI 同一张）
        [SerializeField] private Image targetImage;

        private TimeSlotUI timeSlotUI;
        private Vector3 originalScale;
        private Sequence currentSequence;

        private Color baseColor;
        private bool baseColorInitialized;

        private void Awake()
        {
            timeSlotUI = GetComponent<TimeSlotUI>();
            originalScale = transform.localScale;

            // ★ 优先 Inspector；其次用 TimeSlotUI 的背景图；最后子物体兜底
            if (targetImage == null && timeSlotUI != null) targetImage = timeSlotUI.BackgroundImage;
            if (targetImage == null) targetImage = GetComponentInChildren<Image>(true);

            if (targetImage != null)
            {
                baseColor = targetImage.color;
                baseColorInitialized = true;
            }
        }

        private void OnDestroy()
        {
            currentSequence?.Kill();
            transform.DOKill();
        }

        public void SetBaseColor(Color c, bool applyImmediately)
        {
            baseColor = c;
            baseColorInitialized = true;
            if (applyImmediately && targetImage != null)
                targetImage.color = baseColor;
        }

        public void PlayHighlightTo(Color pulseColor)
        {
            if (!baseColorInitialized && targetImage != null)
            {
                baseColor = targetImage.color;
                baseColorInitialized = true;
            }

            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();

            float half = Mathf.Max(0.05f, highlightDuration * 0.5f);

            currentSequence.Append(transform.DOScale(originalScale * pulseScale, highlightDuration).SetEase(highlightEase));

            if (targetImage != null)
            {
                currentSequence.Join(targetImage.DOColor(pulseColor, half));
                currentSequence.Append(targetImage.DOColor(baseColor, half));
            }

            currentSequence.Append(transform.DOPunchScale(Vector3.one * 0.1f, 0.25f, 3, 0.5f));
        }

        public void PlayHighlight() => PlayHighlightTo(highlightColor);

        public void PlayUnhighlight()
        {
            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();
            currentSequence.Append(transform.DOScale(originalScale, highlightDuration).SetEase(Ease.OutQuad));
            if (targetImage != null) currentSequence.Join(targetImage.DOColor(baseColor, highlightDuration));
        }

        public void PlayCardPlaced()
        {
            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();
            currentSequence.Append(transform.DOPunchScale(Vector3.one * 0.25f, 0.35f, 8, 0.7f));
            currentSequence.Join(transform.DOShakeRotation(0.22f, 8f, 10, 90f));
            if (targetImage != null) currentSequence.Join(targetImage.DOColor(baseColor, 0.2f));
        }

        public void PlayCardRemoved()
        {
            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();
            currentSequence.Append(transform.DOScale(originalScale, 0.25f).SetEase(Ease.OutCubic));
            if (targetImage != null) currentSequence.Join(targetImage.DOColor(baseColor, 0.25f));
        }

        public void PlayPulse() => transform.DOPunchScale(Vector3.one * 0.15f, 0.4f, 3, 0.5f);

        public void PlayShake()
        {
            transform.DOShakePosition(0.3f, 10f, 20, 90f, false, true);
            if (targetImage != null)
            {
                var seq = DOTween.Sequence();
                seq.Append(targetImage.DOColor(Color.red, 0.1f));
                seq.Append(targetImage.DOColor(baseColor, 0.2f));
            }
        }
    }
}
