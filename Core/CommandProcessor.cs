public class CommandProcessor
{
    private readonly BuiltInManager _manager;

    private List<string> _tokens = new List<string>();

    public CommandProcessor(BuiltInManager manager)
    {
        _manager = manager;
    }

    public void TokeniseInput(string input)
    {
        _tokens.Clear();

        if (string.IsNullOrWhiteSpace(input))
        {
            return;
        }

        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            _tokens.Add(part);
        }
    }

    public void ProcessInput(string input)
    {
        TokeniseInput(input);

        string cmdName = _tokens[0];

        if (_manager.IsBuiltIn(cmdName))
        {
            Command? cmd = _manager.GetCommand(cmdName);
            if (cmd != null)
            {
                cmd.Execute(_tokens);
            }
        }
        else
        {
            Console.Error.WriteLine($"'{cmdName}' is not recognised as an internal command, operable program or batch file.\nType 'help' for usable commands.");
        }
    }
}