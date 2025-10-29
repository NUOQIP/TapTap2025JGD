using System.Collections.Generic;
using UnityEngine;
using CardCore.Data;
using CardCore.BattleSystem;

namespace CardCore.GameFlow
{
    /// <summary>
    /// 线性战役管理：15关，打完自动进入下一关；每2关一个商店；第15关为Boss
    /// </summary>
    public class CampaignManager : MonoBehaviour
    {
        [Header("关卡顺序（15关）")]
        [SerializeField] private List<LevelConfig> levels = new List<LevelConfig>();

        [Header("引用")]
        [SerializeField] private GameManager gameManager;

        [Header("设置")]
        [SerializeField] private bool autoStartCampaign = true;

        private int currentIndex = 0; // 0-based

        private void Awake()
        {
            if (gameManager == null)
            {
                gameManager = GameManager.Instance;
            }
        }

        private void Start()
        {
            if (gameManager != null)
            {
                gameManager.OnBattleEndedGlobal += HandleBattleEnd;
            }
            if (autoStartCampaign)
            {
                StartCampaign();
            }
        }

        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnBattleEndedGlobal -= HandleBattleEnd;
            }
        }

        public void StartCampaign()
        {
            if (levels == null || levels.Count < 1)
            {
                Debug.LogError("[CampaignManager] 关卡列表为空，请在Inspector分配15个 LevelConfig");
                return;
            }
            currentIndex = 0;
            StartCurrentLevel();
        }

        public void ContinueAfterShop()
        {
            // 关闭商店 开始下一关
            gameManager.ExitShop();
            currentIndex = Mathf.Clamp(currentIndex + 1, 0, levels.Count - 1);
            StartCurrentLevel();
        }

        private void StartCurrentLevel()
        {
            if (currentIndex < 0 || currentIndex >= levels.Count)
            {
                Debug.LogError("[CampaignManager] 当前关卡索引超出范围");
                return;
            }
            var level = levels[currentIndex];
            Debug.Log($"[CampaignManager] 开始关卡 {level.levelNumber}: {level.levelName}");
            gameManager.StartLevelBattle(level);
        }

        private void HandleBattleEnd(BattleState state)
        {
            if (state == BattleState.PlayerLose)
            {
                Debug.Log("[CampaignManager] 战败，战役结束/可在此弹出重来菜单");
                return;
            }

            // 胜利则推进
            if (currentIndex + 1 >= levels.Count)
            {
                Debug.Log("[CampaignManager] 恭喜通关！");
                return;
            }

            // 每2关进入商店（第2、4、6、8、10、12、14关后）
            bool isShopTurn = ((currentIndex + 1) % 2 == 0) && (currentIndex + 1 < levels.Count);
            if (isShopTurn)
            {
                gameManager.EnterShop();
                // 等待玩家在商店中购买，UI按钮调用 ContinueAfterShop()
                return;
            }

            // 否则直接进入下一关
            currentIndex++;
            StartCurrentLevel();
        }
    }
}
