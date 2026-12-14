// Solution: exercise 3 - localStorage through [JSImport] without a JavaScript file.
// Module: blazor/16-webassembly-in-depth (exercises)
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace Solutions;

[SupportedOSPlatform("browser")]
public static partial class Storage
{
    [JSImport("globalThis.localStorage.getItem")]
    public static partial string? GetItem(string key);

    [JSImport("globalThis.localStorage.setItem")]
    public static partial void SetItem(string key, string value);
}
