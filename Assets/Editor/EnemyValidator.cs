#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using CardCore.AI;

public static class EnemyValidator
{
    [MenuItem("Tools/Enemies/Run Validation (1 loop each)")]
    public static void RunValidation()
    {
        var all = AssetDatabase.FindAssets("t:EnemyDefinition")
            .Select(g => AssetDatabase.GUIDToAssetPath(g))
            .Select(p => AssetDatabase.LoadAssetAtPath<EnemyDefinition>(p))
            .Where(x => x != null)
            .OrderBy(x => x.id)
            .ToArray();

        if (all.Length == 0)
        {
            Debug.LogWarning("[EnemyValidator] 未找到任何 EnemyDefinition 资源");
            return;
        }

        // 尝试获取场景中的 GameManager
        var gm = Object.FindObjectOfType<GameManager>();
        if (gm == null)
        {
            Debug.LogError("[EnemyValidator] 场景中未找到 GameManager，无法自动模拟");
            return;
        }

        foreach (var def in all)
        {
            Debug.Log($"\n=== 验证敌人 {def.id} {def.displayName} ===");

            // 启动一场战斗
            gm.StartNewBattle();

            // 绑定 AI 定义
            var ai = Object.FindObjectOfType<EnemyAIController>();
            if (ai == null)
            {
                ai = gm.gameObject.AddComponent<EnemyAIController>();
            }
            ai.definition = def;
            ai.Init(gm.BattleSystem);

            // 让敌人执行一个完整脚本循环（最多执行其 phase 数量次）
            int steps = Mathf.Max(1, def.phases?.Count ?? 1);
            for (int i = 0; i < steps; i++)
            {
                // 由玩家结束回合驱动敌人回合与时间轴执行
                gm.OnPlayerEndTurn();
            }

            Debug.Log($"[EnemyValidator] {def.id} 完成 {steps} 步验证。日志：\n" + gm.GetBattleLog());
        }

        Debug.Log("\n[EnemyValidator] 全部敌人验证完成。请打开 Console 查看各自回合安排与 Buff 效果日志。");
    }
}
#endif
