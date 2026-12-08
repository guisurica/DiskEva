using Eva.Backend.Contracts;
using Eva.Backend.Objects;

namespace Eva.Backend.Implementations;

public class CommandController : ICommandController
{
    private readonly string Path;

    public CommandController(string path)
    {
        Path = path;
    }

    private CommandInterpreter CreateInterpreterInstance(string command, string path)
    {
        CommandInterpreter _interpreter = null!;
        
        if (_interpreter == null)
        {
            _interpreter = new CommandInterpreter(command, path);
        }

        return _interpreter;
    }

    public void CreateCommand()
    {
        CommandInterpreter interpreter = CreateInterpreterInstance("create", Path);
        interpreter.Create(Path);
    }

    public void DeleteCommand()
    {
        CommandInterpreter interpreter = CreateInterpreterInstance("delete", Path);
        interpreter.Create(Path);
    }
}