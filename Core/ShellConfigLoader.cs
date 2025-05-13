using System.Text.Json;
using YamlDotNet.Serialization;

namespace MyShell.Config
{
    /// <summary>
    /// Loads & Saves Config Values For YAML & JSON, Creates Default Config File if File not Found
    /// </summary>
    public static class ShellConfigLoader
    {
        private static readonly string ConfigPathYaml = Path.Combine(ShellUtils.GetExecutableDirectory(), "WCLI-PORT.yaml");
        private static readonly string ConfigPathJson = Path.Combine(ShellUtils.GetExecutableDirectory(), "WCLI-PORT.json");

        public static ShellConfig Load()
        {
            if (File.Exists(ConfigPathYaml))
            {
                return LoadYaml(ConfigPathYaml);
            }

            if (File.Exists(ConfigPathJson))
            {
                return LoadJson(ConfigPathJson);
            }

            var defaultConfig = CreateDefaultConfig();
            SaveYaml(defaultConfig, ConfigPathYaml);
            SaveJson(defaultConfig, ConfigPathJson);

            Logger.Log(Logger.LogLevel.Info, $"Default config files created at {ConfigPathYaml} and {ConfigPathJson}");

            return defaultConfig;
        }

        private static ShellConfig LoadYaml(string path)
        {
            try
            {
                var deserializer = new DeserializerBuilder()
                    .Build();

                using var reader = new StreamReader(path);
                return deserializer.Deserialize<ShellConfig>(reader);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load YAML config: {ex.Message}");
                return new ShellConfig();
            }
        }

        private static ShellConfig LoadJson(string path)
        {
            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<ShellConfig>(json) ?? new ShellConfig();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load JSON config: {ex.Message}");
                return new ShellConfig();
            }
        }

        private static void SaveYaml(ShellConfig config, string path)
        {
            var serializer = new SerializerBuilder()
                .Build();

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
                Console.Error.WriteLine($"Failed to save JSON config: {ex.Message}");
            }
        }

        private static ShellConfig CreateDefaultConfig()
        {
            return new ShellConfig
            {
                Aliases = new Dictionary<string, string>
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
                Chains = new Dictionary<string, List<string>>
                {
                    { "hello", ["cls", "echo Welcome to MyShell!", "help"] },
                    { "bye", ["echo Thanks for using MyShell!", "quit"] }
                }
            };
        }
    }
}
