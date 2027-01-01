---
title: "Interop и unsafe"
lang: ru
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

# Interop и unsafe

🌐 **Русский** · [English](overview.en.md)

## Коротко

Interop — вызов кода вне .NET: системных функций и библиотек на C. `unsafe` разрешает указатели и ручную память. Оба инструмента отключают часть гарантий runtime, поэтому их прячут за небольшим безопасным API.

## Ключевые идеи

- P/Invoke вызывает функцию из нативной библиотеки; `[LibraryImport]` генерирует код маршалинга при компиляции.
- Маршалинг (marshalling) преобразует типы; blittable-типы передаются как есть.
- `fixed` закрепляет объект, чтобы сборщик мусора его не переместил.
- Нативным ресурсом владеет `SafeHandle`.
- Часто хватает `Span<T>` и `MemoryMarshal` без `unsafe`.

## Минимальный пример

```csharp
[LibraryImport("c", EntryPoint = "abs")]
public static partial int Abs(int value);
```

## Когда применять, а когда нет

- ✅ Нет .NET-аналога: вызов ОС, готовая C-библиотека.
- ✅ Измеренное узкое место.
- ❌ «Указатели быстрее» без замера.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | P/Invoke и LibraryImport |
| [2. Продвинутая теория](advanced.ru.md) | указатели, layout, callbacks, SafeHandle |
| [3. Экспертная теория](expert.ru.md) | маршалинг, устройство, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples/](code/Examples/): запускаемые примеры |
| 6. Тесты | [code/Tests/](code/Tests/): `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [12 · Память и GC](../12-memory-and-gc/overview.ru.md), [12a · Span и Memory](../12a-span-and-memory/overview.ru.md)
- Дальше: [19 · Производительность](../19-performance/overview.ru.md), [20 · Генераторы кода](../20-reflection-and-source-generators/overview.ru.md)
- [04 · FFI (Rust systems)](../../../rust-systems/modules/04-ffi/overview.ru.md)
