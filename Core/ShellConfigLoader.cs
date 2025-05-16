using System.Text.Json;
using YamlDotNet.Serialization;

namespace MyShell.Config
{
    /// <summary>
    /// Loads & saves config values for yaml & json. Creates default config file if file is not found.
    /// </summary>
    public static class ShellConfigLoader
    {
        private const string DefaultJsonConfig = "WCLI-PORT.json";

        public static ShellConfig LoadDefault()
        {
            return Load(DefaultJsonConfig);
        }

        private static ShellConfig Load(string path)
        {
            ShellConfig config;

            var configExists = File.Exists(path);
            var isJson = path.EndsWith(".json", StringComparison.OrdinalIgnoreCase);
            var isYaml = path.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase) ||
                          path.EndsWith(".yml", StringComparison.OrdinalIgnoreCase);

            switch (configExists)
            {
            case true when isJson: config = LoadJson(path); break;
            case true when isYaml: config = LoadYaml(path); break;
            default:
                config = CreateDefaultConfig();

                SaveYaml(config, config.ConfigPathYaml);
                SaveJson(config, config.ConfigPathJson);
                break;
            }

            return config;
        }

        private static ShellConfig LoadYaml(string path)
        {
            ShellConfig config;
            try
            {
                var yaml = File.ReadAllText(path);
                var deserializer = new DeserializerBuilder().Build();
                config = deserializer.Deserialize<ShellConfig>(yaml);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to load YAML config: {ex.Message}");
                config = CreateDefaultConfig();
            }

            return config;
        }

        private static ShellConfig LoadJson(string path)
        {
            ShellConfig config;
            try
            {
                var json = File.ReadAllText(path);
                config = JsonSerializer.Deserialize<ShellConfig>(json) ?? CreateDefaultConfig();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to load JSON config: {ex.Message}");
                config = CreateDefaultConfig();
            }

            return config;
        }

        private static void SaveYaml(ShellConfig config, string path)
        {
            var serializer = new SerializerBuilder().Build();
            using var writer = new StreamWriter(path);
            serializer.Serialize(writer, config);
        }

        private static void SaveJson(ShellConfig config, string path)
        {
            try
            {
                var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to save JSON config: {ex.Message}");
            }
        }

        private static ShellConfig CreateDefaultConfig()
        {
            return new ShellConfig
            {
                Aliases = new SortedDictionary<string, string>
                {
                    { "clear", "cls" },
                    { "q", "quit" },
                    { "h", "help" },
                    { "p", "pause" },
                    { "e", "echo" },
                    { "m", "more" },
                    { "t", "type" },
                    { "who", "whoami" }
                },

                Chains = new SortedDictionary<string, IEnumerable<string>>
                {
                    { "hello", ["cls", "echo Welcome to MyShell!", "help"] },
                    { "bye", ["echo Thanks for using MyShell!", "quit"] }
                }
            };
        }
    }
}