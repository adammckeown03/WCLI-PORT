/// <summary>
/// Changes current working directory
/// </summary>
public class Cd : Command
{
    public Cd() : base("cd", "changes current working directory")
    {
        Logger.Log(Logger.LogLevel.Info, "CdCommand Created");
    }

    public override void Execute(IEnumerable<string> args)
    {
        var list = args.ToList();
        if (list.Count >= 2)
        {
            var path = list[1];
            if (!string.IsNullOrEmpty(path))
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
                    Logger.LogError($"'{path}' path doesn't exist");
                }
            }
            Logger.Log(Logger.LogLevel.Info, "CdCommand Executed");
        }
        else
        {
            Logger.LogError("Not enough arguments - Usage: cd <directory>");
        }
    }
}