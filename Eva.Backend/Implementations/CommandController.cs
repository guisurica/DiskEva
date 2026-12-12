using Eva.Backend.Contracts;
using Eva.Backend.Helpers;
using Eva.Backend.Objects;

namespace Eva.Backend.Implementations;

public enum RequestOrder
{
    Command = 0,
    Argument = 1
}

public sealed class CommandController : ICommandController
{
    public CommandController() {}

    public string ParseRequest(string request, RequestOrder order)
    {
        string[] requestSplited = request.Split(";");

        switch(order)
        {
            case RequestOrder.Command:
                return requestSplited[0];
            case RequestOrder.Argument:
                return requestSplited[1];
        }

        return string.Empty;
    }

    public void Management(string command, string argument)
    {
        ArgumentNullException.ThrowIfNull(command);
        CommandInterpreter interpreter = new CommandInterpreter(argument);

        switch(command)
        {
            case Commands.Delete:
                interpreter.Delete();
                break;
            case Commands.Create:
                interpreter.Create();
                break;
            case Commands.Undo:
                break;
        }
    }

    public string CreateUndoRequest(string command, string argument)
    {
        string undoRequest = string.Empty;
        if (command == Commands.Create)
        {
            undoRequest = $"delete;{argument}";
        } else if (command == Commands.Delete)
        {
            undoRequest = $"create;{argument}";
        } 

        return undoRequest;
    }
}
