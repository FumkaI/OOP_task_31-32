using System;

// Базовый класс Message
public class Message
{
    // Звичайний метод для раннього зв'язування
    public void Show()
    {
        Console.WriteLine("Message.Show() - базовий клас");
    }

    // Віртуальний метод для пізнього зв'язування
    public virtual void Display()
    {
        Console.WriteLine("Message.Display() - базовий клас");
    }
}

// Похідний клас EmailMessage
public class EmailMessage : Message
{
    // Перевизначення з new - приховування методу (раннє зв'язування)
    public new void Show()
    {
        Console.WriteLine("EmailMessage.Show() - похідний клас");
    }

    // Перевизначення з override - справжнє перевизначення (пізнє зв'язування)
    public override void Display()
    {
        Console.WriteLine("EmailMessage.Display() - похідний клас");
    }
}

// Інтерфейс для системи логування
public interface ILogger
{
    void Log(string message);
}

// Реалізація для виводу в консоль
public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[CONSOLE LOG]: {message}");
    }
}

// Реалізація для збереження в файл (імітація)
public class FileLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[FILE LOG]: Збереження в файл - {message}");
        // В реальному застосунку тут був би код для запису в файл
    }
}

// Клас з пізнім зв'язуванням через інтерфейс
public class LoggerApp
{
    private readonly ILogger _logger;

    // Залежність передається через конструктор (Dependency Injection)
    public LoggerApp(ILogger logger)
    {
        _logger = logger;
    }

    public void Run()
    {
        // Пізнє зв'язування - метод викликається залежно від переданої реалізації
        _logger.Log("Виконується операція в LoggerApp");
        _logger.Log("Операція завершена успішно");
    }
}

// Клас з раннім зв'язуванням (жорстка залежність)
public class LoggerAppHardcoded
{
    // Жорстка залежність - раннє зв'язування
    private ConsoleLogger _logger = new ConsoleLogger();

    public void Run()
    {
        // Раннє зв'язування - завжди викликається ConsoleLogger.Log()
        _logger.Log("Виконується операція в LoggerAppHardcoded");
        _logger.Log("Операція завершена успішно");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Демонстрація раннього та пізнього зв'язування ===\n");

        // Створюємо змінну базового типу, що вказує на об'єкт похідного типу
        Message message = new EmailMessage();

        Console.WriteLine("Виклик методів через змінну базового типу Message:");
        message.Show();     // Раннє зв'язування
        message.Display();  // Пізнє зв'язування

        Console.WriteLine("\n--- ПОЯСНЕННЯ РЕЗУЛЬТАТУ ---");
        Console.WriteLine("Show(): викликається Message.Show() через раннє зв'язування");
        Console.WriteLine("        Компілятор визначає метод за типом змінної (Message)");
        Console.WriteLine("        Ключове слово 'new' приховує, але не перевизначає метод");
        Console.WriteLine();
        Console.WriteLine("Display(): викликається EmailMessage.Display() через пізнє зв'язування");
        Console.WriteLine("           Виклик визначається під час виконання за фактичним типом об'єкта");
        Console.WriteLine("           Ключове слово 'override' створює справжнє перевизначення");

        Console.WriteLine("\n" + new string('=', 70));
        Console.WriteLine("=== Система логування ===\n");

        // Демонстрація пізнього зв'язування через інтерфейси
        Console.WriteLine("--- ПІЗНЄ ЗВ'ЯЗУВАННЯ (через інтерфейс ILogger) ---");

        // Можемо легко змінювати реалізацію без зміни коду LoggerApp
        Console.WriteLine("Використання ConsoleLogger:");
        LoggerApp app1 = new LoggerApp(new ConsoleLogger());
        app1.Run();

        Console.WriteLine("\nВикористання FileLogger:");
        LoggerApp app2 = new LoggerApp(new FileLogger());
        app2.Run();

        Console.WriteLine("\n--- РАННЄ ЗВ'ЯЗУВАННЯ (жорстка залежність) ---");
        Console.WriteLine("Використання LoggerAppHardcoded:");
        LoggerAppHardcoded hardcodedApp = new LoggerAppHardcoded();
        hardcodedApp.Run();

        Console.WriteLine("\n--- ПОЯСНЕННЯ РІЗНИЦІ ---");
        Console.WriteLine("ПІЗНЄ ЗВ'ЯЗУВАННЯ (LoggerApp):");
        Console.WriteLine("- Використовує інтерфейс ILogger");
        Console.WriteLine("- Реалізація передається через конструктор");
        Console.WriteLine("- Виклик методу визначається під час виконання");
        Console.WriteLine("- Легко змінювати поведінку без зміни коду класу");
        Console.WriteLine("- Принцип Dependency Inversion");

        Console.WriteLine("\nРАННЄ ЗВ'ЯЗУВАННЯ (LoggerAppHardcoded):");
        Console.WriteLine("- Жорстка залежність від ConcreteLogger");
        Console.WriteLine("- Об'єкт створюється всередині класу");
        Console.WriteLine("- Виклик методу визначається на етапі компіляції");
        Console.WriteLine("- Важко змінювати поведінку без зміни коду");
        Console.WriteLine("- Порушує принципи SOLID");

        Console.ReadKey();
    }
}