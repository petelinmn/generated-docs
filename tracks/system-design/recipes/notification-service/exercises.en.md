---
title: "Exercises: notification service"
lang: en
track: system-design
kind: recipe
doc: exercises
slug: notification-service
part: 2
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Exercises: notification service

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 A digest

**Task:** merge pending notifications into one per user.

<details><summary>Solution</summary>

```csharp
// Exercise 1: one digest per user instead of many separate messages.
public static IReadOnlyDictionary<string, string> Digest(IEnumerable<Notification> pending) =>
    pending.GroupBy(n => n.User).ToDictionary(
        g => g.Key,
        g => g.Count() == 1 ? g.First().Text : $"{g.Count()} new notifications");
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 2. 🟡 Retry jitter

**Task:** a random delay between zero and a capped exponential ceiling.

<details><summary>Solution</summary>

```csharp
// Exercise 2: "full jitter" - a random delay between zero and the exponential ceiling.
public static TimeSpan Jittered(int attempt, TimeSpan cap, Random random)
{
    var ceiling = Math.Min(cap.TotalSeconds, Math.Pow(2, attempt - 1));
    return TimeSpan.FromSeconds(random.NextDouble() * ceiling);
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 3. 🔴 How many workers

**Task:** 1000 messages per second, a provider answering in 200 ms, headroom 1.5.

<details><summary>Hint</summary>

Little's law.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 3: Little's law - concurrent calls = arrival rate * latency.
public static int WorkersNeeded(double messagesPerSecond, TimeSpan providerLatency, double headroom = 1.5) =>
    (int)Math.Ceiling(messagesPerSecond * providerLatency.TotalSeconds * headroom);
```

[Exercises.cs](code/Solutions/Exercises.cs)

The answer is 300 concurrent calls.

</details>
