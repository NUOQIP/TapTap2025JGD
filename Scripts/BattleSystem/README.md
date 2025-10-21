# BattleSystem 接口说明

本模块实现回合制 + 时间轴的战斗系统。

包含：
- `BattleSystem.py`：战斗主流程（回合、时间轴执行、胜负判定、日志等）
- `TimeLine.py`：时间轴（卡牌放置、冲突检测、推进/执行、查询接口）
- `Unit.py` & `Buff.py`：单位与 Buff 数据结构与行为

## 1. 核心概念

- 回合（Turn）：每次 `start_turn()` 会创建一个全新的 `Timeline` 并清空其内容
- 时间轴（Timeline）：按离散时间点推进；卡牌在 `end_time` 触发执行
- 结束条件：当任一方死亡（或双方同时死亡）立即结束战斗；或超过最大回合数判平局

## 2. BattleSystem

类名：`BattleSystem`

构造：
```python
BattleSystem(player: Unit, enemy: Unit, timeline_length=10, max_turns=99)
```

主要方法：
- 战斗流程
  - `start_battle()`：初始化状态，进入第 1 回合
  - `end_battle(result: BattleState)`：结束战斗并回调
  - `check_battle_end() -> bool`：检查是否结束（胜/负/平局/最大回合数）
- 回合控制
  - `start_turn()`：开始回合（重置时间轴、触发回合开始事件、更新 Buff）
  - `end_turn()`：回合结束（触发回合结束事件，若未结束则 `next_turn()`）
  - `next_turn()`：进入下一回合
- 时间轴交互
  - `player_action(card, time) -> bool`：玩家将卡牌放入时间轴
  - `enemy_action(card, time) -> bool`：敌人将卡牌放入时间轴
  - `execute_timeline()`：执行整条时间轴（内部循环推进 `Timeline.advance_timeline()` 至结束）
  - `reset_timeline()`：以 `timeline_length` 新建时间轴
- 参数/日志
  - `get_battle_params() -> dict`：返回当前战斗参数
  - `set_battle_params(**kwargs)`：设置最大回合数/时间轴长度
  - `log_message(msg)`/`get_battle_log()`：日志记录与获取
  - `register_battle_end_callback(callback)`：注册战斗结束回调

枚举：
```python
class BattleState(Enum):
    NOT_STARTED = 0
    IN_PROGRESS = 1
    PLAYER_WIN = 2
    PLAYER_LOSE = 3
    DRAW = 4
```

## 3. Timeline

类名：`Timeline`

构造：
```python
Timeline(timeline_length=10, target=None)
```

属性：
- `timeline_length: int`：长度
- `timeline_queue: list[int]`：时间轴槽位（0=空；>0 表示 card_queue 中的索引+1）
- `card_queue: list[dict]`：放入的卡牌信息（`{'card', 'start_time', 'end_time'}`）
- `current_time: int`：当前时间点
- `target: Any`：默认目标（执行卡牌时透传给 `Card.exec_spell(target)`）

方法：
- 放置/维护
  - `add_card_to_timeline(card, time) -> bool`：按持续时间（执行法术数量）检查冲突并放置
  - `remove_from_timeline(card) -> bool`：移除卡牌
  - `clear_timeline()`：清空时间轴
- 推进/执行
  - `execute_timeline(target=None)`：在当前时间点执行到期卡牌（可覆盖默认 target）
  - `advance_timeline(target=None) -> int`：时间+1并执行
- 查询
  - `get_timeline() -> int`：当前时间
  - `get_during_card() -> list[Card]`：当前处于执行区间的卡牌
  - `get_all_cards() -> list[dict]`：所有卡牌信息
  - `get_events_at_time(time) -> list[Card]`：指定时间正在执行的卡牌
  - `get_ending_cards_at_time(time) -> list[Card]`：指定时间结束的卡牌
  - `get_timeline_visual() -> str`：可视化字符串
  - `is_empty() -> bool`：是否为空
  - `get_available_slots() -> list[tuple[int,int]]`：空闲时间段区间
  - `reset_to_time(time) -> bool`：重置当前时间

执行语义：
- 卡牌的 `end_time` 与 `backpack_exec` 中触发法术数量一致
- 当 `current_time == end_time` 时在 `execute_timeline` 内触发 `card.exec_spell(target)`

## 4. Unit / Buff

- `Unit`
  - 属性：`name|max_hp|hp|shield|buffs`
  - 方法：
    - `take_damage(amount) -> int`：优先消耗护盾再扣血
    - `add_shield(amount)`：增加护盾
    - `add_buff(buff)/remove_buff(buff)`：增删 buff
    - `has_buff(buff_type) -> bool`：是否拥有某类型 buff
    - `update_buffs()`：回合推进时更新 buff 持续时间并清除过期
    - `heal(amount) -> int`：恢复生命
    - `get_status() -> dict`：获取状态
    - `is_alive() -> bool`：是否存活
- `Buff`
  - 属性：`name|buff_type|value|duration`
  - 方法：`update()`/`is_expired()`，以及可读字符串表示

## 5. 典型流程示例

```python
from BattleSystem.BattleSystem import BattleSystem
from BattleSystem.Unit import Unit
from CardSystem.Card import Card

player = Unit("勇者", 100, shield=20)
enemy = Unit("史莱姆", 60, shield=10)

bs = BattleSystem(player, enemy, timeline_length=8, max_turns=5)
bs.start_battle()

# 放置卡牌
c1 = Card(1, "火球", value=10)
bs.player_action(c1, time=2)

# 执行时间轴
bs.execute_timeline()
```

## 6. 扩展建议
- 在 `BattleSystem.reset_timeline()` 时，根据双方关系传入 `target`（如本回合进攻方/防守方）
- 在 `Card.exec_spell` 中解析具体 spell 效果并调用 `BattleSystem.calculate_damage/heal/buff`
- 扩展 `SpellStrategy` 映射以覆盖更多类型与自定义字段
