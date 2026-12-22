using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Examples;

public static class ThrowHelpers
{
    #region argument-helpers
    // Every static helper reports the type, the parameter name and the first line of the message.
    public static string[] Argument()
    {
        string? name = null;
        var empty = "";
        var blank = "  ";
        var zero = 0;
        var count = -1;
        return
        [
            Describe(() => ArgumentNullException.ThrowIfNull(name)),
            Describe(() => ArgumentException.ThrowIfNullOrEmpty(empty)),
            Describe(() => ArgumentException.ThrowIfNullOrWhiteSpace(blank)),
            Describe(() => ArgumentOutOfRangeException.ThrowIfNegative(count)),
            Describe(() => ArgumentOutOfRangeException.ThrowIfZero(zero)),
            Describe(() => ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count)),
            Describe(() => ArgumentOutOfRangeException.ThrowIfGreaterThan(count, -5)),
            Describe(() => ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(count, -1)),
            Describe(() => ArgumentOutOfRangeException.ThrowIfEqual(count, -1)),
            Describe(() => ArgumentOutOfRangeException.ThrowIfNotEqual(count, 0)),
        ];
    }

    private static string Describe(Action action)
    {
        try { action(); return "no exception"; }
        catch (ArgumentException e) { return $"{e.GetType().Name}({e.ParamName}): {e.Message.Split('\n')[0].Trim()}"; }
    }
    #endregion

    #region disposed
    private sealed class Connection : IDisposable
    {
        private bool _disposed;
        public void Dispose() => _disposed = true;
        public void Send() { ObjectDisposedException.ThrowIf(_disposed, this); }
    }

    public static string Disposed()
    {
        var c = new Connection();
        c.Dispose();
        try { c.Send(); return "no exception"; }
        catch (ObjectDisposedException e) { return $"{e.ObjectName.Split('+')[^1]}: {e.Message.Split('\n')[0].TrimEnd()}"; }
    }
    #endregion

    #region custom-guard
    // [DoesNotReturn] tells the compiler that the branch ends; the expression text becomes the message.
    [DoesNotReturn]
    private static void Fail(string message) => throw new InvalidOperationException(message);

    public static void Require([DoesNotReturnIf(false)] bool condition,
        [CallerArgumentExpression(nameof(condition))] string? expression = null)
    {
        if (!condition) Fail($"Requirement failed: {expression}");
    }

    public static string Guard()
    {
        var items = new List<int>();
        try { Require(items.Count > 0); return "no exception"; }
        catch (InvalidOperationException e) { return e.Message; }
    }
    #endregion

    #region throw-expression
    // A throw expression fits into ??, ?: and switch arms.
    public static string Parse(string? text, int kind) =>
        (text ?? throw new ArgumentNullException(nameof(text))).Trim() + kind switch
        {
            0 => "!",
            1 => "?",
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "kind must be 0 or 1"),
        };

    public static (string, string, string) ThrowExpression()
    {
        var ok = Parse(" a ", 1);
        string Try(Func<string> f)
        {
            try { return f(); }
            catch (ArgumentException e) { return e.GetType().Name + ":" + e.ParamName; }
        }
        return (ok, Try(() => Parse(null, 0)), Try(() => Parse("x", 7)));
    }
    #endregion
}
