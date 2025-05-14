/// <summary>
/// Abstract Intermediate Class For File Commands
/// </summary>
public abstract class FileCommand(string name, string description) : Command(name, description)
{
    protected const int MaxLines = 20;
    private const int MaxAllowedSize = 5 * 1024 * 1024;

    private StreamReader _file = null!;
    private long _size;
    private int _lineCount;

    private void OpenFile(string path)
    {
        if (File.Exists(path))
        {
            _size = new FileInfo(path).Length;
            if (_size <= MaxAllowedSize)
            {
                try
                {
                    _file = new StreamReader(path);
                    Logger.Log(Logger.LogLevel.Info, "File Opened");
                    return;
                }
                catch (IOException ex)
                {
                    Console.Error.WriteLine($"Failed to open file: {path} Error: {ex.Message}");
                    return;
                }
            }
            Console.Error.WriteLine($"File is too large to display (>5MB): {path}");
            return;
        }
        Console.Error.WriteLine($"File doesn't exist: {path}");
    }


    private void CloseFile()
    {
        _file.Close();
        Logger.Log(Logger.LogLevel.Info, "File Closed");
    }

    protected void PrintFile(string path)
    {
        OpenFile(path);

        string? line;
        while ((line = _file.ReadLine()) != null)
        {
            Console.WriteLine(line);
        }
        CloseFile();
    }

    protected void PrintPaged (string path, int maxLines)
    {
        OpenFile(path);

        string? line;
        while ((line = _file.ReadLine()) != null)
        {
            Console.WriteLine(line);
            _lineCount++;

            if (_lineCount % MaxLines == 0)
            {
                Console.WriteLine("-- More -- (press Enter to continue)");
                Console.Out.Flush();
                Console.ReadKey();
            }
        }
        if (_lineCount == 0)
        {
            Console.Error.WriteLine($"File is empty or unreadable: {path}");
        }
        CloseFile();
    }
}