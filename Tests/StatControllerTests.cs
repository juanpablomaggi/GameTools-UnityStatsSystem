using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace StatsSystem.Test
{
    public class StatControllerTests
    {
        private StatDefinitionSO CreateStructuralSO(string id, int defaultValue, int min, int maxLevel, int maxModified)
        {
            var so = ScriptableObject.CreateInstance<StructuralStatSO>();
            typeof(StatDefinitionSO).GetField("statId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, id);
            typeof(StatDefinitionSO).GetField("defaultValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, defaultValue);
            typeof(StatDefinitionSO).GetField("minValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, min);
            typeof(StructuralStatSO).GetField("maxLevelValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, maxLevel);
            typeof(StructuralStatSO).GetField("maxModifiedValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, maxModified);
            return so;
        }

        [Test]
        public void InitializeFromSO_CreatesStats()
        {
            var so = CreateStructuralSO("strength", 10, 0, 50, 90);
            var controller = new StatsController();
            var statsList = new List<StatDefinitionSO> { so };

            controller.Initialize(statsList);
            Assert.AreEqual(10, controller.GetStat("strength").CurrentValue);
        }

        [Test]
        public void InitializeFromSO_OverridesBaseValue()
        {
            var so = CreateStructuralSO("strength", 10, 0, 50, 90);
            var controller = new StatsController();
            var overrides = new Dictionary<string, int> { { "strength", 20 } };
            var statsList = new List<StatDefinitionSO> { so };

            controller.Initialize(statsList, overrides);

            Assert.AreEqual(20, controller.GetStat("strength").CurrentValue);
        }

        [Test]
        public void IncreaseStat_UpdatesValue()
        {
            var so = CreateStructuralSO("strength", 10, 0, 50, 90);
            var controller = new StatsController();
            var statsList = new List<StatDefinitionSO> { so };

            controller.Initialize(statsList);

            controller.IncreaseBase("strength", 5);

            Assert.AreEqual(15, controller.GetStat("strength").CurrentValue);
        }

    }
}
