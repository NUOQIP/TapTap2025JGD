using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CardCore.BattleSystem
{
    public class Buff
    {
        public string Name { get; private set; }
        public string BuffType { get; private set; } // Consider using an enum for this
        public float Value { get; private set; }
        public int Duration { get; private set; } // -1 for permanent

        public Buff(string name, string buffType, float value, int duration = -1)
        {
            Name = name;
            BuffType = buffType;
            Value = value;
            Duration = duration;
        }

        /// <summary>
        /// Updates the buff's state, typically called once per turn.
        /// </summary>
        public void Update()
        {
            if (Duration > 0)
            {
                Duration--;
            }
        }

        /// <summary>
        /// Checks if the buff has expired.
        /// </summary>
        public bool IsExpired()
        {
            return Duration == 0;
        }

        public override string ToString()
        {
            if (Duration == -1)
            {
                return $"{Name}({BuffType}:{Value})[Permanent]";
            }
            return $"{Name}({BuffType}:{Value})[{Duration} turns left]";
        }
    }
}
