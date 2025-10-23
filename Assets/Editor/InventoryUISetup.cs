using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

namespace CardCore.Editor
{
    /// <summary>
    /// 快速创建背包UI的编辑器工具
    /// </summary>
    public class InventoryUISetup
    {
        [MenuItem("Tools/Setup Inventory UI")]
        public static void SetupInventoryUI()
        {
            // 查找或创建Canvas
            Canvas canvas = Object.FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("Canvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<CanvasScaler>();
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // 创建背包面板
            GameObject inventoryPanel = new GameObject("InventoryPanel");
            inventoryPanel.transform.SetParent(canvas.transform, false);
            
            RectTransform panelRect = inventoryPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.1f, 0.1f);
            panelRect.anchorMax = new Vector2(0.9f, 0.9f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            Image panelImage = inventoryPanel.AddComponent<Image>();
            panelImage.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

            // 创建标题
            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(inventoryPanel.transform, false);
            
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.9f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(10, 0);
            titleRect.offsetMax = new Vector2(-10, -10);

            TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "卡牌背包 (按TAB关闭)";
            titleText.fontSize = 32;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.white;

            // 创建关闭按钮
            GameObject closeButtonObj = new GameObject("CloseButton");
            closeButtonObj.transform.SetParent(inventoryPanel.transform, false);
            
            RectTransform closeRect = closeButtonObj.AddComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(0.95f, 0.95f);
            closeRect.anchorMax = new Vector2(1, 1);
            closeRect.offsetMin = new Vector2(-50, -50);
            closeRect.offsetMax = Vector2.zero;

            Image closeImage = closeButtonObj.AddComponent<Image>();
            closeImage.color = Color.red;
            
            Button closeButton = closeButtonObj.AddComponent<Button>();

            GameObject closeTextObj = new GameObject("Text");
            closeTextObj.transform.SetParent(closeButtonObj.transform, false);
            TextMeshProUGUI closeText = closeTextObj.AddComponent<TextMeshProUGUI>();
            closeText.text = "X";
            closeText.fontSize = 24;
            closeText.alignment = TextAlignmentOptions.Center;
            closeText.color = Color.white;
            RectTransform closeTextRect = closeTextObj.GetComponent<RectTransform>();
            closeTextRect.anchorMin = Vector2.zero;
            closeTextRect.anchorMax = Vector2.one;
            closeTextRect.offsetMin = Vector2.zero;
            closeTextRect.offsetMax = Vector2.zero;

            // 创建主分割区域（左边卡牌列表，右边编辑器）
            CreateCardListPanel(inventoryPanel.transform);
            CreateCardEditorPanel(inventoryPanel.transform);

            // 添加InventoryUI组件
            var inventoryUI = inventoryPanel.AddComponent<UI.InventoryUI>();

            // 连接引用（通过序列化字段）
            SerializedObject serializedUI = new SerializedObject(inventoryUI);
            serializedUI.FindProperty("inventoryPanel").objectReferenceValue = inventoryPanel;
            serializedUI.FindProperty("titleText").objectReferenceValue = titleText;
            serializedUI.FindProperty("closeButton").objectReferenceValue = closeButton;
            serializedUI.ApplyModifiedProperties();

            // 创建InputManager
            GameObject inputManagerObj = new GameObject("InputManager");
            inputManagerObj.AddComponent<Input.InputManager>();

            Debug.Log("Inventory UI created successfully!");
            Selection.activeGameObject = inventoryPanel;
        }

        private static void CreateCardListPanel(Transform parent)
        {
            GameObject cardListPanel = new GameObject("CardListPanel");
            cardListPanel.transform.SetParent(parent, false);
            
            RectTransform rect = cardListPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(0.35f, 0.85f);
            rect.offsetMin = new Vector2(10, 10);
            rect.offsetMax = new Vector2(-5, -10);

            Image image = cardListPanel.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            // 标题
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(cardListPanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.95f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;
            
            TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "卡牌列表";
            titleText.fontSize = 20;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.yellow;

            // 滚动视图
            GameObject scrollView = new GameObject("ScrollView");
            scrollView.transform.SetParent(cardListPanel.transform, false);
            
            RectTransform scrollRect = scrollView.AddComponent<RectTransform>();
            scrollRect.anchorMin = new Vector2(0, 0);
            scrollRect.anchorMax = new Vector2(1, 0.95f);
            scrollRect.offsetMin = new Vector2(5, 5);
            scrollRect.offsetMax = new Vector2(-5, 0);

            ScrollRect scroll = scrollView.AddComponent<ScrollRect>();
            scrollView.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.15f, 1f);

            // Content
            GameObject content = new GameObject("Content");
            content.transform.SetParent(scrollView.transform, false);
            RectTransform contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.sizeDelta = new Vector2(0, 500);

            VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5;
            layout.padding = new RectOffset(5, 5, 5, 5);
            layout.childForceExpandHeight = false;
            layout.childControlHeight = true;

            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.content = contentRect;
            scroll.viewport = scrollRect;
            scroll.vertical = true;
            scroll.horizontal = false;

            Debug.Log("Card list panel created with ScrollView");
        }

        private static void CreateCardEditorPanel(Transform parent)
        {
            GameObject editorPanel = new GameObject("CardEditorPanel");
            editorPanel.transform.SetParent(parent, false);
            
            RectTransform rect = editorPanel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.37f, 0);
            rect.anchorMax = new Vector2(1, 0.85f);
            rect.offsetMin = new Vector2(5, 10);
            rect.offsetMax = new Vector2(-10, -10);

            Image image = editorPanel.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            // 标题
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(editorPanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.95f);
            titleRect.anchorMax = new Vector2(1, 1);
            
            TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "卡牌编辑器";
            titleText.fontSize = 20;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.yellow;

            // 卡牌名称显示
            GameObject nameObj = new GameObject("CardName");
            nameObj.transform.SetParent(editorPanel.transform, false);
            RectTransform nameRect = nameObj.AddComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0.88f);
            nameRect.anchorMax = new Vector2(1, 0.95f);
            nameRect.offsetMin = new Vector2(10, 0);
            nameRect.offsetMax = new Vector2(-10, 0);
            
            TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
            nameText.text = "选择一张卡牌进行编辑";
            nameText.fontSize = 18;
            nameText.alignment = TextAlignmentOptions.Left;

            // 法术槽位容器
            GameObject slotsPanel = new GameObject("SpellSlotsPanel");
            slotsPanel.transform.SetParent(editorPanel.transform, false);
            RectTransform slotsRect = slotsPanel.AddComponent<RectTransform>();
            slotsRect.anchorMin = new Vector2(0, 0.4f);
            slotsRect.anchorMax = new Vector2(1, 0.85f);
            slotsRect.offsetMin = new Vector2(10, 0);
            slotsRect.offsetMax = new Vector2(-10, 0);

            VerticalLayoutGroup slotsLayout = slotsPanel.AddComponent<VerticalLayoutGroup>();
            slotsLayout.spacing = 10;
            slotsLayout.padding = new RectOffset(10, 10, 10, 10);
            slotsLayout.childForceExpandHeight = false;

            // 法术列表（可拖拽）
            GameObject spellListPanel = new GameObject("SpellListPanel");
            spellListPanel.transform.SetParent(editorPanel.transform, false);
            RectTransform spellRect = spellListPanel.AddComponent<RectTransform>();
            spellRect.anchorMin = new Vector2(0, 0);
            spellRect.anchorMax = new Vector2(1, 0.38f);
            spellRect.offsetMin = new Vector2(10, 10);
            spellRect.offsetMax = new Vector2(-10, 0);

            Image spellImage = spellListPanel.AddComponent<Image>();
            spellImage.color = new Color(0.15f, 0.15f, 0.15f, 1f);

            GameObject spellTitleObj = new GameObject("Title");
            spellTitleObj.transform.SetParent(spellListPanel.transform, false);
            TextMeshProUGUI spellTitle = spellTitleObj.AddComponent<TextMeshProUGUI>();
            spellTitle.text = "可用法术（拖拽到上方槽位）";
            spellTitle.fontSize = 16;
            spellTitle.alignment = TextAlignmentOptions.Center;
            RectTransform spellTitleRect = spellTitleObj.GetComponent<RectTransform>();
            spellTitleRect.anchorMin = new Vector2(0, 0.9f);
            spellTitleRect.anchorMax = new Vector2(1, 1);

            // 法术内容滚动视图
            GameObject spellScroll = new GameObject("ScrollView");
            spellScroll.transform.SetParent(spellListPanel.transform, false);
            RectTransform spellScrollRect = spellScroll.AddComponent<RectTransform>();
            spellScrollRect.anchorMin = new Vector2(0, 0);
            spellScrollRect.anchorMax = new Vector2(1, 0.9f);
            spellScrollRect.offsetMin = new Vector2(5, 5);
            spellScrollRect.offsetMax = new Vector2(-5, 0);

