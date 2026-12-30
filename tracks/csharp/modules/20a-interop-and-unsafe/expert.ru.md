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
status: draft
updated: 2026-12-29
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
[DllImport("native")] static extern IntPtr open_session(string name);
[DllImport("native")] static extern void close_session(IntPtr s);

var s = open_session(userName);
DoWork(s);            // throws -> the session leaks
close_session(s);
```

Замечания: кодировка строки не задана, результат не проверяется на ноль, дескриптор течёт при исключении.

Лучше: собственный `SafeHandle`, возвращаемый прямо из объявления, и `using`:

```csharp
[LibraryImport("native", StringMarshalling = StringMarshalling.Utf8)]
private static partial SessionHandle open_session(string name);
```

> ⚠️ Проверить: фрагменты с библиотекой `native` условные и не запускались.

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
