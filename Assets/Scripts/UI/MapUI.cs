using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CardCore.Input;
using CardCore.MapSystem;

namespace CardCore.UI
{
    public class MapUI : MonoBehaviour
    {
        [Header("UI Root")]
        [SerializeField] private GameObject mapPanel; // 可失活
        [SerializeField] private RectTransform nodesContainer; // 节点容器
        [SerializeField] private GameObject nodeButtonPrefab; // 一个Button，内部有Text
        [SerializeField] private Image connectionPrefab; // 用于画连线的细长Image

        [Header("Layout")] 
        [SerializeField] private Vector2 padding = new Vector2(100, 100);

        private MapGraph graph;
        private Dictionary<int, Button> nodeButtons = new();

        private static bool globalSubscribed;

        private void Awake()
        {
            if (mapPanel == null) mapPanel = this.gameObject;
            EnsureHidden();
        }

        private void OnEnable()
        {
            TryRegisterGlobalRouter();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoReg()
        {
            TryRegisterGlobalRouter();
        }

        private static void TryRegisterGlobalRouter()
        {
            if (globalSubscribed) return;
            InputManager.OnMapToggle += StaticToggle;
            globalSubscribed = true;
            Debug.Log("[MapUI] 全局输入路由已注册");
        }

        private static void StaticToggle()
        {
            var ui = Object.FindObjectOfType<MapUI>(true);
            if (ui == null)
            {
                Debug.LogWarning("[MapUI] 未找到 MapUI 实例");
                return;
            }
            ui.ToggleMap();
        }

        public void ToggleMap()
        {
            if (mapPanel == null) return;
            if (mapPanel.activeSelf) Close(); else Open();
        }

        public void Open()
        {
            if (mapPanel == null) return;
            mapPanel.SetActive(true);
            if (graph == null)
            {
                graph = MapGenerator.Generate(8, 3, 5);
            }
            RenderGraph();
            Debug.Log("[MapUI] Map opened");
        }

        public void Close()
        {
            if (mapPanel == null) return;
            mapPanel.SetActive(false);
            ClearGraphUI();
            Debug.Log("[MapUI] Map closed");
        }

        private void EnsureHidden()
        {
            if (mapPanel != null) mapPanel.SetActive(false);
        }

        private void ClearGraphUI()
        {
            nodeButtons.Clear();
            if (nodesContainer == null) return;
            for (int i = nodesContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(nodesContainer.GetChild(i).gameObject);
            }
        }

        private void RenderGraph()
        {
            if (nodesContainer == null || nodeButtonPrefab == null) return;
            ClearGraphUI();

            var size = nodesContainer.rect.size;
            foreach (var row in graph.Rows)
            {
                foreach (var node in row)
                {
                    var go = Instantiate(nodeButtonPrefab, nodesContainer);
                    var btn = go.GetComponent<Button>();
                    nodeButtons[node.Id] = btn;

                    var rt = go.GetComponent<RectTransform>();
                    Vector2 anchored = new Vector2(node.UIPos.x * (size.x - padding.x) + padding.x * 0.5f,
                                                   node.UIPos.y * (size.y - padding.y) + padding.y * 0.5f);
                    rt.anchoredPosition = anchored;

                    var label = go.GetComponentInChildren<TextMeshProUGUI>();
                    if (label != null) label.text = NodeLabel(node.Type);

                    btn.onClick.AddListener(() => OnNodeClicked(node));
                }
            }

            // connections
            if (connectionPrefab != null)
            {
                foreach (var row in graph.Rows)
                {
                    foreach (var node in row)
                    {
                        foreach (var next in node.Next)
                        {
                            DrawConnection(node, next);
                        }
                    }
                }
            }
        }

        private string NodeLabel(MapNodeType t)
        {
            return t switch
            {
                MapNodeType.Enemy => "敌",
                MapNodeType.Elite => "精",
                MapNodeType.Rest => "休",
                MapNodeType.Shop => "店",
                MapNodeType.Event => "？",
                MapNodeType.Boss => "王",
                _ => "?"
            };
        }

        private void DrawConnection(MapNode a, MapNode b)
        {
            if (nodesContainer == null || connectionPrefab == null) return;
            var img = Instantiate(connectionPrefab, nodesContainer);
            var rt = img.rectTransform;

            Vector2 p1 = NodeUIPos(a);
            Vector2 p2 = NodeUIPos(b);
            Vector2 dir = p2 - p1;
            float len = dir.magnitude;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            rt.sizeDelta = new Vector2(len, 4f);
            rt.anchoredPosition = p1 + dir * 0.5f;
            rt.localRotation = Quaternion.Euler(0, 0, angle);
        }

        private Vector2 NodeUIPos(MapNode n)
        {
            var size = nodesContainer.rect.size;
            return new Vector2(n.UIPos.x * (size.x - padding.x) + padding.x * 0.5f,
                               n.UIPos.y * (size.y - padding.y) + padding.y * 0.5f);
        }

        private void OnNodeClicked(MapNode node)
        {
            Debug.Log($"[MapUI] Clicked node {node.Id} ({node.Type})");
            switch (node.Type)
            {
                case MapNodeType.Enemy:
                case MapNodeType.Elite:
                case MapNodeType.Boss:
                    var gm = GameManager.Instance;
                    if (gm != null)
                    {
                        // 关闭地图并停止交互，然后进入战斗
                        Close();
                        gm.StartNewBattle();
                    }
                    else
                    {
                        Debug.LogWarning("[MapUI] GameManager not found; cannot start battle.");
                    }
                    return;
                case MapNodeType.Rest:
                    Debug.Log("[MapUI] Rest: Heal or upgrade (placeholder)");
                    break;
                case MapNodeType.Shop:
                    Debug.Log("[MapUI] Shop: Open shop UI (placeholder)");
                    break;
                case MapNodeType.Event:
                    Debug.Log("[MapUI] Event: Open 3-choice event");
                    // 先关闭地图（阻止交互），然后弹出事件
                    Close();
                    OpenSimpleEvent();
                    return;
            }
            // 其他类型默认关闭地图
            Close();
        }

        private void OpenSimpleEvent()
        {
            // 构造一个简单的“三选一”事件
            var title = "神秘事件";
            var desc = "你遇到了一位神秘旅者，他提出了几种奇怪的交易...";
            var c1 = new EventChoice { label = "提升体质：最大生命 +10", hpDelta = 0, maxHpDelta = 10 };
            var c2 = new EventChoice { label = "强行训练：受到 5 点伤害", hpDelta = -5, maxHpDelta = 0 };
            var c3 = new EventChoice { label = "疗愈之水：恢复 5 点生命（若在战斗中）", hpDelta = 5, maxHpDelta = 0 };

            EventUI.ShowSimple(title, desc, c1, c2, c3, onCompleted: null);
        }
    }
}
