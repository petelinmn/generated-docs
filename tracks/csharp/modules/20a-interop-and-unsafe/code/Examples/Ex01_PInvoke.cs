// Example: calling C functions with source-generated P/Invoke.
// Module: csharp/20a-interop-and-unsafe (basics)
// Tests: dotnet test --filter "FullyQualifiedName~PInvoke"
using System.Runtime.InteropServices;

namespace Examples;

#region pinvoke
public static partial class CString
{
    [LibraryImport(NativeC.Library, EntryPoint = "strlen", StringMarshalling = StringMarshalling.Utf8)]
    public static partial nuint ByteLength(string text);

    [LibraryImport(NativeC.Library, EntryPoint = "abs")]
    public static partial int Abs(int value);
}
#endregion
