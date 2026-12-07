---
title: "Exercises: 07 · Messaging"
lang: en
track: cloud
kind: module
doc: exercises
slug: 07-messaging
part: 2
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 07 · Messaging

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Choosing a service

**Task:** from the flags "transactional command" and "high-volume stream" return a service name.

**Expected result:** `Service Bus, Event Hubs, Event Grid`.

<details><summary>Hint</summary>

A tuple `switch`.

</details>

<details><summary>Solution</summary>

```csharp
static string Choose(bool command, bool stream) => (command, stream) switch
{
    (true, _) => "Service Bus",
    (_, true) => "Event Hubs",
    _ => "Event Grid",
};
Console.WriteLine(string.Join(", ", Choose(true, false), Choose(false, true), Choose(false, false)));
```

```text
Service Bus, Event Hubs, Event Grid
```

</details>

## 2. An outbox

**Task:** send unsent records; "crash" before marking the second one and run again.

**Expected result:** `m1 m2 m2 m3`.

<details><summary>Hint</summary>

Mark after sending.

</details>

<details><summary>Solution</summary>

```csharp
var outbox = new List<(string Id, bool Sent)> { ("m1", false), ("m2", false), ("m3", false) };
var wire = new List<string>();
Publish(crashOn: "m2");
Publish(crashOn: null);
Console.WriteLine(string.Join(" ", wire));

void Publish(string? crashOn)
{
    for (var i = 0; i < outbox.Count; i++)
    {
        if (outbox[i].Sent) continue;
        wire.Add(outbox[i].Id);
        if (outbox[i].Id == crashOn) return;
        outbox[i] = (outbox[i].Id, true);
    }
}
```

```text
m1 m2 m2 m3
```

</details>

## 3. Order by session

**Task:** group messages by `SessionId`, keeping order within a group.

**Expected result:** `a: 1 3; b: 2 4`.

<details><summary>Hint</summary>

`GroupBy` preserves order.

</details>

<details><summary>Solution</summary>

```csharp
var messages = new[] { (Session: "a", Body: 1), (Session: "b", Body: 2), (Session: "a", Body: 3), (Session: "b", Body: 4) };
Console.WriteLine(string.Join("; ", messages.GroupBy(m => m.Session)
    .Select(g => $"{g.Key}: {string.Join(" ", g.Select(m => m.Body))}")));
```

```text
a: 1 3; b: 2 4
```

</details>
