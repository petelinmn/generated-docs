// Example: a disposable service, to see when a scope is disposed.
// Module: blazor/09-dependency-injection-and-state (advanced)
namespace Examples;

public sealed class DbSession : IDisposable
{
    private static int created;

    public int Number { get; } = Interlocked.Increment(ref created);

    public bool Disposed { get; private set; }

    public void Dispose() => Disposed = true;
}
