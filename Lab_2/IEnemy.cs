using System;

namespace Lab_2
{
    public interface IEnemy
    {
        string Name { get; }
        BigNumber BaseLife { get; }
        BigNumber Gold { get; }
        void TakeDamage(BigNumber damage);
        bool IsDead { get; }
        BigNumber CurrentHitPoints { get; }
        BigNumber MaxHitPoints { get; }
        BigNumber GoldReward { get; }
        string IconName { get; }

        // Добавляем недостающие свойства
        double LifeModifier { get; }
        double GoldModifier { get; }

        // Для совместимости с существующей системой
        bool TakeDamage(BigNumber damage, out BigNumber goldReward);
        void ApplyModifiers(int playerLevel);
        void RestoreHealth();
    }
}