using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardCore.Architecture.Events
{
    /// <summary>
    /// 全局事件管理器，用于模块间解耦通信
    /// </summary>
    public static class EventManager
    {
        private static readonly Dictionary<string, Delegate> _events = new Dictionary<string, Delegate>();

        public static void StartListening<T>(string eventName, Action<T> listener)
        {
            if (!_events.TryGetValue(eventName, out var existingDelegate))
            {
                _events.Add(eventName, listener);
            }
            else
            {
                _events[eventName] = (Action<T>)existingDelegate + listener;
            }
        }

        public static void StopListening<T>(string eventName, Action<T> listener)
        {
            if (_events.TryGetValue(eventName, out var existingDelegate))
            {
                var newDelegate = (Action<T>)existingDelegate - listener;
                if (newDelegate == null)
                {
                    _events.Remove(eventName);
                }
                else
                {
                    _events[eventName] = newDelegate;
                }
            }
        }

        public static void TriggerEvent<T>(string eventName, T eventArgs)
        {
            if (_events.TryGetValue(eventName, out var existingDelegate))
            {
                (existingDelegate as Action<T>)?.Invoke(eventArgs);
            }
        }
        
        // 无参数版本
        public static void StartListening(string eventName, Action listener)
        {
            if (!_events.TryGetValue(eventName, out var existingDelegate))
            {
                _events.Add(eventName, listener);
            }
            else
            {
                _events[eventName] = (Action)existingDelegate + listener;
            }
        }

        public static void StopListening(string eventName, Action listener)
        {
            if (_events.TryGetValue(eventName, out var existingDelegate))
            {
                var newDelegate = (Action)existingDelegate - listener;
                if (newDelegate == null)
                {
                    _events.Remove(eventName);
                }
                else
                {
                    _events[eventName] = newDelegate;
                }
            }
        }

        public static void TriggerEvent(string eventName)
        {
            if (_events.TryGetValue(eventName, out var existingDelegate))
            {
                (existingDelegate as Action)?.Invoke();
            }
        }
    }
}
