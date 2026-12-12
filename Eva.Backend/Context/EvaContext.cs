using System.Linq.Expressions;

namespace Eva.Backend.Context;

public sealed class EvaContext
{
    public string SourcePath { get; set; } = null!;
    public Stack<string> UndoStack { get; set; } = new Stack<string>();

    public EvaContext(string sourcePath)
    {
        if (string.IsNullOrEmpty(sourcePath))
        {
            throw new ArgumentNullException("Source path not found");
        }

        SourcePath = sourcePath;
    }

}