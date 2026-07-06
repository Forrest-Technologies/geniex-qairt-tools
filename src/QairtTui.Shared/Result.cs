namespace QairtTui.Shared;


/// <summary>
/// A lightweight success/failure result with an optional value and error message.
/// Keeps service call sites free of exception-as-control-flow while still carrying context.
/// </summary>
public readonly record struct Result
{
    #region Properties

    public bool Succeeded { get; private init; }

    public string? Error { get; private init; }

    public bool Failed => !Succeeded;

    #endregion

    #region Public Methods

    public static Result Ok() => new() { Succeeded = true };

    public static Result Fail(string error) => new() { Succeeded = false, Error = error };

    public static Result<T> Ok<T>(T value) => Result<T>.Ok(value);

    public static Result<T> Fail<T>(string error) => Result<T>.Fail(error);

    #endregion
}


/// <summary>
/// A success/failure result carrying a typed value on success.
/// </summary>
public readonly record struct Result<T>
{
    #region Properties

    public bool Succeeded { get; private init; }

    public T? Value { get; private init; }

    public string? Error { get; private init; }

    public bool Failed => !Succeeded;

    #endregion

    #region Public Methods

    public static Result<T> Ok(T value) => new() { Succeeded = true, Value = value };

    public static Result<T> Fail(string error) => new() { Succeeded = false, Error = error };

    public bool TryGet([NotNullWhen(true)] out T? value)
    {
        value = Value;
        return Succeeded && value is not null;
    }

    #endregion
}
