

using System.Text;

public interface INotifier
{
    void Send(string message);
}

public class BaseNotifier : INotifier
{
    private readonly List<string> _recipients;

    public BaseNotifier(List<string> recipients)
    {
        _recipients = recipients;
    }

    public void Send(string message)
    {
        Console.WriteLine($"Базовое уведомление отправлено получателям: {string.Join(", ", _recipients)}");
        Console.WriteLine($"Сообщение: {message}");
    }
}

public abstract class NotifierDecorator : INotifier
{
    protected readonly INotifier _wrapped;

    protected NotifierDecorator(INotifier notifier)
    {
        _wrapped = notifier;
    }

    public virtual void Send(string message)
    {
        _wrapped.Send(message);
    }
}

public class EmailNotifier : NotifierDecorator
{
    public EmailNotifier(INotifier notifier) : base(notifier) { }

    public override void Send(string message)
    {
        base.Send(message);
        Console.WriteLine($"Email уведомление отправлено");
    }
}

public class SMSNotifier : NotifierDecorator
{
    public SMSNotifier(INotifier notifier) : base(notifier) { }

    public override void Send(string message)
    {
        base.Send(message);
        Console.WriteLine($"SMS уведомление отправлено");
    }
}

public class EncryptedNotifier : NotifierDecorator
{
    public EncryptedNotifier(INotifier notifier) : base(notifier) { }

    public override void Send(string message)
    {
        var encryptedMessage = Encrypt(message);
        base.Send(encryptedMessage);
        Console.WriteLine("Сообщение зашифровано");
    }

    private string Encrypt(string message)
    {
        char[] chars = message.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            chars[i] = (char)(chars[i] + 1);
        }
        return new string(chars);
    }
}

public class LoggingNotifier : NotifierDecorator
{
    public LoggingNotifier(INotifier notifier) : base(notifier) { }

    public override void Send(string message)
    {
        Log($"Отправка сообщения: {message}");
        base.Send(message);
        Log("Сообщение успешно отправлено");
    }

    private void Log(string logMessage)
    {
        Console.WriteLine($"[LOG] {DateTime.Now}: {logMessage}");
    }
}




public struct Rectangle
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public Rectangle(int x, int y, int width, int height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public override string ToString()
    {
        return $"X:{X}, Y:{Y}, Width:{Width}, Height:{Height}";
    }
}

public interface IGraphic
{
    void Draw();
    void Move(int x, int y);
    Rectangle GetBounds();
}

public class Circle : IGraphic
{
    private double _radius;
    private int _x;
    private int _y;

    public Circle(int x, int y, double radius)
    {
        _x = x;
        _y = y;
        _radius = radius;
    }

    public void Draw()
    {
        Console.WriteLine($"Рисую круг в точке ({_x}, {_y}) с радиусом {_radius}");
    }

    public void Move(int x, int y)
    {
        _x += x;
        _y += y;
        Console.WriteLine($"Круг перемещен. Новая позиция: ({_x}, {_y})");
    }

    public Rectangle GetBounds()
    {
        return new Rectangle(
            _x - (int)_radius,
            _y - (int)_radius,
            (int)(_radius * 2),
            (int)(_radius * 2)
        );
    }
}

public class RectangleGraphic : IGraphic
{
    private int _width;
    private int _height;
    private int _x;
    private int _y;

    public RectangleGraphic(int x, int y, int width, int height)
    {
        _x = x;
        _y = y;
        _width = width;
        _height = height;
    }

    public void Draw()
    {
        Console.WriteLine($"Рисую прямоугольник в точке ({_x}, {_y}) размером {_width}x{_height}");
    }

    public void Move(int x, int y)
    {
        _x += x;
        _y += y;
        Console.WriteLine($"Прямоугольник перемещен. Новая позиция: ({_x}, {_y})");
    }

    public Rectangle GetBounds()
    {
        return new Rectangle(_x, _y, _width, _height);
    }
}

