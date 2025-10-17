using System.Collections.Generic;
using UnityEngine;

namespace CardCore.Data
{
    /// <summary>
    /// 词条类型
    /// </summary>
    public enum SpellType
    {
        Base,
        Value,
        Modifier,
        Global
    }

    /// <summary>
    /// 基础词条的动作类型
    /// </summary>
    public enum SpellAction
    {
        Damage,
        Draw,
        Discard
    }

    /// <summary>
    /// 修饰器的运算类型
    /// </summary>
    public enum ModifierOperation
    {
        Add,
        Subtract,
        Multiply,
        Divide
    }

    /// <summary>
    /// 修饰器的作用方向
    /// </summary>
    public enum Direction
    {
        Right,
        Left,
        Up,
        Down,
        Adjacent,
        All
    }

    /// <summary>
    /// 词条执行的上下文环境
    /// </summary>
    public class SpellContext
    {
        public Core.Card Card;
        public Vector2Int Position;
        public int Index;
        public int Value; // 经过收集和修饰后的最终数值
        public object Target;
        public List<Core.Spell> AllSpells;

        public SpellContext(Core.Card card, Vector2Int position, int index)
        {
            this.Card = card;
            this.Position = position;
            this.Index = index;
        }
    }

    /// <summary>
    /// 词条执行后的结果
    /// </summary>
    public class SpellResult
    {
        public string SpellName;
        public string Message;
        public object ResultData;

        public SpellResult(string spellName, string message, object resultData = null)
        {
            SpellName = spellName;
            Message = message;
            ResultData = resultData;
        }

        public override string ToString()
        {
            return $"[{SpellName}] {Message}";
        }
    }
}
