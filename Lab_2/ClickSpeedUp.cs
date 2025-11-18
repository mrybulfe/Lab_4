using System.Windows;
using System.Windows.Media;

namespace Lab_2
{
    public class ClickSpeedUp : Collectable
    {
        private double speedModifier;

        public ClickSpeedUp(System.Windows.Point position, double size, double lifetime, double speedModifier)
            : base(position, size, lifetime)
        {
            this.speedModifier = speedModifier;
            sprite.Fill = Brushes.Green;
        }

        public override bool onClick(Player player, IEnemy currentEnemy, System.Windows.Point mousePosition)
        {
            if (!isMouseOnObject(mousePosition))
                return false;

            player.IncreaseSpeed(speedModifier);
            return true;
        }
    }
}