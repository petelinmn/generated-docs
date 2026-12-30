---
title: "Упражнения: Interop и unsafe"
lang: ru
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

# Упражнения: Interop и unsafe

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами. Они же запускаются из [code/Solutions/](code/Solutions/), тесты — в [code/Tests/](code/Tests/).

## 1. 🟢 Hex без лишних строк

**Задача:** превратить байты в hex через буфер на стеке.

**Ожидаемый результат:** `00ff10`.

<details><summary>Подсказка</summary>

`stackalloc` для коротких входов.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Заголовок записи

**Задача:** прочитать структуру из байтов.

**Ожидаемый результат:** версия 2, длина 10 для `[2,0,10,0,0,0]`.

<details><summary>Подсказка</summary>

`Pack = 1` и `MemoryMarshal.Read`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Обмен через указатели

**Задача:** поменять местами два значения.

**Ожидаемый результат:** `(2, 1)`.

<details><summary>Подсказка</summary>

Кортеж с разыменованием.

</details>

<details><summary>Решение</summary>

```csharp
public static void Swap(int* a, int* b) => (*a, *b) = (*b, *a);
```

</details>
