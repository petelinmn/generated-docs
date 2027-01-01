---
title: "Interop and unsafe"
lang: en
track: csharp
kind: module
doc: overview
slug: 20a-interop-and-unsafe
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [interop, pinvoke, unsafe, pointers, native-memory]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-29
---

# Interop and unsafe

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Interop is calling code outside .NET: system functions and C libraries. `unsafe` permits pointers and manual memory. Both switch off some runtime guarantees, so they are hidden behind a small safe API.

## Key ideas

- P/Invoke calls a function from a native library; `[LibraryImport]` generates marshalling code at compile time.
- Marshalling converts types; blittable types are passed as they are.
- `fixed` pins an object so the garbage collector does not move it.
- A `SafeHandle` owns a native resource.
- `Span<T>` and `MemoryMarshal` without `unsafe` are often enough.

## Minimal example

```csharp
[LibraryImport("c", EntryPoint = "abs")]
public static partial int Abs(int value);
```

## When to use and when not

- ✅ No .NET counterpart: an OS call, an existing C library.
- ✅ A measured bottleneck.
- ❌ "Pointers are faster" without measuring.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | P/Invoke and LibraryImport |
| [2. Advanced](advanced.en.md) | pointers, layout, callbacks, SafeHandle |
| [3. Expert](expert.en.md) | marshalling, internals, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples/](code/Examples/): runnable examples |
| 6. Tests | [code/Tests/](code/Tests/): `dotnet test` inside `code/` |

## Related materials

- Prerequisites: [12 · Memory and GC](../12-memory-and-gc/overview.en.md), [12a · Span and Memory](../12a-span-and-memory/overview.en.md)
- Next: [19 · Performance](../19-performance/overview.en.md), [20 · Source generators](../20-reflection-and-source-generators/overview.en.md)
- [04 · FFI (Rust systems)](../../../rust-systems/modules/04-ffi/overview.en.md)
