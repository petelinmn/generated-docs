// Solution: exercise 2 - immutable snapshots make undo simple.
// Module: blazor/09-dependency-injection-and-state (exercises)
namespace Solutions;

public sealed class History<T>(T initial)
{
    private readonly Stack<T> past = [];

    public T Current { get; private set; } = initial;

    public bool CanUndo => past.Count > 0;

    public void Set(T next)
    {
        past.Push(Current);
        Current = next;
    }

    public void Undo()
    {
        if (past.TryPop(out var previous))
        {
            Current = previous;
        }
    }
}
