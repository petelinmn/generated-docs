// Example: passing managed code to C: qsort with an UnmanagedCallersOnly comparer.
// Module: csharp/20a-interop-and-unsafe (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Callbacks"
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Examples;

#region callbacks
public static unsafe partial class NativeSort
{
    [LibraryImport(NativeC.Library, EntryPoint = "qsort")]
    private static partial void QSort(void* items, nuint count, nuint size,
        delegate* unmanaged[Cdecl]<void*, void*, int> compare);

    // An exception must never leave this method: it would cross into native code and kill the process.
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int Ascending(void* a, void* b) => (*(int*)a).CompareTo(*(int*)b);

    public static void Sort(Span<int> values)
    {
        fixed (int* p = values)
        {
            QSort(p, (nuint)values.Length, sizeof(int), &Ascending);
        }
    }
}
#endregion
