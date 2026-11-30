---
title: "Мессенджер: базовая теория"
lang: ru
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

# Мессенджер: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процесс проектирования](../../modules/01-design-process/basics.ru.md), [репликация и партиционирование](../../modules/06-replication-and-partitioning/basics.ru.md) · **Время:** ~2 ч

## 1. Требования

**Функциональные:** личные и групповые чаты; сообщения приходят мгновенно онлайн-получателям и догоняются после подключения; несколько устройств; отметки «доставлено» и «прочитано»; статус «в сети».

**Нефункциональные:** принятое не теряется; порядок внутри чата одинаков у всех; задержка доставки — доли секунды.

**Не делаем:** звонки, сквозное шифрование (оно меняет дизайн и заслуживает отдельного разбора).

## 2. Оценки

Допущения: 100 млн пользователей в день, по 40 сообщений, 20 байт полезного текста в среднем плюс служебные поля.

| Что | Расчёт | Итого |
|---|---|---|
| сообщения | 100 млн × 40 / 86 400 | ≈ 46 000 в секунду |
| соединения | допустим 20 % одновременно | 20 млн постоянных соединений |
| только текст | 4 млрд × 20 байт × 365 × 3 копии | ≈ 88 ТБ в год |

Главная особенность — миллионы долгоживущих соединений, а не запросы в секунду.

## 3. API и протокол

Постоянное соединение (WebSocket; в .NET — [SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction) или сырые WebSocket):

| Направление | Сообщение |
|---|---|
| клиент → сервер | `send(chatId, clientId, text)` |
| сервер → отправителю | `ack(clientId, seq)` |
| сервер → получателям | `message(chatId, seq, sender, text)` |
| клиент → сервер | `sync(chatId, afterSeq)`, `read(chatId, upToSeq)` |

## 4. Данные

`messages(chat_id, seq, client_id, sender_id, text, created_at)` с ключом `(chat_id, seq)` и уникальностью `(chat_id, client_id)`; партиционирование по `chat_id`.

## 5. Порядок и повторы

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

- Номер выдаёт сервер: часам клиентов доверять нельзя.
- `clientId` делает повторную отправку безопасной, если `ack` потерялся.
- Порядок нужен только **внутри чата**, поэтому разные чаты масштабируются независимо.

## Ошибки новичка

- ❌ Сортировать по времени устройства.
- ❌ Опрашивать сервер раз в секунду вместо постоянного соединения.
- ❌ Глобальная последовательность на всё → ✅ на чат.

## Связанные материалы

- [Проектирование API](../../modules/05-api-design/overview.ru.md)

## Источники

- [ASP.NET Core SignalR](https://learn.microsoft.com/aspnet/core/signalr/introduction)
- [RFC 6455: WebSocket](https://www.rfc-editor.org/rfc/rfc6455)
