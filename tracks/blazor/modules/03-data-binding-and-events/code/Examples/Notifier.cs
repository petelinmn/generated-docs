// Example: an event raised outside the renderer's synchronization context.
// Module: blazor/03-data-binding-and-events (expert)
namespace Examples;

public sealed class Notifier
{
    public event Action<string>? Message;

    public void Publish(string text) => Message?.Invoke(text);
}
