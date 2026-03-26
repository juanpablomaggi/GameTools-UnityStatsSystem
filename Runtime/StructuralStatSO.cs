using System.Collections.Generic;
using UnityEngine;

namespace StatsSystem
{
    [CreateAssetMenu(fileName = "New Structural Stat Definition", menuName = "Tools/Stats/New Structural Stat Definition", order = 1)]
    public class StructuralStatSO : StatDefinitionSO
    {
        [SerializeField] private int maxLevelValue;
        [SerializeField] private int maxModifiedValue;

        public int MaxLevelValue => maxLevelValue;
        public int MaxModifiedValue => maxModifiedValue;

        public override StatInstance CreateInstance(Dictionary<string, StatInstance> context = null)
        {
            return new StatInstance(this, DefaultValue, MinStatValue, MaxLevelValue, MaxModifiedValue);
        }
    }
}
