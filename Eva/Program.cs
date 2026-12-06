using Eva.Backend.Contracts;
using Eva.Backend.DTOs;
using Eva.Backend.Implementations;
using Eva.Core.App.Renders;
using Spectre.Console;

IFolderApi api = new FolderApi();
int cursor = 0;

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

TreeInfoDTO info = api.GetSystemTreeInfo(args[0]);

Console.WriteLine(info.Folders);
Console.WriteLine(info.Files);

AnsiConsole.Write(tree);

ConsoleKeyInfo keyInfo;
do
{
    keyInfo = Console.ReadKey();
    
    switch(keyInfo.Key)
    {
        case ConsoleKey.DownArrow:
            if (cursor < info.Depth)
            {
                cursor++;
            } else if (cursor >= info.Depth)
            {
                cursor = info.Depth;
            }

            break;
        case ConsoleKey.UpArrow:
            
            if (cursor > 0)
            {
                cursor--;
            }

            break;
    }

    Console.WriteLine(cursor);

} while(keyInfo.Key != ConsoleKey.X);