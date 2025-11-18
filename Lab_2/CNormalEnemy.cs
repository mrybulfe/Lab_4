namespace Lab_2
{
    public class CNormalEnemy : CEnemy
    {
        public CNormalEnemy(string name, string iconName, int baseLife, int baseGold,
                          double lifeModifier, double goldModifier)
            : base(name, iconName, baseLife, baseGold, lifeModifier, goldModifier)
        {
        }
    }
}