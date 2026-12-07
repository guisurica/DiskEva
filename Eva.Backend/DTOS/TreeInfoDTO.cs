namespace Eva.Backend.DTOs;

public record TreeInfoDTO
{
    public int Depth { get; set; }
    public int Folders { get; set; }
    public int Files { get; set; }
}