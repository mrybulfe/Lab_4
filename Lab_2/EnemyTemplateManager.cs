using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Lab_2
{
    public class EnemyTemplateManager
    {
        private List<EnemyTemplate> templates;
        private Random random;
        private string jsonFilePath; // Путь к JSON файлу

        public EnemyTemplateManager()
        {
            templates = new List<EnemyTemplate>();
            random = new Random();
            jsonFilePath = Path.Combine(Directory.GetCurrentDirectory(), "enemies.json");
        }
        public List<EnemyTemplate> GetAllTemplates()
        {
            return new List<EnemyTemplate>(templates);
        }
        public void LoadTemplates()
        {
            Console.WriteLine($"Attempting to load templates from: {jsonFilePath}");

            // Пробуем загрузить из JSON файла
            if (File.Exists(jsonFilePath))
            {
                LoadFromJson();
                Console.WriteLine($"Successfully loaded templates from: {jsonFilePath}");
            }
            else
            {
                // Если файла нет, создаем тестовые данные
                Console.WriteLine($"File not found: {jsonFilePath}");
                CreateDefaultTemplates();

                // Пробуем создать файл с шаблонами по умолчанию
                try
                {
                    SaveTemplatesToJson();
                    Console.WriteLine($"Created default templates file at: {jsonFilePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to create templates file: {ex.Message}");
                }
            }

            NormalizeChances();
        }
        private void LoadFromJson()
        {
            try
            {
                string jsonString = File.ReadAllText(jsonFilePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                };

                var loadedTemplates = JsonSerializer.Deserialize<List<EnemyTemplate>>(jsonString, options);

                if (loadedTemplates != null && loadedTemplates.Any())
                {
                    templates = loadedTemplates;
                    Console.WriteLine($"Loaded {templates.Count} enemies from JSON file.");

                    // Выводим информацию о загруженных противниках для отладки
                    foreach (var template in templates)
                    {
                        Console.WriteLine($"- {template.Name}: {template.BaseLife} HP, {template.SpawnChance}% chance");
                    }
                }
                else
                {
                    Console.WriteLine("JSON file is empty, creating default templates.");
                    CreateDefaultTemplates();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading JSON: {ex.Message}");
                Console.WriteLine("Creating default templates.");
                CreateDefaultTemplates();
            }
        }

        private void CreateDefaultTemplates()
        {
            // Создаем тестовые данные, если JSON файл не найден или поврежден
            templates.Add(new EnemyTemplate("Bird", "bird.png", 11, 11, 1.1, 0.3, 1.1));
            templates.Add(new EnemyTemplate("Rat", "rat.png", 15, 13, 1.2, 0.25, 1.15));
            templates.Add(new EnemyTemplate("Goblin", "goblin.png", 25, 20, 1.3, 0.2, 1.2));
            templates.Add(new EnemyTemplate("Orc", "orc.png", 40, 35, 1.4, 0.15, 1.25));
            templates.Add(new EnemyTemplate("Dragon", "dragon.png", 100, 100, 1.5, 0.1, 1.3));

            Console.WriteLine("Created default templates");
        }

        // Метод для установки пути к JSON файлу
        public void SetJsonFilePath(string path)
        {
            jsonFilePath = path;
            Console.WriteLine($"JSON path set to: {jsonFilePath}");
        }

        private void NormalizeChances()
        {
            double sum = templates.Sum(t => t.SpawnChance);

            for (int i = 0; i < templates.Count; i++)
            {
                templates[i].SpawnChance /= sum;
            }
        }

        public Enemy GetRandomEnemy()
        {
            double chance = random.NextDouble();
            double sum = 0;

            foreach (var template in templates)
            {
                sum += template.SpawnChance;
                if (chance <= sum)
                {
                    return new Enemy(
                        template.Name,
                        template.IconName,
                        template.BaseLife,
                        template.BaseGold,
                        template.LifeModifier,
                        template.SpawnChance,
                        template.GoldModifier
                    );
                }
            }

            // Возвращаем первого противника, если что-то пошло не так
            var firstTemplate = templates.First();
            return new Enemy(
                firstTemplate.Name,
                firstTemplate.IconName,
                firstTemplate.BaseLife,
                firstTemplate.BaseGold,
                firstTemplate.LifeModifier,
                firstTemplate.SpawnChance,
                firstTemplate.GoldModifier
            );
        }
        private void SaveTemplatesToJson()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                string jsonString = JsonSerializer.Serialize(templates, options);
                File.WriteAllText(jsonFilePath, jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving templates to JSON: {ex.Message}");
            }
        }
    }
}