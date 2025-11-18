using System;

namespace Lab_2
{
    public abstract class CEnemy : IEnemy
    {
        public string Name { get; protected set; }
        public BigNumber BaseLife { get; protected set; }
        public BigNumber Gold { get; protected set; }
        public BigNumber CurrentHitPoints { get; protected set; }
        public BigNumber MaxHitPoints { get; protected set; }
        public BigNumber GoldReward { get; protected set; }
        public string IconName { get; protected set; }
        public bool IsDead { get; protected set; }

        // ДОБАВИМ СВОЙСТВА МОДИФИКАТОРОВ
        public double LifeModifier { get; protected set; }
        public double GoldModifier { get; protected set; }

        // Базовые параметры для модификаторов
        protected int baseLifeValue;
        protected int baseGoldValue;

        protected CEnemy(string name, string iconName, int baseLife, int baseGold,
                    double lifeModifier, double goldModifier)
        {
            Name = name;
            IconName = iconName;
            baseLifeValue = baseLife;
            baseGoldValue = baseGold;
            this.LifeModifier = lifeModifier;  // Сохраняем модификаторы
            this.GoldModifier = goldModifier;

            Initialize();
        }

        protected virtual void Initialize()
        {
            BaseLife = new BigNumber(baseLifeValue);
            Gold = new BigNumber(baseGoldValue);
            MaxHitPoints = BaseLife.Clone();
            CurrentHitPoints = MaxHitPoints.Clone();
            GoldReward = Gold.Clone();
            IsDead = false;
        }

        public virtual void TakeDamage(BigNumber damage)
        {
            if (IsDead) return;

            if (damage < CurrentHitPoints)
            {
                CurrentHitPoints = CurrentHitPoints - damage;
            }
            else
            {
                CurrentHitPoints = new BigNumber("0");
                IsDead = true;
            }
        }

        public virtual bool TakeDamage(BigNumber damage, out BigNumber goldReward)
        {
            goldReward = new BigNumber("0");

            if (IsDead)
                return false;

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

        protected virtual void Die()
        {
            IsDead = true;
            CurrentHitPoints = new BigNumber("0");
        }

        public virtual void ApplyModifiers(int playerLevel)
        {
            // ИСПОЛЬЗУЙТЕ СВОЙСТВА LifeModifier и GoldModifier вместо локальных переменных
            double hpMultiplier = Math.Pow(LifeModifier, playerLevel - 1);
            double goldMultiplier = Math.Pow(GoldModifier, playerLevel - 1);

            double healthRatio = 1.0;
            if (MaxHitPoints > new BigNumber(0))
            {
                try
                {
                    healthRatio = CurrentHitPoints.ToDouble() / MaxHitPoints.ToDouble();
                }
                catch
                {
                    healthRatio = 1.0;
                }
            }

            MaxHitPoints = new BigNumber(baseLifeValue).Multiply(hpMultiplier);
            GoldReward = new BigNumber(baseGoldValue).Multiply(goldMultiplier);

            CurrentHitPoints = MaxHitPoints.Multiply(healthRatio);

            if (IsDead && MaxHitPoints > new BigNumber(0))
            {
                IsDead = false;
            }
        }

        public virtual void RestoreHealth()
        {
            CurrentHitPoints = MaxHitPoints.Clone();
            IsDead = false;
        }
    }
}