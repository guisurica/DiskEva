using Eva.Backend.DTOs;
using Eva.Core.App.Interfaces;
using Spectre.Console;

namespace Eva.Core.App.Renders;

internal class SpectreConsoleTreeRender : ITreeRender<Tree>, IRawTree
{
    public Tree Render(EntrySystemTreeDTO entrySystemTree)
    {
        Tree tree = new Tree(entrySystemTree.Name)
            .Guide(TreeGuide.BoldLine)
            .Style(Style.Parse("dim"));

        tree.AddNode(CreateNode(entrySystemTree.Nodes.First().Fullname));

        return tree;
    }

    private Tree CreateNode(string path)
    {
        Tree node = new Tree($"[green]{path}[/]")
            .Guide(TreeGuide.BoldLine)
            .Style(Style.Parse("dim"));

        foreach (string f in Directory.GetFiles(path))
        {
            node.AddNode($"[yellow]{f}[/]");
        }

        foreach (string d in Directory.GetDirectories(path))
        {
            node.AddNode(CreateNode(d));
        }

        return node;
    }

    public void PrintRawTree(EntrySystemTreeDTO tree)
    {
        Console.WriteLine(tree.Name);

        foreach (var node in tree.Nodes)
        {
            PrintNode(node, "");
        }
    }

    private static void PrintNode(EntrySystemTreeNodeDTO node, string indent)
    {
        Console.WriteLine($"{indent}├── {node.Name} - {node.Index}");

        foreach (var child in node.Nodes)
        {
            PrintNode(child, indent + "│   ");
        }
    }
}