using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using CardCore.CardSystem;
using CardCore.Shop;
using CardCore.Inventory;

namespace CardCore.UI
{
    /// <summary>
    /// 商店UI系统 - 购买和出售卡牌及词条
    /// </summary>
    public class ShopUI : MonoBehaviour
    {
        [Header("UI面板引用")]
        [SerializeField] private GameObject shopPanel;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button refreshButton;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI goldText;

        [Header("卡牌商品区域")]
        [SerializeField] private Transform cardContainer;
        [SerializeField] private GameObject cardItemPrefab;

        [Header("词条商品区域")]
        [SerializeField] private Transform spellContainer;
        [SerializeField] private GameObject spellItemPrefab;

        [Header("提示系统")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private GameObject tipPrefab;
        [SerializeField] private Transform tipContainer;

        [Header("动画设置")]
        [SerializeField] private float tipAnimDuration = 0.5f;
        [SerializeField] private float tipDisplayTime = 1.5f;
        [SerializeField] private float cardPopDuration = 0.3f;
        [SerializeField] private float refreshRotation = 360f;

    private ShopSystem shopSystem;
    private PlayerInventory inventory;
        private bool isOpen = false;
        private List<GameObject> currentCardUIs = new List<GameObject>();
        private List<GameObject> currentSpellUIs = new List<GameObject>();

        private void Awake()
        {
            // 初始化按钮事件
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(CloseShop);
            }

            if (refreshButton != null)
            {
                refreshButton.onClick.RemoveAllListeners();
                refreshButton.onClick.AddListener(OnRefreshButtonClicked);
            }

            // 默认关闭商店面板
            if (shopPanel != null)
            {
                shopPanel.SetActive(false);
            }
        }

        private void Start() { /* 延迟到 OpenWith 时初始化，避免与战役金币不一致 */ }

        private void OnDestroy()
        {
            // 取消订阅事件
            if (shopSystem != null)
            {
                shopSystem.OnGoldChanged -= UpdateGoldDisplay;
                shopSystem.OnPurchaseSuccess -= ShowSuccessMessage;
                shopSystem.OnPurchaseFailed -= ShowErrorMessage;
            }

            // 清理DOTween
            DOTween.Kill(this);
        }

        #region 打开/关闭商店

        /// <summary>
        /// 打开商店
        /// </summary>
        public void OpenShop()
        {
            if (shopPanel == null) return;

            EnsureShopInitialized(200, new PlayerInventory());

            isOpen = true;
            shopPanel.SetActive(true);

            // 面板缩放弹出动画
            shopPanel.transform.localScale = Vector3.zero;
            shopPanel.transform.DOScale(Vector3.one, 0.3f)
                .SetEase(Ease.OutBack)
                .SetId(this);

            RefreshShopDisplay();
            Debug.Log("[ShopUI] 商店已打开");
        }

        /// <summary>
        /// 使用外部背包与金币打开商店（供GameManager/Campaign使用）
        /// </summary>
        public void OpenWith(PlayerInventory externalInventory, int startingGold)
        {
            if (shopPanel == null) return;

            EnsureShopInitialized(startingGold, externalInventory);

            isOpen = true;
            shopPanel.SetActive(true);

            shopPanel.transform.localScale = Vector3.zero;
            shopPanel.transform.DOScale(Vector3.one, 0.3f)
                .SetEase(Ease.OutBack)
                .SetId(this);

            RefreshShopDisplay();
            Debug.Log("[ShopUI] 商店已打开（注入背包与金币）");
        }

        /// <summary>
        /// 关闭商店
        /// </summary>
        public void CloseShop()
        {
            if (shopPanel == null) return;

            // 面板缩放收起动画
            shopPanel.transform.DOScale(Vector3.zero, 0.2f)
                .SetEase(Ease.InBack)
                .OnComplete(() =>
                {
                    isOpen = false;
                    shopPanel.SetActive(false);
                })
                .SetId(this);

            Debug.Log("[ShopUI] 商店已关闭");
        }

        public int GetCurrentGold() => shopSystem?.PlayerGold ?? 0;

        /// <summary>
        /// 切换商店显示/隐藏
        /// </summary>
        public void ToggleShop()
        {
            if (isOpen)
                CloseShop();
            else
                OpenShop();
        }

        #endregion

        #region 刷新显示

        /// <summary>
        /// 刷新商店显示
        /// </summary>
        public void RefreshShopDisplay()
        {
            ClearOldItems();
            DisplayCards();
            DisplaySpells();
        }

        private void EnsureShopInitialized(int startingGold, PlayerInventory inv)
        {
            if (shopSystem == null)
            {
                shopSystem = new ShopSystem(startingGold: startingGold);
                shopSystem.OnGoldChanged += UpdateGoldDisplay;
                shopSystem.OnPurchaseSuccess += ShowSuccessMessage;
                shopSystem.OnPurchaseFailed += ShowErrorMessage;
            }
            inventory = inv ?? new PlayerInventory();
            UpdateGoldDisplay(shopSystem.PlayerGold);
        }

