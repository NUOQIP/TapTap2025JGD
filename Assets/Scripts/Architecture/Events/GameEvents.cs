using CardCore.Core;
using System.Collections.Generic;

namespace CardCore.Architecture.Events
{
    /// <summary>
    /// 存放所有游戏事件的定义和相关数据结构
    /// </summary>
    public static class GameEvents
    {
        // Gameplay Events
        public struct CardExecuted
        {
            public Card Card;
            public List<Data.SpellResult> Results;
        }

        // State Machine Events
        public struct PlayerTurnStarted
        {
            public int TurnNumber;
        }

        // Input Events
        public const string OnInventoryTogglePressed = "OnInventoryTogglePressed";
        public const string OnMapTogglePressed = "OnMapTogglePressed";
        public const string OnEndTurnPressed = "OnEndTurnPressed";
    }
}
