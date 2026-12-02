using Eva.Backend.Objects;

namespace Eva.Backend.DTOs;

public record EntrySystemTreeDTO
{
    public string Name { get; init; }
    public ICollection<EntrySystemTreeNodeDTO> Nodes { get; set; }
}