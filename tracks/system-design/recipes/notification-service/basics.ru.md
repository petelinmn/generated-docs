---
title: "Сервис уведомлений: базовая теория"
lang: ru
track: system-design
kind: recipe
doc: basics
slug: notification-service
part: 2
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Сервис уведомлений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процесс проектирования](../../modules/01-design-process/basics.ru.md), [сообщения](../../modules/08-messaging-and-events/basics.ru.md) · **Время:** ~1,5 ч

## 1. Требования

**Функциональные:** другие сервисы просят отправить уведомление по email, SMS или push; пользователь управляет настройками; виден статус.

**Нефункциональные:** принятое не теряется; одно и то же не приходит дважды (насколько возможно); код входа доставляется за секунды даже во время массовой рассылки; отказ провайдера не должен останавливать остальное.

**Не делаем:** редактор писем и аналитику открытий.

## 2. Оценки

Допущения: 50 млн уведомлений в день и пик в 5 раз выше среднего. Среднее — 50 млн / 86 400 ≈ 580 в секунду, пик ≈ 2 900. Если провайдер отвечает за 200 мс, по закону Литтла в пике нужно 2 900 × 0,2 = 580 одновременных вызовов (с запасом — больше).

## 3. API

`POST /notifications` с ключом идемпотентности в заголовке, получателем, шаблоном, каналом и важностью → `202 Accepted` и идентификатор. `GET /notifications/{id}` → статус.

`202`, а не `200`: запрос принят, но ещё не доставлен.

## 4. Данные

`notifications(id, idempotency_key UNIQUE, user_id, channel, priority, status, attempts, created_at)`, `preferences(user_id, …)`, `templates`.

## 5. Приём без дублей

```csharp
public sealed class Intake
{
    public enum Result { Accepted, Duplicate, Busy }

    private readonly ConcurrentDictionary<string, bool> _seen = new();
    private readonly Channel<Notification> _queue = Channel.CreateBounded<Notification>(1_000);

    public ChannelReader<Notification> Queue => _queue.Reader;

    public Result Submit(Notification notification)
    {
        // TryAdd is atomic: of two concurrent requests with one key only one wins.
        if (!_seen.TryAdd(notification.Key, true)) return Result.Duplicate;
        if (_queue.Writer.TryWrite(notification)) return Result.Accepted;

        _seen.TryRemove(notification.Key, out _);   // not accepted: the caller may retry
        return Result.Busy;
    }
}
```

[Ex01_Dedup.cs](code/Examples/Ex01_Dedup.cs)

Отметка о ключе и постановка в очередь здесь в памяти. В настоящей системе — запись в базу с уникальным ключом и [outbox](../../modules/10-distributed-transactions/overview.ru.md): иначе перезапуск потеряет принятое.

## Ошибки новичка

- ❌ Вызывать провайдера прямо из запроса.
- ❌ «Проверить, есть ли ключ, потом добавить» → ✅ одна атомарная операция.
- ❌ Неограниченная очередь → ✅ отказывать явно, когда перегружены.

## Связанные материалы

- [Паттерны надёжности](../../modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Channels](https://learn.microsoft.com/dotnet/core/extensions/channels)
- [Asynchronous Request-Reply](https://learn.microsoft.com/azure/architecture/patterns/async-request-reply)
