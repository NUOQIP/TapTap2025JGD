using CardCore.BattleSystem;
using CardCore.CardSystem;
using CardCore.Input;
using CardCore.UI;
using CardCore.AI;
using UnityEngine;
using CardCore.Data;
using CardCore.Inventory;

/// <summary>
/// 游戏主控制器 - MonoBehaviour
/// 负责初始化和管理整个游戏系统
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("战斗设置")]
    [SerializeField] private string playerName = "玩家";
    [SerializeField] private int playerMaxHp = 100;
    [SerializeField] private string enemyName = "敌人";
    [SerializeField] private int enemyMaxHp = 80;
    [SerializeField] private int timelineLength = 10;
    [SerializeField] private int maxTurns = 99;

    [Header("UI引用")]
    [SerializeField] private BattleUIManager battleUI;
    [SerializeField] private UnitView playerUnitView;
    [SerializeField] private UnitView enemyUnitView;
    [SerializeField] private TimelineView playerTimelineView;  // 玩家时间轴
    [SerializeField] private TimelineView enemyTimelineView;   // 敌人时间轴
    [SerializeField] private GameObject battleCanvasRoot;      // 战斗层 Canvas 根节点
    [SerializeField] private GameObject storeCanvasRoot;       // 商店层 Canvas 根节点

    [Header("调试设置")]
    [SerializeField] private bool autoStartBattle = false;
    [SerializeField] private bool enableDebugLog = true;
    
    [Header("摸牌设置")]
    [SerializeField] private int defaultPlayerHandPerTurn = 5; // 每回合玩家摸牌数（关卡未指定时）
    [SerializeField] private int defaultEnemyHandPerTurn = 4;  // 每回合敌人摸牌数（关卡未指定时）

    private CardCore.BattleSystem.BattleSystem battleSystem;
    private CardCore.CardSystem.CardSystem playerCardSystem;
    private CardCore.CardSystem.CardSystem enemyCardSystem;
    private EnemyAIController enemyAIController;
    private LevelConfig currentLevel;
    private PlayerInventory playerInventory; // 持久背包
    [SerializeField] private int playerGold = 200;      // 持久金币
    // 控制按钮步进用：标记本回合敌人是否已安排行动
    private bool enemyScheduledThisTurn = false;

    public CardCore.BattleSystem.BattleSystem BattleSystem => battleSystem;
    public CardCore.CardSystem.CardSystem PlayerCardSystem => playerCardSystem;
    public CardCore.CardSystem.CardSystem EnemyCardSystem => enemyCardSystem;
    public TimelineView PlayerTimelineView => playerTimelineView;
    public TimelineView EnemyTimelineView => enemyTimelineView;
    public PlayerInventory PlayerInventory => playerInventory;
    public int Gold => playerGold;

    private static GameManager instance;
    public static GameManager Instance => instance;

    // 全局战斗结束事件（供关卡/战役系统订阅）
    public event System.Action<BattleState> OnBattleEndedGlobal;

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

        Log("GameManager initialized");

        // 持久背包
        if (playerInventory == null)
        {
            playerInventory = new PlayerInventory();
        }
    }

    private void OnEnable()
    {
        // 订阅输入事件
        InputManager.OnEndTurn += OnPlayerEndTurn;
    }

    private void OnDisable()
    {
        // 取消订阅
        InputManager.OnEndTurn -= OnPlayerEndTurn;
    }

    private void Start()
    {
        if (autoStartBattle)
        {
            StartNewBattle();
        }
    }

    /// <summary>
    /// 修改玩家当前生命（在战斗中时生效；非战斗时仅记录日志）
    /// 正值为治疗，负值为伤害
    /// </summary>
    public void ModifyPlayerHp(int delta)
    {
        if (battleSystem != null)
        {
            if (delta >= 0)
            {
                int healed = battleSystem.Player.Heal(delta);
                Log($"Event: Player healed {healed}, now {battleSystem.Player.Hp}/{battleSystem.Player.MaxHp}");
            }
            else
            {
                int dealt = battleSystem.Player.TakeDamage(-delta);
                Log($"Event: Player took {dealt} damage, now {battleSystem.Player.Hp}/{battleSystem.Player.MaxHp}");
            }
            // 同步UI
            if (playerUnitView != null) playerUnitView.UpdateUI();
            if (battleUI != null) battleUI.UpdateUI();
        }
        else
        {
            Log($"Event: ModifyPlayerHp({delta}) queued outside battle (no persistent HP, effect logged only)");
        }
    }

    /// <summary>
    /// 修改玩家最大生命（在下一场战斗生效；若当前在战斗中，仅记录提示）
    /// </summary>
    public void ModifyPlayerMaxHp(int delta)
    {
        playerMaxHp = Mathf.Max(1, playerMaxHp + delta);
        if (delta != 0)
        {
            Log($"Event: Player MaxHP {(delta > 0 ? "+" : "")}{delta} -> {playerMaxHp} (applies on next battle)");
        }
        if (battleSystem != null)
        {
            Log("Note: Current battle MaxHP remains unchanged.");
        }
    }

    /// <summary>
    /// 开始新战斗
    /// </summary>
    public void StartNewBattle()
    {
        Log("=== Starting New Battle ===");

        // 创建战斗单位
        var player = new Unit(playerName, playerMaxHp);
        var enemy = new Unit(enemyName, enemyMaxHp);

        // 初始化战斗系统
        battleSystem = new CardCore.BattleSystem.BattleSystem(player, enemy, timelineLength, maxTurns);
        battleSystem.OnBattleEnd += OnBattleEnd;

    // 初始化卡牌系统（敌人改为固定时间执行逻辑，不使用手牌/牌库）
    playerCardSystem = new CardCore.CardSystem.CardSystem();
    enemyCardSystem = null; // 敌人不再生成卡牌/手牌

    // 生成初始卡组
    GenerateInitialAttackDeck3(playerCardSystem);   // 玩家：3张带攻击词条，数值随机

    // 抽取起始手牌（走核心API）
    playerCardSystem.Draw(defaultPlayerHandPerTurn);

    // 开始战斗
        battleSystem.StartBattle();
    enemyScheduledThisTurn = false;

        Log($"Battle started: {playerName} (HP: {playerMaxHp}) vs {enemyName} (HP: {enemyMaxHp})");

        // 初始化UI
        InitializeUI();

        // 初始化敌人AI（如果场景中存在或需要自动挂载）
        if (enemyAIController == null)
        {
            enemyAIController = FindObjectOfType<EnemyAIController>();
            if (enemyAIController == null)
            {
                enemyAIController = gameObject.AddComponent<EnemyAIController>();
                Debug.Log("[GameManager] 动态添加 EnemyAIController 组件");
            }
        }
        if (enemyAIController != null)
        {
            enemyAIController.Init(battleSystem);
        }
    }

    /// <summary>
    /// 使用关卡配置开始战斗
    /// </summary>
    public void StartLevelBattle(CardCore.Data.LevelConfig level)
    {
        if (level == null)
        {
            Debug.LogError("[GameManager] Level config is null!");
            return;
        }

        Log($"=== Starting Level: {level.levelName} ===");

        currentLevel = level;

        // 使用关卡配置创建战斗单位
        var player = new Unit(playerName, playerMaxHp);
        string enemyNameFinal = level.enemyName;
        int enemyHpFinal = level.enemyMaxHp;
        if (level.enemyDefinition != null)
        {
            enemyNameFinal = string.IsNullOrEmpty(level.enemyDefinition.displayName) ? enemyNameFinal : level.enemyDefinition.displayName;
            enemyHpFinal = level.enemyDefinition.baseHp > 0 ? level.enemyDefinition.baseHp : enemyHpFinal;
        }
        var enemy = new Unit(enemyNameFinal, enemyHpFinal);

        // 初始化战斗系统
        battleSystem = new CardCore.BattleSystem.BattleSystem(player, enemy, level.timelineLength, level.maxTurns);
        battleSystem.OnBattleEnd += OnBattleEnd;

    // 初始化卡牌系统（敌人改为固定时间执行逻辑，不使用手牌/牌库）
    playerCardSystem = new CardCore.CardSystem.CardSystem();
    enemyCardSystem = null; // 敌人不再使用卡组

    // 生成初始卡组
    GenerateInitialAttackDeck3(playerCardSystem);   // 玩家固定3张攻击卡

        // 抽取起始手牌
    playerCardSystem.Draw(level.playerStartingHandSize); // 核心API
    // 敌人不抽起始手牌，改为AI按固定时间脚本安排动作

    // 开始战斗
    battleSystem.StartBattle();
    enemyScheduledThisTurn = false;

    // 初始化UI（关卡模式需要显式初始化，否则TopPanel/按钮与手牌不会更新）
    InitializeUI();

    Log($"Level: {level.levelName} - {level.levelDescription}");
        Log($"Enemy: {level.enemyName} (HP: {level.enemyMaxHp})");

        if (!string.IsNullOrEmpty(level.specialRules))
        {
            Log($"Special Rules: {level.specialRules}");
        }

        // 应用敌人AI定义（若提供）
        if (enemyAIController == null)
        {
            enemyAIController = FindObjectOfType<EnemyAIController>();
            if (enemyAIController == null)
            {
                enemyAIController = gameObject.AddComponent<EnemyAIController>();
                Debug.Log("[GameManager] 动态添加 EnemyAIController 组件");
            }
        }
        if (enemyAIController != null)
        {
            if (level.enemyDefinition != null)
            {
                enemyAIController.definition = level.enemyDefinition;
            }
            enemyAIController.Init(battleSystem);
        }

        // 敌人外观（优先使用Level覆盖，否则用Definition.sprite）
        var enemySprite = level.enemySpriteOverride != null ? level.enemySpriteOverride : level.enemyDefinition != null ? level.enemyDefinition.sprite : null;
        if (enemyUnitView != null && enemySprite != null)
        {
            enemyUnitView.SetSprite(enemySprite);
        }
    }

    private void InitializeUI()
    {
        // 容错：若未在Inspector连线，自动从场景中查找
        if (battleUI == null)
        {
            battleUI = FindObjectOfType<CardCore.UI.BattleUIManager>(true);
        }
        if (playerUnitView == null)
        {
            playerUnitView = FindObjectOfType<UnitView>(true);
        }
        if (enemyUnitView == null)
        {
            var views = FindObjectsOfType<UnitView>(true);
            foreach (var v in views)
            {
                if (v != playerUnitView) { enemyUnitView = v; break; }
            }
        }
        if (playerTimelineView == null || enemyTimelineView == null)
        {
            var timelines = FindObjectsOfType<TimelineView>(true);
            foreach (var t in timelines)
            {
                if (t.Type == TimelineType.Player) playerTimelineView = t;
                else if (t.Type == TimelineType.Enemy) enemyTimelineView = t;
            }
        }

        if (battleUI != null)
        {
            battleUI.Initialize(battleSystem, playerCardSystem);
            battleUI.UpdateUI();
            battleUI.UpdateHandCards(playerCardSystem.Hand);
        }

        if (playerUnitView != null)
        {
            playerUnitView.SetUnit(battleSystem.Player, true);
        }

        if (enemyUnitView != null)
        {
            enemyUnitView.SetUnit(battleSystem.Enemy, false);
        }

        // 初始化两条时间轴视图，它们共享同一个Timeline对象
        if (playerTimelineView != null)
        {
            playerTimelineView.SetTimeline(battleSystem.GetTimeline());
            Debug.Log("[GameManager] 玩家时间轴视图已初始化");
        }

        if (enemyTimelineView != null)
        {
            enemyTimelineView.SetTimeline(battleSystem.GetTimeline());
            Debug.Log("[GameManager] 敌人时间轴视图已初始化");
        }
    }

    /// <summary>
    /// 生成起始卡组
    /// </summary>
    private void GenerateStartingDeck(CardCore.CardSystem.CardSystem cardSystem, int count)
    {
        var generator = new CardGenerator();
        for (int i = 0; i < count; i++)
        {
            var card = generator.GenerateCard(i + 1000, "Card_");
            cardSystem.Deck.Add(card);
        }
        cardSystem.Shuffle();
        Log($"Generated {count} cards for deck");
    }

    /// <summary>
    /// 生成初始卡组（3张卡）：每张卡都包含一个【攻击】触发词条，数值词条随机
    /// - 数值来自卡牌默认构造（Number词条），范围可控
    /// - 攻击词条为触发型（IsTrigger=true），放置在执行路径上，确保会被执行
    /// </summary>
    private void GenerateInitialAttackDeck3(CardCore.CardSystem.CardSystem cardSystem)
    {
        for (int i = 0; i < 3; i++)
        {
            // 随机数值（可按需调整范围）
            int value = UnityEngine.Random.Range(5, 13); // [5,12]

            // 基础卡：含一个Number词条，默认位置(1,1)，默认执行路径(1,1)->(1,2)->(1,3)
            var card = new Card(value + 2000 + i, $"AttackCard_{i + 1}", value);

            // 添加一个【攻击】触发词条（SmallRect，触发型）
            var attackSpell = new global::CardSystem.Spell(
                -1,
                name: "Attack",
                type: global::CardSystem.SpellType.Damage,
                shape: global::CardSystem.SpellShape.SmallRect,
                value: 0,
                rare: 0,
                desc: "造成等同于卡牌数值的伤害",
                trigger: true
            );

            // 优先放在执行路径中点(1,2)，若失败则尝试(1,3)->(1,1)
            var candidatePositions = new UnityEngine.Vector2Int[]
            {
                new UnityEngine.Vector2Int(1, 2),
                new UnityEngine.Vector2Int(1, 3),
                new UnityEngine.Vector2Int(1, 1)
            };

            bool placed = false;
            foreach (var pos in candidatePositions)
            {
                if (card.AppendSpellLocation(attackSpell, pos))
                {
                    placed = true;
                    break;
                }
            }

            // 若仍未放置成功，做一次随机尝试（保证一定成功概率）
            if (!placed)
            {
                for (int t = 0; t < 20 && !placed; t++)
                {
                    int x = UnityEngine.Random.Range(0, 5);
                    int y = UnityEngine.Random.Range(0, 5);
                    placed = card.AppendSpellLocation(attackSpell, new UnityEngine.Vector2Int(x, y));
                }
            }

            cardSystem.Deck.Add(card);
        }

        cardSystem.Shuffle();
        Log("Generated 3 initial attack cards for player deck");
    }

    /// <summary>
    /// 玩家出牌
    /// </summary>
    public bool PlayerPlayCard(int handIndex, int timeSlot)
    {
        if (battleSystem == null || playerCardSystem == null)
        {
            LogWarning("Battle not initialized");
            return false;
        }

        if (handIndex < 0 || handIndex >= playerCardSystem.Hand.Count)
        {
            LogWarning($"Invalid hand index: {handIndex}");
            return false;
        }

        var card = playerCardSystem.Hand[handIndex];
        bool success = battleSystem.PlayerAction(card, timeSlot);

        if (success)
        {
            // 从手牌移除（放置到时间轴后）
            playerCardSystem.Hand.RemoveAt(handIndex);
            Log($"Player played card: {card.CardName} at time slot {timeSlot}");

            // 更新UI
            if (battleUI != null)
            {
                battleUI.UpdateHandCards(playerCardSystem.Hand);
                battleUI.Log($"出牌: {card.CardName} -> 时间槽 {timeSlot}");
            }

            // 高亮玩家时间轴
            if (playerTimelineView != null)
            {
                playerTimelineView.HighlightSlot(timeSlot, true);
            }

            // 同步敌人时间轴（只是视觉更新）
            if (enemyTimelineView != null)
            {
                enemyTimelineView.UpdateUI();
            }
        }

        return success;
    }

    /// <summary>
    /// 玩家从UI出牌到时间轴
    /// </summary>
    public bool OnPlayerPlayCardToTimeline(Card card, int timeSlot)
    {
        int handIndex = playerCardSystem.Hand.IndexOf(card);
        if (handIndex >= 0)
        {
            return PlayerPlayCard(handIndex, timeSlot);
        }
        return false;
    }

    /// <summary>
    /// 玩家从时间轴取下卡牌
    /// </summary>
    public void OnPlayerRemoveCardFromTimeline(Card card, int timeSlot)
    {
        if (battleSystem == null || playerCardSystem == null) return;

        // 从时间轴移除卡牌
        battleSystem.RemoveCardFromTimeline(timeSlot, true);

        // 将卡牌返回手牌
        playerCardSystem.Hand.Add(card);

        Log($"Player removed card from timeline: {card.CardName} at slot {timeSlot}");

        // 更新UI
        if (battleUI != null)
        {
            battleUI.UpdateHandCards(playerCardSystem.Hand);
            battleUI.Log($"取下卡牌: {card.CardName} 从时间槽 {timeSlot}");
        }

        // 更新两条时间轴UI
        if (playerTimelineView != null)
        {
            playerTimelineView.UpdateUI();
        }

        if (enemyTimelineView != null)
        {
            enemyTimelineView.UpdateUI();
        }
    }

    /// <summary>
    /// 玩家结束回合
    /// </summary>
    public void OnPlayerEndTurn()
    {
        if (battleSystem == null || battleSystem.IsGameOver) return;

        Log("Player ended turn");
        if (battleUI != null)
        {
            battleUI.Log("玩家结束回合");
        }

        // 敌人回合：优先使用AI脚本，否则使用随机策略
        if (enemyAIController != null && enemyAIController.definition != null)
        {
            enemyAIController.OnEnemyTurnStart();
            if (battleUI != null)
            {
                battleUI.Log("敌人按AI脚本安排了行动");
            }
        }
        else
        {
            EnemyPlayCard();
        }

        // 执行时间轴
        ExecuteTimeline();

        // 回合结束：丢弃所有手牌，然后为下回合补满手牌
        if (playerCardSystem != null)
        {
            playerCardSystem.DiscardAllHand();
        }
        if (enemyCardSystem != null)
        {
            enemyCardSystem.DiscardAllHand();
        }

        int playerTargetHand = currentLevel != null ? currentLevel.playerStartingHandSize : defaultPlayerHandPerTurn;
        int enemyTargetHand = currentLevel != null ? currentLevel.enemyStartingHandSize : defaultEnemyHandPerTurn;

        if (playerCardSystem != null)
        {
            playerCardSystem.DrawToCount(playerTargetHand);
        }
        if (enemyCardSystem != null)
        {
            enemyCardSystem.DrawToCount(enemyTargetHand);
        }

        // 更新UI
        if (battleUI != null)
        {
            battleUI.UpdateUI();
            battleUI.UpdateHandCards(playerCardSystem.Hand);
        }
    }

    /// <summary>
    /// 敌人出牌（简单随机策略）
    /// </summary>
    public void EnemyPlayCard()
    {
        if (battleSystem == null || enemyCardSystem == null || enemyCardSystem.Hand.Count == 0)
        {
            return;
        }

        // 简单随机选择
        int handIndex = Random.Range(0, enemyCardSystem.Hand.Count);
        int timeSlot = Random.Range(0, timelineLength - 3);

        if (handIndex < 0 || handIndex >= enemyCardSystem.Hand.Count)
        {
            return;
        }

        var card = enemyCardSystem.Hand[handIndex];
        bool success = battleSystem.EnemyAction(card, timeSlot);

        if (success)
        {
            enemyCardSystem.Hand.RemoveAt(handIndex);
            Log($"Enemy played card: {card.CardName} at time slot {timeSlot}");

            // 更新UI
            if (battleUI != null)
            {
                battleUI.Log($"敌人出牌: {card.CardName} -> 时间槽 {timeSlot}");
            }

            // 高亮敌人时间轴
            if (enemyTimelineView != null)
            {
                enemyTimelineView.HighlightSlot(timeSlot, false);
            }

            // 同步玩家时间轴（只是视觉更新）
            if (playerTimelineView != null)
            {
                playerTimelineView.UpdateUI();
            }
        }
    }

    /// <summary>
    /// 执行时间轴
    /// </summary>
    public void ExecuteTimeline()
    {
        if (battleSystem == null)
        {
            LogWarning("Battle not initialized");
            return;
        }

        Log("Executing timeline...");
        if (battleUI != null)
        {
            battleUI.Log("执行时间轴...");
        }

        battleSystem.ExecuteTimeline();

        // 更新两条时间轴UI
        if (playerTimelineView != null)
        {
            playerTimelineView.UpdateUI();
        }

        if (enemyTimelineView != null)
        {
            enemyTimelineView.UpdateUI();
        }
    }

    /// <summary>
    /// 供 EndTurn 按钮使用：每次点击推进时间+1；首次点击先安排敌人行动；到末尾后结束回合并执行弃牌/摸牌
    /// </summary>
    public void OnEndTurnButtonStep()
    {
        if (battleSystem == null || battleSystem.IsGameOver) return;

        // 首次步进前为敌人安排行动
        if (!enemyScheduledThisTurn)
        {
            if (enemyAIController != null && enemyAIController.definition != null)
            {
                enemyAIController.OnEnemyTurnStart();
                if (battleUI != null) battleUI.Log("敌人按AI脚本安排了行动");
            }
            else
            {
                EnemyPlayCard();
            }
            enemyScheduledThisTurn = true;
        }

        // 推进时间+1
        var timeline = battleSystem.GetTimeline();
        timeline.AdvanceTimeline();

        // 刷新时间轴UI
        playerTimelineView?.UpdateUI();
        enemyTimelineView?.UpdateUI();

        // 到达末尾则结束本回合
        if (timeline.CurrentTime >= battleSystem.TimelineLength)
        {
            // 核心回合结束
            battleSystem.EndTurn();

            // 回合结束：玩家弃所有并摸满
            if (playerCardSystem != null)
            {
                playerCardSystem.DiscardAllHand();
                int playerTargetHand = currentLevel != null ? currentLevel.playerStartingHandSize : defaultPlayerHandPerTurn;
                playerCardSystem.DrawToCount(playerTargetHand);
            }

            // 重置敌人安排标记，下一回合首次步进时再安排
            enemyScheduledThisTurn = false;

            // 刷新UI
            if (battleUI != null)
            {
                battleUI.UpdateUI();
                battleUI.UpdateHandCards(playerCardSystem?.Hand ?? new System.Collections.Generic.List<CardCore.CardSystem.Card>());
                battleUI.Log("回合结束，开始下一回合");
            }
        }
    }

    /// <summary>
    /// 战斗结束回调
    /// </summary>
    private void OnBattleEnd(BattleState state)
    {
        string result = state switch
        {
            BattleState.PlayerWin => "玩家胜利！",
            BattleState.PlayerLose => "玩家失败！",
            BattleState.Draw => "平局！",
            _ => "战斗结束"
        };

        Log($"=== Battle Ended: {result} ===");

        // 更新UI显示战斗结果
        if (battleUI != null)
        {
            if (state == BattleState.PlayerWin)
            {
                battleUI.ShowVictory();
            }
            else if (state == BattleState.PlayerLose)
            {
                battleUI.ShowDefeat();
            }
            battleUI.Log($"<size=20><b>{result}</b></size>");
        }

        // 通知战役系统
        OnBattleEndedGlobal?.Invoke(state);
    }

    #region Canvas 切换（战斗/商店）
    public void EnterShop()
    {
        if (battleCanvasRoot != null) battleCanvasRoot.SetActive(false);
        if (storeCanvasRoot != null) storeCanvasRoot.SetActive(true);
        Log("Enter Shop: 关闭战斗层，打开商店层");

        // 打开商店UI并注入背包与金币
        var shopUI = FindObjectOfType<CardCore.UI.ShopUI>(true);
        if (shopUI != null)
        {
            shopUI.OpenWith(playerInventory, playerGold);
        }
    }

    public void ExitShop()
    {
        if (storeCanvasRoot != null) storeCanvasRoot.SetActive(false);
        if (battleCanvasRoot != null) battleCanvasRoot.SetActive(true);
        Log("Exit Shop: 关闭商店层，打开战斗层");

        // 读取商店剩余金币
        var shopUI = FindObjectOfType<CardCore.UI.ShopUI>(true);
        if (shopUI != null)
        {
            playerGold = shopUI.GetCurrentGold();
            shopUI.CloseShop();
        }
    }
    #endregion

    /// <summary>
    /// 获取战斗日志
    /// </summary>
    public string GetBattleLog()
    {
        if (battleSystem == null) return "";
        return string.Join("\n", battleSystem.BattleLog);
    }

    private void Log(string message)
    {
        if (enableDebugLog)
        {
            Debug.Log($"[GameManager] {message}");
        }
    }

    private void LogWarning(string message)
    {
        Debug.LogWarning($"[GameManager] {message}");
    }

    private void OnDestroy()
    {
        if (battleSystem != null)
        {
            battleSystem.OnBattleEnd -= OnBattleEnd;
        }
    }

    #region Debug Commands (可在 Inspector 中调用)

    [ContextMenu("测试: 开始新战斗")]
    private void Test_StartBattle()
    {
        StartNewBattle();
        Debug.Log("[Test] 战斗已开始");
    }

    [ContextMenu("测试: 玩家随机出牌")]
    private void Test_PlayerPlayRandomCard()
    {
        if (playerCardSystem == null || playerCardSystem.Hand.Count == 0)
        {
            Debug.LogWarning("[Test] 玩家没有手牌");
            return;
        }

        int handIndex = 0;
        int timeSlot = Random.Range(0, timelineLength - 3);
        PlayerPlayCard(handIndex, timeSlot);
        Debug.Log($"[Test] 玩家出牌到时间槽 {timeSlot}");
    }

    [ContextMenu("测试: 敌人随机出牌")]
    private void Test_EnemyPlayRandomCard()
    {
        EnemyPlayCard();
        Debug.Log("[Test] 敌人已出牌");
    }

    [ContextMenu("测试: 执行时间轴")]
    private void Test_ExecuteTimeline()
    {
        ExecuteTimeline();
        Debug.Log("[Test] 时间轴执行完成");
    }

    [ContextMenu("测试: 打印战斗日志")]
    private void Test_PrintBattleLog()
    {
        Debug.Log("=== Battle Log ===\n" + GetBattleLog());
    }

    [ContextMenu("测试: 清空两条时间轴")]
    private void Test_ClearBothTimelines()
    {
        if (battleSystem != null && battleSystem.CurrentTimeline != null)
        {
            battleSystem.CurrentTimeline.ClearTimeline();
            Debug.Log("[Test] 时间轴已清空");
        }

        if (playerTimelineView != null)
        {
            playerTimelineView.ClearAllSlots();
            Debug.Log("[Test] 玩家时间轴UI已清空");
        }

        if (enemyTimelineView != null)
        {
            enemyTimelineView.ClearAllSlots();
            Debug.Log("[Test] 敌人时间轴UI已清空");
        }
    }

    [ContextMenu("测试: 显示时间轴状态")]
    private void Test_ShowTimelineStatus()
    {
        if (battleSystem == null || battleSystem.CurrentTimeline == null)
        {
            Debug.LogWarning("[Test] 战斗系统未初始化");
            return;
        }

        var timeline = battleSystem.CurrentTimeline;
        Debug.Log($"=== 时间轴状态 ===");
        Debug.Log($"时间轴长度: {timeline.TimelineLength}");
        Debug.Log($"当前时间: {timeline.CurrentTime}");

        for (int i = 0; i < timeline.TimelineLength; i++)
        {
            var card = timeline.GetCardAtTime(i);
            if (card != null)
            {
                Debug.Log($"时间槽 {i}: {card.CardName}");
            }
        }
    }

    #endregion
}