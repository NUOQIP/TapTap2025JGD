using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CardCore.UI
{
    /// <summary>
    /// 快速场景设置工具 - 在编辑器中一键创建所有必需的UI元素
    /// </summary>
    public class QuickSceneSetup : MonoBehaviour
    {
        [ContextMenu("Create Battle UI")]
        public void CreateBattleUI()
        {
            // 创建Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // 创建EventSystem
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            // 创建主面板
            GameObject mainPanel = CreatePanel(canvasObj.transform, "MainPanel");
            
            // 创建上部UI区域 (单位状态)
            GameObject topPanel = CreatePanel(mainPanel.transform, "TopPanel");
            SetRectTransform(topPanel.GetComponent<RectTransform>(), 
                new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -200), new Vector2(0, 0));
            
            // 玩家状态
            GameObject playerPanel = CreateUnitPanel(topPanel.transform, "PlayerPanel", true);
            SetRectTransform(playerPanel.GetComponent<RectTransform>(),
                new Vector2(0, 0), new Vector2(0.3f, 1), new Vector2(10, 0), new Vector2(-10, 0));
            
            // 敌人状态
            GameObject enemyPanel = CreateUnitPanel(topPanel.transform, "EnemyPanel", false);
            SetRectTransform(enemyPanel.GetComponent<RectTransform>(),
                new Vector2(0.7f, 0), new Vector2(1, 1), new Vector2(10, 0), new Vector2(-10, 0));
            
            // 回合信息
            GameObject turnPanel = CreatePanel(topPanel.transform, "TurnPanel");
            SetRectTransform(turnPanel.GetComponent<RectTransform>(),
                new Vector2(0.3f, 0), new Vector2(0.7f, 1), new Vector2(10, 0), new Vector2(-10, 0));
            CreateText(turnPanel.transform, "TurnText", "回合: 1", 24);
            CreateText(turnPanel.transform, "RoundText", "轮次: 1", 20).transform.localPosition = new Vector3(0, -40, 0);
            
            // 创建中部区域 (时间轴)
            GameObject timelinePanel = CreatePanel(mainPanel.transform, "TimelinePanel");
            SetRectTransform(timelinePanel.GetComponent<RectTransform>(),
                new Vector2(0, 0.4f), new Vector2(1, 0.6f), new Vector2(10, 0), new Vector2(-10, 0));
            CreateTimelineSlots(timelinePanel.transform);
            
            // 创建下部区域 (手牌)
            GameObject handPanel = CreatePanel(mainPanel.transform, "HandPanel");
            SetRectTransform(handPanel.GetComponent<RectTransform>(),
                new Vector2(0, 0), new Vector2(1, 0.4f), new Vector2(10, 0), new Vector2(-10, 0));
            
            GameObject handContainer = new GameObject("HandCardContainer");
            handContainer.transform.SetParent(handPanel.transform, false);
            var handLayout = handContainer.AddComponent<HorizontalLayoutGroup>();
            handLayout.spacing = 10;
            handLayout.childAlignment = TextAnchor.MiddleCenter;
            handLayout.childForceExpandWidth = false;
            handLayout.childControlWidth = false;
            SetRectTransform(handContainer.GetComponent<RectTransform>(),
                new Vector2(0, 0.3f), new Vector2(1, 1), new Vector2(10, 0), new Vector2(-10, 0));
            
            // 结束回合按钮
            GameObject endTurnButton = CreateButton(handPanel.transform, "EndTurnButton", "结束回合");
            SetRectTransform(endTurnButton.GetComponent<RectTransform>(),
                new Vector2(0.8f, 0), new Vector2(0.95f, 0.25f), new Vector2(0, 10), new Vector2(0, -10));
            
            // 创建侧边日志面板
            GameObject logPanel = CreatePanel(mainPanel.transform, "LogPanel");
            SetRectTransform(logPanel.GetComponent<RectTransform>(),
                new Vector2(0, 0), new Vector2(0.25f, 1), new Vector2(10, 10), new Vector2(-10, -10));
            
            GameObject scrollView = CreateScrollView(logPanel.transform, "LogScrollView");
            
            Debug.Log("[QuickSetup] 战斗UI创建完成！");
        }

        private GameObject CreatePanel(Transform parent, string name)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            panel.AddComponent<RectTransform>();
            var image = panel.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            return panel;
        }

        private GameObject CreateUnitPanel(Transform parent, string name, bool isPlayer)
        {
            GameObject panel = CreatePanel(parent, name);
            panel.AddComponent<UnitView>();
            
            // 名称
            CreateText(panel.transform, "NameText", isPlayer ? "玩家" : "敌人", 18);
            
            // HP条
            GameObject hpSliderObj = new GameObject("HPSlider");
            hpSliderObj.transform.SetParent(panel.transform, false);
            var slider = hpSliderObj.AddComponent<Slider>();
            slider.maxValue = 100;
            slider.value = 100;
            SetRectTransform(hpSliderObj.GetComponent<RectTransform>(),
                new Vector2(0.1f, 0.4f), new Vector2(0.9f, 0.5f), Vector2.zero, Vector2.zero);
            
            // HP文字
            GameObject hpText = CreateText(panel.transform, "HPText", "100/100", 14);
            hpText.transform.localPosition = new Vector3(0, -60, 0);
            
            // 护盾文字
            GameObject shieldText = CreateText(panel.transform, "ShieldText", "护盾: 0", 14);
            shieldText.transform.localPosition = new Vector3(0, -85, 0);
            
            // Buff容器
            GameObject buffContainer = new GameObject("BuffContainer");
            buffContainer.transform.SetParent(panel.transform, false);
            var layout = buffContainer.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 5;
            SetRectTransform(buffContainer.GetComponent<RectTransform>(),
                new Vector2(0.1f, 0.1f), new Vector2(0.9f, 0.3f), Vector2.zero, Vector2.zero);
            
            return panel;
        }

        private GameObject CreateText(Transform parent, string name, string text, int fontSize)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            var tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            return textObj;
        }

        private GameObject CreateButton(Transform parent, string name, string text)
        {
            GameObject buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent, false);
            var image = buttonObj.AddComponent<Image>();
            image.color = Color.green;
            buttonObj.AddComponent<Button>();
            
            GameObject textObj = CreateText(buttonObj.transform, "Text", text, 16);
            SetRectTransform(textObj.GetComponent<RectTransform>(),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            
            return buttonObj;
        }

        private GameObject CreateScrollView(Transform parent, string name)
        {
            GameObject scrollView = new GameObject(name);
            scrollView.transform.SetParent(parent, false);
            SetRectTransform(scrollView.GetComponent<RectTransform>(),
                Vector2.zero, Vector2.one, new Vector2(5, 5), new Vector2(-5, -5));
            
            scrollView.AddComponent<Image>();
            var scroll = scrollView.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            
            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollView.transform, false);
            viewport.AddComponent<RectTransform>();
            viewport.AddComponent<Image>();
            viewport.AddComponent<Mask>();
            SetRectTransform(viewport.GetComponent<RectTransform>(),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            
            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            var contentRT = content.AddComponent<RectTransform>();
            SetRectTransform(contentRT, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            contentRT.sizeDelta = new Vector2(0, 1000);
            
            GameObject logText = CreateText(content.transform, "LogText", "", 12);
            logText.GetComponent<TextMeshProUGUI>().alignment = TextAlignmentOptions.TopLeft;
            SetRectTransform(logText.GetComponent<RectTransform>(),
                Vector2.zero, Vector2.one, new Vector2(5, 5), new Vector2(-5, -5));
            
            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.content = contentRT;
            
            return scrollView;
        }

        private void CreateTimelineSlots(Transform parent)
        {
            GameObject container = new GameObject("TimelineContainer");
            container.transform.SetParent(parent, false);
            var layout = container.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;
            SetRectTransform(container.GetComponent<RectTransform>(),
                new Vector2(0.1f, 0.2f), new Vector2(0.9f, 0.8f), Vector2.zero, Vector2.zero);
            
            for (int i = 0; i < 10; i++)
            {
                GameObject slot = new GameObject($"TimeSlot_{i}");
                slot.transform.SetParent(container.transform, false);
                var image = slot.AddComponent<Image>();
                image.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
                
                CreateText(slot.transform, "TimeText", i.ToString(), 20);
            }
        }

        private void SetRectTransform(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }
    }
}
