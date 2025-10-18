#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using CardCore.Data;
using CardCore.Core;

public class CardCoreGeneratorWindow : EditorWindow
{
    // Common
    private const string SpellsResourcePath = "Assets/Resources/Spells";
    private const string CardStylesResourcePath = "Assets/Resources/CardStyles";
    private const string PrefabsPath = "Assets/Prefabs";

    private int _tabIndex = 0;
    private readonly string[] _tabs = new[] { "法术数据", "卡样式", "卡牌预制体" };

    // Spell tab fields
    private string spellId = "damage_001";
    private string spellName = "造成伤害";
    private SpellType spellType = SpellType.Base;
    private int manaCost = 10;
    private string shapeText = "0,0"; // 形状坐标，分号分隔
    private string description = "";

    private SpellAction spellAction = SpellAction.Damage; // Base
    private int valueNumber = 5; // Value
    private bool valueLocked = true; // Value

    private ModifierOperation modifierOperation = ModifierOperation.Multiply; // Modifier
    private List<SpellType> modifierTargets = new List<SpellType> { SpellType.Value, SpellType.Base };
    private Direction modifierDirection = Direction.Right;
    private int modifierRange = 1;

    private TextAsset luaScript; // Global

    // CardStyle tab fields
    private int styleId = 1;
    private string styleDescription = "基础3x3九宫格";
    private string containerText = "1,1;1,2;1,3;2,1;2,2;2,3;3,1;3,2;3,3";
    private string sequenceText = "1,1;1,2;1,3;2,1;2,2;2,3;3,1;3,2;3,3";
    private int cardCost = 0;

    // Card Prefab tab fields
    private CardStyleData selectedStyle;
    private string prefabName = "Card_1";

    [MenuItem("CardCore/生成器 %#g")] // Ctrl/Cmd + Shift + G
    public static void Open()
    {
        var window = GetWindow<CardCoreGeneratorWindow>(true, "CardCore 生成器", true);
        window.minSize = new Vector2(520, 520);
        window.Show();
    }

    private void OnGUI()
    {
        EnsureFolders();

        GUILayout.Space(6);
        _tabIndex = GUILayout.Toolbar(_tabIndex, _tabs);
        GUILayout.Space(8);

        switch (_tabIndex)
        {
            case 0: DrawSpellTab(); break;
            case 1: DrawCardStyleTab(); break;
            case 2: DrawCardPrefabTab(); break;
        }

        GUILayout.FlexibleSpace();
        EditorGUILayout.HelpBox("CardCore 生成器：快速创建『法术数据』『卡样式』『卡牌预制体』。\n标记 * 为必填；形状/坐标使用“x,y;...”格式。", MessageType.Info);
    }

