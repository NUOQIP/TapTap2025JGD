namespace JGD.Save
{
    /// <summary>
    /// 可保存对象的接口。任何需要存读档的组件都应实现此接口。
    /// </summary>
    public interface ISaveable
    {
        /// <summary>
        /// 将组件的当前状态填充到 SaveData 对象中。
        /// </summary>
        /// <param name="saveData">要填充的数据容器。</param>
        void PopulateSaveData(SaveData saveData);

        /// <summary>
        /// 从 SaveData 对象中读取数据并应用到组件上。
        /// </summary>
        /// <param name="saveData">包含已加载数据的数据容器。</param>
        void LoadFromSaveData(SaveData saveData);
    }
}
