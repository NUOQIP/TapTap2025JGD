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
            int timeDuring = card.GetExecSpellCount();

            if (time < 0 || time >= TimelineLength || time + timeDuring > TimelineLength)
            {
                return false;
            }

            for (int t = time; t < time + timeDuring; t++)
            {
                if (timelineQueue[t] != 0)
                {
                    return false;
                }
            }

            int cardIndex = cardQueue.Count + 1;
            for (int t = time; t < time + timeDuring; t++)
            {
                timelineQueue[t] = cardIndex;
            }

            cardQueue.Add(new CardQueueItem
            {
                Card = card,
                StartTime = time,
                EndTime = time + timeDuring
            });

            return true;
        }

        public bool RemoveFromTimeline(Card card)
        {
            int cardIndexToRemove = -1;
            for (int i = 0; i < cardQueue.Count; i++)
            {
                if (cardQueue[i].Card == card)
                {
                    cardIndexToRemove = i + 1;
                    break;
                }
            }

            if (cardIndexToRemove == -1) return false;

            for (int i = 0; i < timelineQueue.Length; i++)
            {
                if (timelineQueue[i] == cardIndexToRemove)
                {
                    timelineQueue[i] = 0;
                }
                else if (timelineQueue[i] > cardIndexToRemove)
                {
                    timelineQueue[i]--;
                }
            }

            cardQueue.RemoveAt(cardIndexToRemove - 1);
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
