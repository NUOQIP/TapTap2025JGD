#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using CardCore.Data;
using CardCore.AI;

public static class CampaignAssetsGenerator
{
    [MenuItem("Tools/Campaign/Generate 15 Levels (Linear)")]
    public static void GenerateLevels()
    {
        string dir = "Assets/ScriptableObjects/Levels";
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        if (!AssetDatabase.IsValidFolder(dir))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Levels");

        // 尝试获取所有敌人定义
        var allEnemyDefs = AssetDatabase.FindAssets("t:EnemyDefinition")
            .Select(g => AssetDatabase.GUIDToAssetPath(g))
            .Select(p => AssetDatabase.LoadAssetAtPath<EnemyDefinition>(p))
            .Where(x => x != null)
            .OrderBy(x => x.id)
            .ToArray();

        // 简单的怪物池（非Boss）和Boss
        var boss = allEnemyDefs.FirstOrDefault(d => d.id == 50010);
        var nonBoss = allEnemyDefs.Where(d => d.id != 50010).ToArray();
        if (nonBoss.Length == 0)
        {
            Debug.LogWarning("[CampaignAssetsGenerator] 未找到非Boss敌人定义，将创建空关卡");
        }

        for (int i = 1; i <= 15; i++)
        {
            var level = ScriptableObject.CreateInstance<LevelConfig>();
            level.levelNumber = i;
            level.levelName = i == 15 ? $"第{i}关（Boss）" : $"第{i}关";
            level.levelDescription = i == 15 ? "终局之战" : "线性关卡";
            level.timelineLength = 10;
            level.maxTurns = 60;
            level.playerStartingHandSize = 5;
            level.enemyStartingHandSize = 4;

            if (i == 15 && boss != null)
            {
                level.enemyDefinition = boss;
                level.enemyName = string.IsNullOrEmpty(boss.displayName) ? "Boss" : boss.displayName;
                level.enemyMaxHp = boss.baseHp > 0 ? boss.baseHp : 200;
            }
            else
            {
                var pick = nonBoss.Length > 0 ? nonBoss[(i - 1) % nonBoss.Length] : null;
                if (pick != null)
                {
                    level.enemyDefinition = pick;
                    level.enemyName = string.IsNullOrEmpty(pick.displayName) ? $"敌人{i}" : pick.displayName;
                    level.enemyMaxHp = pick.baseHp > 0 ? pick.baseHp : 80;
                }
                else
                {
                    level.enemyName = $"敌人{i}";
                    level.enemyMaxHp = 80;
                }
            }

            string path = $"{dir}/Level_{i:00}.asset";
            AssetDatabase.CreateAsset(level, path);
            EditorUtility.SetDirty(level);
            Debug.Log($"[CampaignAssetsGenerator] Created: {path}");
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[CampaignAssetsGenerator] 15个线性关卡已生成。每两关后可由CampaignManager切换到商店");
    }
}
#endif
