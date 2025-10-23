using UnityEngine;
using System.Collections;

namespace CardCore.UI
{
    /// <summary>
    /// 卡牌动画控制器 - 提供各种卡牌动画效果
    /// </summary>
    public class CardAnimator : MonoBehaviour
    {
        [Header("动画设置")]
        [SerializeField] private float playDuration = 0.5f;
        [SerializeField] private float destroyDelay = 0.3f;
        [SerializeField] private AnimationCurve playCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        
        [Header("效果")]
        [SerializeField] private bool enableParticles = true;
        [SerializeField] private GameObject playEffectPrefab;

        private bool isAnimating = false;

        /// <summary>
        /// 播放卡牌出牌动画
        /// </summary>
        public void PlayCardAnimation(Vector3 targetPosition, System.Action onComplete = null)
        {
            if (isAnimating) return;
            
            StartCoroutine(PlayCardCoroutine(targetPosition, onComplete));
        }

        private IEnumerator PlayCardCoroutine(Vector3 targetPosition, System.Action onComplete)
        {
            isAnimating = true;
            Vector3 startPosition = transform.position;
            Vector3 startScale = transform.localScale;
            float elapsed = 0f;

            // 播放特效
            if (enableParticles && playEffectPrefab != null)
            {
                Instantiate(playEffectPrefab, transform.position, Quaternion.identity);
            }

            // 动画过程
            while (elapsed < playDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / playDuration;
                float curveValue = playCurve.Evaluate(t);

                // 位置插值
                transform.position = Vector3.Lerp(startPosition, targetPosition, curveValue);
                
                // 缩放效果
                float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.2f;
                transform.localScale = startScale * scale;

                yield return null;
            }

            // 确保到达目标位置
            transform.position = targetPosition;
            transform.localScale = startScale;

            isAnimating = false;
            onComplete?.Invoke();
        }

        /// <summary>
        /// 销毁卡牌动画
        /// </summary>
        public void DestroyCardAnimation(System.Action onComplete = null)
        {
            StartCoroutine(DestroyCardCoroutine(onComplete));
        }

        private IEnumerator DestroyCardCoroutine(System.Action onComplete)
        {
            Vector3 startScale = transform.localScale;
            float elapsed = 0f;

            // 缩小并淡出
            var canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            while (elapsed < destroyDelay)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / destroyDelay;

                transform.localScale = startScale * (1f - t);
                canvasGroup.alpha = 1f - t;

                yield return null;
            }

            onComplete?.Invoke();
            Destroy(gameObject);
        }

        /// <summary>
        /// 悬停动画
        /// </summary>
        public void PlayHoverAnimation(bool isHovering)
        {
            StopCoroutine(nameof(HoverCoroutine));
            StartCoroutine(HoverCoroutine(isHovering));
        }

        private IEnumerator HoverCoroutine(bool isHovering)
        {
            Vector3 targetScale = isHovering ? Vector3.one * 1.1f : Vector3.one;
            Vector3 startScale = transform.localScale;
            float duration = 0.2f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                transform.localScale = Vector3.Lerp(startScale, targetScale, t);
                yield return null;
            }

            transform.localScale = targetScale;
        }

        /// <summary>
        /// 抖动动画（例如无法出牌时）
        /// </summary>
        public void PlayShakeAnimation()
        {
            StartCoroutine(ShakeCoroutine());
        }

        private IEnumerator ShakeCoroutine()
        {
            Vector3 originalPosition = transform.position;
            float duration = 0.3f;
            float magnitude = 10f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;
                
                transform.position = originalPosition + new Vector3(x, y, 0);
                magnitude *= 0.9f; // 衰减
                
                yield return null;
            }

            transform.position = originalPosition;
        }

        /// <summary>
        /// 抽牌动画（从牌库飞到手牌）
        /// </summary>
        public void PlayDrawAnimation(Vector3 startPosition, Vector3 targetPosition, float delay = 0f, System.Action onComplete = null)
        {
            StartCoroutine(DrawCoroutine(startPosition, targetPosition, delay, onComplete));
        }

        private IEnumerator DrawCoroutine(Vector3 startPosition, Vector3 targetPosition, float delay, System.Action onComplete)
        {
            if (delay > 0)
            {
                yield return new WaitForSeconds(delay);
            }

            transform.position = startPosition;
            transform.localScale = Vector3.zero;

            float duration = 0.5f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float curveValue = playCurve.Evaluate(t);

                transform.position = Vector3.Lerp(startPosition, targetPosition, curveValue);
                transform.localScale = Vector3.one * Mathf.Min(1f, t * 2f);

                yield return null;
            }

            transform.position = targetPosition;
            transform.localScale = Vector3.one;

            onComplete?.Invoke();
        }
    }
}
