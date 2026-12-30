// Example: measure the bytes a piece of code allocates on the current thread
// Module: csharp/19-performance (basics)
// Tests: dotnet test --filter "FullyQualifiedName~AllocationTests"
namespace Examples;

public static class Allocations
{
    public static long Measure(Action a)
    {
        a(); a();                                   // warm up (JIT, caches)
        long before = GC.GetAllocatedBytesForCurrentThread();
        a();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }
}
