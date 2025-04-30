public abstract class Command(string name, string description)
{
    protected string _name = name;
    protected string _description = description;

    public abstract void Execute(List<string> args);

    public string Name
    {
        get => _name;
        set => _name = value;
    }

    public string Description
    {
        get => _description;
        set => _description = value;
    }
}