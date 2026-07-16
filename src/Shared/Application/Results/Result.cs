namespace Shared.Application.Results;

public class Result
{
    public bool Success { get; protected set; }
    public List<string> Errors { get; protected set; } = new();

    public static Result Success()
        => new() { Success = true };

    public static Result Failure(params string[] errors)
        => new()
        {
            Success = false,
            Errors = errors.ToList()
        };

    public static Result Failure(IEnumerable<string> errors)
        => new()
        {
            Success = false,
            Errors = errors.ToList()
        };
}

public class Result<T> : Result
{
    public T? Data { get; private set; }

    public static Result<T> Success(T data)
        => new()
        {
            Success = true,
            Data = data
        };

    public new static Result<T> Failure(params string[] errors)
        => new()
        {
            Success = false,
            Errors = errors.ToList()
        };
}
