using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using CardCore.Data;
using CardCore.Core;

namespace CardCore.Managers
{
    public class CardManager : MonoBehaviour
    {
        public static CardManager Instance { get; private set; }

        [SerializeField] private string cardStylePath = "CardStyles";
        [SerializeField] private GameObject cardPrefab; // 需要一个包含Card组件的预制体

        private Dictionary<int, CardStyleData> _cardStyles = new Dictionary<int, CardStyleData>();

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadCardStyles();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void LoadCardStyles()
        {
            var styleAssets = Resources.LoadAll<CardStyleData>(cardStylePath);
            foreach (var style in styleAssets)
            {
                if (!_cardStyles.ContainsKey(style.id))
                {
                    _cardStyles.Add(style.id, style);
                }
                else
                {
                    Debug.LogWarning($"重复的卡牌样式ID: {style.id}");
                }
            }
            Debug.Log($"加载了 {_cardStyles.Count} 个卡牌样式。");
        }

        public Card CreateCard(int styleId, Vector3 position, Quaternion rotation)
        {
            if (!_cardStyles.TryGetValue(styleId, out CardStyleData data))
            {
                Debug.LogError($"未找到ID为 '{styleId}' 的卡牌样式。");
                return null;
            }

            if (cardPrefab == null)
            {
                Debug.LogError("Card Prefab 未设置！");
                return null;
            }

            GameObject cardObj = Instantiate(cardPrefab, position, rotation);
            Card cardComponent = cardObj.GetComponent<Card>();
            if (cardComponent == null)
            {
                Debug.LogError("Card Prefab 上没有找到 Card 组件！");
                Destroy(cardObj);
                return null;
            }

            cardComponent.Initialize(data);
            cardObj.name = $"Card_{styleId}_{data.description}";
            return cardComponent;
        }

        public List<int> GetAvailableStyleIds()
        {
            return new List<int>(_cardStyles.Keys);
        }
    }
}