public class GraphicGroup : IGraphic
{
    private List<IGraphic> _graphics = new List<IGraphic>();
    private string _name;

    public GraphicGroup(string name)
    {
        _name = name;
    }

    public void Add(IGraphic graphic)
    {
        _graphics.Add(graphic);
        Console.WriteLine($"Элемент добавлен в группу '{_name}'");
    }

    public void Remove(IGraphic graphic)
    {
        _graphics.Remove(graphic);
        Console.WriteLine($"Элемент удален из группы '{_name}'");
    }

    public void Draw()
    {
        Console.WriteLine($"\n--- Рисую группу '{_name}' (содержит {_graphics.Count} элементов) ---");
        foreach (var graphic in _graphics)
        {
            graphic.Draw();
        }
        Console.WriteLine($"--- Конец группы '{_name}' ---\n");
    }

    public void Move(int x, int y)
    {
        Console.WriteLine($"Перемещаю группу '{_name}' на ({x}, {y})");
        foreach (var graphic in _graphics)
        {
            graphic.Move(x, y);
        }
    }

    public Rectangle GetBounds()
    {
        if (!_graphics.Any())
            return new Rectangle(0, 0, 0, 0);

        var bounds = _graphics.Select(g => g.GetBounds()).ToList();

        int minX = bounds.Min(b => b.X);
        int minY = bounds.Min(b => b.Y);
        int maxX = bounds.Max(b => b.X + b.Width);
        int maxY = bounds.Max(b => b.Y + b.Height);

        return new Rectangle(minX, minY, maxX - minX, maxY - minY);
    }
}




public class Scanner
{
    public byte[] Scan(string filePath)
    {
        Console.WriteLine($"Сканирование документа: {filePath}");

        if (File.Exists(filePath))
        {
            return File.ReadAllBytes(filePath);
        }

        return Encoding.UTF8.GetBytes($"Test document content from {filePath}");
    }

    public string DetectFileType(string filePath)
    {
        string extension = Path.GetExtension(filePath).ToLower();
        Console.WriteLine($"Определен тип файла: {extension}");
        return extension;
    }
}

public class Printer
{
    public void Print(byte[] data)
    {
        if (CheckInk())
        {
            string content = Encoding.UTF8.GetString(data);
            Console.WriteLine($"Печать документа:");
            Console.WriteLine($"--- НАЧАЛО ПЕЧАТИ ---");
            Console.WriteLine(content.Length > 100 ? content.Substring(0, 100) + "..." : content);
            Console.WriteLine($"--- КОНЕЦ ПЕЧАТИ ---");
        }
        else
        {
            Console.WriteLine("Ошибка: недостаточно чернил в принтере");
        }
    }

    public bool CheckInk()
    {
        return true;
    }
}

public class Compressor
{
    public byte[] Compress(byte[] data)
    {
        Console.WriteLine($"Сжатие данных. Исходный размер: {data.Length} байт");

        // Имитация сжатия
        byte[] compressedData = new byte[data.Length / 2];
        Array.Copy(data, 0, compressedData, 0, data.Length / 2);

        Console.WriteLine($"Сжатие завершено. Размер после сжатия: {compressedData.Length} байт");
        return compressedData;
    }

    public byte[] Decompress(byte[] data)
    {
        Console.WriteLine($"Восстановление данных. Сжатый размер: {data.Length} байт");

        byte[] decompressedData = new byte[data.Length * 2];
        Array.Copy(data, 0, decompressedData, 0, data.Length);

        return decompressedData;
    }
}

public class Encryptor
{
    public byte[] Encrypt(byte[] data)
    {
        Console.WriteLine("Шифрование данных");

        byte[] encryptedData = new byte[data.Length];
        for (int i = 0; i < data.Length; i++)
        {
            encryptedData[i] = (byte)(data[i] ^ 0xFF);
        }

        return encryptedData;
    }

