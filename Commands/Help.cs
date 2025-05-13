/// <summary>
/// Displays All Available Built-In Commands 
/// </summary>
public class Help : Command
{
    private readonly BuiltInManager _manager;

    public Help(BuiltInManager manager) :
        base("help", "displays all available built-in commands")
    {
        _manager = manager;

        Logger.Log(Logger.LogLevel.Info, "EchoCommand Created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine("\nBUILT-IN COMMANDS\n==================");

        foreach (var kvp in _manager.GetAllCommands())
        {
            var cmd = kvp.Value;

            Console.WriteLine($"{cmd.Name,-21} {cmd.Description}");
        }
        Logger.Log(Logger.LogLevel.Info, "HelpCommand Executed");
    }
}