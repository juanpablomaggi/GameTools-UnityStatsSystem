using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace StatsSystem.Test
{
    public class ConsumableStatInstanceTests
    {
        private StructuralStatSO CreateStructuralSO(string id, int defaultValue, int min, int maxLevel, int maxModified)
        {
            var so = ScriptableObject.CreateInstance<StructuralStatSO>();
            typeof(StatDefinitionSO).GetField("statId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, id);
            typeof(StatDefinitionSO).GetField("defaultValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, defaultValue);
            typeof(StatDefinitionSO).GetField("minValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, min);
            typeof(StructuralStatSO).GetField("maxLevelValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, maxLevel);
            typeof(StructuralStatSO).GetField("maxModifiedValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, maxModified);
            return so;
        }

        private ConsumableStatSO CreateConsumableSO(string id, int defaultValue, int min, StatDefinitionSO maxStat = null)
        {
            var so = ScriptableObject.CreateInstance<ConsumableStatSO>();
            typeof(StatDefinitionSO).GetField("statId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, id);
            typeof(StatDefinitionSO).GetField("defaultValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, defaultValue);
            typeof(StatDefinitionSO).GetField("minValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, min);
            typeof(ConsumableStatSO).GetField("maxStat", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, maxStat);
            return so;
        }

        [Test]
        public void CreateInstance_WithMaxStatReference_SetsCurrentValueToDefault()
        {
            var maxHealthSO = CreateStructuralSO("MaxHealth", 100, 0, 100, 150);
            var maxHealth = maxHealthSO.CreateInstance();

            var healthSO = CreateConsumableSO("Health", 80, 0, maxHealthSO);
            var context = new Dictionary<string, StatInstance> { { "MaxHealth", maxHealth } };
            var health = healthSO.CreateInstance(context);

            var expected = 80;
            Assert.AreEqual(expected, health.CurrentValue);
        }

        [Test]
        public void IncreaseCurrent_WithMaxStatReference_ClampsToMaxStat()
        {
            var maxHealthSO = CreateStructuralSO("MaxHealth", 100, 0, 100, 150);
            var maxHealth = maxHealthSO.CreateInstance();

            var healthSO = CreateConsumableSO("Health", 90, 0, maxHealthSO);
            var context = new Dictionary<string, StatInstance> { { "MaxHealth", maxHealth } };
            var health = healthSO.CreateInstance(context);

            health.IncreaseCurrent(20, maxHealth.CurrentValue);
            var expected = 100;
            Assert.AreEqual(expected, health.CurrentValue);
        }

        [Test]
        public void CreateInstance_WithoutMaxStatReference_SetsCurrentValueToDefault()
        {
            var staminaSO = CreateConsumableSO("Stamina", 50, 0);
            var stamina = staminaSO.CreateInstance();

            var expected = 50;
            Assert.AreEqual(expected, stamina.CurrentValue);
        }

        [Test]
        public void IncreaseCurrent_WithoutMaxStatReference_ClampsToDefault()
        {
            var staminaSO = CreateConsumableSO("Stamina", 50, 0);
            var stamina = staminaSO.CreateInstance();

            stamina.IncreaseCurrent(30);
            var expected = 50;
            Assert.AreEqual(expected, stamina.CurrentValue);
        }

        [Test]
        public void DecreaseCurrent_WithoutMaxStatReference_ClampsToMin()
        {
            var staminaSO = CreateConsumableSO("Stamina", 10, 0);
            var stamina = staminaSO.CreateInstance();

            stamina.DecreaseCurrent(20);
            var expected = 0;
            Assert.AreEqual(expected, stamina.CurrentValue);
        }
    }
}
