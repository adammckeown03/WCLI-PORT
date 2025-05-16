namespace MyShell.Config
{
    /// <summary>
    /// Config file values and helper methods
    /// </summary>
    public class ShellConfig
    {
        public string Version { get; init;  } = "1.0.0";
        public string TextColour { get; init;  } = "Green";
        public string BackgroundColour { get; init; } = "Black";
        public string ConfigPathYaml { get; init; } = "WCLI-PORT.yaml";
        public string ConfigPathJson { get; init; } = "WCLI-PORT.json";
        public string LogPath { get; init; } = "WCLI-PORT.log";

        public IDictionary<string, string> Aliases { get; init; } = new SortedDictionary<string, string>();
        public IDictionary<string, IEnumerable<string>> Chains { get; init; } 
            = new SortedDictionary<string, IEnumerable<string>>();

        private static readonly Lazy<ShellConfig> _instance = new(ShellConfigLoader.LoadDefault);

        public static ShellConfig Get()
        {
            return _instance.Value;
        }

        public string GetAlias(string alias)
        {
            var result = alias;

            if (Aliases.TryGetValue(alias, out var mapped))
            {
                result = mapped;
                Logger.Log(Logger.LogLevel.Debug, $"Alias used: '{alias}' -> '{mapped}'");
            }

            else if (Aliases.Count == 0)
            {
                Logger.Log(Logger.LogLevel.Warning, "Alias map is empty");
            }

            return result;
        }

        public IEnumerable<string> GetCommandChain(string name)
        {
            return Chains.TryGetValue(name, out var chain) ? chain : new List<string>();
        }
    }
}