namespace StatsSystem
{
    public class FlatModifier : IStatModifier
    {
        private int amount;
        public FlatModifier(int amount) => this.amount = amount;
        public int Modify(int baseValue) => baseValue + amount;
    }
}
