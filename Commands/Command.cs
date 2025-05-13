public abstract class Command
{
    public string Name { get; protected set; }
    public string Description { get; protected set;}

    protected Command(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public abstract void Execute(List<string> args);
}