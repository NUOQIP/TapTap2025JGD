using UnityEngine;

namespace JGD.Config
{
    /// <summary>
    /// 玩家角色的配置数据。
    /// 使用 ScriptableObject 可以在 Project 窗口创建和修改配置资产。
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "JGD/Config/Player Config", order = 1)]
    public class PlayerConfig : ScriptableObject
    {
        [Header("移动")]
        [Tooltip("玩家的移动速度")]
        public float moveSpeed = 5f;

        [Header("跳跃")]
        [Tooltip("玩家的跳跃力度")]
        public float jumpForce = 10f;

        [Header("重力")]
        [Tooltip("玩家受到的重力大小")]
        public float gravity = 20f;

        [Header("跳跃次数")]
        [Tooltip("玩家多段跳次数限制")]
        public int maxJumpCount = 2;
    }
}
