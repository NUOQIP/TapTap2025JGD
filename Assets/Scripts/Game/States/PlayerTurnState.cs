using UnityEngine;
using CardCore.Architecture.StateMachine;
using CardCore.Architecture.Events;

namespace CardCore.Game.States
{
    public class PlayerTurnState : IState
    {
        private readonly GameStateMachine _stateMachine;
        private int _turnNumber = 1;

        public PlayerTurnState(GameStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Enter()
        {
            Debug.Log($"进入玩家回合状态 (PlayerTurnState) - 回合: {_turnNumber}");

            // 触发玩家回合开始事件
            var eventData = new GameEvents.PlayerTurnStarted { TurnNumber = _turnNumber };
            EventManager.TriggerEvent("OnPlayerTurnStarted", eventData);

            // 在这里可以给予玩家手牌，恢复法力值等
        }

        public void Update()
        {
            // 等待玩家操作，例如出牌
            // 假设玩家点击了“结束回合”按钮
            if (Input.GetKeyDown(KeyCode.Space)) // 用空格键模拟结束回合
            {
                _stateMachine.ChangeState(new EnemyTurnState(_stateMachine));
            }
        }

        public void Exit()
        {
            Debug.Log("退出玩家回合状态 (PlayerTurnState)...");
            _turnNumber++;
        }
    }
}
