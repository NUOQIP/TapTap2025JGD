using System;
using System.Collections.Generic;
using UnityEngine;
using CardCore.Core;

namespace CardCore.Data
{
    /// <summary>
    /// 法术数据 - 用于 ScriptableObject
    /// </summary>
    [Serializable]
    public class SpellData : ScriptableObject
    {
        public string id;
        public string spellName;
        public SpellType spellType;
        public int manaCost;
        public List<Vector2Int> shape = new List<Vector2Int>();
        public string description;

        // Base 类型字段
        public SpellAction action;

        // Value 类型字段
        public int value;
        public bool locked;

        // Modifier 类型字段
        public ModifierOperation operation;
        public List<SpellType> targetTypes = new List<SpellType>();
        public Direction direction;
        public int range;

        // Global 类型字段
        public TextAsset luaScript;
    }

    /// <summary>
    /// 卡样式数据 - 用于 ScriptableObject
    /// </summary>
    [Serializable]
    public class CardStyleData : ScriptableObject
    {
        public int id;
        public string description;
        public List<Vector2Int> container = new List<Vector2Int>();
        public List<Vector2Int> sequence = new List<Vector2Int>();
        public int cost;
    }

    /// <summary>
    /// 从 JSON 导入的法术数据结构
    /// </summary>
    [Serializable]
    public class SpellDataFromJson
    {
        public string spell_id;
        public string spell_name;
        public string spell_type;
        public int mana_cost;
        public List<Vector2Int> shape;
        public string description;

        // Base
        public string spell_action;

        // Value
        public int value_number;
        public bool value_locked;

        // Modifier
        public string modifier_operation;
        public List<string> modifier_targets;
        public string modifier_direction;
        public int modifier_range;

        // Global
        public string lua_script_path;
    }

    /// <summary>
    /// JSON 配置文件的根结构
    /// </summary>
    [Serializable]
    public class SpellConfigCollection
    {
        public List<SpellDataFromJson> base_spells = new List<SpellDataFromJson>();
        public List<SpellDataFromJson> value_spells = new List<SpellDataFromJson>();
        public List<SpellDataFromJson> modifier_spells = new List<SpellDataFromJson>();
        public List<SpellDataFromJson> global_spells = new List<SpellDataFromJson>();
    }

    /// <summary>
    /// 卡样式 JSON 数据结构
    /// </summary>
    [Serializable]
    public class CardStyleDataFromJson
    {
        public int style_id;
        public string description;
        public List<List<int>> container;
        public List<List<int>> sequence;
        public int card_cost;
    }

    /// <summary>
    /// 卡样式配置集合
    /// </summary>
    [Serializable]
    public class CardStyleCollection
    {
        public List<CardStyleDataFromJson> card_styles = new List<CardStyleDataFromJson>();
    }
}
