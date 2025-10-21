# CardSystem 模块接口

## 1. 核心类与职责

- **`Card`**: 卡牌的核心数据结构。内部维护一个 5x5 的 "背包" (`backpack`)，用于装配法术。
- **`Spell`**: 法术的数据模型。定义了法术的形状、类型和效果参数。
- **`SpellStrategy`**: 法术效果的执行策略。通过策略模式实现不同类型法术的具体逻辑。
- **`CardGenerator`**: 卡牌生成器。根据预设规则和 `json` 配置文件程序化生成卡牌。
- **`CardSystem`**: 牌库管理器。负责处理抽牌、弃牌、洗牌等操作。

---

## 2. `Card` API

### 核心属性

- `backpack_active: list[list[int]]`: 5x5 矩阵，定义背包中可用的格子 (1: 可用, 0: 不可用, 2: 已占用)。
- `backpack_content: list`: 存储已放置的 `Spell` 对象及其位置和旋转信息。
- `backpack_content_id: list[list[int]]`: 5x5 矩阵，映射每个格子属于哪个 `Spell` 实例。
- `backpack_exec: list[list[int]]`: 定义卡牌的执行路径，路径上的法术将在卡牌执行时被触发。

### 核心方法

- `append_spell_location(spell: Spell, location: tuple, rotation: int = 0) -> bool`: 将一个 `Spell` 放置到背包的指定位置。
  - 会根据 `spell.get_shape_coords()` 和旋转角度进行碰撞检测。
- `remove_spell_location(location: tuple) -> bool`: 移除指定位置上的 `Spell`。
- `exec_spell(target: Unit = None)`: 执行卡牌效果。
  - **执行顺序**:
    1.  执行所有非触发型法术（`spell_trigger=False`）。
    2.  执行执行路径 (`backpack_exec`) 上的所有触发型法术（`spell_trigger=True`）。
- `get_exec_spell_count() -> int`: 获取执行路径上的触发型法术数量。此值通常用作卡牌在时间轴上的施法时间。
- `get_card_value() -> int`: 获取卡牌的基础数值（由背包内唯一的 `number` 类型法术决定）。

---

## 3. `Spell` & `SpellStrategy` API

### `Spell`

- **构造函数**: `Spell(spell_id: int)` 从 `Spells/spells.json` 加载法术数据。
- **属性**:
  - `spell_type: SpellType`: 法术类型 (`Enum`)，如 `damage`, `draw`。
  - `spell_shape: SpellShape`: 法术形状 (`Enum`)，如 `small_rect`, `line_3`。
  - `spell_value: int`: 法术效果的数值。
  - `spell_trigger: bool`: 是否为触发型法术。
- **方法**:
  - `get_shape_coords() -> list[tuple]`: 获取法术形状对应的相对坐标。
  - `execute(target: Unit, card: Card)`: 调用对应的 `SpellStrategy` 来执行效果。

### `SpellStrategy`

- **接口**: `SpellEffectStrategy.execute(spell: Spell, target: Unit, card: Card)`
- **实现**: `DamageSpellStrategy`, `DrawSpellStrategy` 等。
  - `DamageSpellStrategy`: 从 `card.get_card_current_value()` 获取伤害值，并对 `target` 调用 `take_damage`。
  - 其他策略类似，实现各自的效果逻辑。

---

## 4. `CardGenerator` API

- **构造函数**: `CardGenerator(rng: random.Random | None = None)`
- **核心方法**: `generate_card(...) -> Card`
  - **生成逻辑**:
    1.  根据权重 (`VALUE_SIZE_WEIGHTS`) 决定数值法术的大小。
    2.  从 `ExecPaths/exec_paths.json` 中为该大小选择一个执行路径 (`backpack_exec`)。
    3.  在卡牌背包中寻找一个有效位置放置数值法术。
    4.  从 `Spells/spells.json` 中随机选择一些触发型法术，并尝试将它们随机放置在背包的空余位置。

---

## 5. 数据文件

- **`Spells/spells.json`**: 法术定义数据库。
  - `spell_id`: 唯一标识符。
  - `spell_type`, `spell_shape`, `spell_value`, `spell_trigger` 等。
- **`ExecPaths/exec_paths.json`**: 执行路径数据库。
  - 按路径长度（如 "3", "4"）组织，值为坐标数组列表。
