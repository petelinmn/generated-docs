---
title: "Тестирование"
lang: ru
track: wpf
kind: module
doc: overview
slug: 18-testing
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Тестирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Основную часть WPF-приложения тестируют через view model обычными тестами, элементы — в STA-потоке, а сквозные сценарии — через UI Automation.

## Ключевые идеи

- MVVM делает логику тестируемой.
- Элементам нужен STA.
- Очередь диспетчера надо отрабатывать.
- Ошибки привязки — в тест.
- `FindName` вместо internal-полей.
- UI-тестов мало.

## Минимальный пример

```csharp
var model = new OrderViewModel { Quantity = 3 };
Assert.Equal(300m, model.Total);
```

## Когда применять, а когда нет

- ✅ Логика и привязки.
- ❌ Попиксельная проверка всего интерфейса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тесты view model, тесты элементов в STA |
| [2. Продвинутая теория](advanced.ru.md) | ошибки привязки, очередь диспетчера, UI Automation |
| [3. Экспертная теория](expert.ru.md) | пирамида тестов, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 18-testing level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 18-testing level 6` |

## Связанные материалы

- Пререквизиты: [06 · MVVM и команды](../06-mvvm-and-commands/overview.ru.md)
- Дальше: [19 · Архитектура приложения](../19-application-architecture/overview.ru.md)
