---
title: "Interop and unsafe: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 20a-interop-and-unsafe
part: 3
tags: [interop, pinvoke, unsafe, pointers, native-memory]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Interop and unsafe: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`DllImport` builds a marshalling stub at run time, `LibraryImport` generates C# code at build time: it can be read and debugged and works with Native AOT. During a native call the thread switches to a mode in which the garbage collector does not wait for it; so even a short call is not free, and there is the `SuppressGCTransition` attribute for tiny functions under strict conditions.

A blittable type (integers, `float`, structs of them) has the same representation on both sides and is not copied. `bool` and `char` are not:

```csharp
struct Flags { public bool A; public char B; }
// Unsafe.SizeOf<Flags>() == 4, Marshal.SizeOf<Flags>() == 8
```

## Reference

| Tool | Purpose |
|---|---|
| `nint`, `nuint` | pointer-sized integer |
| `fixed`, `GCHandle`, `PinnedGCHandle<T>` | pinning |
| `stackalloc` | stack memory |
| `NativeMemory.Alloc/Free` | unmanaged heap |
| `[InlineArray(n)]` | a fixed-length array inside a struct |
| `[StructLayout(LayoutKind.Explicit)]` | unions |
| `MemoryMarshal`, `CollectionsMarshal`, `Unsafe` | low-level access without pointers |

```csharp
[StructLayout(LayoutKind.Explicit)] struct Bits { [FieldOffset(0)] public float F; [FieldOffset(0)] public int I; }
// new Bits { F = 1.0f }.I == 0x3F800000

var list = new List<int> { 1, 2 };
CollectionsMarshal.AsSpan(list)[0] = 100;   // list[0] == 100
```

### C to C# type mapping

| C | C# | Note |
|---|---|---|
| `int` | `int` | 32 bits |
| `long` | `CLong` | C `long` is 4 bytes on Windows and 8 on 64-bit Linux; `CLong` follows that |
| `size_t` | `nuint` | pointer size |
| `char*` (UTF-8) | `string` | `StringMarshalling = StringMarshalling.Utf8` |
| `wchar_t*` (Windows) | `string` | `StringMarshalling.Utf16` |
| `BOOL` (Win32) | `bool` | `[MarshalAs(UnmanagedType.Bool)]` |
| `T*` (buffer) | `Span<T>`, `ReadOnlySpan<T>`, `T[]` | pass the length as a separate parameter |
| function pointer | `delegate* unmanaged<...>` | mark the method `[UnmanagedCallersOnly]` |
| opaque handle | `SafeHandle` | returned straight from the declaration |

`LibraryImport` does not guess marshalling: without `StringMarshalling` on a string or `MarshalAs` on a `bool` the build fails with `SYSLIB1051`.

### Working with a library by hand

| Tool | Purpose |
|---|---|
| `NativeLibrary.Load`, `TryLoad`, `GetExport` | load a library and get a function address |
| `Marshal.GetDelegateForFunctionPointer<T>` | call a function by address through a delegate |
| `Marshal.StringToCoTaskMemUTF8`, `FreeCoTaskMem` | a UTF-8 string in unmanaged memory |
| `SetLastError = true` + `Marshal.GetLastPInvokeError()` | the error code of the last call |
| `fixed byte Data[16]` | a fixed-size buffer inside an `unsafe` struct (`sizeof` = 16) |
| `"abc"u8` | a UTF-8 literal; a zero byte follows the last one |

## Gotchas

- A wrong signature corrupts memory and the crash happens later and elsewhere.
- A `Span` from `CollectionsMarshal` stops referring to the list after it grows.
- `MemoryMarshal.Cast` depends on byte order.
- A large `stackalloc` ends the process with a stack overflow that cannot be caught.
- `Unsafe.As` does not check types.

## Trade-offs and alternatives

`unsafe` removes bounds checks, but the modern JIT often removes them itself over a `Span`. Measure with [BenchmarkDotNet](../19-performance/overview.en.md) first. Alternatives to a native library: a managed port or a separate service.

## Code review

Bad:

```csharp
[DllImport("c")] static extern IntPtr fopen(string path, string mode);
[DllImport("c")] static extern int fclose(IntPtr stream);

var f = fopen(path, "r");
DoWork(f);            // throws -> the handle leaks
fclose(f);
```

Comments: the string encoding is not set, the result is not checked, the handle leaks on an exception.

Better: Your own `SafeHandle` returned straight from the declaration, and `using` (the name `"c"` is resolved as in [basics](basics.en.md)):

```csharp
sealed class FileStreamHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    public FileStreamHandle() : base(ownsHandle: true) { }
    protected override bool ReleaseHandle() => Native.fclose(handle) == 0;
}

static partial class Native
{
    [LibraryImport("c", StringMarshalling = StringMarshalling.Utf8, SetLastError = true)]
    public static partial FileStreamHandle fopen(string path, string mode);

    [LibraryImport("c")]
    public static partial int fclose(nint stream);
}

using var file = Native.fopen(path, "r");
if (file.IsInvalid) throw new IOException($"fopen failed: {Marshal.GetLastPInvokeError()}");
```

## Code review checklist

- Do types, encoding and calling convention match the C header?
- Who frees every allocation?
- Does a pointer from `fixed` not escape?
- Is `stackalloc` bounded?
- Does the callback not throw?
- Could a `Span` do instead?

## Interview questions

**1. `DllImport` versus `LibraryImport`?**

<details><summary>Answer</summary>

A run-time stub versus build-time generation.

</details>

**2. What is blittable?**

<details><summary>Answer</summary>

The same representation in managed and native memory.

</details>

**3. Why `fixed`?**

<details><summary>Answer</summary>

To forbid the GC from moving the object.

</details>

**4. Why `SafeHandle`?**

<details><summary>Answer</summary>

Reliable one-time release.

</details>

**5. What happens on an exception in `UnmanagedCallersOnly`?**

<details><summary>Answer</summary>

The process terminates.

</details>

**6. Why keep a callback delegate?**

<details><summary>Answer</summary>

Otherwise the GC collects it while native code holds the pointer.

</details>

**7. The size of `Flags` with `bool` and `char`?**

<details><summary>Answer</summary>

4 managed, 8 when marshalled.

</details>

**8. When `stackalloc`?**

<details><summary>Answer</summary>

A small buffer with a known bound.

</details>

**9. What is pinning and why can it hurt?**

<details><summary>Answer</summary>

It fragments the heap if it lasts long.

</details>

**10. How is an error passed from C?**

<details><summary>Answer</summary>

A return code or last error, read immediately.

</details>

## Cheat sheet

- `LibraryImport` + `SafeHandle`.
- `Span` before pointers.
- Check signatures against the header.

## Related materials

- [Source generators](../20-reflection-and-source-generators/expert.en.md)

## Sources

- [Native interoperability best practices](https://learn.microsoft.com/dotnet/standard/native-interop/best-practices)
- [Blittable and non-blittable types](https://learn.microsoft.com/dotnet/framework/interop/blittable-and-non-blittable-types)
