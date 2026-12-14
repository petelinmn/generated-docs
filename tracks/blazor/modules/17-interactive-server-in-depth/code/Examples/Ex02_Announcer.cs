// Example: a singleton that all circuits share.
// Module: blazor/17-interactive-server-in-depth (advanced)
namespace Examples;

public sealed class Ex02_Announcer
{
    public event Action<string>? Announced;

    public void Announce(string message) => Announced?.Invoke(message);
}
