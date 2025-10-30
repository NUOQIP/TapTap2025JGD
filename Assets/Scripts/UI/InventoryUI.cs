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
        [Header("UI引用")] [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private Transform cardListContainer;
        [SerializeField] private Transform spellListContainer;
        [SerializeField] private GameObject cardItemPrefab;
        [SerializeField] private GameObject spellItemPrefab_SmallRect;
        [SerializeField] private GameObject spellItemPrefab_Line2;
        [SerializeField] private GameObject spellItemPrefab_Line3;
        [SerializeField] private GameObject spellItemPrefab_Corner3;
        [SerializeField] private Button closeButton;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private RectTransform execLineLayer;
        [SerializeField]private Color PREVIEW_GREEN = new Color(0f, 1f, 0f, 0.35f);
        [SerializeField]private Color PREVIEW_RED   = new Color(1f, 0f, 0f, 0.35f);

        [Header("当前编辑的卡牌")] [SerializeField] private Transform cardEditorPanel;
        [SerializeField] private TextMeshProUGUI cardNameText;
        [SerializeField] private TextMeshProUGUI cardDescText;
        [SerializeField] private Transform spellSlotsContainer;
        [SerializeField] private GameObject spellSlotPrefab;

        private bool isOpen = false;
        private Card currentEditingCard;
        private List<GameObject> cardItems = new List<GameObject>();
        private List<GameObject> spellItems = new List<GameObject>();
        private List<Spell> availableSpells = new List<Spell>();

        private readonly Dictionary<int, Color> _sidColorMap = new Dictionary<int, Color>();
        private readonly Dictionary<Card, TextMeshProUGUI> _cardValueLabelByCard = new();
        private Sprite _defaultSprite;

        // 初始化与全局订阅控制
        private bool _initialized;
        private static bool _globalSubscribed;

        private Coroutine _execRedrawCo;

        private readonly Dictionary<Vector2Int, RectTransform> _cellToSlotRT =
            new Dictionary<Vector2Int, RectTransform>();
        private readonly Dictionary<Vector2Int, GameObject> _previewOverlays = new();

        private Spell _previewSpell;
        private Vector2Int _previewHoverCell;
        private int _previewRotation;
        private Vector2Int _previewLocation;
        private List<Vector2Int> _previewWorldCells;
        
        private Canvas _editorCanvas;
        [SerializeField] private Sprite _dotSprite;
        [SerializeField] private Sprite _lineSprite;

        private readonly Dictionary<Spell, GameObject> spellItemMap = new Dictionary<Spell, GameObject>();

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

            if (_editorCanvas == null)
            {
                _editorCanvas = cardEditorPanel
                    ? cardEditorPanel.GetComponentInParent<Canvas>()
                    : GetComponentInParent<Canvas>();
            }

            if (execLineLayer == null && cardEditorPanel != null)
            {
                var go = new GameObject("ExecLineLayer", typeof(RectTransform));
                execLineLayer = go.GetComponent<RectTransform>();
                execLineLayer.SetParent(cardEditorPanel, false);
                execLineLayer.anchorMin = Vector2.zero;
                execLineLayer.anchorMax = Vector2.one;
                execLineLayer.offsetMin = Vector2.zero;
                execLineLayer.offsetMax = Vector2.zero;
                execLineLayer.SetAsLastSibling(); // 保证在线上层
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

        private static List<Vector2Int> Rot(List<Vector2Int> src, int angle)
        {
            angle = ((angle % 360) + 360) % 360;
            if (angle == 90)  return src.ConvertAll(c => new Vector2Int(-c.y,  c.x));
            if (angle == 180) return src.ConvertAll(c => new Vector2Int(-c.x, -c.y));
            if (angle == 270) return src.ConvertAll(c => new Vector2Int( c.y, -c.x));
            return new List<Vector2Int>(src);
        }
        private static List<Vector2Int> Norm(List<Vector2Int> a)
        {
            if (a.Count == 0) return a;
            int minX = a[0].x, minY = a[0].y;
            for (int i = 1; i < a.Count; i++) { if (a[i].x < minX) minX = a[i].x; if (a[i].y < minY) minY = a[i].y; }
            for (int i = 0; i < a.Count; i++) a[i] = new Vector2Int(a[i].x - minX, a[i].y - minY);
            return a;
        }

        
        private static List<Vector2Int> RotateCoords(List<Vector2Int> coords, int angle)
        {
            switch (((angle % 360) + 360) % 360)
            {
                case 90:  return coords.ConvertAll(c => new Vector2Int(-c.y, c.x));
                case 180: return coords.ConvertAll(c => new Vector2Int(-c.x, -c.y));
                case 270: return coords.ConvertAll(c => new Vector2Int( c.y, -c.x));
                default:  return new List<Vector2Int>(coords);
            }
        }
        private static List<Vector2Int> NormalizeCoords(List<Vector2Int> coords)
        {
            if (coords.Count == 0) return coords;
            int minX = coords[0].x, minY = coords[0].y;
            for (int i = 1; i < coords.Count; i++) { if (coords[i].x < minX) minX = coords[i].x; if (coords[i].y < minY) minY = coords[i].y; }
            for (int i = 0; i < coords.Count; i++) coords[i] = new Vector2Int(coords[i].x - minX, coords[i].y - minY);
            return coords;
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
            _cardValueLabelByCard.Clear();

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

            var nameText = item.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null) nameText.text = card.CardName;

            var costText = item.transform.Find("CostText")?.GetComponent<TextMeshProUGUI>();
            if (costText != null)
            {
                costText.text = $"价值: {card.CurrentValue}";
                _cardValueLabelByCard[card] = costText; 
            }

            var button = item.GetComponent<Button>();
            if (button != null) button.onClick.AddListener(() => EditCard(card));
        }

        /// <summary>
        /// 刷新法术列表
        /// </summary>
        public void RefreshSpellList()
        {
            foreach (var item in spellItems) Destroy(item);
            spellItems.Clear();
            
            spellItemMap.Clear();

            LoadAvailableSpells();

            foreach (var spell in availableSpells)
                CreateSpellItem(spell);
        }

        /// <summary>
        /// 加载所有可用法术
        /// </summary>
        private void LoadAvailableSpells()
        {
            availableSpells.Clear();

            availableSpells.Add(new Spell(-1, "伤害", SpellType.Damage, SpellShape.SmallRect, 10, 0, "造成10点伤害", true));
            availableSpells.Add(new Spell(-1, "护盾", SpellType.Buff, SpellShape.Corner3, 5, 0, "获得5点护盾", true));
            availableSpells.Add(new Spell(-1, "抽牌", SpellType.Draw, SpellShape.SmallRect, 2, 0, "抽2张牌", true));
            availableSpells.Add(new Spell(-1, "治疗", SpellType.Buff, SpellShape.SmallRect, 8, 0, "恢复8点生命", false));
            availableSpells.Add(new Spell(-1, "弃牌", SpellType.Discard, SpellShape.SmallRect, 1, 0, "弃1张牌", false));
        }

        /// <summary>
        /// 创建法术项UI
        /// </summary>
        private void CreateSpellItem(Spell spell)
        {
            if (spellListContainer == null) return;
            GameObject prefab = null;
            switch (spell.Shape)
            {
                case SpellShape.Corner3:
                    prefab = spellItemPrefab_Corner3;
                    break;
                case SpellShape.SmallRect:
                    prefab = spellItemPrefab_SmallRect;
                    break;
                case SpellShape.Line2:
                    prefab = spellItemPrefab_Line2;
                    break;
                case SpellShape.Line3:
                    prefab = spellItemPrefab_Line3;
                    break;
            }

            GameObject item = Instantiate(prefab, spellListContainer);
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

            spellItemMap[spell] = item;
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
            
            RefreshSpellSlots();
            
            StartCoroutine(DrawExecOnceAfterLayout());
        }

        private System.Collections.IEnumerator DrawExecOnceAfterLayout()
        {
            yield return null; // 等一帧，确保布局/尺寸稳定
            Canvas.ForceUpdateCanvases();

            var slotsRT = spellSlotsContainer as RectTransform;
            if (slotsRT != null) LayoutRebuilder.ForceRebuildLayoutImmediate(slotsRT);
            if (execLineLayer != null) LayoutRebuilder.ForceRebuildLayoutImmediate(execLineLayer);

            DrawExecRouteFromBackpackExec();
        }
        
        private void RefreshSpellSlots()
        {
            if (spellSlotsContainer == null || currentEditingCard == null) return;

            foreach (Transform child in spellSlotsContainer)
                Destroy(child.gameObject);

            _cellToSlotRT.Clear();

            currentEditingCard.GetBackpackDimensions(out int rows, out int cols);

            var occupancy = new Dictionary<Vector2Int, (int spellId, bool isPrimary)>();
            _sidColorMap.Clear();

            for (int x = 0; x < rows; x++)
            {
                for (int y = 0; y < cols; y++)
                {
                    if (!currentEditingCard.IsCellUsable(x, y)) continue;
                    int sid = currentEditingCard.GetSpellIdAt(x, y);
                    bool primary = sid >= 0 && currentEditingCard.IsPrimaryCellOfSpell(sid, new Vector2Int(x, y));
                    occupancy[new Vector2Int(x, y)] = (sid, primary);
                    if (sid >= 0) _ = GetSidColor(sid, 1f);
                }
            }

            for (int x = 0; x < rows; x++)
            {
                for (int y = 0; y < cols; y++)
                {
                    if (!currentEditingCard.IsCellUsable(x, y)) continue;
                    var cell = new Vector2Int(x, y);
                    var rt = CreateCellSlot(cell, occupancy);
                    if (rt != null) _cellToSlotRT[cell] = rt;
                }
            }

            UpdateCardHeaderHud();
            
            Canvas.ForceUpdateCanvases();
            var slotsRT = spellSlotsContainer as RectTransform;
            if (slotsRT != null) LayoutRebuilder.ForceRebuildLayoutImmediate(slotsRT);

            var parentRT = slotsRT != null ? slotsRT.parent as RectTransform : null;
            if (parentRT != null) LayoutRebuilder.ForceRebuildLayoutImmediate(parentRT);

            if (execLineLayer != null) LayoutRebuilder.ForceRebuildLayoutImmediate(execLineLayer);
            if (slotsRT != null && execLineLayer != null)
            {
                if (execLineLayer.parent != slotsRT.parent)
                    execLineLayer.SetParent(slotsRT.parent, false);  // 同父

                execLineLayer.anchorMin = slotsRT.anchorMin;
                execLineLayer.anchorMax = slotsRT.anchorMax;
                execLineLayer.pivot     = slotsRT.pivot;
                execLineLayer.anchoredPosition = slotsRT.anchoredPosition;
                execLineLayer.sizeDelta        = slotsRT.sizeDelta;
                execLineLayer.localScale       = Vector3.one;

                execLineLayer.SetAsLastSibling(); // 保证在线之上
            }
        }

        private void ClearExecLines()
        {
            if (execLineLayer == null) return;
            for (int i = execLineLayer.childCount - 1; i >= 0; i--)
                Destroy(execLineLayer.GetChild(i).gameObject);
        }

        private Vector2 GetSlotCenterLocal(RectTransform slotRT)
        {
            if (slotRT == null || execLineLayer == null) return Vector2.zero;
            Vector3 worldPos = slotRT.TransformPoint(slotRT.rect.center);

            Camera cam = null;
            if (_editorCanvas != null && _editorCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                cam = _editorCanvas.worldCamera;

            Vector2 screen = RectTransformUtility.WorldToScreenPoint(cam, worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(execLineLayer, screen, cam, out var local);
            return local;
        }

        private void DrawLine(Vector2 a, Vector2 b, float thickness = 4f)
        {
            if (execLineLayer == null) return;
            var go = new GameObject("ExecLine", typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            var img = go.GetComponent<Image>();

            rt.SetParent(execLineLayer, false);
            Vector2 dir = b - a;
            float len = dir.magnitude;
            rt.sizeDelta = new Vector2(len, thickness);
            rt.anchoredPosition = a + dir * 0.5f;
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

            img.sprite = _lineSprite;
            img.type = Image.Type.Sliced;
            img.color = new Color(1f, 1f, 1f, 0.9f); // 线段颜色，可按需改
            rt.SetAsLastSibling();
        }

        private void DrawNode(Vector2 pos, int index)
        {
            if (execLineLayer == null) return;
            // 点
            var dot = new GameObject($"ExecNode_{index}", typeof(RectTransform), typeof(Image));
            var rt = dot.GetComponent<RectTransform>();
            var img = dot.GetComponent<Image>();
            rt.SetParent(execLineLayer, false);
            rt.sizeDelta = new Vector2(16, 16);
            rt.anchoredPosition = pos;
            img.sprite = _dotSprite;
            img.type = Image.Type.Sliced;
            img.color = new Color(0.15f, 0.7f, 1f, 0.95f);

            // 序号
            var label = new GameObject($"ExecLabel_{index}", typeof(RectTransform), typeof(TextMeshProUGUI));
            var lrt = label.GetComponent<RectTransform>();
            lrt.SetParent(execLineLayer, false);
            lrt.anchoredPosition = pos + new Vector2(0, 16);
            var tmp = label.GetComponent<TextMeshProUGUI>();
            tmp.text = (index + 1).ToString();
            tmp.fontSize = 18;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(1f, 1f, 1f, 0.95f);
            tmp.outlineWidth = 0.2f;
        }
        
        private RectTransform CreateCellSlot(Vector2Int cell,
            Dictionary<Vector2Int, (int spellId, bool isPrimary)> occupancy)
        {
            if (spellSlotPrefab == null) return null;

            GameObject slot = Instantiate(spellSlotPrefab, spellSlotsContainer);

            var nameText = slot.transform.Find("SpellName")?.GetComponent<TextMeshProUGUI>();
            var removeButton = slot.transform.Find("RemoveButton")?.GetComponent<Button>();
            var execBadge = slot.transform.Find("ExecBadge")?.GetComponent<TextMeshProUGUI>();
            var bgImage = slot.GetComponent<Image>();
            var rt = slot.GetComponent<RectTransform>();
            var le = slot.GetComponent<LayoutElement>();

            if (execBadge != null)
            {
                if (currentEditingCard.IsExecCell(cell, out int execIndex))
                {
                    execBadge.gameObject.SetActive(true);
                    execBadge.text = (execIndex + 1).ToString();
                }
                else execBadge.gameObject.SetActive(false);
            }

            var (sid, isPrimary) = occupancy[cell];

            Vector2 baseSize = rt != null ? rt.sizeDelta : Vector2.zero;

            if (sid >= 0)
            {
                var spell = currentEditingCard.GetSpellAtCell(cell);

                if (bgImage != null)
                {
                    bgImage.type = Image.Type.Sliced;
                    bgImage.color = GetSidColor(sid, isPrimary ? 0.9f : 0.45f);
                    bgImage.enabled = true;
                }

                if (rt != null) rt.sizeDelta = baseSize + new Vector2(10f, 10f);
                if (le != null)
                {
                    if (le.preferredWidth > 0) le.preferredWidth += 10f;
                    if (le.preferredHeight > 0) le.preferredHeight += 10f;
                }

                if (isPrimary)
                {
                    if (nameText != null) nameText.text = $"{spell.Name} ({cell.x},{cell.y})";

                    if (removeButton != null)
                    {
                        removeButton.gameObject.SetActive(true);
                        removeButton.onClick.RemoveAllListeners();
                        removeButton.onClick.AddListener(() =>
                        {
                            var toReturn = currentEditingCard.GetSpellAtCell(cell);
                            if (currentEditingCard.RemoveSpellLocation(cell))
                            {
                                if (toReturn != null)
                                {
                                    availableSpells.Add(toReturn);
                                    CreateSpellItem(toReturn);
                                }
                                currentEditingCard.PruneExecCellsWithoutTriggers();
                                RefreshSpellSlots();
                            }
                        });
                        removeButton.gameObject.SetActive(spell.Type is not SpellType.Number);
                    }
                }
                else
                {
                    if (nameText != null) nameText.text = $"[占用] ({cell.x},{cell.y})";
                    if (removeButton != null) removeButton.gameObject.SetActive(false);
                }
            }
            else
            {
                if (nameText != null) nameText.text = $"[空] ({cell.x},{cell.y})";
                if (removeButton != null) removeButton.gameObject.SetActive(false);

                if (bgImage != null)
                {
                    bgImage.type = Image.Type.Sliced;
                    bgImage.color = new Color(1f, 1f, 1f, 0.08f);
                    bgImage.enabled = true;
                }

                if (rt != null) rt.sizeDelta = baseSize;
            }

            var dropZone = slot.GetComponent<SpellDropZone>() ?? slot.AddComponent<SpellDropZone>();
            dropZone.InitializeCell(cell, this);
            var targetRT = bgImage != null ? (RectTransform)bgImage.transform : rt;
            return targetRT;
        }


        public void AddSpellToCell(Vector2Int cell, Spell baseSpell, int rotation)
        {
            if (currentEditingCard == null || baseSpell == null) return;
            ClearPlacementPreview();
            
            bool usedPreview =
                _previewSpell != null &&
                ReferenceEquals(_previewSpell, baseSpell) &&
                _previewWorldCells != null &&
                _previewRotation == ((rotation % 360) + 360) % 360 &&
                _previewHoverCell == cell;

            bool placed = false;

            if (usedPreview)
            {
                placed = currentEditingCard.AppendSpellLocation(baseSpell, _previewLocation, _previewRotation);
            }
            else
            {
                placed = currentEditingCard.TryPlaceSpellCoveringCellWithRotation(baseSpell, cell, rotation);
            }

            if (placed)
            {
                RemoveSpellFromBackpack(baseSpell);

                int pid = currentEditingCard.GetSpellIdAt(cell.x, cell.y);
                if (pid >= 0) currentEditingCard.EnsureExecIncludesPlacement(pid, null);

                RefreshSpellSlots();
                Debug.Log($"Added {baseSpell.Name} at cell ({cell.x},{cell.y}) rot={rotation}");
            }
            else
            {
                Debug.LogWarning($"No space for {baseSpell.Name} at cell ({cell.x},{cell.y}) with rot={rotation}");
            }
        }


        private void UpdateCardHeaderHud()
        {
            if (currentEditingCard == null) return;
            
            if (_cardValueLabelByCard.TryGetValue(currentEditingCard, out var label) && label != null)
                label.text = $"价值: {currentEditingCard.CurrentValue}";
        }

        public void AddSpellToCard(int slotIndex, Spell baseSpell)
        {
            if (currentEditingCard == null) return;

            var spell = baseSpell;
            if (currentEditingCard.TryPlaceSpellCoveringExecIndex(spell, slotIndex))
            {
                RefreshSpellSlots();
            }
            else
            {
                Debug.LogWarning($"Failed to add {spell.Name} at exec slot {slotIndex}");
            }
        }

        private void RemoveSpellFromBackpack(Spell spell)
        {
            if (spell == null) return;

            availableSpells.Remove(spell);

            if (spellItemMap.TryGetValue(spell, out var go) && go != null)
            {
                spellItems.Remove(go);
                Destroy(go);
                spellItemMap.Remove(spell);
            }
            else
            {
                for (int i = spellItems.Count - 1; i >= 0; i--)
                {
                    var d = spellItems[i].GetComponent<SpellDraggable>();
                    if (d != null && ReferenceEquals(d.Spell, spell))
                    {
                        Destroy(spellItems[i]);
                        spellItems.RemoveAt(i);
                        break;
                    }
                }
            }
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
        /// 找到某个 Spell 在当前卡牌中的“主格”坐标（左上角格）
        /// </summary>
        private bool TryGetPrimaryCellForSpell(Spell spell, out Vector2Int primaryCell)
        {
            primaryCell = default;
            if (currentEditingCard == null || spell == null) return false;
            
            currentEditingCard.GetBackpackDimensions(out int rows, out int cols);
            for (int x = 0; x < rows; x++)
            {
                for (int y = 0; y < cols; y++)
                {
                    var cell = new Vector2Int(x, y);
                    if (!currentEditingCard.IsCellUsable(x, y)) continue;
                    
                    var atCell = currentEditingCard.GetSpellAtCell(cell);
                    if (ReferenceEquals(atCell, spell))
                    {
                        int sid = currentEditingCard.GetSpellIdAt(x, y);
                        if (sid < 0) continue;
                        
                        var world = currentEditingCard.GetSpellWorldCells(sid);
                        if (world == null || world.Count == 0) return false;

                        int minX = world[0].x, minY = world[0].y;
                        for (int i = 1; i < world.Count; i++)
                        {
                            if (world[i].x < minX) minX = world[i].x;
                            if (world[i].y < minY) minY = world[i].y;
                        }

                        primaryCell = new Vector2Int(minX, minY);
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 获取某个格子槽位中心在 execLineLayer 的本地坐标
        /// </summary>
        private bool TryGetCellCenterInExecLayer(Vector2Int cell, out Vector2 local)
        {
            local = default;

            if (!_cellToSlotRT.TryGetValue(cell, out var slotRT) || slotRT == null || execLineLayer == null)
                return false;

            var containerRT = spellSlotsContainer as RectTransform;
            if (containerRT == null) return false;
            
            var boundsInContainer = RectTransformUtility.CalculateRelativeRectTransformBounds(containerRT, slotRT);
            Vector2 centerInContainer = (Vector2)boundsInContainer.center;
            
            if (execLineLayer == containerRT)
            {
                local = centerInContainer;
            }
            else
            {
                Vector3 world = containerRT.TransformPoint(centerInContainer);
                local = (Vector2)execLineLayer.InverseTransformPoint(world);
            }
            return true;
        }
        
        public void ShowPlacementPreview(Vector2Int hoverCell, Spell spell, int rotation)
        {
            ClearPlacementPreview();
            if (!BuildPreviewCandidate(spell, rotation, hoverCell, out var cells, out var loc, out var _))
                return;

            _previewSpell     = spell;
            _previewHoverCell = hoverCell;
            _previewRotation  = ((rotation % 360) + 360) % 360;
            _previewLocation  = loc;
            _previewWorldCells = cells;

            foreach (var cell in cells)
            {
                if (!_cellToSlotRT.TryGetValue(cell, out var slotRT) || slotRT == null) continue;

                bool occupied = currentEditingCard.GetSpellIdAt(cell.x, cell.y) >= 0;

                var go = new GameObject("PreviewOverlay", typeof(RectTransform), typeof(Image));
                var rt = go.GetComponent<RectTransform>();
                var img = go.GetComponent<Image>();

                rt.SetParent(slotRT, false);
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
                rt.pivot = new Vector2(0.5f, 0.5f);
                img.raycastTarget = false;
                img.color = occupied ? PREVIEW_RED : PREVIEW_GREEN;

                _previewOverlays[cell] = go;
            }
        }

        public void ClearPlacementPreview()
        {
            foreach (var kv in _previewOverlays)
                if (kv.Value != null) Destroy(kv.Value);
            _previewOverlays.Clear();
            _previewWorldCells = null;
        }
        

        private bool BuildPreviewCandidate(Spell spell, int rotation, Vector2Int hoverCell,
            out List<Vector2Int> worldCells, out Vector2Int location, out bool allFree)
        {
            worldCells = null; location = default; allFree = false;
            if (currentEditingCard == null || spell == null) return false;

            currentEditingCard.GetBackpackDimensions(out int rows, out int cols);
            var norm = Norm(Rot(spell.GetShapeCoords(), rotation));
            
            for (int i = 0; i < norm.Count; i++)
            {
                var loc = new Vector2Int(hoverCell.x - norm[i].x, hoverCell.y - norm[i].y);
                var tmp = new List<Vector2Int>(norm.Count);
                bool inBounds = true, anyOcc = false;

                for (int k = 0; k < norm.Count; k++)
                {
                    int x = loc.x + norm[k].x, y = loc.y + norm[k].y;
                    if (x < 0 || x >= rows || y < 0 || y >= cols || !currentEditingCard.IsCellUsable(x, y))
                    {
                        inBounds = false; break;
                    }
                    tmp.Add(new Vector2Int(x, y));
                    if (currentEditingCard.GetSpellIdAt(x, y) >= 0) anyOcc = true;
                }

                if (inBounds)
                {
                    worldCells = tmp; location = loc; allFree = !anyOcc;
                    return true;
                }
            }
            
            {
                var loc = new Vector2Int(hoverCell.x - norm[0].x, hoverCell.y - norm[0].y);
                var tmp = new List<Vector2Int>(norm.Count);
                for (int k = 0; k < norm.Count; k++)
                {
                    int x = loc.x + norm[k].x, y = loc.y + norm[k].y;
                    if (x >= 0 && x < rows && y >= 0 && y < cols && currentEditingCard.IsCellUsable(x, y))
                        tmp.Add(new Vector2Int(x, y));
                }
                worldCells = tmp; location = loc; allFree = false;
                return worldCells.Count > 0;
            }
        }

        /// <summary>
        /// 按 BackpackExec 固定顺序绘制节点与连线（只画一次，不随 Spell 改变）
        /// </summary>
        private void DrawExecRouteFromBackpackExec()
        {
            if (currentEditingCard == null || execLineLayer == null) return;

            ClearExecLines();

            var route = currentEditingCard.BackpackExec;
            if (route == null || route.Count == 0) return;
            
            var pts = new List<Vector2>();
            foreach (var cell in route)
            {
                if (TryGetCellCenterInExecLayer(cell, out var p))
                    pts.Add(p);
                else
                    pts.Add(Vector2.positiveInfinity);
            }

            Vector2? prev = null;
            for (int i = 0; i < pts.Count; i++)
            {
                var p = pts[i];
                if (p == Vector2.positiveInfinity)
                {
                    prev = null; // 断开
                    continue;
                }

                DrawNode(p, i);
                if (prev.HasValue)
                    DrawLine(prev.Value, p, 4f);
                prev = p;
            }
        }
        
        /// <summary>
        /// 预览执行路径
        /// </summary>
        public void PreviewExecutionPath()
        {
            if (currentEditingCard == null || execLineLayer == null) return;
            
            ClearExecLines();
            
            var execSpells = currentEditingCard.GetExecSpellList();
            if (execSpells == null || execSpells.Count == 0) return;
            
            var points = new List<Vector2>();
            for (int i = 0; i < execSpells.Count; i++)
            {
                var spell = execSpells[i];
                if (!TryGetPrimaryCellForSpell(spell, out var primaryCell))
                {
                    points.Add(Vector2.positiveInfinity);
                    continue;
                }

                if (TryGetCellCenterInExecLayer(primaryCell, out var pos))
                    points.Add(pos);
                else
                    points.Add(Vector2.positiveInfinity);
            }
            
            Vector2? prev = null;
            for (int i = 0; i < points.Count; i++)
            {
                var p = points[i];
                if (p != Vector2.positiveInfinity)
                {
                    DrawNode(p, i);
                    if (prev.HasValue)
                        DrawLine(prev.Value, p, 4f);
                    prev = p;
                }
                else
                {
                    // 断开
                    prev = null;
                }
            }
        }


        private Color GetSidColor(int sid, float alpha)
        {
            if (!_sidColorMap.TryGetValue(sid, out var c))
            {
                float h = Mathf.Repeat(Mathf.Abs((sid + 1) * 0.6180339887f), 1f);
                c = Color.HSVToRGB(h, 0.6f, 0.95f);
                _sidColorMap[sid] = c;
            }

            c.a = alpha;
            return c;
        }
        
        public void OnDraggingSpellRotated(Spell spell, int newRotation)
        {
            if (_previewSpell == null || !ReferenceEquals(_previewSpell, spell)) return;
            ShowPlacementPreview(_previewHoverCell, spell, newRotation);
        }
    }

    /// <summary>
    /// 法术拖拽组件
    /// </summary>
    public class SpellDraggable : MonoBehaviour, UnityEngine.EventSystems.IBeginDragHandler,
        UnityEngine.EventSystems.IDragHandler, UnityEngine.EventSystems.IEndDragHandler
    {
        public Spell Spell { get; private set; }
        private InventoryUI inventoryUI;
        private Canvas canvas;
        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Vector3 originalPosition;
        
        private bool isDragging;
        
        public int Rotation { get; private set; }

        public void Initialize(Spell spell, InventoryUI inventoryUI)
        {
            this.Spell = spell;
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

        private void Update()
        {
            if (isDragging && UnityEngine.Input.GetMouseButtonDown(1)) // 右键
            {
                Rotation = (Rotation + 90) % 360;
                inventoryUI?.OnDraggingSpellRotated(Spell, Rotation);
            }
        }
        
        public void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData)
        {
            originalPosition = rectTransform.position;
            canvasGroup.alpha = 0.6f;
            canvasGroup.blocksRaycasts = false;
            isDragging = true;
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
            isDragging = false;
            
            inventoryUI?.ClearPlacementPreview();
        }
    }

    /// <summary>
    /// 法术拖放区域组件
    /// </summary>
    public class SpellDropZone : MonoBehaviour, UnityEngine.EventSystems.IDropHandler,UnityEngine.EventSystems.IPointerEnterHandler,
    UnityEngine.EventSystems.IPointerExitHandler
    {
        private Vector2Int cell;
        private InventoryUI inventoryUI;

        public void InitializeCell(Vector2Int cell, InventoryUI ui)
        {
            this.cell = cell;
            this.inventoryUI = ui;
        }

        public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData)
        {
            var draggable = eventData.pointerDrag?.GetComponent<SpellDraggable>();
            if (draggable?.Spell != null && inventoryUI != null)
                inventoryUI.ShowPlacementPreview(cell, draggable.Spell, draggable.Rotation);
        }

        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData)
        {
            inventoryUI?.ClearPlacementPreview();
        }
        
        public void OnDrop(UnityEngine.EventSystems.PointerEventData eventData)
        {
            var draggable = eventData.pointerDrag?.GetComponent<SpellDraggable>();
            if (draggable?.Spell != null && inventoryUI != null)
            {
                inventoryUI.ClearPlacementPreview();
                inventoryUI.AddSpellToCell(cell, draggable.Spell, draggable.Rotation);
            }
        }
    }
}