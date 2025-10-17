using UnityEngine;
using System.Collections.Generic;
using CardCore.Data;

namespace CardCore.Data
{
    [CreateAssetMenu(fileName = "NewSpellData", menuName = "CardCore/Spell Data")]
    public class SpellData : ScriptableObject
    {
        [Header("通用属性")]
        public string id;
        public string spellName;
        public SpellType spellType;
        public int manaCost;
        public List<Vector2Int> shape = new List<Vector2Int> { Vector2Int.zero };
        [TextArea] public string description;

        [Header("基础类专用")]
        [Tooltip("仅当 SpellType 为 Base 时有效")]
        public SpellAction action;

        [Header("数值类专用")]
        [Tooltip("仅当 SpellType 为 Value 时有效")]
        public int value;
        [Tooltip("仅当 SpellType 为 Value 时有效")]
        public bool locked = true;

        [Header("修饰类专用")]
        [Tooltip("仅当 SpellType 为 Modifier 时有效")]
        public ModifierOperation operation;
        [Tooltip("仅当 SpellType 为 Modifier 时有效")]
        public List<SpellType> targetTypes;
        [Tooltip("仅当 SpellType 为 Modifier 时有效")]
        public Direction direction;
        [Tooltip("仅当 SpellType 为 Modifier 时有效")]
        public int range = 1;

        [Header("全局类专用")]
        [Tooltip("仅当 SpellType 为 Global 时有效")]
        public TextAsset luaScript;
    }
}
