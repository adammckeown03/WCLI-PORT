// ShellConfigLoader.cs
using System.Text.Json;
using YamlDotNet.Serialization;

namespace MyShell.Config
{
    /// <summary>
    /// Loads & Saves Config Values For YAML & JSON, Creates Default Config File if File not Found
    /// </summary>
    public static class ShellConfigLoader
    {
        private const string DefaultJsonConfig = "WCLI-PORT.json";

        public static ShellConfig LoadDefault()
        {
            return Load(DefaultJsonConfig);
        }

        public static ShellConfig Load(string path)
        {
            if (File.Exists(path))
            {
                if (path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                {
                    return LoadJson(path);
                }
                if (path.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase) || 
                    path.EndsWith(".yml", StringComparison.OrdinalIgnoreCase))
                {
                    return LoadYaml(path);
                }
            }

            var defaultConfig = CreateDefaultConfig();
            SaveYaml(defaultConfig, defaultConfig.ConfigPathYaml);
            SaveJson(defaultConfig, defaultConfig.ConfigPathJson);

            Logger.Log(Logger.LogLevel.Info, $"Default config files created at {defaultConfig.ConfigPathYaml} & " +
                                             $"{defaultConfig.ConfigPathJson}");
            return defaultConfig;
        }

        private static ShellConfig LoadYaml(string path)
        {
            try
            {
                var yaml = File.ReadAllText(path);
                var deserializer = new DeserializerBuilder().Build();
                return deserializer.Deserialize<ShellConfig>(yaml);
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
                Console.Error.WriteLine($"Failed to save JSON config: {ex.Message}");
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
                Chains = new SortedDictionary<string, List<string>>
                {
                    { "hello", new List<string> { "cls", "echo Welcome to MyShell!", "help" } },
                    { "bye", new List<string> { "echo Thanks for using MyShell!", "quit" } }
                }
            };
        }
    }
}