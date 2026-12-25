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
updated: 2026-12-25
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

## Sizing the gateways

Say one node holds 100,000 connections and a connection with its buffers takes 30 KB: about 3 GB. The 20 million connections of the estimate need 200 nodes, and about 300 with a reserve for losing one zone of three. Both numbers are assumptions, to be measured by a load test with your protocol and buffer sizes.

Presence signals are a load too: 20 million connections every 30 seconds is 670,000 per second, more than the messages themselves. So presence is kept in memory with a TTL, and status changes are sent only to those currently looking at the person.

## Storing messages

The load is appending to the end of a chat and reading the last N. The key `(chat_id, seq)` makes both a read of adjacent rows. A relational database sharded by `chat_id` and wide-column stores (Cassandra, ScyllaDB) fit. In a long-lived large chat the partition grows without bound, so a bucket is added to the partition key: `(chat_id, seq / 100000)`. Old messages move to cheap storage.

## End-to-end encryption

| What | How it changes |
|---|---|
| content | the server stores and forwards only ciphertext |
| several devices | each has its own key, a message is encrypted for each |
| groups | a shared sender key, changed when a member leaves |
| a new device | sees no history without a key transfer |
| search and moderation | only on the device or on a user's report |

Metadata — who, to whom and when — stays visible to the server. Do not invent a cryptographic protocol: take a proven one (Signal, MLS).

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

**6. A trick: can delivery "exactly once" be guaranteed?**

<details><summary>Answer</summary>

Not over a network. Delivery is "at least once", and repeats are dropped by number and `clientId`: the user sees the message once.

</details>

**7. A member was removed from a group while their device was offline. What does `sync` give them?**

<details><summary>Answer</summary>

Only what they were entitled to: permissions are checked at read time, by the range of numbers of their membership.

</details>

**8. What if a number was issued but the record was not saved?**

<details><summary>Answer</summary>

A hole remains in the numbering, and the client waits for the missing one. Issue the number in the same transaction as the record, or let the client learn from the `sync` answer that the number does not exist.

</details>

**9. How are unread messages counted in a group of 1000?**

<details><summary>Answer</summary>

The chat's last number minus the member's "read" mark, with no write per member for every message.

</details>

**10. What should be monitored?**

<details><summary>Answer</summary>

Time from acceptance to delivery, connections and reconnections per node, the lag of delivery queues, the share of `sync` calls with a large gap.

</details>

## Code review checklist

- [ ] A message is stored before `ack` is sent and before delivery.
- [ ] A retry with the same `clientId` creates no duplicate.
- [ ] Order follows the server number, not device time.
- [ ] Chat membership is checked on sending, reading and downloading attachments.
- [ ] Reconnection uses a growing pause with randomness.
- [ ] A slow recipient does not accumulate an unbounded buffer on the gateway.

## Related materials

- [Consensus and coordination](../../modules/12-consensus-and-coordination/overview.en.md)
- [Multi-region](../../modules/16-multi-region-and-dr/overview.en.md)

## Sources

- [Retry storm antipattern](https://learn.microsoft.com/azure/architecture/antipatterns/retry-storm/)
