using System.Collections.Generic;
using UnityEngine;

namespace StatsSystem
{
    [CreateAssetMenu(fileName = "New Stat Registry", menuName = "Tools/Stats/New Stat Registry", order = 2)]

    public class StatRegistry : ScriptableObject
    {
        [SerializeField] private List<StatDefinitionSO> statDefinitions = new();
        public IReadOnlyList<StatDefinitionSO> StatDefinitions => statDefinitions;
    }
}