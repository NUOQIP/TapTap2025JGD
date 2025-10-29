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
            { 40001, () => new CompileBuff() },              // 编译：下回合开始额外抽X张牌（最多4张）
            { 40002, () => new SweepBuff() },                // 扫盘：造成伤害减少25%
            { 40003, () => new AdBuff() },                   // 广告：受到伤害增加50%
            { 40004, () => new OverclockBuff() },            // 超频：每10层+1伤害（永久）
            { 40005, () => new TriangleSyncBuff() },         // 三角同调：下回合开始加入同调素材
            { 40006, () => new JunkBundleBuff() },           // 清机全家桶：下回合开始加入2张广告弹窗
            { 40007, () => new HackBuff() },                 // 骇入：下回合开始第一个行动块X变为-1
            { 40008, () => new GarbledBuff() },              // 乱码：每张牌运算时间随机化（永久）
            { 40009, () => new FarmWallBuff() },             // 农垒：回合结束护盾不清零（永久）
            { 40010, () => new SurfInspectorBuff() },        // 冲浪检察官：每回合最多使用2张卡牌（永久）
            { 40011, () => new CalmBallBuff() },             // 冷静球：受到伤害减半
            { 40012, () => new RageBallBuff() },             // 愤怒球：造成伤害翻倍，受到伤害翻倍
            { 40013, () => new ThunderBallBuff() },          // 雷电球：回合结束对玩家造成7点伤害
            { 40014, () => new NormalStateBuff() },          // 正常状态：BOSS状态切换判定（永久）
            { 40015, () => new WeakenedStateBuff() },        // 弱化状态：BOSS弱化（永久）
            { 40016, () => new EnhancedStateBuff() },        // 强化状态：BOSS强化（永久）
            { 40017, () => new DataBackupBuff() },           // 数据备份：每回合恢复2点生命值
            { 40018, () => new SecurityGroupBuff() },        // 安全组：获得护盾值*2
            { 40019, () => new FirewallBuff() },             // 防火墙：下回合开始获得X点护盾
            { 40020, () => new VulnerableBuff() },           // 漏洞：受到伤害增加
            { 40021, () => new BreakArmorBuff() },           // 破防：护盾无效（回合开始清空护盾）
            { 40022, () => new EndTurnLose2Buff() },         // 折磨：回合结束失去2点生命
            { 40023, () => new ExtremeOverloadBuff() }       // 极限过载：造成伤害提高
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
