using CardCore.CardSystem;
using CardCore.Inventory;
using System.Collections.Generic;
using System;
using CardSystem;

namespace CardCore.Shop
{
    public class ShopSpellItem
    {
        public Spell Spell;
        public int Quantity;
    }


    public class ShopCardItem
    {
        public Card Card;
        public int Price;
        public bool CanAfford;
    }


    public class ShopSpellItemDisplay
    {
        public Spell Spell;
        public int Quantity;
        public int Price;
        public bool CanAfford;
    }


    public class ShopSystem
    {

        public List<Card> ShopCards { get; private set; }           // 出售的卡牌（4张）
        public List<ShopSpellItem> ShopSpells { get; private set; } // 出售的词条（10组）

        private int baseCardPrice = 50;    // 卡牌基础价格
        private int baseSpellPrice = 20;   // 词条基础价格


        public int PlayerGold { get; private set; }


        public event Action<int> OnGoldChanged;          // 金币变化
        public event Action<string> OnPurchaseSuccess;   // 购买成功
        public event Action<string> OnPurchaseFailed;    // 购买失败（钱不够）


        public ShopSystem(int startingGold = 100)
        {
            PlayerGold = startingGold;
            RefreshShop();
        }

        //刷新商店内容
        public void RefreshShop()
        {
            ShopCards = GenerateShopCards(4);
            ShopSpells = GenerateShopSpells(10);
        }


        public bool BuyCard(int shopIndex, PlayerInventory inventory)
        {
            if (shopIndex < 0 || shopIndex >= ShopCards.Count)
                return false;

            var card = ShopCards[shopIndex];
            int price = CalculateCardPrice(card);

            if (PlayerGold < price)
            {
                OnPurchaseFailed?.Invoke($"你没有足够的钱钱......");
                return false;
            }

            // 扣除金币
            PlayerGold -= price;
            OnGoldChanged?.Invoke(PlayerGold);

            // 添加到背包
            inventory.AddCard(card);
            ShopCards.RemoveAt(shopIndex);

            OnPurchaseSuccess?.Invoke($"成功购买：{card.CardName}");
            return true;
        }


        public bool BuySpell(int shopIndex, PlayerInventory inventory)
        {
            if (shopIndex < 0 || shopIndex >= ShopSpells.Count)
                return false;

            var spellItem = ShopSpells[shopIndex];
            int price = CalculateSpellPrice(spellItem.Spell);

            if (PlayerGold < price)
            {
                OnPurchaseFailed?.Invoke($"你没有足够的钱钱......");
                return false;
            }

            if (spellItem.Quantity <= 0)
            {
                OnPurchaseFailed?.Invoke("该词条已售罄！");
                return false;
            }

            // 扣除金币
            PlayerGold -= price;
            OnGoldChanged?.Invoke(PlayerGold);

            // 添加到背包
            inventory.AddSpell(spellItem.Spell);

            // 减少商店库存
            spellItem.Quantity--;
            if (spellItem.Quantity <= 0)
            {
                ShopSpells.RemoveAt(shopIndex);
            }

            OnPurchaseSuccess?.Invoke($"购买词条：{spellItem.Spell.Name}");
            return true;
        }


        public bool SellCard(Card card, PlayerInventory inventory)
        {
            if (!inventory.HasCard(card))
                return false;

            int sellPrice = CalculateCardSellPrice(card);

            // 从背包移除
            inventory.RemoveCard(card);

            // 获得金币
            PlayerGold += sellPrice;
            OnGoldChanged?.Invoke(PlayerGold);

            OnPurchaseSuccess?.Invoke($"卖出卡牌：{card.CardName}，获得 {sellPrice} 金币");
            return true;
        }


        public bool SellSpell(Spell spell, PlayerInventory inventory)
        {
            if (!inventory.HasSpell(spell))
                return false;

            int sellPrice = CalculateSpellSellPrice(spell);

            // 从背包移除
            inventory.RemoveSpell(spell);

            // 获得金币
            PlayerGold += sellPrice;
            OnGoldChanged?.Invoke(PlayerGold);

            OnPurchaseSuccess?.Invoke($"卖出词条：{spell.Name}，获得 {sellPrice} 金币");
            return true;
        }


        public List<ShopCardItem> GetShopCardItems()
        {
            var items = new List<ShopCardItem>();
            foreach (var card in ShopCards)
            {
                items.Add(new ShopCardItem
                {
                    Card = card,
                    Price = CalculateCardPrice(card),
                    CanAfford = PlayerGold >= CalculateCardPrice(card)
                });
            }
            return items;
        }

        public List<ShopSpellItemDisplay> GetShopSpellItems()
        {
            var items = new List<ShopSpellItemDisplay>();
            foreach (var spellItem in ShopSpells)
            {
                int price = CalculateSpellPrice(spellItem.Spell);
                items.Add(new ShopSpellItemDisplay
                {
                    Spell = spellItem.Spell,
                    Quantity = spellItem.Quantity,
                    Price = price,
                    CanAfford = PlayerGold >= price
                });
            }
            return items;
        }

        // ========== 内部辅助方法 ==========
        private List<Card> GenerateShopCards(int count)
        {
            var cards = new List<Card>();
            var generator = new CardGenerator();

            for (int i = 0; i < count; i++)
            {
                var card = generator.GenerateCard(1000 + i, "ShopCard_");
                cards.Add(card);
            }

            return cards;
        }

        private List<ShopSpellItem> GenerateShopSpells(int count)
        {
            var spells = new List<ShopSpellItem>();
            int[] availableIds = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; // 可出售的词条ID

            for (int i = 0; i < count; i++)
            {
                int spellId = availableIds[UnityEngine.Random.Range(0, availableIds.Length)];
                var spell = new Spell(spellId);
                int quantity = UnityEngine.Random.Range(1, 6); // 随机1-5个

                spells.Add(new ShopSpellItem
                {
                    Spell = spell,
                    Quantity = quantity
                });
            }

            return spells;
        }

        private int CalculateCardPrice(Card card)
        {
            // 根据卡牌数值和词条数量计算价格
            int basePrice = baseCardPrice;
            int valueBonus = card.CurrentValue * 2;
            int spellBonus = card.GetExecSpellList().Count * 10;

            return basePrice + valueBonus + spellBonus;
        }

        private int CalculateCardSellPrice(Card card)
        {
            return CalculateCardPrice(card) / 2; // 卖出价为购买价的一半
        }

        private int CalculateSpellPrice(Spell spell)
        {
            int basePrice = baseSpellPrice;
            int rarityMultiplier = spell.Rare + 1; // 稀有度越高价格越高

            return basePrice * rarityMultiplier;
        }

        private int CalculateSpellSellPrice(Spell spell)
        {
            return CalculateSpellPrice(spell) / 2;
        }
    }
}

    

