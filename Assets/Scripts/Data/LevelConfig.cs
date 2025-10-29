using UnityEngine;
using System.Collections.Generic;
using CardCore.AI;

namespace CardCore.Data
{
    /// <summary>
    /// 关卡配置数据 - ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "CardCore/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [Header("关卡信息")]
        public string levelName = "第1关";
        public string levelDescription = "新手关卡";
        public int levelNumber = 1;
        
        [Header("敌人配置")]
        public string enemyName = "哥布林";
        public int enemyMaxHp = 50;
        public EnemyDefinition enemyDefinition;           // 优先使用的敌人定义（含AI/HP/外观）
        public Sprite enemySpriteOverride;               // 可选：覆盖显示Sprite
        public int enemyStartingDeckSize = 8;
        
        [Header("战斗规则")]
        public int timelineLength = 10;
        public int maxTurns = 50;
        public int playerStartingHandSize = 5;
        public int enemyStartingHandSize = 4;
        
        [Header("奖励")]
        public int goldReward = 100;
        public List<string> cardRewards = new List<string>();
        
        [Header("特殊规则")]
        [TextArea(3, 5)]
        public string specialRules = "";
    }
}
