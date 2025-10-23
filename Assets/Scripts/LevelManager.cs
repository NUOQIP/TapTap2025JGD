using UnityEngine;
using CardCore.Data;

namespace CardCore
{
    /// <summary>
    /// 关卡管理器 - 管理关卡加载和进度
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [Header("关卡配置")]
        [SerializeField] private LevelConfig[] levels;
        [SerializeField] private int currentLevelIndex = 0;
        
        private static LevelManager instance;
        public static LevelManager Instance => instance;

        public LevelConfig CurrentLevel => (levels != null && currentLevelIndex < levels.Length) 
            ? levels[currentLevelIndex] 
            : null;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// 开始当前关卡
        /// </summary>
        public void StartCurrentLevel()
        {
            if (CurrentLevel == null)
            {
                Debug.LogError("[LevelManager] No level configured!");
                return;
            }

            var gameManager = GameManager.Instance;
            if (gameManager == null)
            {
                Debug.LogError("[LevelManager] GameManager not found!");
                return;
            }

            // 使用关卡配置启动战斗
            gameManager.StartLevelBattle(CurrentLevel);
            
            Debug.Log($"[LevelManager] Started level: {CurrentLevel.levelName}");
        }

        /// <summary>
        /// 进入下一关
        /// </summary>
        public bool NextLevel()
        {
            if (levels == null || currentLevelIndex >= levels.Length - 1)
            {
                Debug.Log("[LevelManager] No more levels!");
                return false;
            }

            currentLevelIndex++;
            Debug.Log($"[LevelManager] Advanced to level {currentLevelIndex + 1}");
            return true;
        }

        /// <summary>
        /// 重置关卡
        /// </summary>
        public void ResetLevel()
        {
            Debug.Log($"[LevelManager] Resetting level {currentLevelIndex + 1}");
            StartCurrentLevel();
        }

        /// <summary>
        /// 跳转到指定关卡
        /// </summary>
        public void GoToLevel(int levelIndex)
        {
            if (levels == null || levelIndex < 0 || levelIndex >= levels.Length)
            {
                Debug.LogError($"[LevelManager] Invalid level index: {levelIndex}");
                return;
            }

            currentLevelIndex = levelIndex;
            StartCurrentLevel();
        }

        /// <summary>
        /// 获取关卡总数
        /// </summary>
        public int GetTotalLevels()
        {
            return levels != null ? levels.Length : 0;
        }

        /// <summary>
        /// 关卡完成
        /// </summary>
        public void OnLevelComplete()
        {
            if (CurrentLevel == null) return;

            Debug.Log($"[LevelManager] Level completed: {CurrentLevel.levelName}");
            Debug.Log($"Rewards: {CurrentLevel.goldReward} gold");
            
            // TODO: 发放奖励
        }

        [ContextMenu("Start Current Level")]
        private void DebugStartLevel()
        {
            StartCurrentLevel();
        }

        [ContextMenu("Next Level")]
        private void DebugNextLevel()
        {
            if (NextLevel())
            {
                StartCurrentLevel();
            }
        }
    }
}
