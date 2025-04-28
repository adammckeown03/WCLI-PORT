class Program
{
    static void Main(string[] args)
    {
        /*
        List<string> inputArgs = new List<string> { "cd", "." };
        List<string> inputArgs2 = new List<string> { "cd", "net8.0" };
        List<string> inputArgs3 = new List<string> { "type", "WCLI-PORT.yaml" };
        List<string> inputArgs4 = new List<string> { "more", "WCLI-PORT.yaml" };
        List<string> inputArgs5 = new List<string> { "help" };

        Echo echo = new Echo();
        echo.Execute(inputArgs);
        Console.WriteLine("EchoCommand test complete.");

        Pause pause = new Pause();
        pause.Execute(inputArgs);
        Console.WriteLine("PauseCommand test complete.");

        Cls cls = new Cls();
        cls.Execute(inputArgs);
        Console.WriteLine("ClsCommand test complete.");

        Console.WriteLine(Directory.GetCurrentDirectory());
        Cd cd = new Cd();
        cd.Execute(inputArgs);
        Console.WriteLine(Directory.GetCurrentDirectory());
        cd.Execute(inputArgs2);
        Console.WriteLine(Directory.GetCurrentDirectory());
        Console.WriteLine("CdCommand test complete.");

        Whoami whomai = new Whoami();
        whomai.Execute(inputArgs);
        Console.WriteLine("WhoamiCommand test complete.");

        Type type = new Type();
        type.Execute(inputArgs3);
        Console.WriteLine("TypeCommand test complete.");

        More more = new More();
        more.Execute(inputArgs4);
        Console.WriteLine("MoreCommand test complete");

        Help help = new Help(manager);
        help.Execute(inputArgs5);
        Console.WriteLine("HelpCommand test completed");
        */

        BuiltInManager manager = new BuiltInManager();
        CommandProcessor processor = new CommandProcessor(manager);
        ShellEngine shell = new ShellEngine(processor, manager);

        shell.run();
    }
}