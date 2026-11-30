---
title: "Бронирование билетов: базовая теория"
lang: ru
track: system-design
kind: recipe
doc: basics
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Бронирование билетов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [согласованность](../../modules/07-consistency-and-cap/basics.ru.md), [процесс проектирования](../../modules/01-design-process/basics.ru.md) · **Время:** ~2 ч

## 1. Требования

**Функциональные:** посмотреть схему зала; выбрать места; удержать их на время оплаты; получить билет.

**Нефункциональные:** **одно место нельзя продать дважды**; выдержать всплеск в момент открытия продаж; честная очередь.

**Не делаем:** перепродажу билетов и динамическое ценообразование.

## 2. Оценки

Допущения: 50 000 мест, 1 000 000 желающих в первые минуты. Если каждый раз в 5 секунд обновляет схему, это 200 000 запросов в секунду на чтение — при том что купить смогут не более 50 000 человек. Отсюда два решения: кэшировать схему и впускать покупателей порциями.

## 3. API

| Запрос | Ответ |
|---|---|
| `GET /events/{id}/seats` | схема (может отставать на секунды) |
| `POST /events/{id}/holds` `{ seats }` | `201` и срок или `409` |
| `POST /holds/{id}/confirm` | билет после оплаты |

## 4. Данные

`seats(event_id, seat_id, state, holder, hold_expires_at, version)` с ключом `(event_id, seat_id)`.

## 5. Удержание и подтверждение

```csharp
public sealed class SeatMap(TimeProvider clock, TimeSpan holdTime)
{
    private sealed record Seat(string User, DateTimeOffset? Expires);   // Expires == null: sold

    private readonly Lock _gate = new();
    private readonly Dictionary<string, Seat> _taken = [];

    // All the requested seats or none of them.
    public bool TryHold(string user, params string[] seats)
    {
        lock (_gate)
        {
            if (seats.Any(s => !IsFree(s, user))) return false;
            var expires = clock.GetUtcNow() + holdTime;
            foreach (var seat in seats) _taken[seat] = new Seat(user, expires);
            return true;
        }
    }

    // Called after a successful payment. The hold may have expired meanwhile.
    public bool TryConfirm(string user, params string[] seats)
    {
        lock (_gate)
        {
            var now = clock.GetUtcNow();
            if (!seats.All(s => _taken.TryGetValue(s, out var t) && t.User == user && t.Expires > now))
                return false;
            foreach (var seat in seats) _taken[seat] = new Seat(user, null);
            return true;
        }
    }

    // Expired holds are simply treated as free: no cleanup job is needed for correctness.
    private bool IsFree(string seat, string user) =>
        !_taken.TryGetValue(seat, out var taken)
        || (taken.Expires is { } expires && (expires <= clock.GetUtcNow() || taken.User == user));
}
```

[Ex01_Hold.cs](code/Examples/Ex01_Hold.cs)

- Проверка и запись — **одна атомарная операция**.
- Несколько мест берутся вместе или не берутся.
- Истёкшее удержание считается свободным местом без фоновой уборки.
- Подтверждение после срока отклоняется: тогда платёж возвращают.

## Ошибки новичка

- ❌ «Прочитать, что свободно, потом записать».
- ❌ Держать транзакцию базы открытой, пока человек вводит карту.
- ❌ Бессрочное удержание.

## Связанные материалы

- [Согласованность и CAP](../../modules/07-consistency-and-cap/overview.ru.md)

## Источники

- [Transaction Isolation (PostgreSQL)](https://www.postgresql.org/docs/17/transaction-iso.html)
