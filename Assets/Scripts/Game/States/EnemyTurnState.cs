using UnityEngine;
using CardCore.Architecture.StateMachine;

namespace CardCore.Game.States
{
    public class EnemyTurnState : IState
    {
        private readonly GameStateMachine _stateMachine;
        private float _turnTimer;
        private const float TURN_DURATION = 2f; // 敌人回合持续时间

        public EnemyTurnState(GameStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Enter()
        {
            Debug.Log("进入敌人回合状态 (EnemyTurnState)...");
            _turnTimer = 0f;
            // 在这里执行敌人AI逻辑
        }

        public void Update()
        {
            _turnTimer += Time.deltaTime;
            if (_turnTimer >= TURN_DURATION)
            {
                // 敌人回合结束，切换回玩家回合
                _stateMachine.ChangeState(new PlayerTurnState(_stateMachine));
            }
        }

        public void Exit()
        {
            Debug.Log("退出敌人回合状态 (EnemyTurnState)...");
        }
    }
}
