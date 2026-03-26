using NUnit.Framework;
using UnityEngine;

namespace StatsSystem.Test
{
    public class ModifierTests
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
        public void FlatModifier_AddsValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new FlatModifier(5));
            var expected = 15;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void FlatModifier_DecreasesValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new FlatModifier(-5));
            var expected = 5;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void FlatModifier_AboveMaxStatAndBelowMaxModified_AddsValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new FlatModifier(5));
            var expected = 105;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void FlatModifier_AboveMaxStatAndAboveModified_CapValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new FlatModifier(100));
            var expected = 150;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void FlatModifier_DoesNotGoBelowMinStatValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new FlatModifier(-20));
            var expected = 0;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void PercentageModifier_IncreasesValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new PercentageModifier(20));
            var expected = 60;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void PercentageModifier_DecreasesValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new PercentageModifier(-10));
            var expected = 45;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void PercentageModifier_AboveMaxStatAndBelowMaxModified_IncreasesValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new PercentageModifier(20));
            var expected = 120;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void PercentageModifier_AboveMaxStatAndAboveModified_CapValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new PercentageModifier(100));
            var expected = 150;
            Assert.AreEqual(expected, stat.CurrentValue);
        }

        [Test]
        public void PercentageModifier_DoesNotGoBelowMinStatValue()
        {
            var stat = CreateStructuralStatInstance("strength", 10, 0, 100, 150);
            stat.ApplyModifier(new PercentageModifier(-150));
            var expected = 0;
            Assert.AreEqual(expected, stat.CurrentValue);
        }
    }
}
