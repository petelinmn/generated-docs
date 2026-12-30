---
title: "Interop и unsafe: базовая теория"
lang: ru
track: csharp
kind: module
doc: basics
slug: 20a-interop-and-unsafe
part: 3
tags: [interop, pinvoke, unsafe, pointers, native-memory]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-30
---

# Interop и unsafe: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [память и GC](../12-memory-and-gc/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Нужная функция есть в C-библиотеке, но не в .NET. К концу модуля читатель объявляет и вызывает её и понимает, что происходит на границе.

## Подготовка

.NET SDK 11. Код — в [code/Examples](code/Examples/), тесты: `dotnet test` в папке `code/`. Нужен `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`: сгенерированный код `LibraryImport` использует указатели.

## Модель: таможня

```mermaid
flowchart LR
  M["managed: string, int[]"] -->|marshalling| N["native: char*, int*"]
  N --> F["C function"]
  F -->|result| M
```

По одну сторону объекты, которые двигает сборщик мусора, по другую — адреса. На границе данные преобразуют или закрепляют.

## Где искать библиотеку

Стандартная библиотека C называется по-разному: `ucrtbase.dll`, `libc.so.6`, `libSystem.dylib`. [code/Examples/NativeC.cs](code/Examples/NativeC.cs) подставляет нужное имя вместо `"c"`:

```csharp
private static nint Resolve(string name, Assembly assembly, DllImportSearchPath? path)
{
    if (name != Library) return 0; // default resolution

    var file = OperatingSystem.IsWindows() ? "ucrtbase.dll"
        : OperatingSystem.IsMacOS() ? "libSystem.dylib"
        : "libc.so.6";
    return NativeLibrary.Load(file, assembly, path);
}
```

Примеры проверены на Windows и Linux (Ubuntu 24.04).

> ⚠️ Проверить: ветка для macOS не запускалась.

## Объявление и вызов

[code/Examples/Ex01_PInvoke.cs](code/Examples/Ex01_PInvoke.cs):

```csharp
public static partial class CString
{
    [LibraryImport(NativeC.Library, EntryPoint = "strlen", StringMarshalling = StringMarshalling.Utf8)]
    public static partial nuint ByteLength(string text);

    [LibraryImport(NativeC.Library, EntryPoint = "abs")]
    public static partial int Abs(int value);
}
```

```text
ByteLength("tea")  -> 3
ByteLength("чай")  -> 6
ByteLength("a\0b") -> 1
Abs(-5)            -> 5
```

Разбор: строка преобразуется в UTF-8 (кириллица — 2 байта на букву); C считает строку законченной на первом нуле; `size_t` соответствует `nuint`.

Ошибки обнаруживаются только при вызове: нет библиотеки — `DllNotFoundException`, нет функции — `EntryPointNotFoundException`. Неверная сигнатура может не дать исключения вовсе и испортить память.

## Когда использовать

| Ситуация | Выбор |
|---|---|
| есть API в .NET | он |
| новая сигнатура | `LibraryImport` |
| сложные случаи, не поддержанные генератором | `DllImport` |
| много функций Windows | пакет `Microsoft.Windows.CsWin32` |
| процесс с нестабильной библиотекой | вынести в отдельный процесс |

## Попробуйте сами

<details>
<summary>Объявите <code>strlen</code> с возвратом <code>int</code>.</summary>

Обычно «сработает», но на 64-битной системе сигнатура неверна: тип шириной `size_t`.

</details>

<details>
<summary>Напишите <code>EntryPoint = "no_such"</code>.</summary>

`EntryPointNotFoundException` при первом вызове.

</details>

## Ошибки новичка

- ❌ Переносить `long` из C на Linux и Windows одинаково: на Windows он 32-битный.
- ❌ Не указать кодировку строк.
- ❌ Доверять тому, что «не упало».

## Итоги

- Сигнатура — договор, который никто не проверяет.
- `LibraryImport` — выбор по умолчанию.
- Строки маршалятся с заданной кодировкой.

**Дальше:** указатели, callbacks и владение памятью — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Span и Memory](../12a-span-and-memory/basics.ru.md)

## Источники

- [Platform Invoke](https://learn.microsoft.com/dotnet/standard/native-interop/pinvoke)
- [LibraryImport source generation](https://learn.microsoft.com/dotnet/standard/native-interop/pinvoke-source-generation)
