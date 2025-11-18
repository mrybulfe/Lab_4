using System;

namespace Lab_2
{
    public class CHealingEnemy : CEnemy
    {
        private double healChance;
        private double healPercent;
        private Random random;

        public CHealingEnemy(string name, string iconName, int baseLife, int baseGold,
                           double lifeModifier, double goldModifier, double healChance, double healPercent)
            : base(name, iconName, baseLife, baseGold, lifeModifier, goldModifier)
        {
            this.healChance = healChance > 0 ? healChance : 0.2; // 20% шанс по умолчанию
            this.healPercent = healPercent > 0 ? healPercent : 10; // 10% лечения по умолчанию
            this.random = new Random();
        }

        public override void TakeDamage(BigNumber damage)
        {
            base.TakeDamage(damage);

            // Шанс лечения после получения урона
            if (!IsDead && random.NextDouble() < healChance)
            {
                BigNumber healAmount = MaxHitPoints.Multiply(healPercent / 100.0);
                CurrentHitPoints = CurrentHitPoints + healAmount;

                // Не превышаем максимальное здоровье
                if (CurrentHitPoints > MaxHitPoints)
                    CurrentHitPoints = MaxHitPoints.Clone();
            }
        }
    }
}