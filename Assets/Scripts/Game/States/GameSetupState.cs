using UnityEngine;
using CardCore.Architecture.StateMachine;
using CardCore.Architecture.Services;
using CardCore.Architecture.Events;

namespace CardCore.Game.States
{
    public class GameSetupState : IState
    {
        private readonly GameStateMachine _stateMachine;

        public GameSetupState(GameStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Enter()
        {
            Debug.Log("进入游戏设置状态 (GameSetupState)...");
            // 在这里执行所有初始化操作，例如加载数据、准备UI等
            // ...

            Debug.Log("游戏设置完成。");
            // 设置完成后，切换到下一个状态，例如玩家回合
            _stateMachine.ChangeState(new PlayerTurnState(_stateMachine));
        }

        public void Update() { }

        public void Exit()
        {
            Debug.Log("退出游戏设置状态 (GameSetupState)...");
        }
    }
}
