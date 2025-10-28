using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UI;

namespace CardCore.UI
{
    /// <summary>
    /// 卡牌预制体生成器 - 用于在编辑器中快速创建卡牌UI预制体
    /// </summary>
    public class CardPrefabGenerator : MonoBehaviour
    {
        [Header("卡牌样式配置")]
        [SerializeField] private Vector2 cardSize = new Vector2(200, 280);
        [SerializeField] private Color cardBackgroundColor = new Color(0.9f, 0.9f, 0.85f, 1f);
        [SerializeField] private Color cardBorderColor = new Color(0.3f, 0.2f, 0.1f, 1f);
        
        [ContextMenu("Create Card Prefab")]
        public void CreateCardPrefab()
        {
            // 创建主卡牌对象
            GameObject card = new GameObject("CardPrefab");
            
            // 添加RectTransform
            var rectTransform = card.AddComponent<RectTransform>();
            rectTransform.sizeDelta = cardSize;
            
            // 添加Image作为背景
            var bgImage = card.AddComponent<Image>();
            bgImage.color = cardBackgroundColor;
            bgImage.raycastTarget = true;
            
            // 添加CardView组件
            card.AddComponent<CardView>();
            
            // 添加CanvasGroup（用于拖拽透明度控制）
            card.AddComponent<CanvasGroup>();
            
            // 创建边框
            GameObject border = CreateBorder(card.transform);
            
            // 创建卡牌名称
            GameObject cardName = CreateCardName(card.transform);
            
            // 创建卡牌数值
            GameObject cardValue = CreateCardValue(card.transform);
            
            // 创建法术容器（背包区域）
            GameObject spellContainer = CreateSpellContainer(card.transform);
            
            // 创建稀有度指示器
            GameObject rarityIndicator = CreateRarityIndicator(card.transform);
            
            Debug.Log($"[CardPrefab] 卡牌预制体创建完成！请将 {card.name} 保存为预制体。");
        }
        
        private GameObject CreateBorder(Transform parent)
        {
            GameObject border = new GameObject("Border");
            border.transform.SetParent(parent, false);
            
            var outline = border.AddComponent<Outline>();
            outline.effectColor = cardBorderColor;
            outline.effectDistance = new Vector2(3, -3);
            
            return border;
        }
        
        private GameObject CreateCardName(Transform parent)
        {
            GameObject nameObj = new GameObject("CardName");
            nameObj.transform.SetParent(parent, false);
            
            var rectTransform = nameObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 0.85f);
            rectTransform.anchorMax = new Vector2(1, 0.95f);
            rectTransform.offsetMin = new Vector2(10, 0);
            rectTransform.offsetMax = new Vector2(-10, 0);
            
            var tmp = nameObj.AddComponent<TextMeshProUGUI>();
            tmp.text = "卡牌名称";
            tmp.fontSize = 20;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.black;
            
            return nameObj;
        }
        
        private GameObject CreateCardValue(Transform parent)
        {
            GameObject valueObj = new GameObject("CardValue");
            valueObj.transform.SetParent(parent, false);
            
            // 创建圆形背景
            var bgObj = new GameObject("ValueBackground");
            bgObj.transform.SetParent(valueObj.transform, false);
            var bgRect = bgObj.AddComponent<RectTransform>();
            bgRect.sizeDelta = new Vector2(60, 60);
            bgRect.anchoredPosition = new Vector2(-60, 100);
            
            var bgImage = bgObj.AddComponent<Image>();
            bgImage.color = new Color(1f, 0.8f, 0.2f, 1f); // 金色
            bgImage.sprite = Resources.Load<Sprite>("UI/Circle"); // 需要一个圆形Sprite
            
            // 数值文字
            GameObject textObj = new GameObject("ValueText");
            textObj.transform.SetParent(bgObj.transform, false);
            var textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = "5";
            tmp.fontSize = 32;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            
            return valueObj;
        }
        
        private GameObject CreateSpellContainer(Transform parent)
        {
            GameObject container = new GameObject("SpellContainer");
            container.transform.SetParent(parent, false);
            
            var rectTransform = container.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.1f, 0.25f);
            rectTransform.anchorMax = new Vector2(0.9f, 0.8f);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            
            // 添加网格背景
            var bgImage = container.AddComponent<Image>();
            bgImage.color = new Color(0.8f, 0.8f, 0.75f, 0.5f);
            
