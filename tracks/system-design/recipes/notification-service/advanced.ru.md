---
title: "Сервис уведомлений: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: notification-service
part: 2
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Сервис уведомлений: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  S["services"] --> API["intake API"]
  API --> DB[("notifications + outbox")]
  DB --> QT["queue: transactional"]
  DB --> QM["queue: marketing"]
  QT --> W["channel workers"]
  QM --> W
  W --> P["providers: email, SMS, push"]
  W --> DLQ["dead letters"]
```

Очереди раздельны по важности и каналу: зависший SMS-провайдер не задерживает email.

## Повторы

```csharp
public sealed class Sender(
    Func<Notification, CancellationToken, Task> provider,
    TimeProvider clock,
    int maxAttempts = 4)
{
    private readonly List<(Notification Notification, string Reason)> _dead = [];

    public IReadOnlyList<(Notification Notification, string Reason)> DeadLetters => _dead;

    public static TimeSpan Backoff(int attempt) => TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));

    public async Task<bool> SendAsync(Notification notification, CancellationToken token = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await provider(notification, token);
                return true;
            }
            catch (TransientException e) when (attempt >= maxAttempts)
            {
                _dead.Add((notification, e.Message));
                return false;
            }
            catch (TransientException)
            {
                // Real services add random jitter so that retries do not arrive together.
                await Task.Delay(Backoff(attempt), clock, token);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                _dead.Add((notification, e.Message));   // a permanent error: retrying cannot help
                return false;
            }
        }
    }
}
```

[Ex02_Retry.cs](code/Examples/Ex02_Retry.cs)

Повторяют только временные ошибки. Постоянные (неверный адрес) сразу уходят в «мёртвые письма» (dead letters). Отмена не считается ошибкой доставки.

## Настройки, тихие часы, лимиты

```csharp
public sealed record Preferences(bool MarketingAllowed, TimeOnly QuietFrom, TimeOnly QuietTo);

public enum Decision { Send, Defer, Drop }

public sealed class Policy(TimeProvider clock, int marketingPerDay)
{
    private readonly Dictionary<(string User, DateOnly Day), int> _sent = [];

    public Decision Decide(Notification notification, Preferences preferences)
    {
        // A login code is wanted now: preferences for marketing do not apply to it.
        if (notification.Priority == Priority.Transactional) return Decision.Send;
        if (!preferences.MarketingAllowed) return Decision.Drop;

        var now = clock.GetUtcNow().UtcDateTime;   // a real service converts to the user's time zone
        // IsBetween handles a range that crosses midnight, such as 22:00-08:00.
        if (TimeOnly.FromDateTime(now).IsBetween(preferences.QuietFrom, preferences.QuietTo))
            return Decision.Defer;

        var key = (notification.User, DateOnly.FromDateTime(now));
        var count = _sent.GetValueOrDefault(key);
        if (count >= marketingPerDay) return Decision.Drop;
        _sent[key] = count + 1;
        return Decision.Send;
    }
}
```

[Ex03_Policy.cs](code/Examples/Ex03_Policy.cs)

## Приоритеты без голодания

```csharp
public sealed class PriorityQueues(int transactionalShare = 4)
{
    private readonly Queue<Notification> _transactional = new();
    private readonly Queue<Notification> _marketing = new();
    private int _streak;

    public void Add(Notification n) =>
        (n.Priority == Priority.Transactional ? _transactional : _marketing).Enqueue(n);

    // Urgent first, but every few urgent messages one ordinary message goes through,
    // so the ordinary queue is never starved.
    public bool TryTake(out Notification? next)
    {
        var turnForMarketing = _streak >= transactionalShare && _marketing.Count > 0;
        if (!turnForMarketing && _transactional.TryDequeue(out next))
        {
            _streak++;
            return true;
        }
        _streak = 0;
        return _marketing.TryDequeue(out next) || _transactional.TryDequeue(out next);
    }
}
```

[Ex04_Priority.cs](code/Examples/Ex04_Priority.cs)

## Тихие часы в часовом поясе пользователя

Отложенному сообщению нужно не только решение «подождать», но и время отправки:

```csharp
public static class QuietHours
{
    // Returns "now" outside the quiet range, otherwise the moment the range ends.
    public static DateTimeOffset NextAllowed(
        DateTimeOffset now, TimeZoneInfo zone, TimeOnly from, TimeOnly to)
    {
        var local = TimeZoneInfo.ConvertTime(now, zone);
        var time = TimeOnly.FromDateTime(local.DateTime);
        if (!time.IsBetween(from, to)) return now;

        var day = DateOnly.FromDateTime(local.DateTime);
        if (time >= to) day = day.AddDays(1);          // the range crosses midnight
        var end = day.ToDateTime(to);

        // On the night the clocks jump forward this local time may not exist.
        while (zone.IsInvalidTime(end)) end = end.AddMinutes(30);

        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(end, zone), TimeSpan.Zero);
    }
}
```

[Ex05_QuietHours.cs](code/Examples/Ex05_QuietHours.cs)

Хранят идентификатор пояса (`Europe/Berlin`), а не смещение: смещение меняется дважды в год. В ночь перевода вперёд конца диапазона может не существовать — пример сдвигает его вперёд. Отправлять всё отложенное ровно в 8:00 — значит создать пик; к времени добавляют небольшой случайный разброс.

Перед фактической отправкой настройки и срок жизни проверяют снова: за ночь пользователь мог отписаться.

## Шаблоны

- Сервисы передают имя шаблона и данные, а не готовый текст: перевод и оформление меняются без их выкладки.
- Шаблон версионируется, уведомление хранит версию: повтор отправит то же самое.
- Отсутствующая переменная — ошибка приёма, а не письмо с `{name}`.
- Значения пользователя в HTML-письме экранируются.
- В SMS длина влияет на цену: кириллица кодируется UCS-2, и в одну часть входит 70 символов вместо 160.

## Ответы провайдеров

«Принято провайдером» не значит «доставлено». Итог приходит позже уведомлением: статусы `sent`, `delivered`, `bounced`. Адрес, отклонённый постоянно, и жалобу на спам заносят в список подавления: повторные отправки портят репутацию отправителя.

## Частые ошибки

- ❌ Повторять без паузы и без предела.
- ❌ Одна очередь на коды входа и рассылку.
- ❌ Применять тихие часы к коду входа.

## Связанные материалы

- [Паттерны надёжности](../../modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Retry pattern](https://learn.microsoft.com/azure/architecture/patterns/retry)
- [Priority Queue pattern](https://learn.microsoft.com/azure/architecture/patterns/priority-queue)
- [TimeZoneInfo.IsInvalidTime](https://learn.microsoft.com/dotnet/api/system.timezoneinfo.isinvalidtime)
