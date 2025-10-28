using System;
using System.Collections.Generic;
using CardCore.BattleSystem;
using UnityEngine;

namespace BattleSystem
{
    /// <summary>
    /// BUFF工厂，用于通过ID创建BUFF实例
    /// </summary>
    public static class BuffFactory
    {
        private static readonly Dictionary<int, Func<BuffExtended>> buffCreators = new()
        {
            { 40001, () => new CompileBuff() },
            { 40002, () => new SweepBuff() },
            { 40003, () => new AdBuff() },
            { 40004, () => new OverclockBuff() },
            { 40005, () => new TriangleSyncBuff() },
            { 40006, () => new JunkBundleBuff() },
            { 40007, () => new BlueScreenBuff() },
            { 40008, () => new BuzzerBuff() },
            { 40009, () => new NetworkDelayBuff() },
            { 40010, () => new CoolingBuff() },
            { 40011, () => new FirmwareUpdateBuff() },
            { 40012, () => new HardwareDamageBuff() },
            { 40013, () => new ReinforceBuff() },
            { 40014, () => new StandbyModeBuff() },
            { 40015, () => new WorkModeBuff() },
            { 40016, () => new PerformanceModeBuff() },
            { 40017, () => new DataBackupBuff() },
            { 40018, () => new VirusInfectionBuff() },
            { 40019, () => new SystemRestartBuff() }
        };

        /// <summary>
        /// 通过ID创建BUFF
        /// </summary>
        public static BuffExtended CreateBuff(int buffId)
        {
            if (buffCreators.TryGetValue(buffId, out var creator))
            {
                return creator();
            }

            Debug.LogWarning($"[BuffFactory] No buff found for ID: {buffId}");
            return null;
        }

        /// <summary>
        /// 通过ID创建BUFF（带层数）
        /// </summary>
        public static BuffExtended CreateBuff(int buffId, int stacks)
        {
            var buff = CreateBuff(buffId);
            if (buff != null && stacks > 1)
            {
                buff.AddStack(stacks - 1); // 已经有1层了
            }
            return buff;
        }

        /// <summary>
        /// 获取所有可用的BUFF ID
        /// </summary>
        public static IEnumerable<int> GetAllBuffIds()
        {
            return buffCreators.Keys;
        }

        /// <summary>
        /// 检查BUFF ID是否存在
        /// </summary>
        public static bool HasBuff(int buffId)
        {
            return buffCreators.ContainsKey(buffId);
        }
    }
}
