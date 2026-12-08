using Eva.Backend.Objects;

namespace Eva.Backend.DTOs;

public record EntrySystemTreeNodeDTO
{
    public bool IsDir { get; init; }
    public bool IsExpanded { get; init; }
    public string Name { get; init; } = null!;
    public string Fullname { get; init; } = null!;
    public ICollection<EntrySystemTreeNodeDTO> Nodes { get; init; } = 
        new List<EntrySystemTreeNodeDTO>();
    public string? Parent { get; init; }
    public int Index { get; set; }
    public bool IsSelected { get; set; }
}