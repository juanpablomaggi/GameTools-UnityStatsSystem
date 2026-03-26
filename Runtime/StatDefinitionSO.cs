using System.Collections.Generic;
using UnityEngine;

namespace StatsSystem
{ 
    public abstract class StatDefinitionSO : ScriptableObject
    {
        [SerializeField] private string statId;
        [SerializeField] private string statName;
        [SerializeField] private string statDescription;

        [SerializeField] private int minValue = 0;

        [SerializeField] private int defaultValue;

        public string StatId => statId;
        public string StatName => statName;
        public string StatDescription => statDescription;
        public int MinStatValue => minValue;
        public int DefaultValue => defaultValue;

        public abstract StatInstance CreateInstance(Dictionary<string, StatInstance> context = null);
    }
}
