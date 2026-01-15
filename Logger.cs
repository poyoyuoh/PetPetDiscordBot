using Discord;

namespace PetPetDiscordBot;

class Logger
{
    public static void SetConsoleColor(LogSeverity severity)
    {
        switch (severity)
        {
            case LogSeverity.Critical:
            case LogSeverity.Error:
                Console.ForegroundColor = ConsoleColor.Red;
                break;
            case LogSeverity.Warning:
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
            case LogSeverity.Info:
                Console.ForegroundColor = ConsoleColor.White;
                break;
            case LogSeverity.Verbose:
            case LogSeverity.Debug:
                Console.ForegroundColor = ConsoleColor.DarkGray;
                break;
        }
    }

    public static Task DiscordLog(LogMessage message)
    {
        SetConsoleColor(message.Severity);
        Console.WriteLine($"{DateTime.Now,-19} [{message.Severity,8}] {message.Source}: {message.Message} {message.Exception}");
        Console.ResetColor();
        
        return Task.CompletedTask;
    }

    public static Task Log(string message, LogSeverity severity = LogSeverity.Info)
    {
        SetConsoleColor(severity);
        Console.WriteLine($"{DateTime.Now,-19} [{severity,8}] BotDebug: {message}");
        Console.ResetColor();
        
        return Task.CompletedTask;
    }
}