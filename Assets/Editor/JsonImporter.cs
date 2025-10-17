#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using CardCore.Data;

public class JsonImporter
{
    [MenuItem("CardCore/Import SpellConfig.json")]
    public static void ImportSpellConfig()
    {
        string jsonPath = EditorUtility.OpenFilePanel("Select SpellConfig.json", Application.dataPath, "json");
        if (string.IsNullOrEmpty(jsonPath)) return;

        string jsonText = File.ReadAllText(jsonPath);
        SpellConfigCollection spellConfig = JsonUtility.FromJson<SpellConfigCollection>(jsonText);

        string spellResourcePath = "Assets/Resources/Spells";
        if (!Directory.Exists(spellResourcePath))
        {
            Directory.CreateDirectory(spellResourcePath);
        }

        // Import Base Spells
        foreach (var data in spellConfig.base_spells)
        {
            CreateSpellDataAsset(data, spellResourcePath);
        }
        // Import Value Spells
        foreach (var data in spellConfig.value_spells)
        {
            CreateSpellDataAsset(data, spellResourcePath);
        }
        // Import Modifier Spells
        foreach (var data in spellConfig.modifier_spells)
        {
            CreateSpellDataAsset(data, spellResourcePath);
        }
        // Import Global Spells
        foreach (var data in spellConfig.global_spells)
        {
            CreateSpellDataAsset(data, spellResourcePath);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SpellConfig.json imported successfully!");
    }

    private static void CreateSpellDataAsset(SpellDataFromJson data, string path)
    {
        SpellData asset = ScriptableObject.CreateInstance<SpellData>();
        asset.id = data.id;
        asset.spellName = data.name;
        asset.manaCost = data.mana_cost;
        asset.description = data.description;
        
        if (data.shape != null)
        {
            asset.shape = new System.Collections.Generic.List<Vector2Int>();
            foreach (var pos in data.shape)
            {
                asset.shape.Add(new Vector2Int(pos[0], pos[1]));
            }
        }

        switch (data.type)
        {
            case "base":
                asset.spellType = SpellType.Base;
                System.Enum.TryParse(data.action, true, out asset.action);
                break;
            case "value":
                asset.spellType = SpellType.Value;
                asset.value = data.value;
                asset.locked = data.locked;
                break;
            case "modifier":
                asset.spellType = SpellType.Modifier;
                System.Enum.TryParse(data.operation, true, out asset.operation);
                asset.targetTypes = new System.Collections.Generic.List<SpellType>();
                if (data.target_types != null)
                {
                    foreach (var typeStr in data.target_types)
                    {
                        if(System.Enum.TryParse<SpellType>(typeStr, true, out var spellType))
                        {
                            asset.targetTypes.Add(spellType);
                        }
                    }
                }
                System.Enum.TryParse(data.direction, true, out asset.direction);
                asset.range = data.range;
                break;
            case "global":
                asset.spellType = SpellType.Global;
                // asset.luaScript should be assigned manually
                break;
        }

        string assetPath = $"{path}/{asset.id}.asset";
        AssetDatabase.CreateAsset(asset, assetPath);
    }

    [MenuItem("CardCore/Import CardBaseStyle.json")]
    public static void ImportCardBaseStyle()
    {
        string jsonPath = EditorUtility.OpenFilePanel("Select CardBaseStyle.json", Application.dataPath, "json");
        if (string.IsNullOrEmpty(jsonPath)) return;

        string jsonText = File.ReadAllText(jsonPath);
        CardStyleCollection cardStyleCollection = JsonUtility.FromJson<CardStyleCollection>(jsonText);

        string cardStyleResourcePath = "Assets/Resources/CardStyles";
        if (!Directory.Exists(cardStyleResourcePath))
        {
            Directory.CreateDirectory(cardStyleResourcePath);
        }

        foreach (var styleData in cardStyleCollection.backpacks)
        {
            CardStyleData asset = ScriptableObject.CreateInstance<CardStyleData>();
            asset.id = styleData.id;
            asset.description = styleData.description;
            
            asset.containerShape = new System.Collections.Generic.List<Vector2Int>();
            foreach(var pos in styleData.container)
            {
                asset.containerShape.Add(new Vector2Int(pos[0], pos[1]));
            }

            asset.executionSequence = new System.Collections.Generic.List<Vector2Int>();
            foreach(var pos in styleData.execution_sequence)
            {
                asset.executionSequence.Add(new Vector2Int(pos[0], pos[1]));
            }

            string assetPath = $"{cardStyleResourcePath}/CardStyle_{asset.id}.asset";
            AssetDatabase.CreateAsset(asset, assetPath);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("CardBaseStyle.json imported successfully!");
    }


    // Helper classes for JSON deserialization
    [System.Serializable]
    private class SpellConfigCollection
    {
        public SpellDataFromJson[] base_spells;
        public SpellDataFromJson[] value_spells;
        public SpellDataFromJson[] modifier_spells;
        public SpellDataFromJson[] global_spells;
    }

    [System.Serializable]
    private class SpellDataFromJson
    {
        public string id;
        public string name;
        public string type;
        public int mana_cost;
        public int[][] shape;
        public string description;
        public string action;
        public int value;
        public bool locked;
        public string operation;
        public string[] target_types;
        public string direction;
        public int range;
        public string lua_script;
    }

    [System.Serializable]
    private class CardStyleCollection
    {
        public CardStyleFromJson[] backpacks;
    }

    [System.Serializable]
    private class CardStyleFromJson
    {
        public int id;
        public string description;
        public int[][] container;
        public int[][] execution_sequence;
    }
}
#endif
