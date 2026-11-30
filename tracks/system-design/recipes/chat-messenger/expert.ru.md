---
title: "Мессенджер: экспертная теория"
lang: ru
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

# Мессенджер: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Пропуски у клиента

Доставка по сети может прийти не по порядку или потеряться. Клиент сам проверяет номера:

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

## Кто выдаёт номера в кластере

Номер на чат должен выдавать один владелец партиции или транзакция в базе. Пример с `lock` работает только в одном процессе. При смене владельца нужна защита от «двух лидеров»: [fencing tokens](../../modules/12-consensus-and-coordination/overview.ru.md).

## Отказы

| Отказ | Реакция |
|---|---|
| упал gateway | клиенты переподключаются с разбросом по времени и делают `sync` |
| массовое переподключение | экспоненциальная пауза со случайностью, лимиты на вход |
| `ack` потерян | повтор с тем же `clientId` |
| отстала доставка | сообщения уже сохранены; догоняет `sync` |
| горячий огромный чат | отдельная партиция, ограничение скорости |

## Несколько регионов

Чат закрепляют за домашним регионом, который назначает порядок; пользователи из других регионов платят задержкой, но порядок остаётся единым.

## Вопросы с собеседований

**1. Почему номер от сервера?**

<details><summary>Ответ</summary>

Часы клиентов неточны и подделываемы.

</details>

**2. Как доставить офлайн-пользователю?**

<details><summary>Ответ</summary>

Сообщение сохранено; при подключении `sync(afterSeq)`, а пока — push-уведомление.

</details>

**3. Как масштабировать соединения?**

<details><summary>Ответ</summary>

Много gateway без состояния чата и реестр «пользователь → gateway».

</details>

**4. Как не получить дубль при повторе?**

<details><summary>Ответ</summary>

`clientId` с уникальностью на чат.

</details>

**5. Что меняет сквозное шифрование?**

<details><summary>Ответ</summary>

Сервер не видит текст: поиск и модерация на сервере по содержимому невозможны, управление ключами становится частью дизайна.

</details>

## Связанные материалы

- [Консенсус и координация](../../modules/12-consensus-and-coordination/overview.ru.md)
- [Несколько регионов](../../modules/16-multi-region-and-dr/overview.ru.md)

## Источники

- [Retry storm antipattern](https://learn.microsoft.com/azure/architecture/antipatterns/retry-storm/)
