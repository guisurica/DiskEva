using Eva.Backend.Application.Enumerators;
using Eva.Backend.Application.Helpers.Messages;
using Eva.Backend.Application.Responses;

namespace Eva.Backend.Application.Services;

public static class EvaInterpreter
{
    public static void Execute(EvaCommands command, string argument)
    {
        if (command == EvaCommands.CREATE)
        {
            CreateCommandExecutable(argument);
            return;
        }

        if (command == EvaCommands.DELETE)
        {
            return;
        }

        if (command == EvaCommands.UNDO)
        {
            return;
        }
    }

    private static Result<string> CreateCommandExecutable(string argument)
    {
        if (string.IsNullOrEmpty(argument))
            return Result<string>.Fail(InterpreterMessages.InvalidArgument);

        if (Directory.Exists(argument)) 
            return Result<string>.Fail(InterpreterMessages.ErrorWhileCreatingFolder);

        DirectoryInfo newInfo = Directory.CreateDirectory(argument);

        return Result<string>.Ok(string.Empty, newInfo.FullName);

    }
}