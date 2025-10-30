using CardCore;
using CardCore.CardSystem;
using CardCore.UI;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI cardNameText;
        [SerializeField] private TextMeshProUGUI cardValueText;
        [SerializeField] private TextMeshProUGUI spellDetailText;
        [SerializeField] private Image cardImage;
        [SerializeField] private Transform spellContainer;

        [Header("Drag Settings")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private float dragScale = 1.2f;
        [SerializeField] private float hoverScale = 1.1f;

        [Header("Timeline Drag Settings")]
        [SerializeField] private float timelineSnapScale = 0.7f;
        [SerializeField] private float timelineSnapDistance = 200f;

        [Header("Animation Settings (DOTween)")]
        [SerializeField] private float scaleDuration = 0.16f;
        [SerializeField] private float hoverDuration = 0.14f;
        [SerializeField] private Ease scaleEase = Ease.OutCubic;
        [SerializeField] private float rotationAmount = 5f;
        [SerializeField] private bool enableDragRotation = true;

        private Card card;
        private Vector3 originalWorldPosition;
        private Vector3 originalScale;
        private CanvasGroup canvasGroup;
        private RectTransform rectTransform;
        private bool isDragging = false;
        private Transform originalParent;
        private int timeSlotIndex = -1;

        private bool isNearTimeline = false;
        private int hoveredTimeSlot = -1;
        private Vector3 lastMousePosition;

        private TimelineView cachedPlayerTimeline;

        private Tweener scaleTween;
        private Tweener moveTween;
        private Tweener rotTween;

        public Card Card => card;
        private bool _isInTimeline = false;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
            if (canvas == null) canvas = GetComponentInParent<Canvas>();
            originalScale = transform.localScale;
            CacheTimelineReference();
        }

        private void Start()
        {
            if (cachedPlayerTimeline == null) CacheTimelineReference();
        }

        private void OnDestroy() => KillTweens();

        private void KillTweens()
        {
            scaleTween?.Kill();
            moveTween?.Kill();
            rotTween?.Kill();
        }

        private void CacheTimelineReference()
        {
            var gm = FindObjectOfType<GameManager>();
            if (gm != null && gm.PlayerTimelineView != null) { cachedPlayerTimeline = gm.PlayerTimelineView; return; }
            foreach (var t in FindObjectsOfType<TimelineView>()) if (t.Type == TimelineType.Player) { cachedPlayerTimeline = t; return; }
            var go = GameObject.Find("PlayerTimeline") ?? GameObject.Find("PlayerTimelineView") ?? GameObject.Find("Timeline_Player");
            if (go != null) cachedPlayerTimeline = go.GetComponent<TimelineView>();
        }

        private void TweenScaleTo(Vector3 targetScale, float duration)
        {
            scaleTween?.Kill();
            scaleTween = transform.DOScale(targetScale, duration).SetEase(scaleEase);
        }

        private void TweenRotationTo(float zRotation, float duration)
        {
            rotTween?.Kill();
            rotTween = transform.DORotate(new Vector3(0, 0, zRotation), duration).SetEase(Ease.OutCubic);
        }

        private void TweenMoveToWorld(Vector3 worldPos, float duration, Ease ease)
        {
            moveTween?.Kill();
            moveTween = rectTransform.DOMove(worldPos, duration).SetEase(ease);
        }

        public void SetCard(Card cardData) { card = cardData; UpdateUI(); }

        private void UpdateUI()
        {
            if (card == null) return;
            if (cardNameText != null) { int dur = Mathf.Max(1, card.GetExecSpellCount()); cardNameText.text = new string('/', dur); }
            if (cardValueText != null) cardValueText.text = card.CurrentValue.ToString();
            if (spellDetailText != null)
            {
                var spells = card.GetExecSpellList();
                spellDetailText.text = (spells != null && spells.Count > 0)
                    ? string.Join("、", spells.ConvertAll(s => s?.Name ?? ""))
                    : "";
            }
        }

        public void OnPointerEnter(PointerEventData eventData) { if (!isDragging && !_isInTimeline) TweenScaleTo(originalScale * hoverScale, hoverDuration); }
        public void OnPointerExit (PointerEventData eventData) { if (!isDragging && !_isInTimeline) TweenScaleTo(originalScale,               hoverDuration); }

        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
            originalWorldPosition = rectTransform.position;
            originalParent = transform.parent;
            lastMousePosition = eventData.position;
            if (canvas != null) transform.SetParent(canvas.transform, true);
            KillTweens();
            TweenScaleTo(originalScale * dragScale, 0.12f);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (rectTransform == null) return;
            rectTransform.position = eventData.position;

            if (enableDragRotation)
            {
                var delta = (Vector3)eventData.position - lastMousePosition;
                lastMousePosition = eventData.position;
                float targetZ = Mathf.Clamp(delta.x * 0.25f, -rotationAmount, rotationAmount);
                TweenRotationTo(targetZ, 0.08f);
            }

            if (cachedPlayerTimeline == null) CacheTimelineReference();
            if (cachedPlayerTimeline != null && cachedPlayerTimeline.TimeSlots != null && cachedPlayerTimeline.TimeSlots.Count > 0)
            {
                int closestSlot = -1;
                float minD = float.MaxValue;
                for (int i = 0; i < cachedPlayerTimeline.TimeSlots.Count; i++)
                {
                    var slot = cachedPlayerTimeline.TimeSlots[i];
                    if (slot == null) continue;
                    float d = Vector2.Distance(eventData.position, slot.transform.position);
                    if (d < minD) { minD = d; closestSlot = i; }
                }

                bool shouldSnap = minD <= timelineSnapDistance;
                if (shouldSnap) { isNearTimeline = true;  hoveredTimeSlot = closestSlot; TweenScaleTo(originalScale * timelineSnapScale, 0.12f); }
                else            { isNearTimeline = false; hoveredTimeSlot = -1;           TweenScaleTo(originalScale * dragScale,       0.12f); }
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
            TweenRotationTo(0f, 0.12f);

            var timeline = GetPlayerTimelineView();
            bool isOverTimeline = timeline != null && timeline.IsPointerOverTimeline(eventData.position);
            int hitSlot = isOverTimeline ? timeline.GetTimeSlotAtPosition(eventData.position) : -1;
            if (hitSlot < 0 && hoveredTimeSlot >= 0) { hitSlot = hoveredTimeSlot; isOverTimeline = true; }

            isNearTimeline = false;
            hoveredTimeSlot = -1;

            if (isOverTimeline && hitSlot >= 0)
            {
                if (timeSlotIndex >= 0) TryMoveOnTimeline(hitSlot);
                else OnCardPlayedToTimeline(hitSlot);
            }
            else
            {
                if (timeSlotIndex >= 0) RemoveFromTimelineBackToHand();
                else ReturnToHandPlace();
            }
        }

        private void ReturnToHandPlace()
        {
            TweenScaleTo(originalScale, 0.16f);
            TweenMoveToWorld(originalWorldPosition, 0.2f, Ease.OutBack);
            moveTween.OnComplete(() => { if (originalParent != null) transform.SetParent(originalParent, true); });
        }

        private void RemoveFromTimelineBackToHand()
        {
            var gm = FindObjectOfType<GameManager>();
            var ui = FindObjectOfType<BattleUIManager>();
            if (gm == null || ui == null) { ReturnToHandPlace(); return; }

            bool removed = gm.BattleSystem.CurrentTimeline.RemoveFromTimeline(card);
            if (!removed) { PlayPlacementFailedAnimation(); return; }

            // ★ 释放 UI 槽位颜色/占用
            if (gm.PlayerTimelineView != null) gm.PlayerTimelineView.RemoveCardFromSlot(timeSlotIndex);

            TweenScaleTo(originalScale, 0.18f);
            Sequence seq = DOTween.Sequence();
            seq.Append(rectTransform.DOScale(originalScale * 1.05f, 0.12f));
            if (canvasGroup != null) seq.Join(canvasGroup.DOFade(0.85f, 0.12f));
            seq.AppendInterval(0.05f);
            seq.OnComplete(() =>
            {
                gm.PlayerCardSystem.Hand.Add(card);
                gm.EnemyTimelineView?.UpdateUI();

                ui.Log($"取下卡牌: {card.CardName}");
                timeSlotIndex = -1;
                _isInTimeline = false;

                Destroy(gameObject);
                ui.UpdateHandCards(gm.PlayerCardSystem.Hand);
            });
        }

        /// <summary>移动到新槽：先释放旧槽 UI，然后尝试核心层/新槽 UI 占用。</summary>
        private void TryMoveOnTimeline(int newSlot)
        {
            var gm = FindObjectOfType<GameManager>();
            var timeline = GetPlayerTimelineView();
            if (gm == null || timeline == null) { ReturnToHandPlace(); return; }

            if (newSlot == timeSlotIndex)
            {
                timeline.AttachCardToSlot(timeSlotIndex, this);
                TweenScaleTo(originalScale * timelineSnapScale, 0.12f);
                TweenRotationTo(0, 0.1f);
                return;
            }

            int exec = card.GetExecSpellCount();
            bool canMove = true;

            // UI 预检查（忽略自身占用范围）
            for (int i = newSlot; i < newSlot + exec && i < timeline.TimeSlots.Count; i++)
            {
                var slot = timeline.GetTimeSlot(i);
                bool isOwn = (i >= timeSlotIndex && i < timeSlotIndex + exec);
                if (!isOwn && slot != null && slot.IsOccupied) { canMove = false; break; }
            }
            if (!canMove) { PlayPlacementFailedAnimation(); timeline.AttachCardToSlot(timeSlotIndex, this); return; }

            // 1) 先从核心层移除
            bool coreRemoved = gm.BattleSystem.CurrentTimeline.RemoveFromTimeline(card);
            if (!coreRemoved) { timeline.AttachCardToSlot(timeSlotIndex, this); return; }

            // 2) ★ 释放旧槽位 UI（颜色恢复为空）
            timeline.RemoveCardFromSlot(timeSlotIndex);

            // 3) 尝试在核心层添加到新槽 + UI 占用
            bool placed = OnCardPlayedToTimeline(newSlot);
            if (!placed)
            {
                // ★ 失败恢复核心与 UI
                bool restored = gm.BattleSystem.CurrentTimeline.AddCardToTimeline(card, timeSlotIndex);
                if (restored) timeline.AttachCardToSlot(timeSlotIndex, this);
                else
                {
                    timeSlotIndex = -1;
                    gm.PlayerCardSystem.Hand.Add(card);
                }
            }
            else
            {
                _isInTimeline = true;
            }
        }

        private bool OnCardPlayedToTimeline(int timeSlot)
        {
            var gm = FindObjectOfType<GameManager>();
            if (gm == null || card == null) return false;

            int exec = card.GetExecSpellCount();

            // UI 层目标范围不可被其他卡占用
            if (gm.PlayerTimelineView != null)
            {
                for (int i = timeSlot; i < timeSlot + exec && i < gm.PlayerTimelineView.TimeSlots.Count; i++)
                {
                    var slot = gm.PlayerTimelineView.GetTimeSlot(i);
                    if (slot != null && slot.IsOccupied) { PlayPlacementFailedAnimation(); ReturnToHandPlace(); return false; }
                }
            }

            // 核心层添加
            bool canPlace = gm.BattleSystem.CurrentTimeline.AddCardToTimeline(card, timeSlot);
            if (!canPlace) { PlayPlacementFailedAnimation(); ReturnToHandPlace(); return false; }

            // 手牌移除
            gm.PlayerCardSystem.Hand.Remove(card);

            // UI 占用 + 动画
            if (gm.PlayerTimelineView != null)
            {
                gm.PlayerTimelineView.AttachCardToSlot(timeSlot, this);
                PlayAttachToSlotAnimation();
            }

            gm.EnemyTimelineView?.UpdateUI();

            timeSlotIndex = timeSlot;
            _isInTimeline = true;

            FindObjectOfType<BattleUIManager>()?.Log($"放置卡牌: {card.CardName} 到时间 {timeSlot}");
            return true;
        }

        private void PlayAttachToSlotAnimation()
        {
            KillTweens();
            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOScale(originalScale * timelineSnapScale, 0.18f).SetEase(Ease.OutBack));
            seq.Append(transform.DOPunchScale(Vector3.one * 0.03f, 0.18f, 4, 0.4f));
            if (canvasGroup != null) seq.Join(canvasGroup.DOFade(1f, 0.12f));
        }

        private void PlayPlacementFailedAnimation()
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOShakePosition(0.18f, 15f, 16, 90f, false, true));
            seq.Join(transform.DOShakeRotation(0.18f, 8f, 10, 90f));
            if (cardImage != null)
            {
                var originalColor = cardImage.color;
                seq.Join(cardImage.DOColor(new Color(1f, 0.5f, 0.5f), 0.08f).SetLoops(2, LoopType.Yoyo).OnComplete(() => cardImage.color = originalColor));
            }
        }

        public void PlayRemoveFromSlotAnimation(System.Action onComplete = null)
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOScale(originalScale, 0.18f).SetEase(Ease.OutBack));
            if (canvasGroup != null) seq.Join(canvasGroup.DOFade(0.85f, 0.14f));
            seq.OnComplete(() => onComplete?.Invoke());
        }

        private TimelineView GetPlayerTimelineView() { if (cachedPlayerTimeline != null) return cachedPlayerTimeline; CacheTimelineReference(); return cachedPlayerTimeline; }
    }
}
