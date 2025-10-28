using UnityEngine;
using System;

namespace CardCore.Input
{
    /// <summary>
    /// 输入管理器 - 统一管理游戏输入
    /// 负责检测按键、快捷键等输入操作
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        // 单例模式
        private static InputManager instance;
        public static InputManager Instance => instance;

        [Header("快捷键配置")]
        [SerializeField] private KeyCode inventoryKey = KeyCode.Tab;
        [SerializeField] private KeyCode pauseKey = KeyCode.Escape;
        [SerializeField] private KeyCode endTurnKey = KeyCode.Space;
    [SerializeField] private KeyCode mapKey = KeyCode.M;

        // 事件：背包开关
        public static event Action OnInventoryToggle;
        
        // 事件：暂停
        public static event Action OnPauseToggle;
        
        // 事件：结束回合
        public static event Action OnEndTurn;
        
    // 事件：关卡地图开关
    public static event Action OnMapToggle;

        private void Awake()
        {
            // 单例模式
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            // 检测背包快捷键
            if (UnityEngine.Input.GetKeyDown(inventoryKey))
            {
                Debug.Log("检测按键触发");
                OnInventoryToggle?.Invoke();
            }

            // 检测暂停键
            if (UnityEngine.Input.GetKeyDown(pauseKey))
            {
                OnPauseToggle?.Invoke();
            }

            // 检测结束回合键
            if (UnityEngine.Input.GetKeyDown(endTurnKey))
            {
                OnEndTurn?.Invoke();
            }

            // 检测关卡地图键
            if (UnityEngine.Input.GetKeyDown(mapKey))
            {
                OnMapToggle?.Invoke();
            }
        }

        /// <summary>
        /// 设置背包快捷键
        /// </summary>
        public void SetInventoryKey(KeyCode key)
        {
            inventoryKey = key;
            Debug.Log($"Inventory key changed to: {key}");
        }

        /// <summary>
        /// 设置暂停键
        /// </summary>
        public void SetPauseKey(KeyCode key)
        {
            pauseKey = key;
            Debug.Log($"Pause key changed to: {key}");
        }

        /// <summary>
        /// 设置结束回合键
        /// </summary>
        public void SetEndTurnKey(KeyCode key)
        {
            endTurnKey = key;
            Debug.Log($"End turn key changed to: {key}");
        }

        /// <summary>
        /// 设置关卡地图键
        /// </summary>
        public void SetMapKey(KeyCode key)
        {
            mapKey = key;
            Debug.Log($"Map key changed to: {key}");
        }

        /// <summary>
        /// 获取当前配置的快捷键信息
        /// </summary>
        public string GetKeyBindings()
        {
            return $"背包: {inventoryKey}\n" +
                   $"暂停: {pauseKey}\n" +
             $"结束回合: {endTurnKey}\n" +
             $"地图: {mapKey}";
        }
    }
}
