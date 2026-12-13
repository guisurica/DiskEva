using Eva.Backend.Application.DTOs;
using Eva.Backend.Application.Enumerators;
using Eva.Backend.Application.Helpers;
using Eva.Backend.Application.Helpers.Messages;
using Eva.Backend.Application.Responses;

namespace Eva.Backend.Application.Services;

public static class EvaParser
{
    public static Result<RequestParsedDTO> Parse(string request)
    {
        Console.WriteLine("Eva Parser | Start parsing");

        if (string.IsNullOrEmpty(request))
            return Result<RequestParsedDTO>.Fail(ParserMessages.RequestEmptyError);

        if (ParserHelper.InvalidChars.Any(ch => request.Contains(ch))) 
            return Result<RequestParsedDTO>.Fail(ParserMessages.ParserRequestError);

        if (!request.Contains(ParserHelper.SyntaxSplitter))
            return Result<RequestParsedDTO>.Fail(ParserMessages.ParserRequestError);

        string[] split = request.Split(ParserHelper.SyntaxSplitter);

        string rawCommand = split[0].ToLower();
        string currentArgument = split[1];

        Console.WriteLine($"Eva Parser | command entered: {rawCommand}");
        Console.WriteLine($"Eva Parser | argument entered: {currentArgument}");

        if (!ParserHelper.AllowedCommands.Contains(rawCommand))
            return Result<RequestParsedDTO>.Fail(ParserMessages.CommandNotFound);

        if (split.Length <= 0)
            return Result<RequestParsedDTO>.Fail(ParserMessages.ParserRequestError);

        Result<EvaCommands> convertCommandRequest = ConvertRawCommandToEvaCommand(rawCommand);
        EvaCommands convertedCommand;
        if (convertCommandRequest.Type == ResultType.FAILED)
            return Result<RequestParsedDTO>.Fail(convertCommandRequest.Message);
        
        convertedCommand = convertCommandRequest.ResultObject;

        RequestParsedDTO requestParsed = new RequestParsedDTO
        {
            Argument = currentArgument,
            Command = convertedCommand
        };

        return Result<RequestParsedDTO>.Ok(string.Empty, requestParsed);
    }

    private static Result<EvaCommands> ConvertRawCommandToEvaCommand(string rawCommand)
    {
        if (rawCommand == ParserHelper.RawCommandCreate)
            return Result<EvaCommands>.Ok(string.Empty, EvaCommands.CREATE);
        
        if (rawCommand == ParserHelper.RawCommandDelete)
            return Result<EvaCommands>.Ok(string.Empty, EvaCommands.DELETE);

        return Result<EvaCommands>.Fail(ParserMessages.ConvertCommandError);
    }
}