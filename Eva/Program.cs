using Eva.Backend.Context;
using Eva.Backend.Contracts;
using Eva.Backend.DTOs;
using Eva.Backend.Implementations;
using Eva.Core.App.Renders;
using Spectre.Console;

IFolderApi api = new FolderApi();
ICommandController? controller = new CommandController();
string? request = string.Empty;

EvaContext context = new EvaContext(args[0]);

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

// delete;arg1
// create;arg1
// undo

do
{
    Console.WriteLine("Write your command bellow: ");
    Console.Write(">> ");
    request = Console.ReadLine();

    if (request == "undo")
    {
        request = context.UndoStack.Pop();
    }

    string command = controller.ParseRequest(request, RequestOrder.Command);
    string argument = controller.ParseRequest(request, RequestOrder.Argument);

    controller.Management(command, argument);

    string undo = controller.CreateUndoRequest(command, argument);

    context.UndoStack.Push(undo);

} while(request != "exit");
