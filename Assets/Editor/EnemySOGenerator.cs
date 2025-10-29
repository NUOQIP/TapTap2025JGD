#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using CardCore.AI;

public static class EnemySOGenerator
{
    [MenuItem("Tools/Enemies/Generate Sample Enemy ScriptableObjects")]
    public static void Generate()
    {
        // 确保保存路径
        string dir = "Assets/ScriptableObjects/Enemies";
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
        {
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        }
        if (!AssetDatabase.IsValidFolder(dir))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Enemies");
        }

        // 工具函数
        EnemyDefinition Make(int id, string name, int baseHp, List<int> persist = null, List<EnemyPhase> phases = null)
        {
            var so = ScriptableObject.CreateInstance<EnemyDefinition>();
            so.id = id;
            so.displayName = name;
            so.baseHp = baseHp;
            so.persistentBuffIds = persist ?? new List<int>();
            so.phases = phases ?? new List<EnemyPhase>();
            return so;
        }

        EnemyPhase Phase(string name, params EnemyAction[] actions)
        {
            return new EnemyPhase
            {
                name = name,
                loop = true,
                once = false,
                actions = new List<EnemyAction>(actions)
            };
        }

        EnemyAction Dmg(int val, params int[] slots) => new EnemyAction{ type = EnemyActionType.Damage, value = val, timeSlots = new List<int>(slots)};
        EnemyAction Sh(int val, params int[] slots) => new EnemyAction{ type = EnemyActionType.Shield, value = val, timeSlots = new List<int>(slots)};
        EnemyAction BuffSelf(int id, int dur, params int[] slots) => new EnemyAction{ type = EnemyActionType.ApplyBuffToSelf, buffId = id, duration = dur, timeSlots = new List<int>(slots)};
        EnemyAction BuffPlayer(int id, int dur, params int[] slots) => new EnemyAction{ type = EnemyActionType.ApplyBuffToPlayer, buffId = id, duration = dur, timeSlots = new List<int>(slots)};

