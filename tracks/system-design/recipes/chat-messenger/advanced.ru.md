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
updated: 2026-12-25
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

## Переподключение без волны

Когда падает gateway, тысячи клиентов теряют соединение одновременно. Если все повторят попытку через одну секунду, соседние узлы получат всплеск и могут упасть следом. Паузу растят экспоненциально и берут случайную точку под потолком (full jitter):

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

После успешного подключения счётчик попыток сбрасывают, а клиент первым делом отправляет `sync` по своим чатам. Плановая остановка gateway (выкладка) делается так же постепенно: соединения закрывают порциями, а не все разом.

## Доставка офлайн-получателю

Сообщение уже сохранено, поэтому push-уведомление — только повод открыть приложение, а не способ доставки: оно может потеряться, прийти поздно или быть отключено. Содержимое берётся через `sync`.

| Ситуация | Что отправлять |
|---|---|
| есть живое соединение хотя бы на одном устройстве | сообщение по соединению; push на остальные — по настройке |
| соединений нет | push с числом непрочитанных |
| много сообщений подряд | одно объединённое уведомление на чат |
| чат заглушён | ничего, только счётчик |

Токены push устаревают: ответ сервиса «токен недействителен» означает, что его нужно удалить. Отправкой занимается [сервис уведомлений](../notification-service/advanced.ru.md).

## Файлы и картинки

Через соединение идёт только ссылка: файл загружают прямо в объектное хранилище, как в [файловом хранилище](../file-storage/overview.ru.md), и отправляют сообщение с его идентификатором. Иначе большой файл займёт канал и задержит остальные сообщения того же соединения. Право скачать проверяется по участию в чате.

## Частые ошибки

- ❌ Доставить до сохранения.
- ❌ Писать присутствие в основную базу на каждый heartbeat.
- ❌ Считать, что «отправлено в сокет» значит «доставлено».

## Связанные материалы

- [Сервис уведомлений](../notification-service/overview.ru.md)

## Источники

- [SignalR scale-out](https://learn.microsoft.com/aspnet/core/signalr/scale)
- [Exponential Backoff And Jitter (AWS)](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
