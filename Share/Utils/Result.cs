namespace BusReservationService.Share;

static public class ApplicationResult
{
    public static OkToken<T> Ok<T>(T value) => new(value);
    public static ErrToken<E> Error<E>(E value) => new(value);
}

public abstract record ApplicationResult<T, E>
{
    public static implicit operator ApplicationResult<T, E>(OkToken<T> ok) => new Ok<T, E>(ok.Value);
    public static implicit operator ApplicationResult<T, E>(ErrToken<E> err) => new Err<T, E>(err.Value);

    public bool IsOk() => this is Ok<T, E>;
    public bool IsError() => this is Err<T, E>;

    public T Unwrap() => this is Ok<T, E>(var value)
        ? value
        : throw new InvalidOperationException("Cannot unwrap a failure result.");

    public E UnwrapError() => this is Err<T, E>(var error)
        ? error
        : throw new InvalidOperationException("Cannot unwrap a success result.");

    public bool TryUnwrap(out T value)
    {
        if (this is Ok<T, E>(var okValue))
        {
            value = okValue;
            return true;
        }
        else
        {
            value = default!;
            return false;
        }
    }

    public bool TryUnwrapError(out E error)
    {
        if (this is Err<T, E>(var errValue))
        {
            error = errValue;
            return true;
        }
        else
        {
            error = default!;
            return false;
        }
    }

    public void Deconstruct(out T value, out E error)
    {
        if (this is Ok<T, E>(var okValue))
        {
            value = okValue;
            error = default!;
        }
        else if (this is Err<T, E>(var errValue))
        {
            value = default!;
            error = errValue;
        }
        else
        {
            throw new InvalidOperationException("Invalid ApplicationResult state.");
        }
    }
}

public interface OkValue<T>
{
    T Value { get; }
    void Deconstruct(out T value) => value = Value;
}

public interface ErrValue<E>
{
    E Value { get; }
    void Deconstruct(out E value) => value = Value;
}

public readonly record struct OkToken<T>(T Value) : OkValue<T>;
public readonly record struct ErrToken<E>(E Value) : ErrValue<E>;

public sealed record Ok<T, E>(T Value) : ApplicationResult<T, E>, OkValue<T>;
public sealed record Err<T, E>(E Value) : ApplicationResult<T, E>, ErrValue<E>;