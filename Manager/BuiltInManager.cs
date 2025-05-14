/// <summary>
/// Registry That Creates Instances Of Commands Classes That Live For Lifetime Of Shell
/// </summary>
public class BuiltInManager
{
    private readonly SortedDictionary<string, Command> _registry = new SortedDictionary<string, Command>();

    public BuiltInManager()
    {
        _registry["echo"] = new Echo();
        _registry["cd"] = new Cd();
        _registry["cls"] = new Cls();
        _registry["pause"] = new Pause();
        _registry["whoami"] = new Whoami();
        _registry["type"] = new Type();
        _registry["more"] = new More();
        _registry["help"] = new Help(this);
    }

    public bool IsBuiltIn(string name)
    {
        return _registry.ContainsKey(name);
    }

    public Command? GetCommand(string name)
    {
        _registry.TryGetValue(name, out var command);
        return command;
    }

    public SortedDictionary<string, Command> GetAllCommands()
    {
        return _registry;
    }

    public void RegisterCommand(string name, Command command)
    {
        _registry[name] = command;
    }
}