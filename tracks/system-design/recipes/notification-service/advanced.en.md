---
title: "Notification service: advanced"
lang: en
track: system-design
kind: recipe
doc: advanced
slug: notification-service
part: 2
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Notification service: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Diagram

```mermaid
flowchart LR
  S["services"] --> API["intake API"]
  API --> DB[("notifications + outbox")]
  DB --> QT["queue: transactional"]
  DB --> QM["queue: marketing"]
  QT --> W["channel workers"]
  QM --> W
  W --> P["providers: email, SMS, push"]
  W --> DLQ["dead letters"]
```

Queues are split by priority and channel: a stuck SMS provider does not delay email.

## Retries

```csharp
public sealed class Sender(
    Func<Notification, CancellationToken, Task> provider,
    TimeProvider clock,
    int maxAttempts = 4)
{
    private readonly List<(Notification Notification, string Reason)> _dead = [];

    public IReadOnlyList<(Notification Notification, string Reason)> DeadLetters => _dead;

    public static TimeSpan Backoff(int attempt) => TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));

    public async Task<bool> SendAsync(Notification notification, CancellationToken token = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await provider(notification, token);
                return true;
            }
            catch (TransientException e) when (attempt >= maxAttempts)
            {
                _dead.Add((notification, e.Message));
                return false;
            }
            catch (TransientException)
            {
                // Real services add random jitter so that retries do not arrive together.
                await Task.Delay(Backoff(attempt), clock, token);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                _dead.Add((notification, e.Message));   // a permanent error: retrying cannot help
                return false;
            }
        }
    }
}
```

[Ex02_Retry.cs](code/Examples/Ex02_Retry.cs)

Only transient errors are retried. Permanent ones (a bad address) go straight to dead letters. Cancellation is not a delivery error.

## Preferences, quiet hours, limits

```csharp
public sealed record Preferences(bool MarketingAllowed, TimeOnly QuietFrom, TimeOnly QuietTo);

public enum Decision { Send, Defer, Drop }

public sealed class Policy(TimeProvider clock, int marketingPerDay)
{
    private readonly Dictionary<(string User, DateOnly Day), int> _sent = [];

    public Decision Decide(Notification notification, Preferences preferences)
    {
        // A login code is wanted now: preferences for marketing do not apply to it.
        if (notification.Priority == Priority.Transactional) return Decision.Send;
        if (!preferences.MarketingAllowed) return Decision.Drop;

        var now = clock.GetUtcNow().UtcDateTime;   // a real service converts to the user's time zone
        // IsBetween handles a range that crosses midnight, such as 22:00-08:00.
        if (TimeOnly.FromDateTime(now).IsBetween(preferences.QuietFrom, preferences.QuietTo))
            return Decision.Defer;

        var key = (notification.User, DateOnly.FromDateTime(now));
        var count = _sent.GetValueOrDefault(key);
        if (count >= marketingPerDay) return Decision.Drop;
        _sent[key] = count + 1;
        return Decision.Send;
    }
}
```

[Ex03_Policy.cs](code/Examples/Ex03_Policy.cs)

## Priorities without starvation

```csharp
public sealed class PriorityQueues(int transactionalShare = 4)
{
    private readonly Queue<Notification> _transactional = new();
    private readonly Queue<Notification> _marketing = new();
    private int _streak;

    public void Add(Notification n) =>
        (n.Priority == Priority.Transactional ? _transactional : _marketing).Enqueue(n);

    // Urgent first, but every few urgent messages one ordinary message goes through,
    // so the ordinary queue is never starved.
    public bool TryTake(out Notification? next)
    {
        var turnForMarketing = _streak >= transactionalShare && _marketing.Count > 0;
        if (!turnForMarketing && _transactional.TryDequeue(out next))
        {
            _streak++;
            return true;
        }
        _streak = 0;
        return _marketing.TryDequeue(out next) || _transactional.TryDequeue(out next);
    }
}
```

[Ex04_Priority.cs](code/Examples/Ex04_Priority.cs)

## Quiet hours in the user's time zone

A deferred message needs not only the decision "wait" but also the time to send:

```csharp
public static class QuietHours
{
    // Returns "now" outside the quiet range, otherwise the moment the range ends.
    public static DateTimeOffset NextAllowed(
        DateTimeOffset now, TimeZoneInfo zone, TimeOnly from, TimeOnly to)
    {
        var local = TimeZoneInfo.ConvertTime(now, zone);
        var time = TimeOnly.FromDateTime(local.DateTime);
        if (!time.IsBetween(from, to)) return now;

        var day = DateOnly.FromDateTime(local.DateTime);
        if (time >= to) day = day.AddDays(1);          // the range crosses midnight
        var end = day.ToDateTime(to);

        // On the night the clocks jump forward this local time may not exist.
        while (zone.IsInvalidTime(end)) end = end.AddMinutes(30);

        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(end, zone), TimeSpan.Zero);
    }
}
```

[Ex05_QuietHours.cs](code/Examples/Ex05_QuietHours.cs)

Store the zone identifier (`Europe/Berlin`), not the offset: the offset changes twice a year. On the night the clocks go forward the end of the range may not exist — the example moves it forward. Sending everything deferred at exactly 8:00 creates a peak; a small random spread is added to the time.

Before the actual send, preferences and lifetime are checked again: the user may have unsubscribed overnight.

## Templates

- Services pass a template name and data, not ready text: translation and layout change without their deployment.
- A template is versioned and the notification stores the version: a retry sends the same thing.
- A missing variable is an intake error, not an email with `{name}`.
- User values in an HTML email are escaped.
- In SMS the length affects the price: Cyrillic is encoded as UCS-2, and one part holds 70 characters instead of 160.

## Provider responses

"Accepted by the provider" does not mean "delivered". The outcome arrives later as a notification: `sent`, `delivered`, `bounced`. A permanently rejected address and a spam complaint go to a suppression list: repeated sends damage the sender's reputation.

## Common mistakes

- ❌ Retrying with no pause and no limit.
- ❌ One queue for login codes and campaigns.
- ❌ Applying quiet hours to a login code.

## Related materials

- [Reliability patterns](../../modules/09-reliability-patterns/overview.en.md)

## Sources

- [Retry pattern](https://learn.microsoft.com/azure/architecture/patterns/retry)
- [Priority Queue pattern](https://learn.microsoft.com/azure/architecture/patterns/priority-queue)
- [TimeZoneInfo.IsInvalidTime](https://learn.microsoft.com/dotnet/api/system.timezoneinfo.isinvalidtime)
