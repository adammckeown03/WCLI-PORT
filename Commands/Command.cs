/// <summary>
/// Abstract base class for commands
/// </summary>
public abstract class Command
{
    public string Name { get; }
    public string Description { get; }

    protected Command(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public abstract void Execute(IEnumerable<string> args);
}