/// <summary>
/// Abstract Intermediate Class For File Commands
/// </summary>
public abstract class FileCommand(string name, string description) : Command(name, description)
{
    protected const int _maxLines = 20;
    private StreamReader? _file;
    private const int _maxAllowedSize = 5 * 1024 * 1024;
    private long _size;
    private string? _line;
    private int _lineCount;

    private void OpenFile(string path)
    {
        if (File.Exists(path))
        {
            _size = new FileInfo(path).Length;

            if (_size <= _maxAllowedSize)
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
        if (_file != null)
        {
            _file.Close();

            Logger.Log(Logger.LogLevel.Info, "File Closed");
        }
    }

    protected void PrintFile(string path)
    {
        OpenFile(path);

        if (_file != null)
        {
            while ((_line = _file.ReadLine()) != null)
            {
                Console.WriteLine(_line);
            }
        }
        CloseFile();
    }

    protected void PrintPaged (string path, int maxLines)
    {
        OpenFile(path);

        if (_file != null)
        {
            while ((_line = _file.ReadLine()) != null)
            {
                Console.WriteLine(_line);

                _lineCount++;

                if (_lineCount % _maxLines == 0)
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
        }
        CloseFile();
    }
}