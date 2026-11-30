---
title: "Messenger: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: chat-messenger
part: 3
tags: [chat,websocket,ordering,presence,idempotency,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Messenger: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [design process](../../modules/01-design-process/basics.en.md), [replication and partitioning](../../modules/06-replication-and-partitioning/basics.en.md) · **Time:** ~2 h

## 1. Requirements

**Functional:** direct and group chats; messages reach online recipients instantly and are caught up after reconnect; several devices; "delivered" and "read" marks; online status.

**Non-functional:** accepted messages are not lost; everyone sees the same order within a chat; delivery latency is a fraction of a second.

**Out of scope:** calls and end-to-end encryption (it changes the design and deserves its own study).

## 2. Estimates

Assumptions: 100 million daily users, 40 messages each, 20 bytes of text on average plus metadata.

| What | Calculation | Result |
|---|---|---|
| messages | 100M × 40 / 86 400 | ≈ 46 000 per second |
| connections | say 20% at once | 20 million persistent connections |
| text only | 4B × 20 bytes × 365 × 3 copies | ≈ 88 TB a year |

The defining trait is millions of long-lived connections, not requests per second.

## 3. API and protocol

A persistent connection (WebSocket; in .NET [SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction) or raw WebSockets):

| Direction | Message |
|---|---|
| client → server | `send(chatId, clientId, text)` |
| server → sender | `ack(clientId, seq)` |
| server → recipients | `message(chatId, seq, sender, text)` |
| client → server | `sync(chatId, afterSeq)`, `read(chatId, upToSeq)` |

## 4. Data

`messages(chat_id, seq, client_id, sender_id, text, created_at)` keyed by `(chat_id, seq)` with uniqueness on `(chat_id, client_id)`; partitioned by `chat_id`.

## 5. Ordering and resends

```csharp
public sealed class Conversation
{
    private readonly Lock _gate = new();
    private readonly List<Message> _log = [];
    private readonly Dictionary<Guid, Message> _byClientId = [];

    // The sequence number is assigned by the server: client clocks cannot be trusted.
    public Message Append(Guid clientId, string sender, string text)
    {
        lock (_gate)
        {
            if (_byClientId.TryGetValue(clientId, out var existing)) return existing;   // a resend
            var message = new Message(_log.Count + 1, clientId, sender, text);
            _log.Add(message);
            _byClientId[clientId] = message;
            return message;
        }
    }

    // A reconnecting client asks only for what it has not seen.
    public IReadOnlyList<Message> After(long seq, int limit = 100)
    {
        lock (_gate) return _log.Skip((int)seq).Take(limit).ToList();
    }
}
```

[Ex01_Conversation.cs](code/Examples/Ex01_Conversation.cs)

- The server assigns numbers: client clocks cannot be trusted.
- `clientId` makes a resend safe when an `ack` is lost.
- Order is needed only **within a chat**, so different chats scale independently.

## Beginner mistakes

- ❌ Sorting by device time.
- ❌ Polling every second instead of a persistent connection.
- ❌ One global sequence → ✅ one per chat.

## Related materials

- [API design](../../modules/05-api-design/overview.en.md)

## Sources

- [ASP.NET Core SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction)
- [RFC 6455: WebSocket](https://www.rfc-editor.org/rfc/rfc6455)
