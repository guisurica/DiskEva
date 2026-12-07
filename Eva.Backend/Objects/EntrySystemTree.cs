namespace Eva.Backend.Objects;

internal class EntrySystemTree
{
    internal string Name { get; private set; }
    internal ICollection<EntrySystemTreeNode> Nodes { get; private set; }
    
    public EntrySystemTree GetTree(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(path);

        return BuildTree(path);
    }

    private EntrySystemTree BuildTree(string path)
    {
        EntrySystemTree newTree = new EntrySystemTree
        {
            Name = "Eva - Workspace",
            Nodes = new List<EntrySystemTreeNode>()
        };

        EntrySystemTreeNode node = EntrySystemTreeNode.CreateNode(path, true);

        newTree.Nodes.Add(node);

        return newTree;
    }
}