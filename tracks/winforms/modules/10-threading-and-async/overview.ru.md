---
title: "Потоки и асинхронность"
lang: ru
track: winforms
kind: module
doc: overview
slug: 10-threading-and-async
part: 2
levels: [1, 2, 3, 4]
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Потоки и асинхронность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Элементы меняет только поток, который их создал. Долгую работу выносят из него через `await` и `Task.Run`, а обратно возвращаются сами после `await` или через `InvokeAsync`.

## Ключевые идеи

- Занятый UI-поток — замёрзшее окно.
- `await` в обработчике возвращает в UI-поток.
- Ввод-вывод — через `await`, вычисления — через `Task.Run`.
- `.Result` и `.Wait()` на UI-потоке ведут к зависанию.
- Прогресс — `IProgress<T>`, отмена — `CancellationToken`.

## Минимальный пример

```csharp
load.Click += async (_, _) =>
{
    var total = await Task.Run(CountTotal);
    status.Text = total.ToString();
};
```

## Когда применять, а когда нет

- ✅ Всё, что дольше долей секунды.
- ❌ `Task.Run` вокруг уже асинхронного вызова ради «фона».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | UI-поток, `async`/`await`, `Task.Run`, `InvokeAsync` |
| [2. Продвинутая теория](advanced.ru.md) | прогресс, отмена, взаимная блокировка |
| [3. Экспертная теория](expert.ru.md) | `SynchronizationContext`, способы маршалинга, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 10-threading-and-async level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 10-threading-and-async level 6` |

## Связанные материалы

- Пререквизиты: [01 · Первое приложение](../01-first-app/overview.ru.md), [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)
- Дальше: [11 · Свои элементы управления](../11-custom-controls/overview.ru.md)
