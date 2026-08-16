namespace OnlineShop.Application.Commons.Models
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error { get; }

        protected Result(bool isSuccess, Error error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }
        public static Result Success() => new(true, Error.None);
        public static Result Failure(Error error) => new(false, error);
        public static Result<T> Failure<T>(Error error) => new(false, error, default);
    }

    public class Result<T> : Result
    {
        public T? Value { get; }

        protected internal Result(bool isSuccess, Error error, T? value)
            : base(isSuccess, error)
        {
            Value = value;
        }
        public static Result<T> Success(T value) => new(true, Error.None, value);
    }

    public record Error(string Code, string Message)
    {
        public static readonly Error None = new(string.Empty, string.Empty);
    }
}
