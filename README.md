# CardCore - Unity 游戏框架

欢迎使用 CardCore 框架！这是一个基于 Unity、为卡牌游戏量身打造的、注重“高内聚、低耦合”设计原则的健壮游戏框架。它在您之前设计的词条系统的基础上，引入了服务定位器、事件管理器和状态机等核心概念，为未来的功能扩展提供了坚实的基础。

## 核心系统详解

### 1. 服务定位器 (Service Locator)

**位置**: `Scripts/Architecture/Services/ServiceLocator.cs`

服务定位器是一个全局的静态类，充当所有核心服务（Services）的中心注册表。

- **作用**: 允许你在游戏中的任何地方获取对核心服务的引用，而无需创建复杂的依赖链或滥用单例。
- **核心方法**:
  - `ServiceLocator.Register<T>(T service)`: 在游戏启动时，将一个服务的实例注册到定位器中。
  - `ServiceLocator.Get<T>()`: 获取指定类型 `T` 的服务实例。

**工作流程**:
1. 游戏启动时，一个名为 `GameInitializer` 的脚本会负责创建所有核心服务（如 `CardManager`, `SpellManager`）的实例。
2. `GameInitializer` 将这些实例注册到 `ServiceLocator` 中。
3. 游戏中的任何其他脚本（如 `GameController`）都可以通过 `ServiceLocator.Get<CardManager>()` 来获取 `CardManager` 的实例并使用它。

### 2. 事件管理器 (Event Manager)

**位置**: `Scripts/Architecture/Events/EventManager.cs`

事件管理器是一个全局的、基于字符串键和泛型参数的发布/订阅系统。

- **作用**: 允许游戏的不同部分在完全不了解对方的情况下进行通信。例如，当一张卡牌被执行后，`Card` 类可以触发一个 `CardExecuted` 事件，而 `UIManager` 和 `SoundManager` 可以监听此事件并做出相应的反应（更新界面、播放音效）。
- **核心方法**:
  - `EventManager.StartListening<T>(string eventName, Action<T> listener)`: 开始监听一个带有 `T` 类型参数的事件。
  - `EventManager.StopListening<T>(string eventName, Action<T> listener)`: 停止监听。
  - `EventManager.TriggerEvent<T>(string eventName, T eventArgs)`: 触发一个事件，并传递参数。

**工作流程**:
1. **定义事件**: 在 `Scripts/Architecture/Events/GameEvents.cs` 中定义事件相关的数据结构（如 `CardExecutedEvent`）。
2. **监听事件**: 接收方（如 `UIManager`）在 `OnEnable` 中调用 `StartListening` 来订阅它感兴趣的事件。
3. **触发事件**: 发送方（如 `Card` 类）在完成某个动作后，调用 `TriggerEvent` 来广播事件和相关数据。
4. **响应事件**: 接收方的回调函数被触发，执行相应的逻辑。

### 3. 游戏状态机 (Game State Machine)

**位置**: `Scripts/Architecture/StateMachine/`

状态机用于管理游戏的宏观流程，确保游戏逻辑在任何时候都处于一个明确定义的状态。

- **核心组件**:
  - `IState`: 所有状态的基类接口，定义了 `Enter`, `Update`, `Exit` 方法。
  - `GameStateMachine`: 一个 MonoBehaviour，持有当前状态并负责在 `Update` 循环中调用当前状态的 `Update` 方法，以及切换状态。
- **具体状态**: 存放在 `Scripts/Game/States/` 目录下，例如：
  - `GameSetupState`: 游戏开始时的准备阶段，负责初始化服务、加载数据等。
  - `PlayerTurnState`: 玩家回合，等待玩家操作。
  - `EnemyTurnState`: 敌人回合。
  - `GameOverState`: 游戏结束状态。

**工作流程**:
1. 游戏开始时，`GameStateMachine` 进入初始状态（如 `GameSetupState`）。
2. `GameSetupState` 的 `Enter` 方法被调用，执行所有初始化逻辑。
3. 初始化完成后，`GameSetupState` 会请求 `GameStateMachine` 切换到下一个状态（如 `PlayerTurnState`）。
4. `GameStateMachine` 会先调用 `GameSetupState` 的 `Exit` 方法，然后调用 `PlayerTurnState` 的 `Enter` 方法。
5. 游戏现在处于 `PlayerTurnState`，并在每个 `Update` 帧中执行该状态的 `Update` 逻辑。

## 项目结构

```
Assets/
├── Editor/
├── Prefabs/
├── Resources/
└── Scripts/
    ├── Architecture/         # 框架的核心组件 (通用、可复用)
    │   ├── Events/           # 事件管理器 和 事件定义
    │   ├── Services/         # 服务定位器 和 服务接口
    │   └── StateMachine/     # 状态机基类
    │
    ├── Core/                 # 游戏的核心玩法机制 (词条、卡牌)
    │   ├── ...
    │
    ├── Data/                 # ScriptableObjects 和数据结构
    │   ├── ...
    │
    ├── Game/                 # 具体的游戏逻辑实现
    │   ├── Controllers/      # 游戏主控制器 (GameController)
    │   ├── Initializer/      # 游戏初始化器 (GameInitializer)
    │   └── States/           # 游戏状态机的具体状态实现
    │
    ├── Managers/             # 各种管理器 (之前创建的)
    │   ├── CardManager.cs
    │   └── SpellManager.cs
    │
    └── UI/                   # UI 相关的脚本
        └── UIManager.cs
```

## 如何使用和扩展框架

### 场景设置

1.  在场景中创建一个名为 `_App` 的空 GameObject。
2.  将以下三个脚本挂载到 `_App` 上：
    - `GameInitializer`: 负责在游戏开始时创建并注册所有服务。
    - `GameStateMachine`: 负责管理游戏流程。
    - `UIManager` (或其他全局管理器)。
3.  将 `GameController` 挂载到场景中的另一个对象上，它将负责处理具体的回合逻辑。

### 添加一个新功能（例如：玩家受到伤害时屏幕闪红）

1.  **定义事件**: 在 `GameEvents.cs` 中，创建一个新的事件结构体。
    ```csharp
    public struct PlayerDamagedEvent
    {
        public int DamageAmount;
    }
    ```

2.  **触发事件**: 在造成伤害的地方（可能在 `BaseSpell.cs` 或某个战斗逻辑类中），触发这个事件。
    ```csharp
    // ... 造成伤害后 ...
    var eventData = new PlayerDamagedEvent { DamageAmount = 10 };
    EventManager.TriggerEvent("OnPlayerDamaged", eventData);
    ```

3.  **监听事件**: 在 `UIManager.cs` 中，监听这个事件。
    ```csharp
    void OnEnable()
    {
        EventManager.StartListening<PlayerDamagedEvent>("OnPlayerDamaged", HandlePlayerDamage);
    }

    void OnDisable()
    {
        EventManager.StopListening<PlayerDamagedEvent>("OnPlayerDamaged", HandlePlayerDamage);
    }

    private void HandlePlayerDamage(PlayerDamagedEvent eventData)
    {
        Debug.Log($"玩家受到 {eventData.DamageAmount} 点伤害，屏幕闪红！");
        // 在这里实现屏幕闪红的视觉效果
    }
    ```

通过这种方式，伤害计算逻辑和 UI 表现逻辑被完全分离开来，它们通过 `EventManager` 这个“中间人”进行通信，实现了低耦合。

---

这个框架为您提供了一个强大而灵活的起点。祝您开发顺利！
