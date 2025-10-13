using UnityEngine;
using UnityEngine.UI;
using JGD.Core;
using JGD.Game;

namespace JGD.UI
{
    /// <summary>
    /// 主菜单面板的具体实现。
    /// </summary>
    public class MainMenuPanel : UIPanel
    {
        [Header("UI 引用")]
        [Tooltip("开始游戏按钮")]
        public Button startButton;
        
        private GameController _gameController;

        private void Start()
        {
            // 查找 GameController 实例
            _gameController = FindObjectOfType<GameController>();
            if (startButton != null)
            {
                // 为开始按钮添加点击事件监听
                startButton.onClick.AddListener(OnStartButtonClicked);
            }
        }

        /// <summary>
        /// 当开始按钮被点击时调用。
        /// </summary>
        private void OnStartButtonClicked()
        {
            if (_gameController != null)
            {
                // 通知 GameController 将游戏状态切换到“游戏中”
                _gameController.ChangeState(GameController.GameState.Playing);
            }
        }
    }
}
