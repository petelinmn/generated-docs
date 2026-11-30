---
title: "Messenger: advanced"
lang: en
track: system-design
kind: recipe
doc: advanced
slug: chat-messenger
part: 3
tags: [chat,websocket,ordering,presence,idempotency,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Messenger: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Diagram

```mermaid
flowchart LR
  C1["client"] <--> G1["gateway 1"]
  C2["client"] <--> G2["gateway 2"]
  G1 --> M["message service"]
  M --> DB[("messages by chat_id")]
  M --> Q["queue per partition"]
  Q --> D["delivery"]
  D --> P[("presence")]
  D --> G2
  D --> N["push notifications"]
```

A gateway holds connections and no chat state. A message is **stored** first and delivered afterwards, so a lost delivery is repaired by sync.

## Who is on which gateway

```csharp
public sealed class Presence(TimeProvider clock, TimeSpan timeToLive)
{
    private readonly Dictionary<(string User, string Device), (string Gateway, DateTimeOffset Expires)> _sessions = [];

    // Called on connect and on every heartbeat.
    public void Beat(string user, string device, string gateway) =>
        _sessions[(user, device)] = (gateway, clock.GetUtcNow() + timeToLive);

    public IReadOnlyList<string> GatewaysOf(string user) =>
        _sessions.Where(s => s.Key.User == user && s.Value.Expires > clock.GetUtcNow())
            .Select(s => s.Value.Gateway)
            .Distinct()
            .Order()
            .ToList();
}
```

[Ex03_Presence.cs](code/Examples/Ex03_Presence.cs)

Connections drop silently, so a record lives only while heartbeats arrive.

## Delivery and read marks

```csharp
public sealed class Receipts
{
    private readonly Dictionary<string, long> _delivered = [];
    private readonly Dictionary<string, long> _read = [];

    public long DeliveredUpTo(string member) => _delivered.GetValueOrDefault(member);

    public void Delivered(string member, long upTo) => Raise(_delivered, member, upTo);

    public void Read(string member, long upTo)
    {
        Raise(_read, member, upTo);
        Raise(_delivered, member, upTo);   // what was read has been delivered
    }

    public bool IsReadByAll(long seq, IEnumerable<string> members) =>
        members.All(m => _read.GetValueOrDefault(m) >= seq);

    public long Unread(string member, long lastSeq) => Math.Max(0, lastSeq - _read.GetValueOrDefault(member));

    // Receipts may arrive late or twice: a watermark only moves forward.
    private static void Raise(Dictionary<string, long> map, string member, long value) =>
        map[member] = Math.Max(map.GetValueOrDefault(member), value);
}
```

[Ex02_Receipts.cs](code/Examples/Ex02_Receipts.cs)

Instead of a mark per message there is one number per member: "read up to N". That stays cheap even in a large group.

## Groups

A small group: deliver to every member. A huge channel: do not copy, send a notification and serve messages on demand, the same trade-off as in the [news feed](../news-feed/overview.en.md).

## Common mistakes

- ❌ Delivering before storing.
- ❌ Writing presence to the main database on every heartbeat.
- ❌ Assuming "written to the socket" means "delivered".

## Related materials

- [Notification service](../notification-service/overview.en.md)

## Sources

- [SignalR scale-out](https://learn.microsoft.com/aspnet/core/signalr/scale)
