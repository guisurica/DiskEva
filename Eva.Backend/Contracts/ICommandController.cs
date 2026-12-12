using Eva.Backend.Implementations;

namespace Eva.Backend.Contracts;

public interface ICommandController
{
    void Management(string path, string command);
    string ParseRequest(string request, RequestOrder order);
    string CreateUndoRequest(string command, string argument);
}