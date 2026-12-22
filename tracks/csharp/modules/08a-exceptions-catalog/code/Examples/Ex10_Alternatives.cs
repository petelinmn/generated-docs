using System.Diagnostics;
using System.Globalization;

namespace Examples;

public static class Alternatives
{
    #region try-pattern
    // The Try pattern: bool result, value in out. The failure is an expected outcome, not an exception.
    public static bool TryParsePercent(string? text, out int value)
    {
        value = 0;
        if (text is null || !text.EndsWith('%')) return false;
        return int.TryParse(text.AsSpan(0, text.Length - 1), NumberStyles.None, CultureInfo.InvariantCulture, out value) && value <= 100;
    }

    public static (bool, int, bool, bool) TryDemo()
    {
        var ok = TryParsePercent("42%", out var v);
        return (ok, v, TryParsePercent("142%", out _), TryParsePercent(null, out _));
    }
    #endregion

    #region result
    // A small result type: the failure is a value, the caller must look at it.
    public readonly record struct Error(string Code, string Message);

    public readonly struct Result<T>
    {
        private readonly T? _value;
        private readonly Error? _error;
        private Result(T? value, Error? error) { _value = value; _error = error; }

        public bool IsSuccess => _error is null;
        public static Result<T> Ok(T value) => new(value, null);
        public static Result<T> Fail(string code, string message) => new(default, new Error(code, message));

        public TOut Match<TOut>(Func<T, TOut> ok, Func<Error, TOut> fail) => _error is { } e ? fail(e) : ok(_value!);
        public Result<TOut> Map<TOut>(Func<T, TOut> map) => _error is { } e ? Result<TOut>.Fail(e.Code, e.Message) : Result<TOut>.Ok(map(_value!));
    }

    public static Result<decimal> Divide(decimal a, decimal b) =>
        b == 0 ? Result<decimal>.Fail("div0", "Division by zero") : Result<decimal>.Ok(a / b);

    public static (string, string) ResultDemo() => (
        Divide(10, 4).Map(x => x * 2).Match(x => $"ok {x}", e => $"fail {e.Code}"),
        Divide(1, 0).Map(x => x * 2).Match(x => $"ok {x}", e => $"fail {e.Code}"));
    #endregion

    #region unreachable
    public enum Light { Red, Yellow, Green }

    // UnreachableException (.NET 7) marks a branch that must be impossible; it is a bug if it runs.
    public static string Describe(Light light) => light switch
    {
        Light.Red => "stop",
        Light.Yellow => "wait",
        Light.Green => "go",
        _ => throw new UnreachableException($"Unknown {light}"),
    };

    public static (string, string) UnreachableDemo()
    {
        try { return (Describe(Light.Green), Describe((Light)7)); }
        catch (UnreachableException e) { return (Describe(Light.Red), e.Message); }
    }
    #endregion

    #region not-supported
    // The three "not available" exceptions mean different things.
    public static string[] NotAvailable()
    {
        string Name(Action a) { try { a(); return "none"; } catch (Exception e) { return e.GetType().Name; } }
        var readOnly = new System.Collections.ObjectModel.ReadOnlyCollection<int>([1]);
        return
        [
            Name(() => ((IList<int>)readOnly).Add(2)),                    // NotSupportedException: by design, never
            Name(() => throw new NotImplementedException()),             // NotImplementedException: not written yet
            Name(() => new MemoryStream().Dispose()),                    // nothing
            Name(() => { using var s = new MemoryStream(); s.Dispose(); s.ReadByte(); }),   // ObjectDisposedException
        ];
    }
    #endregion
}
