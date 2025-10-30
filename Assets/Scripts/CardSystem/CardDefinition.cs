// CardDefinition.cs
using System;
using System.Collections.Generic;
using UnityEngine;
using CardSystem; // Spell 在此命名空间

namespace CardCore.CardSystem.Defs
{
    [CreateAssetMenu(menuName = "CardCore/Card Definition", fileName = "CardDefinition")]
    public class CardDefinition : ScriptableObject
    {
        [Header("基础信息")]
        public int cardId;
        public string cardName = "New Card";
        public int xValue = 5;

        [Tooltip("X值(Number)的放置坐标（以Spell形状归一化后左上角为锚点）")]
        public Vector2Int valueLocation = new Vector2Int(1, 1);

        [Header("执行路径（按顺序）")]
        public List<Vector2Int> backpackExec = new List<Vector2Int>
        {
            new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(1, 3)
        };

        [Serializable]
        public class SpellPlacement
        {
            public Spell spell;

            [Tooltip("放置坐标（以归一化左上为锚点）。若放不下，会尝试以该坐标为覆盖点进行兜底放置。")]
            public Vector2Int location;

            [Range(0, 270)] public int rotation; // 0/90/180/270
            public bool allowOverwrite = false;
            public bool replaceExistingNumber = false; // 通常不需要替换构造函数里创建的Number
        }

        [Header("初始放置的 Spells（除Number以外）")]
        public List<SpellPlacement> spells = new List<SpellPlacement>();
    }
}