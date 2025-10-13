using System;
using System.Collections.Generic;
using UnityEngine;

namespace JGD.Core
{
    /// <summary>
    /// 全局事件管理器，实现高内聚低耦合的核心。
    /// 这是一个单例，确保在整个游戏生命周期中只有一个实例。
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        private static EventManager _instance;

        /// <summary>
        /// 获取事件管理器的唯一实例。
        /// 如果场景中不存在，会自动创建一个。
        /// </summary>
        public static EventManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<EventManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("EventManager");
                        _instance = go.AddComponent<EventManager>();
                    }
                }
                return _instance;
            }
        }

        // 用于存储所有事件的字典，键是事件名，值是对应的委托
        private Dictionary<string, Action<object>> _events = new Dictionary<string, Action<object>>();

        private void Awake()
        {
            // 确保单例模式的正确性，防止重复创建
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                _instance = this;
                // 确保在切换场景时 EventManager 不被销毁
                DontDestroyOnLoad(gameObject);
            }
        }

        /// <summary>
        /// 订阅一个事件。
        /// </summary>
        /// <param name="eventName">事件名称。</param>
        /// <param name="listener">事件触发时要执行的回调方法。</param>
        public void Subscribe(string eventName, Action<object> listener)
        {
            if (_events.ContainsKey(eventName))
            {
                _events[eventName] += listener;
            }
            else
            {
                _events.Add(eventName, listener);
            }
        }

        /// <summary>
        /// 取消订阅一个事件。
        /// </summary>
        /// <param name="eventName">事件名称。</param>
        /// <param name="listener">要移除的回调方法。</param>
        public void Unsubscribe(string eventName, Action<object> listener)
        {
            if (_events.ContainsKey(eventName))
            {
                _events[eventName] -= listener;
            }
        }

        /// <summary>
        /// 发布（触发）一个事件。
        /// </summary>
        /// <param name="eventName">事件名称。</param>
        /// <param name="data">要传递给监听者的数据（可选）。</param>
        public void Publish(string eventName, object data = null)
        {
            if (_events.ContainsKey(eventName))
            {
                // 使用?.Invoke确保即使没有监听者也不会出错
                _events[eventName]?.Invoke(data);
            }
        }
    }
}
