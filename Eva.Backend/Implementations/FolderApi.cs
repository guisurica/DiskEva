using Eva.Backend.Contracts;
using Eva.Backend.DTOs;
using Eva.Backend.Mappers;
using Eva.Backend.Objects;

namespace Eva.Backend.Implementations;

public sealed class FolderApi : IFolderApi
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

    public TreeInfoDTO GetSystemTreeInfo(string path)
    {
        EntrySystemTree rawTree = _entrySystemTree.GetTree(path);

        TreeInfoDTO info = new();

        GetInfo(rawTree.Nodes, info);

        return info;
    }

    private void GetInfo(ICollection<EntrySystemTreeNode> raw, TreeInfoDTO info)
    {
        foreach(EntrySystemTreeNode node in raw)
        {
            info.Depth += 1;
            if (node.IsDir)
            {
                info.Folders += 1;
                GetInfo(node.Nodes, info);
            } else
            {
                info.Files += 1;
            }
        }
    }
}