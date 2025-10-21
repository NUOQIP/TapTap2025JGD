# CardSystem 接口说明

本模块负责卡牌、法术、随机生成等逻辑，包含以下子模块：
- `Card.py`：卡牌数据结构与背包（九宫格/5x5）放置逻辑、执行路径与执行接口
- `Spell.py`/`SpellStrategy.py`：法术数据、类型、形状与执行策略
- `CardGenerator.py`：按规则生成随机卡牌（数值词条大小权重、执行路径选择、随机附加词条）
- `ExecPaths/exec_paths.json`：执行路径配置（按长度划分）
- `Spells/spells.json`：法术池（示例）

## 1. Card

类名：`Card`

核心属性：
- `card_id: int` 卡牌编号
- `card_name: str` 名称
- `card_value: int` 数值（由 number 法术决定）
- `backpack_active: list[list[int]]` 5x5 背包激活矩阵（0=无,1=空闲,2=占用），默认中心 3x3 有效
- `backpack_content: list[[Spell, (x,y), rotation]]` 已放置的词条
- `backpack_content_id: list[list[int]]` 每格对应的词条索引（-1 表示无）
- `backpack_exec: list[[x,y]]` 执行路径上的格坐标（相对背包原点）

核心方法：
- `__init__(card_id, card_name, value=5, value_location=(1,1))`
  - 初始化并放置一个小矩形 number 词条，数值为 `value`
- `append_spell_location(spell, location: (x,y), rotation=0) -> bool`
  - 按形状坐标放置词条。自动进行合法性/占用检查。
- `remove_spell_location(location: (x,y)) -> bool`
  - 移除某个位置上的整个词条（通过 content_id 反查）
- `get_exec_spell_list() -> list[Spell]`
  - 遍历 `backpack_exec` 取触发型法术，去重
- `get_exec_spell_count() -> int`
  - 执行路径上触发型法术数量（可作为施法时间）
- `exec_spell(target=None) -> None`
  - 执行卡牌：先执行非触发法术（去重，不含 number），再执行执行路径上的触发法术
  - `target` 将一路透传到法术策略 `strategy.execute(self, target)`
- `get_card_value() -> int`
  - 读取唯一的 number 法术值
- `check_spell() -> bool`
  - 背包内有且仅有一个 number 法术

注意：
- 放置/删除会维护 `backpack_active` 与 `backpack_content_id` 一致性
- `backpack_exec` 默认为 `[[1,1],[1,2],[1,3]]`，可被 `CardGenerator` 覆盖

## 2. Spell / SpellStrategy

- `SpellType`：`number|damage|draw|discard|buff|muti|passive|special`
- `SpellShape`：`small_rect|line_2|line_3|line_4|...`（俄罗斯方块式）
- `Spell` 关键方法：
  - `read_spell(spell_id)`：从 `Spells/spells.json` 读取并完成枚举转换
  - `get_shape_coords()`：返回形状相对坐标
  - `execute(target=None)`：根据 `SPELL_STRATEGY_MAP` 调用策略
- `SpellStrategy`（示例）：`DamageSpellStrategy/DrawSpellStrategy/...`
  - 接口：`execute(self, spell, target)`

## 3. CardGenerator

类名：`CardGenerator`

用途：按规则随机生成卡牌（九宫格布局）。

关键方法：
- `generate_card(card_id_start=1000, name_prefix="生成卡") -> Card`
  - 流程：
    1) 抽取数值词条大小 `size`，权重 `1:50% | 2:30% | 3:20%`
    2) 随机数值 `value`（示例 5~15，可按需改）
    3) 放置 number 词条（形状随 `size`：1=small_rect, 2=line_2, 3=line_3），若失败，保留原始默认
    4) 根据 `size` 选择执行路径（3/4/5格）并覆盖到 `card.backpack_exec`
    5) 随机附加若干触发型词条（来自 `Spells/spells.json` 的 id [1,2,3]）
- 批量：`generate_cards(batch=1, seed=None) -> list[Card]`

可配置：
- 执行路径表：`ExecPaths/exec_paths.json`
- 词条池：`Spells/spells.json`

## 4. 数据文件

- `ExecPaths/exec_paths.json`
  - 键为路径长度（"3"/"4"/"5"），值为路径坐标数组集合
- `Spells/spells.json`
  - 示例法术：火球、抽牌、暴击火球

## 5. 示例用法

```python
from CardSystem.CardGenerator import CardGenerator

cg = CardGenerator()
card = cg.generate_card()
print(card.card_name, card.card_value, card.backpack_exec)
```

或批量：

```python
from CardSystem.CardGenerator import generate_cards
cards = generate_cards(batch=5, seed=42)
```
