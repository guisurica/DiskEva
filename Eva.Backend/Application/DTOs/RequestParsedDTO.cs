using Eva.Backend.Application.Enumerators;

namespace Eva.Backend.Application.DTOs;

public record RequestParsedDTO
{
    public EvaCommands Command { get; init; }
    public string Argument { get; init; } = null!;
}