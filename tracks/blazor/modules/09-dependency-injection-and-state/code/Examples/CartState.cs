// Example: a state container - data plus a "something changed" event.
// Module: blazor/09-dependency-injection-and-state (basics)
namespace Examples;

public sealed class CartState
{
    private readonly List<string> items = [];

    public IReadOnlyList<string> Items => items;

    public event Action? Changed;

    public void Add(string item)
    {
        items.Add(item);
        Changed?.Invoke();
    }
}
