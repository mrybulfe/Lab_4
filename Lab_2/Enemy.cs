using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    public class Enemy : EnemyTemplate
    {
        private BigNumber currentHitPoints;
        private BigNumber maxHitPoints;
        private bool isDead;
        public double LifeModifier => base.LifeModifier;
        public double GoldModifier => base.GoldModifier;
        public BigNumber CurrentHitPoints
        {
            get { return currentHitPoints; }
            set { currentHitPoints = value; }
        }

        public BigNumber MaxHitPoints
        {
            get { return maxHitPoints; }
            private set { maxHitPoints = value; }
        }

        public bool IsDead
        {
            get { return isDead; }
            private set { isDead = value; }
        }

        public BigNumber GoldReward { get; private set; }

        public Enemy() : base()
        {
            Initialize();
        }

        public Enemy(string name, string iconName, int baseLife, int baseGold,
                    double lifeModifier, double spawnChance, double goldModifier)
            : base(name, iconName, baseLife, baseGold, lifeModifier, spawnChance, goldModifier)
        {
            Initialize();
        }

        private void Initialize()
        {
            // Только базовые значения
            maxHitPoints = new BigNumber(BaseLife);
            CurrentHitPoints = maxHitPoints.Clone();
            GoldReward = new BigNumber(BaseGold);
            IsDead = false;
        }

        public bool TakeDamage(BigNumber damage, out BigNumber goldReward)
        {
            goldReward = new BigNumber("0");

            if (IsDead)
                return false;

            // ИСПРАВЛЕНИЕ: урон не переносится на следующего врага
            if (damage < CurrentHitPoints)
            {
                CurrentHitPoints = CurrentHitPoints - damage;
                return false;
            }
            else
            {
                goldReward = GoldReward.Clone();
                Die();
                return true;
            }
        }

        private void Die()
        {
            IsDead = true;
            CurrentHitPoints = new BigNumber("0");
        }

        public void ApplyModifiers(int playerLevel)
        {
            // Более сбалансированная формула роста
            // HP = BaseLife * (LifeModifier ^ (playerLevel - 1))
            // Gold = BaseGold * (GoldModifier ^ (playerLevel - 1))

            double hpMultiplier = Math.Pow(LifeModifier, playerLevel - 1);
            double goldMultiplier = Math.Pow(GoldModifier, playerLevel - 1);

            // Сохраняем соотношение текущего HP к максимальному
            double healthRatio = 1.0;
            if (maxHitPoints > new BigNumber(0))
            {
                try
                {
                    healthRatio = CurrentHitPoints.ToDouble() / maxHitPoints.ToDouble();
                }
                catch
                {
                    healthRatio = 1.0;
                }
            }

            maxHitPoints = new BigNumber(BaseLife).Multiply(hpMultiplier);
            GoldReward = new BigNumber(BaseGold).Multiply(goldMultiplier);

            // Восстанавливаем здоровье пропорционально
            CurrentHitPoints = maxHitPoints.Multiply(healthRatio);

            // Если враг был мертв, но теперь у него есть здоровье - воскрешаем
            if (IsDead && maxHitPoints > new BigNumber(0))
            {
                IsDead = false;
            }
        }

        public void RestoreHealth()
        {
            currentHitPoints = maxHitPoints.Clone();
            IsDead = false;
        }
        // Enemy.cs - добавляем метод Clone
        public Enemy Clone()
        {
            var clone = new Enemy(Name, IconName, BaseLife, BaseGold, LifeModifier, SpawnChance, GoldModifier);

            // Копируем текущее состояние
            clone.maxHitPoints = maxHitPoints.Clone();
            clone.CurrentHitPoints = CurrentHitPoints.Clone();
            clone.GoldReward = GoldReward.Clone();
            clone.IsDead = IsDead;

            return clone;
        }
    }
}