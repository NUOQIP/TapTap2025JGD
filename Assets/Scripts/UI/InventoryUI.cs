using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using CardCore.CardSystem;
using CardCore.BattleSystem;
using CardCore.Input;
using CardSystem;

namespace CardCore.UI
{
    /// <summary>
    /// 背包UI系统 - 展示和编辑卡牌
    /// 显示所有可用卡牌和法术词条，支持拖拽编辑
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        [Header("UI引用")]
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private Transform cardListContainer;
        [SerializeField] private Transform spellListContainer;
        [SerializeField] private GameObject cardItemPrefab;
        [SerializeField] private GameObject spellItemPrefab;
        [SerializeField] private Button closeButton;
        [SerializeField] private TextMeshProUGUI titleText;

        [Header("当前编辑的卡牌")]
        [SerializeField] private Transform cardEditorPanel;
        [SerializeField] private TextMeshProUGUI cardNameText;
        [SerializeField] private TextMeshProUGUI cardDescText;
        [SerializeField] private Transform spellSlotsContainer;
        [SerializeField] private GameObject spellSlotPrefab;

        private bool isOpen = false;
        private Card currentEditingCard;
        private List<GameObject> cardItems = new List<GameObject>();
        private List<GameObject> spellItems = new List<GameObject>();
        private List<Spell> availableSpells = new List<Spell>();

        // 初始化与全局订阅控制
        private bool _initialized;
        private static bool _globalSubscribed;

        private void EnsureInitialized()
        {
            if (_initialized) return;

            if (closeButton != null)
            {
                // 避免重复添加监听
                closeButton.onClick.RemoveListener(CloseInventory);
                closeButton.onClick.AddListener(CloseInventory);
            }

            // 如果未指定面板，默认使用自身
            if (inventoryPanel == null)
            {
                inventoryPanel = this.gameObject;
            }

            _initialized = true;
        }

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnEnable()
        {
            // 使用全局订阅路由，不在实例生命周期里订阅
            TryRegisterGlobalRouter();
        }

        private void OnDisable()
        {
            // 不做退订，交由全局路由统一处理
            Debug.Log("[InventoryUI] OnDisable");
        }

