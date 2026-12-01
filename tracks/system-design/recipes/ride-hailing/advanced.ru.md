---
title: "Сервис такси: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Сервис такси: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  D["drivers"] --> G["gateway"]
  G --> L[("location index by region")]
  R["rider"] --> API["ride API"]
  API --> M["dispatcher"]
  M --> L
  M --> DB[("rides")]
  M --> D
  G --> H["history stream"]
```

## Предложение заказа

Предлагают одному водителю с ограниченным сроком; не ответил — следующему:

```csharp
public sealed class Dispatcher(TimeProvider clock, TimeSpan offerTime)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, (string Ride, DateTimeOffset Expires)> _offers = [];
    private readonly Dictionary<string, string> _assigned = [];   // ride -> driver

    // Returns the driver who now holds the offer, or null when nobody is free.
    public string? Offer(string ride, IEnumerable<string> candidatesByDistance)
    {
        lock (_gate)
        {
            if (_assigned.ContainsKey(ride)) return null;
            foreach (var driver in candidatesByDistance)
            {
                if (IsBusy(driver)) continue;
                _offers[driver] = (ride, clock.GetUtcNow() + offerTime);
                return driver;
            }
            return null;
        }
    }

    public bool Accept(string driver, string ride)
    {
        lock (_gate)
        {
            if (!_offers.TryGetValue(driver, out var offer) || offer.Ride != ride
                || offer.Expires <= clock.GetUtcNow() || _assigned.ContainsKey(ride))
                return false;
            _assigned[ride] = driver;
            _offers.Remove(driver);
            return true;
        }
    }

    private bool IsBusy(string driver) =>
        _assigned.ContainsValue(driver)
        || (_offers.TryGetValue(driver, out var offer) && offer.Expires > clock.GetUtcNow());
}
```

[Ex02_Dispatch.cs](code/Examples/Ex02_Dispatch.cs)

Это то же [удержание с истечением](../ticket-booking/overview.ru.md), что и при бронировании.

## Горячие области

Аэропорт или стадион собирают много водителей в одной клетке: клетки делают меньше там, где плотно, а регион разносят по нескольким узлам.

## Частые ошибки

- ❌ Отправлять заказ сразу всем: гонка и раздражение.
- ❌ Назначать без атомарной проверки.
- ❌ Партиционировать по `driver_id`: поиск рядом пойдёт во все разделы.

## Источники

- [Competing Consumers](https://learn.microsoft.com/azure/architecture/patterns/competing-consumers)
