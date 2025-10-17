using UnityEngine;
using CardCore.Architecture.Services;
using CardCore.Managers;
using CardCore.Architecture.StateMachine;

namespace CardCore.Game.Initializer
{
    /// <summary>
    /// 负责在游戏启动时创建和注册所有核心服务
    /// </summary>
    public class GameInitializer : MonoBehaviour
    {
        [SerializeField] private GameStateMachine stateMachine;

        void Awake()
        {
            // 清理旧的服务实例，以防重载场景
            ServiceLocator.Clear();

            // --- 注册管理器服务 ---
            RegisterManager<SpellManager>();
            RegisterManager<CardManager>();
            RegisterManager<UIManager>(); // 假设你有一个UIManager

            // --- 初始化状态机 ---
            if (stateMachine != null)
            {
                stateMachine.ChangeState(new States.GameSetupState(stateMachine));
            }
            else
            {
                Debug.LogError("GameStateMachine 未在 GameInitializer 上设置！");
            }
        }

        private void RegisterManager<T>() where T : MonoBehaviour
        {
            var managerObject = new GameObject(typeof(T).Name);
            var managerComponent = managerObject.AddComponent<T>();
            ServiceLocator.Register<T>(managerComponent);
            DontDestroyOnLoad(managerObject);
            Debug.Log($"服务已注册: {typeof(T).Name}");
        }
    }
}
