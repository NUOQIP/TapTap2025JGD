using UnityEngine;
using JGD.Core;
using JGD.Player;
using JGD.Config; // 引入Config命名空间

namespace JGD.Input
{
    /// <summary>
    /// 输入管理器，负责捕获玩家的硬件输入并将其转化为游戏指令。
    /// 它的作用是解耦输入设备和角色行为。
    /// 现在它从 InputConfig 配置文件读取按键设置。
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        [Header("配置")]
        [Tooltip("输入的按键配置资产")]
        public InputConfig inputConfig;

        // 对玩家控制器的引用
        private PlayerController _playerController;

        private void Awake()
        {
            // 在场景中查找 PlayerController 的实例
            _playerController = FindObjectOfType<PlayerController>();
        }

        void Update()
        {
            if (_playerController == null || inputConfig == null)
            {
                if (_playerController == null) Debug.LogWarning("InputManager 无法找到 PlayerController！");
                if (inputConfig == null) Debug.LogError("InputConfig 未在 InputManager 中设置！");
                return;
            }

            // --- 水平移动输入 ---
            float move = 0f;
            // 检测向右移动的按键
            if (UnityEngine.Input.GetKey(inputConfig.moveRight))
            {
                move += 1f;
            }
            // 检测向左移动的按键
            if (UnityEngine.Input.GetKey(inputConfig.moveLeft))
            {
                move -= 1f;
            }
            // 将计算出的移动值传递给玩家控制器
            _playerController.SetHorizontalMove(move);

            // --- 跳跃输入 ---
            // 检测跳跃按键是否被按下
            if (UnityEngine.Input.GetKeyDown(inputConfig.jump))
            {
                // 命令玩家控制器执行跳跃
                _playerController.Jump();
            }
        }
    }
}
