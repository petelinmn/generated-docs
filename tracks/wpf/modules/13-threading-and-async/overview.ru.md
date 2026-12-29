---
title: "Потоки и async"
lang: ru
track: wpf
kind: module
doc: overview
slug: 13-threading-and-async
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, dispatcher, async-await, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Потоки и async

🌐 **Русский** · [English](overview.en.md)

## Коротко

Интерфейс WPF живёт в одном потоке с очередью диспетчера. Долгую работу ждут через `await`, расчёты уносят в пул, а из фона в UI идут через диспетчер.

## Ключевые идеи

- Один UI-поток.
- `await` возвращает в него.
- `.Result` — взаимная блокировка.
- `Progress<T>` и отмена.
- Приоритеты очереди.
- `DispatcherTimer` для UI.

## Минимальный пример

```csharp
var count = await Task.Run(() => Calculate(orders));
Status.Text = $"{count}";
```

## Когда применять, а когда нет

- ✅ Любая работа дольше мгновения — асинхронно.
- ❌ `Task.Run` вокруг асинхронного ввода-вывода.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | UI-поток, async/await, прогресс и отмена |
| [2. Продвинутая теория](advanced.ru.md) | приоритеты, таймеры, блокировки |
| [3. Экспертная теория](expert.ru.md) | цикл диспетчера, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 13-threading-and-async level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 13-threading-and-async level 6` |

## Связанные материалы

- Пререквизиты: [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)
- Дальше: [14 · Окна и диалоги](../14-windows-navigation-dialogs/overview.ru.md)
