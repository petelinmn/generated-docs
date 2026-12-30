// Helper: maps the logical library name "c" to the C runtime of the current OS.
// Module: csharp/20a-interop-and-unsafe (basics)
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Examples;

#region resolver
internal static class NativeC
{
    public const string Library = "c";

#pragma warning disable CA2255 // the resolver must be registered before the first P/Invoke call
    [ModuleInitializer]
    internal static void Register() =>
        NativeLibrary.SetDllImportResolver(typeof(NativeC).Assembly, Resolve);
#pragma warning restore CA2255

    private static nint Resolve(string name, Assembly assembly, DllImportSearchPath? path)
    {
        if (name != Library) return 0; // default resolution

        var file = OperatingSystem.IsWindows() ? "ucrtbase.dll"
            : OperatingSystem.IsMacOS() ? "libSystem.dylib"
            : "libc.so.6";
        return NativeLibrary.Load(file, assembly, path);
    }
}
#endregion
