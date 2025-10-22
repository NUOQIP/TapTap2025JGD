#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using CardCore.Data;
using CardCore.Core;
using System.Collections.Generic;

namespace CardCore.Editor
{
    /// <summary>
    /// CardCore 编辑器工具 - 用于创建和管理 ScriptableObject 资源
    /// </summary>
    public class CardCoreEditor : EditorWindow
    {
        private int tabIndex = 0;
        private readonly string[] tabs = { "法术数据", "卡样式数据" };
        
        // 法术数据字段
        private string spellId = "";
        private string spellName = "";
        private SpellType spellType = SpellType.Base;
        private int manaCost = 0;
        private string description = "";
        
        // Base 类型
        private SpellAction action = SpellAction.Damage;
        
        // Value 类型
        private int value = 0;
        private bool locked = false;
        
        // Modifier 类型
        private ModifierOperation operation = ModifierOperation.Add;
        private Direction direction = Direction.Right;
        private int range = 1;
        
        // 卡样式数据字段
        private int styleId = 1;
        private string styleDescription = "";
        private int cost = 0;
        
        private Vector2 scrollPos;

        [MenuItem("CardCore/资源编辑器")]
        public static void ShowWindow()
        {
            var window = GetWindow<CardCoreEditor>("CardCore 编辑器");
            window.minSize = new Vector2(400, 500);
            window.Show();
        }

        private void OnGUI()
        {
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
            
            GUILayout.Space(10);
            tabIndex = GUILayout.Toolbar(tabIndex, tabs);
            GUILayout.Space(10);

            switch (tabIndex)
            {
                case 0:
                    DrawSpellDataTab();
                    break;
                case 1:
                    DrawCardStyleTab();
                    break;
            }
            
            EditorGUILayout.EndScrollView();
        }

        private void DrawSpellDataTab()
        {
            EditorGUILayout.LabelField("创建法术数据", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            spellId = EditorGUILayout.TextField("ID", spellId);
            spellName = EditorGUILayout.TextField("名称", spellName);
            spellType = (SpellType)EditorGUILayout.EnumPopup("类型", spellType);
            manaCost = EditorGUILayout.IntField("法力消耗", manaCost);
            description = EditorGUILayout.TextField("描述", description);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("类型特定字段", EditorStyles.boldLabel);

            switch (spellType)
            {
                case SpellType.Base:
                    action = (SpellAction)EditorGUILayout.EnumPopup("动作", action);
                    break;
                    
                case SpellType.Value:
                    value = EditorGUILayout.IntField("数值", value);
                    locked = EditorGUILayout.Toggle("锁定", locked);
                    break;
                    
                case SpellType.Modifier:
                    operation = (ModifierOperation)EditorGUILayout.EnumPopup("操作", operation);
                    direction = (Direction)EditorGUILayout.EnumPopup("方向", direction);
                    range = EditorGUILayout.IntField("范围", range);
                    break;
            }

            EditorGUILayout.Space();
            
            if (GUILayout.Button("创建 SpellData", GUILayout.Height(40)))
            {
                CreateSpellData();
            }
        }

        private void DrawCardStyleTab()
        {
            EditorGUILayout.LabelField("创建卡样式数据", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            styleId = EditorGUILayout.IntField("ID", styleId);
            styleDescription = EditorGUILayout.TextField("描述", styleDescription);
            cost = EditorGUILayout.IntField("消耗", cost);

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("容器和序列将使用默认的 3x3 九宫格配置", MessageType.Info);

            EditorGUILayout.Space();
            
            if (GUILayout.Button("创建 CardStyleData", GUILayout.Height(40)))
            {
                CreateCardStyleData();
            }
        }

        private void CreateSpellData()
        {
            if (string.IsNullOrEmpty(spellId))
            {
                EditorUtility.DisplayDialog("错误", "请输入 ID", "确定");
                return;
            }

            // 确保文件夹存在
            string folderPath = "Assets/Resources/Spells";
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                AssetDatabase.CreateFolder("Assets/Resources", "Spells");
            }

            var asset = ScriptableObject.CreateInstance<SpellData>();
            asset.id = spellId;
            asset.spellName = string.IsNullOrEmpty(spellName) ? spellId : spellName;
            asset.spellType = spellType;
            asset.manaCost = manaCost;
            asset.description = description;
            asset.shape = new List<Vector2Int> { Vector2Int.zero }; // 默认形状

            switch (spellType)
            {
                case SpellType.Base:
                    asset.action = action;
                    break;
                case SpellType.Value:
                    asset.value = value;
                    asset.locked = locked;
                    break;
                case SpellType.Modifier:
                    asset.operation = operation;
                    asset.direction = direction;
                    asset.range = range;
                    asset.targetTypes = new List<SpellType> { SpellType.Value };
                    break;
            }

            string path = $"{folderPath}/{spellId}.asset";
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;
            
            Debug.Log($"[CardCore] 已创建法术数据: {path}");
            
            // 清空字段
            spellId = "";
            spellName = "";
        }

        private void CreateCardStyleData()
        {
            if (styleId <= 0)
            {
                EditorUtility.DisplayDialog("错误", "请输入有效的 ID", "确定");
                return;
            }

            // 确保文件夹存在
            string folderPath = "Assets/Resources/CardStyles";
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                AssetDatabase.CreateFolder("Assets/Resources", "CardStyles");
            }

            var asset = ScriptableObject.CreateInstance<CardStyleData>();
            asset.id = styleId;
            asset.description = string.IsNullOrEmpty(styleDescription) ? $"卡样式_{styleId}" : styleDescription;
            asset.cost = cost;
            
            // 默认 3x3 九宫格容器和序列
            asset.container = new List<Vector2Int>
            {
                new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(1, 3),
                new Vector2Int(2, 1), new Vector2Int(2, 2), new Vector2Int(2, 3),
                new Vector2Int(3, 1), new Vector2Int(3, 2), new Vector2Int(3, 3)
            };
            asset.sequence = new List<Vector2Int>(asset.container);

            string path = $"{folderPath}/CardStyle_{styleId}.asset";
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;
            
            Debug.Log($"[CardCore] 已创建卡样式数据: {path}");
            
            // 递增 ID
            styleId++;
        }
    }
}
#endif
