namespace SmartCommerce.Domain.Shared;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public IReadOnlyList<Error> Errors { get; }
    public Error? FirstError => Errors.FirstOrDefault();

    protected Result(bool isSuccess, IEnumerable<Error> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors.ToList();
    }

    public static Result Combine(params Result[] results)
    {
        Error[] errors = results
            .Where(x => x.IsFailure)
            .SelectMany(x => x.Errors).
            ToArray();
        
        return errors.Length != 0 
            ? Failure(errors) 
            : Success();
    }
    
    public static Result Success() => new Result(true, []);
    private static Result Failure(params Error[] errors) => new Result(false, errors);

    protected static Result<T> Success<T>(T data) => new(true, [], data);
    public static Result<T> Failure<T>(params Error[] errors) => new(false, errors, default);
    public static Result<T> Failure<T>(IEnumerable<Error> errors) => new(false, errors, default);
    
    public static implicit operator Result(Error error) => Failure(error);
    public static implicit operator Result(Error[] errors) => Failure(errors);
}

public class Result<T> : Result
{
    private readonly T? _data;
    
    public T Data  => IsSuccess 
        ? _data!
        : throw new InvalidOperationException("Unable to access data when the result is fail");

    internal Result(bool isSuccess, IEnumerable<Error> errors, T? data) 
        : base(isSuccess, errors) => _data = data;
    
    
    public static implicit operator Result<T>(T data) => Success(data);
    public static implicit operator Result<T>(Error[] errors) => Failure<T>(errors);
    public static implicit operator Result<T>(List<Error> errors) => Failure<T>([..errors]);
    public static implicit operator Result<T>(Error error) => Failure<T>(error);
    
}