            // 添加GridLayoutGroup用于显示法术图标
            var grid = container.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(30, 30);
            grid.spacing = new Vector2(2, 2);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5; // 5x5网格
            
            return container;
        }
        
        private GameObject CreateRarityIndicator(Transform parent)
        {
            GameObject rarity = new GameObject("RarityIndicator");
            rarity.transform.SetParent(parent, false);
            
            var rectTransform = rarity.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 0);
            rectTransform.anchorMax = new Vector2(1, 0.15f);
            rectTransform.offsetMin = new Vector2(5, 5);
            rectTransform.offsetMax = new Vector2(-5, -5);
            
            var bgImage = rarity.AddComponent<Image>();
            bgImage.color = new Color(0.5f, 0.5f, 0.5f, 0.3f);
            
            // 添加星星或其他稀有度标识
            for (int i = 0; i < 3; i++)
            {
                GameObject star = new GameObject($"Star_{i}");
                star.transform.SetParent(rarity.transform, false);
                
                var starRect = star.AddComponent<RectTransform>();
                starRect.sizeDelta = new Vector2(20, 20);
                starRect.anchoredPosition = new Vector2(-40 + i * 25, 0);
                
                var starImage = star.AddComponent<Image>();
                starImage.color = new Color(1f, 0.8f, 0.2f, 0.5f);
            }
            
            return rarity;
        }
        
        [ContextMenu("Create Simple Card Prefab")]
        public void CreateSimpleCardPrefab()
        {
            // 创建简化版卡牌（无需额外资源）
            GameObject card = new GameObject("SimpleCardPrefab");
            
            var rectTransform = card.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(150, 210);
            
            var bgImage = card.AddComponent<Image>();
            bgImage.color = new Color(0.95f, 0.95f, 0.9f, 1f);
            
            card.AddComponent<CardView>();
            card.AddComponent<CanvasGroup>();
            
            // 名称
            GameObject nameObj = new GameObject("CardNameText");
            nameObj.transform.SetParent(card.transform, false);
            var nameRect = nameObj.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0.8f);
            nameRect.anchorMax = new Vector2(1, 0.95f);
            nameRect.offsetMin = new Vector2(5, 0);
            nameRect.offsetMax = new Vector2(-5, 0);
            
            var nameText = nameObj.AddComponent<TextMeshProUGUI>();
            nameText.text = "卡牌";
            nameText.fontSize = 16;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.color = Color.black;
            
            // 数值
            GameObject valueObj = new GameObject("CardValueText");
            valueObj.transform.SetParent(card.transform, false);
            var valueRect = valueObj.AddComponent<RectTransform>();
            valueRect.anchorMin = new Vector2(0, 0.05f);
            valueRect.anchorMax = new Vector2(1, 0.2f);
            valueRect.offsetMin = new Vector2(5, 0);
            valueRect.offsetMax = new Vector2(-5, 0);
            
            var valueText = valueObj.AddComponent<TextMeshProUGUI>();
            valueText.text = "5";
            valueText.fontSize = 32;
            valueText.fontStyle = FontStyles.Bold;
            valueText.alignment = TextAlignmentOptions.Center;
            valueText.color = new Color(0.2f, 0.2f, 0.8f, 1f);
            
            // 容器
            GameObject container = new GameObject("SpellContainer");
            container.transform.SetParent(card.transform, false);
            var containerRect = container.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.1f, 0.25f);
            containerRect.anchorMax = new Vector2(0.9f, 0.75f);
            containerRect.offsetMin = Vector2.zero;
            containerRect.offsetMax = Vector2.zero;
            
            var containerImage = container.AddComponent<Image>();
            containerImage.color = new Color(0.7f, 0.7f, 0.7f, 0.3f);
            
            Debug.Log($"[CardPrefab] 简化卡牌预制体创建完成！将 {card.name} 保存到 Assets/Prefabs/ 文件夹。");
        }
    }
}
