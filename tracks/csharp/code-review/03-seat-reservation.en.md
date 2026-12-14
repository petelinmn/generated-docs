---
title: "03 · Seat reservation with payment"
lang: en
track: csharp
kind: code-review
doc: task
slug: 03-seat-reservation
part: 3
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 03 · Seat reservation with payment 🔴

🌐 [Русский](03-seat-reservation.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds ticket sales to a web application with a live seat counter.

- `ReservationService` is a **singleton**, one for the whole application.
- `ReserveAsync` reserves seats and charges money. It returns `false` if there are not enough seats.
- Selling more seats than exist is not allowed. No money may be taken for seats that are not sold.
- The payment gateway is external: it takes seconds to answer and sometimes declines a card (throws an exception).
- Events are independent: sales for one must not slow down others.
- An `AvailabilityView` is created for every client connection and disposed (`Dispose`) when the client disconnects.
- The caller validates `eventId`; `count` comes from the user's request as is.

## Code

`SeatReservations.cs`:

```csharp
namespace Shop.Tickets;

public interface IPaymentGateway
{
    Task ChargeAsync(string cardToken, decimal amount, CancellationToken ct);
}

public sealed record SeatsChanged(int EventId, int FreeSeats);

public sealed class ReservationService(
    IPaymentGateway payments, IReadOnlyDictionary<int, int> freeSeats, decimal seatPrice)
{
    private readonly Dictionary<int, int> _freeSeats = new(freeSeats);
    private readonly SemaphoreSlim _lock = new(1, 1);

    public event EventHandler<SeatsChanged>? Changed;

    public async Task<bool> ReserveAsync(
        int eventId, int count, string cardToken, CancellationToken ct = default)
    {
        if (_freeSeats[eventId] < count)
        {
            return false;
        }

        await _lock.WaitAsync(ct);

        await payments.ChargeAsync(cardToken, count * seatPrice, ct);
        _freeSeats[eventId] -= count;
        var left = _freeSeats[eventId];

        _lock.Release();

        Changed?.Invoke(this, new SeatsChanged(eventId, left));
        return true;
    }
}

public sealed class AvailabilityView : IDisposable
{
    private readonly int _eventId;
    private bool _disposed;

    public AvailabilityView(ReservationService service, int eventId)
    {
        _eventId = eventId;
        service.Changed += OnChanged;
    }

    public int? FreeSeats { get; private set; }

    public void Dispose() => _disposed = true;

    private void OnChanged(object? sender, SeatsChanged change)
    {
        if (!_disposed && change.EventId == _eventId)
        {
            FreeSeats = change.FreeSeats;
        }
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that. You can also do it in the chat with `/review-me csharp 03`: Claude compares your comments with the walkthrough.

## Walkthrough

<details><summary>How many problems are here</summary>

**5 problems:** 3 blockers and 2 important ones. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Line 21 · blocker · seats are checked outside the lock**

The check `_freeSeats[eventId] < count` and the subtraction on line 29 are separated by waiting for the semaphore and by the payment. Two requests for the last seat both pass the check, both pay, and the remainder becomes −1.

Fix: check and decrease the remainder in one atomic step under the lock.

**PR comment:** "Blocker: check-then-act. Two buyers pass the check for one seat."

</details>

<details><summary>Problem 2</summary>

**Lines 21 and 28 · blocker · a negative count**

`count` comes from the user and is not checked. With `count = -5` the seat check passes, the gateway receives an amount of −5 × price (that is, a refund), and there are 5 more free seats.

Fix: `ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count)` at the start of the method.

**PR comment:** "Blocker: a negative `count` is a refund on the user's request."

</details>

<details><summary>Problem 3</summary>

**Lines 26–32 · blocker · the semaphore is not released on an exception**

`Release` is not in a `finally`. The very first declined card or cancelled payment leaves the semaphore taken forever: all further purchases for any event hang until the application restarts.

Fix: `await WaitAsync(ct); try { … } finally { Release(); }`. `WaitAsync` stays **before** `try`: if it is cancelled, there is nothing to release.

**PR comment:** "Blocker: one exception from the gateway stops all sales for good. `Release` belongs in a `finally`."

</details>

<details><summary>Problem 4</summary>

**Line 28 · important · the payment is made under a shared lock**

One semaphore for all events is held while the gateway answers. All sales become sequential: with a 2-second response, no more than 30 purchases a minute for the whole application.

Fix: reserve the seats under a short lock, pay without the lock, give the seats back on failure. There is nothing to await inside such a lock, so a plain `lock` (`System.Threading.Lock`) fits. This also solves the problem with the seat check. A caveat for a real system: a timeout does not mean the money was not taken, you need an idempotency key and reconciliation.

**PR comment:** "The payment is inside the lock: sales go one at a time for the whole application. Let's reserve the seats and pay outside the lock."

</details>

<details><summary>Problem 5</summary>

**Lines 47 and 52 · important · a leak through an event**

The view subscribes to an event of the singleton service and never unsubscribes. `Dispose` only sets a flag. The service holds a reference to the handler and the handler to the view, so the GC will not collect it while the service is alive. Memory grows with every connection, and every event walks through more and more dead subscribers.

Fix: keep the service and do `service.Changed -= OnChanged` in `Dispose`.

**PR comment:** "`Dispose` does not unsubscribe from the singleton's event: every connection stays in memory."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 34.** `Changed?.Invoke(…)` does not need to be rewritten with a copy to a local variable: the `?.` operator evaluates its left side once, so unsubscribing from another thread cannot cause a `NullReferenceException`.
- **Line 13.** `new(freeSeats)` copies the dictionary. It is not wasted work: the service changes the remainders and must not change the caller's collection.

</details>

<details><summary>Remarks that do not count</summary>

If you found this, count it, the problem is real: on line 34 an exception from any subscriber escapes `ReserveAsync` after the money has been taken. The client decides the purchase failed and repeats it. Notifications must not affect the result of the operation. Also, with simultaneous purchases the events may arrive in another order, and the counter will show an old value.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/SeatReservations.cs](code/Fixed/SeatReservations.cs), [code/Tests/SeatTests.cs](code/Tests/SeatTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~SeatTests"
```

</details>

<details><summary>Related materials</summary>

- [18 · Concurrency](../modules/18-concurrency/overview.en.md)
- [18a · Synchronization primitives](../modules/18a-synchronization-primitives/overview.en.md)
- [09 · Delegates, events, lambdas](../modules/09-delegates-events-lambdas/overview.en.md)
- [12 · Memory and GC](../modules/12-memory-and-gc/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Thread-safe delegate invocation](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/null-operators)
- [SemaphoreSlim](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim)
- [Lock](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lock)

</details>
