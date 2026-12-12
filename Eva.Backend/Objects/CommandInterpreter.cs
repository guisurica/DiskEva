namespace Eva.Backend.Objects;

internal sealed class CommandInterpreter
{

    private string Argument { get; set; }

    internal CommandInterpreter(string argument)
    {
        Argument = argument;
    }

    internal void Delete()
    {
        Console.WriteLine("deleting");

        if (!Directory.Exists(Argument)) 
            throw new DirectoryNotFoundException();

        Directory.Delete(Argument);
    }

    internal void Create()
    {
        if (Directory.Exists(Argument)) 
            throw new Exception();

        Directory.CreateDirectory(Argument);
    }
}