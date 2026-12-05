using System.CommandLine;
using System.Diagnostics;

Option<bool> verboseOption = new Option<bool>("--verbose")
{
    Description = "Show more details",
    Recursive = true
};

Argument<string> pathArgument = new Argument<string>("folder-path")
{
    Description = "The folder path required to Eva"
};

Command viewCommand = new Command("view", "view all content in a folder")
{
    Arguments = { pathArgument }
};

RootCommand rootCommand = new RootCommand("CLI for Eva")
{
    Options = { verboseOption },
    Subcommands = { viewCommand }
};


// C:\Programas\Projetos\DiskEva\Eva\bin\Debug\net10.0\Eva.exe

viewCommand.SetAction(parse =>
{

    string path = parse.GetValue(pathArgument)!;
    try
    {
        FileInfo evaFile = new FileInfo("C:\\Projetos\\DiskEva\\Eva\\bin\\Debug\\net10.0\\Eva.exe");
        if (!evaFile.Exists)
        {
            Console.WriteLine("Eva not found");
            return;
        }

        ProcessStartInfo evaProcess = new ProcessStartInfo
        {
            FileName = evaFile.FullName,
            CreateNoWindow = false,
            UseShellExecute = true,
            Arguments = path
        };

        Process.Start(evaProcess);

    } catch (Exception ex)
    {
        Console.WriteLine("Erro found: ");
        Console.WriteLine("  -" + ex.Message);
        return;
    }
});


return rootCommand.Parse(args).Invoke();