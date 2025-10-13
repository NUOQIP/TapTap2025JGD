using UnityEngine;

namespace JGD.Save
{
    /// <summary>
    /// 存储所有游戏数据的容器类。
    /// 必须标记为 [System.Serializable] 才能被序列化为JSON。
    /// </summary>
    [System.Serializable]
    public class SaveData
    {
        // 未来可以添加更多需要保存的数据，例如：
        // public int score;
        // public float playerHealth;

        public Vector3 playerPosition;
    }
}
