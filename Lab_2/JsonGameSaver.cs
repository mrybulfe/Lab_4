using System.IO;
using System.Text.Json;

namespace Lab_2
{
    public class JsonGameSaver : ISaveList<GameState>
    {
        private readonly JsonSerializerOptions _options;

        public JsonGameSaver()
        {
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public GameState Load(string path)
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<GameState>(json, _options) ?? new GameState();
            }
            return new GameState();
        }

        public void Save(GameState data, string path)
        {
            string json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(path, json);
        }
    }
}