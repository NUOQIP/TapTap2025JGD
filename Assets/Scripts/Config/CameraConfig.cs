using UnityEngine;

namespace JGD.Config
{
    /// <summary>
    /// 摄像机的配置数据。
    /// </summary>
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "JGD/Config/Camera Config", order = 2)]
    public class CameraConfig : ScriptableObject
    {
        [Header("跟随")]
        [Tooltip("摄像机跟随目标的平滑度。值越小越平滑，但延迟感越强。")]
        [Range(1f, 10f)]
        public float smoothing = 5f;
    }
}
