
using Eva.Backend.Application.Enumerators;

namespace Eva.Backend.Domain.Entities;

public sealed class Tree
{
    public string Name { get; private set; } = null!;
    public int Depth { get; private set; }
    public int Folders { get; private set; }
    public int Files { get; private set; }
    public List<TreeNode> Nodes { get; private set; } = new List<TreeNode>();
    public static Tree Create(string path)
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

    public void PrintTree()
    {
        Console.WriteLine(Name);

        foreach(TreeNode node in Nodes)
        {
            PrintNode(node);
        }
    }

    private static void PrintNode(TreeNode node)
    {
        Console.WriteLine("- " +node.Name);

        foreach(TreeNode internalNode in node.Nodes)
        {
            if (internalNode.Type == ItemType.FILE)
            {
                Console.WriteLine("--  " + internalNode.Name);
            } else
            {
                PrintNode(internalNode);
            }
        }
    }

}
