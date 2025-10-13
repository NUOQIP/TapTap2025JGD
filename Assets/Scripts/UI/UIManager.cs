using UnityEngine;
using JGD.Core;
using System.Collections.Generic;

namespace JGD.UI
{
    /// <summary>
    /// UI 管理器，负责根据游戏状态管理所有 UI 面板的显示和隐藏。
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Tooltip("在 Inspector 中注册所有需要管理的 UI 面板")]
        public List<UIPanel> panels;
        
        // 使用字典可以更快地通过名称查找面板
        private Dictionary<string, UIPanel> _panelDictionary = new Dictionary<string, UIPanel>();

        private void Awake()
        {
            // 初始化字典，并隐藏所有面板
            foreach (var panel in panels)
            {
                if (panel != null)
                {
                    _panelDictionary.Add(panel.panelName, panel);
                    panel.Hide();
                }
            }
        }

        private void OnEnable()
        {
            // 订阅游戏状态改变事件
            EventManager.Instance.Subscribe("GameStateChanged", OnGameStateChanged);
        }

        private void OnDisable()
        {
            // 取消订阅，防止内存泄漏
            if (EventManager.Instance != null)
            {
                EventManager.Instance.Unsubscribe("GameStateChanged", OnGameStateChanged);
            }
        }

        /// <summary>
        /// 当游戏状态改变时调用的回调方法。
        /// </summary>
        private void OnGameStateChanged(object data)
        {
            if (data is Game.GameController.GameState state)
            {
                // 根据新的游戏状态，决定显示哪个面板，隐藏哪个面板
                switch (state)
                {
                    case Game.GameController.GameState.MainMenu:
                        ShowPanel("MainMenu");
                        HidePanel("HUD");
                        break;
                    case Game.GameController.GameState.Playing:
                        ShowPanel("HUD");
                        HidePanel("MainMenu");
                        break;
                    case Game.GameController.GameState.Paused:
                        // 可以在此添加显示暂停菜单的逻辑
                        // ShowPanel("PauseMenu");
                        break;
                    case Game.GameController.GameState.GameOver:
                        // 可以在此添加显示游戏结束菜单的逻辑
                        // ShowPanel("GameOverMenu");
                        break;
                }
            }
        }

        /// <summary>
        /// 按名称显示一个面板。
        /// </summary>
        public void ShowPanel(string panelName)
        {
            if (_panelDictionary.TryGetValue(panelName, out UIPanel panel))
            {
                panel.Show();
            }
            else
            {
                Debug.LogWarning($"请求显示的面板 '{panelName}' 未在 UIManager 中注册！");
            }
        }

        /// <summary>
        /// 按名称隐藏一个面板。
        /// </summary>
        public void HidePanel(string panelName)
        {
            if (_panelDictionary.TryGetValue(panelName, out UIPanel panel))
            {
                panel.Hide();
            }
        }
    }
}
