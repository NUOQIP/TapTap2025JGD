using UnityEngine;
using JGD.Config; // 引入Config命名空间

namespace JGD.Camera
{
    /// <summary>
    /// 摄像机控制器，负责平滑跟随目标并可选择性地限制在边界内。
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("配置")]
        [Tooltip("摄像机的配置数据资产")]
        public CameraConfig cameraConfig;

        [Header("目标与边界")]
        [Tooltip("摄像机需要跟随的目标（通常是玩家）")]
        public Transform target;
        
        [Tooltip("是否启用摄像机边界限制")]
        public bool useBounds = false;

        [Tooltip("摄像机可以移动的最小坐标")]
        public Vector2 minPosition;
        [Tooltip("摄像机可以移动的最大坐标")]
        public Vector2 maxPosition;

        // 摄像机相对于目标的初始偏移量
        private Vector3 _offset;

        void Start()
        {
            if (target != null)
            {
                // 在游戏开始时计算初始偏移量
                _offset = transform.position - target.position;
            }
        }

        // 使用 LateUpdate 是为了确保摄像机在所有其他对象（如玩家）完成其 Update 之后再移动
        void LateUpdate()
        {
            if (target == null || cameraConfig == null)
            {
                if(target == null) Debug.LogWarning("CameraController 的目标未设置！");
                if(cameraConfig == null) Debug.LogError("CameraConfig 未在 CameraController 中设置！");
                return;
            }

            // 计算摄像机的目标位置
            Vector3 targetCamPos = target.position + _offset;
            // 使用 Lerp（线性插值）平滑地移动摄像机到目标位置
            Vector3 smoothedPos = Vector3.Lerp(transform.position, targetCamPos, cameraConfig.smoothing * Time.deltaTime);
            
            // 如果启用了边界限制，则将摄像机位置钳制在定义的范围内
            if (useBounds)
            {
                smoothedPos.x = Mathf.Clamp(smoothedPos.x, minPosition.x, maxPosition.x);
                smoothedPos.y = Mathf.Clamp(smoothedPos.y, minPosition.y, maxPosition.y);
            }

            transform.position = smoothedPos;
        }
    }
}
