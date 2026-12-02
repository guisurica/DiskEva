using Eva.Backend.Contracts;
using Eva.Backend.DTOs;
using Eva.Backend.Mappers;
using Eva.Backend.Objects;

namespace Eva.Backend.Implementations;

public class FolderApi : IFolderApi
{

    private readonly EntrySystemTree _entrySystemTree;

    public FolderApi()
    {
        _entrySystemTree = new EntrySystemTree();
    }

    public EntrySystemTreeDTO GetSystemTree(string path)
    {
        EntrySystemTree rawTree = _entrySystemTree.GetTree(path);

        return EntrySystemTreeMapper.Map(rawTree);
    }
}