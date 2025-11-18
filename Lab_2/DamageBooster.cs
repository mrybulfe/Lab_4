using System.Windows;
using System.Windows.Media;

namespace Lab_2
{
    public class DamageBooster : Collectable
    {
        private double damageMultiplier;
        private double effectDuration;

        public DamageBooster(System.Windows.Point position, double size, double lifetime, double damageMultiplier, double effectDuration)
            : base(position, size, lifetime)
        {
            this.damageMultiplier = damageMultiplier;
            this.effectDuration = effectDuration;
            sprite.Fill = Brushes.Red;
        }

        public override bool onClick(Player player, IEnemy currentEnemy, System.Windows.Point mousePosition)
        {
            if (!isMouseOnObject(mousePosition))
                return false;

            player.ApplyTemporaryDamageBoost(damageMultiplier, effectDuration);
            return true;
        }
    }
}