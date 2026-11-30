---
title: "Платёжная система: базовая теория"
lang: ru
track: system-design
kind: recipe
doc: basics
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Платёжная система: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [распределённые транзакции](../../modules/10-distributed-transactions/basics.ru.md), [проектирование API](../../modules/05-api-design/basics.ru.md) · **Время:** ~2 ч

## 1. Требования

**Функциональные:** принять платёж через внешнего провайдера; вернуть деньги; показать статус и историю; учитывать движение денег.

**Нефункциональные:** **не списать дважды**; не потерять ни одной операции; всё проверяемо задним числом. Корректность важнее задержки и доступности.

**Не делаем:** хранение номеров карт. Это отдельные требования стандарта PCI DSS, поэтому карту принимает форма провайдера, а к нам приходит токен.

## 2. Оценки

Допущения: 1 млн платежей в день — это около 12 в секунду, пик в 10 раз выше. Нагрузка невелика: сложность не в масштабе, а в корректности.

## 3. API

`POST /payments` с заголовком ключа идемпотентности → `202` и идентификатор; `GET /payments/{id}`; `POST /payments/{id}/refunds`; приём уведомлений (webhook) от провайдера.

## 4. Данные

`payments(id, idempotency_key UNIQUE, amount_cents, currency, state, provider_ref)`, `ledger_entries(id, transaction_id, account, amount_cents)` — записи только добавляются.

**Деньги — целое число минимальных единиц**, не `float` и не `double`.

## 5. Повтор без второго списания

```csharp
public sealed class PaymentApi
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, Payment> _byKey = [];

    public int Created => _byKey.Count;

    public enum Outcome { Created, Replayed, KeyReused }

    public (Outcome Outcome, Payment Payment) Create(string key, PaymentRequest request)
    {
        lock (_gate)
        {
            if (_byKey.TryGetValue(key, out var existing))
                // The same key with different data is a client bug, not a retry.
                return (existing.Request == request ? Outcome.Replayed : Outcome.KeyReused, existing);

            var payment = new Payment(Guid.NewGuid(), request);
            _byKey[key] = payment;
            return (Outcome.Created, payment);
        }
    }
}
```

[Ex01_Idempotency.cs](code/Examples/Ex01_Idempotency.cs)

В настоящей системе это уникальный индекс в базе, а не словарь с замком.

## 6. Двойная запись

```csharp
public sealed class Ledger
{
    private readonly Lock _gate = new();
    private readonly List<Entry> _entries = [];
    private readonly HashSet<string> _posted = [];

    public IReadOnlyList<Entry> Entries => _entries;

    public long Balance(string account) =>
        _entries.Where(e => e.Account == account).Sum(e => e.AmountCents);

    // Money moves from one account to another: two entries, one transaction.
    public bool Transfer(string transactionId, string from, string to, long amountCents, bool allowOverdraft = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amountCents);
        lock (_gate)
        {
            if (_posted.Contains(transactionId)) return true;                    // already done
            if (!allowOverdraft && Balance(from) < amountCents) return false;
            _entries.Add(new Entry(transactionId, from, -amountCents));
            _entries.Add(new Entry(transactionId, to, amountCents));
            _posted.Add(transactionId);
            return true;
        }
    }
}
```

[Ex02_Ledger.cs](code/Examples/Ex02_Ledger.cs)

Каждое движение — две записи с суммой ноль. Ошибку не правят и не удаляют: добавляют сторнирующую операцию.

## Ошибки новичка

- ❌ `double` для денег.
- ❌ Хранить только текущий баланс без истории.
- ❌ Повторный запрос без ключа идемпотентности.

## Связанные материалы

- [Проектирование API](../../modules/05-api-design/overview.ru.md)

## Источники

- [Compensating Transaction](https://learn.microsoft.com/azure/architecture/patterns/compensating-transaction)
