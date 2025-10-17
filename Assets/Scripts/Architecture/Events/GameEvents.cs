using CardCore.Core;
using System.Collections.Generic;

namespace CardCore.Architecture.Events
{
    /// <summary>
    /// 存放所有游戏事件的定义和相关数据结构
    /// </summary>
    public static class GameEvents
    {
        // 示例事件：当卡牌执行完毕时触发
        public struct CardExecuted
        {
            public Card Card;
            public List<Data.SpellResult> Results;
        }

        // 示例事件：当玩家回合开始时触发
        public struct PlayerTurnStarted
        {
            public int TurnNumber;
        }
    }
}
