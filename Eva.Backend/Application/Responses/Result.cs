using Eva.Backend.Application.Enumerators;

namespace Eva.Backend.Application.Responses;

public sealed class Result<TType>
{
    public string Message { get; set; } = null!;
    public Exception? Ex { get; set; } = null!;
    public TType ResultObject { get; set; }
    public ResultType Type { get; set; }

    public Result(string message, Exception? ex, TType result, ResultType type)
    {
        Message = message;
        Ex = ex;
        ResultObject = result;
        Type = type;
    }

    public static Result<TType> Fail(string message)
    {
        return new Result<TType>(message, null, default(TType), ResultType.FAILED);        
    }

    public static Result<TType> Fail(string message, Exception ex)
    {
        return new Result<TType>(message, ex, default(TType), ResultType.FAILED);
    }

    public static Result<TType> Ok(string message, TType result)
    {
        return new Result<TType>(message, null, result, ResultType.OK);
    }

}