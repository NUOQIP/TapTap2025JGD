using UnityEngine;
using UnityEngine.UI;
using JGD.Core;

namespace JGD.UI
{
    /// <summary>
    /// 游戏内 HUD（平视显示器）面板的具体实现。
    /// </summary>
    public class HUDPanel : UIPanel
    {
        [Header("UI 引用")]
        [Tooltip("用于显示分数的文本组件")]
        public Text scoreText;
        
        private int _score = 0;

        private void OnEnable()
        {
            // 当面板激活时，订阅增加分数的事件
            EventManager.Instance.Subscribe("AddScore", OnAddScore);
        }

        private void OnDisable()
        {
            // 当面板禁用时，取消订阅
            if (EventManager.Instance != null)
            {
                EventManager.Instance.Unsubscribe("AddScore", OnAddScore);
            }
        }

        void Start()
        {
            // 初始化分数显示
            UpdateScoreText();
        }

        /// <summary>
        /// 接收到 "AddScore" 事件时的回调方法。
        /// </summary>
        private void OnAddScore(object data)
        {
            if (data is int amount)
            {
                _score += amount;
                UpdateScoreText();
            }
        }

        /// <summary>
        /// 更新分数显示的文本。
        /// </summary>
        private void UpdateScoreText()
        {
            if (scoreText != null)
            {
                scoreText.text = "Score: " + _score;
            }
        }
    }
}
