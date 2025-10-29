using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardCore.AI
{
    public enum EnemyActionType
    {
        Damage,
        Shield,
        ApplyBuffToSelf,
        ApplyBuffToPlayer,
        Custom
    }

    [Serializable]
    public class EnemyAction
    {
        public EnemyActionType type = EnemyActionType.Damage;
        public int value = 0;                 // 伤害或护盾数值
        public int buffId = -1;               // 需要应用的 Buff ID（用于 ApplyBuff*）
        public int duration = 1;              // Buff 持续
        public bool once = false;             // 本回合动作是否只执行一次（用于 boss/精英的“仅一次”）
        public List<int> timeSlots = new List<int>(); // 指定时间槽（目前用于文档标注；基础实现不强依赖）
    }

    [Serializable]
    public class EnemyPhase
    {
        public string name;
        public bool loop = true;             // 是否循环
        public bool once = false;            // 是否仅执行一次
        public List<EnemyAction> actions = new List<EnemyAction>();
    }

    [CreateAssetMenu(menuName = "CardGame/Enemy Definition", fileName = "EnemyDefinition")]
    public class EnemyDefinition : ScriptableObject
    {
        public int id;
        public string displayName;
        public int baseHp = 50;

        // 外观与预制
        public Sprite sprite;                // 用于UI显示的贴图
        public GameObject prefab;            // 可选：敌人预制（用于更复杂的表现）

        // 常驻 Buff（如 50007 机甲战士的【农垒】）
        public List<int> persistentBuffIds = new List<int>();

        // 通用回合脚本（按顺序循环）
        public List<EnemyPhase> phases = new List<EnemyPhase>();

        // 状态机专用脚本（用于 BOSS 50010）——若非空则优先按状态执行
        public List<EnemyPhase> normalPhases = new List<EnemyPhase>();
        public List<EnemyPhase> weakenedPhases = new List<EnemyPhase>(); // 40015 弱化
        public List<EnemyPhase> enhancedPhases = new List<EnemyPhase>(); // 40016 强化
    }
}
