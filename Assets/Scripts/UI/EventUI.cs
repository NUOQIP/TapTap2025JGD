using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CardCore.UI
{
    /// <summary>
    /// 简易事件UI：显示标题、描述与三个选项。
    /// 每个选项可对玩家基础属性产生影响（例如 HP / MaxHP）。
    /// </summary>
    public class EventUI : MonoBehaviour
    {
        [Header("UI Root")]
        [SerializeField] private GameObject panelRoot;

        [Header("Texts")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI descText;

        [Header("Choices")]
        [SerializeField] private Button choiceButton1;
        [SerializeField] private Button choiceButton2;
        [SerializeField] private Button choiceButton3;
        [SerializeField] private TextMeshProUGUI choiceLabel1;
        [SerializeField] private TextMeshProUGUI choiceLabel2;
        [SerializeField] private TextMeshProUGUI choiceLabel3;

        private Action _onCompleted;
        private EventChoice _c1, _c2, _c3;

        private static EventUI _instance;
        public static EventUI Instance => _instance;

        private void Awake()
        {
            _instance = this;
            if (panelRoot == null) panelRoot = gameObject;
            Hide();
        }

        public static void ShowSimple(string title, string desc, EventChoice c1, EventChoice c2, EventChoice c3, Action onCompleted = null)
        {
            var ui = FindObjectOfType<EventUI>(true);
            if (ui == null)
            {
                Debug.LogWarning("[EventUI] 未在场景中找到 EventUI 预制体/对象");
                return;
            }
            ui.Show(title, desc, c1, c2, c3, onCompleted);
        }

        public void Show(string title, string desc, EventChoice c1, EventChoice c2, EventChoice c3, Action onCompleted = null)
        {
            _onCompleted = onCompleted;
            _c1 = c1; _c2 = c2; _c3 = c3;

            if (titleText) titleText.text = title;
            if (descText) descText.text = desc;
            if (choiceLabel1) choiceLabel1.text = c1.GetLabel();
            if (choiceLabel2) choiceLabel2.text = c2.GetLabel();
            if (choiceLabel3) choiceLabel3.text = c3.GetLabel();

            WireButtons();
            ShowPanel();
        }

        private void WireButtons()
        {
            if (choiceButton1)
            {
                choiceButton1.onClick.RemoveAllListeners();
                choiceButton1.onClick.AddListener(() => OnChoose(_c1));
            }
            if (choiceButton2)
            {
                choiceButton2.onClick.RemoveAllListeners();
                choiceButton2.onClick.AddListener(() => OnChoose(_c2));
            }
            if (choiceButton3)
            {
                choiceButton3.onClick.RemoveAllListeners();
                choiceButton3.onClick.AddListener(() => OnChoose(_c3));
            }
        }

        private void OnChoose(EventChoice c)
        {
            ApplyChoice(c);
            Hide();
            _onCompleted?.Invoke();
        }

        private void ApplyChoice(EventChoice c)
        {
            var gm = CardCore.GameManager.Instance;
            if (gm == null)
            {
                Debug.LogWarning("[EventUI] GameManager 未找到，无法应用事件选项");
                return;
            }

            if (c.maxHpDelta != 0)
            {
                gm.ModifyPlayerMaxHp(c.maxHpDelta);
            }
            if (c.hpDelta != 0)
            {
                gm.ModifyPlayerHp(c.hpDelta);
            }
        }

        private void ShowPanel()
        {
            if (panelRoot) panelRoot.SetActive(true);
        }

        public void Hide()
        {
            if (panelRoot) panelRoot.SetActive(false);
        }
    }

    [Serializable]
    public struct EventChoice
    {
        public string label;
        public int hpDelta;     // 正为治疗，负为伤害；非战斗时尝试忽略
        public int maxHpDelta;  // 修改玩家MaxHP，下一次战斗生效（若在战斗中，则仅记录Log）

        public string GetLabel()
        {
            if (!string.IsNullOrEmpty(label)) return label;
            string hpStr = hpDelta == 0 ? "" : (hpDelta > 0 ? $"HP +{hpDelta}" : $"HP {hpDelta}");
            string maxStr = maxHpDelta == 0 ? "" : (maxHpDelta > 0 ? $"MaxHP +{maxHpDelta}" : $"MaxHP {maxHpDelta}");
            if (!string.IsNullOrEmpty(hpStr) && !string.IsNullOrEmpty(maxStr)) return hpStr + "，" + maxStr;
            return string.IsNullOrEmpty(hpStr) ? (string.IsNullOrEmpty(maxStr) ? "选项" : maxStr) : hpStr;
        }
    }
}