            ScrollRect spellScrollComponent = spellScroll.AddComponent<ScrollRect>();
            spellScroll.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 1f);

            GameObject spellContent = new GameObject("Content");
            spellContent.transform.SetParent(spellScroll.transform, false);
            RectTransform spellContentRect = spellContent.AddComponent<RectTransform>();
            spellContentRect.anchorMin = new Vector2(0, 1);
            spellContentRect.anchorMax = new Vector2(1, 1);
            spellContentRect.pivot = new Vector2(0.5f, 1);
            
            GridLayoutGroup grid = spellContent.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(100, 40);
            grid.spacing = new Vector2(5, 5);
            grid.padding = new RectOffset(5, 5, 5, 5);

            ContentSizeFitter spellFitter = spellContent.AddComponent<ContentSizeFitter>();
            spellFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            spellScrollComponent.content = spellContentRect;
            spellScrollComponent.viewport = spellScrollRect;

            Debug.Log("Card editor panel created with spell list");
        }

        [MenuItem("Tools/Create Card Item Prefab")]
        public static void CreateCardItemPrefab()
        {
            GameObject cardItem = new GameObject("CardItem");
            
            RectTransform rect = cardItem.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 60);

            Image image = cardItem.AddComponent<Image>();
            image.color = new Color(0.3f, 0.3f, 0.4f, 1f);
            
            cardItem.AddComponent<Button>();

            // 名称
            GameObject nameObj = new GameObject("NameText");
            nameObj.transform.SetParent(cardItem.transform, false);
            TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
            nameText.text = "卡牌名称";
            nameText.fontSize = 16;
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0.5f);
            nameRect.anchorMax = new Vector2(0.7f, 1);
            nameRect.offsetMin = new Vector2(10, 0);
            nameRect.offsetMax = new Vector2(0, -5);

            // 费用
            GameObject costObj = new GameObject("CostText");
            costObj.transform.SetParent(cardItem.transform, false);
            TextMeshProUGUI costText = costObj.AddComponent<TextMeshProUGUI>();
            costText.text = "费用: 3";
            costText.fontSize = 14;
            costText.color = Color.cyan;
            RectTransform costRect = costObj.GetComponent<RectTransform>();
            costRect.anchorMin = new Vector2(0, 0);
            costRect.anchorMax = new Vector2(0.7f, 0.5f);
            costRect.offsetMin = new Vector2(10, 5);
            costRect.offsetMax = new Vector2(0, 0);

            // 保存为预制体
            string path = "Assets/Prefabs/UI/CardItem.prefab";
            System.IO.Directory.CreateDirectory("Assets/Prefabs/UI");
            PrefabUtility.SaveAsPrefabAsset(cardItem, path);
            Object.DestroyImmediate(cardItem);

            Debug.Log($"Card item prefab created at {path}");
        }

        [MenuItem("Tools/Create Spell Item Prefab")]
        public static void CreateSpellItemPrefab()
        {
            GameObject spellItem = new GameObject("SpellItem");
            
            RectTransform rect = spellItem.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100, 40);

            Image image = spellItem.AddComponent<Image>();
            image.color = new Color(0.4f, 0.3f, 0.5f, 1f);

            // 名称
            GameObject nameObj = new GameObject("NameText");
            nameObj.transform.SetParent(spellItem.transform, false);
            TextMeshProUGUI nameText = nameObj.AddComponent<TextMeshProUGUI>();
            nameText.text = "法术";
            nameText.fontSize = 12;
            nameText.alignment = TextAlignmentOptions.Center;
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = Vector2.zero;
            nameRect.anchorMax = Vector2.one;
            nameRect.offsetMin = new Vector2(2, 2);
            nameRect.offsetMax = new Vector2(-2, -2);

            // 隐藏的描述文本（用于详细信息）
            GameObject descObj = new GameObject("DescText");
            descObj.transform.SetParent(spellItem.transform, false);
            descObj.SetActive(false);
            descObj.AddComponent<TextMeshProUGUI>();

            // 保存为预制体
            string path = "Assets/Prefabs/UI/SpellItem.prefab";
            System.IO.Directory.CreateDirectory("Assets/Prefabs/UI");
            PrefabUtility.SaveAsPrefabAsset(spellItem, path);
            Object.DestroyImmediate(spellItem);

            Debug.Log($"Spell item prefab created at {path}");
        }
    }
}
