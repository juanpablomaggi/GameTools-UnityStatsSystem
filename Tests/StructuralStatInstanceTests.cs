using NUnit.Framework;
using UnityEngine;

namespace StatsSystem.Test
{
    public class StructuralStatInstanceTests
    {
        private StatInstance CreateStructuralStatInstance(string id, int defaultValue, int min, int maxLevel, int maxModified)
        {
            var so = ScriptableObject.CreateInstance<StructuralStatSO>();
            typeof(StatDefinitionSO).GetField("statId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, id);
            typeof(StatDefinitionSO).GetField("defaultValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, defaultValue);
            typeof(StatDefinitionSO).GetField("minValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, min);
            typeof(StructuralStatSO).GetField("maxLevelValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, maxLevel);
            typeof(StructuralStatSO).GetField("maxModifiedValue", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(so, maxModified);
            return so.CreateInstance();
        }

        [Test]
        public void CreateInstance_WithDefaultValue_SetsCurrentValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            var expected = 10;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void IncreaseBase_WithinLimits_IncreasesValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.IncreaseBase(5);
            var expected = 15;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void IncreaseBase_AboveMaxLevel_ClampsToMaxLevel()
        {
            var stat = CreateStructuralStatInstance("strength", 95, 0, 100, 150);
            stat.IncreaseBase(10);
            var expected = 100;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void DecreaseBase_WithinLimits_DecreasesValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.DecreaseBase(3);
            var expected = 7;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void DecreaseBase_BelowMin_ClampsToMinn()
        {
            var stat = CreateStructuralStatInstance("strength", 2, 0, 100, 150);
            stat.DecreaseBase(5);
            var expected = 0;
            Assert.AreEqual(expected, stat.CurrentValue);
        }
    }
}
