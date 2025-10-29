using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// 主菜单/标题界面控制器
    /// 挂载到 Canvas（或包含四个按钮的根节点）
    /// 仅实现“开始”和“退出”按钮，其他按钮占位
    /// 使用 DOTween 做简单的入场与交互动画
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI References (可为空，自动按名称查找)")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button loadButton;
        [SerializeField] private Button exitButton;
        [SerializeField] private Button settingButton;
        [SerializeField] private CanvasGroup canvasGroup; // 用于整体淡入淡出
        [SerializeField] private RectTransform title;     // 可选的标题动画

        [Header("Animation Settings")]
        [SerializeField] private float fadeInDuration = 0.6f;
        [SerializeField] private float buttonPopDuration = 0.35f;
        [SerializeField] private float buttonStagger = 0.08f;
        [SerializeField] private float hoverScale = 1.07f;
        [SerializeField] private float hoverDuration = 0.15f;

        private bool isTransitioning;

        private void Awake()
        {
            // 自动查找常见命名的按钮
            AutoFindReferences();

            // 确保有 CanvasGroup 用于淡入
            if (!canvasGroup)
            {
                canvasGroup = gameObject.GetComponent<CanvasGroup>();
                if (!canvasGroup) canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            // 绑定点击
            if (startButton) startButton.onClick.AddListener(OnStartClicked);
            if (exitButton) exitButton.onClick.AddListener(OnExitClicked);

            // 为按钮添加交互动画
            SetupButtonTween(startButton, 0f);
            SetupButtonTween(loadButton, 1f * buttonStagger);
            SetupButtonTween(settingButton, 2f * buttonStagger);
            SetupButtonTween(exitButton, 3f * buttonStagger);
        }

        private void Start()
        {
            // 初始状态与入场动画
            canvasGroup.alpha = 0f;
            canvasGroup.DOFade(1f, fadeInDuration).SetEase(Ease.OutQuad);
            if (title)
            {
                var t = title;
                // anchoredPosition 是 Vector2，这里统一用 Vector2 避免 Vector2/Vector3 运算歧义
                Vector2 from = t.anchoredPosition + new Vector2(0f, 40f);
                t.anchoredPosition = from;
                t.DOAnchorPosY(from.y - 40f, 0.6f).SetEase(Ease.OutCubic);
            }
        }

        private void AutoFindReferences()
        {
            if (!startButton)
            {
                var t = transform.Find("StartButton");
                if (t) startButton = t.GetComponent<Button>();
            }
            if (!loadButton)
            {
                var t = transform.Find("LoadButton");
                if (t) loadButton = t.GetComponent<Button>();
            }
            if (!exitButton)
            {
                var t = transform.Find("ExitButton");
                if (t) exitButton = t.GetComponent<Button>();
            }
            if (!settingButton)
            {
                var t = transform.Find("SettingButton");
                if (t) settingButton = t.GetComponent<Button>();
            }
            if (!title)
            {
                var t = transform.Find("Title");
                if (t) title = t.GetComponent<RectTransform>();
            }
        }

        private void SetupButtonTween(Button btn, float delay)
        {
            if (!btn) return;
            var rect = btn.transform as RectTransform;
            if (!rect) return;

            // 入场 pop 动画
            rect.localScale = Vector3.one * 0.9f;
            rect.DOScale(1f, buttonPopDuration).SetDelay(delay).SetEase(Ease.OutBack);

            // 悬停放大/离开还原，通过 EventTrigger 注入
            var trigger = btn.gameObject.GetComponent<EventTrigger>();
            if (!trigger) trigger = btn.gameObject.AddComponent<EventTrigger>();

            AddTrigger(trigger, EventTriggerType.PointerEnter, _ =>
            {
                rect.DOScale(hoverScale, hoverDuration).SetEase(Ease.OutQuad);
            });
            AddTrigger(trigger, EventTriggerType.PointerExit, _ =>
            {
                rect.DOScale(1f, hoverDuration).SetEase(Ease.OutQuad);
            });
        }

        private static void AddTrigger(EventTrigger trigger, EventTriggerType type, System.Action<BaseEventData> action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(new UnityEngine.Events.UnityAction<BaseEventData>(action));
            trigger.triggers.Add(entry);
        }

        private void OnStartClicked()
        {
            if (isTransitioning) return;
            isTransitioning = true;

            // 点击反馈 + 渐隐切场景
            var rect = startButton ? (startButton.transform as RectTransform) : null;
            Sequence seq = DOTween.Sequence();
            if (rect)
            {
                seq.Append(rect.DOPunchScale(Vector3.one * 0.1f, 0.2f, 8, 0.6f));
            }
            seq.Append(canvasGroup.DOFade(0f, 0.35f));
            seq.OnComplete(() => StartCoroutine(LoadMainSceneRoutine()));
        }

        private IEnumerator LoadMainSceneRoutine()
        {
            // 可选：稍等一帧确保动画结束
            yield return null;
            // 进入 main 场景
            SceneManager.LoadScene("main");
        }

        private void OnExitClicked()
        {
            if (isTransitioning) return;
            isTransitioning = true;

            var rect = exitButton ? (exitButton.transform as RectTransform) : null;
            Sequence seq = DOTween.Sequence();
            if (rect)
            {
                seq.Append(rect.DOPunchScale(Vector3.one * 0.12f, 0.22f, 8, 0.6f));
            }
            seq.Append(canvasGroup.DOFade(0f, 0.3f));
            seq.OnComplete(QuitApp);
        }

        private void QuitApp()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
