---
title: "Проектирование сервиса такси"
lang: ru
track: system-design
kind: recipe
doc: overview
slug: ride-hailing
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Проектирование сервиса такси

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как найти ближайшего водителя среди миллиона и назначить поездку без двойных назначений.

## Ключевые идеи

- Главная нагрузка — поток положений.
- Поиск рядом — по клеткам, включая соседние.
- Предложение имеет срок и принадлежит одному водителю.
- Положения можно потерять, поездки — нет.

## Минимальный пример

```csharp
var grid = new DriverGrid(cellKm: 1);
grid.Update("d1", new(0.4, 0.2));
var near = grid.Nearby(new(0, 0), radiusKm: 2);
```

## Когда применять, а когда нет

- ✅ Поиск движущихся объектов рядом.
- ❌ Тысяча неподвижных точек: хватит пространственного индекса в базе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | требования, оценки, клетки |
| [2. Продвинутая теория](advanced.ru.md) | схема, предложение заказа |
| [3. Экспертная теория](expert.ru.md) | партиции, отказы, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Grid.cs) |
| 6. Тесты | [code/Tests](code/Tests/RideTests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [партиционирование](../../modules/06-replication-and-partitioning/overview.ru.md)
- Рядом: [бронирование](../ticket-booking/overview.ru.md), [подсказки](../search-autocomplete/overview.ru.md), [видеохостинг](../video-platform/overview.ru.md)
