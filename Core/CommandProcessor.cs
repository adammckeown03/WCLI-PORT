using MyShell.Config;

/// <summary>
/// Tokenises & Processes User Input
/// </summary>
public class CommandProcessor
{
    private readonly BuiltInManager _manager;
    private readonly List<string> _tokens = new List<string>();

    public CommandProcessor(BuiltInManager manager)
    {
        _manager = manager;
    }

    public void ProcessInput(string input)
    {
        TokeniseInput(input);
        var config = ShellConfig.Get();

        if (_tokens.Count == 0)
        {
            return;
        }

        var cmdName = _tokens[0];
        if (HandleChainedCommand(cmdName, config))
        {
            return;
        }
        if (config.IsAlias(cmdName))
        {
            cmdName = config.GetAlias(_tokens[0]);
        }

        if (_manager.IsBuiltIn(cmdName))
        {
            var cmd = _manager.GetCommand(cmdName);
            cmd?.Execute(_tokens);
        }
        else
        {
            Console.Error.WriteLine(
                $"'{cmdName}' is not recognised as an internal command, operable program or batch file.\n" +
                $"Type 'help' for usable commands.");
            Logger.Log(Logger.LogLevel.Error, $"{cmdName} Unknown Command Detected");
        }
    }

    private void TokeniseInput(string input)
    {
        _tokens.Clear();

        if (!string.IsNullOrWhiteSpace(input))
        {
            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _tokens.AddRange(parts);
        }
    }

    private bool HandleChainedCommand(string name, ShellConfig config)
    {
        if (config.IsChainCommand(name))
        {
            var chain = config.GetCommandChain(name);
            foreach (var cmd in chain)
            {
                Logger.Log(Logger.LogLevel.Debug, $"Executing Chained Command: {cmd}");
                ProcessInput(cmd);
            }
            return true;
        }
        return false;
    }
}
