using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    public class CShrinkingEnemy : CEnemy
    {
        private double shrinkFactor;

        public CShrinkingEnemy(string name, string iconName, int baseLife, int baseGold,
                             double lifeModifier, double goldModifier, double shrinkFactor)
            : base(name, iconName, baseLife, baseGold, lifeModifier, goldModifier)
        {
            this.shrinkFactor = shrinkFactor > 0 ? shrinkFactor : 0.1; // Коэффициент уменьшения
        }

        public override void TakeDamage(BigNumber damage)
        {
            base.TakeDamage(damage);

            // При получении урона уменьшаем максимальное здоровье
            if (!IsDead)
            {
                BigNumber shrinkAmount = MaxHitPoints.Multiply(shrinkFactor / 100.0);
                MaxHitPoints = MaxHitPoints - shrinkAmount;

                // Не даем здоровью упасть ниже 1
                if (MaxHitPoints < new BigNumber(1))
                    MaxHitPoints = new BigNumber(1);

                // Корректируем текущее здоровье
                if (CurrentHitPoints > MaxHitPoints)
                    CurrentHitPoints = MaxHitPoints.Clone();
            }
        }
    }
}