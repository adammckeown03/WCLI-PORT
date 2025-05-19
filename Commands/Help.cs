/// <summary>
/// Displays all available built-in commands
/// </summary>
public class Help : Command
{
    private readonly BuiltInManager _manager;

    public Help(BuiltInManager manager) : base("help (alias : h)", "displays all available built-in commands")
    {
        _manager = manager;
        Logger.Log(Logger.LogLevel.Info, "EchoCommand Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        Console.WriteLine("\nBUILT-IN COMMANDS\n==================");

        foreach (var summary in _manager.GetCommandSummaries())
        {
            Console.WriteLine($"{summary.Name,-25} {summary.Description}");
        }
        Logger.Log(Logger.LogLevel.Info, "HelpCommand Executed");
    }
}