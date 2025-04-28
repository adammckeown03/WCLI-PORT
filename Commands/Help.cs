public class Help : Command
{
    private readonly BuiltInManager _manager;

    public Help(BuiltInManager manager) :
        base("help", "displays all available built-in comands")
    {
        _manager = manager;

        Console.WriteLine("echo command created");
    }

    public override void Execute(List<string> args)
    {
        Console.WriteLine("\nBUILT-IN COMMANDS\n==================");

        foreach (var kvp in _manager.GetAllCommands())
        {
            Command cmd = kvp.Value;

            Console.WriteLine($"{cmd.Name,-21} {cmd.Description}");
        }
    }
}