    private void DrawSpellTab()
    {
    EditorGUILayout.LabelField("创建 法术数据 (ScriptableObject)", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        spellId = EditorGUILayout.TextField("* ID", spellId);
        spellName = EditorGUILayout.TextField("* 名称", spellName);
    spellType = DrawSpellTypePopupCN("* 类型", spellType);
        manaCost = EditorGUILayout.IntField("法力消耗", manaCost);
        description = EditorGUILayout.TextField("描述", description);
        shapeText = EditorGUILayout.TextField(new GUIContent("形状坐标", "使用 'x,y;...' 例如 0,0;0,1"), shapeText);

        EditorGUILayout.Space(6);
        switch (spellType)
        {
            case SpellType.Base:
                spellAction = DrawSpellActionPopupCN("动作", spellAction);
                break;
            case SpellType.Value:
                valueNumber = EditorGUILayout.IntField("数值", valueNumber);
                valueLocked = EditorGUILayout.Toggle("锁定", valueLocked);
                break;
            case SpellType.Modifier:
                modifierOperation = DrawModifierOperationPopupCN("运算", modifierOperation);
                modifierDirection = DrawDirectionPopupCN("方向", modifierDirection);
                modifierRange = EditorGUILayout.IntSlider("范围", modifierRange, 1, 8);
                // 目标类型（简单多选）
                EditorGUILayout.LabelField("目标类型");
                DrawSpellTypeMultiSelect(modifierTargets);
                break;
            case SpellType.Global:
                luaScript = (TextAsset)EditorGUILayout.ObjectField("Lua 脚本 (可选)", luaScript, typeof(TextAsset), false);
                break;
        }

        EditorGUILayout.Space(8);
        using (new EditorGUI.DisabledScope(string.IsNullOrWhiteSpace(spellId) || string.IsNullOrWhiteSpace(spellName)))
        {
            if (GUILayout.Button("创建 法术数据 (Resources/Spells)", GUILayout.Height(32)))
            {
                CreateSpellAsset();
            }
        }
    }

    private void DrawCardStyleTab()
    {
    EditorGUILayout.LabelField("创建 卡样式数据 (ScriptableObject)", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        styleId = EditorGUILayout.IntField("* 样式ID", styleId);
        styleDescription = EditorGUILayout.TextField("描述", styleDescription);
        cardCost = EditorGUILayout.IntField("基础费用", cardCost);
        containerText = EditorGUILayout.TextField(new GUIContent("容器坐标", "有效格子: 'x,y;...'"), containerText);
        sequenceText = EditorGUILayout.TextField(new GUIContent("执行顺序", "执行队列: 'x,y;...'"), sequenceText);

        EditorGUILayout.Space(8);
        using (new EditorGUI.DisabledScope(styleId <= 0 || string.IsNullOrWhiteSpace(containerText) || string.IsNullOrWhiteSpace(sequenceText)))
        {
            if (GUILayout.Button("创建 卡样式数据 (Resources/CardStyles)", GUILayout.Height(32)))
            {
                CreateCardStyleAsset();
            }
        }
    }

    private void DrawCardPrefabTab()
    {
    EditorGUILayout.LabelField("从 卡样式数据 生成 卡牌预制体", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

    selectedStyle = (CardStyleData)EditorGUILayout.ObjectField("* 卡样式数据", selectedStyle, typeof(CardStyleData), false);
        prefabName = EditorGUILayout.TextField("预制体名称", string.IsNullOrEmpty(prefabName) && selectedStyle != null ? $"Card_{selectedStyle.id}" : prefabName);

        EditorGUILayout.Space(8);
        using (new EditorGUI.DisabledScope(selectedStyle == null))
        {
            if (GUILayout.Button("创建 卡牌预制体 (Prefabs)", GUILayout.Height(32)))
            {
                CreateCardPrefab();
            }
        }
    }

    private void CreateSpellAsset()
    {
        EnsureFolders();
        var asset = ScriptableObject.CreateInstance<SpellData>();
        asset.id = spellId.Trim();
        asset.spellName = spellName.Trim();
        asset.spellType = spellType;
        asset.manaCost = manaCost;
        asset.description = description ?? string.Empty;
        asset.shape = ParseVector2IntList(shapeText);

        switch (spellType)
        {
            case SpellType.Base:
                asset.action = spellAction;
                break;
            case SpellType.Value:
                asset.value = valueNumber;
                asset.locked = valueLocked;
                break;
            case SpellType.Modifier:
                asset.operation = modifierOperation;
                asset.direction = modifierDirection;
                asset.range = Mathf.Max(1, modifierRange);
                asset.targetTypes = new List<SpellType>(modifierTargets);
                break;
            case SpellType.Global:
                asset.luaScript = luaScript;
                break;
        }

        string path = Path.Combine(SpellsResourcePath, asset.id + ".asset");
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(asset);
        Debug.Log($"[CardCore] 法术数据已创建: {path}");
    }

    private void CreateCardStyleAsset()
    {
        EnsureFolders();
        var asset = ScriptableObject.CreateInstance<CardStyleData>();
        asset.id = styleId;
        asset.description = styleDescription ?? string.Empty;
        asset.cardCost = cardCost;
        asset.containerShape = ParseVector2IntList(containerText);
        asset.executionSequence = ParseVector2IntList(sequenceText);

        string path = Path.Combine(CardStylesResourcePath, $"CardStyle_{asset.id}.asset");
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(asset);
        Debug.Log($"[CardCore] 卡样式数据已创建: {path}");
    }

    private void CreateCardPrefab()
    {
        EnsureFolders();
        if (selectedStyle == null)
        {
            Debug.LogError("请选择一个 CardStyleData。");
            return;
        }

        var go = new GameObject(string.IsNullOrEmpty(prefabName) ? $"Card_{selectedStyle.id}" : prefabName);
        var card = go.AddComponent<Card>();

        // 将样式数据写入到 Card 组件的序列化字段
        card.styleId = selectedStyle.id;
        card.description = selectedStyle.description;
        card.cardCost = selectedStyle.cardCost;
        card.containerShape = new List<Vector2Int>(selectedStyle.containerShape);
        card.executionSequence = new List<Vector2Int>(selectedStyle.executionSequence);

        string prefabPath = Path.Combine(PrefabsPath, go.name + ".prefab");
        prefabPath = AssetDatabase.GenerateUniqueAssetPath(prefabPath);

        PrefabUtility.SaveAsPrefabAsset(go, prefabPath, out bool success);
        DestroyImmediate(go);

        if (success)
        {
            AssetDatabase.Refresh();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            EditorGUIUtility.PingObject(prefab);
            Debug.Log($"[CardCore] 卡牌预制体已创建: {prefabPath}");
        }
        else
        {
            Debug.LogError("保存预制体失败。");
        }
    }

    private static List<Vector2Int> ParseVector2IntList(string text)
    {
        var list = new List<Vector2Int>();
        if (string.IsNullOrWhiteSpace(text)) return list;
        var parts = text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var p in parts)
        {
            var xy = p.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (xy.Length == 2 && int.TryParse(xy[0].Trim(), out int x) && int.TryParse(xy[1].Trim(), out int y))
            {
                list.Add(new Vector2Int(x, y));
            }
        }
        if (list.Count == 0) list.Add(Vector2Int.zero);
        return list;
    }

    private void DrawSpellTypeMultiSelect(List<SpellType> values)
    {
        EditorGUILayout.BeginHorizontal();
        foreach (SpellType t in Enum.GetValues(typeof(SpellType)))
        {
            bool has = values.Contains(t);
            bool toggled = GUILayout.Toggle(has, SpellTypeCN(t), GUILayout.Width(90));
            if (toggled && !has) values.Add(t);
            if (!toggled && has) values.Remove(t);
        }
        EditorGUILayout.EndHorizontal();
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets/Resources");
        EnsureFolder(SpellsResourcePath);
        EnsureFolder(CardStylesResourcePath);
        EnsureFolder(PrefabsPath);
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string leaf = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent))
            {
                // 递归创建父目录
                EnsureFolder(parent);
            }
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }

