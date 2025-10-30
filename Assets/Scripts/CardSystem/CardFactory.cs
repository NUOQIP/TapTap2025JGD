// CardFactory.cs
using System;
using System.Collections.Generic;
using UnityEngine;
using CardSystem;
using CardCore.CardSystem.Defs;

namespace CardCore.CardSystem
{
    public static class CardFactory
    {
        /// <summary>
        /// 从 ScriptableObject 定义生成运行时 Card，并按定义放置 Spells 与执行路径。
        /// </summary>
        public static Card CreateFromDefinition(CardDefinition def)
        {
            if (def == null) throw new ArgumentNullException(nameof(def));

            // 1) 构建 Card（构造函数里会放置一个 Number Spell，值为 xValue）
            var card = new Card(def.cardId, def.cardName, def.xValue, def.valueLocation);

            // 2) 应用执行路径（过滤非法/不可用格）
            if (def.backpackExec != null && def.backpackExec.Count > 0)
            {
                var sanitized = new List<Vector2Int>();
                foreach (var cell in def.backpackExec)
                {
                    if (card.IsCellUsable(cell.x, cell.y))
                        sanitized.Add(cell);
                    else
                        Debug.LogWarning($"[CardFactory] BackpackExec 无效格({cell.x},{cell.y})，已忽略。");
                }
                if (sanitized.Count > 0)
                    card.BackpackExec = sanitized;
            }

            // 3) 放置其它 Spells（如果直接放置失败，尝试“以该格为覆盖点”的兜底）
            if (def.spells != null)
            {
                foreach (var p in def.spells)
                {
                    if (p == null || p.spell == null) continue;

                    bool placed = card.AppendSpellLocation(
                        p.spell,
                        p.location,
                        p.rotation,
                        p.allowOverwrite,
                        p.replaceExistingNumber
                    );

                    if (!placed)
                    {
                        // 兜底：以 location 作为“需要被覆盖的任意一格”，尝试按 rotation 放置
                        placed = card.TryPlaceSpellCoveringCellWithRotation(p.spell, p.location, p.rotation);
                    }

                    if (!placed)
                    {
                        Debug.LogWarning($"[CardFactory] 放置 Spell 失败：位置={p.location} 旋转={p.rotation}");
                    }
                }
            }

            // 4) 同步一次数值
            card.CurrentValue = card.GetCardValue();
            return card;
        }
    }
}
