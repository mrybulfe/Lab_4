namespace Lab_2
{
    public class EnemyManager
    {
        private List<IEnemy> enemyPrototypes;
        private EnemyTemplateManager templateManager;
        private Random random;
        private int currentPlayerLevel;

        public EnemyManager(EnemyTemplateManager templateManager)
        {
            this.templateManager = templateManager;
            this.random = new Random();
            this.currentPlayerLevel = 1;
            this.enemyPrototypes = new List<IEnemy>();
        }

        public void Initialize()
        {
            InitializePrototypes();
        }

        private void InitializePrototypes()
        {
            enemyPrototypes.Clear();

            // Используем поле класса через this
            var templates = this.templateManager.GetAllTemplates();

            Console.WriteLine($"EnemyManager: Initializing {templates.Count} enemy prototypes using factory");

            foreach (var template in templates)
            {
                Console.WriteLine($"- Creating prototype: {template.Name}");
                try
                {
                    IEnemy enemy = EnemyFactory.CreateFromTemplate(template);
                    enemyPrototypes.Add(enemy);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating enemy {template.Name}: {ex.Message}");
                    // Создаем обычного врага как запасной вариант
                    IEnemy fallbackEnemy = new CNormalEnemy(
                        template.Name, template.IconName, template.BaseLife, template.BaseGold,
                        template.LifeModifier, template.GoldModifier);
                    enemyPrototypes.Add(fallbackEnemy);
                }
            }

            ApplyLevelModifiersToAll();
            Console.WriteLine($"EnemyManager: Successfully initialized {enemyPrototypes.Count} prototypes");
        }

        public void ApplyLevelModifiers(int playerLevel)
        {
            if (playerLevel == currentPlayerLevel) return;

            currentPlayerLevel = playerLevel;
            ApplyLevelModifiersToAll();
        }

        private void ApplyLevelModifiersToAll()
        {
            foreach (var enemy in enemyPrototypes)
            {
                enemy.ApplyModifiers(currentPlayerLevel);
            }
        }

        public IEnemy SpawnRandomEnemy()
        {
            if (!enemyPrototypes.Any())
            {
                Console.WriteLine("ERROR: No enemy prototypes available!");
                return CreateFallbackEnemy();
            }

            // Используем равномерное распределение для разных типов врагов
            int index = random.Next(enemyPrototypes.Count);
            IEnemy selectedPrototype = enemyPrototypes[index];

            Console.WriteLine($"Spawning enemy: {selectedPrototype.Name} (Type: {selectedPrototype.GetType().Name})");

            // Создаем нового врага через фабрику на основе прототипа
            return CreateEnemyCopy(selectedPrototype);
        }

        private IEnemy CreateEnemyCopy(IEnemy prototype)
        {
            try
            {
                // Используем свойства из интерфейса IEnemy
                var parameters = new object[]
                {
                    prototype.Name,
                    prototype.IconName,
                    prototype.BaseLife.ToInt(),
                    prototype.Gold.ToInt(),
                    prototype.LifeModifier,  // Используем свойство из интерфейса
                    prototype.GoldModifier,  // Используем свойство из интерфейса
                    GetSpecialParameter(prototype)
                };

                // Создаем нового врага того же типа
                IEnemy newEnemy = EnemyFactory.CreateEnemy(prototype.GetType().Name, parameters);
                newEnemy.ApplyModifiers(currentPlayerLevel);
                return newEnemy;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating enemy copy: {ex.Message}");
                return CreateFallbackEnemy();
            }
        }

        private object GetSpecialParameter(IEnemy enemy)
        {
            // Используем оператор switch для проверки типа
            switch (enemy)
            {
                case CArmoredEnemy:
                    return 15.0; // Броня
                case CShrinkingEnemy:
                    return 5.0; // Коэффициент уменьшения
                case CHealingEnemy:
                    return new object[] { 0.3, 15.0 }; // Шанс и количество лечения
                default:
                    return 0.0;
            }
        }

        private IEnemy CreateFallbackEnemy()
        {
            Console.WriteLine("Creating fallback enemy");
            return new CNormalEnemy("Bird", "bird.png", 10, 10, 1.1, 1.1);
        }

        public int GetCurrentLevel()
        {
            return currentPlayerLevel;
        }

        public bool IsInitialized()
        {
            return enemyPrototypes.Any();
        }
    }
}