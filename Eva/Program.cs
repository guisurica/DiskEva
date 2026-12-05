using Eva.Backend.Contracts;
using Eva.Backend.Implementations;
using Eva.Core.App.Renders;
using Spectre.Console;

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

SpectreConsoleTreeRender treeRender = new SpectreConsoleTreeRender();

Tree tree = treeRender.Render(api.GetSystemTree(args[0]));

AnsiConsole.Write(tree);