        private void OnDestroy()
        {
            // 无需处理，全局路由为静态订阅，缺失目标时会安全跳过
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoRegisterGlobalRouter()
        {
            // 进入场景后尝试注册一次
            TryRegisterGlobalRouter();
        }

        private static void TryRegisterGlobalRouter()
        {
            if (_globalSubscribed) return;
            InputManager.OnInventoryToggle += StaticToggleHandler;
            _globalSubscribed = true;
            Debug.Log("[InventoryUI] 全局输入路由已注册");
        }

        private static void StaticToggleHandler()
        {
            // 包含未激活对象的查找，确保能找到处于失活状态的 InventoryUI
            var ui = Object.FindObjectOfType<InventoryUI>(true);
            if (ui == null)
            {
                Debug.LogWarning("[InventoryUI] 未找到任何 InventoryUI 实例");
                return;
            }
            ui.HandleGlobalToggle();
        }

        /// <summary>
        /// 切换背包显示/隐藏
        /// </summary>
        public void ToggleInventory()
        {
            Debug.Log("激活判断事件");
            if (isOpen)
            {
                CloseInventory();
            }
            else
            {
                OpenInventory();
            }
        }

        private void HandleGlobalToggle()
        {
            // 确保即使组件起始于失活状态也正确初始化
            EnsureInitialized();

            // 同步当前状态（避免 isOpen 与实际显示不同步）
            SyncOpenState();

            if (isOpen)
            {
                CloseInventory();
            }
            else
            {
                // 若面板当前为失活则先激活
                if (inventoryPanel != null && !inventoryPanel.activeSelf)
                {
                    inventoryPanel.SetActive(true);
                }
                OpenInventory();
            }
        }

        private void SyncOpenState()
        {
            if (inventoryPanel != null)
            {
                isOpen = inventoryPanel.activeSelf;
            }
            else
            {
                isOpen = gameObject.activeSelf;
            }
        }

        /// <summary>
        /// 打开背包
        /// </summary>
        public void OpenInventory()
        {
            Debug.Log("激活打开背包事件");
            EnsureInitialized();
            if (inventoryPanel == null) return;

            isOpen = true;
            inventoryPanel.SetActive(true);
            RefreshCardList();
            RefreshSpellList();
            
            Debug.Log("Inventory opened");
        }

        /// <summary>
        /// 关闭背包
        /// </summary>
        public void CloseInventory()
        {
            if (inventoryPanel == null) return;

            isOpen = false;
            inventoryPanel.SetActive(false);
            
            Debug.Log("Inventory closed");
        }

        /// <summary>
        /// 刷新卡牌列表
        /// </summary>
        public void RefreshCardList()
        {
            // 清除旧的UI
            foreach (var item in cardItems)
            {
                Destroy(item);
            }
            cardItems.Clear();

            // 获取所有可用卡牌
            var cardSystem = GameManager.Instance?.PlayerCardSystem;
            if (cardSystem == null) return;

            // 显示卡组中的卡牌
            var allCards = new List<Card>();
            allCards.AddRange(cardSystem.Deck);
            allCards.AddRange(cardSystem.Hand);
            allCards.AddRange(cardSystem.DiscardPile);

            foreach (var card in allCards)
            {
                CreateCardItem(card);
            }
        }

        /// <summary>
        /// 创建卡牌项UI
        /// </summary>
        private void CreateCardItem(Card card)
        {
            if (cardItemPrefab == null || cardListContainer == null) return;

            GameObject item = Instantiate(cardItemPrefab, cardListContainer);
            cardItems.Add(item);

            // 设置卡牌信息
            var nameText = item.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
            {
                nameText.text = card.CardName;
            }

            var costText = item.transform.Find("CostText")?.GetComponent<TextMeshProUGUI>();
            if (costText != null)
            {
                costText.text = $"价值: {card.CurrentValue}";
            }

            // 添加点击事件 - 编辑卡牌
            var button = item.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => EditCard(card));
            }
        }

        /// <summary>
        /// 刷新法术列表
        /// </summary>
        public void RefreshSpellList()
        {
            // 清除旧的UI
            foreach (var item in spellItems)
            {
                Destroy(item);
            }
            spellItems.Clear();

            // 加载所有可用法术
            LoadAvailableSpells();

            foreach (var spell in availableSpells)
            {
                CreateSpellItem(spell);
            }
        }

        /// <summary>
        /// 加载所有可用法术
        /// </summary>
        private void LoadAvailableSpells()
        {
            availableSpells.Clear();
            
            // 创建一些示例法术
            // 注意：这里使用Spell构造函数创建法术
            // ID -1 表示不从JSON加载，使用默认值
            
            availableSpells.Add(new Spell(-1, "伤害", SpellType.Damage, SpellShape.SmallRect, 10, 0, "造成10点伤害", false));
            availableSpells.Add(new Spell(-1, "护盾", SpellType.Buff, SpellShape.SmallRect, 5, 0, "获得5点护盾", false));
            availableSpells.Add(new Spell(-1, "抽牌", SpellType.Draw, SpellShape.SmallRect, 2, 0, "抽2张牌", false));
            availableSpells.Add(new Spell(-1, "治疗", SpellType.Buff, SpellShape.SmallRect, 8, 0, "恢复8点生命", false));
            availableSpells.Add(new Spell(-1, "弃牌", SpellType.Discard, SpellShape.SmallRect, 1, 0, "弃1张牌", false));
            
            // 如果需要从JSON加载，可以使用Spell的构造函数：
            // new Spell(spellId) - 会自动从Resources/Data/spells.json加载
        }

        /// <summary>
        /// 创建法术项UI
        /// </summary>
        private void CreateSpellItem(Spell spell)
        {
            if (spellItemPrefab == null || spellListContainer == null) return;

            GameObject item = Instantiate(spellItemPrefab, spellListContainer);
            spellItems.Add(item);

            // 设置法术信息
            var nameText = item.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
            {
                nameText.text = spell.Name;
            }

            var descText = item.transform.Find("DescText")?.GetComponent<TextMeshProUGUI>();
            if (descText != null)
            {
                descText.text = spell.Description;
            }

            // 添加拖拽组件
            var draggable = item.AddComponent<SpellDraggable>();
            draggable.Initialize(spell, this);
        }

        /// <summary>
        /// 编辑卡牌
        /// </summary>
        public void EditCard(Card card)
        {
            currentEditingCard = card;
            
            if (cardEditorPanel != null)
            {
                cardEditorPanel.gameObject.SetActive(true);
            }

            if (cardNameText != null)
            {
                cardNameText.text = card.CardName;
            }

            if (cardDescText != null)
            {
                cardDescText.text = $"价值: {card.CurrentValue}";
            }

            // 显示当前卡牌的法术词条
            RefreshSpellSlots();
        }

        /// <summary>
        /// 刷新法术槽位
        /// </summary>
        private void RefreshSpellSlots()
        {
            if (spellSlotsContainer == null || currentEditingCard == null) return;

            // 清除旧槽位
            foreach (Transform child in spellSlotsContainer)
            {
                Destroy(child.gameObject);
            }

            // 获取卡牌的执行法术列表
            var spells = currentEditingCard.GetExecSpellList();
            for (int i = 0; i < spells.Count; i++)
            {
                CreateSpellSlot(i, spells[i]);
            }

            // 添加空槽位（用于添加新法术）
            CreateEmptySpellSlot(spells.Count);
        }

        /// <summary>
        /// 创建法术槽位
        /// </summary>
        private void CreateSpellSlot(int index, Spell spell)
        {
            if (spellSlotPrefab == null) return;

            GameObject slot = Instantiate(spellSlotPrefab, spellSlotsContainer);
            
            var nameText = slot.transform.Find("SpellName")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
            {
                nameText.text = $"{index + 1}. {spell.Name}";
            }

            // 添加删除按钮
            var removeButton = slot.transform.Find("RemoveButton")?.GetComponent<Button>();
            if (removeButton != null)
            {
                removeButton.onClick.AddListener(() => RemoveSpell(index));
            }

            // 添加拖放区域
            var dropZone = slot.AddComponent<SpellDropZone>();
            dropZone.Initialize(index, this);
        }

        /// <summary>
        /// 创建空法术槽位
        /// </summary>
        private void CreateEmptySpellSlot(int index)
        {
            if (spellSlotPrefab == null) return;

            GameObject slot = Instantiate(spellSlotPrefab, spellSlotsContainer);
            
            var nameText = slot.transform.Find("SpellName")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
            {
                nameText.text = $"{index + 1}. [空槽位]";
            }

            // 添加拖放区域
            var dropZone = slot.AddComponent<SpellDropZone>();
            dropZone.Initialize(index, this);
        }

        /// <summary>
        /// 添加法术到当前卡牌
        /// 尝试在所有可能的位置和旋转角度放置法术
        /// </summary>
        public void AddSpellToCard(int slotIndex, Spell spell)
        {
            if (currentEditingCard == null) return;

            // 尝试所有可能的旋转角度
            int[] rotations = { 0, 90, 180, 270 };
            
            // 遍历5x5背包的所有位置
            for (int rotation = 0; rotation < rotations.Length; rotation++)
            {
                for (int x = 0; x < 5; x++)
                {
                    for (int y = 0; y < 5; y++)
                    {
                        Vector2Int location = new Vector2Int(x, y);
                        bool success = currentEditingCard.AppendSpellLocation(spell, location, rotations[rotation]);
                        
                        if (success)
                        {
                            RefreshSpellSlots();
                            Debug.Log($"Added {spell.Name} to {currentEditingCard.CardName} at ({x}, {y}) rotation {rotations[rotation]}°");
                            return;
                        }
                    }
                }
            }
            
            // 如果所有位置都失败
            Debug.LogWarning($"Failed to add {spell.Name} - no space available in backpack");
        }

        /// <summary>
        /// 从卡牌移除法术
        /// </summary>
        private void RemoveSpell(int index)
        {
            if (currentEditingCard == null) return;

            // 获取执行路径上的法术
            var spells = currentEditingCard.GetExecSpellList();
            if (index >= 0 && index < spells.Count)
            {
                // 获取法术在背包中的位置
                // 遍历BackpackExec找到对应的位置
                var execPath = currentEditingCard.BackpackExec;
                if (index < execPath.Count)
                {
                    Vector2Int location = execPath[index];
                    bool success = currentEditingCard.RemoveSpellLocation(location);
                    
                    if (success)
                    {
                        RefreshSpellSlots();
                        Debug.Log($"Removed spell at location ({location.x}, {location.y})");
                    }
                    else
                    {
                        Debug.LogWarning($"Failed to remove spell at location ({location.x}, {location.y})");
                    }
                }
            }
        }

        /// <summary>
        /// 预览执行路径
        /// </summary>
        public void PreviewExecutionPath()
        {
            if (currentEditingCard == null) return;

            Debug.Log($"=== Execution Path for {currentEditingCard.CardName} ===");
            var spells = currentEditingCard.GetExecSpellList();
            for (int i = 0; i < spells.Count; i++)
            {
                Debug.Log($"{i + 1}. {spells[i].Name}: {spells[i].Description}");
            }
        }
    }

    /// <summary>
    /// 法术拖拽组件
    /// </summary>
    public class SpellDraggable : MonoBehaviour, UnityEngine.EventSystems.IBeginDragHandler, 
        UnityEngine.EventSystems.IDragHandler, UnityEngine.EventSystems.IEndDragHandler
    {
        private Spell spell;
        private InventoryUI inventoryUI;
        private Canvas canvas;
        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Vector3 originalPosition;

        public void Initialize(Spell spell, InventoryUI inventoryUI)
        {
            this.spell = spell;
            this.inventoryUI = inventoryUI;
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvas = GetComponentInParent<Canvas>();
            canvasGroup = GetComponent<CanvasGroup>();
            
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        public void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            originalPosition = rectTransform.position;
            canvasGroup.alpha = 0.6f;
            canvasGroup.blocksRaycasts = false;
        }

        public void OnDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }

        public void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            rectTransform.position = originalPosition;
        }
    }

    /// <summary>
    /// 法术拖放区域组件
    /// </summary>
    public class SpellDropZone : MonoBehaviour, UnityEngine.EventSystems.IDropHandler
    {
        private int slotIndex;
        private InventoryUI inventoryUI;

        public void Initialize(int index, InventoryUI ui)
        {
            slotIndex = index;
            inventoryUI = ui;
        }

        public void OnDrop(UnityEngine.EventSystems.PointerEventData eventData)
        {
            var draggable = eventData.pointerDrag?.GetComponent<SpellDraggable>();
            if (draggable != null)
            {
                // 通过反射获取spell字段
                var spellField = typeof(SpellDraggable).GetField("spell", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    
                if (spellField != null)
                {
                    var spell = spellField.GetValue(draggable) as Spell;
                    if (spell != null && inventoryUI != null)
                    {
                        inventoryUI.AddSpellToCard(slotIndex, spell);
                    }
                }
            }
        }
    }
}
