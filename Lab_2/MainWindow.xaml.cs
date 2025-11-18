using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Lab_2
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private Player player;
        private IEnemy currentEnemy;
        private EnemyTemplateManager templateManager; 
        private string iconsBasePath = Path.Combine(Directory.GetCurrentDirectory(), "p");
        private EnemyManager enemyManager;
        private int enemiesDefeated = 0;
        private readonly ISaveList<GameState> gameSaver = new JsonGameSaver();
        // Добавлено: система Collectable и таймер
        private List<Collectable> collectables = new List<Collectable>();
        private Random rng = new Random();
        private DispatcherTimer gameTimer;
        private bool gameRunning = false;

        // Свойства для привязки данных
        private string _playerGold = "Players gold: 0";
        private string _playerDamage = "Players damage: 5";
        private string _playerLevel = "Level: 1";
        private string _upgradeButtonText = "Upgrade Damage (Cost: 10)";
        private string _upgradeCooldownButtonText = "Upgrade Cooldown (Cost: 50)";
        private string _enemyName = "Enemy name: None";
        private string _enemyHealth = "Enemy hit point: 0/0";
        private string _enemyGoldReward = "Gold from enemy: 0";
        private string _cooldownText = "Cooldown: 0";

        public string PlayerGold
        {
            get { return _playerGold; }
            set { _playerGold = value; OnPropertyChanged(nameof(PlayerGold)); }
        }

        public string PlayerDamage
        {
            get { return _playerDamage; }
            set { _playerDamage = value; OnPropertyChanged(nameof(PlayerDamage)); }
        }

        public string PlayerLevel
        {
            get { return _playerLevel; }
            set { _playerLevel = value; OnPropertyChanged(nameof(PlayerLevel)); }
        }

        public string UpgradeButtonText
        {
            get { return _upgradeButtonText; }
            set { _upgradeButtonText = value; OnPropertyChanged(nameof(UpgradeButtonText)); }
        }

        public string UpgradeCooldownButtonText
        {
            get { return _upgradeCooldownButtonText; }
            set { _upgradeCooldownButtonText = value; OnPropertyChanged(nameof(UpgradeCooldownButtonText)); }
        }

        public string EnemyName
        {
            get { return _enemyName; }
            set { _enemyName = value; OnPropertyChanged(nameof(EnemyName)); }
        }

        public string EnemyHealth
        {
            get { return _enemyHealth; }
            set { _enemyHealth = value; OnPropertyChanged(nameof(EnemyHealth)); }
        }

        public string EnemyGoldReward
        {
            get { return _enemyGoldReward; }
            set { _enemyGoldReward = value; OnPropertyChanged(nameof(EnemyGoldReward)); }
        }

        public string CooldownText
        {
            get { return _cooldownText; }
            set { _cooldownText = value; OnPropertyChanged(nameof(CooldownText)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            InitializeGame();
        }

        private void InitializeGame()
        {
            player = new Player();
            templateManager = new EnemyTemplateManager();

            string jsonPath = SelectJsonFile();
            if (string.IsNullOrEmpty(jsonPath))
            {
                jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "enemies.json");
                Console.WriteLine($"Using default JSON path: {jsonPath}");
            }

            templateManager.SetJsonFilePath(jsonPath);
            templateManager.LoadTemplates();

            enemyManager = new EnemyManager(templateManager);
            enemyManager.Initialize();

            // Инициализация игрового таймера
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(100);
            gameTimer.Tick += GameTimer_Tick;

            gameRunning = true;
            gameTimer.Start();

            SpawnNextEnemy();
            UpdateAllBindings();

            Console.WriteLine("Game initialized successfully");
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!gameRunning) return;

            // Обновляем перезарядку игрока
            player.Update(0.1);

            // Обновляем время жизни Collectable объектов
            for (int i = collectables.Count - 1; i >= 0; i--)
            {
                if (collectables[i].updateLifetime(0.1))
                {
                    collectables.RemoveAt(i);
                }
            }

            // Случайное создание Collectable объектов
            if (rng.NextDouble() < 0.05) // 5% шанс каждый тик
            {
                CreateRandomCollectable();
            }

            // Обновляем отображение
            UpdateDisplay();
            UpdateCooldownDisplay();
        }

        private void CreateRandomCollectable()
        {
            if (EnemyClickButton.ActualWidth == 0 || EnemyClickButton.ActualHeight == 0)
                return;

            double x = rng.NextDouble() * (EnemyClickButton.ActualWidth - 30);
            double y = rng.NextDouble() * (EnemyClickButton.ActualHeight - 30);
            System.Windows.Point position = new System.Windows.Point(x, y);

            int type = rng.Next(4); // Теперь 4 типа сфер
            Collectable collectable = null;

            switch (type)
            {
                case 0:
                    collectable = new ClickSpeedUp(position, 25, 5, 0.8);
                    break;
                case 1:
                    collectable = new DamageBooster(position, 25, 5, 1.5, 10);
                    break;
                case 2:
                    collectable = new InstantGold(position, 25, 5, new BigNumber("100"));
                    break;
                case 3:
                    collectable = new AttackSpeedBooster(position, 25, 5, 0.7, 8);
                    break;
            }

            if (collectable != null)
            {
                collectables.Add(collectable);
            }
        }

        private void UpdateDisplay()
        {
            // Очищаем канвас Collectable
            CollectablesCanvas.Children.Clear();

            // Отрисовываем Collectable объекты
            foreach (Collectable collectable in collectables)
            {
                CollectablesCanvas.Children.Add(collectable.getSprite());
            }
        }

        private void UpdateCooldownDisplay()
        {
            double remainingCooldown = player.GetRemainingCooldown();
            if (remainingCooldown > 0)
            {
                CooldownText = $"Cooldown: {remainingCooldown:F1}";
            }
            else
            {
                CooldownText = "Cooldown: Ready!";
            }
        }

        private void SpawnNextEnemy()
        {
            if (enemyManager == null || !enemyManager.IsInitialized())
            {
                // СОЗДАЕМ ЧЕРЕЗ ФАБРИКУ
                currentEnemy = EnemyFactory.CreateEnemy("CNormalEnemy", "Bird", "bird.png", 10, 10, 1.1, 1.1);
            }
            else
            {
                currentEnemy = enemyManager.SpawnRandomEnemy();
            }

            UpdateEnemyUI();
        }

        private void EnemyClickButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentEnemy == null)
                return;

            System.Windows.Point clickPosition = Mouse.GetPosition(EnemyClickButton);
            bool collectableActivated = false;

            // Сначала проверяем Collectable объекты (работают всегда, независимо от кулдауна)
            for (int i = collectables.Count - 1; i >= 0; i--)
            {
                if (collectables[i].isMouseOnObject(clickPosition))
                {
                    // Активируем эффект сферы
                    if (collectables[i].onClick(player, currentEnemy, clickPosition))
                    {
                        collectables.RemoveAt(i);
                        collectableActivated = true;
                        Console.WriteLine("Collectable activated!");
                        // НЕ выходим из цикла, чтобы можно было активировать несколько сфер за один клик
                    }
                }
            }

            // Наносим урон врагу только если нет кулдауна И клик был не на сфере
            if (!collectableActivated && player.CanClick && !currentEnemy.IsDead)
            {
                BigNumber damage = player.DealDamage();
                bool isDefeated = currentEnemy.TakeDamage(damage, out BigNumber goldReward);

                if (isDefeated)
                {
                    player.AddGold(goldReward);
                    enemiesDefeated++; // Считаем убитых врагов
                    SpawnNextEnemy();
                }

                // Сбрасываем перезарядку только после успешной атаки по врагу
                player.ResetCooldown();
            }

            // Обновляем привязки в любом случае
            UpdateAllBindings();
        }

        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (player.TryUpgrade())
            {
                if (enemyManager != null && enemyManager.IsInitialized())
                {
                    enemyManager.ApplyLevelModifiers(player.Lvl);
                }

                if (currentEnemy != null && !currentEnemy.IsDead)
                {
                    currentEnemy.ApplyModifiers(player.Lvl);
                }

                UpdateAllBindings();
            }
            else
            {
                MessageBox.Show("Not enough gold for upgrade!", "Upgrade Failed",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Добавлено: улучшение перезарядки
        private void UpgradeCooldownButton_Click(object sender, RoutedEventArgs e)
        {
            if (player.TryUpgradeCooldown())
            {
                UpdateAllBindings();
            }
            else
            {
                MessageBox.Show("Not enough gold for cooldown upgrade!", "Upgrade Failed",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void NextEnemyButton_Click(object sender, RoutedEventArgs e)
        {
            SpawnNextEnemy();
            UpdateAllBindings();
        }

        private void UpdateAllBindings()
        {
            PlayerGold = $"Players gold: {player.Gold}";
            PlayerDamage = $"Players damage: {player.Damage}";
            PlayerLevel = $"Level: {player.Lvl}";
            UpgradeButtonText = $"Upgrade Damage (Cost: {player.UpgradeCost})";
            UpgradeCooldownButtonText = $"Upgrade Cooldown (Cost: {50 + (player.Lvl * 25)})";

            UpdateEnemyUI();
        }

        private void UpdateEnemyUI()
        {
            if (currentEnemy != null)
            {
                EnemyName = $"Enemy name: {currentEnemy.Name}";
                EnemyHealth = $"Enemy hit point: {currentEnemy.CurrentHitPoints}/{currentEnemy.MaxHitPoints}";
                EnemyGoldReward = $"Gold from enemy: {currentEnemy.GoldReward}";

                // Загрузка изображения врага
                try
                {
                    string iconPath = Path.Combine(iconsBasePath, currentEnemy.IconName);
                    if (File.Exists(iconPath))
                    {
                        EnemyImage.Source = new BitmapImage(new Uri(iconPath));
                    }
                    else
                    {
                        // Поиск в других местах...
                        string[] possiblePaths = {
                        Path.Combine(Directory.GetCurrentDirectory(), currentEnemy.IconName),
                        Path.Combine(Directory.GetCurrentDirectory(), "Icons", currentEnemy.IconName),
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Icons", currentEnemy.IconName)
                    };

                        bool found = false;
                        foreach (string path in possiblePaths)
                        {
                            if (File.Exists(path))
                            {
                                EnemyImage.Source = new BitmapImage(new Uri(path));
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            EnemyImage.Source = null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading image: {ex.Message}");
                    EnemyImage.Source = null;
                }

                // Обновление прогресс-бара
                try
                {
                    double maxHealth = currentEnemy.MaxHitPoints.ToDouble();
                    double currentHealth = currentEnemy.CurrentHitPoints.ToDouble();

                    if (maxHealth > 0)
                    {
                        EnemyHealthBar.Value = (currentHealth / maxHealth) * 100;
                    }
                    else
                    {
                        EnemyHealthBar.Value = 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error updating health bar: {ex.Message}");
                    EnemyHealthBar.Value = 0;
                }
            }
            else
            {
                EnemyName = "Enemy name: None";
                EnemyHealth = "Enemy hit point: 0/0";
                EnemyGoldReward = "Gold from enemy: 0";
                EnemyHealthBar.Value = 0;
                EnemyImage.Source = null;
            }
        }

        private void RepeatButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentEnemy != null && !currentEnemy.IsDead)
            {
                currentEnemy.RestoreHealth();
                UpdateEnemyUI();
            }
        }

        private string SelectJsonFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            openFileDialog.Title = "Select enemies JSON file";
            openFileDialog.InitialDirectory = Directory.GetCurrentDirectory();

            if (openFileDialog.ShowDialog() == true)
            {
                return openFileDialog.FileName;
            }

            return null;
        }
        private void SaveGameButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var gameState = new GameState(player, enemiesDefeated);
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                saveFileDialog.DefaultExt = ".json";
                saveFileDialog.FileName = "game_save.json";

                if (saveFileDialog.ShowDialog() == true)
                {
                    gameSaver.Save(gameState, saveFileDialog.FileName);
                    MessageBox.Show("Game progress saved successfully!", "Success",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving game: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadGameButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                openFileDialog.DefaultExt = ".json";

                if (openFileDialog.ShowDialog() == true)
                {
                    GameState gameState = gameSaver.Load(openFileDialog.FileName);

                    // Восстанавливаем состояние игрока через новый метод
                    player.LoadState(
                        gameState.PlayerLevel,
                        new BigNumber(gameState.PlayerGold),
                        new BigNumber(gameState.PlayerBaseDamage),
                        new BigNumber(gameState.PlayerUpgradeCost),
                        gameState.PlayerTimeBeforeClick
                    );
                    enemiesDefeated = gameState.EnemiesDefeated;

                    // Обновляем модификаторы врагов
                    if (enemyManager != null && enemyManager.IsInitialized())
                    {
                        enemyManager.ApplyLevelModifiers(player.Lvl);
                    }

                    UpdateAllBindings();
                    MessageBox.Show("Game progress loaded successfully!", "Success",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading game: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}