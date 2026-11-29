using System.Security.Principal;
using Eva.App.Components;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

using IApplication app = Application.Create();
app.Init();

using Window window = new()
{
    Title = "Eva",
    BorderStyle = Terminal.Gui.Drawing.LineStyle.Rounded,
};

TreeViewComponent treeComp = TreeViewComponent.BuildTree(".");

string sizeLabel = $"Size in bytes: {treeComp.FolderSize.ToString()}";

Label sizeLabelComponent = new()
{
    Text = sizeLabel,
    X = Pos.Bottom(treeComp.Tree),
    Y = Pos.Bottom(treeComp.Tree)
};

window.Add(treeComp.Tree);
window.Add(sizeLabelComponent);

app.Run(window);