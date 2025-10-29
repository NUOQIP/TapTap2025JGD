#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using CardCore.AI;

public static class EnemyPrefabGenerator
{
    [MenuItem("Tools/Enemies/Generate Prefabs From Definitions")]
    public static void GeneratePrefabs()
    {
        string dir = "Assets/Prefabs/Enemies";
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(dir))
            AssetDatabase.CreateFolder("Assets/Prefabs", "Enemies");

        var defs = AssetDatabase.FindAssets("t:EnemyDefinition")
            .Select(g => AssetDatabase.GUIDToAssetPath(g))
            .Select(p => AssetDatabase.LoadAssetAtPath<EnemyDefinition>(p))
            .Where(x => x != null)
            .OrderBy(x => x.id)
            .ToArray();

        foreach (var def in defs)
        {
            if (def.sprite == null)
            {
                Debug.LogWarning($"[EnemyPrefabGenerator] 敌人 {def.id} {def.displayName} 没有Sprite，跳过生成预制");
                continue;
            }

            string prefabPath = $"{dir}/Enemy_{def.id}_{def.displayName}.prefab";

            GameObject go = new GameObject($"Enemy_{def.id}_{def.displayName}");
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(256, 256);
            var img = go.AddComponent<Image>();
            img.sprite = def.sprite;
            img.preserveAspect = true;

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);

            def.prefab = prefab;
            EditorUtility.SetDirty(def);
            Debug.Log($"[EnemyPrefabGenerator] Created prefab: {prefabPath}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[EnemyPrefabGenerator] 预制体生成完成");
    }
}
#endif
