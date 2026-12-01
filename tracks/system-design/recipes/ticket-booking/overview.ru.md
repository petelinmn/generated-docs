---
title: "Проектирование бронирования билетов"
lang: ru
track: system-design
kind: recipe
doc: overview
slug: ticket-booking
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Проектирование бронирования билетов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как продавать места под всплеском нагрузки и не продать одно дважды: удержания, блокировки, очередь.

## Ключевые идеи

- Проверка и запись атомарны.
- Удержание имеет срок.
- Кэш для просмотра, решение — в базе.
- Всплеск гасят очередью.
- Платёж и удержание согласуют, предусматривая возврат.

## Минимальный пример

```csharp
var map = new SeatMap(TimeProvider.System, TimeSpan.FromMinutes(10));
if (map.TryHold("ann", "A1", "A2"))
    map.TryConfirm("ann", "A1", "A2");
```

## Когда применять, а когда нет

- ✅ Ограниченный ресурс и конкуренция: места, слоты, остатки.
- ❌ Неограниченный товар: удержания не нужны.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | требования, оценки, удержание |
| [2. Продвинутая теория](advanced.ru.md) | блокировки, очередь ожидания |
| [3. Экспертная теория](expert.ru.md) | платёж, масштаб, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Hold.cs) |
| 6. Тесты | [code/Tests](code/Tests/BookingTests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [согласованность](../../modules/07-consistency-and-cap/overview.ru.md)
- Рядом: [платёжная система](../payment-system/overview.ru.md), [файловое хранилище](../file-storage/overview.ru.md)
- [Рецепт: сервис такси](../ride-hailing/overview.ru.md)
