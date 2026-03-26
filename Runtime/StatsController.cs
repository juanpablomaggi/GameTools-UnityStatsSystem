using System.Collections.Generic;

namespace StatsSystem
{
    public class StatsController
    {
        private Dictionary<string, StatInstance> stats = new();

        public void Initialize(List<StatDefinitionSO> statsSo, Dictionary<string, int> overrides = null)
        {
            stats.Clear();

            var structuralStats = statsSo.FindAll(so => so is StructuralStatSO);
            var consumableStats = statsSo.FindAll(so => so is ConsumableStatSO);

            foreach (var so in structuralStats)
            {
                var instance = so.CreateInstance();
                if (overrides != null && overrides.TryGetValue(instance.Definition.StatId, out var value))
                {
                    instance.SetBase(value);
                }
                stats[instance.Definition.StatId] = instance;
            }

            foreach (var so in consumableStats)
            {
                var instance = so.CreateInstance(stats);
                stats[instance.Definition.StatId] = instance;
            }
        }

        public void IncreaseBase(string id, int amount)
        {
            if (stats.TryGetValue(id, out var stat))
            {
                stat.IncreaseBase(amount);
            }
        }

        public void DecreaseBase(string id, int amount)
        {
            if (stats.TryGetValue(id, out var stat))
            {
                stat.DecreaseBase(amount);
            }
        }

        public void IncreaseConsumable(string id, int amount, string maxId)
        {
            if (stats.TryGetValue(id, out var stat) && stats.TryGetValue(maxId, out var maxStat))
            {
                stat.IncreaseCurrent(amount, maxStat.CurrentValue);
            }
        }

        public void DecreaseConsumable(string id, int amount)
        {
            if (stats.TryGetValue(id, out var stat))
            {
                stat.DecreaseCurrent(amount);
            }
        }

        public void ApplyModifier(string id, IStatModifier modifier)
        {
            if (stats.TryGetValue(id, out var stat))
            {
                stat.ApplyModifier(modifier);
            }
        }

        public void RemoveModifier(string id, IStatModifier modifier)
        {
            if (stats.TryGetValue(id, out var stat))
            {
                stat.RemoveModifier(modifier);
            }
        }

        public IReadOnlyDictionary<string, StatInstance> GetAllStats() => stats;
        public StatInstance GetStat(string id)
        {
            if (stats.TryGetValue(id, out var stat))
            {
                return stat;
            }
            throw new KeyNotFoundException($"Stat with ID '{id}' not found.");
        }
    }
}
