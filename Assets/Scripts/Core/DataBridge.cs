using UnityEngine;
using CardCore.BattleSystem;
using CardCore.CardSystem;
using CardCore.Data;
using CardCore.Core;
using System.Collections.Generic;
using System.Linq;

namespace CardCore.Integration
{
    /// <summary>
    /// 桥接类 - 将 ScriptableObject 数据转换为核心系统使用的运行时数据
    /// </summary>
    public static class DataBridge
    {
        /// <summary>
        /// 将 ScriptableObject SpellData 转换为运行时 Spell
        /// </summary>
        public static Spell ConvertToRuntimeSpell(SpellData scriptableData)
        {
            // 映射 SpellType
            CardSystem.SpellType runtimeType = scriptableData.spellType switch
            {
                Core.SpellType.Value => CardSystem.SpellType.Number,
                Core.SpellType.Base => MapSpellActionToType(scriptableData.action),
                _ => CardSystem.SpellType.Damage
            };

            // 映射 SpellShape
            CardSystem.SpellShape runtimeShape = MapShapeToEnum(scriptableData.shape);

            // 创建运行时 Spell
            var spell = new Spell(
                id: -1, // ScriptableObject 使用字符串 ID，这里使用 -1 表示来自 SO
                name: scriptableData.spellName,
                type: runtimeType,
                shape: runtimeShape,
                value: scriptableData.value,
                rare: 0,
                desc: scriptableData.description,
                trigger: true
            );

            return spell;
        }

        /// <summary>
        /// 将 SpellAction 映射到运行时 SpellType
        /// </summary>
        private static CardSystem.SpellType MapSpellActionToType(SpellAction action)
        {
            return action switch
            {
                SpellAction.Damage => CardSystem.SpellType.Damage,
                SpellAction.Heal => CardSystem.SpellType.Buff,
                SpellAction.Shield => CardSystem.SpellType.Buff,
                SpellAction.Draw => CardSystem.SpellType.Draw,
                SpellAction.Discard => CardSystem.SpellType.Discard,
                _ => CardSystem.SpellType.Special
            };
        }

        /// <summary>
        /// 将坐标列表映射到 SpellShape 枚举
        /// </summary>
        private static CardSystem.SpellShape MapShapeToEnum(List<Vector2Int> shape)
        {
            if (shape == null || shape.Count == 0)
                return CardSystem.SpellShape.SmallRect;

            int count = shape.Count;
            return count switch
            {
                1 => CardSystem.SpellShape.SmallRect,
                2 => CardSystem.SpellShape.Line2,
                3 => CardSystem.SpellShape.Line3,
                4 => DetermineComplexShape(shape),
                _ => CardSystem.SpellShape.LargeRect
            };
        }

        /// <summary>
        /// 判断复杂形状（L、T、Z 等）
        /// </summary>
        private static CardSystem.SpellShape DetermineComplexShape(List<Vector2Int> shape)
        {
            // 简化逻辑：根据形状特征判断
            if (shape.Count == 4)
            {
                // 判断是否是正方形
                var minX = shape.Min(p => p.x);
                var maxX = shape.Max(p => p.x);
                var minY = shape.Min(p => p.y);
                var maxY = shape.Max(p => p.y);

                if (maxX - minX == 1 && maxY - minY == 1)
                    return CardSystem.SpellShape.MediumRect;

                // 判断是否是直线
                if (shape.All(p => p.x == shape[0].x) || shape.All(p => p.y == shape[0].y))
                    return CardSystem.SpellShape.Line4;

                // 默认返回 L 形
                return CardSystem.SpellShape.LShape;
            }

            return CardSystem.SpellShape.SmallRect;
        }

        /// <summary>
        /// 从 CardStyleData 创建卡牌
        /// </summary>
        public static Card CreateCardFromStyle(CardStyleData styleData, int cardId, string cardName)
        {
            // 创建基础卡牌（默认数值为 5）
            var card = new Card(cardId, cardName, 5);

            // 设置执行路径
            if (styleData.sequence != null && styleData.sequence.Count > 0)
            {
                card.BackpackExec = styleData.sequence;
            }

            return card;
        }

        /// <summary>
        /// 创建预配置的测试卡牌
        /// </summary>
        public static Card CreateTestCard(int id, string name, int value)
        {
            var card = new Card(id, name, value);

            // 添加一个伤害法术
            var damageSpell = new Spell(1); // 从 JSON 加载 ID=1 的法术
            card.AppendSpellLocation(damageSpell, new Vector2Int(2, 1), 0);

            return card;
        }
    }

    /// <summary>
    /// 游戏管理器辅助类 - 连接各个系统
    /// </summary>
    public class GameSystemManager
    {
        public BattleSystem.BattleSystem BattleSystem { get; private set; }
        public CardSystem.CardSystem PlayerCardSystem { get; private set; }
        public CardSystem.CardSystem EnemyCardSystem { get; private set; }

        private static GameSystemManager instance;
        public static GameSystemManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new GameSystemManager();
                return instance;
            }
        }

        private GameSystemManager() { }

        /// <summary>
        /// 初始化战斗系统
        /// </summary>
        public void InitializeBattle(string playerName, int playerHp, string enemyName, int enemyHp)
        {
            var player = new Unit(playerName, playerHp);
            var enemy = new Unit(enemyName, enemyHp);

            BattleSystem = new BattleSystem.BattleSystem(player, enemy);
            PlayerCardSystem = new CardSystem.CardSystem();
            EnemyCardSystem = new CardSystem.CardSystem();

            Debug.Log($"Battle initialized: {playerName} vs {enemyName}");
        }

        /// <summary>
        /// 清理战斗系统
        /// </summary>
        public void CleanupBattle()
        {
            BattleSystem = null;
            PlayerCardSystem = null;
            EnemyCardSystem = null;
        }
    }
}
