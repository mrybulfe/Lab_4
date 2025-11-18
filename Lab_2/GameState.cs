using System.Text.Json.Serialization;

namespace Lab_2
{
    public class GameState
    {
        public int PlayerLevel { get; set; }
        public string PlayerGold { get; set; }
        public string PlayerBaseDamage { get; set; }
        public string PlayerUpgradeCost { get; set; }
        public double PlayerTimeBeforeClick { get; set; }
        public int EnemiesDefeated { get; set; }

        [JsonConstructor]
        public GameState() { }

        public GameState(Player player, int enemiesDefeated)
        {
            PlayerLevel = player.Lvl;
            PlayerGold = player.Gold.ToString();
            PlayerBaseDamage = player.Damage.ToString();
            PlayerUpgradeCost = player.UpgradeCost.ToString();
            PlayerTimeBeforeClick = player.TimeBeforeClick;
            EnemiesDefeated = enemiesDefeated;
        }
    }
}