    public byte[] Decrypt(byte[] data)
    {
        Console.WriteLine("Дешифрование данных");

        byte[] decryptedData = new byte[data.Length];
        for (int i = 0; i < data.Length; i++)
        {
            decryptedData[i] = (byte)(data[i] ^ 0xFF);
        }

        return decryptedData;
    }
}

public class Validator
{
    public bool ValidateFormat(byte[] data)
    {
        Console.WriteLine("Проверка формата документа");

        if (data == null || data.Length == 0)
        {
            Console.WriteLine("Ошибка: документ пуст");
            return false;
        }

        Console.WriteLine("Формат документа корректен");
        return true;
    }

    public bool CheckVirus(byte[] data)
    {
        Console.WriteLine("Проверка на вирусы");

        string content = Encoding.UTF8.GetString(data);
        if (content.Contains("virus") || content.Contains("malware"))
        {
            Console.WriteLine("ВНИМАНИЕ: обнаружен вирус!");
            return false;
        }

        Console.WriteLine("Вирусы не обнаружены");
        return true;
    }
}

public class DocumentSystem
{
    private readonly Scanner _scanner;
    private readonly Printer _printer;
    private readonly Compressor _compressor;
    private readonly Encryptor _encryptor;
    private readonly Validator _validator;

    public DocumentSystem()
    {
        _scanner = new Scanner();
        _printer = new Printer();
        _compressor = new Compressor();
        _encryptor = new Encryptor();
        _validator = new Validator();
    }

    public void ProcessDocument(string filePath)
    {
        Console.WriteLine("\n=== НАЧАЛО ОБРАБОТКИ ДОКУМЕНТА ===\n");

        try
        {
            byte[] document = _scanner.Scan(filePath);
            string fileType = _scanner.DetectFileType(filePath);

            if (!_validator.ValidateFormat(document) || !_validator.CheckVirus(document))
            {
                Console.WriteLine("Ошибка валидации документа");
                return;
            }

            byte[] compressedDoc = _compressor.Compress(document);

            byte[] encryptedDoc = _encryptor.Encrypt(compressedDoc);

            string outputPath = $"processed_{Path.GetFileName(filePath)}.enc";
            File.WriteAllBytes(outputPath, encryptedDoc);

            Console.WriteLine($"\nДокумент успешно обработан и сохранен как: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при обработке документа: {ex.Message}");
        }

        Console.WriteLine("\n=== КОНЕЦ ОБРАБОТКИ ДОКУМЕНТА ===\n");
    }

    public void PrintDocument(byte[] document)
    {
        Console.WriteLine("\n=== ПОДГОТОВКА К ПЕЧАТИ ===\n");

        if (!_validator.ValidateFormat(document))
        {
            Console.WriteLine("Невозможно напечатать документ: неверный формат");
            return;
        }

        if (!_validator.CheckVirus(document))
        {
            Console.WriteLine("Невозможно напечатать документ: обнаружен вирус");
            return;
        }

        _printer.Print(document);

        Console.WriteLine("\n=== ПЕЧАТЬ ЗАВЕРШЕНА ===\n");
    }

    public void ArchiveDocument(string filePath)
    {
        Console.WriteLine("\n=== АРХИВАЦИЯ ДОКУМЕНТА ===\n");

        try
        {
            byte[] document = _scanner.Scan(filePath);

            byte[] compressedDoc = _compressor.Compress(document);
            byte[] encryptedDoc = _encryptor.Encrypt(compressedDoc);

            string archivePath = $"archive_{Path.GetFileName(filePath)}.enc";
            File.WriteAllBytes(archivePath, encryptedDoc);

            Console.WriteLine($"\nДокумент заархивирован: {archivePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при архивации: {ex.Message}");
        }

        Console.WriteLine("\n=== АРХИВАЦИЯ ЗАВЕРШЕНА ===\n");
    }
}