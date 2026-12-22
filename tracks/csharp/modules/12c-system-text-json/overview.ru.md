---
title: "System.Text.Json"
lang: ru
track: csharp
kind: module
doc: overview
slug: 12c-system-text-json
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [json,serialization,system-text-json,source-generators]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# System.Text.Json

🌐 **Русский** · [English](overview.en.md)

## Коротко

Встроенная библиотека .NET для JSON: быстрая, строгая к регистру по умолчанию, с генерацией кода для AOT.

## Ключевые идеи

- Настройки создают один раз.
- Веб-настройки и настройки по умолчанию различаются.
- Для входных данных ужесточайте контракт.
- Полиморфизм — только с явным списком типов.
- `JsonSerializerContext` — для trimming и AOT.

## Минимальный пример

```csharp
string json = JsonSerializer.Serialize(new { Id = 1 }, JsonSerializerOptions.Web);
```

## Когда применять, а когда нет

- ✅ Выбор по умолчанию для JSON в .NET.
- ❌ Если нужны особенности, которые есть только в сторонней библиотеке.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сериализация, значения по умолчанию |
| [2. Продвинутая теория](advanced.ru.md) | строгий контракт, конвертеры, полиморфизм |
| [3. Экспертная теория](expert.ru.md) | генерация кода, потоки, DOM, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Basics.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [записи](../05-interfaces-structs-records/overview.ru.md)
- Рядом: [Minimal API](../14-aspnet-core-minimal-api/overview.ru.md), [генераторы кода](../20-reflection-and-source-generators/overview.ru.md), [Refit](../../libraries/refit/overview.ru.md)
- [Ввод-вывод и кодирование в Go](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Ввод-вывод и serde в Rust](../../../rust/modules/14-io-and-serde/overview.ru.md)
- ASP.NET Core: [Minimal API](../../../aspnet-core/modules/04-minimal-apis/overview.ru.md)
- Строки и текст: [02a · Строки и текст в .NET](../02a-strings-and-text/overview.ru.md) — сравнение, культуры, Unicode, кодировки, форматирование, регулярные выражения
