---
title: "Exercises: Interop and unsafe"
lang: en
track: csharp
kind: module
doc: exercises
slug: 20a-interop-and-unsafe
part: 3
tags: [interop, pinvoke, unsafe, pointers, native-memory]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Exercises: Interop and unsafe

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers. They are also runnable in [code/Solutions/](code/Solutions/), with tests in [code/Tests/](code/Tests/).

## 1. 🟢 Hex without extra strings

**Task:** turn bytes into hex via a stack buffer.

**Expected result:** `00ff10`.

<details><summary>Hint</summary>

`stackalloc` for short inputs.

</details>

<details><summary>Solution</summary>

[code/Solutions/Solutions.cs](code/Solutions/Solutions.cs):

```csharp
public static string Format(ReadOnlySpan<byte> bytes)
{
    const string digits = "0123456789abcdef";
    Span<char> buffer = bytes.Length <= 64 ? stackalloc char[bytes.Length * 2] : new char[bytes.Length * 2];
    for (var i = 0; i < bytes.Length; i++)
    {
        buffer[2 * i] = digits[bytes[i] >> 4];
        buffer[2 * i + 1] = digits[bytes[i] & 0xF];
    }

    return new string(buffer);
}
```

</details>

## 2. 🟡 A record header

**Task:** read a struct from bytes.

**Expected result:** version 2, length 10 for `[2,0,10,0,0,0]`.

<details><summary>Hint</summary>

`Pack = 1` and `MemoryMarshal.Read`.

</details>

<details><summary>Solution</summary>

```csharp
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct Header
{
    public ushort Version;
    public int Length;
}

public static Header Read(ReadOnlySpan<byte> bytes) => MemoryMarshal.Read<Header>(bytes);
```

</details>

## 3. 🔴 Swapping through pointers

**Task:** swap two values.

**Expected result:** `(2, 1)`.

<details><summary>Hint</summary>

A tuple with dereferencing.

</details>

<details><summary>Solution</summary>

```csharp
public static void Swap(int* a, int* b) => (*a, *b) = (*b, *a);
```

</details>
