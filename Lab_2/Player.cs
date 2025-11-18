using System;
using System.Collections.Generic;

namespace Lab_2
{
    public class Player
    {
        private int lvl;
        private BigNumber gold;
        private BigNumber baseDamage;
        private BigNumber currentDamage;
        private double damageModifier;
        private BigNumber upgradeCost;
        private double upgradeModifier;

        // Система перезарядки
        private CountdownTimer clickTimer;
        public bool CanClick => clickTimer.IsFinished();
        public double TimeBeforeClick { get; set; } = 1.0;

        // Система временных эффектов
        private List<ActiveEffect> activeEffects = new List<ActiveEffect>();

        public int Lvl
        {
            get { return lvl; }
            set { lvl = value; }
        }

        public BigNumber Gold
        {
            get { return gold; }
            set { gold = value; }
        }

        public BigNumber Damage
        {
            get { return currentDamage; }
            set { currentDamage = value; }
        }

        public BigNumber UpgradeCost
        {
            get { return upgradeCost; }
            set { upgradeCost = value; }
        }
        public BigNumber BaseDamage
        {
            get { return baseDamage; }
            set { baseDamage = value; }
        }
        public void LoadState(int level, BigNumber playerGold, BigNumber baseDmg, BigNumber upgradeCost, double timeBeforeClick)
        {
            Lvl = level;
            Gold = playerGold;
            BaseDamage = baseDmg;
            UpgradeCost = upgradeCost;
            TimeBeforeClick = timeBeforeClick;

            // Обновляем производные значения
            UpdateCurrentDamage();
            clickTimer.SetTargetTime(TimeBeforeClick);
        }
        public Player()
        {
            Lvl = 1;
            Gold = new BigNumber("0");
            baseDamage = new BigNumber("5");
            currentDamage = baseDamage.Clone();
            damageModifier = 1.2;
            UpgradeCost = new BigNumber("10");
            upgradeModifier = 1.5;

            // Инициализация таймера перезарядки
            clickTimer = new CountdownTimer(TimeBeforeClick);
        }

        public void AddGold(BigNumber amount)
        {
            Gold = Gold + amount;
        }

        public bool TryUpgrade()
        {
            if (TrySpendGold(UpgradeCost))
            {
                int oldLevel = Lvl;
                BigNumber oldDamage = baseDamage.Clone();

                Lvl++;
                baseDamage = baseDamage.Multiply(damageModifier);
                UpdateCurrentDamage();
                UpgradeCost = UpgradeCost.Multiply(upgradeModifier * Lvl);

                Console.WriteLine($"Player upgraded: Level {oldLevel} -> {Lvl}");
                Console.WriteLine($"Damage: {oldDamage} -> {baseDamage}");
                return true;
            }
            return false;
        }

        // Улучшение перезарядки
        public bool TryUpgradeCooldown()
        {
            BigNumber cost = new BigNumber(50 + (lvl * 25));
            if (TrySpendGold(cost))
            {
                TimeBeforeClick *= 0.9;
                clickTimer.SetTargetTime(TimeBeforeClick);
                return true;
            }
            return false;
        }

        // Временное усиление урона
        public void ApplyTemporaryDamageBoost(double multiplier, double duration)
        {
            activeEffects.Add(new ActiveEffect
            {
                Type = EffectType.DamageBoost,
                Multiplier = multiplier,
                Duration = duration,
                Timer = new CountdownTimer(duration)
            });
            UpdateCurrentDamage();
        }

        // Временное ускорение атаки
        public void ApplyTemporarySpeedBoost(double multiplier, double duration)
        {
            activeEffects.Add(new ActiveEffect
            {
                Type = EffectType.SpeedBoost,
                Multiplier = multiplier,
                Duration = duration,
                Timer = new CountdownTimer(duration)
            });
            ApplyActiveEffects();
        }

        private void UpdateCurrentDamage()
        {
            double totalDamageMultiplier = 1.0;

            foreach (var effect in activeEffects)
            {
                if (effect.Type == EffectType.DamageBoost && !effect.Timer.IsFinished())
                {
                    totalDamageMultiplier *= effect.Multiplier;
                }
            }

            currentDamage = baseDamage.Multiply(totalDamageMultiplier);
        }

        private void ApplyActiveEffects()
        {
            double speedMultiplier = 1.0;

            foreach (var effect in activeEffects)
            {
                if (effect.Type == EffectType.SpeedBoost && !effect.Timer.IsFinished())
                {
                    speedMultiplier *= effect.Multiplier;
                }
            }

            // Применяем временное ускорение к текущему времени перезарядки
            double newCooldown = TimeBeforeClick * speedMultiplier;
            clickTimer.SetTargetTime(newCooldown);
        }

        public BigNumber DealDamage()
        {
            return currentDamage.Clone();
        }

        private bool TrySpendGold(BigNumber amount)
        {
            if (Gold >= amount)
            {
                Gold = Gold - amount;
                return true;
            }
            return false;
        }

        // Обновление состояния игрока
        public void Update(double delta)
        {
            clickTimer.Update(delta);

            // Обновляем таймеры эффектов
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                activeEffects[i].Timer.Update(delta);

                // Удаляем завершившиеся эффекты
                if (activeEffects[i].Timer.IsFinished())
                {
                    activeEffects.RemoveAt(i);
                }
            }

            // Пересчитываем эффекты
            UpdateCurrentDamage();
            ApplyActiveEffects();
        }

        public void ResetCooldown()
        {
            clickTimer.Reset();
        }

        public double GetRemainingCooldown()
        {
            return clickTimer.GetRemainingTime();
        }

        public void IncreaseSpeed(double speedModifier)
        {
            TimeBeforeClick *= speedModifier;
            clickTimer.SetTargetTime(TimeBeforeClick);
        }

        // Вспомогательный класс для активных эффектов
        private class ActiveEffect
        {
            public EffectType Type { get; set; }
            public double Multiplier { get; set; }
            public double Duration { get; set; }
            public CountdownTimer Timer { get; set; }
        }

        private enum EffectType
        {
            DamageBoost,
            SpeedBoost
        }
    }
}