    // 中文显示辅助：提供中文名与下拉选择
    private static string SpellTypeCN(SpellType t)
    {
        switch (t)
        {
            case SpellType.Base: return "基础";
            case SpellType.Value: return "数值";
            case SpellType.Modifier: return "修饰器";
            case SpellType.Global: return "全局";
            default: return t.ToString();
        }
    }

    private static string SpellActionCN(SpellAction a)
    {
        switch (a)
        {
            case SpellAction.Damage: return "伤害";
            case SpellAction.Draw: return "抽牌";
            case SpellAction.Discard: return "弃牌";
            default: return a.ToString();
        }
    }

    private static string ModifierOperationCN(ModifierOperation op)
    {
        switch (op)
        {
            case ModifierOperation.Add: return "加";
            case ModifierOperation.Subtract: return "减";
            case ModifierOperation.Multiply: return "乘";
            case ModifierOperation.Divide: return "除";
            default: return op.ToString();
        }
    }

    private static string DirectionCN(Direction d)
    {
        switch (d)
        {
            case Direction.Right: return "右";
            case Direction.Left: return "左";
            case Direction.Up: return "上";
            case Direction.Down: return "下";
            case Direction.Adjacent: return "相邻";
            case Direction.All: return "全位";
            default: return d.ToString();
        }
    }

    private static SpellType DrawSpellTypePopupCN(string label, SpellType value)
    {
        var values = (SpellType[])Enum.GetValues(typeof(SpellType));
        string[] names = Array.ConvertAll(values, v => SpellTypeCN(v));
        int idx = Array.IndexOf(values, value);
        int newIdx = EditorGUILayout.Popup(label, Mathf.Max(0, idx), names);
        return values[Mathf.Clamp(newIdx, 0, values.Length - 1)];
    }

    private static SpellAction DrawSpellActionPopupCN(string label, SpellAction value)
    {
        var values = (SpellAction[])Enum.GetValues(typeof(SpellAction));
        string[] names = Array.ConvertAll(values, v => SpellActionCN(v));
        int idx = Array.IndexOf(values, value);
        int newIdx = EditorGUILayout.Popup(label, Mathf.Max(0, idx), names);
        return values[Mathf.Clamp(newIdx, 0, values.Length - 1)];
    }

    private static ModifierOperation DrawModifierOperationPopupCN(string label, ModifierOperation value)
    {
        var values = (ModifierOperation[])Enum.GetValues(typeof(ModifierOperation));
        string[] names = Array.ConvertAll(values, v => ModifierOperationCN(v));
        int idx = Array.IndexOf(values, value);
        int newIdx = EditorGUILayout.Popup(label, Mathf.Max(0, idx), names);
        return values[Mathf.Clamp(newIdx, 0, values.Length - 1)];
    }

    private static Direction DrawDirectionPopupCN(string label, Direction value)
    {
        var values = (Direction[])Enum.GetValues(typeof(Direction));
        string[] names = Array.ConvertAll(values, v => DirectionCN(v));
        int idx = Array.IndexOf(values, value);
        int newIdx = EditorGUILayout.Popup(label, Mathf.Max(0, idx), names);
        return values[Mathf.Clamp(newIdx, 0, values.Length - 1)];
    }
}
#endif
