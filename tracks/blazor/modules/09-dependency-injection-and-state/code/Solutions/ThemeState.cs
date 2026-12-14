// Solution: exercise 1 - the theme as shared state.
// Module: blazor/09-dependency-injection-and-state (exercises)
namespace Solutions;

public sealed class ThemeState
{
    public bool Dark { get; private set; }

    public event Action? Changed;

    public void Toggle()
    {
        Dark = !Dark;
        Changed?.Invoke();
    }
}
