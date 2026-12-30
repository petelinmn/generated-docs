---
title: "Interop и unsafe: экспертная теория"
lang: ru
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

# Interop и unsafe: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`DllImport` строит заглушку маршалинга во время выполнения, `LibraryImport` — генерирует C#-код при сборке: его можно читать и отлаживать, и он совместим с Native AOT. На время нативного вызова поток переходит в режим, в котором сборщик мусора его не ждёт; поэтому короткий вызов всё же не бесплатен, и есть атрибут `SuppressGCTransition` для крошечных функций с жёсткими ограничениями.

Blittable-тип (целые, `float`, структуры из них) имеет одинаковое представление по обе стороны и не копируется. `bool` и `char` — нет:

```csharp
struct Flags { public bool A; public char B; }
// Unsafe.SizeOf<Flags>() == 4, Marshal.SizeOf<Flags>() == 8
```

## Справочник

| Средство | Назначение |
|---|---|
| `nint`, `nuint` | целое размером с указатель |
| `fixed`, `GCHandle`, `PinnedGCHandle<T>` | закрепление |
| `stackalloc` | память на стеке |
| `NativeMemory.Alloc/Free` | неуправляемая куча |
| `[InlineArray(n)]` | массив фиксированной длины внутри структуры |
| `[StructLayout(LayoutKind.Explicit)]` | объединения |
| `MemoryMarshal`, `CollectionsMarshal`, `Unsafe` | низкоуровневый доступ без указателей |

```csharp
[StructLayout(LayoutKind.Explicit)] struct Bits { [FieldOffset(0)] public float F; [FieldOffset(0)] public int I; }
// new Bits { F = 1.0f }.I == 0x3F800000

var list = new List<int> { 1, 2 };
CollectionsMarshal.AsSpan(list)[0] = 100;   // list[0] == 100
```

### Соответствие типов C и C#

| C | C# | Замечание |
|---|---|---|
| `int` | `int` | 32 бита |
| `long` | `CLong` | `long` в C занимает 4 байта в Windows и 8 в 64-битном Linux; `CLong` повторяет это |
| `size_t` | `nuint` | размер указателя |
| `char*` (UTF-8) | `string` | `StringMarshalling = StringMarshalling.Utf8` |
| `wchar_t*` (Windows) | `string` | `StringMarshalling.Utf16` |
| `BOOL` (Win32) | `bool` | `[MarshalAs(UnmanagedType.Bool)]` |
| `T*` (буфер) | `Span<T>`, `ReadOnlySpan<T>`, `T[]` | длину передают отдельным параметром |
| указатель на функцию | `delegate* unmanaged<...>` | метод помечают `[UnmanagedCallersOnly]` |
| непрозрачный дескриптор | `SafeHandle` | возвращается прямо из объявления |

`LibraryImport` не угадывает маршалинг: без `StringMarshalling` у строки или `MarshalAs` у `bool` сборка падает с ошибкой `SYSLIB1051`.

### Работа с библиотекой вручную

| Средство | Назначение |
|---|---|
| `NativeLibrary.Load`, `TryLoad`, `GetExport` | загрузить библиотеку и получить адрес функции |
| `Marshal.GetDelegateForFunctionPointer<T>` | вызвать функцию по адресу через делегат |
| `Marshal.StringToCoTaskMemUTF8`, `FreeCoTaskMem` | строка UTF-8 в неуправляемой памяти |
| `SetLastError = true` + `Marshal.GetLastPInvokeError()` | код ошибки последнего вызова |
| `fixed byte Data[16]` | буфер фиксированного размера внутри `unsafe`-структуры (`sizeof` = 16) |
| `"abc"u8` | литерал UTF-8; за последним байтом лежит нулевой |

## Подвохи

- Неверная сигнатура портит память, а падение происходит позже и в другом месте.
- `Span` из `CollectionsMarshal` перестаёт относиться к списку после его роста.
- `MemoryMarshal.Cast` зависит от порядка байтов.
- Большой `stackalloc` завершает процесс переполнением стека, это не перехватывается.
- `Unsafe.As` не проверяет типы.

## Компромиссы и альтернативы

`unsafe` убирает проверки границ, но современный JIT часто убирает их сам на `Span`. Сначала измерьте в [BenchmarkDotNet](../19-performance/overview.ru.md). Альтернативы нативной библиотеке: управляемый порт или отдельный сервис.

## Code review

Плохо:

```csharp
[DllImport("c")] static extern IntPtr fopen(string path, string mode);
[DllImport("c")] static extern int fclose(IntPtr stream);

var f = fopen(path, "r");
DoWork(f);            // throws -> the handle leaks
fclose(f);
```

Замечания: кодировка строки не задана, результат не проверяется, дескриптор течёт при исключении.

Лучше: Собственный `SafeHandle`, возвращаемый прямо из объявления, и `using` (имя `"c"` разрешается так же, как в [базовой теории](basics.ru.md)):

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

## Чек-лист code review

- Совпадают ли типы, кодировка и соглашение о вызове с заголовком C?
- Кто освобождает каждую выделенную память?
- Не утекает ли указатель из `fixed`?
- Ограничен ли `stackalloc`?
- Не бросает ли callback исключений?
- Нельзя ли обойтись `Span`?

## Вопросы с собеседований

**1. `DllImport` против `LibraryImport`?**

<details><summary>Ответ</summary>

Заглушка во время выполнения против генерации при сборке.

</details>

**2. Что такое blittable?**

<details><summary>Ответ</summary>

Одинаковое представление в управляемой и нативной памяти.

</details>

**3. Зачем `fixed`?**

<details><summary>Ответ</summary>

Запретить GC переместить объект.

</details>

**4. Зачем `SafeHandle`?**

<details><summary>Ответ</summary>

Надёжное однократное освобождение.

</details>

**5. Что будет при исключении в `UnmanagedCallersOnly`?**

<details><summary>Ответ</summary>

Процесс завершится.

</details>

**6. Почему хранят делегат-callback?**

<details><summary>Ответ</summary>

Иначе GC соберёт его, пока нативный код держит указатель.

</details>

**7. Размер `Flags` с `bool` и `char`?**

<details><summary>Ответ</summary>

4 управляемый, 8 при маршалинге.

</details>

**8. Когда `stackalloc`?**

<details><summary>Ответ</summary>

Маленький буфер с известной границей.

</details>

**9. Что такое закрепление и чем оно вредно?**

<details><summary>Ответ</summary>

Фрагментирует кучу, если длится долго.

</details>

**10. Как передать ошибку из C?**

<details><summary>Ответ</summary>

Код возврата или last error, читать сразу.

</details>

## Шпаргалка

- `LibraryImport` + `SafeHandle`.
- `Span` прежде указателей.
- Сигнатуры сверять с заголовком.

## Связанные материалы

- [Генераторы кода](../20-reflection-and-source-generators/expert.ru.md)

## Источники

- [Native interoperability best practices](https://learn.microsoft.com/dotnet/standard/native-interop/best-practices)
- [Blittable and non-blittable types](https://learn.microsoft.com/dotnet/framework/interop/blittable-and-non-blittable-types)
