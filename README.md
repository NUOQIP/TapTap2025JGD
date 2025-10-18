# CardCore

## 核心系统详解

### 1. 服务定位器 (Service Locator)

位置: `Scripts/Architecture/Services/ServiceLocator.cs`

职责: 全局注册/获取服务，避免滥用单例与硬引用。

工作流程：
1) `GameInitializer` 在启动时创建并注册服务（`CardManager`, `SpellManager`, `UIManager`, `InputManager` 等）；
2) 其他模块通过 `ServiceLocator.Get<T>()` 获取依赖；
3) 服务跨场景存活（`DontDestroyOnLoad`）。

### 2. 事件管理器 (Event Manager)

位置: `Scripts/Architecture/Events/EventManager.cs`

职责: 发布/订阅（Pub/Sub）中心，解耦“谁触发-谁响应”。支持无参与带参事件。

典型事件：
- `OnPlayerTurnStarted<T>`（带参）
- `OnCardExecuted<T>`（带参）
- `OnInventoryTogglePressed`（无参）
- `OnEndTurnPressed`（无参）

### 3. 游戏状态机 (Game State Machine)

位置: `Scripts/Architecture/StateMachine/`

职责: 管理游戏宏观流程。提供 `IState(Enter/Update/Exit)` 与 `GameStateMachine.ChangeState()`。

内置状态：`GameSetupState` → `PlayerTurnState` ↔ `EnemyTurnState`。

### 4. 输入管理器 (Input Manager)

位置: `Scripts/Architecture/Input/InputManager.cs`

职责: 唯一监听硬件输入模块，将物理输入转换为语义事件。

默认映射（可扩展）：
- I / B → `GameEvents.OnInventoryTogglePressed`
- M → `GameEvents.OnMapTogglePressed`
- Space → `GameEvents.OnEndTurnPressed`

### 5. 背包系统 (Backpack System)

位置: `Scripts/Game/Inventory/BackpackSystem.cs`

职责: 管理玩家拥有的多张 `Card`（法杖/背包）。

接口：
- `AddCardToBackpack(Card)`
- `GetActiveCard()`
- `SwitchToNextCard()`

---

## 项目结构

```
Assets/
├── Editor/                              # 编辑器扩展（生成器、导入器等）
│   ├── CardCoreGeneratorWindow.cs        # 一键生成 Spell/CardStyle/Card 预制体
│   └── JsonImporter.cs                   # 从 JSON 导入 ScriptableObject（可选）
├── Prefabs/                             # 生成的 Card 预制体
├── Resources/
│   ├── Spells/                           # SpellData 资源
│   └── CardStyles/                       # CardStyleData 资源
└── Scripts/
    ├── Architecture/
    │   ├── Events/                       # EventManager + GameEvents
    │   ├── Input/                        # InputManager（硬件→语义事件）
    │   ├── Services/                     # ServiceLocator
    │   └── StateMachine/                 # IState + GameStateMachine
    ├── Core/                             # Spell/Card 核心机制
    ├── Data/                             # ScriptableObjects 与数据结构
    ├── Game/                             # 高层玩法逻辑
    │   ├── Controllers/                  # GameController（示例）
    │   ├── Initializer/                  # GameInitializer（创建/注册服务）
    │   ├── Inventory/                    # BackpackSystem
    │   └── States/                       # GameSetup/PlayerTurn/EnemyTurn
    ├── Managers/                         # SpellManager/CardManager
    └── UI/                               # UIManager（事件驱动 UI）
```

---

## 快速开始与生成器 (Editor)

### 场景最小配置
1) 在空场景创建 `_App` GameObject；
2) 给 `_App` 添加 `GameInitializer` 与 `GameStateMachine` 组件；
3) 将 `_App` 自身拖到 `GameInitializer.stateMachine` 字段；
4) 可选：添加 `GameController` 到任意对象（示例使用）。

提示：`GameInitializer` 会自动创建并注册 `InputManager/SpellManager/CardManager/UIManager` 等服务；`BackpackSystem` 作为纯 C# 服务直接注册。

### 一键生成内容：CardCore Generator

打开窗口：菜单 `CardCore/生成器`（快捷键 Ctrl/Cmd + Shift + G）。

窗口包含 3 个页签：
1) 法术数据
   - 填写 `id/name/type/manaCost/shape(0,0;0,1)/description`
   - Base：选择 `action`
   - Value：`value/locked`
   - Modifier：`operation/direction/range/targetTypes(多选)`
   - Global：可选 `luaScript`
   - 点击“创建 法术数据”→ 输出到 `Assets/Resources/Spells/*.asset`

2) 卡样式
   - 填写 `styleId/description/cardCost`
   - `container` 与 `executionSequence` 采用 `x,y;...` 文本（例：`1,1;1,2;1,3;...`）
   - 点击“创建 卡样式数据”→ 输出到 `Assets/Resources/CardStyles/CardStyle_{id}.asset`

3) 卡牌预制体
   - 选择 `CardStyleData`
   - 填写预制体名称（可空，默认 `Card_{styleId}`）
   - 点击“创建 卡牌预制体”→ 输出到 `Assets/Prefabs/*.prefab`，并写入 `Card` 组件字段

目录保障：生成器会确保 `Assets/Resources/Spells`、`Assets/Resources/CardStyles`、`Assets/Prefabs` 自动存在。

---

## 事件与数据流示例

1) 结束回合（玩家按下空格）
- InputManager 检测 Space → 触发 `GameEvents.OnEndTurnPressed`
- PlayerTurnState 监听该事件 → 切换至 EnemyTurnState

2) 执行卡牌（由 GameController 驱动或 UI 按钮触发）
- 从 BackpackSystem 获取激活 Card → `card.ExecuteSpells()`
- Card：收集 Value → 应用 Modifier → 执行 Base/Global → 返回 `List<SpellResult>`
- Card 广播 `OnCardExecuted` 事件 → UIManager/日志/音频 各自响应

3) 新玩法模块接入建议
- 先定义公共“事件/服务”接口，再实现逻辑类，尽量避免直接引用现有模块
- 在 `GameInitializer` 注册服务；使用处通过 `ServiceLocator.Get<T>()` 获取

---

## 扩展示例：新增“法力系统”

1) 新建 `PlayerManaSystem`（纯 C# 服务），提供 `TrySpendMana/Regenerate`，在 `GameInitializer` 注册；
2) 在 `Card.ExecuteSpells()` 里获取服务并校验 `GetTotalManaCost()`；
3) 通过 `EventManager` 广播 `OnManaChanged`，`UIManager` 监听更新显示。

---

## 常见问题 (FAQ)

Q: 生成器的坐标/形状格式是什么？
A: 使用 `x,y;...`。如单格 `0,0`，水平两格 `0,0;0,1`。

Q: 运行时报找不到资源？
A: 确保资源位于 `Assets/Resources/...`，并与 `SpellManager/CardManager` 的加载路径一致。

Q: 如何支持手柄/触摸？
A: 在 `InputManager` 增加按键/手柄/触摸映射，并触发同名 `GameEvents`。其他模块无需修改。
