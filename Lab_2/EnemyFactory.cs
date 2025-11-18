using System;
using System.Linq;
using System.Reflection;

namespace Lab_2
{
    public static class EnemyFactory
    {
        public static IEnemy CreateEnemy(string typeName, params object[] args)
        {
            // Находим тип по названию
            var type = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == typeName);

            if (type == null)
            {
                throw new ArgumentException($"Unknown enemy type: {typeName}");
            }

            // Создаем объект с передачей параметров в конструктор
            return (IEnemy)Activator.CreateInstance(type, args);
        }

        // Вспомогательный метод для создания врага из шаблона
        public static IEnemy CreateFromTemplate(EnemyTemplate template)
        {
            // Определяем тип врага на основе имени или других характеристик
            string enemyType = DetermineEnemyType(template);

            return enemyType switch
            {
                "CArmoredEnemy" => CreateEnemy("CArmoredEnemy",
                    template.Name, template.IconName, template.BaseLife, template.BaseGold,
                    template.LifeModifier, template.GoldModifier, 15.0), // Броня 15%

                "CShrinkingEnemy" => CreateEnemy("CShrinkingEnemy",
                    template.Name, template.IconName, template.BaseLife, template.BaseGold,
                    template.LifeModifier, template.GoldModifier, 5.0), // Уменьшение 5%

                "CHealingEnemy" => CreateEnemy("CHealingEnemy",
                    template.Name, template.IconName, template.BaseLife, template.BaseGold,
                    template.LifeModifier, template.GoldModifier, 0.3, 15.0), // 30% шанс лечения на 15%

                _ => CreateEnemy("CNormalEnemy",
                    template.Name, template.IconName, template.BaseLife, template.BaseGold,
                    template.LifeModifier, template.GoldModifier)
            };
        }

        private static string DetermineEnemyType(EnemyTemplate template)
        {
            // Простая логика определения типа по имени
            if (template.Name.ToLower().Contains("armor") || template.Name.ToLower().Contains("shield"))
                return "CArmoredEnemy";
            if (template.Name.ToLower().Contains("shrink") || template.Name.ToLower().Contains("small"))
                return "CShrinkingEnemy";
            if (template.Name.ToLower().Contains("heal") || template.Name.ToLower().Contains("regen"))
                return "CHealingEnemy";

            return "CNormalEnemy";
        }
    }
}