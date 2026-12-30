---
title: "Interop и unsafe: продвинутая теория"
lang: ru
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

# Interop и unsafe: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Указатели и fixed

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

`OfBytes([1,0,0,0,2,0,0,0,9])` даёт 3 на little-endian машине: девятый байт не образует `int` и отбрасывается. Вариант со `Span` проверяет границы и не требует `unsafe`.

## Расположение полей

```csharp
[StructLayout(LayoutKind.Sequential)]
public struct Padded
{
    public byte A;
    public int B;
    public byte C;
}
```

`Unsafe.SizeOf<Padded>()` — 12, а структура с порядком `B, A, C` — 8: поля выравниваются. При обмене с C layout должен совпадать точно.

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

`qsort` из C вызывает метод C#: `[5,-1,3,0]` → `-1 0 3 5`. Если вместо указателя на функцию передан делегат, ссылку на него нужно хранить, пока нативный код может его вызвать.

## Нативная память и SafeHandle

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

`SafeHandle` освобождает память один раз: при `Dispose` или финализатором. Но уже выданный `Span` не узнает об освобождении — не выносите его за пределы `using`.

## Лучшие практики

- `unsafe` — внутри маленького типа с безопасным API.
- Коды ошибок проверять сразу: `SetLastError = true` и `Marshal.GetLastPInvokeError()`.
- Тестировать на всех целевых платформах.

## Частые ошибки

- ❌ Сохранить указатель после `fixed`.
- ❌ `stackalloc` с размером от пользователя.
- ❌ Исключение из `UnmanagedCallersOnly`.

## Сравнение с другими треками

В [Python](../../../python/overview.ru.md) ту же роль играет `ctypes`, в [Rust](../../../rust/overview.ru.md) — `extern` и блоки `unsafe`.

## Связанные материалы

- [Память и GC](../12-memory-and-gc/advanced.ru.md)

## Источники

- [Unsafe code and pointers](https://learn.microsoft.com/dotnet/csharp/language-reference/unsafe-code)
- [Native memory](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.nativememory)
- [SafeHandle](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.safehandle)
