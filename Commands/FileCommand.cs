/// <summary>
/// Abstract intermediate class for file commands
/// </summary>
public abstract class FileCommand(string name, string description) : Command(name, description)
{
    private const int MaxLines = 20;
    private const int MaxAllowedSize = 5 * 1024 * 1024;

    private StreamReader _file = new StreamReader(new MemoryStream());
    private long _size;
    private int _lineCount;

    protected void PrintFile(string path)
    {
        if (OpenFile(path))
        {
            while (true)
            {
                var line = _file.ReadLine();
                if (line != null)
                {
                    Console.WriteLine(line);
                }
                else
                {
                    break;
                }
            }
            CloseFile();
        }
    }

    protected void PrintPaged(string path)
    {
        if (OpenFile(path))
        {
            while (true)
            {
                var line = _file.ReadLine();
                if (line != null)
                {
                    Console.WriteLine(line);

                    if (++_lineCount % MaxLines == 0)
                    {
                        Console.WriteLine("-- More -- (press Enter to continue)");
                        Console.Out.Flush();
                        Console.ReadKey();
                    }
                }
                else
                {
                    break;
                }
            }

            if (_lineCount == 0)
            {
                Logger.LogError($"File is empty or unreadable: {path}");
            }
            CloseFile();
        }
    }

    private bool OpenFile(string path)
    {
        var fileOpened = false;

        if (File.Exists(path))
        {
            _size = new FileInfo(path).Length;

            if (_size <= MaxAllowedSize)
            {
                try
                {
                    _file = new StreamReader(path);
                    Logger.Log(Logger.LogLevel.Info, "File Opened");
                    fileOpened = true;
                }
                catch (IOException ex)
                {
                    Logger.LogError($"Failed to open file: {path} Error: {ex.Message}");
                }
            }
            else
            {
                Logger.LogError($"File is too large to display (>5MB): {path}");
            }
        }
        else
        {
            Logger.LogError($"File doesn't exist: {path}");
        }

        if (!fileOpened)
        {
            Logger.Log(Logger.LogLevel.Warning, "OpenFile failed or was skipped");
        }

        return fileOpened;
    }

    private void CloseFile()
    {
        _file.Close();
        Logger.Log(Logger.LogLevel.Info, "File Closed");
    }
}