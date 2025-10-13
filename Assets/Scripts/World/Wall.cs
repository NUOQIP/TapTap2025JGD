using UnityEngine;

namespace JGD.World
{
    /// <summary>
    /// 墙体组件，可附加到场景中的墙壁或地面对象上。
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Wall : MonoBehaviour
    {
        [Tooltip("如果为 true，当玩家碰撞时会在控制台打印日志")]
        public bool logCollision = true;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // 检查碰撞的是否是玩家
            if (collision.gameObject.CompareTag("Player"))
            {
                if (logCollision)
                {
                    Debug.Log($"玩家与墙体 '{gameObject.name}' 发生碰撞。");
                }

                // 未来可以在这里发布事件，例如
                // EventManager.Instance.Publish("PlayerHitWall", gameObject);
            }
        }
    }
}
