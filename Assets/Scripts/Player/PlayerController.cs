using UnityEngine;
using JGD.Config; // 引入Config命名空间

namespace JGD.Player
{
    /// <summary>
    /// 玩家控制器，负责处理角色的移动和跳跃等物理行为。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))] // 确保对象有碰撞体
    public class PlayerController : MonoBehaviour
    {
        [Header("配置")]
        [Tooltip("玩家的配置数据资产")]
        public PlayerConfig playerConfig;

        [Header("状态引用")]
        [Tooltip("定义哪些层是地面")]
        public LayerMask groundLayer;

        [Tooltip("地面检测时，检测框的额外宽度")]
        [Range(0f, 1f)]
        public float groundCheckWidthPadding = 0.1f;

        private Rigidbody2D _rb;
        private Collider2D _collider; // 玩家自身的碰撞体
        private bool _isGrounded; // 角色是否在地面上
        private float _horizontalMove; // 水平移动输入值
        private int _jumpCount; // 已跳跃次数

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();

            // 重力修改
            _rb.gravityScale = playerConfig.gravity;
        }

        private void Update()
        {
            // 使用 OverlapBox 进行地面检测
            // 计算检测盒的中心点：位于玩家碰撞体底部中心下方一点点的位置
            Vector2 boxCenter = (Vector2)transform.position + new Vector2(0, -_collider.bounds.extents.y - 0.05f);
            // 计算检测盒的大小：宽度比玩家稍宽，高度很小
            Vector2 boxSize = new Vector2(_collider.bounds.size.x + groundCheckWidthPadding, 0.1f);
            _isGrounded = Physics2D.OverlapBox(boxCenter, boxSize, 0, groundLayer);
        }

        private void FixedUpdate()
        {
            // 在 FixedUpdate 中应用物理效果，以保持一致性
            Move(_horizontalMove);
        }

        /// <summary>
        /// 设置水平移动的输入值。通常由 InputManager 调用。
        /// </summary>
        /// <param name="move">移动输入值，范围在 -1 到 1 之间。</param>
        public void SetHorizontalMove(float move)
        {
            _horizontalMove = move;
        }

        /// <summary>
        /// 根据输入值移动角色。
        /// </summary>
        /// <param name="move">移动输入值。</param>
        public void Move(float move)
        {
            if (playerConfig == null)
            {
                Debug.LogError("PlayerConfig 未在 PlayerController 中设置！");
                return;
            }
            // 计算目标速度
            Vector2 targetVelocity = new Vector2(move * playerConfig.moveSpeed, _rb.velocity.y);
            _rb.velocity = targetVelocity;
        }

        /// <summary>
        /// 使角色跳跃。
        /// </summary>
        public void Jump()
        {
            if (playerConfig == null)
            {
                Debug.LogError("PlayerConfig 未在 PlayerController 中设置！");
                return;
            }

            // 只有在地面上时才能跳跃
            if (_isGrounded)
            {
                // 重置跳跃次数
                _jumpCount = 1;
                // 使用冲量模式施加一个向上的力
                _rb.AddForce(new Vector2(0f, playerConfig.jumpForce), ForceMode2D.Impulse);
            }else if(_jumpCount < playerConfig.maxJumpCount) // 多段跳
            {
                _jumpCount++;
                // 使用冲量模式施加一个向上的力
                _rb.AddForce(new Vector2(0f, playerConfig.jumpForce), ForceMode2D.Impulse);
            }

        }
    }
}
