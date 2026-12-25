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
updated: 2026-12-25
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

## Reconnecting without a wave

When a gateway dies, thousands of clients lose their connection at once. If all retry after one second, the neighbouring nodes get a spike and may fall next. The pause grows exponentially, and a random point under the ceiling is taken (full jitter):

```csharp
public static class ReconnectDelay
{
    // "Full jitter": a random point between zero and the exponential ceiling.
    // The random source is a parameter so that the behaviour can be tested.
    public static TimeSpan For(int attempt, Random random, double baseSeconds = 1, double capSeconds = 60)
    {
        var ceiling = Math.Min(capSeconds, baseSeconds * Math.Pow(2, attempt));
        return TimeSpan.FromSeconds(random.NextDouble() * ceiling);
    }
}
```

[Ex05_Reconnect.cs](code/Examples/Ex05_Reconnect.cs)

After a successful connection the attempt counter is reset, and the client first sends `sync` for its chats. A planned gateway stop (a deployment) is just as gradual: connections are closed in portions, not all at once.

## Delivery to an offline recipient

The message is already stored, so a push notification is only a reason to open the application, not the means of delivery: it may be lost, late or switched off. The content is fetched with `sync`.

| Situation | What to send |
|---|---|
| a live connection on at least one device | the message over the connection; push to the others by setting |
| no connections | a push with the unread count |
| many messages in a row | one combined notification per chat |
| the chat is muted | nothing, only the counter |

Push tokens go stale: the service answering "the token is invalid" means it must be deleted. Sending is the job of a [notification service](../notification-service/advanced.en.md).

## Files and pictures

Only a link goes over the connection: the file is uploaded straight to object storage, as in [file storage](../file-storage/overview.en.md), and a message with its identifier is sent. Otherwise a large file occupies the channel and delays other messages of the same connection. The right to download is checked by chat membership.

## Common mistakes

- ❌ Delivering before storing.
- ❌ Writing presence to the main database on every heartbeat.
- ❌ Assuming "written to the socket" means "delivered".

## Related materials

- [Notification service](../notification-service/overview.en.md)

## Sources

- [SignalR scale-out](https://learn.microsoft.com/aspnet/core/signalr/scale)
- [Exponential Backoff And Jitter (AWS)](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
