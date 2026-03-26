using System.Collections.Generic;
using UnityEngine;

namespace StatsSystem
{
    public class StatInstance
    {
        public StatDefinitionSO Definition { get; }
        public int CurrentValue { get; private set; }
        public int BaseValue { get; private set; }

        private List<IStatModifier> modifiers = new();

        private int minValue;
        private int maxLevelValue;
        private int maxModifiedValue;

        public StatInstance(StatDefinitionSO definition, int baseValue, int minValue, int maxLevelValue, int maxModifiedValue)
        {
            Definition = definition;
            BaseValue = Mathf.Clamp(baseValue, minValue, maxLevelValue);
            CurrentValue = BaseValue;
            this.minValue = minValue;
            this.maxLevelValue = maxLevelValue;
            this.maxModifiedValue = maxModifiedValue;
        }

        public void SetBase(int value)
        {
            BaseValue = Mathf.Clamp(value, minValue, maxLevelValue);
            Recalculate();
        }

        public void IncreaseBase(int amount)
        {
            SetBase(BaseValue + amount);
        }

        public void DecreaseBase(int amount)
        {
            SetBase(BaseValue - amount);
        }

        public void SetCurrent(int value, int? max = null)
        {
            CurrentValue = Mathf.Clamp(value, minValue, max ?? maxLevelValue);
        }

        public void IncreaseCurrent(int amount, int? max = null)
        {
            SetCurrent(CurrentValue + amount, max);
        }

        public void DecreaseCurrent(int amount)
        {
            SetCurrent(CurrentValue - amount);
        }

        public void ApplyModifier(IStatModifier modifier)
        {
            modifiers.Add(modifier);
            Recalculate();
        }

        public void RemoveModifier(IStatModifier modifier)
        {
            modifiers.Remove(modifier);
            Recalculate();
        }

        private void Recalculate()
        {
            int value = BaseValue;
            foreach (var mod in modifiers)
            {
                value = Mathf.RoundToInt(mod.Modify(value));
            }
            CurrentValue = Mathf.Clamp(value, minValue, maxModifiedValue);
        }
    }
}
