using System.IO;

public abstract class FileCommand : Command
{
    protected int _maxLines = 20;
    private StreamReader? _file;
    private int _maxAllowedSize = 5 * 1024 * 1024;
    private long _size;
    private string? _line;
    private int _lineCount = 0;

    protected FileCommand(string name, string description) :
        base(name, description) { }

    protected bool FileExists(string path)
    {
        return File.Exists(path);
    }

    protected bool OpenFile(string path)
    {
        if (!File.Exists(path))
        {
            Console.Error.WriteLine($"File doesn't exist: {path}");
            return false;
        }

        _size = new FileInfo(path).Length;

        if (_size > _maxAllowedSize)
        {
            Console.Error.WriteLine($"File is too large to display {path}");
            return false;
        }

        try
        {
            _file = new StreamReader(path);
            return true;
        }
        catch (IOException ex)
        {
            Console.Error.WriteLine($"Failed to open file: {path} Error {ex.Message}");
            return false;
        }
    }

    protected void CloseFile()
    {
        if (_file != null)
        {
            _file.Close();

            Console.WriteLine("File Closed");
        }
    }

    protected void printFile(string path)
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

    protected void printPaged (string path, int _maxLines)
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