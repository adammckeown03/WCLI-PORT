using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<string> inputArgs = new List<string> { "Hello", "from", "EchoCommand!" };

        Echo echo = new Echo();

        echo.Execute(inputArgs);

        Console.WriteLine("EchoCommand test complete.");
    }
}