namespace Eva.Backend.Objects;

internal sealed class EntrySystemTreeNode
{
    internal bool IsDir { get; private set; }
    internal bool IsExpanded { get; private set; }
    internal string Name { get; private set; } = null!;
    internal string Fullname { get; private set; } = null!;
    internal ICollection<EntrySystemTreeNode> Nodes { get; private set; } = 
        new List<EntrySystemTreeNode>();
    internal string? Parent { get; private set; }

    internal int Index { get; private set; }


    internal static EntrySystemTreeNode CreateNode(string path, bool isDir, int index = 0)
    {
        EntrySystemTreeNode node = new EntrySystemTreeNode
        {
            Fullname = path,
            Name = isDir ? Path.GetDirectoryName(path) : Path.GetFileName(path),
            IsDir = isDir,
            IsExpanded = false,
            Nodes = new List<EntrySystemTreeNode>(),
            Index = index
        };

        foreach (string f in Directory.GetFiles(path))
        {
            index++;
            node.Nodes.Add(new EntrySystemTreeNode
            {
                Fullname = Path.GetFullPath(f),
                Name = Path.GetFileName(f),
                IsDir = false,
                IsExpanded = false,
                Parent = node.Fullname,
                Nodes = new List<EntrySystemTreeNode>(),
                Index = index
            });
        }

        foreach (string d in Directory.GetDirectories(path))
        {
            node.Nodes.Add(CreateNode(d, true, index + 1));
        }

        return node;
    }
}