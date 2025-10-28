using UnityEngine;
using System.Collections.Generic;
using CardCore.CardSystem;

namespace CardCore.BattleSystem
{
    public class Timeline
    {
        public int TimelineLength { get; private set; }
        private int[] timelineQueue;
        private List<CardQueueItem> cardQueue;
        public int CurrentTime { get; private set; }
        public Unit Target { get; set; }

        public class CardQueueItem
        {
            public Card Card;
            public int StartTime;
            public int EndTime;
        }

        public Timeline(int timelineLength = 10, Unit target = null)
        {
            TimelineLength = timelineLength;
            timelineQueue = new int[timelineLength];
            cardQueue = new List<CardQueueItem>();
            CurrentTime = 0;
            Target = target;
        }

        public bool AddCardToTimeline(Card card, int time)
        {
            if (card == null)
            {
                Debug.LogError("[Timeline]  尝试添加空卡牌！");
                return false;
            }
            
            int timeDuring = card.GetExecSpellCount();
            
            //  如果卡牌没有触发类法术，至少占用1个时间槽
            if (timeDuring <= 0)
            {
                Debug.LogWarning($"[Timeline] 卡牌 {card.CardName} 没有触发类法术（GetExecSpellCount={timeDuring}），设置为占用1个时间槽");
                timeDuring = 1;
            }
            
            // 检查【乱码】BUFF：随机化运算时间
            if (card.Owner != null && card.Owner.HasBuffById(40008))
            {
                int originalTime = time;
                time = UnityEngine.Random.Range(0, TimelineLength - timeDuring);
                Debug.Log($"[Timeline] 【乱码】BUFF生效：卡牌 {card.CardName} 运算时间从 {originalTime} 随机化为 {time}");
            }
            
            Debug.Log($"[Timeline]  尝试添加卡牌: {card.CardName} (ID: {card.CardId})");
            Debug.Log($"[Timeline]   - 起始时间: {time}");
            Debug.Log($"[Timeline]   - 持续时间: {timeDuring}");
            Debug.Log($"[Timeline]   - 结束时间: {time + timeDuring}");
            Debug.Log($"[Timeline]   - 当前队列: {cardQueue.Count} 张卡牌");

            // 显示当前时间轴状态
            System.Text.StringBuilder timelineState = new System.Text.StringBuilder("[Timeline] 当前时间轴: [");
            for (int i = 0; i < TimelineLength; i++)
            {
                timelineState.Append(timelineQueue[i]);
                if (i < TimelineLength - 1) timelineState.Append(",");
            }
            timelineState.Append("]");
            Debug.Log(timelineState.ToString());

            // 检查时间范围
            if (time < 0 || time >= TimelineLength || time + timeDuring > TimelineLength)
            {
                Debug.LogWarning($"[Timeline] 时间范围无效: time={time}, timeDuring={timeDuring}, TimelineLength={TimelineLength}");
                return false;
            }

            // 检查时间槽是否被占用
            for (int t = time; t < time + timeDuring; t++)
            {
                if (timelineQueue[t] != 0)
                {
                    Debug.LogWarning($"[Timeline] 时间槽 {t} 已被占用（cardIndex={timelineQueue[t]}）");
                    
                    // 🔍 显示是哪张卡牌占用了这个槽位
                    int occupyingCardIndex = timelineQueue[t] - 1;
                    if (occupyingCardIndex >= 0 && occupyingCardIndex < cardQueue.Count)
                    {
                        var occupyingCard = cardQueue[occupyingCardIndex];
                        Debug.LogWarning($"[Timeline]     占用者: {occupyingCard.Card.CardName} (时间范围: {occupyingCard.StartTime}-{occupyingCard.EndTime})");
                    }
                    
                    return false;
                }
            }

            // 添加到队列
            int cardIndex = cardQueue.Count + 1;
            for (int t = time; t < time + timeDuring; t++)
            {
                timelineQueue[t] = cardIndex;
                Debug.Log($"[Timeline]   - 标记时间槽 {t} = {cardIndex}");
            }

            cardQueue.Add(new CardQueueItem
            {
                Card = card,
                StartTime = time,
                EndTime = time + timeDuring
            });

            Debug.Log($"[Timeline] 成功添加卡牌到时间轴，cardIndex={cardIndex}，当前队列大小={cardQueue.Count}");
            return true;
        }

