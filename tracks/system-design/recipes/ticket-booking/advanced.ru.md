---
title: "Бронирование билетов: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Бронирование билетов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  U["buyers"] --> W["waiting room"]
  W --> API["booking API"]
  API --> C[("seat map cache")]
  API --> DB[("seats, holds")]
  API --> P["payment system"]
```

Кэш отвечает на просмотр, но решение о продаже принимает только база.

## Пессимистичная или оптимистичная блокировка

Пессимистичная (`SELECT ... FOR UPDATE`) проста при высокой конкуренции за одни строки. Оптимистичная проверяет версию при записи:

```csharp
public sealed class StockStore(int initial)
{
    private Stock _stock = new(initial, 0);

    public Stock Read() => Volatile.Read(ref _stock);

    // In a database: UPDATE ... SET left = @left, version = version + 1 WHERE version = @expected
    public bool TryWrite(Stock expected, int left) =>
        ReferenceEquals(
            Interlocked.CompareExchange(ref _stock, new Stock(left, expected.Version + 1), expected),
            expected);

    public bool TryBuy(int count, int maxAttempts = 1_000)
    {
        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var current = Read();
            if (current.Left < count) return false;                  // sold out
            if (TryWrite(current, current.Left - count)) return true;
        }
        return false;                                                // too much contention
    }
}
```

[Ex02_Optimistic.cs](code/Examples/Ex02_Optimistic.cs)

При сильной конкуренции повторы множатся.

## Очередь ожидания

```csharp
public sealed class WaitingRoom(int capacity)
{
    private readonly Lock _gate = new();
    private readonly HashSet<string> _inside = [];
    private readonly List<string> _queue = [];

    // Returns 0 when admitted, otherwise the position in the queue.
    public int Enter(string user)
    {
        lock (_gate)
        {
            if (_inside.Contains(user)) return 0;
            if (!_queue.Contains(user))               // refreshing the page keeps your place
            {
                if (_inside.Count < capacity && _queue.Count == 0)
                {
                    _inside.Add(user);
                    return 0;
                }
                _queue.Add(user);
            }
            return _queue.IndexOf(user) + 1;
        }
    }

    public void Leave(string user)
    {
        lock (_gate)
        {
            _queue.Remove(user);
            if (!_inside.Remove(user)) return;
            if (_queue.Count == 0) return;
            _inside.Add(_queue[0]);
            _queue.RemoveAt(0);
        }
    }
}
```

[Ex03_WaitingRoom.cs](code/Examples/Ex03_WaitingRoom.cs)

Впускают столько, сколько выдержит бронирование. Обновление страницы не меняет место в очереди. Покупателя, который ушёл молча, нужно выселять по таймауту.

## Удержание в SQL

В базе «проверить и занять» — это один `UPDATE` с условием. Число изменённых строк говорит, достались ли все места:

```sql
UPDATE seats SET state = 'held', holder = 'ann', hold_expires_at = now() + interval '10 minutes'
WHERE event_id = 1 AND seat_id IN ('A1', 'A2')
  AND (state = 'free' OR (state = 'held' AND hold_expires_at <= now()));
-- UPDATE 2 -> commit; fewer rows than requested -> rollback
```

Если после этого второй покупатель просит `A2` и `A3`, команда меняет одну строку вместо двух, и транзакцию откатывают — `A3` остаётся свободным. При одновременных запросах на уровне `READ COMMITTED` второй `UPDATE` ждёт фиксации первого и заново проверяет `WHERE` на новой версии строки, поэтому одно место не достаётся двоим. Два запроса на пересекающиеся наборы мест могут взаимно заблокироваться: PostgreSQL прервёт одну транзакцию с ошибкой, и её повторяют или сообщают «место занято».

`now()` здесь — часы базы, одни для всех экземпляров сервиса.

## Ушедшие из очереди

Страница в очереди периодически подаёт сигнал (heartbeat). Кто молчит дольше порога, освобождает своё место:

```csharp
public sealed class ExpiringWaitingRoom(TimeProvider clock, int capacity, TimeSpan silence)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, DateTimeOffset> _inside = [];
    private readonly List<(string User, DateTimeOffset Seen)> _queue = [];

    // The page calls this periodically. Returns 0 when admitted, otherwise the position.
    public int Heartbeat(string user)
    {
        lock (_gate)
        {
            var now = clock.GetUtcNow();
            foreach (var gone in _inside.Where(p => now - p.Value >= silence).Select(p => p.Key).ToList())
                _inside.Remove(gone);
            _queue.RemoveAll(q => now - q.Seen >= silence);

            var position = _queue.FindIndex(q => q.User == user);
            if (_inside.ContainsKey(user)) _inside[user] = now;
            else if (position >= 0) _queue[position] = (user, now);
            else _queue.Add((user, now));

            while (_inside.Count < capacity && _queue.Count > 0)
            {
                _inside[_queue[0].User] = _queue[0].Seen;
                _queue.RemoveAt(0);
            }

            return _inside.ContainsKey(user) ? 0 : _queue.FindIndex(q => q.User == user) + 1;
        }
    }
}
```

[Ex04_ExpiringWaitingRoom.cs](code/Examples/Ex04_ExpiringWaitingRoom.cs)

Порог берут в несколько интервалов сигнала: браузеры замедляют таймеры в фоновых вкладках, и слишком строгий порог выгонит того, кто просто переключился на почту.

## Пропуск после очереди

Если впущенный получает только «проходите», скрипт обратится к API бронирования напрямую. Очередь выдаёт подписанный пропуск с пользователем, мероприятием и сроком действия, а `POST /holds` проверяет его. Подписывают так же, как [уведомления платёжной системы](../payment-system/advanced.ru.md), или берут готовый JWT.

## Частые ошибки

- ❌ Продавать по данным кэша.
- ❌ Брать блокировки мест в произвольном порядке: взаимная блокировка.
- ❌ Пускать всех сразу и надеяться на автомасштабирование.

## Источники

- [Explicit Locking (PostgreSQL)](https://www.postgresql.org/docs/17/explicit-locking.html)
- [Queue-Based Load Leveling](https://learn.microsoft.com/azure/architecture/patterns/queue-based-load-leveling)
- [Transaction Isolation: Read Committed (PostgreSQL)](https://www.postgresql.org/docs/17/transaction-iso.html)
- [Deadlocks (PostgreSQL)](https://www.postgresql.org/docs/17/explicit-locking.html#LOCKING-DEADLOCKS)
