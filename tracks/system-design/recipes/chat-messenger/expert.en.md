---
title: "Messenger: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: chat-messenger
part: 3
tags: [chat,websocket,ordering,presence,idempotency,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Messenger: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Gaps on the client

Network delivery may arrive out of order or be lost. The client checks numbers itself:

```csharp
public sealed class ClientInbox
{
    private readonly SortedDictionary<long, Message> _pending = [];
    private readonly List<Message> _shown = [];

    public IReadOnlyList<Message> Shown => _shown;
    public long LastSeq => _shown.Count == 0 ? 0 : _shown[^1].Seq;

    // A non-null result means "ask the server for everything after this number".
    public long? Receive(Message message)
    {
        if (message.Seq > LastSeq) _pending[message.Seq] = message;   // else: a duplicate delivery
        while (_pending.Remove(LastSeq + 1, out var next)) _shown.Add(next);
        return _pending.Count > 0 ? LastSeq : null;
    }
}
```

[Ex04_Inbox.cs](code/Examples/Ex04_Inbox.cs)

## Who assigns numbers in a cluster

One partition owner or a database transaction must assign the number of a chat. The `lock` example works only within one process. A change of owner needs protection against two leaders: [fencing tokens](../../modules/12-consensus-and-coordination/overview.en.md).

## Failures

| Failure | Response |
|---|---|
| a gateway dies | clients reconnect spread over time and `sync` |
| mass reconnect | exponential backoff with randomness, admission limits |
| lost `ack` | resend with the same `clientId` |
| delivery lags | messages are stored; `sync` catches up |
| a huge hot chat | its own partition, rate limiting |

## Several regions

Pin a chat to a home region that assigns order; users elsewhere pay latency but the order stays single.

## Interview questions

**1. Why does the server assign the number?**

<details><summary>Answer</summary>

Client clocks are inaccurate and forgeable.

</details>

**2. How do you deliver to an offline user?**

<details><summary>Answer</summary>

The message is stored; on connect `sync(afterSeq)`, and meanwhile a push notification.

</details>

**3. How do you scale connections?**

<details><summary>Answer</summary>

Many gateways without chat state and a "user → gateway" registry.

</details>

**4. How do you avoid a duplicate on resend?**

<details><summary>Answer</summary>

A `clientId` unique per chat.

</details>

**5. What does end-to-end encryption change?**

<details><summary>Answer</summary>

The server cannot read text: no server-side content search or moderation, and key management becomes part of the design.

</details>

## Related materials

- [Consensus and coordination](../../modules/12-consensus-and-coordination/overview.en.md)
- [Multi-region](../../modules/16-multi-region-and-dr/overview.en.md)

## Sources

- [Retry storm antipattern](https://learn.microsoft.com/azure/architecture/antipatterns/retry-storm/)
