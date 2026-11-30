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
updated: 2026-11-30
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

## Частые ошибки

- ❌ Считать таймаут отказом и списывать снова с новым ключом.
- ❌ Доверять webhook без проверки подписи.
- ❌ Держать транзакцию базы открытой во время вызова провайдера.

## Источники

- [Saga pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
