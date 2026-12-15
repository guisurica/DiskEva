using Eva.Backend.Application.Enumerators;

namespace Eva.Backend.Domain.Entities;

public sealed class TreeNode
{
    public string Name { get; private set; } = null!;
    public string Fullpath { get; private set; } = null!;
    public List<TreeNode> Nodes { get; private set; } = new List<TreeNode>();
    public ItemType Type { get; private set; }

    public static TreeNode Create(string path,
        ItemType type)
    {
        string nameNode = path;
        string fullpathNode = Path.GetFullPath(path);

        TreeNode newNode = new TreeNode
        {
            Name = nameNode,
            Fullpath = fullpathNode,
            Nodes = new List<TreeNode>()
        };

        foreach(string file in Directory.GetFiles(path))
        {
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
            newNode.Nodes.Add(
                Create(folder, type));
        }

        return newNode;
    }
}
