# BattleSystem 模块接口

## 1. 核心类与职责

- **`BattleSystem`**: 战斗流程控制器。管理战斗状态、回合、时间轴和单位交互。
- **`Unit`**: 战斗单位的数据模型。封装了单位的属性（HP、护盾）和状态（Buffs）。
- **`Buff`**: 状态效果的数据模型。定义了Buff的类型、值和持续时间。
- **`TimeLine`**: 时间轴管理器。处理卡牌的放置、冲突检测和按时执行。

---

## 2. `BattleSystem` API

### 属性

- `player: Unit`: 玩家单位实例。
- `enemy: Unit`: 敌人单位实例。
- `battle_state: BattleState`: 当前战斗状态 (`Enum`)。
- `current_turn: int`: 当前回合数。
- `timeline: Timeline`: 当前回合的时间轴实例。

### 核心方法

- `start_battle()`: 启动战斗，进入第一回合。
- `end_battle(result: BattleState)`: 强制结束战斗并触发回调。
- `player_action(card: Card, time: int) -> bool`: 玩家放置卡牌到时间轴。
- `enemy_action(card: Card, time: int) -> bool`: 敌人放置卡牌到时间轴。
- `execute_timeline()`: 执行当前时间轴上的所有事件，执行完毕后自动调用 `end_turn()`。

### 内部流程方法

- `start_turn()`: 回合开始。重置时间轴，更新单位Buffs。
- `end_turn()`: 回合结束。检查战斗是否终结，若否则进入下一回合。
- `check_battle_end() -> bool`: 检查任一单位是否死亡或是否达到最大回合数。

---

## 3. `Unit` API

### 属性

- `hp: int`: 当前生命值。
- `max_hp: int`: 最大生命值。
- `shield: int`: 当前护盾值。
- `buffs: list[Buff]`: Buff实例列表。

### 方法

- `take_damage(amount: int) -> int`: 对单位造成伤害，优先扣除护盾。返回实际扣除的HP。
- `add_shield(amount: int)`: 增加护盾。
- `heal(amount: int) -> int`: 恢复生命值。返回实际恢复量。
- `add_buff(buff: Buff)`: 添加Buff。
- `update_buffs()`: 更新所有Buff的持续时间，并移除已过期的Buff。
- `is_alive() -> bool`: 判断单位是否存活。

---

## 4. `TimeLine` API

### 属性

- `timeline_length: int`: 时间轴的总长度。
- `current_time: int`: 时间轴的当前时间点。
- `card_queue: list[dict]`: 存储已放置卡牌信息的队列，格式为 `{'card': Card, 'start_time': int, 'end_time': int}`。

### 方法

- `add_card_to_timeline(card: Card, time: int) -> bool`: 将卡牌放置到时间轴的指定时间点。
  - 放置的持续时间由 `card.get_exec_spell_count()` 决定。
  - 会进行冲突检测。
- `advance_timeline()`: 将时间轴推进一个单位时间，并执行在新时间点上到期的卡牌。
- `execute_timeline(target: Unit)`: 在当前时间点，执行所有 `end_time` 与 `current_time` 匹配的卡牌效果。
- `get_events_at_time(time: int) -> list[Card]`: 获取在指定时间点处于活动状态的卡牌列表。
- `get_available_slots() -> list[tuple[int, int]]`: 返回时间轴上所有空闲的时间段。

---

## 5. 核心交互流程

1.  `BattleSystem.start_battle()` 初始化战斗。
2.  外部AI或玩家控制器调用 `BattleSystem.player_action()` / `enemy_action()` 将 `Card` 对象放置到 `Timeline` 上。
3.  `Timeline.add_card_to_timeline()` 根据卡牌的执行时长（`get_exec_spell_count`）检查冲突并占据时间槽。
4.  外部调用 `BattleSystem.execute_timeline()`。
5.  `BattleSystem` 循环调用 `Timeline.advance_timeline()`，推进时间。
6.  在每个时间点，`Timeline` 检查是否有卡牌的 `end_time` 到达，若有则调用 `card.exec_spell(target)`。
7.  `card.exec_spell()` 触发法术效果，通过 `target` (即 `Unit` 对象) 调用 `take_damage`, `add_buff` 等方法，改变战斗状态。
8.  时间轴执行完毕后，`BattleSystem.end_turn()` 检查胜负，若无则 `start_turn()` 进入下一回合，循环此过程。