        /// <summary>
        /// 清空旧的UI元素
        /// </summary>
        private void ClearOldItems()
        {
            foreach (var ui in currentCardUIs)
            {
                if (ui != null)
                {
                    // 淡出销毁动画
                    ui.GetComponent<CanvasGroup>()?.DOFade(0, 0.2f)
                        .OnComplete(() => Destroy(ui))
                        .SetId(this);
                }
            }
            currentCardUIs.Clear();

            foreach (var ui in currentSpellUIs)
            {
                if (ui != null)
                {
                    ui.GetComponent<CanvasGroup>()?.DOFade(0, 0.2f)
                        .OnComplete(() => Destroy(ui))
                        .SetId(this);
                }
            }
            currentSpellUIs.Clear();
        }

        /// <summary>
        /// 显示卡牌商品
        /// </summary>
        private void DisplayCards()
        {
            if (cardContainer == null || cardItemPrefab == null) return;

            var cardItems = shopSystem.GetShopCardItems();
            
            for (int i = 0; i < cardItems.Count; i++)
            {
                int index = i; // 闭包变量
                var item = cardItems[i];
                
                GameObject ui = Instantiate(cardItemPrefab, cardContainer);
                currentCardUIs.Add(ui);

                // 确保有CanvasGroup组件
                var canvasGroup = ui.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                    canvasGroup = ui.AddComponent<CanvasGroup>();

                // 设置卡牌信息
                SetupCardItem(ui, item, index);

                // 弹出动画（延迟显示，依次弹出）
                ui.transform.localScale = Vector3.zero;
                canvasGroup.alpha = 0;
                
                ui.transform.DOScale(Vector3.one, cardPopDuration)
                    .SetDelay(i * 0.1f)
                    .SetEase(Ease.OutBack)
                    .SetId(this);
                    
                canvasGroup.DOFade(1, cardPopDuration)
                    .SetDelay(i * 0.1f)
                    .SetId(this);
            }
        }

        /// <summary>
        /// 设置卡牌商品UI
        /// </summary>
        private void SetupCardItem(GameObject ui, ShopCardItem item, int index)
        {
            // 卡牌名称
            var nameText = ui.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
                nameText.text = item.Card.CardName;

            // 卡牌数值
            var valueText = ui.transform.Find("ValueText")?.GetComponent<TextMeshProUGUI>();
            if (valueText != null)
                valueText.text = $"数值: {item.Card.CurrentValue}";

            // 价格
            var priceText = ui.transform.Find("PriceText")?.GetComponent<TextMeshProUGUI>();
            if (priceText != null)
            {
                priceText.text = $"{item.Price} 金币";
                
                // 钱不够显示红色
                priceText.color = item.CanAfford ? Color.white : Color.red;
            }

            // 购买按钮
            var buyButton = ui.transform.Find("BuyButton")?.GetComponent<Button>();
            if (buyButton != null)
            {
                buyButton.onClick.RemoveAllListeners();
                buyButton.onClick.AddListener(() => OnBuyCardClicked(index));
                
                // 钱不够禁用按钮
                buyButton.interactable = item.CanAfford;

                // 按钮悬停效果
                AddButtonHoverEffect(buyButton);
            }
        }

        /// <summary>
        /// 显示词条商品
        /// </summary>
        private void DisplaySpells()
        {
            if (spellContainer == null || spellItemPrefab == null) return;

            var spellItems = shopSystem.GetShopSpellItems();
            
            for (int i = 0; i < spellItems.Count; i++)
            {
                int index = i; // 闭包变量
                var item = spellItems[i];
                
                GameObject ui = Instantiate(spellItemPrefab, spellContainer);
                currentSpellUIs.Add(ui);

                var canvasGroup = ui.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                    canvasGroup = ui.AddComponent<CanvasGroup>();

                // 设置词条信息
                SetupSpellItem(ui, item, index);

                // 弹出动画
                ui.transform.localScale = Vector3.zero;
                canvasGroup.alpha = 0;
                
                ui.transform.DOScale(Vector3.one, cardPopDuration)
                    .SetDelay(i * 0.1f)
                    .SetEase(Ease.OutBack)
                    .SetId(this);
                    
                canvasGroup.DOFade(1, cardPopDuration)
                    .SetDelay(i * 0.1f)
                    .SetId(this);
            }
        }

