// Example: source-generated interop without IJSRuntime, available only in the browser.
// Module: blazor/16-webassembly-in-depth (advanced)
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace Examples;

[SupportedOSPlatform("browser")]
public static partial class Interop
{
    // JavaScript -> .NET
    [JSImport("getUserAgent", "interop")]
    public static partial string GetUserAgent();

    [JSImport("callDotNet", "interop")]
    public static partial Task<int> CallDotNetAsync(int a, int b);

    // Called from JavaScript through getAssemblyExports.
    [JSExport]
    public static int Add(int a, int b) => a + b;
}
