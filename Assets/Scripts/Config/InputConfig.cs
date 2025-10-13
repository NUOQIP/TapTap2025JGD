using UnityEngine;

namespace JGD.Config
{
    /// <summary>
    /// 输入配置数据，定义了各种操作对应的按键。
    /// 使用 ScriptableObject 可以在 Project 窗口创建和修改按键配置。
    /// </summary>
    [CreateAssetMenu(fileName = "InputConfig", menuName = "JGD/Config/Input Config", order = 3)]
    public class InputConfig : ScriptableObject
    {
        [Header("玩家控制按键")]
        [Tooltip("向右移动")]
        public KeyCode moveRight = KeyCode.D;

        [Tooltip("向左移动")]
        public KeyCode moveLeft = KeyCode.A;

        [Tooltip("跳跃")]
        public KeyCode jump = KeyCode.Space;

        // 未来可以在此添加更多按键，如冲刺、攻击等
    }
}
