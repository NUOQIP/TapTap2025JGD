using UnityEngine;
using UnityEngine.UI;
using JGD.Core;
using JGD.Game;
using JGD.Save; // 引入Save命名空间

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
        [Tooltip("保存游戏按钮")]
        public Button saveButton;
        [Tooltip("读取游戏按钮")]
        public Button loadButton;
        
        private GameController _gameController;

        private void Start()
        {
            // 查找 GameController 实例
            _gameController = FindObjectOfType<GameController>();
            
            // 为按钮添加点击事件监听
            if (startButton != null)
            {
                startButton.onClick.AddListener(OnStartButtonClicked);
            }
            if (saveButton != null)
            {
                saveButton.onClick.AddListener(OnSaveButtonClicked);
            }
            if (loadButton != null)
            {
                loadButton.onClick.AddListener(OnLoadButtonClicked);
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

        /// <summary>
        /// 当保存按钮被点击时调用。
        /// </summary>
        private void OnSaveButtonClicked()
        {
            SaveManager.Instance.SaveGame();
        }

        /// <summary>
        /// 当读取按钮被点击时调用。
        /// </summary>
        private void OnLoadButtonClicked()
        {
            SaveManager.Instance.LoadGame();
        }
    }
}
