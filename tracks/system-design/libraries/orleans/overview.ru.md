---
title: "Orleans"
lang: ru
track: system-design
kind: library
doc: overview
slug: orleans
part: 3
levels: [1, 2, 3, 4]
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-07
---

# Orleans

🌐 **Русский** · [English](overview.en.md)

> Orleans — фреймворк .NET для распределённых приложений на модели виртуальных акторов: объект с идентичностью существует всегда, а кластер сам решает, где его активировать.

## Коротко

Актор в Orleans называется grain, процесс-узел кластера — silo. Grain не создают и не удаляют: к нему обращаются по ключу. Все примеры выполнены на Orleans 10.4.2 и .NET 11: silo поднимается в одном процессе на свободных портах.

## Ключевые идеи

- Ключ и тип определяют grain; ссылка не означает, что объект уже в памяти.
- Grain обрабатывает запросы по одному, даже через `await`.
- Поля теряются при деактивации; долговечно только записанное состояние.
- Аргументы копируются, а типы требуют сериализатора.
- Взаимный вызов двух нереентерабельных grain'ов приводит к таймауту.

## Минимальный пример

```csharp
public interface ICounter : IGrainWithStringKey { Task<int> Add(); }

public sealed class Counter : Grain, ICounter
{
    private int _value;
    public Task<int> Add() => Task.FromResult(++_value);
}

// usage: await grains.GetGrain<ICounter>("a").Add();
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Много независимых сущностей с состоянием: сессии, устройства, игровые комнаты | Orleans |
| Stateless HTTP-сервис над базой | обычный ASP.NET Core |
| Аналитика по всем сущностям сразу | база данных или потоковая обработка |
| Долгий надёжный процесс с шагами | workflow-движок или outbox с очередью |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | grain'ы, идентичность, сериализация, состояние |
| [2. Продвинутая теория](advanced.ru.md) | конкурентность, deadlock, таймеры, напоминания, потоки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn system-design orleans level 5` |
| 6. Тесты | пока не создан — `/learn system-design orleans level 6` |

## Связанные материалы

- [06 · Репликация и партиционирование](../../modules/06-replication-and-partitioning/overview.ru.md)
- [08 · Сообщения и события](../../modules/08-messaging-and-events/overview.ru.md)
- [12 · Консенсус и координация](../../modules/12-consensus-and-coordination/overview.ru.md)
- [13 · Event sourcing и CQRS](../../modules/13-event-sourcing-and-cqrs/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [YARP](../../libraries/yarp/overview.ru.md)
