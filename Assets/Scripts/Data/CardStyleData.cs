using UnityEngine;
using System.Collections.Generic;

namespace CardCore.Data
{
    [CreateAssetMenu(fileName = "NewCardStyle", menuName = "CardCore/Card Style Data")]
    public class CardStyleData : ScriptableObject
    {
        public int id;
        public string description;
        public List<Vector2Int> containerShape;
        public List<Vector2Int> executionSequence;
        public int cardCost;
    }
}
