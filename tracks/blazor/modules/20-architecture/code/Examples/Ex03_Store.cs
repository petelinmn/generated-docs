// Example: one-way data flow: actions change an immutable state.
// Module: blazor/20-architecture (advanced)
namespace Examples;

public sealed record CartState(IReadOnlyList<string> Items)
{
    public static readonly CartState Empty = new([]);
}

public abstract record CartAction;
public sealed record Add(string Item) : CartAction;
public sealed record Clear : CartAction;

public sealed class CartStore
{
    public CartState State { get; private set; } = CartState.Empty;
    public event Action? Changed;

    public void Dispatch(CartAction action)
    {
        var next = Reduce(State, action);
        if (!ReferenceEquals(next, State))
        {
            State = next;
            Changed?.Invoke();
        }
    }

    // A pure function: the same state and action always give the same result.
    public static CartState Reduce(CartState state, CartAction action) => action switch
    {
        Add add => new([.. state.Items, add.Item]),
        Clear when state.Items.Count > 0 => CartState.Empty,
        _ => state
    };
}
