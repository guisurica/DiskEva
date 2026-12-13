using Eva.Backend.Application.Enumerators;

namespace Eva.Backend.Domain.Entities;

internal sealed class TreeNode
{
    internal string Name { get; set; } = null!;
    internal string Fullpath { get; set; } = null!;
    internal List<TreeNode> Nodes { get; set; } = new List<TreeNode>();
    internal ItemType Type { get; set; }

    internal static TreeNode Create(string path, 
        ItemType type,
        int fileCount,
        int folderCount,
        int depthCount)
    {
        folderCount++;
        depthCount++;
        string nameNode = string.Empty;
        string fullpathNode = string.Empty;

        if (type == ItemType.FILE)
        {
            nameNode = Path.GetFileName(path);
        } else if (type == ItemType.FOLDER)
        {
            nameNode = Path.GetDirectoryName(path)!;
        }
        
        fullpathNode = Path.GetFullPath(path);

        TreeNode newNode = new TreeNode
        {
            Name = nameNode,
            Fullpath = fullpathNode,
            Nodes = new List<TreeNode>()
        };

        foreach(string file in Directory.GetFiles(path))
        {
            fileCount++;
            newNode.Nodes.Add(new TreeNode
            {
                Type = ItemType.FILE,
                Fullpath = Path.GetFullPath(file),
                Name = Path.GetFileName(file),
                Nodes = new List<TreeNode>()
            });
        }

        foreach(string folder in Directory.GetDirectories(path))
        {
            Create(folder, ItemType.FOLDER, fileCount, folderCount, depthCount);
        }

        return newNode;
    }
}