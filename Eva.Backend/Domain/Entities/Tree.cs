
using Eva.Backend.Application.Enumerators;

namespace Eva.Backend.Domain.Entities;

internal sealed class Tree
{
    internal string Name { get; set; } = null!;
    internal int Depth { get; set; }
    internal int Folders { get; set; }
    internal int Files { get; set; }
    internal List<TreeNode> Nodes { get; set; } = new List<TreeNode>();

    internal static Tree Create(string path)
    {
        Tree newTree = new Tree
        {
            Name = "Eva - Workspace",
            Nodes = new List<TreeNode>()
        };

        TreeNode node = TreeNode.Create(path, ItemType.FOLDER);

        newTree.Nodes.Add(node);

        return newTree;
    }
}