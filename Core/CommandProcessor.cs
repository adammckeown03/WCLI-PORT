public class CommandProcessor(BuiltInManager manager)
{
    private readonly List<string> _tokens = [];

    public void TokeniseInput(string input)
    {
        _tokens.Clear();

        if (!string.IsNullOrWhiteSpace(input))
        {
            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                _tokens.Add(part);
            }
        }
    }

    public void ProcessInput(string input)
    {
        TokeniseInput(input);

        var cmdName = _tokens[0];

        if (manager.IsBuiltIn(cmdName))
        {
            var cmd = manager.GetCommand(cmdName);
            cmd?.Execute(_tokens);
        }
        else
        {
            Console.Error.WriteLine($"'{cmdName}' is not recognised as an internal command, operable program or batch file.\nType 'help' for usable commands.");
            Logger.Log(Logger.LogLevel.Error, $"{cmdName} Unknown Command Detected");
        }
    }
}