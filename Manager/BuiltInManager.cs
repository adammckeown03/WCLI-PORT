public class BuiltInManager
{
    private Dictionary<string, Command> _registry = new Dictionary<string, Command>();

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

    public Command? GetCommand(string name)
    {
        _registry.TryGetValue(name, out var command);
        return command;
    }

    public Dictionary<string, Command> GetAllCommands()
    {
        return _registry;
    }
}