// Solution: exercise 2 - undo on top of immutable state.
// Module: blazor/20-architecture (exercises)
namespace Solutions;

public sealed class S02_History<TState>(TState initial)
{
    private readonly Stack<TState> past = new();

    public TState State { get; private set; } = initial;
    public bool CanUndo => past.Count > 0;

    public void Apply(Func<TState, TState> change)
    {
        past.Push(State);
        State = change(State);
    }

    public void Undo()
    {
        if (past.TryPop(out var previous))
        {
            State = previous;
        }
    }
}
