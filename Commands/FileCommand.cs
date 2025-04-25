using System.IO;

public class FileCommand //: Command
{
    private StreamReader? _file;
    private int _maxAllowedSize = 5 * 1024 * 1024;
    private long _size;
    private string? _line;
    private int _lineCount = 0;
    private int _maxLines = 20;

    public FileCommand(/*string name, string description*/) { } //:
       // base(name, description) { }

    public bool FileExists(string path)
    {
        return File.Exists(path);
    }

    public bool OpenFile(string path)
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

    public void CloseFile()
    {
        if (_file != null)
        {
            _file.Close();

            Console.WriteLine("File Closed");
        }
    }

    public void printFile(string path)
    {
        if (_file != null)
        {
            while ((_line = _file.ReadLine()) != null)
            {
                Console.WriteLine(_line);
            }
        }
        CloseFile();
    }

    public void printPaged (string path)
    {
        if (_file != null)
        {
            while ((_line = _file.ReadLine()) != null)
            {
                Console.WriteLine(_line);

                _lineCount++;
            }

            if (_lineCount % _maxLines == 0)
            {
                Console.WriteLine("-- More -- (press Enter to continue)");
                Console.Out.Flush();
                Console.ReadKey();
            }

            if (_lineCount == 0)
            {
                Console.Error.WriteLine($"File is empty or unreadable: {path}");
            }

        }
    }
}