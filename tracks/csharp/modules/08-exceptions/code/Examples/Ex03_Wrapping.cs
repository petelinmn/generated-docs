// Example: wrapping keeps the cause, "throw;" keeps the stack trace.
// Module: csharp/08-exceptions (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Wrapping"
using System.Runtime.CompilerServices;

namespace Examples;

public static class Wrapping
{
    // NoInlining keeps the frame visible in the stack trace in Release builds too.
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Thrower() => throw new InvalidOperationException("boom");

    public static void Wrap()
    {
        try { Thrower(); }
        catch (Exception e) { throw new ApplicationException("wrapped", e); }
    }

    public static void Rethrow()
    {
        try { Thrower(); }
        catch (Exception) { throw; }
    }

    public static void RethrowLosingStack()
    {
        try { Thrower(); }
#pragma warning disable CA2200 // shown on purpose: the original stack trace is lost
        catch (Exception ex) { throw ex; }
#pragma warning restore CA2200
    }
}
