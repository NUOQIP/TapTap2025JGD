using UnityEngine;
using CardCore.BattleSystem;
using CardCore.CardSystem;
using CardCore.Integration;
using CardCore.UI;
using CardCore.Input;

namespace CardCore
{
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

        [Header("调试设置")]
        [SerializeField] private bool autoStartBattle = false;
        [SerializeField] private bool enableDebugLog = true;

        private BattleSystem.BattleSystem battleSystem;
        private CardSystem.CardSystem playerCardSystem;
        private CardSystem.CardSystem enemyCardSystem;

        public BattleSystem.BattleSystem BattleSystem => battleSystem;
        public CardSystem.CardSystem PlayerCardSystem => playerCardSystem;
        public CardSystem.CardSystem EnemyCardSystem => enemyCardSystem;
        public TimelineView PlayerTimelineView => playerTimelineView;
        public TimelineView EnemyTimelineView => enemyTimelineView;

        private static GameManager instance;
        public static GameManager Instance => instance;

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
            battleSystem = new BattleSystem.BattleSystem(player, enemy, timelineLength, maxTurns);
            battleSystem.OnBattleEnd += OnBattleEnd;

            // 初始化卡牌系统
            playerCardSystem = new CardSystem.CardSystem();
            enemyCardSystem = new CardSystem.CardSystem();

            // 生成初始卡组
            GenerateStartingDeck(playerCardSystem, 10);
            GenerateStartingDeck(enemyCardSystem, 10);

            // 抽取起始手牌
            playerCardSystem.Draw(5);
            enemyCardSystem.Draw(5);

            // 开始战斗
            battleSystem.StartBattle();

            Log($"Battle started: {playerName} (HP: {playerMaxHp}) vs {enemyName} (HP: {enemyMaxHp})");
            
            // 初始化UI
            InitializeUI();
        }

        /// <summary>
        /// 使用关卡配置开始战斗
        /// </summary>
        public void StartLevelBattle(Data.LevelConfig level)
        {
            if (level == null)
            {
                Debug.LogError("[GameManager] Level config is null!");
                return;
            }

            Log($"=== Starting Level: {level.levelName} ===");

            // 使用关卡配置创建战斗单位
            var player = new Unit(playerName, playerMaxHp);
            var enemy = new Unit(level.enemyName, level.enemyMaxHp);

            // 初始化战斗系统
            battleSystem = new BattleSystem.BattleSystem(player, enemy, level.timelineLength, level.maxTurns);
            battleSystem.OnBattleEnd += OnBattleEnd;

            // 初始化卡牌系统
            playerCardSystem = new CardSystem.CardSystem();
            enemyCardSystem = new CardSystem.CardSystem();

            // 生成初始卡组
            GenerateStartingDeck(playerCardSystem, 10);
            GenerateStartingDeck(enemyCardSystem, level.enemyStartingDeckSize);

            // 抽取起始手牌
            playerCardSystem.Draw(level.playerStartingHandSize);
            enemyCardSystem.Draw(level.enemyStartingHandSize);

            // 开始战斗
            battleSystem.StartBattle();

            Log($"Level: {level.levelName} - {level.levelDescription}");
            Log($"Enemy: {level.enemyName} (HP: {level.enemyMaxHp})");
            
            if (!string.IsNullOrEmpty(level.specialRules))
            {
                Log($"Special Rules: {level.specialRules}");
            }
            
            // 初始化UI
            InitializeUI();
        }

        private void InitializeUI()
        {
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
        private void GenerateStartingDeck(CardSystem.CardSystem cardSystem, int count)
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
            
            // 敌人回合
            EnemyPlayCard();
            
            // 执行时间轴
            ExecuteTimeline();
            
            // 回合结束，抽牌
            playerCardSystem.Draw(1);
            enemyCardSystem.Draw(1);
            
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
        }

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
}
