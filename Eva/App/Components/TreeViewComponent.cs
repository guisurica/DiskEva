using Terminal.Gui.Views;

namespace Eva.App.Components;

internal class TreeViewComponent
{
    public long FolderSize { get; private set; }
    public TreeView Tree { get; private set; }

    public static TreeViewComponent BuildTree(string rootPath)
    {
        return new TreeViewComponent(rootPath);
    }

    private TreeViewComponent(string rootPath)
    {
        Tree = CreateTree(rootPath);
    }

    private TreeView CreateTree(string rootPath)
    {
        TreeView tree = new TreeView
        {
            Width = 80,
            Height = 20,
            ScrollOffsetVertical = 10,
        };

        TreeNode node = CreateNode(rootPath);

        tree.AddObject(node);

        return tree;
    }
    
    private TreeNode CreateNode(string path)
    {
        TreeNode node = new TreeNode
        {
            Text = path
        };

        foreach (string f in Directory.GetFiles(path))
        {
            FileInfo file = new FileInfo(f);

            FolderSize += file.Length;

            node.Children.Add(new TreeNode
            {
                Text = f
            });
        }

        foreach (string d in Directory.GetDirectories(path))
        {
            node.Children.Add(CreateNode(d));
        }

        return node;
    }
}