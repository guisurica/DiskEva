using Eva.Backend.Contracts;
using Eva.Backend.DTOs;
using Eva.Backend.Implementations;
using Spectre.Console;
using Spectre.Console.Rendering;

IFolderApi api = new FolderApi();

var appName = new FigletText("Eva")
{
    Color = Color.Blue3,
    Justification = Justify.Center
};
  
var version = new Text("Version 1.0.0", new Style(Color.Grey))
{
    Justification = Justify.Center
};
  
AnsiConsole.Write(appName);
AnsiConsole.Write(version);
Thread.Sleep(2000);

AnsiConsole.Clear();

Tree tree = new Tree("[blue]Eva - workspace[/]")
    .Guide(TreeGuide.BoldLine)
    .Style(Style.Parse("dim"));

Tree CreateNode(string path)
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

tree.AddNode(CreateNode("."));

AnsiConsole.Write(tree);

