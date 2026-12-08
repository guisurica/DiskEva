using Eva.Backend.DTOs;
using Eva.Backend.Objects;

namespace Eva.Backend.Mappers;

internal static class EntrySystemTreeMapper
{
    public static EntrySystemTreeDTO Map(EntrySystemTree origin)
    {
        return new EntrySystemTreeDTO
        {
            Name = origin.Name,
            Nodes = origin.Nodes
                .Select(MapNode)
                .ToList()
        };
    }

    private static EntrySystemTreeNodeDTO MapNode(EntrySystemTreeNode origin)
    {
        return new EntrySystemTreeNodeDTO
        {
            Name = origin.Name,
            Fullname = origin.Fullname,
            IsDir = origin.IsDir,
            Index = origin.Index,
            IsExpanded = origin.IsExpanded,
            Parent = origin.Parent,
            Nodes = origin.Nodes
                .Select(MapNode)
                .ToList()
        };
    }
}