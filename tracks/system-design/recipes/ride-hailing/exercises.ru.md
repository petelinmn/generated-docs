---
title: "Упражнения: сервис такси"
lang: ru
track: system-design
kind: recipe
doc: exercises
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Упражнения: сервис такси

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Поток обновлений

**Задача:** 1 млн водителей, раз в 4 секунды.

<details><summary>Решение</summary>

```csharp
// Exercise 1: location updates per second.
public static int UpdatesPerSecond(int onlineDrivers, int intervalSeconds) =>
    onlineDrivers / intervalSeconds;
```

[Exercises.cs](code/Solutions/Exercises.cs)

250 000 в секунду.

</details>

## 2. 🟡 Не слать лишнее

**Задача:** отправлять положение при заметном перемещении или долгом молчании.

<details><summary>Решение</summary>

```csharp
// Exercise 2: send an update only if the driver moved far enough or has been silent too long.
public static bool ShouldSend(Point last, Point now, TimeSpan since, double minKm, TimeSpan maxSilence) =>
    last.DistanceTo(now) >= minKm || since >= maxSilence;
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 3. 🟢 Стоимость поездки

**Задача:** подача, километры, минуты и коэффициент спроса.

<details><summary>Решение</summary>

```csharp
// Exercise 3: fare in cents; decimal keeps the multiplication exact.
public static long FareCents(decimal km, decimal minutes, long baseCents, long perKm, long perMinute, decimal surge) =>
    (long)Math.Round((baseCents + km * perKm + minutes * perMinute) * surge, MidpointRounding.AwayFromZero);
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>
