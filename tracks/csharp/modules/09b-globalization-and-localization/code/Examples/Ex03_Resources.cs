// Example: localized strings from .resx files with ResourceManager.
// Module: csharp/09b-globalization-and-localization (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Resources"
using System.Globalization;
using System.Resources;

namespace Examples;

#region resources
public static class Messages
{
    private static readonly ResourceManager Resources = new("Examples.Messages", typeof(Messages).Assembly);

    // Text language comes from uiCulture, number formatting from formatCulture.
    public static string OrderTotal(decimal total, CultureInfo uiCulture, CultureInfo formatCulture) =>
        string.Format(formatCulture, Resources.GetString("OrderTotal", uiCulture)!, total);

    public static string Greeting(CultureInfo uiCulture) => Resources.GetString("Greeting", uiCulture)!;
}
#endregion
