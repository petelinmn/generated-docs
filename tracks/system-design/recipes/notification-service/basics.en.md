---
title: "Notification service: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: notification-service
part: 2
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Notification service: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [design process](../../modules/01-design-process/basics.en.md), [messaging](../../modules/08-messaging-and-events/basics.en.md) · **Time:** ~1.5 h

## 1. Requirements

**Functional:** other services ask to send a notification by email, SMS or push; users manage preferences; the status is visible.

**Non-functional:** accepted requests are not lost; the same thing does not arrive twice (as far as possible); a login code arrives in seconds even during a mass campaign; one provider failing must not stop the rest.

**Out of scope:** a mail editor and open analytics.

## 2. Estimates

Assumptions: 50 million notifications a day with a peak 5× the average. Average 50M / 86 400 ≈ 580 per second, peak ≈ 2 900. If a provider answers in 200 ms, Little's law gives 2 900 × 0.2 = 580 concurrent calls at peak (more with headroom).

## 3. API

`POST /notifications` with an idempotency key header, recipient, template, channel and priority → `202 Accepted` and an id. `GET /notifications/{id}` → status.

`202`, not `200`: accepted, not yet delivered.

## 4. Data

`notifications(id, idempotency_key UNIQUE, user_id, channel, priority, status, attempts, created_at)`, `preferences(user_id, …)`, `templates`.

## 5. Intake without duplicates

```csharp
public sealed class Intake
{
    public enum Result { Accepted, Duplicate, Busy }

    private readonly ConcurrentDictionary<string, bool> _seen = new();
    private readonly Channel<Notification> _queue = Channel.CreateBounded<Notification>(1_000);

    public ChannelReader<Notification> Queue => _queue.Reader;

    public Result Submit(Notification notification)
    {
        // TryAdd is atomic: of two concurrent requests with one key only one wins.
        if (!_seen.TryAdd(notification.Key, true)) return Result.Duplicate;
        if (_queue.Writer.TryWrite(notification)) return Result.Accepted;

        _seen.TryRemove(notification.Key, out _);   // not accepted: the caller may retry
        return Result.Busy;
    }
}
```

[Ex01_Dedup.cs](code/Examples/Ex01_Dedup.cs)

The key record and the queue are in memory here. A real system writes to a database with a unique key plus an [outbox](../../modules/10-distributed-transactions/overview.en.md), or a restart loses what was accepted.

## Beginner mistakes

- ❌ Calling the provider inside the request.
- ❌ "Check the key, then add it" → ✅ one atomic operation.
- ❌ An unbounded queue → ✅ refuse explicitly when overloaded.

## Related materials

- [Reliability patterns](../../modules/09-reliability-patterns/overview.en.md)

## Sources

- [Channels](https://learn.microsoft.com/dotnet/core/extensions/channels)
- [Asynchronous Request-Reply](https://learn.microsoft.com/azure/architecture/patterns/async-request-reply)
