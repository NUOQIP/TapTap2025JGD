using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CardCore.UI;

namespace CardCore.EditorTools
{
    /// <summary>
    /// 一键生成所需UI预制体：MapUI、节点按钮、连线、EventUI。
    /// 菜单：Tools/Card/Create UI Prefabs
    /// </summary>
    public class CreateUIPrefabsWindow : EditorWindow
    {
        private const string PrefabsFolder = "Assets/Prefabs";
        private const string NodeButtonPath = PrefabsFolder + "/MapNodeButton.prefab";
        private const string ConnectionPath = PrefabsFolder + "/ConnectionLine.prefab";
        private const string MapUIPath = PrefabsFolder + "/MapUI.prefab";
        private const string EventUIPath = PrefabsFolder + "/EventUI.prefab";

        [MenuItem("Tools/Card/Create UI Prefabs")] 
        public static void Open()
        {
            GetWindow<CreateUIPrefabsWindow>(true, "Create UI Prefabs");
        }

        private void OnGUI()
        {
            GUILayout.Label("生成UI预制体到 Assets/Prefabs", EditorStyles.boldLabel);

            if (GUILayout.Button("Create All"))
            {
                CreateAll();
            }
            GUILayout.Space(8);
            if (GUILayout.Button("Create Node Button")) CreateNodeButtonPrefab();
            if (GUILayout.Button("Create Connection Line")) CreateConnectionPrefab();
            if (GUILayout.Button("Create MapUI Prefab")) CreateMapUIPrefab();
            if (GUILayout.Button("Create EventUI Prefab")) CreateEventUIPrefab();
        }

        private static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder(PrefabsFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }
        }

        private static void CreateAll()
        {
            EnsureFolder();
            CreateNodeButtonPrefab();
            CreateConnectionPrefab();
            CreateMapUIPrefab();
            CreateEventUIPrefab();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateNodeButtonPrefab()
        {
            EnsureFolder();

            var go = new GameObject("MapNodeButton", typeof(RectTransform), typeof(Image), typeof(Button));
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(80, 80);

            // Label
            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(go.transform, false);
            var lrt = labelGo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
            var tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = "?";
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 28;

            PrefabUtility.SaveAsPrefabAsset(go, NodeButtonPath);
            Object.DestroyImmediate(go);
            Debug.Log($"[CreateUIPrefabs] NodeButton -> {NodeButtonPath}");
        }

        private static void CreateConnectionPrefab()
        {
            EnsureFolder();

            var go = new GameObject("ConnectionLine", typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100, 4);
            var img = go.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.7f);

            PrefabUtility.SaveAsPrefabAsset(go, ConnectionPath);
            Object.DestroyImmediate(go);
            Debug.Log($"[CreateUIPrefabs] Connection -> {ConnectionPath}");
        }

        private static void CreateMapUIPrefab()
        {
            EnsureFolder();

            // Canvas
            var canvasGo = new GameObject("MapUI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Panel root
            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(MapUI));
            panel.transform.SetParent(canvasGo.transform, false);
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.offsetMin = Vector2.zero; prt.offsetMax = Vector2.zero;
            var bg = panel.GetComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.4f);

