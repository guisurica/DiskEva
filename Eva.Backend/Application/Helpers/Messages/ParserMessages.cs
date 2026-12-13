namespace Eva.Backend.Application.Helpers.Messages;

internal static class ParserMessages
{
    internal static string ParserRequestError => $"Parser request Error. {SyntaxReminderMessage} {DoesNotKnowCommands}";
    internal static string RequestEmptyError => $"Request empty Error. {SyntaxReminderMessage} {DoesNotKnowCommands}";
    internal static string CommandNotFound => $"Command not found. {DoesNotKnowCommands}";
    internal static string ConvertCommandError => $"Error while converting command. {SyntaxReminderMessage} {DoesNotKnowCommands}";


    private static string DoesNotKnowCommands => "Doesn't know the commands? Type: commands";
    private static string SyntaxReminderMessage => "Try: command;argument.";
}