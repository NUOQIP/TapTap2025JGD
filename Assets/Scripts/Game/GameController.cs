using UnityEngine;
using JGD.Core;

namespace JGD.Game
{
    /// <summary>
    /// 游戏控制器，负责管理游戏的整体状态和流程。
    /// </summary>
    public class GameController : MonoBehaviour
    {
        /// <summary>
        /// 定义了游戏可能存在的几种状态。
        /// </summary>
        public enum GameState
        {
            MainMenu, // 主菜单
            Playing,  // 游戏中
            Paused,   // 暂停
            GameOver  // 游戏结束
        }

        // 当前游戏状态
        private GameState _currentGameState;

        private void Start()
        {
            // 游戏开始时，默认进入主菜单状态
            ChangeState(GameState.MainMenu);
        }

        /// <summary>
        /// 改变游戏状态，并发布一个全局事件。
        /// </summary>
        /// <param name="newState">要切换到的新状态。</param>
        public void ChangeState(GameState newState)
        {
            if (_currentGameState == newState) return;

            _currentGameState = newState;
            Debug.Log($"游戏状态已改变为: {newState}");
            
            // 发布事件，通知其他系统（如UIManager）游戏状态已改变
            EventManager.Instance.Publish("GameStateChanged", _currentGameState);
        }

        /// <summary>
        /// 获取当前的游戏状态。
        /// </summary>
        /// <returns>当前的游戏状态。</returns>
        public GameState GetCurrentState()
        {
            return _currentGameState;
        }
    }
}
