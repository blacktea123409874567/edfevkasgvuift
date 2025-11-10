using вудшпфеу;

class Program
{
    static void Main()
    {
        Alertsystem system = new Alertsystem(3);

        system.AddAlertHandler(DisplayPopup);
        system.AddAlertHandler(SendEmail);
        system.AddAlertHandler(LogToFile);
              
        system.SendAlert("low charge",1);
        system.SendAlert("critical error",3);

        Console.ReadLine();
    }
    static void DisplayPopup(string message, int priority)
    {
        Console.WriteLine($"popup[{priority}]{message}");
    }
    static void SendEmail(string message, int priority)
    {
        Console.WriteLine($"popup[{priority}]{message}");
    }
    static void LogToFile(string message, int priority)
    {
        Console.WriteLine($"popup[{priority}]{message}");
    }
}
