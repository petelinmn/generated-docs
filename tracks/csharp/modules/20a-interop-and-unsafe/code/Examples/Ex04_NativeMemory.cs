// Example: unmanaged memory owned by a SafeHandle.
// Module: csharp/20a-interop-and-unsafe (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~NativeMemory"
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;

namespace Examples;

#region safehandle
public sealed class NativeBuffer : SafeHandleZeroOrMinusOneIsInvalid
{
    public int Length { get; }

    public unsafe NativeBuffer(int length) : base(ownsHandle: true)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        Length = length;
        SetHandle((nint)NativeMemory.AllocZeroed((nuint)length));
    }

    public unsafe Span<byte> AsSpan()
    {
        ObjectDisposedException.ThrowIf(IsClosed, this);
        return new Span<byte>((void*)handle, Length);
    }

    protected override unsafe bool ReleaseHandle()
    {
        NativeMemory.Free((void*)handle);
        return true;
    }
}
#endregion
