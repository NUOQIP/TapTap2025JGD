using UnityEngine;

namespace JGD.UI
{
    /// <summary>
    /// 所有 UI 面板的抽象基类。
    /// 定义了所有面板共有的行为和属性。
    /// </summary>
    public abstract class UIPanel : MonoBehaviour
    {
        [Header("面板设置")]
        [Tooltip("面板的唯一名称，用于 UIManager 的查找")]
        public string panelName;

        /// <summary>
        /// 显示该面板。
        /// 可以在子类中重写以添加动画等效果。
        /// </summary>
        public virtual void Show()
        {
            gameObject.SetActive(true);
        }

        /// <summary>
        /// 隐藏该面板。
        /// 可以在子类中重写以添加动画等效果。
        /// </summary>
        public virtual void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
