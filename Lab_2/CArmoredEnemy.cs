namespace Lab_2
{
    public class CArmoredEnemy : CEnemy
    {
        private double armor;

        public CArmoredEnemy(string name, string iconName, int baseLife, int baseGold,
                           double lifeModifier, double goldModifier, double armor)
            : base(name, iconName, baseLife, baseGold, lifeModifier, goldModifier)
        {
            this.armor = armor > 0 ? armor : 10; // Минимальная броня 10%
        }

        public override void TakeDamage(BigNumber damage)
        {
            // Броня уменьшает получаемый урон
            BigNumber reducedDamage = damage.Multiply(1 - (armor / 100.0));
            base.TakeDamage(reducedDamage);
        }

        public override bool TakeDamage(BigNumber damage, out BigNumber goldReward)
        {
            BigNumber reducedDamage = damage.Multiply(1 - (armor / 100.0));
            return base.TakeDamage(reducedDamage, out goldReward);
        }
    }
}