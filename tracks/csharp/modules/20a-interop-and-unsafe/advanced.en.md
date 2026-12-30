---
title: "Interop and unsafe: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 20a-interop-and-unsafe
part: 3
tags: [interop, pinvoke, unsafe, pointers, native-memory]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Interop and unsafe: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Pointers and fixed

[code/Examples/Ex02_Pointers.cs](code/Examples/Ex02_Pointers.cs):

```csharp
public static unsafe long WithPointers(int[] values)
{
    long sum = 0;
    // fixed pins the array: the GC must not move it while we hold its address.
    fixed (int* start = values)
    {
        for (var p = start; p < start + values.Length; p++) sum += *p;
    }

    return sum;
}

public static long WithSpan(ReadOnlySpan<int> values)
{
    long sum = 0;
    foreach (var v in values) sum += v;
    return sum;
}

// Reinterprets the bytes as 32-bit integers without copying.
public static long OfBytes(ReadOnlySpan<byte> bytes) => WithSpan(MemoryMarshal.Cast<byte, int>(bytes));
```

`OfBytes([1,0,0,0,2,0,0,0,9])` gives 3 on a little-endian machine: the ninth byte does not make an `int` and is dropped. The `Span` version checks bounds and needs no `unsafe`.

## Field layout

```csharp
[StructLayout(LayoutKind.Sequential)]
public struct Padded
{
    public byte A;
    public int B;
    public byte C;
}
```

`Unsafe.SizeOf<Padded>()` is 12, while a struct ordered `B, A, C` is 8: fields are aligned. When exchanging with C the layout must match exactly.

## Callbacks

[code/Examples/Ex03_Callbacks.cs](code/Examples/Ex03_Callbacks.cs):

```csharp
[LibraryImport(NativeC.Library, EntryPoint = "qsort")]
private static partial void QSort(void* items, nuint count, nuint size,
    delegate* unmanaged[Cdecl]<void*, void*, int> compare);

// An exception must never leave this method: it would cross into native code and kill the process.
[UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
private static int Ascending(void* a, void* b) => (*(int*)a).CompareTo(*(int*)b);
```

C's `qsort` calls a C# method: `[5,-1,3,0]` → `-1 0 3 5`. If a delegate is passed instead of a function pointer, keep a reference to it while native code may call it.

## Native memory and SafeHandle

[code/Examples/Ex04_NativeMemory.cs](code/Examples/Ex04_NativeMemory.cs):

```csharp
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
```

`SafeHandle` frees the memory once: on `Dispose` or by the finalizer. But a `Span` already handed out learns nothing about the release — do not carry it outside `using`.

## Best practices

- Keep `unsafe` inside a small type with a safe API.
- Check error codes immediately: `SetLastError = true` and `Marshal.GetLastPInvokeError()`.
- Test on all target platforms.

## Common mistakes

- ❌ Keeping a pointer after `fixed`.
- ❌ `stackalloc` with a user-supplied size.
- ❌ An exception out of `UnmanagedCallersOnly`.

## Comparison with other tracks

In [Python](../../../python/overview.en.md) `ctypes` plays this role, in [Rust](../../../rust/overview.en.md) `extern` and `unsafe` blocks.

## Related materials

- [Memory and GC](../12-memory-and-gc/advanced.en.md)

## Sources

- [Unsafe code and pointers](https://learn.microsoft.com/dotnet/csharp/language-reference/unsafe-code)
- [Native memory](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.nativememory)
- [SafeHandle](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.safehandle)
