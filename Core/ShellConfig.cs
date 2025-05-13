namespace MyShell.Config
{
    /// <summary>
    /// Config File Values And Helper Methods
    /// </summary>
    public class ShellConfig
    {
        public string Version => "1.0.0";
        public string TextColour => "Green";
        public string BackgroundColour => "Black";
        public Dictionary<string, string> Aliases { get; init; } = new();
        public Dictionary<string, List<string>> Chains { get; init; } = new();

        private static ShellConfig ? _instance; //don't declare nullable things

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
    }
}