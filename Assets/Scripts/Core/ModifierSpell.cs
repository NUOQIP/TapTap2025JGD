using UnityEngine;
using System.Collections.Generic;
using CardCore.Data;

namespace CardCore.Core
{
    public class ModifierSpell : Spell
    {
        public ModifierOperation operation;
        public List<SpellType> targetTypes;
        public Direction direction;
        public int range;

        public override void Initialize(SpellData data)
        {
            base.Initialize(data);
            this.operation = data.operation;
            this.targetTypes = new List<SpellType>(data.targetTypes);
            this.direction = data.direction;
            this.range = data.range;
        }

        public override SpellResult Execute(SpellContext context)
        {
            return new SpellResult(spellName, $"修饰效果: {operation}, 方向: {direction}");
        }

        public List<Vector2Int> GetAffectedPositions()
        {
            var affected = new List<Vector2Int>();
            if (card == null) return affected;

            Vector2Int currentPos = this.position;

            switch (direction)
            {
                case Direction.Right:
                    for (int i = 1; i <= range; i++) affected.Add(new Vector2Int(currentPos.x, currentPos.y + i));
                    break;
                case Direction.Left:
                    for (int i = 1; i <= range; i++) affected.Add(new Vector2Int(currentPos.x, currentPos.y - i));
                    break;
                case Direction.Up:
                    for (int i = 1; i <= range; i++) affected.Add(new Vector2Int(currentPos.x - i, currentPos.y));
                    break;
                case Direction.Down:
                    for (int i = 1; i <= range; i++) affected.Add(new Vector2Int(currentPos.x + i, currentPos.y));
                    break;
                case Direction.Adjacent:
                    affected.Add(new Vector2Int(currentPos.x - 1, currentPos.y));
                    affected.Add(new Vector2Int(currentPos.x + 1, currentPos.y));
                    affected.Add(new Vector2Int(currentPos.x, currentPos.y - 1));
                    affected.Add(new Vector2Int(currentPos.x, currentPos.y + 1));
                    break;
                case Direction.All:
                    // 全局效果需要CardManager或更高级别的管理器支持
                    break;
            }
            return affected;
        }

        public int ApplyModifier(int value)
        {
            // 这里的修饰数值是硬编码的，可以改为从SpellData读取
            switch (operation)
            {
                case ModifierOperation.Add:
                    return value + 1; 
                case ModifierOperation.Subtract:
                    return value - 1;
                case ModifierOperation.Multiply:
                    return value * 2;
                case ModifierOperation.Divide:
                    return value / 2;
                default:
                    return value;
            }
        }
    }
}
