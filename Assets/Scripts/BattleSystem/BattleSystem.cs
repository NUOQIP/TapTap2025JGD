using System;
using System.Collections.Generic;
using UnityEngine;
using CardCore.CardSystem;

namespace CardCore.BattleSystem
{
    public enum BattleState
    {
        NotStarted,
        InProgress,
        PlayerWin,
        PlayerLose,
        Draw
    }

    public class BattleSystem
    {
        public Unit Player { get; private set; }
        public Unit Enemy { get; private set; }
        public BattleState State { get; private set; }
        public int CurrentTurn { get; private set; }
        public int MaxTurns { get; set; }
        public int TimelineLength { get; set; }
        
        // 双时间轴：玩家和敌人各一条，共享当前时间
        public Timeline PlayerTimeline { get; private set; }
        public Timeline EnemyTimeline { get; private set; }
        
        // 保持向后兼容
        [System.Obsolete("Use PlayerTimeline or EnemyTimeline instead")]
        public Timeline CurrentTimeline => PlayerTimeline;
        
        public List<string> BattleLog { get; private set; } = new List<string>();
        public event Action<BattleState> OnBattleEnd;
        public bool IsGameOver => State != BattleState.InProgress && State != BattleState.NotStarted;
        public int Round { get; private set; } = 1;

        public BattleSystem(Unit player, Unit enemy, int timelineLength = 10, int maxTurns = 99)
        {
            Player = player;
            Enemy = enemy;
            State = BattleState.NotStarted;
            TimelineLength = timelineLength;
            MaxTurns = maxTurns;
            
            // 立即初始化Timeline，避免其他组件获取时为null
            PlayerTimeline = new Timeline(TimelineLength, enemy);
            EnemyTimeline = new Timeline(TimelineLength, player);
        }

        [System.Obsolete("Use PlayerTimeline or EnemyTimeline instead")]
        public Timeline GetTimeline() => PlayerTimeline;

        public void StartBattle()
        {
            State = BattleState.InProgress;
            CurrentTurn = 1;
            BattleLog.Clear();
            LogMessage("=== Battle Started ===");
            LogMessage($"Player: {Player.Name} (HP: {Player.Hp}/{Player.MaxHp})");
            LogMessage($"Enemy: {Enemy.Name} (HP: {Enemy.Hp}/{Enemy.MaxHp})");
            StartTurn();
        }

        private void EndBattle(BattleState result)
        {
            State = result;
            string message = result switch
            {
                BattleState.PlayerWin => "\n=== Victory! ===",
                BattleState.PlayerLose => "\n=== Defeat! ===",
                BattleState.Draw => "\n=== Draw! ===",
                _ => ""
            };
            LogMessage(message);
            LogMessage($"Total Turns: {CurrentTurn}");
            OnBattleEnd?.Invoke(result);
        }

        private void CheckBattleEnd()
        {
            if (!Player.IsAlive() && !Enemy.IsAlive()) EndBattle(BattleState.Draw);
            else if (!Player.IsAlive()) EndBattle(BattleState.PlayerLose);
            else if (!Enemy.IsAlive()) EndBattle(BattleState.PlayerWin);
            else if (CurrentTurn > MaxTurns)
            {
                LogMessage($"Max turns ({MaxTurns}) reached. Battle ends in a draw.");
                EndBattle(BattleState.Draw);
            }
        }

        private void StartTurn()
        {
            LogMessage($"\n--- Turn {CurrentTurn} Start ---");
            ResetTimeline();
            
            // Trigger turn start events if any
            Player.ApplyBuffs(BuffTrigger.TurnStart);
            Enemy.ApplyBuffs(BuffTrigger.TurnStart);
            Player.UpdateBuffs();
            Enemy.UpdateBuffs();
            
            LogMessage($"Player Status: HP {Player.Hp}/{Player.MaxHp}, Shield {Player.Shield}");
            LogMessage($"Enemy Status: HP {Enemy.Hp}/{Enemy.MaxHp}, Shield {Enemy.Shield}");
        }

        public void EndTurn()
        {
            LogMessage($"--- Turn {CurrentTurn} End ---");
            
            // Trigger turn end events if any
            Player.ApplyBuffs(BuffTrigger.TurnEnd);
            Enemy.ApplyBuffs(BuffTrigger.TurnEnd);

            CheckBattleEnd();
            if (State == BattleState.InProgress)
            {
                NextTurn();
            }
        }

        private void NextTurn()
        {
            CurrentTurn++;
            Round++;
            StartTurn();
        }

        public bool PlaceCard(string actorName, Card card, int time, bool isPlayer = true)
        {
            Timeline targetTimeline = isPlayer ? PlayerTimeline : EnemyTimeline;
            
            if (targetTimeline == null)
            {
                LogMessage("Error: Timeline not initialized.");
                return false;
            }
            
            bool success = targetTimeline.AddCardToTimeline(card, time);
            if (success)
            {
                LogMessage($"{actorName} placed card [{card.CardName}] at time {time}");
            }
            else
            {
                LogMessage($"{actorName} failed to place card [{card.CardName}] at time {time}");
            }
            return success;
        }

        public bool PlayerAction(Card card, int time) => PlaceCard("Player", card, time, true);
        public bool EnemyAction(Card card, int time) => PlaceCard("Enemy", card, time, false);

        /// <summary>
        /// 从时间轴移除卡牌
        /// </summary>
        public bool RemoveCardFromTimeline(int timeSlot, bool isPlayer)
        {
            Timeline targetTimeline = isPlayer ? PlayerTimeline : EnemyTimeline;
            
            if (targetTimeline == null)
            {
                LogMessage("Error: Timeline not initialized.");
                return false;
            }

            // 查找该时间槽的卡牌并移除
            var cardToRemove = targetTimeline.GetCardAtTime(timeSlot);
            if (cardToRemove != null)
            {
                bool success = targetTimeline.RemoveFromTimeline(cardToRemove);
                if (success)
                {
                    string actorName = isPlayer ? "Player" : "Enemy";
                    LogMessage($"{actorName} removed card [{cardToRemove.CardName}] from time {timeSlot}");
                }
                return success;
            }
            return false;
        }

        private void ResetTimeline()
        {
            PlayerTimeline = new Timeline(TimelineLength, Enemy); // 玩家的时间轴，目标是敌人
            EnemyTimeline = new Timeline(TimelineLength, Player); // 敌人的时间轴，目标是玩家
            LogMessage($"Timelines reset (Length: {TimelineLength})");
        }

        public void ExecuteTimeline()
        {
            if (PlayerTimeline == null || EnemyTimeline == null)
            {
                LogMessage("Error: Timelines not initialized.");
                return;
            }
            
            LogMessage("\n>> Executing Timelines <<");
            
            // 双时间轴共享当前时间，同步执行
            int maxTime = TimelineLength;
            for (int time = 0; time < maxTime; time++)
            {
                LogMessage($"\n-- Time {time} --");
                
                // 玩家时间轴执行
                PlayerTimeline.ExecuteTimeline(Enemy);
                
                // 敌人时间轴执行
                EnemyTimeline.ExecuteTimeline(Player);
                
                // 推进时间
                PlayerTimeline.AdvanceTimeline(Enemy);
                EnemyTimeline.AdvanceTimeline(Player);
            }
            
            LogMessage("\n>> Timeline Execution Finished <<");
            EndTurn();
        }

        private void LogMessage(string message)
        {
            BattleLog.Add(message);
            Debug.Log(message);
        }
    }
}
