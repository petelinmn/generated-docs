---
title: "Payment system: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Payment system: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reconciliation

Even with perfect code records drift apart: lost notifications, manual operations at the provider, bugs. Compare your records with its report regularly:

```csharp
public static class Reconciliation
{
    public static IReadOnlyList<Difference> Compare(IEnumerable<Record> ours, IEnumerable<Record> theirs)
    {
        var mine = ours.ToDictionary(r => r.Reference, r => r.AmountCents);
        var report = theirs.ToDictionary(r => r.Reference, r => r.AmountCents);

        return mine.Keys.Union(report.Keys)
            .Order(StringComparer.Ordinal)
            .Select(k => new Difference(
                k,
                mine.TryGetValue(k, out var a) ? a : null,
                report.TryGetValue(k, out var b) ? b : null))
            .Where(d => d.Ours != d.Theirs)
            .ToList();
    }
}
```

[Ex04_Reconciliation.cs](code/Examples/Ex04_Reconciliation.cs)

A difference is a case to investigate, not a reason to quietly fix your data.

## Scale and contention

A balance recomputed from all entries does not scale: keep snapshots or a balance row updated in the same transaction. Split a hot account (a marketplace's, say) into several sub-accounts.

## Failures

| Failure | Response |
|---|---|
| provider reply lost | state "unknown", query the status with the same key |
| webhook never arrives | polling and reconciliation |
| webhook twice | state machine and a unique `transaction_id` |
| database down | do not accept payments: refusing beats losing |

## Money in transit: ledger accounts

The ledger in the basics moves money between a "buyer" and a "seller". In reality there are a fee and a payout delay between them, and every state of the money needs its own account. A payment of 100.00 with a provider fee of 3.00:

| Event | Account | Amount |
|---|---|---|
| the payment succeeds | provider clearing | −100.00 |
| | owed to the seller | +100.00 |
| the provider transfers the money | provider clearing | +100.00 |
| | bank account | −97.00 |
| | fee expense | −3.00 |

The sign is this model's convention ("minus is where it came from"); what matters is that every operation sums to zero, and after the transfer the clearing account is zero as well. A non-zero balance older than the settlement period is money the provider has not sent.

Amounts in different currencies are never added: each currency has its own accounts, and an exchange is two operations with the recorded rate. The number of decimal places also depends on the currency (the yen has none), so "amount in cents" means the amount in the minor units of that currency.

## Two-step payments and chargebacks

Many providers separate authorisation (money reserved on the card) from capture. That gives a way to cancel without a refund: if the goods turn out to be missing, the authorisation is voided. The reservation lasts a limited time, after which it cannot be captured, and the state machine needs `authorized`, `captured`, `voided` and `expired`.

A chargeback is a reversal demanded by the buyer's bank, sometimes months later. It arrives as a notification about an already "final" payment. So `succeeded` is not changed to `failed`: a separate dispute with its own ledger entries is created.

## Alternatives

| Solution | Advantage | Drawback |
|---|---|---|
| your own ledger in a relational database | transactions and constraints, simple queries | hot accounts, a growing table |
| event sourcing for payments | full history and projections | harder to change event schemas and to read the current state |
| a ready accounting service or ledger database | double entry and immutability built in | one more system in the path of money |
| a process orchestrator (Temporal, Durable Functions) | long scenarios with retries and timers | idempotency of external calls is still yours |

## Interview questions

**1. How do you avoid charging twice?**

<details><summary>Answer</summary>

An idempotency key on every hop, including the provider call; unique indexes.

</details>

**2. Why double entry?**

<details><summary>Answer</summary>

Money neither appears nor disappears; a mismatch is visible at once.

</details>

**3. What do you do on a timeout?**

<details><summary>Answer</summary>

Do not treat it as failure; find out the status.

</details>

**4. Trick: is reconciliation needed if you have webhooks?**

<details><summary>Answer</summary>

Yes.

</details>

**5. The provider does not support idempotency keys. What then?**

<details><summary>Answer</summary>

Pass your own unique operation number if it can later be found through the API or a report, and always search before retrying. If it cannot be found, automatic retries are dangerous: the payment stays `unknown` until reconciliation.

</details>

**6. Why not write the payment and call the provider in one transaction?**

<details><summary>Answer</summary>

Rolling back the database does not undo the charge. Besides, the connection and locks are held for the whole network call.

</details>

**7. Two notifications about one payment arrive at the same time. Is checking "the event already exists" enough?**

<details><summary>Answer</summary>

No: both checks may see nothing. A unique index on `event_id` is needed, with the insert in the same transaction as the state change.

</details>

**8. May a wrong ledger entry be deleted?**

<details><summary>Answer</summary>

No. A reversing entry is added: the history must explain every past balance.

</details>

**9. What should be monitored?**

<details><summary>Answer</summary>

The number and age of payments in `pending` and `unknown`, the age of the oldest outbox job, reconciliation differences, the provider's failure rate.

</details>

**10. A trick: is `decimal` enough never to lose a cent?**

<details><summary>Answer</summary>

No. `decimal` is exact in decimal arithmetic, but splitting an amount still requires deciding who gets the remainder: 100.00 among three is 33.34 + 33.33 + 33.33.

</details>

## Code review checklist

- [ ] Amounts are stored in minor units together with the currency; no `float` or `double`.
- [ ] The idempotency key is saved before the external call and survives a restart.
- [ ] A provider timeout or `5xx` does not move the payment to `failed`.
- [ ] The webhook signature is checked over the raw body; a repeated event is cut off by a unique index.
- [ ] The state change and ledger entries share one transaction; no external calls inside it.
- [ ] Ledger entries are only appended and sum to zero per operation.
- [ ] Logs contain no card numbers, secrets or tokens.

## Related materials

- [Distributed transactions](../../modules/10-distributed-transactions/overview.en.md)
- [Security](../../modules/15-security-architecture/overview.en.md)

## Sources

- [PCI Security Standards Council](https://www.pcisecuritystandards.org/)