        /// <summary>
        /// 设置词条商品UI
        /// </summary>
        private void SetupSpellItem(GameObject ui, ShopSpellItemDisplay item, int index)
        {
            // 词条名称
            var nameText = ui.transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
                nameText.text = item.Spell.Name;

            // 数量
            var quantityText = ui.transform.Find("QuantityText")?.GetComponent<TextMeshProUGUI>();
            if (quantityText != null)
                quantityText.text = $"x {item.Quantity}";

            // 描述
            var descText = ui.transform.Find("DescText")?.GetComponent<TextMeshProUGUI>();
            if (descText != null)
                descText.text = item.Spell.Description;

            // 价格
            var priceText = ui.transform.Find("PriceText")?.GetComponent<TextMeshProUGUI>();
            if (priceText != null)
            {
                priceText.text = $"{item.Price} 金币";
                priceText.color = item.CanAfford ? Color.white : Color.red;
            }

            // 购买按钮
            var buyButton = ui.transform.Find("BuyButton")?.GetComponent<Button>();
            if (buyButton != null)
            {
                buyButton.onClick.RemoveAllListeners();
                buyButton.onClick.AddListener(() => OnBuySpellClicked(index));
                buyButton.interactable = item.CanAfford;

                AddButtonHoverEffect(buyButton);
            }
        }

        #endregion

        #region 购买事件

        /// <summary>
        /// 点击购买卡牌
        /// </summary>
        private void OnBuyCardClicked(int index)
        {
            bool success = shopSystem.BuyCard(index, inventory);
            
            if (success)
            {
                // 播放购买成功音效（可选）
                // AudioManager.Instance?.PlaySound("buy_success");

                // 商品消失动画
                if (index < currentCardUIs.Count)
                {
                    var ui = currentCardUIs[index];
                    AnimateItemDisappear(ui, () =>
                    {
                        RefreshShopDisplay();
                    });
                }
                else
                {
                    RefreshShopDisplay();
                }
            }
        }

        /// <summary>
        /// 点击购买词条
        /// </summary>
        private void OnBuySpellClicked(int index)
        {
            bool success = shopSystem.BuySpell(index, inventory);
            
            if (success)
            {
                // 商品消失动画
                if (index < currentSpellUIs.Count)
                {
                    var ui = currentSpellUIs[index];
                    AnimateItemDisappear(ui, () =>
                    {
                        RefreshShopDisplay();
                    });
                }
                else
                {
                    RefreshShopDisplay();
                }
            }
        }

        /// <summary>
        /// 点击刷新商店按钮
        /// </summary>
        private void OnRefreshButtonClicked()
        {
            // 旋转按钮动画
            if (refreshButton != null)
            {
                refreshButton.transform.DORotate(
                    new Vector3(0, 0, refreshRotation), 
                    0.5f, 
                    RotateMode.FastBeyond360
                ).SetEase(Ease.OutQuad).SetId(this);
            }

            // 刷新商店
            shopSystem.RefreshShop();
            RefreshShopDisplay();

            Debug.Log("[ShopUI] 商店已刷新");
        }

        #endregion

        #region 提示系统

        /// <summary>
        /// 更新金币显示
        /// </summary>
        private void UpdateGoldDisplay(int newGold)
        {
            if (goldText != null)
            {
                // 数字跳动动画
                int oldGold = int.TryParse(goldText.text.Replace(" 金币", ""), out int result) ? result : 0;
                
                DOTween.To(() => oldGold, x => oldGold = x, newGold, 0.5f)
                    .OnUpdate(() =>
                    {
                        goldText.text = $"{oldGold} 金币";
                    })
                    .SetEase(Ease.OutQuad)
                    .SetId(this);

                // 金币文字缩放效果
                goldText.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 5, 0.5f)
                    .SetId(this);
            }

            // 同时刷新商品的可购买状态
            RefreshAffordability();
        }

        /// <summary>
        /// 刷新商品的可购买状态（颜色和按钮）
        /// </summary>
        private void RefreshAffordability()
        {
            // 刷新卡牌
            var cardItems = shopSystem.GetShopCardItems();
            for (int i = 0; i < currentCardUIs.Count && i < cardItems.Count; i++)
            {
                var ui = currentCardUIs[i];
                var item = cardItems[i];

                var priceText = ui.transform.Find("PriceText")?.GetComponent<TextMeshProUGUI>();
                if (priceText != null)
                    priceText.color = item.CanAfford ? Color.white : Color.red;

                var buyButton = ui.transform.Find("BuyButton")?.GetComponent<Button>();
                if (buyButton != null)
                    buyButton.interactable = item.CanAfford;
            }

            // 刷新词条
            var spellItems = shopSystem.GetShopSpellItems();
            for (int i = 0; i < currentSpellUIs.Count && i < spellItems.Count; i++)
            {
                var ui = currentSpellUIs[i];
                var item = spellItems[i];

                var priceText = ui.transform.Find("PriceText")?.GetComponent<TextMeshProUGUI>();
                if (priceText != null)
                    priceText.color = item.CanAfford ? Color.white : Color.red;

                var buyButton = ui.transform.Find("BuyButton")?.GetComponent<Button>();
                if (buyButton != null)
                    buyButton.interactable = item.CanAfford;
            }
        }

