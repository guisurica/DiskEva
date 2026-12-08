using Eva.Backend.Contracts;
using Eva.Backend.DTOs;
using Eva.Backend.Implementations;
using Eva.Core.App.Renders;
using Spectre.Console;

IFolderApi api = new FolderApi();
ICommandController? controller = new CommandController(args[0]);;
string? command = string.Empty;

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

do
{
    Console.WriteLine("Write your command bellow: ");
    Console.Write(">> ");
    command = Console.ReadLine();

    if (command == "create")
    {
        controller.CreateCommand();
    } else if (command == "delete")
    {
        controller.DeleteCommand();
    }

} while(command != "exit");
