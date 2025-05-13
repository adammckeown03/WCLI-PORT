using MyShell.Config;

/// <summary>
/// Tokenises & Processes User Input
/// </summary>
public class CommandProcessor(BuiltInManager manager)
{
    private readonly List<string> _tokens = [];

    private void TokeniseInput(string input)
    {
        _tokens.Clear();

        if (!string.IsNullOrWhiteSpace(input))
        {
            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                _tokens.Add(part);
            }
        }
    }

    public void ProcessInput(string input)
    {
        TokeniseInput(input);

        var config = ShellConfig.Get();

        if (HandleChainedCommand(_tokens[0], config))
        {
            return;
        }

        if (config.IsAlias(_tokens[0]))
        {
            _tokens[0] = config.GetAlias(_tokens[0]);
        }

        var cmdName = _tokens[0];
        if (manager.IsBuiltIn(cmdName))
        {
            var cmd = manager.GetCommand(cmdName);
            cmd?.Execute(_tokens);
        }
        else
        {
            Console.Error.WriteLine($"'{cmdName}' is not recognised as an internal command, operable program or batch file.\nType 'help' for usable commands.");
            Logger.Log(Logger.LogLevel.Error, $"{cmdName} Unknown Command Detected");
        }
    }

    private bool HandleChainedCommand(string name, ShellConfig config)
    {
        if (!config.IsChainCommand(name))
        {
            return false;
        }

        var chain = config.GetCommandChain(name);
        foreach (var cmd in chain)
        {
            Logger.Log(Logger.LogLevel.Debug, $"Executing Chained Command: {cmd}");
            ProcessInput(cmd);
        }
        return true;
    }
}