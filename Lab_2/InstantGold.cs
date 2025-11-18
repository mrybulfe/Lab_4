using System.Windows;
using System.Windows.Media;

namespace Lab_2
{
    public class InstantGold : Collectable
    {
        private BigNumber goldAmount;

        public InstantGold(System.Windows.Point position, double size, double lifetime, BigNumber goldAmount)
            : base(position, size, lifetime)
        {
            this.goldAmount = goldAmount;
            sprite.Fill = Brushes.Gold;
        }

        public override bool onClick(Player player, IEnemy currentEnemy, System.Windows.Point mousePosition)
        {
            if (!isMouseOnObject(mousePosition))
                return false;

            player.AddGold(goldAmount);
            return true;
        }
    }
}