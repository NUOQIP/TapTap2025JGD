using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CardCore.BattleSystem;

namespace CardCore.UI
{
    /// <summary>
    /// 单位视图 - 显示战斗单位的状态（HP、护盾、Buff等）
    /// </summary>
    public class UnitView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Slider hpSlider;
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI shieldText;
        [SerializeField] private Transform buffContainer;
        [SerializeField] private GameObject buffIconPrefab;
        
        [Header("Visual")]
        [SerializeField] private Image unitImage;
        [SerializeField] private Color playerColor = Color.blue;
        [SerializeField] private Color enemyColor = Color.red;
        
        private Unit unit;

        public void SetUnit(Unit targetUnit, bool isPlayer)
        {
            unit = targetUnit;
            
            if (nameText != null)
                nameText.text = unit.Name;
                
            if (unitImage != null)
            {
                unitImage.color = isPlayer ? playerColor : enemyColor;
            }
                
            UpdateUI();
        }

        public void SetSprite(Sprite sprite)
        {
            if (unitImage == null) return;
            unitImage.sprite = sprite;
            if (sprite != null)
            {
                // 确保显示贴图本身颜色
                unitImage.color = Color.white;
                unitImage.enabled = true;
            }
        }

        public void UpdateUI()
        {
            if (unit == null) return;
            
            // 更新HP
            if (hpSlider != null)
            {
                hpSlider.maxValue = unit.MaxHp;
                hpSlider.value = unit.Hp;
            }
            
            if (hpText != null)
            {
                hpText.text = $"{unit.Hp}/{unit.MaxHp}";
            }
            
            // 更新护盾
            if (shieldText != null)
            {
                if (unit.Shield > 0)
                {
                    shieldText.text = $"护盾: {unit.Shield}";
                    shieldText.gameObject.SetActive(true);
                }
                else
                {
                    shieldText.gameObject.SetActive(false);
                }
            }
            
            // 更新Buff
            UpdateBuffs();
        }

        private void UpdateBuffs()
        {
            if (buffContainer == null || unit == null) return;
            
            // 清空现有buff图标
            foreach (Transform child in buffContainer)
            {
                Destroy(child.gameObject);
            }
            
            // 创建新buff图标
            if (buffIconPrefab != null)
            {
                foreach (var buff in unit.Buffs)
                {
                    GameObject buffObj = Instantiate(buffIconPrefab, buffContainer);
                    var buffText = buffObj.GetComponentInChildren<TextMeshProUGUI>();
                    if (buffText != null)
                    {
                        buffText.text = $"{buff.BuffType}\n{buff.Duration}";
                    }
                }
            }
        }

        private void Update()
        {
            // 每帧更新UI以保持同步
            if (unit != null)
            {
                UpdateUI();
            }
        }
    }
}