        /// <summary>
        /// 显示成功消息
        /// </summary>
        private void ShowSuccessMessage(string message)
        {
            StartCoroutine(ShowTipAnimation(message, new Color(0.3f, 0.9f, 0.3f))); // 绿色
        }

        /// <summary>
        /// 显示错误消息
        /// </summary>
        private void ShowErrorMessage(string message)
        {
            StartCoroutine(ShowTipAnimation(message, new Color(0.9f, 0.3f, 0.3f))); // 红色
        }

        /// <summary>
        /// 提示动画（从底部弹起，停留，然后落下消失）
        /// </summary>
        private IEnumerator ShowTipAnimation(string message, Color color)
        {
            if (tipPrefab == null)
            {
                Debug.LogWarning("[ShopUI] tipPrefab 未设置");
                yield break;
            }

            // 确定父对象
            Transform parent = tipContainer != null ? tipContainer : canvas.transform;
            if (parent == null)
            {
                Debug.LogError("[ShopUI] 未找到 tip 父对象");
                yield break;
            }

            // 创建提示UI
            GameObject tip = Instantiate(tipPrefab, parent);
            RectTransform rectTransform = tip.GetComponent<RectTransform>();
            
            // 设置文本
            var text = tip.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.text = message;
                text.color = color;
            }

            // 设置初始位置（屏幕底部外）
            rectTransform.anchoredPosition = new Vector2(0, -300);

            // 序列动画
            Sequence sequence = DOTween.Sequence();
            
            // 1. 从底部弹起到中间
            sequence.Append(rectTransform.DOAnchorPosY(100, tipAnimDuration).SetEase(Ease.OutBack));
            
            // 2. 停留
            sequence.AppendInterval(tipDisplayTime);
            
            // 3. 落下消失
            sequence.Append(rectTransform.DOAnchorPosY(-300, tipAnimDuration).SetEase(Ease.InBack));
            
            // 4. 销毁对象
            sequence.OnComplete(() => Destroy(tip));
            
            sequence.SetId(this);

            yield return sequence.WaitForCompletion();
        }

        #endregion

        #region 动画辅助方法

        /// <summary>
        /// 商品消失动画
        /// </summary>
        private void AnimateItemDisappear(GameObject item, System.Action onComplete)
        {
            if (item == null)
            {
                onComplete?.Invoke();
                return;
            }

            var canvasGroup = item.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = item.AddComponent<CanvasGroup>();

            // 缩放+淡出
            Sequence sequence = DOTween.Sequence();
            sequence.Append(item.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack));
            sequence.Join(canvasGroup.DOFade(0, 0.3f));
            sequence.OnComplete(() =>
            {
                Destroy(item);
                onComplete?.Invoke();
            });
            sequence.SetId(this);
        }

        /// <summary>
        /// 按钮悬停效果
        /// </summary>
        private void AddButtonHoverEffect(Button button)
        {
            var trigger = button.gameObject.GetComponent<UnityEngine.EventSystems.EventTrigger>();
            if (trigger == null)
                trigger = button.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();

            // 鼠标进入
            var pointerEnter = new UnityEngine.EventSystems.EventTrigger.Entry
            {
                eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter
            };
            pointerEnter.callback.AddListener((data) =>
            {
                button.transform.DOScale(1.1f, 0.2f).SetEase(Ease.OutQuad).SetId(this);
            });
            trigger.triggers.Add(pointerEnter);

            // 鼠标离开
            var pointerExit = new UnityEngine.EventSystems.EventTrigger.Entry
            {
                eventID = UnityEngine.EventSystems.EventTriggerType.PointerExit
            };
            pointerExit.callback.AddListener((data) =>
            {
                button.transform.DOScale(1f, 0.2f).SetEase(Ease.OutQuad).SetId(this);
            });
            trigger.triggers.Add(pointerExit);
        }

        #endregion

        #region 调试方法

        [ContextMenu("测试: 打开商店")]
        private void Test_OpenShop()
        {
            OpenShop();
        }

        [ContextMenu("测试: 显示成功提示")]
        private void Test_ShowSuccess()
        {
            ShowSuccessMessage("购买成功！");
        }

        [ContextMenu("测试: 显示失败提示")]
        private void Test_ShowError()
        {
            ShowErrorMessage("金币不足！");
        }

        [ContextMenu("测试: 刷新商店")]
        private void Test_RefreshShop()
        {
            OnRefreshButtonClicked();
        }

        #endregion
    }
}