// Example: initialize once, asynchronously, and do not remember a failure.
// Module: csharp/18a-synchronization-primitives (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Lazy"
namespace Examples;

#region lazy
public sealed class AsyncLazy<T>(Func<Task<T>> factory)
{
    private readonly Lock _gate = new();
    private Task<T>? _task;

    public Task<T> Value
    {
        get
        {
            lock (_gate)
            {
                // Lazy<Task<T>> would keep a failed task for ever; here the next caller tries again.
                if (_task is null || _task.IsFaulted || _task.IsCanceled)
                    _task = Run();
                return _task;
            }
        }
    }

    // Task.Run keeps the factory's synchronous part out of the lock.
    private Task<T> Run() => Task.Run(factory);
}
#endregion
