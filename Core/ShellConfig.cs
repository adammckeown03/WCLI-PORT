namespace MyShell.Config
{
    /// <summary>
    /// Config File Values And Helper Methods
    /// </summary>
    public class ShellConfig
    {
        public string Version { get; init;  } = "1.0.0";
        public string TextColour { get; init;  } = "Green";
        public string BackgroundColour { get; init; } = "Black";
        public string ConfigPathYaml { get; init; } = "WCLI-PORT.yaml";
        public string ConfigPathJson { get; init; } = "WCLI-PORT.json";
        public string LogPath { get; init; } = "WCLI-PORT.log";
        public SortedDictionary<string, string> Aliases { get; init; } = new SortedDictionary<string, string>();
        public SortedDictionary<string, List<string>> Chains { get; init; } 
            = new SortedDictionary<string, List<string>>();

        private static readonly Lazy<ShellConfig> _instance = new(ShellConfigLoader.LoadDefault);

        public static ShellConfig Get()
        {
            return _instance.Value;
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

            if (Aliases.ContainsKey(alias))
            {
                Logger.Log(Logger.LogLevel.Debug, $"Alias used: '{alias}' -> '{Aliases[alias]}'");
                return Aliases[alias];
            }
            return alias;
        }

        public bool IsChainCommand(string name)
        {
            return Chains.ContainsKey(name);
        }

        public List<string> GetCommandChain(string name)
        {
            if (Chains.ContainsKey(name))
            {
                return Chains[name];
            }
            return new List<string>();
        }
    }
}