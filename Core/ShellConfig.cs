using System.Text.Json;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

public class ShellConfig
{
    public string Version { get; set; } = "1.0.0";
    public string Text_Colour { get; set; } = "Green";
    public string Background_Colour { get; set; } = "Black";
    public Dictionary<string, string> Aliases { get; set; } = new();
    public Dictionary<string, List<string>> Chains { get; set; } = new();

    private static ShellConfig? _instance;

    public static ShellConfig Get()
    {
        return _instance ??= ShellConfigLoader.Load();
    }

    public bool IsAlias(string alias)
    {
        return Aliases.ContainsKey(alias);
    }

    public string GetAlias(string alias)
    {
        if (Aliases.Count == 0)
        {
            Logger.Log(Logger.LogLevel.Warning, "Alias map is empty");
        }

        if (Aliases.TryGetValue(alias, out var mapped))
        {
            Logger.Log(Logger.LogLevel.Debug, $"Alias used: '{alias}' -> '{mapped}'");
            return mapped;
        }

        return alias;
    }

    public bool IsChainCommand(string name)
    {
        return Chains.ContainsKey(name);
    }

    public List<string> GetCommandChain(string name)
    {
        return Chains.TryGetValue(name, out var chain) ? chain : [];
    }

    public void ApplyConsoleColours()
    {
        Console.BackgroundColor = ParseColour(Background_Colour);
        Console.ForegroundColor = ParseColour(Text_Colour);
    }

    private ConsoleColor ParseColour(string value)
    {
        return Enum.TryParse<ConsoleColor>(value, true, out var color)
            ? color
            : ConsoleColor.Gray;
    }
}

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
                .WithNamingConvention(UnderscoredNamingConvention.Instance)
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

    public static void SaveYaml(ShellConfig config, string path)
    {
        var serializer = new SerializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();

        using var writer = new StreamWriter(path);
        serializer.Serialize(writer, config);
    }

    public static void SaveJson(ShellConfig config, string path)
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