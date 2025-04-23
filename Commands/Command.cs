public abstract class Command
{
    protected string _name;
    protected string _description;

    protected Command(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public abstract void Execute(List<string> args);

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public string Description
    {
        get { return _description; }
        set { _description = value; }
    }
}