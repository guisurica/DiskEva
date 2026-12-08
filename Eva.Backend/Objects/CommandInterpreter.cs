namespace Eva.Backend.Objects;

internal class CommandInterpreter
{
    internal CommandInterpreter(string command, string path)
    {
        CommandChoicer(command, path);
    }

    private void CommandChoicer(string command, string path)
    {
        switch(command)
        {
            case "delete":
                Delete(path);
                break;
            case "create":
                Create(path);
                break;
        }
    }

    internal void Delete(string path)
    {
        if (!Directory.Exists(path)) 
            throw new DirectoryNotFoundException();

        Directory.Delete(path);
    }

    internal void Create(string path)
    {
        if (Directory.Exists(path)) 
            throw new Exception();

        Directory.CreateDirectory(path);
    }
}