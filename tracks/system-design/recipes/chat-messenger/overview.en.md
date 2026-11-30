---
title: "Designing a messenger"
lang: en
track: system-design
kind: recipe
doc: overview
slug: chat-messenger
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [chat,websocket,ordering,presence,idempotency,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Designing a messenger

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to design a chat: persistent connections, ordering and resends, presence, read marks, failures.

## Key ideas

- Order is per chat and the server assigns numbers.
- `clientId` against duplicates.
- Store first, deliver second.
- Marks are watermarks.
- The client detects gaps and syncs.

## Minimal example

```csharp
var chat = new Conversation();
var sent = chat.Append(Guid.NewGuid(), "ann", "hi");
var missed = chat.After(seq: 0);
```

## When to use and when not

- ✅ Two-way real-time exchange.
- ❌ Rare one-way notifications: push or SSE is simpler.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | requirements, estimates, protocol, ordering |
| [2. Advanced](advanced.en.md) | diagram, presence, marks, groups |
| [3. Expert](expert.en.md) | gaps, cluster, failures, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Conversation.cs) |
| 6. Tests | [code/Tests](code/Tests/ChatTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [replication and partitioning](../../modules/06-replication-and-partitioning/overview.en.md)
- Alongside: [news feed](../news-feed/overview.en.md), [notification service](../notification-service/overview.en.md)
