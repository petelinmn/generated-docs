---
title: "Дата и время"
lang: ru
track: csharp
kind: module
doc: overview
slug: 09a-date-and-time
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Дата и время

🌐 **Русский** · [English](overview.en.md)

## Коротко

Моменты, даты, время суток, пояса и длительности — разные вещи, и для каждой в .NET есть свой тип.

## Ключевые идеи

- Момент — `DateTimeOffset`; дата — `DateOnly`; время суток — `TimeOnly`.
- Смещение не равно часовому поясу.
- Местное время бывает несуществующим и двусмысленным.
- Машинный текст — формат `O` и `InvariantCulture`.
- Тестируемый код получает время из `TimeProvider`.

## Минимальный пример

```csharp
DateTimeOffset now = DateTimeOffset.UtcNow;
DateOnly today = DateOnly.FromDateTime(now.UtcDateTime);
TimeSpan left = now.AddDays(30) - now;
```

## Когда применять, а когда нет

- ✅ Встроенных типов хватает большинству приложений.
- ❌ При сложной календарной логике посмотрите на NodaTime.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | выбор типа, арифметика, форматы |
| [2. Продвинутая теория](advanced.ru.md) | пояса, летнее время, что хранить, `TimeProvider` |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Types.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- [Глобализация и локализация](../09b-globalization-and-localization/overview.ru.md)
- Пререквизиты: [типы и переменные](../02-types-and-variables/overview.ru.md)
- Рядом: [тестирование](../16-testing-unit/overview.ru.md), [фоновые задачи](../../recipes/background-jobs/overview.ru.md)
- Строки и текст: [02a · Строки и текст в .NET](../02a-strings-and-text/overview.ru.md) — сравнение, культуры, Unicode, кодировки, форматирование, регулярные выражения
- Асинхронность: [10a · Справочник асинхронности .NET](../10a-async-catalog/overview.ru.md)