            // Nodes container
            var container = new GameObject("Nodes", typeof(RectTransform));
            container.transform.SetParent(panel.transform, false);
            var crt = container.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.05f, 0.05f);
            crt.anchorMax = new Vector2(0.95f, 0.95f);
            crt.offsetMin = Vector2.zero; crt.offsetMax = Vector2.zero;

            // Assign component refs
            var mapUI = panel.GetComponent<MapUI>();
            mapUI.GetType().GetField("mapPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(mapUI, panel);
            mapUI.GetType().GetField("nodesContainer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(mapUI, crt);

            // Wire prefabs if exist
            var nodeBtn = AssetDatabase.LoadAssetAtPath<GameObject>(NodeButtonPath);
            var conn = AssetDatabase.LoadAssetAtPath<Image>(ConnectionPath);
            if (nodeBtn != null)
            {
                mapUI.GetType().GetField("nodeButtonPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(mapUI, nodeBtn);
            }
            if (conn != null)
            {
                mapUI.GetType().GetField("connectionPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(mapUI, conn);
            }

            PrefabUtility.SaveAsPrefabAsset(canvasGo, MapUIPath);
            Object.DestroyImmediate(canvasGo);
            Debug.Log($"[CreateUIPrefabs] MapUI -> {MapUIPath}");
        }

        private static void CreateEventUIPrefab()
        {
            EnsureFolder();

            var canvasGo = new GameObject("EventUI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Panel
            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(EventUI));
            panel.transform.SetParent(canvasGo.transform, false);
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.offsetMin = Vector2.zero; prt.offsetMax = Vector2.zero;
            var bg = panel.GetComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.6f);

            // Card
            var card = new GameObject("Card", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(panel.transform, false);
            var crt = card.GetComponent<RectTransform>();
            crt.sizeDelta = new Vector2(700, 500);
            crt.anchorMin = new Vector2(0.5f, 0.5f); crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.anchoredPosition = Vector2.zero;
            var cardBg = card.GetComponent<Image>();
            cardBg.color = new Color(0.12f, 0.12f, 0.12f, 0.95f);

            // Title
            var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            titleGo.transform.SetParent(card.transform, false);
            var trt = titleGo.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.05f, 0.8f); trt.anchorMax = new Vector2(0.95f, 0.95f);
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            var ttmp = titleGo.GetComponent<TextMeshProUGUI>();
            ttmp.text = "事件";
            ttmp.alignment = TextAlignmentOptions.Center;
            ttmp.fontSize = 36;

            // Desc
            var descGo = new GameObject("Desc", typeof(RectTransform), typeof(TextMeshProUGUI));
            descGo.transform.SetParent(card.transform, false);
            var drt = descGo.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0.06f, 0.52f); drt.anchorMax = new Vector2(0.94f, 0.78f);
            drt.offsetMin = Vector2.zero; drt.offsetMax = Vector2.zero;
            var dtmp = descGo.GetComponent<TextMeshProUGUI>();
            dtmp.text = "事件描述...";
            dtmp.alignment = TextAlignmentOptions.TopLeft;
            dtmp.fontSize = 24;
            dtmp.enableWordWrapping = true;

            // Buttons container
            var btns = new GameObject("Choices", typeof(RectTransform));
            btns.transform.SetParent(card.transform, false);
            var brt = btns.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.08f, 0.08f); brt.anchorMax = new Vector2(0.92f, 0.48f);
            brt.offsetMin = Vector2.zero; brt.offsetMax = Vector2.zero;

            Button MakeButton(string name)
            {
                var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
                go.transform.SetParent(btns.transform, false);
                var rt = go.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(0, 80);
                rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(1, 0);
                var img = go.GetComponent<Image>();
                img.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);
                var txtGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
                txtGo.transform.SetParent(go.transform, false);
                var lrt = txtGo.GetComponent<RectTransform>();
                lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one; lrt.offsetMin = new Vector2(16, 10); lrt.offsetMax = new Vector2(-16, -10);
                var tmp = txtGo.GetComponent<TextMeshProUGUI>();
                tmp.text = "选项";
                tmp.alignment = TextAlignmentOptions.MidlineLeft;
                tmp.fontSize = 24;
                return go.GetComponent<Button>();
            }

            var b1 = MakeButton("Choice1");
            var b2 = MakeButton("Choice2");
            var b3 = MakeButton("Choice3");
            // Stack vertically with spacing
            b1.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 160);
            b2.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 70);
            b3.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -20);

            // Bind EventUI component
            var comp = panel.GetComponent<EventUI>();
            comp.GetType().GetField("panelRoot", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, panel);
            comp.GetType().GetField("titleText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, ttmp);
            comp.GetType().GetField("descText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, dtmp);
            // find labels
            var l1 = b1.GetComponentInChildren<TextMeshProUGUI>();
            var l2 = b2.GetComponentInChildren<TextMeshProUGUI>();
            var l3 = b3.GetComponentInChildren<TextMeshProUGUI>();
            comp.GetType().GetField("choiceButton1", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, b1);
            comp.GetType().GetField("choiceButton2", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, b2);
            comp.GetType().GetField("choiceButton3", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, b3);
            comp.GetType().GetField("choiceLabel1", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, l1);
            comp.GetType().GetField("choiceLabel2", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, l2);
            comp.GetType().GetField("choiceLabel3", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.SetValue(comp, l3);

            // Default hidden
            panel.SetActive(false);

            PrefabUtility.SaveAsPrefabAsset(canvasGo, EventUIPath);
            Object.DestroyImmediate(canvasGo);
            Debug.Log($"[CreateUIPrefabs] EventUI -> {EventUIPath}");
        }
    }
}
