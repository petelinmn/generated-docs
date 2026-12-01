---
title: "Сервис такси: базовая теория"
lang: ru
track: system-design
kind: recipe
doc: basics
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Сервис такси: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процесс проектирования](../../modules/01-design-process/basics.ru.md), [партиционирование](../../modules/06-replication-and-partitioning/basics.ru.md) · **Время:** ~2 ч

## 1. Требования

**Функциональные:** водители передают положение; пассажир заказывает поездку; система предлагает её ближайшему свободному водителю; оба видят ход поездки.

**Нефункциональные:** подбор за секунды; поездка не назначается двум водителям, а водителю не приходят два заказа сразу; положение может отставать на несколько секунд.

**Не делаем:** прокладку маршрутов и карты — берём готовый сервис.

## 2. Оценки

Допущения: 1 млн водителей на линии, положение раз в 4 секунды → 250 000 обновлений в секунду. Заказов на порядки меньше. Значит, главная нагрузка — **поток записей положения**, и хранить его в реляционной базе построчно незачем: нужно текущее значение в памяти и отдельно история.

## 3. API

| Запрос | Назначение |
|---|---|
| поток `location(driverId, lat, lon)` | обновления положения |
| `POST /rides` `{ from, to }` | заказ |
| `POST /rides/{id}/accept` | водитель принимает |
| поток событий поездки | статус обоим участникам |

## 4. Данные

Текущее положение — в памяти, разделённое по географии. Поездки — `rides(id, rider_id, driver_id, state, ...)` в транзакционной базе.

## 5. Поиск рядом

Перебрать миллион водителей на каждый заказ нельзя. Плоскость делят на клетки и смотрят только соседние:

```csharp
public sealed class DriverGrid(double cellKm)
{
    private readonly Dictionary<(int, int), HashSet<string>> _cells = [];
    private readonly Dictionary<string, Point> _drivers = [];

    // How many drivers the last search had to look at.
    public int Examined { get; private set; }

    public void Update(string driver, Point position)
    {
        Remove(driver);
        _drivers[driver] = position;
        var cell = CellOf(position);
        if (!_cells.TryGetValue(cell, out var set)) _cells[cell] = set = [];
        set.Add(driver);
    }

    public void Remove(string driver)
    {
        if (_drivers.Remove(driver, out var old)) _cells[CellOf(old)].Remove(driver);
    }

    public IReadOnlyList<string> Nearby(Point at, double radiusKm)
    {
        var reach = (int)Math.Ceiling(radiusKm / cellKm);
        var (cx, cy) = CellOf(at);
        var candidates = new List<string>();
        // Neighbouring cells too: a driver just across a border is still close.
        for (var x = cx - reach; x <= cx + reach; x++)
            for (var y = cy - reach; y <= cy + reach; y++)
                if (_cells.TryGetValue((x, y), out var set)) candidates.AddRange(set);

        Examined = candidates.Count;
        return candidates
            .Where(d => _drivers[d].DistanceTo(at) <= radiusKm)
            .OrderBy(d => _drivers[d].DistanceTo(at))
            .ThenBy(d => d, StringComparer.Ordinal)
            .ToList();
    }

    private (int, int) CellOf(Point p) => ((int)Math.Floor(p.X / cellKm), (int)Math.Floor(p.Y / cellKm));
}
```

[Ex01_Grid.cs](code/Examples/Ex01_Grid.cs)

На сфере вместо квадратов берут готовые схемы: geohash, S2, H3. Идея та же.

## Ошибки новичка

- ❌ Считать расстояние до всех водителей.
- ❌ Смотреть только свою клетку: сосед за границей ближе.
- ❌ Писать каждое обновление положения в основную базу.

## Связанные материалы

- [Разбор задач: геопоиск](../../modules/17-design-case-studies/overview.ru.md)

## Источники

- [Sharding pattern](https://learn.microsoft.com/azure/architecture/patterns/sharding)
