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

            // 监听结束回合事件
            EventManager.StartListening(GameEvents.OnEndTurnPressed, EndTurn);
        }

        public void Update()
        {
            // 状态机驱动，Update中可以留空或处理持续性逻辑
        }

        private void EndTurn()
        {
            _stateMachine.ChangeState(new EnemyTurnState(_stateMachine));
        }

        public void Exit()
        {
            Debug.Log("退出玩家回合状态 (PlayerTurnState)...");
            EventManager.StopListening(GameEvents.OnEndTurnPressed, EndTurn);
            _turnNumber++;
        }
    }
}
