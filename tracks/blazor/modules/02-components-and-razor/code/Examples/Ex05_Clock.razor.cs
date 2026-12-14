// Example: the code-behind half of Ex05_Clock.
// Module: blazor/02-components-and-razor (advanced)
using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace Examples;

public partial class Ex05_Clock
{
    // Injecting TimeProvider instead of calling DateTime.Now keeps the component testable.
    [Inject]
    private TimeProvider Time { get; set; } = default!;

    [Parameter]
    public string Label { get; set; } = "UTC";

    private string Now { get; set; } = "";

    protected override void OnInitialized() => Refresh();

    private void Refresh() =>
        Now = Time.GetUtcNow().ToString("HH:mm:ss", CultureInfo.InvariantCulture);
}
