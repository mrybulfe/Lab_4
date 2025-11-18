using System.Windows;
using System.Windows.Media;

namespace Lab_2
{
    public class AttackSpeedBooster : Collectable
    {
        private double speedMultiplier;
        private double effectDuration;

        public AttackSpeedBooster(System.Windows.Point position, double size, double lifetime, double speedMultiplier, double effectDuration)
            : base(position, size, lifetime)
        {
            this.speedMultiplier = speedMultiplier;
            this.effectDuration = effectDuration;
            sprite.Fill = Brushes.Purple;
        }

        public override bool onClick(Player player, IEnemy currentEnemy, System.Windows.Point mousePosition)
        {
            if (!isMouseOnObject(mousePosition))
                return false;

            player.ApplyTemporarySpeedBoost(speedMultiplier, effectDuration);
            return true;
        }
    }
}