        // 50001-50006 按 enemy.md 精确填入
        var e50001 = Make(50001, "章鱼浏览器", 60, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "回合1", actions = new List<EnemyAction>{
                Dmg(3, 4,5,6),
                BuffPlayer(40003, 2, 4) // 广告 x2回合
            }},
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{ Dmg(5, 8) }},
            new EnemyPhase{ name = "回合3", actions = new List<EnemyAction>{ Sh(6, 6,7) }}
        });

        var e50002 = Make(50002, "安全卫士", 70, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "回合1", actions = new List<EnemyAction>() },
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{
                BuffPlayer(40006, 1, 1), // 全家桶
                Sh(3, 5)
            }},
            new EnemyPhase{ name = "回合3", actions = new List<EnemyAction>{ Dmg(8, 7,8) }}
        });

        var e50003 = Make(50003, "怪物C", 75, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "回合1", actions = new List<EnemyAction>{
                Dmg(3, 5,6),
                // 超频10层（永久），用 ApplyBuffSelf，duration<=0 表示使用默认永久
                new EnemyAction{ type = EnemyActionType.ApplyBuffToSelf, buffId = 40004, value = 10, duration = 0, timeSlots = new List<int>{5} }
            }}
        });

        var e50004 = Make(50004, "怪物D", 80, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "回合1", actions = new List<EnemyAction>{
                Sh(5, 5,6),
                Dmg(5, 9,10)
            }},
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{
                Dmg(3, 4), Dmg(3, 7), Dmg(3, 10)
            }}
        });

        var e50005 = Make(50005, "超级骇客", 80, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "回合1", actions = new List<EnemyAction>{
                Sh(5, 1),
                BuffPlayer(40007, 1, 1) // 骇入
            }},
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{ Dmg(6, 6) }}
        });

        var e50006 = Make(50006, "乱码怪", 85, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "回合1", actions = new List<EnemyAction>{
                new EnemyAction{ type = EnemyActionType.ApplyBuffToPlayer, buffId = 40008, duration = 1, timeSlots = new List<int>{1}, once = true }
            }},
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{ Dmg(4, 5,6) }},
            new EnemyPhase{ name = "回合3", actions = new List<EnemyAction>{ Dmg(7, 9,10) }}
        });

        // 50007-50009 精英样例
        var e50007 = Make(50007, "机甲战士", 100, new List<int>{40009}, new List<EnemyPhase>{ // 常驻农垒
            new EnemyPhase{ name = "回合1(一次)", once = true, loop = false, actions = new List<EnemyAction>{ Sh(40, 1) }},
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{ Dmg(6, 5,6,7), BuffPlayer(40002, 2, 5) }},
            new EnemyPhase{ name = "回合3", actions = new List<EnemyAction>{ Dmg(4, 3), Dmg(4, 6), Dmg(4, 9), Sh(5, 10) }}
        });

        var e50008 = Make(50008, "超级管理员", 100, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "回合1(一次)", once = true, loop = false, actions = new List<EnemyAction>{ BuffPlayer(40010, 1, 1) }},
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{ Dmg(10, 9,10) }},
            new EnemyPhase{ name = "回合3", actions = new List<EnemyAction>{ Sh(10, 1), BuffPlayer(40003, 2, 1) }}
        });

        var e50009 = Make(50009, "精英C", 110, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "过载(一次)", once = true, loop = false, actions = new List<EnemyAction>{ BuffSelf(40023, 1, 1) }},
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{ Dmg(6, 1), Dmg(6, 10) }},
            new EnemyPhase{ name = "回合3", actions = new List<EnemyAction>{ BuffPlayer(40003, 2, 1), Dmg(10, 10) }},
            new EnemyPhase{ name = "回合4", actions = new List<EnemyAction>{ Sh(10, 1), Dmg(10, 10) }}
        });

        // 50010 Boss 刚大木（状态机由Buff实现）
        var e50010 = Make(50010, "刚大木", 200, new List<int>{40014}, new List<EnemyPhase>());
        // 50010 状态专用脚本
        e50010.normalPhases = new List<EnemyPhase>{
            new EnemyPhase{ name = "正常-回合1", actions = new List<EnemyAction>{ /* 空过 */ }},
            new EnemyPhase{ name = "正常-回合2", actions = new List<EnemyAction>{ Dmg(8, 2) }},
            new EnemyPhase{ name = "正常-回合3", actions = new List<EnemyAction>{ Sh(8, 2) }}
        };
        e50010.weakenedPhases = new List<EnemyPhase>{
            new EnemyPhase{ name = "弱化-回合1", actions = new List<EnemyAction>{ BuffPlayer(40020, 3, 1), BuffPlayer(40021, 3, 1) }},
            new EnemyPhase{ name = "弱化-回合2", actions = new List<EnemyAction>{ Sh(12, 7) }},
            new EnemyPhase{ name = "弱化-回合3", actions = new List<EnemyAction>{ Dmg(6, 5), Dmg(6, 9) }}
        };
        e50010.enhancedPhases = new List<EnemyPhase>{
            new EnemyPhase{ name = "强化-回合1", actions = new List<EnemyAction>{ BuffPlayer(40021, 1, 1) }},
            new EnemyPhase{ name = "强化-回合2", actions = new List<EnemyAction>{ Dmg(12, 2), Sh(10, 6) }},
            new EnemyPhase{ name = "强化-回合3", actions = new List<EnemyAction>{ Dmg(10, 3), Dmg(10, 9) }}
        };

        // 50011 完美机器人（随机三球逻辑在AI中实现，这里仅示例动作）
        var e50011 = Make(50011, "完美机器人", 150, null, new List<EnemyPhase>{
            new EnemyPhase{ name = "回合1", actions = new List<EnemyAction>() },
            new EnemyPhase{ name = "回合2", actions = new List<EnemyAction>{ BuffPlayer(40022, 3, 1), Sh(15, 6) }},
            new EnemyPhase{ name = "回合3", actions = new List<EnemyAction>{ BuffPlayer(40022, 3, 1), Dmg(7, 3), Dmg(7, 7) }},
            new EnemyPhase{ name = "回合4", actions = new List<EnemyAction>{ BuffPlayer(40020, 2, 1), Sh(6, 5,9) }},
            new EnemyPhase{ name = "回合5", actions = new List<EnemyAction>{ Sh(18, 8) }},
            new EnemyPhase{ name = "回合6", actions = new List<EnemyAction>{ BuffPlayer(40021, 2, 1), Dmg(7, 4), Dmg(7, 8) }},
            new EnemyPhase{ name = "回合7", actions = new List<EnemyAction>{ Dmg(16, 5) }}
        });

        var list = new[]{ e50001,e50002,e50003,e50004,e50005,e50006,e50007,e50008,e50009,e50010,e50011 };
        foreach (var so in list)
        {
            string path = $"{dir}/Enemy_{so.id}_{so.displayName}.asset";
            AssetDatabase.CreateAsset(so, path);
            EditorUtility.SetDirty(so);
            Debug.Log($"[EnemySOGenerator] Created: {path}");
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[EnemySOGenerator] 生成完成（数值与时间槽为占位示例，请根据 enemy.md 调整）");
    }
}
#endif
