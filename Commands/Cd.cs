using System.IO;

public class Cd : Command
{
    public Cd() :
        base("cd", "changes current working directory")
    {
        Console.WriteLine("cd command created");
    }

    public override void Execute(List<string> args)
    {
        if (args.Count < 2)
        {
            Console.Error.WriteLine("Usage: cd <directory>");
            return;
        }

        string path = args[1];

        if (!string.IsNullOrEmpty(path))
        {
            if (path == ".")
            {
                path = Path.GetDirectoryName(Directory.GetCurrentDirectory().ToString()) ?? Directory.GetCurrentDirectory().ToString();
            }

            if (path != null || Directory.Exists(path))
            {
                Directory.SetCurrentDirectory(path);
            }
            else
            {
                Console.Error.WriteLine($"cd: no such directory: {path}");
            }
        }
    }
}