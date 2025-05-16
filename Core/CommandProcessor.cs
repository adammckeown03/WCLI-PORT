using MyShell.Config;

/// <summary>
/// Tokenises & processes user input
/// </summary>
public class CommandProcessor
{
    private readonly BuiltInManager _manager;

    public CommandProcessor(BuiltInManager manager)
    {
        _manager = manager;
    }

    public void ProcessInput(string input)
    {
        var config = ShellConfig.Get();
        var args = TokeniseInput(input).ToList();

        var commandHandled = false;
        var cmdName = args.Count > 0 ? config.GetAlias(args[0]) : string.Empty;

        if (args.Count > 0)
        {
            if (HandleChainedCommand(cmdName, config))
            {
                commandHandled = true;
            }
            else if (_manager.IsBuiltIn(cmdName))
            {
                var cmd = _manager.GetCommand(cmdName);
                if (cmd != null)
                {
                    cmd.Execute(args);
                }
                commandHandled = true;
            }
            else
            {
                Logger.LogError($"'{cmdName}' is not recognised as an internal command, " +
                                        $"operable program or batch file.\nType 'help' for usable commands.");
            }
        }
        else
        {
            Logger.Log(Logger.LogLevel.Debug, "No input provided.");
        }

        if (!commandHandled && args.Count > 0)
        {
            Logger.Log(Logger.LogLevel.Debug, "Command was not handled.");
        }
    }

    private IEnumerable<string> TokeniseInput(string input)
    {
        IEnumerable<string> tokens = Enumerable.Empty<string>();

        if (!string.IsNullOrWhiteSpace(input))
        {
            tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        return tokens;
    }


    private bool HandleChainedCommand(string name, ShellConfig config)
    {
        var commandHandled = false;
        var chain = config.GetCommandChain(name).ToList();

        if (chain.Count != 0)
        {
            foreach (var cmd in chain)
            {
                Logger.Log(Logger.LogLevel.Debug, $"Executing Chained Command: {cmd}");
                ProcessInput(cmd);
            }
            commandHandled = true;
        }

        return commandHandled;
    }
}