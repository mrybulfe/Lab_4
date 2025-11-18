using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Lab_2
{
    public class EnemyTemplate : INotifyPropertyChanged
    {
        string name;
        string iconName;
        int baseLife;
        int baseGold;
        double lifeModifier;
        double spawnChance;
        double goldModifier;

        public EnemyTemplate(string name, string iconName, int baseLife, int baseGold,
                           double lifeModifier, double spawnChance, double goldModifier)
        {
            this.name = name;
            this.iconName = iconName;
            this.baseLife = baseLife;
            this.baseGold = baseGold;
            this.lifeModifier = lifeModifier;
            this.spawnChance = spawnChance;
            this.goldModifier = goldModifier;
        }

        // Пустой конструктор для JSON десериализации
        public EnemyTemplate()
        {
        }

        public string Name
        {
            get { return name; }
            set { name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string IconName
        {
            get { return iconName; }
            set { iconName = value; OnPropertyChanged(nameof(IconName)); }
        }

        public int BaseLife
        {
            get { return baseLife; }
            set { baseLife = value; OnPropertyChanged(nameof(BaseLife)); }
        }

        public int BaseGold
        {
            get { return baseGold; }
            set { baseGold = value; OnPropertyChanged(nameof(BaseGold)); }
        }

        public double LifeModifier
        {
            get { return lifeModifier; }
            set { lifeModifier = value; OnPropertyChanged(nameof(LifeModifier)); }
        }

        public double SpawnChance
        {
            get { return spawnChance; }
            set { spawnChance = value; OnPropertyChanged(nameof(SpawnChance)); }
        }

        public double GoldModifier
        {
            get { return goldModifier; }
            set { goldModifier = value; OnPropertyChanged(nameof(GoldModifier)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}