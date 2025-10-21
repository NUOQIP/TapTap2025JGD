# CardCore 核心模块架构

## 1. 模块划分

- **`BattleSystem`**: 战斗逻辑层。负责战斗流程、状态管理和单位交互。
- **`CardSystem`**: 卡牌定义与管理层。负责卡牌的数据结构、效果执行和生命周期管理。
- **`main.py`**: 应用程序入口及各系统的主协调器。

## 2. 核心数据流与交互

```
+-----------------+      +------------------+      +-----------------+
|   Controller    |----->|  BattleSystem    |<---->|      Unit       |
| (AI / Player)   |      +------------------+      +-----------------+
+-----------------+      | place card       |      | hp, shield,     |
        |                | execute timeline |      | buffs           |
        |                +------------------+      +-----------------+
        |                        |
        |                        v
        |                +------------------+
        |                |     Timeline     |
        |                +------------------+
        |                        | executes
        v                        v
+-----------------+      +------------------+      +-----------------+
|  CardSystem     |<---->|       Card       |----->|      Spell      |
+-----------------+      +------------------+      +-----------------+
| deck, hand,     |      | backpack,        |      | type, shape,    |
| discard         |      | exec_spell()     |      | value           |
+-----------------+      +------------------+      +-----------------+
```

1.  **战斗启动**:
    - `Controller` 创建 `BattleSystem` 实例，并传入 `Unit` 对象。
    - `BattleSystem` 初始化 `Timeline`。

2.  **玩家/AI行动**:
    - `Controller` 从 `CardSystem` 获取 `Card` 对象。
    - `Controller` 调用 `BattleSystem.player_action(card, time)` 将卡牌放置到时间轴。

3.  **时间轴执行**:
    - `Controller` 调用 `BattleSystem.execute_timeline()`。
    - `BattleSystem` 驱动 `Timeline` 前进。
    - `Timeline` 在卡牌的指定结束时间点调用 `card.exec_spell(target_unit)`。

4.  **卡牌效果结算**:
    - `Card` 对象根据其内部的 `backpack_exec` 路径，依次执行路径上的 `Spell`。
    - 每个 `Spell` 通过其 `SpellStrategy` 对 `target_unit` 执行具体操作（如 `take_damage`, `add_buff`）。

5.  **战斗结束**:
    - `Unit` 状态的改变（如 `hp <= 0`）被 `BattleSystem` 在 `end_turn` 时检测到。
    - `BattleSystem` 改变战斗状态，流程结束。

## 3. 模块职责

### `BattleSystem`
- **输入**: `Card` 对象和放置时间 `time`。
- **输出**: 战斗结果 (`BattleState`)。
- **核心逻辑**: 维护一个状态机，管理 `NOT_STARTED`, `IN_PROGRESS`, `PLAYER_WIN`, `PLAYER_LOSE` 等状态。将时间相关的事件委托给 `Timeline`。

### `CardSystem`
- **输入**: 卡牌操作请求（抽牌、弃牌）。
- **输出**: `Card` 对象实例。
- **核心逻辑**:
    - `Card`: 复合对象，聚合了多个 `Spell`。其核心方法 `exec_spell` 是效果结算的入口。
    - `CardGenerator`: 工厂模式，用于根据规则创建复杂的 `Card` 对象。
    - `Spell` / `SpellStrategy`: 策略模式，将法术的定义与执行解耦。

详细的类与方法接口请参见各模块下的 `README.md`。
