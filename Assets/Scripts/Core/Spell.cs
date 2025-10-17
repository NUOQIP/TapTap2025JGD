using UnityEngine;
using System.Collections.Generic;
using CardCore.Data;

namespace CardCore.Core
{
    public abstract class Spell : MonoBehaviour
    {
        [Header("基础属性")]
        public string id;
        public string spellName;
        public SpellType spellType;
        public int manaCost;
        public List<Vector2Int> shape;
        [TextArea] public string description;

        [Header("运行时属性")]
        [HideInInspector] public Card card;
        [HideInInspector] public Vector2Int position;

        /// <summary>
        /// 从ScriptableObject初始化
        /// </summary>
        /// <param name="data"></param>
        public virtual void Initialize(SpellData data)
        {
            this.id = data.id;
            this.spellName = data.spellName;
            this.spellType = data.spellType;
            this.manaCost = data.manaCost;
            this.shape = new List<Vector2Int>(data.shape);
            this.description = data.description;
        }

        public abstract SpellResult Execute(SpellContext context);

        public virtual void OnAddToCard(Card card, Vector2Int position)
        {
            this.card = card;
            this.position = position;
        }

        public virtual void OnRemoveFromCard()
        {
            this.card = null;
        }

        public List<Vector2Int> GetOccupiedPositions(Vector2Int anchorPos)
        {
            var occupied = new List<Vector2Int>();
            foreach (var relativePos in shape)
            {
                occupied.Add(anchorPos + relativePos);
            }
            return occupied;
        }
    }
}
