using UnityEngine;
using JGD.Core;

namespace JGD.Animation
{
    /// <summary>
    /// 动画管理器，负责控制 Animator 组件。
    /// 可以通过事件或直接调用方法来控制动画。
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class AnimationManager : MonoBehaviour
    {
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            // 订阅播放动画的事件
            EventManager.Instance.Subscribe("PlayAnimation", PlayAnimation);
        }

        private void OnDestroy()
        {
            // 在对象销毁时取消订阅
            if (EventManager.Instance != null)
            {
                EventManager.Instance.Unsubscribe("PlayAnimation", PlayAnimation);
            }
        }

        /// <summary>
        /// 播放动画的回调方法，通过触发器名称。
        /// </summary>
        /// <param name="data">传递的数据，应为动画触发器的字符串名称。</param>
        private void PlayAnimation(object data)
        {
            if (data is string triggerName)
            {
                _animator.SetTrigger(triggerName);
            }
        }

        /// <summary>
        /// 设置 Animator 中的浮点数参数。
        /// </summary>
        /// <param name="name">参数名称。</param>
        /// <param name="value">要设置的值。</param>
        public void SetFloat(string name, float value)
        {
            _animator.SetFloat(name, value);
        }

        /// <summary>
        /// 设置 Animator 中的布尔值参数。
        /// </summary>
        /// <param name="name">参数名称。</param>
        /// <param name="value">要设置的值。</param>
        public void SetBool(string name, bool value)
        {
            _animator.SetBool(name, value);
        }
    }
}
