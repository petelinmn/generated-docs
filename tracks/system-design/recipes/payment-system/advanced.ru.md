---
title: "Платёжная система: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Платёжная система: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  C["client"] --> API["payment API"]
  API --> DB[("payments + ledger + outbox")]
  DB --> W["worker"]
  W --> P["payment provider"]
  P -- webhook --> H["webhook handler"]
  H --> DB
  R["reconciliation job"] --> DB
  R --> P
```

## Неизвестный исход

Таймаут при вызове провайдера **не означает отказ**. Платёж переходит в «неизвестно», а истину выясняют запросом статуса, уведомлением или сверкой.

```csharp
public static class PaymentStateMachine
{
    private static readonly Dictionary<PaymentState, PaymentState[]> Allowed = new()
    {
        [PaymentState.Created] = [PaymentState.Pending],
        // A timeout does not mean failure: the money may have been taken.
        [PaymentState.Pending] = [PaymentState.Unknown, PaymentState.Succeeded, PaymentState.Failed],
        [PaymentState.Unknown] = [PaymentState.Succeeded, PaymentState.Failed],
        [PaymentState.Succeeded] = [],
        [PaymentState.Failed] = [],
    };

    // Returns the new state; an impossible or repeated event changes nothing.
    public static PaymentState Apply(PaymentState current, PaymentState reported) =>
        Allowed[current].Contains(reported) ? reported : current;

    public static bool IsFinal(PaymentState state) => Allowed[state].Length == 0;
}
```

[Ex03_States.cs](code/Examples/Ex03_States.cs)

Уведомления приходят повторно и не по порядку: невозможный переход ничего не меняет.

## Согласованность с леджером

Смену статуса и записи в леджер фиксируют одной транзакцией базы. Вызов провайдера в неё не входит — отсюда outbox и [saga](../../modules/10-distributed-transactions/overview.ru.md).

## Outbox: вызов провайдера вне транзакции

API не обращается к провайдеру сам. Он одной транзакцией записывает платёж и строку [outbox](../../../postgresql/recipes/outbox/overview.ru.md), а вызов делает фоновый обработчик:

| Шаг | Где | Что будет при падении сразу после шага |
|---|---|---|
| 1. `payments` (`created`) и строка outbox | транзакция базы | обработчик найдёт задание после перезапуска |
| 2. статус `pending` | транзакция базы | неизвестно, ушёл ли запрос: статус выясняется у провайдера |
| 3. вызов провайдера с ключом = идентификатор платежа | сеть | повтор с тем же ключом не создаст второе списание |
| 4. статус и проводки | транзакция базы | уведомление или сверка доведут платёж до конца |

Ключ для провайдера берётся из сохранённой строки, а не генерируется при вызове: иначе повтор после падения получит новый ключ. Провайдер хранит ключи ограниченное время (у Stripe их можно удалять после 24 часов), поэтому перед повтором старого платежа сначала запрашивают его статус.

## Подпись уведомлений

Адрес webhook открыт всему интернету, и без проверки любой пришлёт «платёж прошёл». Распространённая схема: провайдер подписывает время отправки и тело общим секретом (HMAC-SHA256).

```csharp
public static class WebhookSignature
{
    public static string Sign(byte[] secret, long unixSeconds, string body) =>
        Convert.ToHexStringLower(
            HMACSHA256.HashData(secret, Encoding.UTF8.GetBytes($"{unixSeconds}.{body}")));

    // The body must be the raw text as received: parsing and re-serialising changes the bytes.
    public static bool IsValid(
        byte[] secret, long unixSeconds, string body, string signature,
        DateTimeOffset now, TimeSpan tolerance)
    {
        // The timestamp is signed, so an old message cannot be given a new one.
        if ((now - DateTimeOffset.FromUnixTimeSeconds(unixSeconds)).Duration() > tolerance) return false;

        // Constant time: the comparison must not reveal how many characters matched.
        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Sign(secret, unixSeconds, body)),
            Encoding.ASCII.GetBytes(signature));
    }
}
```

[Ex05_Webhook.cs](code/Examples/Ex05_Webhook.cs)

Точный формат заголовка и подписываемой строки у каждого провайдера свой: берите его из документации. Обработчик проверяет подпись, сохраняет событие с уникальным `event_id`, отвечает `2xx` и только потом обрабатывает: долгий ответ провайдер посчитает неудачей и пришлёт событие снова.

## Возвраты

Возврат — отдельная операция со своим ключом, статусом и проводками, а не смена статуса платежа: их может быть несколько на часть суммы.

```csharp
public sealed class Refunds(long capturedCents)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, long> _byKey = [];

    public long RefundedCents
    {
        get { lock (_gate) return _byKey.Values.Sum(); }
    }

    // Pending refunds count too: the money is reserved before the provider answers.
    public bool TryRequest(string refundKey, long amountCents)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amountCents);
        lock (_gate)
        {
            if (_byKey.TryGetValue(refundKey, out var existing)) return existing == amountCents;
            if (_byKey.Values.Sum() + amountCents > capturedCents) return false;
            _byKey[refundKey] = amountCents;
            return true;
        }
    }

    // Only a definite refusal releases the reservation; a timeout does not.
    public void Rejected(string refundKey)
    {
        lock (_gate) _byKey.Remove(refundKey);
    }
}
```

[Ex06_Refunds.cs](code/Examples/Ex06_Refunds.cs)

В базе ту же проверку делают под блокировкой строки платежа, иначе два параллельных возврата вместе превысят сумму.

## Частые ошибки

- ❌ Считать таймаут отказом и списывать снова с новым ключом.
- ❌ Доверять webhook без проверки подписи.
- ❌ Держать транзакцию базы открытой во время вызова провайдера.

## Источники

- [Saga pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [Idempotent requests (Stripe)](https://docs.stripe.com/api/idempotent_requests)
- [Receive events in your webhook endpoint (Stripe)](https://docs.stripe.com/webhooks)
- [CryptographicOperations.FixedTimeEquals](https://learn.microsoft.com/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals)
