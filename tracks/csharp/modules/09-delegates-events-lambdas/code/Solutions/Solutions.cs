// Solutions to the exercises of module csharp/09-delegates-events-lambdas.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
namespace Solutions;

// Exercise 2: the standard event pattern.
public class ClickArgs(string label) : EventArgs
{
    public string Label { get; } = label;
}

public class Button
{
    public event EventHandler<ClickArgs>? Clicked;
    public void Click(string label) => Clicked?.Invoke(this, new ClickArgs(label));
}

// Exercise 5: unsubscribing through IDisposable avoids leaks and the "same lambda" trap.
public class Publisher
{
    private event Action<string>? Message;
    private int _n;
    public int Count => _n;

    public IDisposable Subscribe(Action<string> handler)
    {
        Message += handler; _n++;
        return new Unsubscriber(() => { Message -= handler; _n--; });
    }

    public void Publish(string m) => Message?.Invoke(m);

    private sealed class Unsubscriber(Action onDispose) : IDisposable
    {
        private Action? _a = onDispose;
        public void Dispose() { _a?.Invoke(); _a = null; }
    }
}

public static class Exercises
{
    // Exercise 1: a function that returns a function (the lambda captures f and g).
    public static Func<int, int> Compose(Func<int, int> f, Func<int, int> g) => x => g(f(x));

    // Exercise 3: call every handler even if one throws.
    public static void InvokeAll(Action a)
    {
        var errors = new List<Exception>();
        foreach (Action h in a.GetInvocationList())
        {
            try { h(); }
            catch (Exception e) { errors.Add(e); }
        }
        if (errors.Count > 0) throw new AggregateException(errors);
    }

    // Exercise 4: a closure captures the variable, not its value.
    public static List<Func<int>> SharedVariable()
    {
        var result = new List<Func<int>>();
        for (int i = 0; i < 3; i++) result.Add(() => i);
        return result;
    }

    public static List<Func<int>> CopyPerIteration()
    {
        var result = new List<Func<int>>();
        for (int i = 0; i < 3; i++) { int copy = i; result.Add(() => copy); }
        return result;
    }
}
