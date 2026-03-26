using UnityEngine;

namespace StatsSystem
{
    public class PercentageModifier : IStatModifier
    {
        private int percentage;
        public PercentageModifier(int percentage)
        {
            this.percentage = percentage;
        }
        public int Modify(int baseValue)
        {
            float modified = baseValue * (1 + (percentage / 100f));
            return Mathf.RoundToInt(modified);
        }
    }
}
