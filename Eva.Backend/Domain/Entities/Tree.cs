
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

        int files = 0;
        int folders = 0;
        int depth = 0;

        TreeNode node = TreeNode.Create(path, ItemType.FOLDER, files, folders, depth);

        newTree.Files = files;
        newTree.Folders = folders;
        newTree.Depth = depth;

        newTree.Nodes.Add(node);

        return newTree;
    }
}