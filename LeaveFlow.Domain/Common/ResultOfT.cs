using LeaveFlow.Domain.Constants;

namespace LeaveFlow.Domain.Common;

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T? value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public T Value =>
        IsSuccess
            ? _value!
            : throw new InvalidOperationException(DomainConstants.FailedResultValueAccess);

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Result<T>(value, true, Error.None);
    }

    public static new Result<T> Failure(Error error) => new(default, false, error);
}
