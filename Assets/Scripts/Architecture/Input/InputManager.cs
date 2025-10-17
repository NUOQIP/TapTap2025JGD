using UnityEngine;
using CardCore.Architecture.Events;

namespace CardCore.Architecture.Input
{
    public class InputManager : MonoBehaviour
    {
        void Update()
        {
            // 背包开关
            if (UnityEngine.Input.GetKeyDown(KeyCode.I) || UnityEngine.Input.GetKeyDown(KeyCode.B))
            {
                EventManager.TriggerEvent("OnInventoryTogglePressed");
            }

            // 地图开关
            if (UnityEngine.Input.GetKeyDown(KeyCode.M))
            {
                EventManager.TriggerEvent("OnMapTogglePressed");
            }

            // 结束回合 (示例)
            if (UnityEngine.Input.GetKeyDown(KeyCode.Space))
            {
                EventManager.TriggerEvent("OnEndTurnPressed");
            }
        }
    }
}
