---
title: "Мессенджер: продвинутая теория"
lang: ru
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

# Мессенджер: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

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

Gateway держит соединения и не хранит состояния чата. Сначала сообщение **сохраняется**, потом доставляется: тогда потеря доставки лечится синхронизацией.

## Кто на каком gateway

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

Соединения рвутся без уведомления, поэтому запись живёт, пока приходят сигналы (heartbeat).

## Отметки доставки и прочтения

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

Вместо отметки на каждое сообщение — одно число на участника: «прочитано до N». Это дёшево даже в большой группе.

## Группы

Маленькая группа — разносить каждому участнику. Огромный канал — не разносить копии, а слать уведомление и отдавать сообщения по запросу: тот же компромисс, что в [ленте новостей](../news-feed/overview.ru.md).

## Частые ошибки

- ❌ Доставить до сохранения.
- ❌ Писать присутствие в основную базу на каждый heartbeat.
- ❌ Считать, что «отправлено в сокет» значит «доставлено».

## Связанные материалы

- [Сервис уведомлений](../notification-service/overview.ru.md)

## Источники

- [SignalR scale-out](https://learn.microsoft.com/aspnet/core/signalr/scale)
