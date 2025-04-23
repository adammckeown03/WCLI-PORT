public class Help : Command
{
    public Help() :
        base("help", "displays all available built-in comands")
    {
        Console.WriteLine("echo command created");
    }

    public override void Execute(List<string> args)
    {
        ;
    }
}