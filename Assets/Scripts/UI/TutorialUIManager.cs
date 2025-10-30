using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// 教程UI管理器 - 只在首次运行时显示，之后永久关闭
    /// 挂载到教程UI的根节点GameObject上
    /// </summary>
    public class TutorialUIManager : MonoBehaviour
    {
        [Header("设置")]
        [Tooltip("用于存储是否已显示过教程的PlayerPrefs键名")]
        [SerializeField] private string tutorialShownKey = "Tutorial_Shown";

        [Tooltip("是否在编辑器中每次都显示（方便调试）")]
        [SerializeField] private bool alwaysShowInEditor = false;

        [Header("可选：关闭按钮")]
        [Tooltip("点击后关闭教程的按钮（可选）")]
        [SerializeField] private Button closeButton;

        [Tooltip("点击任意位置关闭（可选）")]
        [SerializeField] private bool clickAnywhereToClose = false;

        private void Start()
        {
            // 检查是否已经显示过教程
            bool hasShownTutorial = PlayerPrefs.GetInt(tutorialShownKey, 0) == 1;

            #if UNITY_EDITOR
            // 编辑器模式下可选择每次都显示
            if (alwaysShowInEditor)
            {
                hasShownTutorial = false;
            }
            #endif

            if (hasShownTutorial)
            {
                // 已经显示过，直接关闭
                gameObject.SetActive(false);
                Debug.Log($"[TutorialUI] 教程已显示过，自动关闭");
            }
            else
            {
                // 首次显示，激活UI
                gameObject.SetActive(true);
                Debug.Log($"[TutorialUI] 首次显示教程");

                // 标记为已显示
                MarkAsShown();

                // 绑定关闭按钮
                if (closeButton != null)
                {
                    closeButton.onClick.AddListener(CloseTutorial);
                }
            }
        }

        private void Update()
        {
            // 点击任意位置关闭
            if (clickAnywhereToClose && gameObject.activeSelf)
            {
                if (Input.GetMouseButtonDown(0) || Input.anyKeyDown)
                {
                    CloseTutorial();
                }
            }
        }
        
        /// <summary>
        /// 标记教程已显示（持久化到PlayerPrefs）
        /// </summary>
        private void MarkAsShown()
        {
            PlayerPrefs.SetInt(tutorialShownKey, 1);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// 关闭教程UI
        /// </summary>
        public void CloseTutorial()
        {
            Debug.Log("[TutorialUI] 关闭教程");
            gameObject.SetActive(false);
        }
        
        /// <summary>
        /// 重置教程状态（下次启动会再次显示）
        /// 可在主菜单或设置中调用
        /// </summary>
        public void ResetTutorialState()
        {
            PlayerPrefs.DeleteKey(tutorialShownKey);
            PlayerPrefs.Save();
            Debug.Log("[TutorialUI] 教程状态已重置，下次启动会再次显示");
        }
        
        /// <summary>
        /// 检查教程是否已显示过
        /// </summary>
        public bool HasShownBefore()
        {
            return PlayerPrefs.GetInt(tutorialShownKey, 0) == 1;
        }
        
        #region 编辑器测试方法
        
        [ContextMenu("测试：重置教程状态")]
        private void Editor_ResetTutorial()
        {
            ResetTutorialState();
            Debug.Log("[Editor] 教程状态已重置，重新运行场景将再次显示");
        }
        
        [ContextMenu("测试：检查教程状态")]
        private void Editor_CheckTutorialState()
        {
            bool shown = HasShownBefore();
            Debug.Log($"[Editor] 教程显示状态: {(shown ? "已显示" : "未显示")}");
        }
        
        [ContextMenu("测试：立即关闭教程")]
        private void Editor_CloseTutorial()
        {
            CloseTutorial();
        }
        
        #endregion
    }
}
