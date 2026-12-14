// Solution: exercise 1 - a view model for a todo screen.
// Module: blazor/20-architecture (exercises)
namespace Solutions;

public sealed class S01_TodoViewModel
{
    private readonly List<string> items = [];

    public IReadOnlyList<string> Items => items;
    public string Text { get; set; } = "";
    public bool CanAdd => !string.IsNullOrWhiteSpace(Text);

    public void Add()
    {
        if (!CanAdd)
        {
            return;
        }
        items.Add(Text.Trim());
        Text = "";
    }
}
