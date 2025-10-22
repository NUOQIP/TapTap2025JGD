namespace CardCore.Core
{
    /// <summary>
    /// 法术类型枚举 - 用于 ScriptableObject 系统
    /// </summary>
    public enum SpellType
    {
        Base,       // 基础法术（有动作）
        Value,      // 数值法术
        Modifier,   // 修改器法术
        Global      // 全局法术（Lua 脚本）
    }

    /// <summary>
    /// 法术动作类型 - 用于 Base 类型法术
    /// </summary>
    public enum SpellAction
    {
        Damage,     // 造成伤害
        Heal,       // 恢复生命
        Shield,     // 增加护盾
        Draw,       // 抽牌
        Discard,    // 弃牌
        Stun,       // 眩晕
        Poison,     // 中毒
        Burn        // 灼烧
    }

    /// <summary>
    /// 修改器操作类型
    /// </summary>
    public enum ModifierOperation
    {
        Add,        // 加法
        Multiply,   // 乘法
        Set,        // 设置
        Max,        // 取最大值
        Min         // 取最小值
    }

    /// <summary>
    /// 方向枚举 - 用于修改器的影响范围
    /// </summary>
    public enum Direction
    {
        None,       // 无方向
        Up,         // 上
        Down,       // 下
        Left,       // 左
        Right,      // 右
        All         // 所有方向
    }
}