        public bool RemoveFromTimeline(Card card)
        {
            if (card == null)
            {
                Debug.LogError("[Timeline] 尝试移除空卡牌！");
                return false;
            }
            
            Debug.Log($"[Timeline] 尝试移除卡牌: {card.CardName} (ID: {card.CardId})");
            Debug.Log($"[Timeline] 当前队列中有 {cardQueue.Count} 张卡牌");
            
            int cardIndexToRemove = -1;
            for (int i = 0; i < cardQueue.Count; i++)
            {
                var queuedCard = cardQueue[i].Card;
                Debug.Log($"[Timeline]   - 槽位 {i}: {queuedCard?.CardName ?? "null"} (ID: {queuedCard?.CardId ?? -1})");
                
                // 使用CardId比较，而不是引用比较
                if (queuedCard != null && queuedCard.CardId == card.CardId)
                {
                    cardIndexToRemove = i + 1;
                    Debug.Log($"[Timeline] 找到匹配的卡牌，索引: {cardIndexToRemove}");
                    break;
                }
            }

            if (cardIndexToRemove == -1)
            {
                Debug.LogWarning($"[Timeline] 在时间轴队列中找不到卡牌: {card.CardName} (ID: {card.CardId})");
                return false;
            }

            // 清除时间轴上的引用
            for (int i = 0; i < timelineQueue.Length; i++)
            {
                if (timelineQueue[i] == cardIndexToRemove)
                {
                    timelineQueue[i] = 0;
                    Debug.Log($"[Timeline] 清除时间槽 {i} 的引用");
                }
                else if (timelineQueue[i] > cardIndexToRemove)
                {
                    timelineQueue[i]--;
                }
            }

            cardQueue.RemoveAt(cardIndexToRemove - 1);
            Debug.Log($"[Timeline] 成功从时间轴移除卡牌: {card.CardName}");
            return true;
        }

        public void ClearTimeline()
        {
            timelineQueue = new int[TimelineLength];
            cardQueue.Clear();
            CurrentTime = 0;
        }

        public void ExecuteTimeline(Unit target = null)
        {
            Unit effectiveTarget = target ?? Target;
            foreach (var cardInfo in cardQueue)
            {
                if (CurrentTime == cardInfo.EndTime)
                {
                    cardInfo.Card.ExecSpell(effectiveTarget);
                }
            }
        }

        public int AdvanceTimeline(Unit target = null)
        {
            CurrentTime++;
            ExecuteTimeline(target);
            return CurrentTime;
        }
        
        public List<Card> GetEventsAtTime(int time)
        {
            var events = new List<Card>();
            if (time < 0 || time >= TimelineLength) return events;

            foreach (var cardInfo in cardQueue)
            {
                if (time >= cardInfo.StartTime && time < cardInfo.EndTime)
                {
                    events.Add(cardInfo.Card);
                }
            }
            return events;
        }

        public Card GetCardAtTime(int time)
        {
            if (time < 0 || time >= TimelineLength) return null;

            foreach (var cardInfo in cardQueue)
            {
                if (time >= cardInfo.StartTime && time < cardInfo.EndTime)
                {
                    return cardInfo.Card;
                }
            }
            return null;
        }

        public List<Card> GetEndingCardsAtTime(int time)
        {
            var endingCards = new List<Card>();
            foreach (var cardInfo in cardQueue)
            {
                if (cardInfo.EndTime == time)
                {
                    endingCards.Add(cardInfo.Card);
                }
            }
            return endingCards;
        }
    }
}
