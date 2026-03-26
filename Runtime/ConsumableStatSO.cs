using System.Collections.Generic;
using UnityEngine;

namespace StatsSystem
{
    [CreateAssetMenu(fileName = "New Consumable Stat Definition", menuName = "Tools/Stats/New Consumable Stat Definition", order = 1)]
    public class ConsumableStatSO : StatDefinitionSO
    {
        [SerializeField] private StatDefinitionSO maxStat;

        public StatDefinitionSO MaxStat => maxStat;

        public override StatInstance CreateInstance(Dictionary<string, StatInstance> createdStats = null)
        {
            var instance = new StatInstance(this, DefaultValue, MinStatValue, DefaultValue, DefaultValue);
            if (maxStat != null && createdStats != null && createdStats.TryGetValue(maxStat.StatId, out var maxInstance))
            {
                instance.SetCurrent(DefaultValue, maxInstance.CurrentValue);
            }
            else
            {
                instance.SetCurrent(DefaultValue, DefaultValue);
            }
            return instance;
        }

    }
}
