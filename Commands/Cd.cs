public class Cd : Command
{
    public Cd() :
        base("cd", "changes current working directory")
    {
        Logger.Log(Logger.LogLevel.Info, "CdCommand Created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count < 2)
        {
            Console.Error.WriteLine("Usage: cd <directory>");
            Logger.Log(Logger.LogLevel.Error, "Not enough arguments passed to cd");
            return;
        }

        var path = args[1];

        switch (string.IsNullOrEmpty(path))
        {
            case false:
            {
                if (path == ".")
                {
                    path = Path.GetDirectoryName(Directory.GetCurrentDirectory()) ?? Directory.GetCurrentDirectory();
                }

                if (Directory.Exists(path))
                {
                    Directory.SetCurrentDirectory(path);
                }
                else
                {
                    Console.Error.WriteLine($"cd: no such directory: {path}");
                    Logger.Log(Logger.LogLevel.Error, $"'{path}' path doesn't exist");
                }
                break;
            }
        }

        Logger.Log(Logger.LogLevel.Info, "CdCommand Executed");
    }
}