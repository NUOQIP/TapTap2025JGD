# 核心系统 API 文档

## 目录
1. [CardSystem - 卡牌系统](#cardsystem---卡牌系统)
2. [Card - 卡牌](#card---卡牌)
3. [BattleSystem - 战斗系统](#battlesystem---战斗系统)
4. [Timeline - 时间轴](#timeline---时间轴)
5. [Unit - 单位](#unit---单位)

---

## CardSystem - 卡牌系统

**命名空间**: `CardCore.CardSystem`

### 属性

| 属性 | 类型 | 访问权限 | 说明 |
|------|------|----------|------|
| `Deck` | `List<Card>` | `public get, private set` | 牌库 |
| `DiscardPile` | `List<Card>` | `public get, private set` | 弃牌堆 |
| `Hand` | `List<Card>` | `public get, private set` | 手牌 |

### 方法

#### `Draw(int amount = 1)`
从牌库抽牌到手牌
- **参数**: 
  - `amount` (int, 默认1): 抽牌数量
- **返回**: `List<Card>` - 抽到的卡牌列表
- **说明**: 
  - 如果牌库为空，自动调用`Shuffle()`洗牌
  - 洗牌后如果牌库仍为空，停止抽牌

#### `Discard(int handIndex)`
将手牌中指定索引的卡牌丢弃到弃牌堆
- **参数**: 
  - `handIndex` (int): 手牌索引（0-based）
- **返回**: `Card` - 被丢弃的卡牌，失败返回null
- **说明**: 索引超出范围返回null

#### `Play(int handIndex, Unit target)`
打出手牌中指定索引的卡牌，执行法术效果后丢弃
- **参数**: 
  - `handIndex` (int): 手牌索引
  - `target` (Unit): 目标单位
- **返回**: `Card` - 被打出的卡牌，失败返回null

#### `Shuffle()`
洗牌
- **说明**: 
  - 将弃牌堆所有卡牌加入牌库
  - 清空弃牌堆
  - 随机打乱牌库顺序

---

## Card - 卡牌

**命名空间**: `CardCore.CardSystem`

### 属性

| 属性 | 类型 | 访问权限 | 说明 |
|------|------|----------|------|
| `CardId` | `int` | `public get, private set` | 卡牌ID |
| `CardName` | `string` | `public get, private set` | 卡牌名称 |
| `CurrentValue` | `int` | `public get, set` | 当前数值 |
| `BackpackExec` | `List<Vector2Int>` | `public get, set` | 执行路径坐标列表 |

### 构造函数

```csharp
Card(int cardId, string cardName, int value = 5, Vector2Int? valueLocation = null)
```
- **参数**:
  - `cardId`: 卡牌ID
  - `cardName`: 卡牌名称
  - `value`: 初始数值（默认5）
  - `valueLocation`: 数值法术位置（默认(1,1)）

### 核心方法

#### `ExecSpell(Unit target = null)`
执行卡牌上的所有法术
- **参数**: 
  - `target` (Unit, 可选): 目标单位
- **说明**: 
  - 先执行所有非触发、非数值法术
  - 再按执行路径执行触发类法术
  - 自动更新`CurrentValue`

#### `GetCardValue()`
获取卡牌的数值
- **返回**: `int` - 卡牌数值（背包中Number类型法术的值）

#### `GetExecSpellCount()`
获取卡牌在时间轴上占用的时间槽数量
- **返回**: `int` - 执行路径上的触发类法术数量
- **重要**: 用于计算卡牌在时间轴上的持续时间

#### `GetExecSpellList()`
获取执行路径上的所有触发类法术
- **返回**: `List<Spell>` - 触发类法术列表
- **说明**: 按`BackpackExec`路径顺序返回，去重

#### `AppendSpellLocation(Spell spell, Vector2Int location, int rotation = 0)`
在背包指定位置添加法术
- **参数**:
  - `spell` (Spell): 要添加的法术
  - `location` (Vector2Int): 放置位置
  - `rotation` (int): 旋转角度（0/90/180/270）
- **返回**: `bool` - 成功返回true，失败返回false
- **说明**: 检查位置是否合法、是否与现有法术冲突

#### `RemoveSpellLocation(Vector2Int location)`
移除背包指定位置的法术
- **参数**: 
  - `location` (Vector2Int): 要移除的位置
- **返回**: `bool` - 成功返回true，失败返回false

---

## BattleSystem - 战斗系统

**命名空间**: `CardCore.BattleSystem`

### 枚举

```csharp
enum BattleState
{
    NotStarted,   // 未开始
    InProgress,   // 进行中
    PlayerWin,    // 玩家胜利
    PlayerLose,   // 玩家失败
    Draw          // 平局
}
```

### 属性

| 属性 | 类型 | 访问权限 | 说明 |
|------|------|----------|------|
| `Player` | `Unit` | `public get, private set` | 玩家单位 |
| `Enemy` | `Unit` | `public get, private set` | 敌人单位 |
| `State` | `BattleState` | `public get, private set` | 战斗状态 |
| `CurrentTurn` | `int` | `public get, private set` | 当前回合数 |
| `Round` | `int` | `public get, private set` | 当前轮数 |
| `MaxTurns` | `int` | `public get, set` | 最大回合数 |
| `TimelineLength` | `int` | `public get, set` | 时间轴长度 |
| `CurrentTimeline` | `Timeline` | `public get, private set` | 当前时间轴 |
| `BattleLog` | `List<string>` | `public get, private set` | 战斗日志 |
| `IsGameOver` | `bool` | `public get` | 游戏是否结束 |

### 事件

```csharp
event Action<BattleState> OnBattleEnd
```
战斗结束时触发

### 构造函数

```csharp
BattleSystem(Unit player, Unit enemy, int timelineLength = 10, int maxTurns = 99)
```

### 核心方法

#### `StartBattle()`
开始战斗
- **说明**: 初始化战斗状态，开始第一回合

#### `EndTurn()`
结束当前回合
- **说明**: 
  - 应用回合结束Buff效果
  - 检查战斗是否结束
  - 进入下一回合

#### `PlaceCard(string actorName, Card card, int time)`
在时间轴上放置卡牌
- **参数**:
  - `actorName` (string): 行动者名称（用于日志）
  - `card` (Card): 要放置的卡牌
  - `time` (int): 放置的时间点
- **返回**: `bool` - 成功返回true
- **说明**: 内部调用`Timeline.AddCardToTimeline()`

#### `PlayerAction(Card card, int time)`
玩家放置卡牌
- **参数**: 同`PlaceCard()`，但actorName固定为"Player"
- **返回**: `bool` - 成功返回true

#### `EnemyAction(Card card, int time)`
敌人放置卡牌
- **参数**: 同`PlaceCard()`，但actorName固定为"Enemy"
- **返回**: `bool` - 成功返回true

#### `RemoveCardFromTimeline(int timeSlot, bool isPlayer)`
从时间轴移除卡牌
- **参数**:
  - `timeSlot` (int): 时间槽索引
  - `isPlayer` (bool): 是否为玩家的卡牌
- **返回**: `bool` - 成功返回true
- **说明**: 查找时间槽上的卡牌并移除

#### `ExecuteTimeline()`
执行时间轴
- **说明**: 
  - 推进时间轴直到结束
  - 执行所有卡牌效果
  - 自动结束回合

#### `GetTimeline()`
获取当前时间轴
- **返回**: `Timeline` - 当前时间轴对象

---

## Timeline - 时间轴

**命名空间**: `CardCore.BattleSystem`

### 属性

| 属性 | 类型 | 访问权限 | 说明 |
|------|------|----------|------|
| `TimelineLength` | `int` | `public get, private set` | 时间轴长度 |
| `CurrentTime` | `int` | `public get, private set` | 当前时间 |
| `Target` | `Unit` | `public get, set` | 默认目标单位 |

### 内部类

```csharp
class CardQueueItem
{
    public Card Card;       // 卡牌
    public int StartTime;   // 起始时间
    public int EndTime;     // 结束时间
}
```

### 构造函数

```csharp
Timeline(int timelineLength = 10, Unit target = null)
```

### 核心方法

#### `AddCardToTimeline(Card card, int time)`
⭐ **最重要的方法** - 将卡牌添加到时间轴
- **参数**:
  - `card` (Card): 要添加的卡牌
  - `time` (int): 起始时间槽
- **返回**: `bool` - 成功返回true，失败返回false
- **检查逻辑**:
  1. 检查起始时间是否合法（0 <= time < TimelineLength）
  2. 检查卡牌执行时间是否超出时间轴（time + card.GetExecSpellCount() <= TimelineLength）
  3. 检查所有需要占用的时间槽是否为空
- **占用规则**: 
  - 卡牌从`time`开始，占用`card.GetExecSpellCount()`个时间槽
  - 例如：time=2, GetExecSpellCount()=3，则占用槽位2、3、4

#### `RemoveFromTimeline(Card card)`
从时间轴移除指定卡牌
- **参数**: 
  - `card` (Card): 要移除的卡牌
- **返回**: `bool` - 成功返回true，未找到返回false
- **说明**: 
  - 清空该卡牌占用的所有时间槽
  - 重新索引后续卡牌

#### `ClearTimeline()`
清空时间轴
- **说明**: 
  - 重置所有时间槽
  - 清空卡牌队列
  - 重置当前时间为0

#### `AdvanceTimeline(Unit target = null)`
推进时间轴一个时间单位
- **参数**: 
  - `target` (Unit, 可选): 执行目标
- **返回**: `int` - 当前时间
- **说明**: 
  - CurrentTime+1
  - 执行当前时间结束的所有卡牌

#### `ExecuteTimeline(Unit target = null)`
执行当前时间的卡牌
- **参数**: 
  - `target` (Unit, 可选): 执行目标
- **说明**: 执行所有EndTime等于CurrentTime的卡牌

#### `GetCardAtTime(int time)`
获取指定时间槽上的卡牌
- **参数**: 
  - `time` (int): 时间槽索引
- **返回**: `Card` - 卡牌对象，没有返回null
- **说明**: 返回StartTime <= time < EndTime的第一张卡牌

#### `GetEventsAtTime(int time)`
获取指定时间所有正在执行的卡牌
- **参数**: 
  - `time` (int): 时间点
- **返回**: `List<Card>` - 卡牌列表

#### `GetEndingCardsAtTime(int time)`
获取在指定时间结束的所有卡牌
- **参数**: 
  - `time` (int): 时间点
- **返回**: `List<Card>` - 卡牌列表

---

## Unit - 单位

**命名空间**: `CardCore.BattleSystem`

### 属性

| 属性 | 类型 | 访问权限 | 说明 |
|------|------|----------|------|
| `Name` | `string` | `public get, private set` | 单位名称 |
| `MaxHp` | `int` | `public get, private set` | 最大生命值 |
| `Hp` | `int` | `public get, private set` | 当前生命值 |
| `Shield` | `int` | `public get, private set` | 护盾值 |
| `Buffs` | `IReadOnlyList<Buff>` | `public get` | Buff列表（只读） |

### 构造函数

```csharp
Unit(string name, int maxHp, int? hp = null, int shield = 0)
```
- **参数**:
  - `name`: 单位名称
  - `maxHp`: 最大生命值
  - `hp`: 初始生命值（默认等于maxHp）
  - `shield`: 初始护盾值（默认0）

### 核心方法

#### `TakeDamage(int amount)`
受到伤害
- **参数**: 
  - `amount` (int): 伤害值
- **返回**: `int` - 实际受到的伤害
- **计算顺序**:
  1. 应用防御Buff减伤
  2. 护盾抵消伤害
  3. 剩余伤害作用于生命值

#### `AddShield(int amount)`
增加护盾
- **参数**: 
  - `amount` (int): 护盾值

#### `Heal(int amount)`
治疗
- **参数**: 
  - `amount` (int): 治疗量
- **返回**: `int` - 实际治疗量
- **说明**: 生命值不会超过最大值

#### `IsAlive()`
检查是否存活
- **返回**: `bool` - Hp > 0返回true

#### `AddBuff(Buff buff)`
添加Buff
- **参数**: 
  - `buff` (Buff): Buff对象

#### `RemoveBuff(Buff buff)`
移除Buff
- **参数**: 
  - `buff` (Buff): Buff对象

#### `HasBuff(string buffType)` / `HasBuff(BuffType type)`
检查是否有指定类型的Buff
- **返回**: `bool`

#### `ApplyBuffs(BuffTrigger trigger)`
应用指定触发时机的所有Buff
- **参数**: 
  - `trigger` (BuffTrigger): 触发时机

#### `UpdateBuffs()`
更新所有Buff持续时间
- **说明**: 持续时间减1，为0的Buff自动移除

---

## 使用示例

### 1. 放置卡牌到时间轴（UI层调用）

```csharp
// 在CardView的OnEndDrag中
var gameManager = FindObjectOfType<GameManager>();
var timeline = gameManager.BattleSystem.CurrentTimeline;

// 使用核心API检查是否可以放置
bool canPlace = timeline.AddCardToTimeline(card, timeSlot);

if (canPlace)
{
    // 成功放置
    gameManager.PlayerCardSystem.Hand.Remove(card);
    timelineView.AttachCardToSlot(timeSlot, this);
}
else
{
    // 放置失败，返回原位置
    Debug.LogWarning("无法放置卡牌");
}
```

### 2. 从时间轴移除卡牌

```csharp
var timeline = gameManager.BattleSystem.CurrentTimeline;
bool removed = timeline.RemoveFromTimeline(card);

if (removed)
{
    // 返回手牌
    gameManager.PlayerCardSystem.Hand.Add(card);
    timelineView.RemoveCardFromSlot(timeSlotIndex);
}
```

### 3. 检查时间槽占用情况

```csharp
// 检查某个时间点是否有卡牌
Card cardAtTime = timeline.GetCardAtTime(5);
if (cardAtTime != null)
{
    Debug.Log($"时间槽5被卡牌{cardAtTime.CardName}占用");
}

// 获取卡牌占用的时间槽数量
int duration = card.GetExecSpellCount();
Debug.Log($"卡牌将占用{duration}个时间槽");
```

### 4. 执行时间轴

```csharp
// 方式1：一次性执行完整个时间轴
battleSystem.ExecuteTimeline();

// 方式2：逐步推进时间轴
while (timeline.CurrentTime < timeline.TimelineLength)
{
    timeline.AdvanceTimeline(targetUnit);
    // 可以在这里添加UI更新、动画等
}
```

### 5. 卡牌系统操作

```csharp
var cardSystem = gameManager.PlayerCardSystem;

// 抽牌
var drawnCards = cardSystem.Draw(3);  // 抽3张牌

// 洗牌
cardSystem.Shuffle();

// 打出卡牌（直接执行，不经过时间轴）
cardSystem.Play(handIndex: 0, target: enemy);

// 弃牌
cardSystem.Discard(handIndex: 2);
```

---

## 重要注意事项

### 1. 时间轴卡牌放置规则
- **卡牌占用时间**: 由`Card.GetExecSpellCount()`决定
- **起始位置**: 在`AddCardToTimeline(card, time)`中的`time`参数
- **结束位置**: `time + GetExecSpellCount()`
- **碰撞检测**: 必须所有占用的时间槽都为空才能放置

### 2. UI与核心代码集成
- **必须先调用核心API**: `Timeline.AddCardToTimeline()` 返回true后才能更新UI
- **不要在UI层做碰撞检测**: 所有碰撞检测由Timeline核心代码处理
- **状态同步**: UI只负责显示，数据状态由核心代码管理

### 3. 卡牌系统与时间轴的关系
- **CardSystem管理**: 牌库、手牌、弃牌堆
- **Timeline管理**: 已放置在时间轴上的卡牌
- **注意**: 放置到时间轴的卡牌应该从手牌中移除
- **注意**: 从时间轴移除的卡牌应该返回手牌

### 4. 执行时机
- **卡牌放置**: 在回合开始阶段
- **时间轴执行**: 在回合结束时调用`ExecuteTimeline()`
- **卡牌效果**: 在`EndTime`等于`CurrentTime`时执行

---

## 版本信息
- **文档版本**: 1.1
- **创建日期**: 2025年10月28日
- **最后更新**: 2025年10月28日
- **适用代码版本**: Card Battle System v1.1

---

## 附录：时间轴UI同步机制

### 卡牌挂载流程（UI → 核心 → UI）

1. **用户拖拽卡牌到时间轴**
   - `CardView.OnEndDrag()` 检测到卡牌放置在时间轴上

2. **UI层预检查**（防御性编程）
   - 检查目标槽位及其后续槽位（根据`GetExecSpellCount()`）是否被占用
   - 如果有任何槽位被占用 → 播放失败动画，返回原位置

3. **核心API同步**
   - 调用 `Timeline.AddCardToTimeline(card, timeSlot)`
   - 核心代码进行完整的碰撞检测和合法性验证
   - 如果失败 → 播放失败动画，返回原位置

4. **UI层更新**（仅在核心API返回true后）
   - 调用 `TimelineView.AttachCardToSlot(startTimeSlot, cardView)`
   - 标记所有占用的槽位（`TimeSlotUI.IsOccupied = true`）
   - 为每个被占用的槽位播放高亮动画（波浪效果）
   - 将卡牌UI显示在起始槽位
   - 播放卡牌缩小动画（缩放到0.5倍）

5. **视觉反馈**
   - 被占用的槽位改变颜色（玩家=蓝色，敌人=红色）
   - 槽位播放高亮/脉冲动画
   - 卡牌播放冲击效果
   - 其他卡牌无法再挂载到已占用的槽位

### 卡牌移除流程（核心 → UI）

1. **用户拖拽卡牌离开时间轴**
   - `CardView.OnEndDrag()` 检测到卡牌离开时间轴区域

2. **核心API同步**
   - 调用 `Timeline.RemoveFromTimeline(card)`
   - 核心代码清除该卡牌在时间轴上的所有占用

3. **UI层更新**
   - 调用 `TimelineView.RemoveCardFromSlot(startTimeSlot)`
   - 清除所有被占用的槽位标记（`TimeSlotUI.IsOccupied = false`）
   - 为每个槽位播放释放动画
   - 恢复槽位为空闲状态（灰色）
   - 播放卡牌放大和上浮动画

4. **卡牌返回手牌**
   - 添加回 `CardSystem.Hand`
   - UI更新手牌显示

### 槽位占用检测机制

**双重检测保护**：
1. **UI层检测** - 快速预检查，提供即时反馈
   - `TimeSlotUI.IsOccupied` 布尔标记
   - 在 `AttachCard()` 中检查
   - 在拖拽时预检查目标范围

2. **核心层检测** - 权威验证
   - `Timeline.AddCardToTimeline()` 完整逻辑
   - 检查时间槽是否为空
   - 检查是否超出时间轴范围
   - 检查所有占用的槽位

**为什么需要双重检测？**
- UI层检测：快速反馈，避免不必要的核心API调用
- 核心层检测：权威验证，确保数据一致性
- 防御性编程：即使UI层有bug，核心层也能保证数据正确

### 动画系统集成

**TimeSlotAnimator动画**：
- `PlayHighlight()` - 槽位被占用时的高亮动画
- `PlayUnhighlight()` - 槽位释放时的动画
- `PlayCardPlaced()` - 卡牌放置成功的冲击效果
- `PlayCardRemoved()` - 卡牌移除的弹性恢复
- `PlayPulse()` - 持续脉冲效果
- `PlayShake()` - 错误提示的摇晃

**CardView动画**：
- `PlayAttachToSlotAnimation()` - 卡牌挂载动画（缩小到0.5倍）
- `PlayRemoveFromSlotAnimation()` - 卡牌移除动画（放大+上浮，无旋转）
- `PlayPlacementFailedAnimation()` - 放置失败动画（摇晃+红闪）

### 关键代码位置

```csharp
// CardView.cs - 卡牌放置
private void OnCardPlayedToTimeline(int timeSlot)
{
    // 1. UI层预检查
    if (slot.IsOccupied) { /* 失败处理 */ }
    
    // 2. 核心API同步
    bool canPlace = timeline.AddCardToTimeline(card, timeSlot);
    
    // 3. UI更新（仅在canPlace=true时）
    if (canPlace) {
        timelineView.AttachCardToSlot(timeSlot, this);
    }
}

// TimelineView.cs - UI层挂载
public void AttachCardToSlot(int startTimeSlot, CardView cardView)
{
    // 1. 检查所有槽位是否已占用
    for (int i = startTimeSlot; i < startTimeSlot + executionTime; i++) {
        if (timeSlots[i].IsOccupied) { return; }
    }
    
    // 2. 挂载卡牌UI
    timeSlots[startTimeSlot].AttachCard(cardView);
    
    // 3. 标记所有占用的槽位
    for (int i = startTimeSlot; i < startTimeSlot + executionTime; i++) {
        timeSlots[i].SetOccupied(color, isOccupied: true);
        PlaySlotOccupiedAnimation(i);  // 波浪动画
    }
}

// TimeSlotUI.cs - 单个槽位
public bool IsOccupied { get; private set; }

public void SetOccupied(Color color, bool isOccupied = true)
{
    this.isOccupied = isOccupied;
    backgroundImage.color = color;
}
```

### 常见问题排查

**Q: 卡牌可以重复挂载到同一槽位？**
- 检查 `TimeSlotUI.IsOccupied` 是否正确设置
- 检查 `AttachCardToSlot()` 中的占用检测逻辑

**Q: 移除卡牌后槽位仍然显示为占用？**
- 检查 `RemoveCardFromSlot()` 是否正确清除所有槽位
- 检查 `SetOccupied(color, false)` 是否被调用

**Q: 动画不播放？**
- 检查 `TimeSlotAnimator` 组件是否正确挂载
- 检查DOTween是否正确导入
- 查看Console是否有动画相关的错误

**Q: 核心API和UI状态不同步？**
- 确保所有UI操作都先调用核心API
- 检查 `AddCardToTimeline()` 和 `RemoveFromTimeline()` 的返回值
- 使用Debug.Log追踪同步流程

